from pathlib import Path
p=Path('/root/work/facade_out/BunnyLoader_Interop.g.cs'); s=p.read_text()
s=s.replace('public GameHandle(global::System.IntPtr obj) { }\n\tpublic global::System.IntPtr get_Target() { return default!; }\n\tpublic void Dispose() { }',
'''private nint __target;
	public GameHandle(global::System.IntPtr obj) { __target = obj; }
	public global::System.IntPtr get_Target() { return (global::System.IntPtr)__target; }
	public void Dispose() { __target = default; }''')
s=s.replace('public static global::System.IntPtr NewObject(global::BunnyLoader.Interop.GameClass cls) { return default!; }',
'public static global::System.IntPtr NewObject(global::BunnyLoader.Interop.GameClass cls) { return global::System.Runtime.InteropServices.Marshal.AllocHGlobal(8); }')
p.write_text(s)


# --- 2026-12-26: preserve launcher hierarchy for vanilla damage classes (CalcDamage<T> constraints)
p=Path('/root/work/facade_out/Terraria_ModLoader.g.cs'); s2=p.read_text()
for cls in ['MeleeDamageClass','RangedDamageClass','MagicDamageClass','SummonDamageClass','GenericDamageClass','ThrowingDamageClass']:
    s2=s2.replace('public unsafe class %s : tml::Terraria.ModLoader.%s,'%(cls,cls), 'public unsafe class %s : global::Terraria.ModLoader.VanillaDamageClass,'%cls)
p.write_text(s2)

# --- Texture2D implements IEquatable<Texture2D> for MemoryExtensions.SequenceEqual<T> constraint
p=Path('/root/work/facade_out/Microsoft_Xna_Framework_Graphics.g.cs'); s2=p.read_text()
old='public unsafe struct Texture2D : global::BunnyLoader.Interop.IGameObject {'
new='public unsafe struct Texture2D : global::BunnyLoader.Interop.IGameObject, global::System.IEquatable<global::Microsoft.Xna.Framework.Graphics.Texture2D> {'
if old in s2:
    s2=s2.replace(old,new)
    anchor='public Texture2D(global::System.IntPtr pointer) { this.Pointer = pointer; }'
    s2=s2.replace(anchor, anchor+'\n\tpublic bool Equals(global::Microsoft.Xna.Framework.Graphics.Texture2D other) { return Pointer == other.Pointer; }')
    p.write_text(s2)


# --- 2026-12-26: Compatibility.Graphics singletons / storage
p=Path('/root/work/facade_out/BunnyLoader_Compatibility_Graphics.g.cs'); s2=p.read_text()
a='\tpublic static global::BunnyLoader.Compatibility.Graphics.SkyManager get_Instance() { return default!; }'
b='\tprivate static global::BunnyLoader.Compatibility.Graphics.SkyManager __instance;\n\tpublic static global::BunnyLoader.Compatibility.Graphics.SkyManager get_Instance() { return __instance ??= new global::BunnyLoader.Compatibility.Graphics.SkyManager(); }'
s2=s2.replace(a,b,1)
a='public unsafe class Filters {\n\tpublic static global::BunnyLoader.Compatibility.Graphics.FilterCollection get_Scene() { return default!; }\n}'
b='public unsafe class Filters {\n\tprivate static global::BunnyLoader.Compatibility.Graphics.FilterCollection __scene;\n\tpublic static global::BunnyLoader.Compatibility.Graphics.FilterCollection get_Scene() { return __scene ??= new global::BunnyLoader.Compatibility.Graphics.FilterCollection(); }\n}'
s2=s2.replace(a,b,1)
a='public abstract unsafe class EffectManager<T0> where T0 : global::BunnyLoader.Compatibility.Graphics.GameEffect {\n\tpublic EffectManager() { }\n\tpublic global::System.Collections.Generic.IReadOnlyDictionary<global::System.String, T0> get_Effects() { return default!; }\n\tpublic T0 get_Item(global::System.String key) { return default!; }\n\tpublic void set_Item(global::System.String key, T0 @value) { }\n\tpublic T0 Activate(global::System.String name, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return default!; }\n\tpublic void Deactivate(global::System.String name, global::System.Object[] args) { }'
b='public abstract unsafe class EffectManager<T0> where T0 : global::BunnyLoader.Compatibility.Graphics.GameEffect {\n\tprivate readonly global::System.Collections.Generic.Dictionary<global::System.String, T0> __effects = new global::System.Collections.Generic.Dictionary<global::System.String, T0>();\n\tpublic EffectManager() { }\n\tpublic global::System.Collections.Generic.IReadOnlyDictionary<global::System.String, T0> get_Effects() { return __effects; }\n\tpublic T0 get_Item(global::System.String key) { return __effects.TryGetValue(key, out var v) ? v : default!; }\n\tpublic void set_Item(global::System.String key, T0 @value) { __effects[key] = @value; }\n\tpublic T0 Activate(global::System.String name, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return __effects.TryGetValue(name, out var v) ? v : default!; }\n\tpublic void Deactivate(global::System.String name, global::System.Object[] args) { __effects.Remove(name); }'
s2=s2.replace(a,b,1)
a='public sealed unsafe class FilterCollection {\n\tpublic FilterCollection() { }\n\tpublic global::BunnyLoader.Compatibility.Graphics.Filter get_Item(global::System.String key) { return default!; }\n\tpublic void set_Item(global::System.String key, global::BunnyLoader.Compatibility.Graphics.Filter @value) { }\n\tpublic global::BunnyLoader.Compatibility.Graphics.Filter Activate(global::System.String key, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return default!; }\n\tpublic void Deactivate(global::System.String key) { }\n}'
b='public sealed unsafe class FilterCollection {\n\tprivate readonly global::System.Collections.Generic.Dictionary<global::System.String, global::BunnyLoader.Compatibility.Graphics.Filter> __items = new global::System.Collections.Generic.Dictionary<global::System.String, global::BunnyLoader.Compatibility.Graphics.Filter>();\n\tpublic FilterCollection() { }\n\tpublic global::BunnyLoader.Compatibility.Graphics.Filter get_Item(global::System.String key) { return __items.TryGetValue(key, out var v) ? v : default!; }\n\tpublic void set_Item(global::System.String key, global::BunnyLoader.Compatibility.Graphics.Filter @value) { __items[key] = @value; }\n\tpublic global::BunnyLoader.Compatibility.Graphics.Filter Activate(global::System.String key, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return __items.TryGetValue(key, out var v) ? v : default!; }\n\tpublic void Deactivate(global::System.String key) { __items.Remove(key); }\n}'
s2=s2.replace(a,b,1)
p.write_text(s2)


