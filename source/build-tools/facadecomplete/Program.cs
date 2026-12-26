using System;using System.IO;using System.Linq;using System.Collections.Generic;using Mono.Cecil;using Mono.Cecil.Cil;

class P {
 static DefaultAssemblyResolver res = new DefaultAssemblyResolver();
 static ModuleDefinition facM, launchM;
 static Dictionary<string,TypeDefinition> facTypes = new();
 static Dictionary<string,TypeDefinition> launchTypes = new();
 static AssemblyDefinition facAsm, launchAsm;
 static int addedM=0, addedF=0, missingType=0, stripped=0;
 static TypeDefinition GetDef(TypeReference tr){ tr=Unwrap(tr); if(tr is GenericParameter) return null; try { var sn=ScopeName(tr); if(sn=="BunnyLoader" && facTypes.TryGetValue(tr.FullName, out var ft)) return ft; } catch {} try { return tr.Resolve(); } catch { return null; } }
 static TypeReference Unwrap(TypeReference tr){ while(tr is TypeSpecification ts && !(tr is GenericInstanceType) && !(tr is ArrayType) && !(tr is ByReferenceType) && !(tr is PointerType)){ tr = ts.ElementType; } return tr; }
 static string AsmName(TypeReference tr){ tr=Unwrap(tr); while(tr is GenericInstanceType gi) tr=gi.ElementType; while(tr.DeclaringType!=null && tr.Scope is ModuleDefinition){ tr=tr.DeclaringType; } return tr.Scope?.Name ?? ""; }
 static string ScopeName(TypeReference tr){ tr=Elem(tr); while(tr is GenericInstanceType gi) tr=gi.ElementType; return tr.Scope?.Name ?? ""; }
 static TypeReference Elem(TypeReference tr){ while(true){ if(tr is ByReferenceType b) tr=b.ElementType; else if(tr is PointerType p) tr=p.ElementType; else if(tr is ArrayType a) tr=a.ElementType; else if(tr is RequiredModifierType r) tr=r.ElementType; else if(tr is OptionalModifierType o) tr=o.ElementType; else if(tr is GenericInstanceType g) tr=g.ElementType; else return tr; } }
 static string KeyType(TypeReference tr, Dictionary<int,TypeReference> tmap, Dictionary<int,TypeReference> mmap){
  if(tr is GenericParameter gp){ if(gp.Type==GenericParameterType.Type){ if(tmap!=null && tmap.TryGetValue(gp.Position, out var a) && a!=null) return KeyType(a,null,null); return "!"+gp.Position; } else { if(mmap!=null && mmap.TryGetValue(gp.Position, out var b) && b!=null) return KeyType(b,null,null); return "!!"+gp.Position; } }
  if(tr is RequiredModifierType rm) return "modreq("+KeyType(rm.ModifierType,tmap,mmap)+")"+KeyType(rm.ElementType,tmap,mmap);
  if(tr is OptionalModifierType om) return "modopt("+KeyType(om.ModifierType,tmap,mmap)+")"+KeyType(om.ElementType,tmap,mmap);
  if(tr is ByReferenceType br) return KeyType(br.ElementType,tmap,mmap)+"&";
  if(tr is PointerType pt) return KeyType(pt.ElementType,tmap,mmap)+"*";
  if(tr is PinnedType pn) return "pinned "+KeyType(pn.ElementType,tmap,mmap);
  if(tr is ArrayType at) return KeyType(at.ElementType,tmap,mmap)+"["+string.Join(",",at.Dimensions.Select(d=>d.ToString()))+"]";
  if(tr is GenericInstanceType gi) return KeyType(gi.ElementType,tmap,mmap)+"<"+string.Join(",",gi.GenericArguments.Select(x=>KeyType(x,tmap,mmap)))+">";
  if(tr is FunctionPointerType fp) return "fnptr";
  return tr.FullName;
 }
 static TypeReference Subst(TypeReference tr, Dictionary<int,TypeReference> map){
  if(tr is GenericParameter gp && gp.Type==GenericParameterType.Type && map.TryGetValue(gp.Position, out var a)) return a;
  if(tr is GenericInstanceType gi){ var n=new GenericInstanceType(gi.ElementType); foreach(var ga in gi.GenericArguments) n.GenericArguments.Add(Subst(ga,map)); return n; }
  if(tr is ByReferenceType b) return new ByReferenceType(Subst(b.ElementType,map));
  if(tr is PointerType p) return new PointerType(Subst(p.ElementType,map));
  if(tr is ArrayType at){ var n=new ArrayType(Subst(at.ElementType,map)); return n; }
  if(tr is RequiredModifierType rm) return new RequiredModifierType(rm.ModifierType, Subst(rm.ElementType,map));
  if(tr is OptionalModifierType om) return new OptionalModifierType(om.ModifierType, Subst(om.ElementType,map));
  return tr;
 }
 static IEnumerator<(TypeDefinition def, Dictionary<int,TypeReference> map)> Dummy(){ yield break; }
 static IEnumerable<(TypeDefinition def, Dictionary<int,TypeReference> map)> Chain(TypeDefinition start, Dictionary<int,TypeReference> map){
  var cur=start; var curMap=map;
  while(cur!=null){
   yield return (cur,curMap);
   var bt=cur.BaseType; if(bt==null) break;
   TypeDefinition bd; var bm=new Dictionary<int,TypeReference>();
   if(bt is GenericInstanceType gi){ bd=GetDef(gi.ElementType); for(int i=0;i<gi.GenericArguments.Count;i++) bm[i]=Subst(gi.GenericArguments[i],curMap); }
   else bd=GetDef(bt);
   cur=bd; curMap=bm;
  }
 }
 static bool MatchMethod(MethodDefinition d, MethodReference r, Dictionary<int,TypeReference> tmap){
  if(d.Name!=r.Name || d.Parameters.Count!=r.Parameters.Count || d.GenericParameters.Count!=r.GenericParameters.Count) return false;
  var mmap=new Dictionary<int,TypeReference>();
  if(r is GenericInstanceMethod gim){ for(int i=0;i<gim.GenericArguments.Count;i++) mmap[i]=gim.GenericArguments[i]; }
  if(KeyType(d.ReturnType,tmap,mmap)!=KeyType(r.ReturnType,tmap,mmap)) return false;
  for(int i=0;i<d.Parameters.Count;i++){ if(KeyType(d.Parameters[i].ParameterType,tmap,mmap)!=KeyType(r.Parameters[i].ParameterType,tmap,mmap)) return false; }
  return true;
 }
 static bool MatchField(FieldDefinition d, FieldReference r, Dictionary<int,TypeReference> tmap){ return d.Name==r.Name && KeyType(d.FieldType,tmap,null)==KeyType(r.FieldType,tmap,null); }
 static (TypeDefinition decl, MethodDefinition md, Dictionary<int,TypeReference> map)? FindMethod(IEnumerable<(TypeDefinition def, Dictionary<int,TypeReference> map)> chain, MethodReference r){ foreach(var (d,map) in chain) foreach(var md in d.Methods) if(MatchMethod(md,r,map)) return (d,md,map); return null; }
 static (TypeDefinition decl, FieldDefinition fd, Dictionary<int,TypeReference> map)? FindField(IEnumerable<(TypeDefinition def, Dictionary<int,TypeReference> map)> chain, FieldReference r){ foreach(var (d,map) in chain) foreach(var fd in d.Fields) if(MatchField(fd,r,map)) return (d,fd,map); return null; }
 static Dictionary<int,TypeReference> StartMap(TypeReference decl){ var map=new Dictionary<int,TypeReference>(); if(decl is GenericInstanceType gi){ for(int i=0;i<gi.GenericArguments.Count;i++) map[i]=gi.GenericArguments[i]; } return map; }
 static TypeReference ConvertType(TypeReference tr, TypeDefinition target, MethodDefinition newM){
  if(tr is GenericParameter gp){ if(gp.Type==GenericParameterType.Type){ if(gp.Position<target.GenericParameters.Count) return target.GenericParameters[gp.Position]; } else { if(gp.Position<newM.GenericParameters.Count) return newM.GenericParameters[gp.Position]; } return tr; }
  if(tr is GenericInstanceType gi){ var n=new GenericInstanceType(ConvertType(gi.ElementType,target,newM)); foreach(var a in gi.GenericArguments) n.GenericArguments.Add(ConvertType(a,target,newM)); return n; }
  if(tr is RequiredModifierType rm) return new RequiredModifierType(ConvertType(rm.ModifierType,target,newM), ConvertType(rm.ElementType,target,newM));
  if(tr is OptionalModifierType om) return new OptionalModifierType(ConvertType(om.ModifierType,target,newM), ConvertType(om.ElementType,target,newM));
  if(tr is ByReferenceType b) return new ByReferenceType(ConvertType(b.ElementType,target,newM));
  if(tr is PointerType p) return new PointerType(ConvertType(p.ElementType,target,newM));
  if(tr is ArrayType at){ var n=new ArrayType(ConvertType(at.ElementType,target,newM)); return n; }
  if(tr is PinnedType pn) return new PinnedType(ConvertType(pn.ElementType,target,newM));
  string asm=ScopeName(tr);
  if(asm=="BunnyLoader"){ var full=tr.FullName; if(facTypes.TryGetValue(full,out var fd)) return fd; Console.WriteLine("MISSING FACADE TYPE "+full); missingType++; return facM.ImportReference(tr); }
  try { return facM.ImportReference(tr); } catch { return tr; }
 }
 static TypeReference UnwrapMods(TypeReference t){ while(t is RequiredModifierType r) t=r.ElementType; while(t is OptionalModifierType o) t=o.ElementType; return t; }
 static void AddStub(MethodDefinition m, TypeDefinition t){
  if(m.IsAbstract || t.IsInterface) return;
  m.Body.InitLocals=true; var il=m.Body.GetILProcessor();
  foreach(var p in m.Parameters){ var pbt=UnwrapMods(p.ParameterType); if(pbt is ByReferenceType brt && p.IsOut){ il.Emit(OpCodes.Ldarg, p); EmitInitObj(il, brt.ElementType); } }
  var rt=UnwrapMods(m.ReturnType);
  if(rt is ByReferenceType br2){
    try {
      if(!br2.ElementType.ContainsGenericParameter){
        var fld=new FieldDefinition("__r_stub_"+m.Name+"_"+addedM, FieldAttributes.Private|FieldAttributes.Static, facM.ImportReference(br2.ElementType));
        t.Fields.Add(fld);
        il.Emit(OpCodes.Ldsflda, fld); il.Emit(OpCodes.Ret); return;
      }
    } catch {}
    il.Emit(OpCodes.Ldnull); il.Emit(OpCodes.Ret); return;
  }
  if(rt is PointerType){ il.Emit(OpCodes.Ldnull); il.Emit(OpCodes.Ret); return; }
  if(rt.MetadataType==MetadataType.Void){ il.Emit(OpCodes.Ret); return; }
  var rdef=GetDef(rt);
  if(rt is GenericParameter || (rdef!=null && (rdef.IsValueType || rdef.IsEnum))){ var v=new VariableDefinition(rt); m.Body.Variables.Add(v); il.Emit(OpCodes.Ldloca, v); EmitInitObj(il, rt); il.Emit(OpCodes.Ldloc, v); il.Emit(OpCodes.Ret); }
  else { il.Emit(OpCodes.Ldnull); il.Emit(OpCodes.Ret); }
 }
 static void EmitInitObj(ILProcessor il, TypeReference t){ il.Emit(OpCodes.Initobj, t); }
 static void AddMethodFromRef(MethodReference r, TypeDefinition target, bool isCtor){
  var nm=new MethodDefinition(r.Name, MethodAttributes.Public|MethodAttributes.HideBySig, facM.TypeSystem.Void);
  if(!r.HasThis) nm.Attributes |= MethodAttributes.Static;
  nm.HasThis=r.HasThis; nm.ExplicitThis=r.ExplicitThis;
  if(target.IsInterface){ nm.Attributes = MethodAttributes.Public|MethodAttributes.Abstract|MethodAttributes.Virtual|MethodAttributes.NewSlot|MethodAttributes.HideBySig; if(!r.HasThis) nm.Attributes|=MethodAttributes.Static; }
  else if(!target.IsValueType && !target.IsSealed){ /* leave non-virtual to avoid override issues */ }
  if(target.IsInterface==false && (r.Name==".ctor"||r.Name==".cctor")) nm.Attributes |= MethodAttributes.SpecialName|MethodAttributes.RTSpecialName;
  for(int i=0;i<r.GenericParameters.Count;i++){ var gp=new GenericParameter(r.GenericParameters[i].Name ?? ("T"+i), nm){ Attributes=r.GenericParameters[i].Attributes }; nm.GenericParameters.Add(gp); }
  nm.ReturnType=ConvertType(r.ReturnType,target,nm);
  for(int i=0;i<r.Parameters.Count;i++){ var p=r.Parameters[i]; var np=new ParameterDefinition(p.Name ?? ("p"+i), p.Attributes, ConvertType(p.ParameterType,target,nm)); nm.Parameters.Add(np); }
  target.Methods.Add(nm);
  if(isCtor && !target.IsValueType && !target.IsInterface){
   // call base parameterless ctor if available
   var baseDef=target.BaseType!=null?GetDef(target.BaseType):null;
   if(baseDef!=null){ var bc=baseDef.Methods.FirstOrDefault(x=>x.IsConstructor && !x.IsStatic && x.Parameters.Count==0 && !x.IsPrivate); if(bc!=null){ nm.Body.InitLocals=true; var il=nm.Body.GetILProcessor(); il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Call, bc); il.Emit(OpCodes.Ret); return; } }
  }
  AddStub(nm,target); addedM++;
  Console.WriteLine("ADDED METHOD targetModule="+(target.Module==facM?"FAC":"OTHER")+" targetFile="+target.Module.FileName+" "+target.FullName+"::"+r.FullName);
 }
 static void AddFieldFromDef(FieldDefinition lf, TypeDefinition target){
  var nf=new FieldDefinition(lf.Name, lf.Attributes, ConvertType(lf.FieldType,target,null));
  if(lf.HasConstant){ nf.HasConstant=true; nf.Constant=lf.Constant; }
  target.Fields.Add(nf); addedF++; Console.WriteLine("ADDED FIELD "+target.FullName+"::"+lf.Name);
 }
 static void Main(string[] args){
  string facPath=args[0], launchPath=args[1], modDir=args[2]; string outPath=args.Length>3?args[3]:facPath;
  res.AddSearchDirectory(Path.GetDirectoryName(facPath));
  res.AddSearchDirectory(Path.GetDirectoryName(launchPath));
  res.AddSearchDirectory("/root/work/tModLoader-1.4.6/src/tModLoader/Terraria/bin/Release/net10.0");
  res.AddSearchDirectory("/root/work/calamity_full/content");
  var rp=new ReaderParameters{AssemblyResolver=res};
  facAsm=AssemblyDefinition.ReadAssembly(facPath,rp); facM=facAsm.MainModule;
  launchAsm=AssemblyDefinition.ReadAssembly(launchPath,rp); launchM=launchAsm.MainModule;
  foreach(var t in facM.GetTypes()) facTypes[t.FullName]=t;
  foreach(var t in launchM.GetTypes()) launchTypes[t.FullName]=t;
  var mods=Directory.GetFiles(modDir,"*.dll").Where(x=>!x.EndsWith("BunnyLoader.dll")).ToList();
  var refs=new List<MemberReference>();
  foreach(var mf in mods){ try{ var ma=AssemblyDefinition.ReadAssembly(mf,rp); foreach(var mr in ma.MainModule.GetMemberReferences()) refs.Add(mr); } catch(Exception e){ Console.WriteLine("LOAD FAIL "+mf+": "+e.Message); } }
  Console.WriteLine("memberrefs "+refs.Count);
  foreach(var mr in refs){
   if(mr.DeclaringType is TypeSpecification && !(mr.DeclaringType is GenericInstanceType)) continue;
   string asm=ScopeName(mr.DeclaringType); if(asm!="BunnyLoader") continue;
   var declDef=GetDef(mr.DeclaringType); if(declDef==null){ Console.WriteLine("NO DECL "+mr.FullName); continue; }
   var startMap=StartMap(mr.DeclaringType);
   var chain=Chain(declDef,startMap).ToList();
   if(mr is MethodReference mref){
    if(mref.Name==".ctor"||mref.Name==".cctor"){ if(declDef.Methods.Any(md=>MatchMethod(md,mref,startMap))) continue; } else if(FindMethod(chain,mref)!=null) continue;
    // ensure launcher has it
    if(launchTypes.TryGetValue(declDef.FullName,out var ltd)){
      var lchain=Chain(ltd,StartMap(mref.DeclaringType)).ToList();
      if(FindMethod(lchain,mref)==null){ Console.WriteLine("NOT IN LAUNCHER "+mref.FullName); }
    } else Console.WriteLine("NO LAUNCH TYPE "+declDef.FullName);
    AddMethodFromRef(mref, declDef, mref.Name==".ctor"||mref.Name==".cctor");
   } else if(mr is FieldReference fref){
    if(declDef.Fields.Any(fd=>MatchField(fd,fref,startMap))) continue;
    if(launchTypes.TryGetValue(declDef.FullName,out var ltd)){
      var lchain=Chain(ltd,StartMap(fref.DeclaringType)).ToList();
      var found=FindField(lchain,fref);
      if(found==null){ Console.WriteLine("FIELD NOT IN LAUNCHER "+fref.FullName); continue; }
      AddFieldFromDef(found.Value.fd, declDef);
    } else { Console.WriteLine("NO LAUNCH TYPE "+declDef.FullName); }
   }
  }
  // strip constraints from facade type and method generic params
  foreach(var t in facM.GetTypes()){
   if (t.FullName.StartsWith("BunnyLoader.")) continue; // keep launcher helper generic constraints (GameNullable<T> : struct is required by Nullable<T>)
   foreach(var gp in t.GenericParameters){ if(gp.Constraints.Count>0||gp.HasDefaultConstructorConstraint||gp.HasReferenceTypeConstraint||gp.HasNotNullableValueTypeConstraint) Console.WriteLine("STRIP "+t.FullName+" <"+gp.Name+">"); gp.Constraints.Clear(); gp.HasDefaultConstructorConstraint=false; gp.HasReferenceTypeConstraint=false; gp.HasNotNullableValueTypeConstraint=false; stripped++; }
   // keep method generic constraints: forwarded static methods rely on them for tml constraint verification
  }
  foreach(var t in facM.GetTypes()){
   foreach(var nt in t.NestedTypes){
    if(nt.Name.StartsWith("_") && nt.Name.EndsWith("e__FixedBuffer")){
     string mid=nt.Name.Substring(1, nt.Name.Length-1-"e__FixedBuffer".Length);
     if(mid.EndsWith("_")) mid=mid.Substring(0, mid.Length-1);
     nt.Name="<"+mid+">e__FixedBuffer";
    }
   }
   var seen=new HashSet<string>();
   foreach(var f in t.Fields.ToList()) { if(!seen.Add(f.Name)) t.Fields.Remove(f); }
  }
  if(facM.GetType("System.Runtime.CompilerServices.IgnoresAccessChecksToAttribute")==null){
   var ig=new TypeDefinition("System.Runtime.CompilerServices","IgnoresAccessChecksToAttribute", TypeAttributes.Public|TypeAttributes.Class|TypeAttributes.Sealed|TypeAttributes.BeforeFieldInit, facM.ImportReference(typeof(System.Attribute)));
   facM.Types.Add(ig);
   var ctor=new MethodDefinition(".ctor", MethodAttributes.Public|MethodAttributes.HideBySig|MethodAttributes.SpecialName|MethodAttributes.RTSpecialName, facM.TypeSystem.Void);
   ctor.Parameters.Add(new ParameterDefinition("assemblyName", ParameterAttributes.None, facM.TypeSystem.String));
   ig.Methods.Add(ctor);
   var il=ctor.Body.GetILProcessor(); il.Emit(OpCodes.Ldarg_0);
   var bc=facM.ImportReference(typeof(System.Attribute).GetConstructor(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic, null, System.Type.EmptyTypes, null));
   il.Emit(OpCodes.Call, bc); il.Emit(OpCodes.Ret);
  }
  Console.WriteLine("beforeWrite Player getHeld count="+facM.GetType("Terraria.Player").Methods.Count(m=>m.Name=="get_HeldItem")); facAsm.Write(outPath);
  Console.WriteLine($"addedM={addedM} addedF={addedF} missingTypes={missingType} strippedConstraints={stripped} -> {outPath}");
 }
}
