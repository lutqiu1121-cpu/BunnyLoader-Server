using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

class Program {
    static ModuleDefinition fac, tml;
    static Dictionary<string, TypeDefinition> tmlTypes;
    static int patchedGet, patchedSet, patchedArr;
    static readonly Dictionary<string, string> Renamed = new Dictionary<string, string> {
        { "SortingPriorityBossSpawns", "SortingPriorityMiscImportants" },
        { "LongerExpertDebuff", "BuffTimeIsExtendedWithGameDifficulty" },
        { "BonusAttackSpeedMultiplier", "BonusMeleeSpeedMultiplier" },
        { "TechnicallyABoss", "ShouldBeCountedAsBoss" },
        { "Homing", "CultistIsResistantTo" },
        { "GlobalTime", "GlobalTimeWrappedHourly" },
        { "ImmuneToAllBuffs", "ImmuneToRegularBuffs" }
    };

    static void Main(string[] args) {
        if (args.Length < 3) { Console.WriteLine("usage: staticfix <facade.dll> <tModLoader.dll> <out.dll>"); return; }
        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(System.IO.Path.GetDirectoryName(args[0]));
        resolver.AddSearchDirectory(System.IO.Path.GetDirectoryName(args[1]));
        fac = ModuleDefinition.ReadModule(args[0], new ReaderParameters { AssemblyResolver = resolver });
        tml = ModuleDefinition.ReadModule(args[1], new ReaderParameters { AssemblyResolver = resolver });
        tmlTypes = new Dictionary<string, TypeDefinition>();
        foreach (var t in tml.Types) AddType(t);
        foreach (var t in fac.Types) ProcessType(t);
        fac.Write(args[2]);
        Console.WriteLine($"patched getters={patchedGet} setters={patchedSet} arrayGetters={patchedArr}");
    }

    static void AddType(TypeDefinition t) {
        tmlTypes[t.FullName] = t;
        foreach (var n in t.NestedTypes) AddType(n);
    }

    static void ProcessType(TypeDefinition ft) {
        if (!tmlTypes.TryGetValue(ft.FullName, out var tt)) {
            foreach (var n in ft.NestedTypes) ProcessType(n);
            return;
        }
        if (!tt.IsPublic && !tt.IsNestedPublic) { /* still usable if public? skip */ }
        foreach (var m in ft.Methods) {
            if (!m.IsStatic || m.HasGenericParameters || m.DeclaringType.HasGenericParameters) continue;
            if (!m.HasBody) continue;
            if (m.Name.StartsWith("get_") && m.Parameters.Count == 0 && m.ReturnType.MetadataType != MetadataType.Void) {
                if (m.ReturnType is ByReferenceType brt && brt.ElementType is GenericInstanceType git &&
                    git.ElementType.FullName == "BunnyLoader.Interop.GameArray`1" && m.Body.Instructions.Count <= 3) {
                    if (TryRewriteArrayGetter(ft, tt, m, git)) patchedArr++;
                    continue;
                }
                string name = m.Name.Substring(4);
                if (Renamed.TryGetValue(name, out var renamedGet)) name = renamedGet;
                var f = tt.Fields.FirstOrDefault(x => x.Name == name && x.IsStatic && x.IsPublic);
                var p = tt.Properties.FirstOrDefault(x => x.Name == name && x.GetMethod != null && x.GetMethod.IsStatic && x.GetMethod.IsPublic);
                if (f != null && !f.IsLiteral && m.ReturnType is ByReferenceType refRet && Compatible(refRet.ElementType, f.FieldType)) {
                    RewriteRefGetter(m, f); patchedGet++;
                } else if (f != null && !f.IsLiteral && Compatible(m.ReturnType, f.FieldType)) {
                    RewriteGetter(m, f, null); patchedGet++;
                } else if (p != null && Compatible(m.ReturnType, p.PropertyType)) {
                    RewriteGetter(m, null, p); patchedGet++;
                }
            } else if (m.Name.StartsWith("set_") && m.Parameters.Count == 1 && m.ReturnType.MetadataType == MetadataType.Void) {
                string name = m.Name.Substring(4);
                if (Renamed.TryGetValue(name, out var renamedSet)) name = renamedSet;
                var f = tt.Fields.FirstOrDefault(x => x.Name == name && x.IsStatic && x.IsPublic);
                var p = tt.Properties.FirstOrDefault(x => x.Name == name && x.SetMethod != null && x.SetMethod.IsStatic && x.SetMethod.IsPublic);
                if (f != null && !f.IsLiteral && !f.IsInitOnly && Compatible(m.Parameters[0].ParameterType, f.FieldType)) {
                    RewriteSetter(m, f, null); patchedSet++;
                } else if (p != null && Compatible(m.Parameters[0].ParameterType, p.PropertyType)) {
                    RewriteSetter(m, null, p); patchedSet++;
                }
            }
        }
        foreach (var n in ft.NestedTypes) ProcessType(n);
    }

