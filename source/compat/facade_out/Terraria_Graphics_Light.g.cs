#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.Light {
public enum LightMode : global::System.Int32 {
	White = 0,
	Retro = 1,
	Trippy = 2,
	Color = 3,
}
public unsafe struct LightMap : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Light.LightMap __v;
	internal tml::Terraria.Graphics.Light.LightMap __Tml => __v;
	public LightMap(tml::Terraria.Graphics.Light.LightMap v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LightMap(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Vector3 get_LightDecayThroughWater() { return default!; }
	public void set_LightDecayThroughWater(global::Microsoft.Xna.Framework.Vector3 @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct LegacyLighting : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Light.LegacyLighting __v;
	internal tml::Terraria.Graphics.Light.LegacyLighting __Tml => __v;
	public LegacyLighting(tml::Terraria.Graphics.Light.LegacyLighting v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LegacyLighting(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Int32 get_Mode() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class On_TileLightScanner {
	public unsafe delegate void orig_GetTileLight(global::Terraria.Graphics.Light.TileLightScanner self, global::System.Int32 x, global::System.Int32 y, out global::Microsoft.Xna.Framework.Vector3 outputColor);
	public unsafe delegate void hook_GetTileLight(global::Terraria.Graphics.Light.On_TileLightScanner.orig_GetTileLight orig, global::Terraria.Graphics.Light.TileLightScanner self, global::System.Int32 x, global::System.Int32 y, out global::Microsoft.Xna.Framework.Vector3 outputColor);
	public static void add_GetTileLight(global::Terraria.Graphics.Light.On_TileLightScanner.hook_GetTileLight @value) { }
}
public unsafe struct TileLightScanner : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Light.TileLightScanner __v;
	internal tml::Terraria.Graphics.Light.TileLightScanner __Tml => __v;
	public TileLightScanner(tml::Terraria.Graphics.Light.TileLightScanner v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TileLightScanner(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class On_LightingEngine {
	public unsafe delegate void orig_UpdateLightDecay(global::Terraria.Graphics.Light.LightingEngine self);
	public unsafe delegate void hook_UpdateLightDecay(global::Terraria.Graphics.Light.On_LightingEngine.orig_UpdateLightDecay orig, global::Terraria.Graphics.Light.LightingEngine self);
	public static void add_UpdateLightDecay(global::Terraria.Graphics.Light.On_LightingEngine.hook_UpdateLightDecay @value) { }
}
public unsafe struct LightingEngine : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Light.LightingEngine __v;
	internal tml::Terraria.Graphics.Light.LightingEngine __Tml => __v;
	public LightingEngine(tml::Terraria.Graphics.Light.LightingEngine v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LightingEngine(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Terraria.Graphics.Light.LightMap get__workingLightMap() { return ref __r748346160; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Graphics.Light.LightMap __r748346160;
}
}
