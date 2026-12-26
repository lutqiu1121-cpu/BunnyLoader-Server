#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.Capture {
public unsafe struct CaptureBiome : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Capture.CaptureBiome __v;
	internal tml::Terraria.Graphics.Capture.CaptureBiome __Tml => __v;
	public CaptureBiome(tml::Terraria.Graphics.Capture.CaptureBiome v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public enum TileColorStyle : global::System.Int32 {
		Normal = 0,
		Jungle = 1,
		Crimson = 2,
		Corrupt = 3,
		Mushroom = 4,
	}
	public CaptureBiome(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