    static bool SafeType(TypeReference t) {
        if (t == null) return false;
        if (t is ByReferenceType || t is PointerType || t is FunctionPointerType) return false;
        if (t is ArrayType at) return SafeType(at.ElementType);
        if (t is GenericInstanceType git) {
            if (!SafeType(git.ElementType)) return false;
            return git.GenericArguments.All(SafeType);
        }
        if (t is GenericParameter) return false;
        if (t is RequiredModifierType rmt) return SafeType(rmt.ElementType);
        if (t is OptionalModifierType omt) return SafeType(omt.ElementType);
        if (t is TypeDefinition) return t.Module != fac;
        if (t.Scope is ModuleDefinition md && md == fac) return false;
        if (t.Scope is AssemblyNameReference an && an.Name == fac.Assembly.Name.Name) return false;
        if (t.Scope == fac) return false;
        // must not be defined in facade assembly
        return t.Scope == null || t.Scope.Name != fac.Assembly.Name.Name;
    }

    static bool Compatible(TypeReference facadeType, TypeReference tmlType) {
        if (facadeType == null || tmlType == null) return false;
        if (facadeType.FullName != tmlType.FullName) return false;
        if (facadeType.IsValueType != tmlType.IsValueType) return false;
        return SafeType(facadeType);
    }

    static bool TryRewriteArrayGetter(TypeDefinition ft, TypeDefinition tt, MethodDefinition m, GenericInstanceType git) {
        string name = m.Name.Substring(4);
        if (Renamed.TryGetValue(name, out var renamed)) name = renamed;
        var elem = git.GenericArguments[0];
        if (!SafeType(elem) && elem.FullName != "Terraria.DataStructures.WingStats") return false;
        FieldDefinition tf = tt.Fields.FirstOrDefault(x => x.Name == name && x.IsStatic && x.IsPublic && x.FieldType is ArrayType a && a.ElementType.FullName == elem.FullName);
        PropertyDefinition tp = tt.Properties.FirstOrDefault(x => x.Name == name && x.GetMethod != null && x.GetMethod.IsStatic && x.GetMethod.IsPublic && x.GetMethod.ReturnType is ArrayType a && a.ElementType.FullName == elem.FullName);
        if (tf == null && tp == null) return false;
        FieldDefinition backing = null;
        foreach (var ins in m.Body.Instructions) if (ins.OpCode == OpCodes.Ldsflda) { backing = ins.Operand as FieldDefinition; break; }
        if (backing == null) return false;
        var ga = fac.Types.FirstOrDefault(t => t.FullName == "BunnyLoader.Interop.GameArray`1");
        if (ga == null) return false;
        var gaCtor = ga.Methods.FirstOrDefault(x => x.IsConstructor && x.Parameters.Count == 1 && x.Parameters[0].ParameterType.FullName == "System.Array");
        if (gaCtor == null) return false;
        var ctorRef = new MethodReference(".ctor", fac.TypeSystem.Void, git) { HasThis = true };
        foreach (var cp in gaCtor.Parameters) ctorRef.Parameters.Add(new ParameterDefinition(cp.ParameterType));
        ResetBody(m);
        var il = m.Body.GetILProcessor();
        il.Emit(OpCodes.Ldsflda, backing);
        if (tf != null) il.Emit(OpCodes.Ldsfld, fac.ImportReference(tf));
        else il.Emit(OpCodes.Call, fac.ImportReference(tp.GetMethod));
        il.Emit(OpCodes.Call, ctorRef);
        il.Emit(OpCodes.Ldsflda, backing);
        il.Emit(OpCodes.Ret);
        return true;
    }

    static void ResetBody(MethodDefinition m) {
        m.Body.Instructions.Clear(); m.Body.ExceptionHandlers.Clear(); m.Body.Variables.Clear(); m.Body.InitLocals = false; m.Body.MaxStackSize = 8;
    }

    static void RewriteGetter(MethodDefinition m, FieldDefinition f, PropertyDefinition p) {
        ResetBody(m); var il = m.Body.GetILProcessor();
        if (f != null) il.Emit(OpCodes.Ldsfld, fac.ImportReference(f)); else il.Emit(OpCodes.Call, fac.ImportReference(p.GetMethod));
        il.Emit(OpCodes.Ret);
    }

    static void RewriteRefGetter(MethodDefinition m, FieldDefinition f) {
        ResetBody(m); var il = m.Body.GetILProcessor();
        il.Emit(OpCodes.Ldsflda, fac.ImportReference(f));
        il.Emit(OpCodes.Ret);
    }

    static void RewriteSetter(MethodDefinition m, FieldDefinition f, PropertyDefinition p) {
        ResetBody(m); var il = m.Body.GetILProcessor();
        il.Emit(OpCodes.Ldarg_0);
        if (f != null) il.Emit(OpCodes.Stsfld, fac.ImportReference(f)); else il.Emit(OpCodes.Call, fac.ImportReference(p.SetMethod));
        il.Emit(OpCodes.Ret);
    }
}
