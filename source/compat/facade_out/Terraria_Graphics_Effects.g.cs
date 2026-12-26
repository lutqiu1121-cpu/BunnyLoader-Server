#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.Effects {
public unsafe struct Filter : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Effects.Filter __v;
	internal tml::Terraria.Graphics.Effects.Filter __Tml => __v;
	public Filter(tml::Terraria.Graphics.Effects.Filter v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Filter(global::Terraria.Graphics.Shaders.ScreenShaderData shader, global::Terraria.Graphics.Effects.EffectPriority priority) { }
	public Filter(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public global::Terraria.Graphics.Shaders.ScreenShaderData GetShader() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class Filters {
	public static ref global::Terraria.Graphics.Effects.FilterManager get_Scene() { return ref __r721935041; }
	private static global::Terraria.Graphics.Effects.FilterManager __r721935041;
}
public unsafe struct FilterManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Effects.FilterManager __v;
	internal tml::Terraria.Graphics.Effects.FilterManager __Tml => __v;
	public FilterManager(tml::Terraria.Graphics.Effects.FilterManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public FilterManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.Graphics.Effects.Filter get_Item(global::System.String key) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct OverlayManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Effects.OverlayManager __v;
	internal tml::Terraria.Graphics.Effects.OverlayManager __Tml => __v;
	public OverlayManager(tml::Terraria.Graphics.Effects.OverlayManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public OverlayManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum RenderLayers : global::System.Int32 {
	Sky = 0,
	Landscape = 1,
	Background = 2,
	InWorldUI = 3,
	BackgroundWater = 4,
	Walls = 5,
	TilesAndNPCs = 6,
	Entities = 7,
	ForegroundWater = 8,
	All = 9,
}
public enum EffectPriority : global::System.Int32 {
	VeryLow = 0,
	Low = 1,
	Medium = 2,
	High = 3,
	VeryHigh = 4,
}
}
