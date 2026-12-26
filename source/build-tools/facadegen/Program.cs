using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class Gen
{
    static readonly HashSet<string> Kw = new(StringComparer.Ordinal) {
        "abstract","as","base","bool","break","byte","case","catch","char","checked","class","const","continue",
        "decimal","default","delegate","do","double","else","enum","event","explicit","extern","false","finally",
        "fixed","float","for","foreach","goto","if","implicit","in","int","interface","internal","is","lock","long",
        "namespace","new","null","object","operator","out","override","params","private","protected","public",
        "readonly","ref","return","sbyte","sealed","short","sizeof","stackalloc","static","string","struct","switch",
        "this","throw","true","try","typeof","uint","ulong","unchecked","unsafe","ushort","using","virtual","void",
        "volatile","while","add","alias","ascending","async","await","by","descending","dynamic","equals","from","get",
        "global","group","into","join","let","nameof","on","orderby","partial","remove","select","set","unmanaged",
        "value","var","when","where","yield","record","init","required","file","scoped","nint","nuint"
    };

    sealed class Req
    {
        public HashSet<string> FieldNames = new(StringComparer.Ordinal);
        public HashSet<string> MethodNames = new(StringComparer.Ordinal);
        public Dictionary<string, List<(int pcount,int gcount)>> MethodOverloads = new(StringComparer.Ordinal);
    }

    static AssemblyDefinition launcher, tmlAsm, fnaAsm, relLogicAsm;
    static Dictionary<string, TypeDefinition> bunTypes = new(StringComparer.Ordinal);
    static Dictionary<string, TypeDefinition> tmlTypes = new(StringComparer.Ordinal); // tml + fna + relogic
    static Dictionary<string, TypeDefinition> otherTypes = new(StringComparer.Ordinal); // fna + relogic
    static Dictionary<string, Req> reqs = new(StringComparer.Ordinal);
    static HashSet<string> reqTypes = new(StringComparer.Ordinal);
    static HashSet<string> derivedBaseNames = new(StringComparer.Ordinal);
    static HashSet<string> needAllVirtual = new(StringComparer.Ordinal);
    static HashSet<string> modInterfaceNames = new(StringComparer.Ordinal);
    static HashSet<string> needAllInterfaceMethods = new(StringComparer.Ordinal);

    static string AsmOf(TypeReference tr)
    {
        if (tr == null) return "";
        if (tr is TypeSpecification ts) return AsmOf(ts.ElementType);
        if (tr is TypeDefinition td) return td.Module.Assembly.Name.Name;
        if (tr.DeclaringType != null) return AsmOf(tr.DeclaringType);
        return tr.Scope switch
        {
            AssemblyNameReference a => a.Name,
            ModuleDefinition m => m.Assembly.Name.Name,
            _ => "?"
        };
    }

    static string KeyOf(TypeReference tr)
    {
        tr = tr.GetElementType();
        return tr.FullName;
    }

    static bool IsBun(TypeReference tr) => AsmOf(tr) == "BunnyLoader";

    static void AddTypeDefs(AssemblyDefinition asm, Dictionary<string, TypeDefinition> d)
    {
        void Add(TypeDefinition t) { d[t.FullName] = t; foreach (var n in t.NestedTypes) Add(n); }
        if (asm == null) return;
        foreach (var t in asm.MainModule.Types) Add(t);
    }

    static void RequireType(TypeReference tr)
    {
        if (tr == null) return;
        if (tr is TypeSpecification ts)
        {
            if (tr is GenericInstanceType git) { RequireType(git.ElementType); foreach (var a in git.GenericArguments) RequireType(a); return; }
            RequireType(ts.ElementType); return;
        }
        if (tr is GenericParameter) return;
        if (!IsBun(tr)) return;
        var el = tr.GetElementType();
        if (!reqTypes.Add(el.FullName)) { if (el.DeclaringType != null) RequireType(el.DeclaringType); return; }
        if (el.DeclaringType != null) RequireType(el.DeclaringType);
    }

    static void Visit(TypeReference tr)
    {
        if (tr == null) return;
        if (tr is GenericParameter) return;
        if (tr is GenericInstanceType git) { Visit(git.ElementType); foreach (var a in git.GenericArguments) Visit(a); return; }
        if (tr is TypeSpecification ts) { Visit(ts.ElementType); return; }
        if (IsBun(tr)) RequireType(tr);
    }

    static void AddMethodReq(TypeReference decl, MethodReference m)
    {
        if (m == null) return;
        Visit(m.DeclaringType);
        if (!IsBun(m.DeclaringType)) return;
        var key = KeyOf(m.DeclaringType);
        if (!reqs.TryGetValue(key, out var r)) reqs[key] = r = new Req();
        r.MethodNames.Add(m.Name);
        if (!r.MethodOverloads.TryGetValue(m.Name, out var l)) r.MethodOverloads[m.Name] = l = new();
        if (!l.Any(x => x.pcount == m.Parameters.Count && x.gcount == m.GenericParameters.Count))
            l.Add((m.Parameters.Count, m.GenericParameters.Count));
        Visit(m.ReturnType);
        foreach (var p in m.Parameters) Visit(p.ParameterType);
        Visit(m.DeclaringType);
    }

    static void AddFieldReq(TypeReference decl, FieldReference f)
    {
        Visit(f.DeclaringType);
        if (!IsBun(f.DeclaringType)) return;
        var key = KeyOf(f.DeclaringType);
        if (!reqs.TryGetValue(key, out var r)) reqs[key] = r = new Req();
        r.FieldNames.Add(f.Name);
        Visit(f.FieldType);
    }

    static void AddMemberRef(MemberReference mr)
    {
        if (mr is MethodReference m) AddMethodReq(m.DeclaringType, m);
        else if (mr is FieldReference f) AddFieldReq(f.DeclaringType, f);
        else Visit(mr.DeclaringType);
    }

    static void AddModType(TypeDefinition t)
    {
        if (t == null) return;
        Visit(t.BaseType);
        if (t.BaseType != null && IsBun(t.BaseType)) derivedBaseNames.Add(KeyOf(t.BaseType));
        foreach (var i in t.Interfaces)
        {
            Visit(i.InterfaceType);
            if (IsBun(i.InterfaceType)) { modInterfaceNames.Add(KeyOf(i.InterfaceType)); needAllInterfaceMethods.Add(KeyOf(i.InterfaceType)); }
        }
        foreach (var gp in t.GenericParameters) foreach (var c in gp.Constraints) { Visit(c.ConstraintType); Visit(c.ConstraintType); }
        foreach (var f in t.Fields) Visit(f.FieldType);
        foreach (var p in t.Properties) Visit(p.PropertyType);
        foreach (var e in t.Events) Visit(e.EventType);
        foreach (var m in t.Methods)
        {
            Visit(m.ReturnType);
            foreach (var p in m.Parameters) Visit(p.ParameterType);
            foreach (var gp in m.GenericParameters) foreach (var c in gp.Constraints) Visit(c.ConstraintType);
            if (m.HasBody)
            {
                foreach (var v in m.Body.Variables) Visit(v.VariableType);
                foreach (var eh in m.Body.ExceptionHandlers) Visit(eh.CatchType);
                foreach (var instr in m.Body.Instructions)
                {
                    switch (instr.Operand)
                    {
                        case TypeReference tr: Visit(tr); break;
                        case MethodReference mr: AddMemberRef(mr); break;
                        case FieldReference fr: AddMemberRef(fr); break;
                        case CallSite cs:
                            Visit(cs.ReturnType); foreach (var p in cs.Parameters) Visit(p.ParameterType); break;
                    }
                }
            }
        }
        foreach (var n in t.NestedTypes) AddModType(n);
    }

    static MethodDefinition? FindOverload(TypeDefinition td, MethodReference mr)
    {
        if (mr is not MethodReference m) return null;
        foreach (var md in td.Methods)
        {
            if (md.Name != m.Name) continue;
            if (md.Parameters.Count != m.Parameters.Count) continue;
            if (md.GenericParameters.Count != m.GenericParameters.Count) continue;
            return md;
        }
        return null;
    }

    static IEnumerable<TypeDefinition> BaseChainLauncher(string fullName)
    {
        var seen = new HashSet<string>();
        var cur = fullName;
        while (cur != null && seen.Add(cur))
        {
            if (!bunTypes.TryGetValue(cur, out var td)) yield break;
            yield return td;
            var bt = td.BaseType?.GetElementType();
            if (bt == null || !IsBun(bt) || bt.FullName.StartsWith("System.")) yield break;
            cur = bt.FullName;
        }
    }

    static void ComputeBaseClosure()
    {
        var queue = new Queue<string>(derivedBaseNames);
        while (queue.Count > 0)
        {
            var fn = queue.Dequeue();
            foreach (var td in BaseChainLauncher(fn))
            {
                if (needAllVirtual.Add(td.FullName)) { RequireType(td); }
                var bt = td.BaseType;
                if (bt != null && IsBun(bt)) { Visit(bt); queue.Enqueue(KeyOf(bt)); }
            }
        }
        foreach (var ifn in modInterfaceNames.ToList())
        {
            var queue2 = new Queue<string>(new[] { ifn });
            while (queue2.Count > 0)
            {
                var fn = queue2.Dequeue();
                if (!bunTypes.TryGetValue(fn, out var td)) continue;
                RequireType(td);
                needAllInterfaceMethods.Add(fn);
                var bt = td.BaseType;
                if (bt != null && IsBun(bt)) { Visit(bt); queue2.Enqueue(KeyOf(bt)); }
            }
        }
    }

    static bool IsClass(TypeDefinition t) => t.IsClass && !t.IsValueType && !t.IsInterface;
    static bool IsStaticClass(TypeDefinition t) => t.IsClass && t.IsAbstract && t.IsSealed;
    static bool IsVisibleType(TypeDefinition t) => t.IsPublic || t.IsNestedPublic;
    static bool IsRecordType(TypeDefinition t) => t.Methods.Any(m => m.Name == "<Clone>$") || t.Properties.Any(p => p.Name == "EqualityContract");
    static bool IsDelegate(TypeDefinition t) => t.BaseType != null && t.BaseType.GetElementType().FullName == "System.MulticastDelegate";

    static bool HasAccessibleParameterlessCtor(TypeDefinition t)
    {
        for (var cur = t; cur != null; cur = cur.BaseType?.GetElementType() is TypeReference bt && tmlTypes.TryGetValue(bt.FullName, out var b) ? b : null)
        {
            foreach (var m in cur.Methods)
                if (m.IsConstructor && !m.IsStatic && m.Parameters.Count == 0 && (m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly))
                    return true;
            if (!(cur.BaseType?.GetElementType() is TypeReference nb)) break;
            if (nb.FullName == "System.Object") return true;
            if (!tmlTypes.TryGetValue(nb.FullName, out var nbdef)) break;
            cur = nbdef;
        }
        return false;
    }

    static string CId(string name)
    {
        int tick = name.IndexOf('`');
        if (tick >= 0) name = name.Substring(0, tick);
        if (name.Length == 0) return "_";
        var sb = new StringBuilder();
        foreach (var ch in name) sb.Append(char.IsLetterOrDigit(ch) || ch == '_' ? ch : '_');
        name = sb.ToString();
        if (char.IsDigit(name[0])) name = "_" + name;
        return Kw.Contains(name) ? "@" + name : name;
    }

    static string NamespaceOf(TypeReference tr)
    {
        while (tr.DeclaringType != null) tr = tr.DeclaringType;
        return tr.Namespace ?? "";
    }

    static string RawFullName(TypeReference tr)
    {
        if (tr.DeclaringType != null) return RawFullName(tr.DeclaringType) + "." + CId(tr.Name);
        var ns = string.IsNullOrEmpty(tr.Namespace) ? "" : string.Join(".", tr.Namespace.Split('.').Select(CId)) + ".";
        return ns + CId(tr.Name);
    }

    static string TypeName(TypeReference tr, Dictionary<GenericParameter, string> gmap)
    {
        if (tr == null) return "void";
        if (tr is GenericParameter gp) return gmap.TryGetValue(gp, out var n) ? n : (gp.Type == GenericParameterType.Method ? "M" : "T") + gp.Position;
        if (tr is ArrayType at) return TypeName(at.ElementType, gmap) + "[" + new string(',', at.Rank - 1) + "]";
        if (tr is PointerType pt) return TypeName(pt.ElementType, gmap) + "*";
        if (tr is ByReferenceType brt) return "ref " + TypeName(brt.ElementType, gmap);
        if (tr is RequiredModifierType rmt) return TypeName(rmt.ElementType, gmap);
        if (tr is OptionalModifierType omt) return TypeName(omt.ElementType, gmap);
        if (tr is PinnedType pin) return TypeName(pin.ElementType, gmap);
        if (tr is FunctionPointerType fpt)
        {
            var ret = TypeName(fpt.ReturnType, gmap);
            var ps = string.Join(", ", fpt.Parameters.Select(p => TypeName(p.ParameterType, gmap)));
            return "delegate* unmanaged<" + (string.IsNullOrEmpty(ps) ? "" : ps + ", ") + ret + ">";
        }
        if (tr is GenericInstanceType git)
        {
            return GenericInstanceName(git, gmap);
        }
        if (tr.FullName == "System.Void") return "void";
        return BareTypeName(tr, gmap);
    }

    static string GenericInstanceName(GenericInstanceType git, Dictionary<GenericParameter, string> gmap)
    {
        var el = git.ElementType;
        var args = git.GenericArguments;
        var decl = el.DeclaringType;
        if (decl != null)
        {
            string parent;
            int consumed = 0;
            if (decl is GenericInstanceType dgi)
            {
                parent = GenericInstanceName(dgi, gmap);
                consumed = dgi.GenericArguments.Count;
            }
            else
            {
                parent = BareTypeName(decl, gmap);
                int dcount = decl.GenericParameters.Count;
                if (dcount > 0 && args.Count >= dcount)
                {
                    parent += "<" + string.Join(", ", Enumerable.Range(0, dcount).Select(i => TypeName(args[i], gmap))) + ">";
                    consumed = dcount;
                }
            }
            string own = "";
            int n = el.GenericParameters.Count;
            if (n > 0 && args.Count >= consumed + n)
                own = "<" + string.Join(", ", Enumerable.Range(consumed, n).Select(i => TypeName(args[i], gmap))) + ">";
            return parent + "." + CId(el.Name) + own;
        }
        return BareTypeName(el, gmap) + "<" + string.Join(", ", args.Select(a => TypeName(a, gmap))) + ">";
    }

    static string BareTypeName(TypeReference tr, Dictionary<GenericParameter, string> gmap)
    {
        string raw = RawFullName(tr);
        string asm = AsmOf(tr);
        string prefix = asm switch
        {
            "tModLoader" => "tml::",
            "FNA" => "fna::",
            "ReLogic" => "relogic::",
            _ => "global::"
        };
        // If raw name collides with a generic parameter name? Generic parameters handled above.
        return prefix + raw;
    }

    static string TypeNameTL(TypeReference tr, Dictionary<GenericParameter,string> gmap, bool forceTml = true)
    {
        return TypeName(tr, gmap);
    }

    static string KeyType(TypeReference tr)
    {
        if (tr is GenericParameter gp) return (gp.Type == GenericParameterType.Method ? "!!" : "!") + gp.Position;
        if (tr is GenericInstanceType git) return KeyType(git.ElementType) + "<" + string.Join(",", git.GenericArguments.Select(KeyType)) + ">";
        if (tr is ArrayType at) return KeyType(at.ElementType) + "[" + at.Rank + "]";
        if (tr is ByReferenceType brt) return "&" + KeyType(brt.ElementType);
        if (tr is PointerType pt) return "*" + KeyType(pt.ElementType);
        if (tr is RequiredModifierType rmt) return KeyType(rmt.ElementType);
        if (tr is OptionalModifierType omt) return KeyType(omt.ElementType);
        if (tr is TypeSpecification ts) return KeyType(ts.ElementType);
        string fn = tr.FullName;
        if (fn.StartsWith("System.")) return "S:" + fn;
        return "N:" + fn;
    }

    static bool SignatureOnlyBcl(MethodDefinition m)
    {
        if (!KeyType(m.ReturnType).StartsWith("S:")) return false;
        foreach (var p in m.Parameters) if (!KeyType(p.ParameterType).StartsWith("S:")) return false;
        return true;
    }

    static bool IsBclSig(TypeReference tr)
    {
        tr = UnwrapMods(tr);
        if (tr is GenericParameter) return true;
        if (tr is GenericInstanceType git) return IsBclSig(git.ElementType) && git.GenericArguments.All(IsBclSig);
        if (tr is ArrayType at) return IsBclSig(at.ElementType);
        if (tr is ByReferenceType brt) return IsBclSig(brt.ElementType);
        if (tr is PointerType pt) return IsBclSig(pt.ElementType);
        return tr.FullName.StartsWith("System.");
    }

    static TypeReference UnwrapMods(TypeReference tr)
    {
        while (tr is RequiredModifierType r) tr = r.ElementType;
        while (tr is OptionalModifierType o) tr = o.ElementType;
        return tr;
    }

    static string MethodSigKey(MethodDefinition m, bool bclOnly)
    {
        if (bclOnly && !SignatureOnlyBcl(m)) return null;
        var ret = m.ReturnType;
        var key = (m.IsStatic ? "static " : "inst ") + m.GenericParameters.Count + ":" + KeyType(ret) + "(" + string.Join(",", m.Parameters.Select(p => KeyType(p.ParameterType))) + ")";
        return key;
    }

    static bool SharedTypePair(TypeReference a, TypeReference b)
    {
        a = UnwrapMods(a); b = UnwrapMods(b);
        if (a is GenericParameter ga && b is GenericParameter gb) return ga.Position == gb.Position && ga.Type == gb.Type;
        if (a is GenericParameter || b is GenericParameter) return false;
        if (a is GenericInstanceType || b is GenericInstanceType)
        {
            if (a is not GenericInstanceType ga2 || b is not GenericInstanceType gb2) return false;
            if (!SharedTypePair(ga2.ElementType, gb2.ElementType)) return false;
            if (ga2.GenericArguments.Count != gb2.GenericArguments.Count) return false;
            for (int i = 0; i < ga2.GenericArguments.Count; i++)
                if (!SharedTypePair(ga2.GenericArguments[i], gb2.GenericArguments[i])) return false;
            return true;
        }
        if (a is ArrayType aa || b is ArrayType ab)
        {
            if (a is not ArrayType aa2 || b is not ArrayType ab2) return false;
            return aa2.Rank == ab2.Rank && SharedTypePair(aa2.ElementType, ab2.ElementType);
        }
        if (a is ByReferenceType || b is ByReferenceType)
        {
            if (a is not ByReferenceType ba || b is not ByReferenceType bb) return false;
            return SharedTypePair(ba.ElementType, bb.ElementType);
        }
        if (a is PointerType || b is PointerType)
        {
            if (a is not PointerType pa || b is not PointerType pb) return false;
            return SharedTypePair(pa.ElementType, pb.ElementType);
        }
        if (a is TypeSpecification || b is TypeSpecification)
        {
            if (a is not TypeSpecification tsa || b is not TypeSpecification tsb) return false;
            return SharedTypePair(tsa.ElementType, tsb.ElementType);
        }
        if (a.FullName != b.FullName) return false;
        string asma = AsmOf(a), asmb = AsmOf(b);
        if (a.FullName.StartsWith("System.")) return true;
        return asma == asmb;
    }

    static bool HasTmlAbstractConflict(TypeDefinition bunType, TypeDefinition tmlType)
    {
        // collect the effective abstract instance methods of the tml counterpart chain
        var chain = new List<TypeDefinition>();
        var cur = tmlType;
        while (cur != null)
        {
            chain.Add(cur);
            var bt = cur.BaseType?.GetElementType();
            cur = bt != null && tmlTypes.TryGetValue(bt.FullName, out var nb) ? nb : null;
        }
        var abstracts = new Dictionary<string, MethodDefinition>(StringComparer.Ordinal);
        for (int i = chain.Count - 1; i >= 0; i--)
        {
            foreach (var m in chain[i].Methods)
            {
                if (m.IsConstructor || m.IsStatic) continue;
                string key = TmlSigKey(m);
                if (m.IsAbstract) abstracts[key] = m;
                else if (m.IsVirtual) abstracts.Remove(key);
            }
        }
        if (abstracts.Count == 0) return false;
        // candidates: virtual methods in the launcher chain of this type
        var cands = new List<MethodDefinition>();
        foreach (var lt in BaseChainLauncher(bunType.FullName))
            foreach (var m in lt.Methods)
                if (!m.IsConstructor && !m.IsStatic && m.IsVirtual) cands.Add(m);
        foreach (var am in abstracts.Values)
        {
            foreach (var fm in cands)
            {
                if (am.Name != fm.Name || am.GenericParameters.Count != fm.GenericParameters.Count || am.Parameters.Count != fm.Parameters.Count) continue;
                bool shared = SharedTypePair(am.ReturnType, fm.ReturnType) && am.Parameters.Zip(fm.Parameters).All(z => SharedTypePair(z.First.ParameterType, z.Second.ParameterType));
                if (!shared) return true;
            }
        }
        return false;
    }

    static bool CanInheritTml(TypeDefinition t)
    {
        if (!tmlTypes.TryGetValue(t.FullName, out var tt) || !IsClass(tt) || tt.IsSealed || IsStaticClass(tt)
            || IsRecordType(tt) || !IsVisibleType(tt) || t.GenericParameters.Count != 0 || tt.GenericParameters.Count != 0
            || !HasAccessibleCtor(tt))
            return false;
        if (HasTmlAbstractConflict(t, tt)) return false;
        return true;
    }

    static bool HasAccessibleCtor(TypeDefinition t)
        => t.Methods.Any(m => m.IsConstructor && !m.IsStatic && (m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly));

    static string BaseCtorCall(TypeDefinition t, bool outInheritTml, MethodDefinition? derivedCtor, Dictionary<GenericParameter,string> cmap)
    {
        TypeDefinition? baseDef = outInheritTml
            ? (tmlTypes.TryGetValue(t.FullName, out var tb) ? tb : null)
            : FacadeBaseDef(t);
        if (baseDef == null) return " : base()";
        var bmap = new Dictionary<GenericParameter,string>();
        if (t.BaseType is GenericInstanceType bgit && bgit.ElementType is not null
            && bgit.ElementType.GetElementType() is TypeReference && !outInheritTml)
        {
            var be = t.BaseType.GetElementType();
            if (bunTypes.TryGetValue(be.FullName, out var eb) && eb.GenericParameters.Count == bgit.GenericArguments.Count)
                for (int i = 0; i < eb.GenericParameters.Count; i++) bmap[eb.GenericParameters[i]] = TypeName(bgit.GenericArguments[i], cmap);
        }
        if (bmap.Count == 0 && baseDef.GenericParameters.Count > 0)
            for (int i = 0; i < baseDef.GenericParameters.Count; i++) bmap[baseDef.GenericParameters[i]] = "T" + i;
        List<MethodDefinition> ctors;
        if (outInheritTml) ctors = baseDef.Methods.Where(m => m.IsConstructor && !m.IsStatic && (m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly)).ToList();
        else ctors = SelectCtors(baseDef).ToList();
        if (ctors.Count == 0) return outInheritTml ? " : base()" : " : base()";
        var zero = ctors.FirstOrDefault(c => c.Parameters.Count == 0);
        if (zero != null) return " : base()";
        var ok = ctors.Where(c => c.Parameters.All(p => UnwrapMods(p.ParameterType) is not ByReferenceType))
                      .OrderBy(c => c.Parameters.Count).FirstOrDefault();
        if (ok == null) return " : base()";
        var args = new List<string>();
        for (int bi = 0; bi < ok.Parameters.Count; bi++)
        {
            var bp = ok.Parameters[bi];
            string btype = TypeName(UnwrapMods(bp.ParameterType), bmap);
            string? pass = null;
            if (derivedCtor != null)
            {
                foreach (var dp in derivedCtor.Parameters)
                {
                    string dtype = TypeName(UnwrapMods(dp.ParameterType), cmap);
                    if (dtype == btype && string.Equals(dp.Name.TrimStart('@'), bp.Name.TrimStart('@'), StringComparison.OrdinalIgnoreCase)) { pass = ParamName(dp, derivedCtor.Parameters.IndexOf(dp)); break; }
                }
                if (pass == null)
                {
                    foreach (var dp in derivedCtor.Parameters)
                    {
                        string dtype = TypeName(UnwrapMods(dp.ParameterType), cmap);
                        if (dtype == btype) { pass = ParamName(dp, derivedCtor.Parameters.IndexOf(dp)); break; }
                    }
                }
            }
            args.Add("(" + btype + ")" + (pass ?? "default!"));
        }
        return " : base(" + string.Join(", ", args) + ")";
    }

    static TypeDefinition? FacadeBaseDef(TypeDefinition t)
    {
        var bt = t.BaseType;
        if (bt == null || !IsBun(bt)) return null;
        var el = bt.GetElementType();
        if (el.FullName == "System.Object") return null;
        if (bunTypes.TryGetValue(el.FullName, out var bdef) && IsClass(bdef) && !IsStaticClass(bdef)) return bdef;
        return null;
    }

    static TypeDefinition? NextTmlBase(TypeDefinition t)
    {
        var bt = t.BaseType?.GetElementType();
        return bt != null && tmlTypes.TryGetValue(bt.FullName, out var td) ? td : null;
    }

    static IEnumerable<TypeDefinition> SelfAndTmlBaseChain(TypeDefinition t)
    {
        var seen = new HashSet<string>();
        var cur = t;
        while (cur != null && seen.Add(cur.FullName))
        {
            yield return cur;
            var next = NextTmlBase(cur);
            if (next == null || next.FullName == "System.Object") yield break;
            cur = next;
        }
    }

    static IEnumerable<TypeDefinition> InheritedTmlChain(TypeDefinition t)
    {
        if (!IsClass(t)) yield break;
        if (CanInheritTml(t) && tmlTypes.TryGetValue(t.FullName, out var td))
        {
            foreach (var d in SelfAndTmlBaseChain(td)) yield return d;
            yield break;
        }
        var fb = FacadeBaseDef(t);
        if (fb != null)
            foreach (var d in InheritedTmlChain(fb)) yield return d;
    }

    static string IdentKey(TypeReference tr)
    {
        tr = UnwrapMods(tr);
        if (tr is GenericParameter gp) return (gp.Type == GenericParameterType.Method ? "!!" : "!") + gp.Position;
        if (tr is GenericInstanceType git) return IdentKey(git.ElementType) + "<" + string.Join(",", git.GenericArguments.Select(IdentKey)) + ">";
        if (tr is ArrayType at) return IdentKey(at.ElementType) + "[" + at.Rank + "]";
        if (tr is ByReferenceType brt) return "&" + IdentKey(brt.ElementType);
        if (tr is PointerType pt) return "*" + IdentKey(pt.ElementType);
        if (tr is TypeSpecification ts) return IdentKey(ts.ElementType);
        var fn = tr.FullName;
        if (fn.StartsWith("System.")) return "S:" + fn;
        return AsmOf(tr) + ":" + fn;
    }

    static string ParamIdent(MethodDefinition m)
        => string.Join(",", m.Parameters.Select(p => IdentKey(p.ParameterType)));

    static string TmlSigKey(MethodDefinition m)
        => m.Name + "|" + m.GenericParameters.Count + "|" + ParamIdent(m);

    static bool IsSharedTypeRef(TypeReference tr)
    {
        tr = UnwrapMods(tr);
        if (tr == null) return true;
        if (tr is GenericParameter) return true;
        if (tr is GenericInstanceType git) return IsSharedTypeRef(git.ElementType) && git.GenericArguments.All(IsSharedTypeRef);
        if (tr is ArrayType at) return IsSharedTypeRef(at.ElementType);
        if (tr is ByReferenceType brt) return IsSharedTypeRef(brt.ElementType);
        if (tr is PointerType pt) return IsSharedTypeRef(pt.ElementType);
        if (tr is TypeSpecification ts) return IsSharedTypeRef(ts.ElementType);
        var fn = tr.FullName;
        if (fn.StartsWith("System.")) return true;
        var asm = AsmOf(tr);
        return asm != "BunnyLoader" && asm != "tModLoader";
    }

    static bool IsSharedSignature(MethodDefinition m)
        => IsSharedTypeRef(m.ReturnType) && m.Parameters.All(p => IsSharedTypeRef(p.ParameterType));
    static bool HasInterfaceGenericConstraints(MethodDefinition tm)
    {
        foreach (var gp in tm.GenericParameters)
            foreach (var c in gp.Constraints) {
                var ct = UnwrapMods(c.ConstraintType);
                if (ct is GenericParameter) continue;
                if (ct is GenericInstanceType git) ct = git.ElementType;
                if (ct.FullName.StartsWith("System.")) continue;
                var td = ct.Resolve();
                if (td == null || td.IsInterface) return true;
            }
        return false;
    }


    // Signature shape restricted to BCL/generic types, where calling a tml static method directly is safe.
    static string? StaticFwdShape(TypeReference tr)
    {
        tr = UnwrapMods(tr);
        if (tr is GenericParameter gp) return (gp.Type == GenericParameterType.Method ? "!!" : "!") + gp.Position;
        if (tr is GenericInstanceType git) {
            var e = StaticFwdShape(git.ElementType); if (e == null) return null;
            var args = new List<string>();
            foreach (var a in git.GenericArguments) { var sa = StaticFwdShape(a); if (sa == null) return null; args.Add(sa); }
            return e + "<" + string.Join(",", args) + ">";
        }
        if (tr is ArrayType at) { var ae = StaticFwdShape(at.ElementType); return ae == null ? null : ae + "[" + at.Rank + "]"; }
        if (tr is ByReferenceType || tr is PointerType || tr is FunctionPointerType) return null;
        if (tr is TypeSpecification ts) return StaticFwdShape(ts.ElementType);
        if (tr.FullName.StartsWith("System.")) return "S:" + tr.FullName;
        return null;
    }

    static bool StaticFwdSigCompatible(MethodDefinition m, MethodDefinition tm)
    {
        if (m.Name != tm.Name || m.IsStatic != tm.IsStatic || tm.IsStatic != true) return false;
        if (m.GenericParameters.Count != tm.GenericParameters.Count || m.Parameters.Count != tm.Parameters.Count) return false;
        if (!StaticFwdSigCompatibleNoName(m, tm)) return false;
        return true;
    }

    static bool StaticFwdSigCompatibleNoName(MethodDefinition m, MethodDefinition tm)
    {
        var mr = StaticFwdShape(m.ReturnType);
        if (mr == null || mr != StaticFwdShape(tm.ReturnType)) return false;
        for (int i = 0; i < m.Parameters.Count; i++)
        {
            var a = StaticFwdShape(m.Parameters[i].ParameterType);
            if (a == null || a != StaticFwdShape(tm.Parameters[i].ParameterType)) return false;
        }
        return true;
    }

    static MethodDefinition? FindInheritedTmlMatch(TypeDefinition t, MethodDefinition m)
    {
        foreach (var baseT in InheritedTmlChain(t))
        {
            foreach (var bm in baseT.Methods)
            {
                if (bm.Name != m.Name) continue;
                if (bm.GenericParameters.Count != m.GenericParameters.Count || bm.Parameters.Count != m.Parameters.Count) continue;
                if (ParamIdent(bm) == ParamIdent(m)) return bm;
            }
        }
        return null;
    }

    static MethodDefinition? FindFacadeBaseMethod(TypeDefinition t, MethodDefinition m)
    {
        foreach (var baseT in BaseChainLauncher(t.FullName).Skip(1))
        {
            foreach (var bm in baseT.Methods)
            {
                if (bm.Name != m.Name || bm.IsStatic != m.IsStatic) continue;
                if (bm.Parameters.Count != m.Parameters.Count || bm.GenericParameters.Count != m.GenericParameters.Count) continue;
                if (KeySigAny(bm) == KeySigAny(m)) return bm;
            }
        }
        return null;
    }

    static string KeySigAny(MethodDefinition m)
        => (m.IsStatic ? "s" : "i") + ":" + KeyType(m.ReturnType) + "(" + string.Join(",", m.Parameters.Select(p => KeyType(p.ParameterType))) + ")";

    static string? BaseTypeFor(TypeDefinition t, out bool outInheritTml, Dictionary<GenericParameter,string>? gmap)
    {
        outInheritTml = false;
        if (!IsClass(t) || IsStaticClass(t)) return null;
        // Prefer the tMirror (tml) counterpart so the facade inherits the real tModLoader base.
        if (CanInheritTml(t))
        {
            outInheritTml = true;
            return "tml::" + RawFullName(tmlTypes[t.FullName]);
        }
        // Fall back to another facade class when there is no usable tml counterpart.
        var bt = t.BaseType;
        if (bt != null && IsBun(bt) && bt.GetElementType().FullName != "System.Object")
        {
            var fb = FacadeBaseDef(t);
            if (fb != null) return TypeName(bt, gmap ?? new());
        }
        return null;
    }

    static string? TmlCounterpart(TypeDefinition t)
    {
        if (tmlTypes.TryGetValue(t.FullName, out var tt)) return "tml::" + RawFullName(tt);
        return null;
    }

    static IEnumerable<MethodDefinition> SelectMethods(TypeDefinition t)
    {
        if (t.IsEnum || IsDelegate(t)) yield break;
        var req = reqs.TryGetValue(t.FullName, out var r) ? r : null;
        var selected = new HashSet<MethodDefinition>();
        if (t.IsInterface)
        {
            foreach (var m in t.Methods) if (m.Name != ".ctor" && m.Name != ".cctor") { selected.Add(m); }
        }
        foreach (var m in t.Methods)
        {
            if (m.Name == ".ctor" || m.Name == ".cctor") continue;
            bool sel = false;
            if (needAllVirtual.Contains(t.FullName) && (m.IsVirtual || m.IsAbstract)) sel = true;
            if (req != null && req.MethodOverloads.TryGetValue(m.Name, out var list))
                foreach (var (pc, gc) in list) if (pc == m.Parameters.Count && gc == m.GenericParameters.Count) { sel = true; break; }
            if (sel) selected.Add(m);
        }
        foreach (var m in selected) yield return m;
    }

    static IEnumerable<MethodDefinition> SelectCtors(TypeDefinition t)
    {
        if (t.IsEnum || IsDelegate(t) || t.IsInterface || IsStaticClass(t)) yield break;
        foreach (var m in t.Methods)
        {
            if (!m.IsConstructor || m.IsStatic) continue;
            if (!(m.IsPublic || m.IsFamily || m.IsFamilyOrAssembly)) continue;
            if (t.IsValueType && m.Parameters.Count == 0) continue;
            yield return m;
        }
    }

    static IEnumerable<FieldDefinition> SelectFields(TypeDefinition t)
    {
        var req = reqs.TryGetValue(t.FullName, out var r) ? r : null;
        var seen = new HashSet<string>();
        foreach (var f in t.Fields)
        {
            if (f.Name == "value__") continue;
            bool sel = false;
            if (t.IsValueType && !t.IsEnum && !f.IsStatic && f.IsPublic) sel = true; // public fields of structs
            if (req != null && req.FieldNames.Contains(f.Name)) sel = true;
            if (sel && seen.Add(f.Name)) yield return f;
        }
    }

    static string MethodKey(MethodDefinition m, Dictionary<GenericParameter,string> map)
        => m.Name + "|" + m.GenericParameters.Count + "|" + string.Join(",", m.Parameters.Select(p => TypeName(p.ParameterType, map)));

    static string MethodGenericParams(MethodDefinition m, Dictionary<GenericParameter,string> gmap, string prefix)
    {
        if (m.GenericParameters.Count == 0) return "";
        var parts = new List<string>();
        for (int i = 0; i < m.GenericParameters.Count; i++)
        {
            var gp = m.GenericParameters[i];
            string n = prefix + i;
            gmap[gp] = n;
            parts.Add(n);
        }
        return "<" + string.Join(", ", parts) + ">";
    }

    static string MethodConstraintClauses(MethodDefinition m, Dictionary<GenericParameter,string> gmap)
    {
        if (m.GenericParameters.Count == 0) return "";
        var list = new List<string>();
        foreach (var gp in m.GenericParameters)
        {
            var parts = new List<string>();
            if ((gp.Attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0) parts.Add("class");
            if ((gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) parts.Add("struct");
            foreach (var c in gp.Constraints) { var ct = ConstraintTypeName(c.ConstraintType, gmap, true); if (ct is "global::System.ValueType" or "global::System.Enum" or "global::System.Delegate" or "global::System.MulticastDelegate" or "global::System.Object" or "global::System.Array") continue; parts.Add(ct); }
            if ((gp.Attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0 && (gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) == 0) parts.Add("new()");
            if (parts.Count > 0) list.Add($"{gmap[gp]} : {string.Join(", ", parts)}");
        }
        return list.Count == 0 ? "" : " where " + string.Join(" where ", list);
    }

    static string GenConstraints(GenericParameter gp, Dictionary<GenericParameter,string> gmap)
    {
        var parts = new List<string>();
        if ((gp.Attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0) parts.Add("class");
        if ((gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) parts.Add("struct");
        foreach (var c in gp.Constraints) { var ct = ConstraintTypeName(c.ConstraintType, gmap); if (ct is "global::System.ValueType" or "global::System.Enum" or "global::System.Delegate" or "global::System.MulticastDelegate" or "global::System.Object" or "global::System.Array") continue; parts.Add(ct); }
        if ((gp.Attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0 && (gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) == 0) parts.Add("new()");
        return parts.Count == 0 ? "" : " where " + gp.Name.Replace("`","") + " : " + string.Join(", ", parts);
    }

    static string ConstraintTypeName(TypeReference tr, Dictionary<GenericParameter,string> gmap, bool mustSatisfyTml = false)
    {
        tr = UnwrapMods(tr);
        if (tr is GenericParameter) return TypeName(tr, gmap);
        if (tr is GenericInstanceType git)
            return ConstraintTypeName(git.ElementType, gmap, mustSatisfyTml) + "<" + string.Join(", ", git.GenericArguments.Select(a => ConstraintTypeName(a, gmap))) + ">";
        if (tr is ArrayType at) return ConstraintTypeName(at.ElementType, gmap) + "[" + new string(',', Math.Max(0, at.Rank - 1)) + "]";
        if (tr is ByReferenceType brt) return "ref " + ConstraintTypeName(brt.ElementType, gmap);
        if (tr is PointerType pt) return ConstraintTypeName(pt.ElementType, gmap) + "*";
        var fn = tr.FullName;
        if (AsmOf(tr) == "BunnyLoader" && bunTypes.TryGetValue(fn, out var btd) && tmlTypes.TryGetValue(fn, out var td) && (!mustSatisfyTml || CanInheritTml(btd)))
            return "tml::" + RawFullName(td);
        return TypeName(tr, gmap);
    }

    // constraint clause uses actual param names; need map from T0 to constraint clauses
    static string ConstraintClauses(TypeDefinition t, Dictionary<GenericParameter,string> gmap)
    {
        if (t.IsInterface) return "";
        var partsByGp = new Dictionary<GenericParameter, List<string>>();
        void AddPart(GenericParameter gp, string s)
        {
            if (string.IsNullOrEmpty(s)) return;
            if (s is "global::System.ValueType" or "global::System.Enum" or "global::System.Delegate" or "global::System.MulticastDelegate" or "global::System.Object" or "global::System.Array") return;
            if (!partsByGp[gp].Contains(s)) partsByGp[gp].Add(s);
        }
        foreach (var gp in t.GenericParameters) partsByGp[gp] = new List<string>();
        foreach (var gp in t.GenericParameters)
        {
            if ((gp.Attributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0) AddPart(gp, "class");
            if ((gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0) AddPart(gp, "struct");
            foreach (var c in gp.Constraints) AddPart(gp, ConstraintTypeName(c.ConstraintType, gmap));
            if ((gp.Attributes & GenericParameterAttributes.DefaultConstructorConstraint) != 0 && (gp.Attributes & GenericParameterAttributes.NotNullableValueTypeConstraint) == 0) AddPart(gp, "new()");
        }
        // infer the constraints of tml generic types from tml generic arguments used in existing constraints
        foreach (var gp in t.GenericParameters)
        {
            foreach (var c in gp.Constraints.ToList())
            {
                var ctr = UnwrapMods(c.ConstraintType);
                if (ctr is not GenericInstanceType git) continue;
                var el = git.ElementType;
                TypeDefinition? tdef = null;
                if (AsmOf(el) == "tModLoader") tmlTypes.TryGetValue(el.FullName, out tdef);
                else if (AsmOf(el) == "BunnyLoader" && tmlTypes.TryGetValue(el.FullName, out var cand) && IsClass(cand)) tdef = cand;
                if (tdef == null || tdef.GenericParameters.Count != git.GenericArguments.Count) continue;
                var smap = new Dictionary<GenericParameter,string>();
                for (int i = 0; i < tdef.GenericParameters.Count; i++) smap[tdef.GenericParameters[i]] = TypeName(git.GenericArguments[i], gmap);
                for (int i = 0; i < tdef.GenericParameters.Count; i++)
                {
                    if (git.GenericArguments[i] is not GenericParameter ogp || !partsByGp.ContainsKey(ogp)) continue;
                    foreach (var cc in tdef.GenericParameters[i].Constraints)
                        AddPart(ogp, TypeName(cc.ConstraintType, smap));
                }
            }
        }
        var list = new List<string>();
        foreach (var gp in t.GenericParameters)
        {
            var parts = partsByGp[gp];
            if (parts.Count == 0) continue;
            var ordered = parts.Where(x => x != "new()").ToList();
            if (parts.Contains("new()")) ordered.Add("new()");
            list.Add($"{gmap[gp]} : {string.Join(", ", ordered)}");
        }
        return list.Count == 0 ? "" : " where " + string.Join(" where ", list);
    }

    static string ParamName(ParameterDefinition p, int i) => string.IsNullOrEmpty(p.Name) ? "p" + i : CId(p.Name);

    static string ParamsList(MethodDefinition m, Dictionary<GenericParameter,string> gmap)
    {
        var parts = new List<string>();
        for (int i = 0; i < m.Parameters.Count; i++)
        {
            var p = m.Parameters[i];
            var t = UnwrapMods(p.ParameterType);
            string mod = "";
            if (t is ByReferenceType brt)
            {
                mod = p.IsOut ? "out " : (p.IsIn ? "in " : "ref ");
                t = brt.ElementType;
            }
            parts.Add(mod + TypeName(t, gmap) + " " + ParamName(p, i));
        }
        return string.Join(", ", parts);
    }

    static bool IsReadOnlyRefReturn(TypeReference rt)
    {
        bool inMod = false;
        var t = rt;
        while (t is RequiredModifierType rmt) {
            if (rmt.ModifierType.FullName == "System.Runtime.InteropServices.InAttribute") inMod = true;
            t = rmt.ElementType;
        }
        if (t is ByReferenceType br) {
            if (inMod) return true;
            var e = br.ElementType;
            while (e is RequiredModifierType erm) {
                if (erm.ModifierType.FullName == "System.Runtime.InteropServices.InAttribute") return true;
                e = erm.ElementType;
            }
        }
        return false;
    }

    static string ReturnTypeName(MethodDefinition m, Dictionary<GenericParameter,string> gmap)
    {
        var rt = UnwrapMods(m.ReturnType);
        if (rt is ByReferenceType brt)
        {
            var et = UnwrapMods(brt.ElementType);
            return (IsReadOnlyRefReturn(m.ReturnType) ? "ref readonly " : "ref ") + TypeName(et, gmap);
        }
        return TypeName(rt, gmap);
    }

    static bool IsSystemMapped(TypeReference tr, Dictionary<GenericParameter,string> gmap)
    {
        tr = UnwrapMods(tr);
        if (tr is ByReferenceType brt) return IsSystemMapped(brt.ElementType, gmap);
        if (tr is PointerType pt) return IsSystemMapped(pt.ElementType, gmap);
        if (tr is ArrayType at) return IsSystemMapped(at.ElementType, gmap);
        if (tr is GenericInstanceType git)
            return IsSystemMapped(git.ElementType, gmap) && git.GenericArguments.All(ga => IsSystemMapped(ga, gmap));
        if (tr is GenericParameter gp)
            return gmap.TryGetValue(gp, out var mapped) && (mapped == "void" || mapped.StartsWith("global::System."));
        if (tr.FullName == "System.Void") return true;
        var ns = tr.Namespace ?? "";
        return ns == "System" || ns.StartsWith("System.");
    }

    static bool IsRefReturn(MethodDefinition m) => UnwrapMods(m.ReturnType) is ByReferenceType;

    static string StubBody(MethodDefinition m, Dictionary<GenericParameter,string> gmap, StringBuilder? extraFields, string fieldPrefix, string ownerName, bool isStaticMethod, string? ctorBase = null, Dictionary<string,string>? ctorFieldAssign = null)
    {
        var sb = new StringBuilder();
        if (ctorBase != null) sb.Append(" : base()");
        sb.Append(" { ");
        if (ctorFieldAssign != null)
        {
            foreach (var kv in ctorFieldAssign) sb.Append($"this.{kv.Key} = {kv.Value}; ");
        }
        foreach (var p in m.Parameters)
        {
            if ((UnwrapMods(p.ParameterType) is ByReferenceType) && p.IsOut)
                sb.Append($"{ParamName(p, Array.IndexOf(m.Parameters.ToArray(), p))} = default!; ");
        }
        var ret = UnwrapMods(m.ReturnType);
        if (m.IsConstructor)
        {
            sb.Append("} ");
            return sb.ToString();
        }
        if (ret is ByReferenceType brt)
        {
            var et = UnwrapMods(brt.ElementType);
            var nm = "__stub_" + CId(ownerName) + "_" + m.Name + "_" + (extraFields?.Length ?? 0);
            nm = "__stub" + (Math.Abs((ownerName + ":" + m.Name + ":" + m.Parameters.Count + ":" + (extraFields?.Length ?? 0)).GetHashCode()) % 1000000);
            string ets = TypeName(et, gmap);
            if (isStaticMethod) extraFields?.Append($"\tprivate static {ets} {nm};\n");
            else extraFields?.Append($"\tprivate {ets} {nm};\n");
            sb.Append($"return ref {nm}; }} ");
            return sb.ToString();
        }
        if (ret.FullName == "System.Void") { sb.Append("} "); return sb.ToString(); }
        sb.Append("return default!; } ");
        return sb.ToString();
    }

    static string AccessMethod(MethodDefinition m)
    {
        if (m.IsPublic) return "public";
        if (m.IsFamily) return "protected";
        if (m.IsFamilyOrAssembly) return "protected internal";
        if (m.IsFamilyAndAssembly) return "private protected";
        if (m.IsAssembly) return "internal";
        return "private";
    }

    static string MethodAttrsCSharp(MethodDefinition m, bool isClass, bool baseTml, bool baseFacade, bool overrideAbstractFacade, bool overrideTmlAbstract)
    {
        var sb = new StringBuilder();
        sb.Append(AccessMethod(m));
        if (m.IsStatic) sb.Append(" static");
        if (m.IsAbstract)
        {
            if (m.IsPrivate) sb.Append(" abstract");
            else sb.Append(" abstract");
        }
        else if (overrideTmlAbstract || overrideAbstractFacade)
        {
            sb.Append(" override");
        }
        else if (m.IsVirtual && !m.IsFinal && !m.IsNewSlot)
        {
            sb.Append(" virtual");
        }
        else if (m.IsVirtual && !m.IsFinal) sb.Append(" virtual");
        return sb.ToString().Trim();
    }

    static string TypeDeclAttributes(TypeDefinition t, bool baseTml)
    {
        var parts = new List<string>();
        if (t.IsInterface)
        {
            parts.Add("public");
            if (t.IsAbstract && t.IsSealed) { }
            parts.Add("unsafe");
            parts.Add("interface");
            return string.Join(" ", parts);
        }
        if (t.IsEnum)
        {
            return "public enum";
        }
        if (IsDelegate(t))
        {
            return "public unsafe delegate";
        }
        parts.Add("public");
        if (IsStaticClass(t)) { parts.Add("unsafe"); parts.Add("class"); return string.Join(" ", parts); }
        if (t.IsAbstract) parts.Add("abstract");
        if (t.IsSealed && !t.IsAbstract && !t.IsValueType) parts.Add("sealed");
        parts.Add("unsafe");
        parts.Add(t.IsValueType ? "struct" : "class");
        return string.Join(" ", parts);
    }

    static string TypeGenericParams(TypeDefinition t, Dictionary<GenericParameter,string> gmap, string prefix = "T")
    {
        if (t.GenericParameters.Count == 0) return "";
        var parts = new List<string>();
        for (int i = 0; i < t.GenericParameters.Count; i++)
        {
            var gp = t.GenericParameters[i];
            string n = prefix + i;
            gmap[gp] = n;
            parts.Add(n);
        }
        return "<" + string.Join(", ", parts) + ">";
    }

    static string TypeNameWithOwnParams(TypeDefinition td, Dictionary<GenericParameter,string> outerMap)
    {
        var gmap = new Dictionary<GenericParameter,string>(outerMap);
        string declParams = "";
        if (td.GenericParameters.Count > 0)
        {
            for (int i = 0; i < td.GenericParameters.Count; i++) gmap[td.GenericParameters[i]] = "T" + i;
            declParams = "<" + string.Join(", ", Enumerable.Range(0, td.GenericParameters.Count).Select(i => "T" + i)) + ">";
        }
        string raw = RawFullName(td);
        string asm = AsmOf(td);
        string prefix = asm switch { "tModLoader" => "tml::", "FNA" => "fna::", "ReLogic" => "relogic::", _ => "global::" };
        return prefix + raw + declParams;
    }

    static string BaseForChildren;
    static Dictionary<string, TypeDefinition> emitted = new();
    static StringBuilder warnings = new();
    static Dictionary<string, StringBuilder> Files = new();
    static Dictionary<string, HashSet<string>> tmlImpls = new(StringComparer.Ordinal);
    static Dictionary<string, Dictionary<string, MethodDefinition>> abstractMethodsByType = new(StringComparer.Ordinal);
    static Dictionary<string, HashSet<string>> concreteMethodsByType = new(StringComparer.Ordinal);

    static PropertyDefinition? PropertyForAccessor(MethodDefinition m)
    {
        foreach (var p in m.DeclaringType.Properties)
            if (p.GetMethod == m || p.SetMethod == m) return p;
        return null;
    }

    static void RecordMethod(TypeDefinition t, MethodDefinition m)
    {
        string key = TmlSigKey(m);
        if (m.IsAbstract)
        {
            if (!abstractMethodsByType.TryGetValue(t.FullName, out var d)) abstractMethodsByType[t.FullName] = d = new(StringComparer.Ordinal);
            d[key] = m;
            if (concreteMethodsByType.TryGetValue(t.FullName, out var c0)) c0.Remove(key);
        }
        else
        {
            if (!concreteMethodsByType.TryGetValue(t.FullName, out var c)) concreteMethodsByType[t.FullName] = c = new(StringComparer.Ordinal);
            c.Add(key);
        }
    }

    static void EmitTypeRecursive(TypeDefinition t, string indent, Dictionary<GenericParameter,string> outerGmap, string? outerFullName)
    {
        if (!reqTypes.Contains(t.FullName)) return;
        // avoid duplicate emit
        if (emitted.ContainsKey(t.FullName)) return;
        emitted[t.FullName] = t;

        string ns = NamespaceOf(t);
        if (!Files.TryGetValue(ns, out var file)) Files[ns] = file = new StringBuilder();
        var sb = file;
        var gmap = new Dictionary<GenericParameter,string>(outerGmap);

        if (t.IsEnum)
        {
            sb.Append(indent).Append("public enum ").Append(CId(t.Name)).Append(" : ").Append(TypeName(t.Fields.FirstOrDefault(f => f.Name == "value__")?.FieldType ?? t.Module.TypeSystem.Int32, gmap)).Append(" {\n");
            foreach (var f in t.Fields.Where(f => f.IsStatic && f.HasConstant))
                sb.Append(indent).Append("\t").Append(CId(f.Name)).Append(" = ").Append(Convert.ToString(f.Constant, CultureInfo.InvariantCulture) ?? "0").Append(",\n");
            sb.Append(indent).Append("}\n");
            foreach (var n in t.NestedTypes) EmitTypeRecursive(n, indent + "\t", gmap, t.FullName);
            return;
        }
        if (IsDelegate(t))
        {
            var invoke = t.Methods.FirstOrDefault(m => m.Name == "Invoke");
            string name = CId(t.Name);
            string gp = "";
            if (t.GenericParameters.Count > 0)
            {
                var parts = new List<string>();
                for (int i = 0; i < t.GenericParameters.Count; i++) { var g = t.GenericParameters[i]; string n = "T" + i; gmap[g] = n; parts.Add(n); }
                gp = "<" + string.Join(", ", parts) + ">";
            }
            if (invoke == null) { sb.Append(indent).Append("public delegate void ").Append(name).Append(gp).Append("();\n"); }
            else
            {
                var mg = new Dictionary<GenericParameter,string>(gmap);
                string mps = "";
                if (invoke.GenericParameters.Count > 0)
                {
                    var parts = new List<string>();
                    for (int i = 0; i < invoke.GenericParameters.Count; i++) { var g = invoke.GenericParameters[i]; string n = "M" + i; mg[g] = n; parts.Add(n); }
                    mps = "<" + string.Join(", ", parts) + ">";
                }
                sb.Append(indent).Append("public unsafe delegate ").Append(ReturnTypeName(invoke, mg)).Append(" ").Append(name).Append(gp).Append(mps)
                  .Append("(").Append(ParamsList(invoke, mg)).Append(");\n");
            }
            return;
        }

        bool isClass = t.IsClass && !t.IsValueType;
        bool outInheritTml = false;
        string? baseName = null;
        if (isClass) baseName = BaseTypeFor(t, out outInheritTml, gmap);
        bool baseFacade = false;
        if (baseName != null)
        {
            baseFacade = baseName.StartsWith("global::") && t.BaseType != null && IsBun(t.BaseType);
        }

        // header
        bool isStruct = t.IsValueType && !t.IsEnum;
        if (t.Name.EndsWith("e__FixedBuffer", StringComparison.Ordinal) && t.ClassSize > 0)
            sb.Append(indent).Append("[global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Sequential, Size = ").Append(t.ClassSize).Append(")]\n");
        string decl = TypeDeclAttributes(t, outInheritTml);
        string indent2 = indent + "\t";
        sb.Append(indent).Append(decl).Append(" ").Append(CId(t.Name)).Append(TypeGenericParams(t, gmap));
        if (baseName != null) sb.Append(" : ").Append(baseName);
        // interface bases (BunnyLoader interfaces only)
        var ifaceNames = new List<string>();
        var seenIfaceName = new HashSet<string>();
        foreach (var lt in BaseChainLauncher(t.FullName))
            foreach (var ii in lt.Interfaces)
                if (IsBun(ii.InterfaceType))
                {
                    var nm = TypeName(ii.InterfaceType, gmap);
                    if (seenIfaceName.Add(nm)) { Visit(ii.InterfaceType); ifaceNames.Add(nm); }
                }
        if (t.IsInterface && t.FullName == "Terraria.ModLoader.ILoadable")
        {
            var tmlLoadable = "tml::Terraria.ModLoader.ILoadable";
            if (seenIfaceName.Add(tmlLoadable)) ifaceNames.Insert(0, tmlLoadable);
        }
        if (ifaceNames.Count > 0)
        {
            if (baseName == null) sb.Append(" : ");
            else sb.Append(", ");
            sb.Append(string.Join(", ", ifaceNames));
        }
        sb.Append(ConstraintClauses(t, gmap)).Append(" {\n");
        if (t.IsInterface && t.FullName == "Terraria.ModLoader.ILoadable")
        {
            sb.Append(indent2).Append("void tml::Terraria.ModLoader.ILoadable.Load(tml::Terraria.ModLoader.Mod mod) { this.Load((global::Terraria.ModLoader.Mod)mod); }\n");
            sb.Append(indent2).Append("void tml::Terraria.ModLoader.ILoadable.Unload() { this.Unload(); }\n");
        }

        var memberFields = new List<(string name, string typeName)>();
        var extraFields = new StringBuilder();
        var backingFieldNames = new HashSet<string>();
        var declaredKeys = new HashSet<string>();

        // backing tml field for structs
        string? tmlBackingType = null;
        if (isStruct && tmlTypes.TryGetValue(t.FullName, out var ttStruct) && !IsRecordType(ttStruct) && !IsStaticClass(ttStruct) && IsVisibleType(ttStruct))
        {
            var mg = new Dictionary<GenericParameter,string>();
            // map tml generic params by position to own type params if counts align
            string tn = "tml::" + RawFullName(ttStruct) + (ttStruct.GenericParameters.Count == t.GenericParameters.Count && ttStruct.GenericParameters.Count > 0
                ? "<" + string.Join(", ", Enumerable.Range(0, ttStruct.GenericParameters.Count).Select(i => gmap.TryGetValue(t.GenericParameters[i], out var nm) ? nm : "T" + i)) + ">"
                : "");
            tmlBackingType = tn;
            sb.Append(indent2).Append("private readonly ").Append(tn).Append(" __v;\n");
            sb.Append(indent2).Append("internal ").Append(tn).Append(" __Tml => __v;\n");
            sb.Append(indent2).Append("public ").Append(CId(t.Name)).Append("(").Append(tn).Append(" v) { this.__v = v; }\n");
        }

        // fields
        foreach (var f in SelectFields(t))
        {
            // skip static fields from structs (they may be GameClass etc. if required)
            if (isClass && outInheritTml)
            {
                var baseDef = tmlTypes.TryGetValue(t.FullName, out var td0) ? td0 : null;
                if (baseDef != null && IsBclSig(f.FieldType))
                {
                    bool found = false;
                    for (var cur = baseDef; cur != null; cur = cur.BaseType?.GetElementType() is TypeReference br && tmlTypes.TryGetValue(br.FullName, out var bd) ? bd : null)
                    {
                        if (cur.Fields.Any(bf => bf.Name == f.Name && KeyType(bf.FieldType) == KeyType(f.FieldType))) { found = true; break; }
                        if (cur.BaseType == null) break;
                    }
                    if (found) continue;
                }
            }
            if (t.DeclaringType != null && f.IsStatic) { }
            string prefix = "global::";
            if (f.IsLiteral)
            {
                sb.Append(indent2).Append("public const ").Append(TypeName(f.FieldType, gmap)).Append(" ").Append(CId(f.Name)).Append(" = ").Append(Literal(f.Constant, f.FieldType)).Append(";\n");
            }
            else
            {
                sb.Append(indent2).Append("public ").Append(f.IsStatic ? "static " : "").Append(f.IsInitOnly ? "readonly " : "")
                  .Append(TypeName(f.FieldType, gmap)).Append(" ").Append(CId(f.Name)).Append(";\n");
            }
            memberFields.Add((f.Name, TypeName(f.FieldType, gmap)));
            backingFieldNames.Add(f.Name);
        }

        if (ifaceNames.Any(x => x.EndsWith("BunnyLoader.Interop.IGameObject")))
        {
            bool hasPtr = SelectFields(t).Any(f => f.Name == "Pointer");
            bool hasPtrMethod = SelectMethods(t).Any(x => x.Name == "get_Pointer" && x.Parameters.Count == 0);
            if (!hasPtrMethod)
            {
                sb.Append(indent2).Append("public global::System.IntPtr get_Pointer() { return ").Append(hasPtr ? "Pointer" : "default!").Append("; }\n");
                declaredKeys.Add("get_Pointer|0|");
            }
        }
        // nested types
        foreach (var n in t.NestedTypes) EmitTypeRecursive(n, indent2, gmap, t.FullName);

        // constructors
        if (!t.IsInterface)
        {
            bool anyCtor = false;
            foreach (var c in SelectCtors(t))
            {
                anyCtor = true;
                var cmap = new Dictionary<GenericParameter,string>(gmap);
                // method generic none
                string parms = ParamsList(c, cmap);
                var assigns = new Dictionary<string,string>();
                if (isStruct)
                {
                    for (int i = 0; i < c.Parameters.Count; i++)
                    {
                        var p = c.Parameters[i];
                        var pn = ParamName(p, i);
                        var pt = UnwrapMods(p.ParameterType);
                        var match = memberFields.FirstOrDefault(mf => string.Equals(mf.name, pn.TrimStart('@'), StringComparison.OrdinalIgnoreCase));
                        if (match.name == null) continue;
                        string fieldT = match.typeName;
                        string paramT = TypeName(pt, cmap);
                        if (fieldT == paramT) assigns[match.name] = pn;
                        else if (IsNumericType(UnwrapParamType(pt)) && IsNumericName(fieldT)) assigns[match.name] = "(" + fieldT + ")" + pn;
                    }
                }
                string baseCall = "";
                if (isClass)
                {
                    if (baseName == null || baseName == "global::System.Object") baseCall = "";
                    else baseCall = BaseCtorCall(t, outInheritTml, c, cmap);
                }
                sb.Append(indent2).Append("public ").Append(CId(t.Name)).Append("(").Append(parms).Append(")").Append(baseCall).Append(" { ");
                foreach (var kv in assigns) sb.Append($"this.{kv.Key} = {kv.Value}; ");
                sb.Append("}\n");
            }
            if (!anyCtor && isClass && baseName != null && baseName != "global::System.Object")
            {
                sb.Append(indent2).Append("public ").Append(CId(t.Name)).Append("()")
                  .Append(BaseCtorCall(t, outInheritTml, null, new Dictionary<GenericParameter,string>(gmap))).Append(" { }\n");
            }
        }

        // methods
        var emittedSigs = new HashSet<string>(StringComparer.Ordinal);
        var emittedProps = new HashSet<string>(StringComparer.Ordinal);
        foreach (var m in SelectMethods(t))
        {
            if (m.IsConstructor) continue;
            if (m.Name == "Finalize") continue;
            if (m.Name.Contains('.')) continue; // explicit interface implementations handled by interface stub pass

            // facade base method handling (only when the C# base is a facade class, not tml)
            var fbm = isClass && !outInheritTml ? FindFacadeBaseMethod(t, m) : null;
            bool overrideAbstractFacade = false;
            if (fbm != null)
            {
                if (fbm.IsAbstract && !m.IsAbstract) overrideAbstractFacade = true;
                else if (!fbm.IsAbstract) continue; // inherit facade implementation
            }

            // tml counterpart method handling
            MethodDefinition? bm = null;
            bool overrideTml = false;
            bool hideTml = false;
            bool skipMethod = false;
            if (isClass)
            {
                bm = FindInheritedTmlMatch(t, m);
                if (bm != null)
                {
                    bool sameRet = IdentKey(bm.ReturnType) == IdentKey(m.ReturnType);
                    bool shared = IsSharedSignature(m);
                    bool canOverride = bm.IsStatic == m.IsStatic && sameRet && shared
                                       && (bm.IsAbstract || (bm.IsVirtual && !bm.IsFinal));
                    if (bm.IsAbstract)
                    {
                        if (canOverride) overrideTml = true;
                        else skipMethod = true; // handled by the missing-abstract override stub pass
                    }
                    else if (canOverride)
                    {
                        skipMethod = true; // inherit the tml base implementation
                    }
                    else if (!(m.IsVirtual && !m.IsFinal) && sameRet && shared)
                    {
                        skipMethod = true; // neither side overridable and shared signature: inherit tml implementation
                    }
                    else
                    {
                        hideTml = true;
                    }
                }
            }
            if (skipMethod) continue;
            if (m.IsSetter && m.Name.StartsWith("set_") && emittedProps.Contains(m.Name.Substring(4)))
            {
                RecordMethod(t, m);
                continue;
            }

            // dedupe
            string gsig = (m.IsStatic ? "s:" : "i:") + m.Name + "`" + m.GenericParameters.Count + ":" + string.Join(",", m.Parameters.Select(p => KeyType(p.ParameterType)));
            if (!emittedSigs.Add(gsig)) continue;
            declaredKeys.Add(MethodKey(m, gmap));

            var mg = new Dictionary<GenericParameter,string>(gmap);
            string mname = CId(m.Name);
            string mgp = MethodGenericParams(m, mg, "M");
            string ret = ReturnTypeName(m, mg);
            string parms = ParamsList(m, mg);

            // Forward static ref-returning getters/setters to the tml counterpart's static field or ref property.
            if (m.IsStatic && tmlTypes.TryGetValue(t.FullName, out var ttfFwd)) {
                string? fwdBody = null;
                if (m.IsGetter && m.Parameters.Count == 0 && UnwrapMods(m.ReturnType) is ByReferenceType gbrFwd) {
                    var elemFwd = UnwrapMods(gbrFwd.ElementType);
                    string memFwd = m.Name.Substring(4);
                    var fldFwd = ttfFwd.Fields.FirstOrDefault(f => f.IsStatic && f.IsPublic && !f.IsInitOnly && !f.IsLiteral && f.Name == memFwd && IdentKey(UnwrapMods(f.FieldType)) == IdentKey(elemFwd));
                    if (fldFwd != null) fwdBody = "return ref tml::" + RawFullName(ttfFwd) + "." + CId(fldFwd.Name) + ";";
                    else {
                        var propFwd = ttfFwd.Properties.FirstOrDefault(pp => pp.Name == memFwd && pp.GetMethod != null && pp.GetMethod.IsStatic && pp.GetMethod.IsPublic
                            && UnwrapMods(pp.GetMethod.ReturnType) is ByReferenceType pbrFwd
                            && IdentKey(UnwrapMods(pbrFwd.ElementType)) == IdentKey(elemFwd));
                        if (propFwd != null) fwdBody = "return ref tml::" + RawFullName(ttfFwd) + "." + CId(propFwd.Name) + ";";
                    }
                }
                else if (m.Name.StartsWith("set_") && m.Parameters.Count == 1 && UnwrapMods(m.ReturnType).FullName == "System.Void") {
                    string memFwd = m.Name.Substring(4);
                    var prmFwd = UnwrapMods(m.Parameters[0].ParameterType);
                    var fldFwd = ttfFwd.Fields.FirstOrDefault(f => f.IsStatic && f.IsPublic && !f.IsInitOnly && !f.IsLiteral && f.Name == memFwd && IdentKey(UnwrapMods(f.FieldType)) == IdentKey(prmFwd));
                    if (fldFwd != null) fwdBody = "tml::" + RawFullName(ttfFwd) + "." + CId(fldFwd.Name) + " = " + ParamName(m.Parameters[0], 0) + "; return;";
                }
                if (fwdBody != null) {
                    sb.Append(indent2).Append(AccessMethod(m)).Append(" static ").Append(ret).Append(" ").Append(mname).Append("(").Append(parms).Append(") { ").Append(fwdBody).Append(" }\n");
                    RecordMethod(t, m);
                    continue;
                }
            }

            // Forward simple static methods (BCL/generic signatures) to the tml counterpart.
            if (m.IsStatic && !m.IsConstructor && !m.IsGetter && !m.IsSetter && !t.HasGenericParameters && tmlTypes.TryGetValue(t.FullName, out var ttfFwdM)) {
                bool specialName = m.Name.StartsWith("op_") || m.Name.StartsWith("add_") || m.Name.StartsWith("remove_");
                if (!specialName) {
                    var cands = ttfFwdM.Methods.Where(tm => tm.IsPublic && tm.IsStatic && !tm.IsConstructor && !tm.IsGetter && !tm.IsSetter
                        && !(tm.Name.StartsWith("op_") || tm.Name.StartsWith("add_") || tm.Name.StartsWith("remove_"))
                        && StaticFwdSigCompatible(m, tm)).ToList();
                    if (cands.Count == 1 && !ttfFwdM.HasGenericParameters && !HasInterfaceGenericConstraints(cands[0])) {
                        var tmF = cands[0];
                        string callTarget = "tml::" + RawFullName(ttfFwdM) + "." + CId(tmF.Name);
                        if (m.GenericParameters.Count > 0)
                            callTarget += "<" + string.Join(",", m.GenericParameters.Select(gp => mg[gp])) + ">";
                        string argsF = string.Join(", ", m.Parameters.Select((p, i) => ParamName(p, i)));
                        string bodyF = ret == "void"
                            ? callTarget + "(" + argsF + "); return;"
                            : "return " + callTarget + "(" + argsF + ");";
                        sb.Append(indent2).Append(AccessMethod(m)).Append(" static ").Append(ret).Append(" ").Append(mname).Append(mgp).Append("(").Append(parms).Append(")").Append(MethodConstraintClauses(m, mg)).Append(" { ").Append(bodyF).Append(" }\n");
                        RecordMethod(t, m);
                        continue;
                    }
                }
            }

            // C# does not allow overriding a property via its accessor method after the base member is a property.
            if (bm != null && !m.IsStatic && m.IsGetter && m.Parameters.Count == 0)
            {
                var prop = PropertyForAccessor(bm);
                if (prop != null)
                {
                    string propName = CId(prop.Name);
                    if (!emittedProps.Add(prop.Name))
                    {
                        RecordMethod(t, m);
                        continue;
                    }
                    string accProp = AccessMethod(m);
                    if (accProp == "private") accProp = "protected";
                    string propRet = overrideTml ? ReturnTypeName(bm, mg) : ret;
                    bool addSet = overrideTml ? (prop.SetMethod != null && AccessMethod(prop.SetMethod) is not ("private" or "internal" or "private protected"))
                                              : (prop.SetMethod != null || SelectMethods(t).Any(sm => sm.Name == "set_" + prop.Name && sm.Parameters.Count == 1));
                    string pAttrs = accProp + (overrideTml ? (m.IsAbstract ? " abstract override" : " override") : (hideTml ? " new" : "") + (m.IsVirtual && !t.IsSealed && !t.IsValueType ? " virtual" : ""));
                    sb.Append(indent2).Append(pAttrs).Append(" ").Append(propRet).Append(" ").Append(propName).Append(" { get");
                    if (m.IsAbstract)
                    {
                        sb.Append("; ");
                        if (addSet) sb.Append("set; ");
                        sb.Append("}\n");
                    }
                    else
                    {
                        sb.Append(" { ");
                        var retSrc = overrideTml ? bm.ReturnType : m.ReturnType;
                        if (UnwrapMods(retSrc) is ByReferenceType pbrt)
                        {
                            var pet = UnwrapMods(pbrt.ElementType);
                            string pnm = "__p" + Math.Abs((t.FullName + "." + prop.Name).GetHashCode());
                            extraFields.Append(indent2).Append("private static ").Append(TypeName(pet, overrideTml ? mg : mg)).Append(" ").Append(pnm).Append(";\n");
                            sb.Append("return ref ").Append(pnm).Append("; ");
                        }
                        else if (UnwrapMods(retSrc).FullName != "System.Void") sb.Append("return default!; ");
                        sb.Append("} ");
                        if (addSet) sb.Append("set { } ");
                        sb.Append("}\n");
                    }
                    RecordMethod(t, m);
                    if (overrideTml)
                    {
                        if (!tmlImpls.TryGetValue(t.FullName, out var propDone)) tmlImpls[t.FullName] = propDone = new HashSet<string>(StringComparer.Ordinal);
                        propDone.Add(TmlSigKey(bm));
                    }
                    continue;
                }
            }

            var attrParts = new List<string> { AccessMethod(m) };
            if (hideTml) attrParts.Add("new");
            if (m.IsStatic) attrParts.Add("static");
            if (m.IsAbstract)
            {
                attrParts.Add("abstract");
                if (overrideTml || overrideAbstractFacade) attrParts.Add("override");
            }
            else if (overrideTml || overrideAbstractFacade)
            {
                attrParts.Add("override");
            }
            else if (m.IsVirtual && !t.IsSealed && !t.IsValueType)
            {
                attrParts.Add("virtual");
            }
            string attrs = string.Join(" ", attrParts);

            sb.Append(indent2).Append(attrs).Append(" ").Append(ret).Append(" ").Append(mname).Append(mgp).Append("(").Append(parms).Append(")").Append(MethodConstraintClauses(m, mg));
            if (m.IsAbstract || (t.IsInterface && !m.HasBody))
            {
                sb.Append(";\n");
                RecordMethod(t, m);
                continue;
            }
            // stub body
            var body = new StringBuilder();
            body.Append(" { ");
            for (int pi = 0; pi < m.Parameters.Count; pi++)
            {
                var p = m.Parameters[pi];
                if (UnwrapMods(p.ParameterType) is ByReferenceType && p.IsOut) body.Append(ParamName(p, pi)).Append(" = default!; ");
            }
            var rtu = UnwrapMods(m.ReturnType);
            if (rtu is ByReferenceType brt)
            {
                var et = UnwrapMods(brt.ElementType);
                string nm = "__r" + Math.Abs((t.FullName + "." + m.Name + ":" + KeySigAny(m)).GetHashCode());
                extraFields.Append(indent2).Append("private static ").Append(TypeName(et, mg)).Append(" ").Append(nm).Append(";\n");
                body.Append("return ref ").Append(nm).Append("; ");
            }
            else if (rtu.FullName != "System.Void") body.Append("return default!; ");
            body.Append("}\n");
            sb.Append(body);
            RecordMethod(t, m);
            if (overrideTml && bm != null)
            {
                if (!tmlImpls.TryGetValue(t.FullName, out var doneSet)) tmlImpls[t.FullName] = doneSet = new HashSet<string>(StringComparer.Ordinal);
                doneSet.Add(TmlSigKey(bm));
            }
        }

        // propagate virtual members inherited from skipped launcher ancestors (when C# base is a tml type)
        if (isClass && outInheritTml)
        {
            var copiedSigs = new HashSet<string>();
            foreach (var cm in SelectMethods(t))
            {
                var mm = new Dictionary<GenericParameter, string>(gmap);
                copiedSigs.Add(cm.Name + "`" + cm.GenericParameters.Count + "(" + string.Join(",", cm.Parameters.Select(p => TypeName(p.ParameterType, mm))) + ")");
            }
            var ancMap = new Dictionary<GenericParameter, string>(gmap);
            var anc = t;
            while (anc.BaseType != null)
            {
                var bt = anc.BaseType;
                var bdef = bt.GetElementType();
                if (!IsBun(bdef)) break;
                if (!bunTypes.TryGetValue(bdef.FullName, out var btd)) break;
                var nmap = new Dictionary<GenericParameter, string>();
                if (bt is GenericInstanceType bgit)
                    for (int i = 0; i < btd.GenericParameters.Count && i < bgit.GenericArguments.Count; i++)
                        nmap[btd.GenericParameters[i]] = TypeName(bgit.GenericArguments[i], ancMap);
                else
                    nmap = new Dictionary<GenericParameter, string>();
                ancMap = nmap;
                anc = btd;

                // properties
                foreach (var p in btd.Properties)
                {
                    var getter = p.GetMethod;
                    var setter = p.SetMethod;
                    var accm = getter ?? setter;
                    if (accm == null) continue;
                    if (accm.IsStatic || p.Parameters.Count > 0) continue;
                    var acc = AccessMethod(accm);
                    if (acc is "private" or "internal" or "private protected") continue;
                    var pm = new Dictionary<GenericParameter, string>(nmap);
                    if (getter != null && declaredKeys.Contains(MethodKey(getter, pm))) continue;
                    if (setter != null && declaredKeys.Contains(MethodKey(setter, pm))) continue;
                    string pgetKey = getter != null ? (getter.Name + "`0(" + string.Join(",", getter.Parameters.Select(pp => TypeName(pp.ParameterType, pm))) + ")") : null;
                    string psetKey = setter != null ? (setter.Name + "`0(" + string.Join(",", setter.Parameters.Select(pp => TypeName(pp.ParameterType, pm))) + ")") : null;
                    if ((pgetKey != null && copiedSigs.Contains(pgetKey)) || (psetKey != null && copiedSigs.Contains(psetKey))) continue;
                    string pkey = "P:" + p.Name;
                    if (!copiedSigs.Add(pkey)) continue;
                    string ptype = getter != null ? ReturnTypeName(getter, pm) : TypeName(p.PropertyType, pm);
                    if (ptype == "void") continue;
                    bool propSys = (ptype == "void" || IsSystemMapped(UnwrapMods(getter?.ReturnType ?? p.PropertyType), pm)) && (getter == null || getter.Parameters.All(pp => IsSystemMapped(pp.ParameterType, pm)));
                    var tmlPropSame = InheritedTmlChain(t).SelectMany(td => td.Properties).FirstOrDefault(tp => tp.Name == p.Name);
                    bool propTmlAbstract = false, propSkip = false;
                    if (propSys && tmlPropSame != null)
                    {
                        var tget = tmlPropSame.GetMethod; var tset = tmlPropSame.SetMethod;
                        bool tAcc = (tget != null && (tget.IsPublic || tget.IsFamily || tget.IsFamilyOrAssembly)) || (tset != null && (tset.IsPublic || tset.IsFamily || tset.IsFamilyOrAssembly));
                        string tPropType = TypeName(tmlPropSame.PropertyType, new Dictionary<GenericParameter, string>());
                        if (tAcc && tPropType == ptype)
                        {
                            bool tVirt = (tget?.IsVirtual ?? false) || (tset?.IsVirtual ?? false);
                            bool tFinal = (tget?.IsFinal ?? false) || (tset?.IsFinal ?? false);
                            bool lVirt = (p.GetMethod?.IsVirtual ?? false) || (p.SetMethod?.IsVirtual ?? false);
                            if (tVirt && !tFinal)
                            {
                                if ((tget?.IsAbstract ?? false) || (tset?.IsAbstract ?? false)) propTmlAbstract = true;
                                else propSkip = true;
                            }
                            else if (!lVirt) propSkip = true;
                        }
                    }
                    if (propSkip)
                    {
                        if (pgetKey != null) copiedSigs.Add(pgetKey);
                        if (psetKey != null) copiedSigs.Add(psetKey);
                        continue;
                    }
                    string attrsP = acc + (t.IsSealed || t.IsValueType ? "" : (propTmlAbstract ? " override" : " new virtual"));
                    sb.Append(indent2).Append(attrsP).Append(" ").Append(ptype).Append(" ").Append(CId(p.Name)).Append(" {");
                    if (getter != null && AccessMethod(getter) != "private")
                    {
                        sb.Append(" get { ");
                        var grt = UnwrapMods(getter.ReturnType);
                        if (grt is ByReferenceType gbrt)
                        {
                            var get = UnwrapMods(gbrt.ElementType);
                            string gnm = "__g" + Math.Abs((t.FullName + "." + p.Name).GetHashCode());
                            extraFields.Append(indent2).Append("private static ").Append(TypeName(get, pm)).Append(" ").Append(gnm).Append(";\n");
                            sb.Append("return ref ").Append(gnm).Append("; ");
                        }
                        else if (grt.FullName != "System.Void") sb.Append("return default!; ");
                        sb.Append("}");
                    }
                    if (setter != null && AccessMethod(setter) != "private")
                        sb.Append(" set { }");
                    sb.Append(" }\n");
                }

                // virtual methods
                foreach (var am in btd.Methods)
                {
                    if (am.IsConstructor || am.IsStatic || am.IsAbstract == false && !am.IsVirtual) continue;
                    if (!am.IsVirtual && !am.IsNewSlot) continue;
                    if (am.Name == "Finalize" || am.Name.Contains('.')) continue;
                    var acc = AccessMethod(am);
                    if (acc is "private" or "internal" or "private protected") continue;
                    // property accessors handled by properties loop
                    if (am.IsGetter || am.IsSetter) continue;
                    var mm = new Dictionary<GenericParameter, string>(nmap);
                    if (declaredKeys.Contains(MethodKey(am, mm))) continue;
                    string mk = am.Name + "`" + am.GenericParameters.Count + "(" + string.Join(",", am.Parameters.Select(p => TypeName(p.ParameterType, mm))) + ")";
                    if (!copiedSigs.Add(mk)) continue;
                    string mgp = MethodGenericParams(am, mm, "M");
                    string ret = ReturnTypeName(am, mm);
                    string parms = ParamsList(am, mm);
                    bool methodSys = (ret == "void" || IsSystemMapped(am.ReturnType, mm)) && am.Parameters.All(p => IsSystemMapped(p.ParameterType, mm));
                    MethodDefinition? tmlSameM = null;
                    if (methodSys)
                        foreach (var td in InheritedTmlChain(t))
                        {
                            tmlSameM = td.Methods.FirstOrDefault(bm => bm.Name == am.Name && bm.Parameters.Count == am.Parameters.Count && bm.GenericParameters.Count == am.GenericParameters.Count
                                && ReturnTypeName(bm, new Dictionary<GenericParameter, string>()) == ret
                                && bm.Parameters.Select(pp => TypeName(pp.ParameterType, new Dictionary<GenericParameter, string>())).SequenceEqual(am.Parameters.Select(pp => TypeName(pp.ParameterType, mm))));
                            if (tmlSameM != null) break;
                        }
                    if (tmlSameM != null && !tmlSameM.IsAbstract)
                    {
                        bool tAcc = tmlSameM.IsPublic || tmlSameM.IsFamily || tmlSameM.IsFamilyOrAssembly;
                        if (tAcc)
                        {
                            if (tmlSameM.IsVirtual && !tmlSameM.IsFinal) continue;
                            if (!am.IsVirtual && !am.IsNewSlot) continue;
                        }
                    }
                    MethodDefinition? tmlAbsSame = (tmlSameM != null && tmlSameM.IsAbstract) ? tmlSameM : null;
                    string attrsM = acc + (tmlAbsSame != null ? " override" : (t.IsSealed || t.IsValueType ? "" : " new virtual"));
                    if (tmlAbsSame != null)
                    {
                        if (!tmlImpls.TryGetValue(t.FullName, out var ancDone)) tmlImpls[t.FullName] = ancDone = new HashSet<string>(StringComparer.Ordinal);
                        ancDone.Add(TmlSigKey(tmlAbsSame));
                    }
                    sb.Append(indent2).Append(attrsM).Append(" ").Append(ret).Append(" ").Append(CId(am.Name)).Append(mgp).Append("(").Append(parms).Append(")").Append(MethodConstraintClauses(am, mm));
                    sb.Append(" { ");
                    for (int pi = 0; pi < am.Parameters.Count; pi++)
                    {
                        var p = am.Parameters[pi];
                        if (UnwrapMods(p.ParameterType) is ByReferenceType && p.IsOut) sb.Append(ParamName(p, pi)).Append(" = default!; ");
                    }
                    var art = UnwrapMods(am.ReturnType);
                    if (art is ByReferenceType abrt)
                    {
                        var aet = UnwrapMods(abrt.ElementType);
                        string anm = "__a" + Math.Abs((t.FullName + "." + btd.FullName + "." + am.Name + ":" + mk).GetHashCode());
                        extraFields.Append(indent2).Append("private static ").Append(TypeName(aet, mm)).Append(" ").Append(anm).Append(";\n");
                        sb.Append("return ref ").Append(anm).Append("; ");
                    }
                    else if (art.FullName != "System.Void") sb.Append("return default!; ");
                    sb.Append("}\n");
                }
            }
        }

        // implement facade interfaces (direct and inherited via launcher ancestors) with explicit stubs where not yet declared
        {
            var seenIfaceKeys = new HashSet<string>();
            void CollectIscan(TypeReference ifr, Dictionary<GenericParameter,string> emap)
            {
                var defName = ifr is GenericInstanceType git ? git.ElementType.FullName : ifr.FullName;
                if (!bunTypes.TryGetValue(defName, out var idef)) return;
                var nmap = new Dictionary<GenericParameter,string>(emap);
                if (ifr is GenericInstanceType git2)
                {
                    for (int i = 0; i < idef.GenericParameters.Count && i < git2.GenericArguments.Count; i++) nmap[idef.GenericParameters[i]] = TypeName(git2.GenericArguments[i], emap);
                }
                foreach (var inherit in idef.Interfaces) CollectIscan(inherit.InterfaceType, nmap);
                string ifaceName = TypeName(ifr, emap);
                foreach (var im in idef.Methods)
                {
                    if (!im.IsAbstract) continue;
                    string ikey = MethodKey(im, nmap);
                    string ukey = (im.IsStatic ? "static:" : "inst:") + ifaceName + "::" + ikey;
                    if (!seenIfaceKeys.Add(ukey)) continue;
                    var img = new Dictionary<GenericParameter,string>(nmap);
                    string impgp = MethodGenericParams(im, img, "M");
                    string ire = ReturnTypeName(im, img);
                    string ipar = ParamsList(im, img);
                    sb.Append(indent2).Append(im.IsStatic ? "static " : "").Append(ire).Append(" ").Append(ifaceName).Append(".").Append(CId(im.Name)).Append(impgp).Append("(").Append(ipar).Append(")").Append(" { ");
                    for (int pi = 0; pi < im.Parameters.Count; pi++) { var p = im.Parameters[pi]; if (UnwrapMods(p.ParameterType) is ByReferenceType && p.IsOut) sb.Append(ParamName(p, pi)).Append(" = default!; "); }
                    var irtu = UnwrapMods(im.ReturnType);
                    if (irtu is ByReferenceType ibrt)
                    {
                        var iet = UnwrapMods(ibrt.ElementType);
                        string inm = "__i" + Math.Abs((t.FullName + "." + im.Name + ":" + ikey).GetHashCode());
                        extraFields.Append(indent2).Append("private static ").Append(TypeName(iet, img)).Append(" ").Append(inm).Append(";\n");
                        sb.Append("return ref ").Append(inm).Append("; ");
                    }
                    else if (irtu.FullName != "System.Void") sb.Append("return default!; ");
                    sb.Append("}\n");
                }
            }
            foreach (var lt in BaseChainLauncher(t.FullName))
                foreach (var ii in lt.Interfaces) if (IsBun(ii.InterfaceType)) CollectIscan(ii.InterfaceType, gmap);
        }

        // implement remaining tml abstract methods as concrete stubs
        if (isClass)
        {
            foreach (var ab in MissingTmlAbstract(t))
            {
                if (ab.DeclaringType.GenericParameters.Count > 0) continue;
                if (ab.IsStatic) continue;
                var mg = new Dictionary<GenericParameter,string>();
                string mname = CId(ab.Name);
                string mgp = "";
                if (ab.GenericParameters.Count > 0)
                {
                    var parts = new List<string>();
                    for (int i = 0; i < ab.GenericParameters.Count; i++) { var g = ab.GenericParameters[i]; string nn = "M" + i; mg[g] = nn; parts.Add(nn); }
                    mgp = "<" + string.Join(", ", parts) + ">";
                }
                string ret = ReturnTypeName(ab, mg);
                string parms = ParamsList(ab, mg);
                string acc = AccessMethod(ab);
                if (acc == "private") acc = "protected";
                if (ab.IsGetter && ab.Parameters.Count == 0)
                {
                    var abProp = PropertyForAccessor(ab);
                    if (abProp != null)
                    {
                        sb.Append(indent2).Append(acc).Append(" override ").Append(ret).Append(" ").Append(CId(abProp.Name)).Append(" { get { ");
                        if (UnwrapMods(ab.ReturnType) is ByReferenceType pbrt)
                        {
                            var pet = UnwrapMods(pbrt.ElementType);
                            string pnm = "__ap" + Math.Abs((t.FullName + ":" + abProp.Name).GetHashCode());
                            extraFields.Append(indent2).Append("private static ").Append(TypeName(pet, mg)).Append(" ").Append(pnm).Append(";\n");
                            sb.Append("return ref ").Append(pnm).Append("; ");
                        }
                        else if (UnwrapMods(ab.ReturnType).FullName != "System.Void") sb.Append("return default!; ");
                        sb.Append("} }\n");
                        RecordMethod(t, ab);
                        if (!tmlImpls.TryGetValue(t.FullName, out var propDone2)) tmlImpls[t.FullName] = propDone2 = new HashSet<string>(StringComparer.Ordinal);
                        propDone2.Add(TmlSigKey(ab));
                        continue;
                    }
                }
                sb.Append(indent2).Append(acc).Append(" override ").Append(ret).Append(" ").Append(mname).Append(mgp).Append("(").Append(parms).Append(")").Append(MethodConstraintClauses(ab, mg)).Append(" { ");
                for (int pi = 0; pi < ab.Parameters.Count; pi++) { var p = ab.Parameters[pi]; if (UnwrapMods(p.ParameterType) is ByReferenceType && p.IsOut) sb.Append(ParamName(p, pi)).Append(" = default!; "); }
                if (UnwrapMods(ab.ReturnType) is ByReferenceType brt2)
                {
                    var et = UnwrapMods(brt2.ElementType);
                    string nm = "__a" + Math.Abs((t.FullName + ":" + ab.Name).GetHashCode());
                    extraFields.Append(indent2).Append("private static ").Append(TypeName(et, mg)).Append(" ").Append(nm).Append(";\n");
                    sb.Append("return ref ").Append(nm).Append("; ");
                }
                else if (UnwrapMods(ab.ReturnType).FullName != "System.Void") sb.Append("return default!; ");
                sb.Append("}\n");
                RecordMethod(t, ab);
                if (!tmlImpls.TryGetValue(t.FullName, out var doneSet2)) tmlImpls[t.FullName] = doneSet2 = new HashSet<string>(StringComparer.Ordinal);
                doneSet2.Add(TmlSigKey(ab));
            }

            // implement abstract methods declared by facade base classes (abstracts actually emitted into the facade)
            foreach (var fbAbs in MissingFacadeAbstract(t))
            {
                if (fbAbs.IsStatic || fbAbs.GenericParameters.Count > 0) continue;
                var mg = new Dictionary<GenericParameter,string>();
                string mname = CId(fbAbs.Name);
                string ret = ReturnTypeName(fbAbs, mg);
                string parms = ParamsList(fbAbs, mg);
                string acc = AccessMethod(fbAbs);
                if (acc == "private") acc = "protected";
                if (fbAbs.IsGetter && fbAbs.Parameters.Count == 0)
                {
                    var fbProp = PropertyForAccessor(fbAbs);
                    if (fbProp != null)
                    {
                        sb.Append(indent2).Append(acc).Append(" override ").Append(ret).Append(" ").Append(CId(fbProp.Name)).Append(" { get { ");
                        if (UnwrapMods(fbAbs.ReturnType) is ByReferenceType pbrt2)
                        {
                            var pet = UnwrapMods(pbrt2.ElementType);
                            string pnm = "__fp" + Math.Abs((t.FullName + ":" + fbProp.Name).GetHashCode());
                            extraFields.Append(indent2).Append("private static ").Append(TypeName(pet, mg)).Append(" ").Append(pnm).Append(";\n");
                            sb.Append("return ref ").Append(pnm).Append("; ");
                        }
                        else if (UnwrapMods(fbAbs.ReturnType).FullName != "System.Void") sb.Append("return default!; ");
                        sb.Append("} }\n");
                        RecordMethod(t, fbAbs);
                        continue;
                    }
                }
                sb.Append(indent2).Append(acc).Append(" override ").Append(ret).Append(" ").Append(mname).Append("(").Append(parms).Append(")").Append(MethodConstraintClauses(fbAbs, mg)).Append(" { ");
                for (int pi = 0; pi < fbAbs.Parameters.Count; pi++) { var p = fbAbs.Parameters[pi]; if (UnwrapMods(p.ParameterType) is ByReferenceType && p.IsOut) sb.Append(ParamName(p, pi)).Append(" = default!; "); }
                if (UnwrapMods(fbAbs.ReturnType) is ByReferenceType brt3)
                {
                    var et = UnwrapMods(brt3.ElementType);
                    string nm = "__fa" + Math.Abs((t.FullName + ":" + fbAbs.Name).GetHashCode());
                    extraFields.Append(indent2).Append("private static ").Append(TypeName(et, mg)).Append(" ").Append(nm).Append(";\n");
                    sb.Append("return ref ").Append(nm).Append("; ");
                }
                else if (UnwrapMods(fbAbs.ReturnType).FullName != "System.Void") sb.Append("return default!; ");
                sb.Append("}\n");
                RecordMethod(t, fbAbs);
            }
        }

        if (extraFields.Length > 0) sb.Append(extraFields);
        sb.Append(indent).Append("}\n");
    }

    static bool IsNumericType(TypeReference tr)
        => tr.FullName is "System.Byte" or "System.SByte" or "System.Int16" or "System.UInt16" or "System.Int32" or "System.UInt32" or "System.Int64" or "System.UInt64" or "System.Single" or "System.Double" or "System.Decimal";
    static bool IsNumericName(string tn) => tn is "byte" or "sbyte" or "short" or "ushort" or "int" or "uint" or "long" or "ulong" or "float" or "double" or "decimal";
    static TypeReference UnwrapParamType(TypeReference tr) { tr = UnwrapMods(tr); if (tr is ByReferenceType b) tr = UnwrapMods(b.ElementType); return tr; }

    static string Literal(object v, TypeReference type)
    {
        if (v == null) return "null";
        if (v is string s) return "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r").Replace("\t", "\\t") + "\"";
        if (v is char c) { string esc = c switch { '\\' => "\\\\", '\'' => "\\'", '\n' => "\\n", '\r' => "\\r", '\t' => "\\t", _ => c.ToString() }; return "'" + esc + "'"; }
        if (v is bool b) return b ? "true" : "false";
        if (type.FullName == "System.Single") return Convert.ToSingle(v, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture) + "f";
        if (type.FullName == "System.Double") return Convert.ToDouble(v, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture) + "d";
        if (type.FullName == "System.Decimal") return Convert.ToDecimal(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "m";
        if (type.FullName == "System.Int64") return Convert.ToInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "L";
        if (type.FullName == "System.UInt64") return Convert.ToUInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "UL";
        if (type.FullName == "System.UInt32") return Convert.ToUInt32(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture) + "U";
        if (IsEnumType(type)) return "(" + TypeName(type, new()) + ")" + Convert.ToInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        return Convert.ToString(v, CultureInfo.InvariantCulture) ?? "0";
    }

    static bool IsEnumType(TypeReference tr) { try { return tr.Resolve()?.IsEnum ?? false; } catch { return false; } }

    static IEnumerable<MethodDefinition> MissingTmlAbstract(TypeDefinition t)
    {
        if (!IsClass(t) || t.IsAbstract || IsStaticClass(t)) yield break;
        var chain = InheritedTmlChain(t).ToList();
        if (chain.Count == 0) yield break;

        var abstracts = new Dictionary<string, MethodDefinition>(StringComparer.Ordinal);
        for (int i = chain.Count - 1; i >= 0; i--)
        {
            var ct = chain[i];
            foreach (var cm in ct.Methods)
            {
                if (cm.IsConstructor || cm.IsAbstract || !cm.IsVirtual) continue;
                abstracts.Remove(TmlSigKey(cm));
            }
            foreach (var am in ct.Methods)
            {
                if (am.IsConstructor || !am.IsAbstract) continue;
                abstracts[TmlSigKey(am)] = am;
            }
        }

        // remove methods already implemented as concrete overrides in this facade type or its facade ancestors
        var fcur = t;
        while (fcur != null)
        {
            if (tmlImpls.TryGetValue(fcur.FullName, out var done))
                foreach (var k in done.ToList()) abstracts.Remove(k);
            if (CanInheritTml(fcur)) break;
            var fb = FacadeBaseDef(fcur);
            if (fb == null) break;
            fcur = fb;
        }
        foreach (var kv in abstracts) yield return kv.Value;
    }

    static IEnumerable<MethodDefinition> MissingFacadeAbstract(TypeDefinition t)
    {
        if (!IsClass(t) || t.IsAbstract || IsStaticClass(t)) yield break;
        if (CanInheritTml(t)) yield break; // C# base is the tml counterpart, so there is no generated facade abstract chain
        var chain = new List<TypeDefinition>();
        var cur = FacadeBaseDef(t);
        while (cur != null)
        {
            chain.Add(cur);
            if (CanInheritTml(cur)) break;
            cur = FacadeBaseDef(cur);
        }
        if (chain.Count == 0) yield break;
        var abstracts = new Dictionary<string, MethodDefinition>(StringComparer.Ordinal);
        for (int i = chain.Count - 1; i >= 0; i--)
        {
            var owner = chain[i];
            if (concreteMethodsByType.TryGetValue(owner.FullName, out var ckeys))
                foreach (var k in ckeys) abstracts.Remove(k);
            if (abstractMethodsByType.TryGetValue(owner.FullName, out var akeys))
                foreach (var kv in akeys) abstracts[kv.Key] = kv.Value;
        }
        if (concreteMethodsByType.TryGetValue(t.FullName, out var tdone))
            foreach (var k in tdone) abstracts.Remove(k);
        foreach (var kv in abstracts) yield return kv.Value;
    }

    static void Main(string[] args)
    {
        var launcherPath = args[0];
        var tmlPath = args[1];
        var outDir = args[2];
        var modPaths = args.Skip(3).ToList();
        var dirs = new HashSet<string> { Path.GetDirectoryName(Path.GetFullPath(launcherPath)), Path.GetDirectoryName(Path.GetFullPath(tmlPath)) };
        foreach (var p in modPaths) dirs.Add(Path.GetDirectoryName(Path.GetFullPath(p)));
        var resolver = new DefaultAssemblyResolver();
        foreach (var d in dirs) resolver.AddSearchDirectory(d);
        var rp = new ReaderParameters { AssemblyResolver = resolver };
        launcher = AssemblyDefinition.ReadAssembly(launcherPath, rp);
        tmlAsm = AssemblyDefinition.ReadAssembly(tmlPath, rp);
        var tmlDir = Path.GetDirectoryName(Path.GetFullPath(tmlPath));
        var fnaPath = Path.Combine(tmlDir, "FNA.dll");
        var relPath = Path.Combine(tmlDir, "ReLogic.dll");
        fnaAsm = File.Exists(fnaPath) ? AssemblyDefinition.ReadAssembly(fnaPath, rp) : null;
        relLogicAsm = File.Exists(relPath) ? AssemblyDefinition.ReadAssembly(relPath, rp) : null;
        AddTypeDefs(launcher, bunTypes);
        AddTypeDefs(tmlAsm, tmlTypes);
        AddTypeDefs(fnaAsm, otherTypes);
        AddTypeDefs(relLogicAsm, otherTypes);

        foreach (var mp in modPaths)
        {
            var asm = AssemblyDefinition.ReadAssembly(mp, rp);
            foreach (var tr in asm.MainModule.GetTypeReferences()) Visit(tr);
            foreach (var mr in asm.MainModule.GetMemberReferences()) AddMemberRef(mr);
            foreach (var t in asm.MainModule.Types) AddModType(t);
        }
        ComputeBaseClosure();
        // closure
        bool changed = true;
        int iter = 0;
        while (changed && iter++ < 30)
        {
            changed = false;
            int before = reqTypes.Count;
            foreach (var fn in reqTypes.ToList())
            {
                if (!bunTypes.TryGetValue(fn, out var td)) continue;
                if (td.BaseType != null) { Visit(td.BaseType); if (IsBun(td.BaseType)) RequireType(td.BaseType); }
                foreach (var f in SelectFields(td)) { Visit(f.FieldType); }
                foreach (var c in SelectCtors(td)) { Visit(c.ReturnType); foreach (var p in c.Parameters) Visit(p.ParameterType); }
                foreach (var m in SelectMethods(td)) { Visit(m.ReturnType); foreach (var p in m.Parameters) Visit(p.ParameterType); foreach (var gp in m.GenericParameters) foreach (var c in gp.Constraints) Visit(c.ConstraintType); }
                if (td.IsClass && tmlTypes.TryGetValue(td.FullName, out var tmlDef))
                {
                    // nothing
                }
                // generic constraints
                foreach (var gp in td.GenericParameters) foreach (var c in gp.Constraints) Visit(c.ConstraintType);
                // interfaces of types
                foreach (var ii in td.Interfaces) Visit(ii.InterfaceType);
            }
            if (reqTypes.Count != before) changed = true;
        }
        // eliminate nested-types whose outer not required? ensure outer
        foreach (var fn in reqTypes.ToList())
        {
            if (bunTypes.TryGetValue(fn, out var td) && td.DeclaringType != null) RequireType(td.DeclaringType);
        }
        Directory.CreateDirectory(outDir);
        Files.Clear();
        emitted.Clear();
        foreach (var fn in reqTypes.ToList())
        {
            if (!bunTypes.TryGetValue(fn, out var td)) { Console.WriteLine("!! required type not found in launcher: " + fn); continue; }
            if (td.DeclaringType != null) continue; // handled recursively
            EmitTypeRecursive(td, "", new(), null);
        }
        // header per file
        int fileCount = 0;
        foreach (var kv in Files)
        {
            string name = string.IsNullOrEmpty(kv.Key) ? "Global" : kv.Key.Replace('.', '_');
            var path = Path.Combine(outDir, name + ".g.cs");
            var header = "#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624\n" +
                "extern alias tml;\nextern alias fna;\nextern alias relogic;\n";
            File.WriteAllText(path, string.IsNullOrEmpty(kv.Key) ? header + kv.Value : header + "namespace " + kv.Key + " {\n" + kv.Value + "}\n");
            fileCount++;
        }
        Console.WriteLine($"Generated {fileCount} files, types: {reqTypes.Count}, types emitted: {emitted.Count}");
        var missing = reqTypes.Where(fn => !bunTypes.ContainsKey(fn)).ToList();
        if (missing.Count > 0) Console.WriteLine("Missing type defs: " + string.Join(", ", missing.Take(20)) + (missing.Count > 20 ? $" ... {missing.Count}" : ""));
        Console.WriteLine("needAllVirtual: " + needAllVirtual.Count + ", modInterfaces: " + needAllInterfaceMethods.Count);
    }
}
