using System.IO;using System;using System.Linq;using System.Collections.Generic;using Mono.Cecil;using Mono.Cecil.Cil;
class P{
 static DefaultAssemblyResolver res=new DefaultAssemblyResolver();
 static Dictionary<string,AssemblyDefinition> asms=new();
 static AssemblyDefinition F(string p){ if(!asms.TryGetValue(p,out var a)){ a=AssemblyDefinition.ReadAssembly(p,new ReaderParameters{AssemblyResolver=res}); asms[p]=a;} return a; }
 static IEnumerable<TypeDefinition> Chain(TypeDefinition t){ for(var b=t.BaseType;b!=null;){ var d=b.Resolve(); if(d==null) yield break; yield return d; b=d.BaseType; } }
 static bool SameAsm(TypeReference a,TypeReference b){ return a.FullName==b.FullName; }
 static string Sig(MethodReference m){ return m.Name+"`"+m.GenericParameters.Count+"("+string.Join(",",m.Parameters.Select(p=>p.ParameterType.FullName))+")"; }
 static void Main(string[] args){
  // args: facadeDir modDll
  res.AddSearchDirectory(args[0]); res.AddSearchDirectory("/root/work/tModLoader-1.4.6/src/tModLoader/Terraria/bin/Release/net10.0"); res.AddSearchDirectory("/root/work/calamity_full/content"); res.AddSearchDirectory(System.IO.Path.GetDirectoryName(args[1]));
  var facade=F(Path.Combine(args[0],"BunnyLoader.dll")).MainModule.Assembly;
  var mod=F(args[1]).MainModule;
  int fixedCount=0, unresolved=0;
  foreach(var t in mod.GetTypes()){
   var chain=Chain(t).ToList(); var chainSet=chain.Select(x=>x.Module.Assembly.Name.Name+"::"+x.FullName).ToHashSet();
   foreach(var m in t.Methods){
    if(!m.HasOverrides) continue;
    for(int oi=0; oi<m.Overrides.Count; oi++){
     var o=m.Overrides[oi]; var d=o.Resolve();
     if(d==null) continue;
     if(d.Module.Assembly.Name.Name!="BunnyLoader") continue;
     var declAsm=d.Module.Assembly.Name.Name; var declName=d.DeclaringType.FullName;
     if(chainSet.Contains(declAsm+"::"+declName)) continue;
     // find candidate in base chain: same name, param count and facade-assembly-agnostic param type fullname
     TypeDefinition cand=null; MethodDefinition candM=null;
     foreach(var bc in chain){
       if(bc.Module.Assembly.Name.Name!="BunnyLoader") continue;
       var cm=bc.Methods.FirstOrDefault(x=>(x.IsVirtual||x.IsNewSlot||x.IsReuseSlot) && x.Name==d.Name && x.Parameters.Count==d.Parameters.Count && x.GenericParameters.Count==d.GenericParameters.Count);
       if(cm!=null){ cand=bc; candM=cm; break; }
     }
     if(candM==null){ Console.WriteLine("NO CANDIDATE "+t.FullName+"::"+m.Name+" -> "+o.FullName); unresolved++; continue; }
     var imp=mod.ImportReference(candM);
     m.Overrides[oi]=imp;
     // rewrite calls to d inside body -> call candM
     if(m.HasBody){
       foreach(var ins in m.Body.Instructions){
         if(ins.OpCode==OpCodes.Call||ins.OpCode==OpCodes.Callvirt){
           if(ins.Operand is MethodReference mr && mr.Resolve()?.FullName==d.FullName){ ins.OpCode=OpCodes.Call; ins.Operand=imp; }
         }
       }
     }
     Console.WriteLine("PATCHED "+t.FullName+"::"+m.Name+" override -> "+cand.FullName+"::"+candM.Name);
     fixedCount++; break;
    }
   }
  }
  var outPath=System.IO.Path.ChangeExtension(args[1],null)+".patched"+System.IO.Path.GetExtension(args[1]);
  mod.Assembly.Write(outPath);
  Console.WriteLine($"fixed={fixedCount} unresolved={unresolved} out={outPath}");
 }
}