# --- 2026-12-26: bridge facade IsLoadingEnabled(Mod) overrides to tML hook (tML calls IsLoadingEnabled(tml Mod))
import re as _re
p=Path('/root/work/facade_out/Terraria_ModLoader.g.cs'); s2=p.read_text()
_pat=_re.compile(r'(\tpublic (?:new virtual|virtual) global::System\.Boolean IsLoadingEnabled\(global::Terraria\.ModLoader\.Mod mod\) \{ )[^}]*(\})')
def _rep(m):
    return m.group(1)+'return true;'+m.group(2)+'\n\tpublic override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }'

s2,_n=_pat.subn(_rep,s2)
print('IsLoadingEnabled bridges',_n)
p.write_text(s2)


# --- 2026-12-26: ContentSamples.ItemsByType / ProjectilesByType wrappers
p=Path('/root/work/facade_out/Terraria_ID.g.cs'); s2=p.read_text()
old='''\tpublic sealed unsafe class ItemSamples {
\t\tpublic ItemSamples() { }
\t\tpublic global::Terraria.Item get_Item(global::System.Int32 type) { return default!; }
\t\tpublic global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Item sample) { sample = default!; return default!; }
\t}
\tpublic sealed unsafe class ProjectileSamples {
\t\tpublic ProjectileSamples() { }
\t\tpublic global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Projectile sample) { sample = default!; return default!; }
\t}'''
new='''\tpublic sealed unsafe class ItemSamples {
\t\tpublic ItemSamples() { }
\t\tpublic global::Terraria.Item get_Item(global::System.Int32 type) {
\t\t\tif (tml::Terraria.ID.ContentSamples.ItemsByType.TryGetValue(type, out var v)) return new global::Terraria.Item(v);
\t\t\treturn default!;
\t\t}
\t\tpublic global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Item sample) {
\t\t\tif (tml::Terraria.ID.ContentSamples.ItemsByType.TryGetValue(type, out var v)) { sample = new global::Terraria.Item(v); return true; }
\t\t\tsample = default!; return false;
\t\t}
\t}
\tpublic sealed unsafe class ProjectileSamples {
\t\tpublic ProjectileSamples() { }
\t\tpublic global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Projectile sample) {
\t\t\tif (tml::Terraria.ID.ContentSamples.ProjectilesByType.TryGetValue(type, out var v)) { sample = new global::Terraria.Projectile(v); return true; }
\t\t\tsample = default!; return false;
\t\t}
\t}'''
s2=s2.replace(old,new,1)
old2='''\tpublic static global::Terraria.ID.ContentSamples.ProjectileSamples get_ProjectilesByType() { return default!; }
\tpublic static global::Terraria.ID.ContentSamples.ItemSamples get_ItemsByType() { return default!; }'''
new2='''\tprivate static global::Terraria.ID.ContentSamples.ItemSamples __itemsByType;
\tprivate static global::Terraria.ID.ContentSamples.ProjectileSamples __projectilesByType;
\tpublic static global::Terraria.ID.ContentSamples.ProjectileSamples get_ProjectilesByType() { return __projectilesByType ??= new global::Terraria.ID.ContentSamples.ProjectileSamples(); }
\tpublic static global::Terraria.ID.ContentSamples.ItemSamples get_ItemsByType() { return __itemsByType ??= new global::Terraria.ID.ContentSamples.ItemSamples(); }'''
s2=s2.replace(old2,new2,1)
p.write_text(s2)

