#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Map {
public unsafe class MapHelper {
	public static ref global::BunnyLoader.Interop.GameArray<global::System.UInt16> get_wallLookup() { return ref __r1519320771; }
	private static global::BunnyLoader.Interop.GameArray<global::System.UInt16> __r1519320771;
}
public unsafe struct MapOverlayDrawContext {
	private readonly tml::Terraria.Map.MapOverlayDrawContext __v;
	internal tml::Terraria.Map.MapOverlayDrawContext __Tml => __v;
	public MapOverlayDrawContext(tml::Terraria.Map.MapOverlayDrawContext v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Vector2 _mapPosition;
	public global::Microsoft.Xna.Framework.Vector2 _mapOffset;
	public global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> _clippingRect;
	public global::System.Single _mapScale;
	public global::System.Single _drawScale;
	public global::System.Single _opacity;
}
public unsafe struct IMapLayer : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Map.IMapLayer __v;
	internal tml::Terraria.Map.IMapLayer __Tml => __v;
	public IMapLayer(tml::Terraria.Map.IMapLayer v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IMapLayer(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
