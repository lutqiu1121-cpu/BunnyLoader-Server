#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility {
public unsafe class NativeReference {
	public static M0 Coalesce<M0>(M0 @value, global::System.Func<M0> fallback) where M0 : struct, global::BunnyLoader.Interop.IGameObject { return default!; }
}
public sealed unsafe class OwnedDust {
	public OwnedDust(global::Terraria.Dust dust) { }
}
public unsafe class DustCustomData {
	public static global::System.Single ReadFloat(global::Terraria.Dust dust) { return default!; }
	public static void WriteFloat(global::Terraria.Dust dust, global::System.Single @value) { }
	public static void CopyShader(global::Terraria.Dust source, global::Terraria.Dust target) { }
	public static void Copy(global::Terraria.Dust source, global::Terraria.Dust target) { }
}
public sealed unsafe class OwnedNPC {
	public OwnedNPC() { }
	public global::Terraria.NPC get_Value() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class OwnedGameTime {
	public OwnedGameTime() { }
	public global::Microsoft.Xna.Framework.GameTime get_Value() { return default!; }
}
public sealed unsafe class EnableAutomaticProjectileGlowAttribute {
	public EnableAutomaticProjectileGlowAttribute() { }
}
}
