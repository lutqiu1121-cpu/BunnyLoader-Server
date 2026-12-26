#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Generation {
public unsafe delegate void WorldGenLegacyMethod(global::Terraria.WorldBuilding.GenerationProgress progress, global::Terraria.IO.GameConfiguration configuration);
public unsafe class PassLegacy : tml::Terraria.GameContent.Generation.PassLegacy, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public PassLegacy(global::System.String name, global::Terraria.GameContent.Generation.WorldGenLegacyMethod method) : base((global::System.String)name, (tml::Terraria.GameContent.Generation.WorldGenLegacyMethod)default!) { }
	public PassLegacy(global::System.String name, global::Terraria.GameContent.Generation.WorldGenLegacyMethod method, global::System.Double weight) : base((global::System.String)name, (tml::Terraria.GameContent.Generation.WorldGenLegacyMethod)default!) { }
	public new virtual global::System.String Name { get { return default!; } set { } }
	public new virtual global::System.Double Weight { get { return default!; } set { } }
	protected new virtual void ApplyPass(global::Terraria.WorldBuilding.GenerationProgress progress, global::Terraria.IO.GameConfiguration configuration) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