# Facade ModType.Mod / descendants: forward to real tML ModType.Mod
p = OUT + '/Terraria_ModLoader.g.cs'
s = open(p).read()
old = 'public new virtual global::Terraria.ModLoader.Mod Mod { get { return default!; } set { } }'
new = 'public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }'
s = s.replace(old, new)
# ModTileEntity does not derive ModType
s = s.replace('public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }\n\tpublic new virtual global::System.String FullName { get { return default!; } }\n\tpublic new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}\n\tpublic override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }\n\tpublic new virtual void SetupContent() { }', 'public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModTileEntity)this).Mod; } set { } }\n\tpublic new virtual global::System.String FullName { get { return default!; } }\n\tpublic new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}\n\tpublic override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }\n\tpublic new virtual void SetupContent() { }')
open(p, 'w').write(s)

# --- 2026-12-26: GameArray pointer round-trip (MobileBossQuery.Any NRE) + NPC.active/IsNull
p = OUT + '/BunnyLoader_Interop.g.cs'
s = open(p).read()
reps = [
 ("public GameArray(global::System.IntPtr pointer) { this.Pointer = pointer; __a = null; }",
  "public GameArray(global::System.IntPtr pointer) { this.Pointer = pointer; __a = global::BunnyLoader.Interop.GameArrayRegistry.Resolve(pointer) as T0[]; }"),
 ("public GameArray(T0[] values) { this.Pointer = default; __a = values; }",
  "public GameArray(T0[] values) { this.__a = values; this.Pointer = global::BunnyLoader.Interop.GameArrayRegistry.Register(values); }"),
 ("public GameArray(global::System.Array values) { this.Pointer = default; __a = global::System.Runtime.CompilerServices.Unsafe.As<global::System.Array, T0[]>(ref values); }",
  "public GameArray(global::System.Array values) { __a = global::System.Runtime.CompilerServices.Unsafe.As<global::System.Array, T0[]>(ref values); this.Pointer = global::BunnyLoader.Interop.GameArrayRegistry.Register(__a); }"),
 ("public global::System.Boolean get_IsNull() { return __a == null && Pointer == default; }",
  "public global::System.Boolean get_IsNull() { return __a == null; }"),
 ("public ref T0 get_Item(global::System.Int32 index) { return ref __a[index]; }",
  "public ref T0 get_Item(global::System.Int32 index) { if (__a == null) throw new global::System.InvalidOperationException(\"game array not initialized\"); return ref __a[index]; }"),
]
for a, b in reps:
    s = s.replace(a, b)
open(p, 'w').write(s)

p = OUT + '/Terraria.g.cs'
s = open(p).read()
s = s.replace("public ref global::System.Boolean get_active() { return ref __r100514563; }",
              "public ref global::System.Boolean get_active() { return ref __v.active; }\n\tpublic void set_active(global::System.Boolean @value) { __v.active = @value; }")
idx = s.index('public unsafe struct NPC :')
seg = s[idx:idx+40000]
seg = seg.replace("public global::System.Boolean get_IsNull() { return default!; }",
                  "public global::System.Boolean get_IsNull() { return __v == null; }", 1)
s = s[:idx] + seg + s[idx+40000:]
open(p, 'w').write(s)


# --- 2026-12-26: GameThread.IsCurrent (MobileBloodMoon.Release requeued forever) + QueueWorldWork
p = OUT + '/BunnyLoader_Interop.g.cs'
s = open(p).read()
old = """public unsafe class GameThread {
\tpublic static global::System.Boolean get_IsCurrent() { return default!; }
\tpublic static global::System.Boolean QueueWorldWork(global::System.Threading.WaitCallback work) { return default!; }
}"""
new = """public unsafe class GameThread {
\tpublic static global::System.Boolean get_IsCurrent() { return global::System.Threading.Thread.CurrentThread == tml::Terraria.Program.MainThread; }
\tpublic static global::System.Boolean QueueWorldWork(global::System.Threading.WaitCallback work) { if (work == null) return false; if (get_IsCurrent()) { work(null); return true; } tml::Terraria.Main.QueueMainThreadAction(delegate { work(null); }); return true; }
}"""
s = s.replace(old, new)
open(p, 'w').write(s)
