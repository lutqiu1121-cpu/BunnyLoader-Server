#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.Renderers {
public unsafe class On_LegacyPlayerRenderer {
	public unsafe delegate void orig_DrawPlayerHead(global::Terraria.Graphics.Renderers.LegacyPlayerRenderer self, global::Terraria.Graphics.Camera camera, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 position, global::System.Single alpha, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.Color borderColor);
	public unsafe delegate void hook_DrawPlayerHead(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.orig_DrawPlayerHead orig, global::Terraria.Graphics.Renderers.LegacyPlayerRenderer self, global::Terraria.Graphics.Camera camera, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 position, global::System.Single alpha, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.Color borderColor);
	public unsafe delegate void orig_DrawPlayer(global::Terraria.Graphics.Renderers.LegacyPlayerRenderer self, global::Terraria.Graphics.Camera camera, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 position, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 rotationOrigin, global::System.Single shadow, global::System.Single scale, global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> positionalOffsets);
	public unsafe delegate void hook_DrawPlayer(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.orig_DrawPlayer orig, global::Terraria.Graphics.Renderers.LegacyPlayerRenderer self, global::Terraria.Graphics.Camera camera, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 position, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 rotationOrigin, global::System.Single shadow, global::System.Single scale, global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> positionalOffsets);
	public static void add_DrawPlayerHead(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.hook_DrawPlayerHead @value) { }
	public static void remove_DrawPlayerHead(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.hook_DrawPlayerHead @value) { }
	public static void add_DrawPlayer(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.hook_DrawPlayer @value) { }
	public static void remove_DrawPlayer(global::Terraria.Graphics.Renderers.On_LegacyPlayerRenderer.hook_DrawPlayer @value) { }
}
public unsafe struct LegacyPlayerRenderer : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Renderers.LegacyPlayerRenderer __v;
	internal tml::Terraria.Graphics.Renderers.LegacyPlayerRenderer __Tml => __v;
	public LegacyPlayerRenderer(tml::Terraria.Graphics.Renderers.LegacyPlayerRenderer v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LegacyPlayerRenderer(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref readonly global::Microsoft.Xna.Framework.Graphics.SamplerState get_MountedSamplerState() { return ref __r1829404551; }
	public void DrawPlayer(global::Terraria.Graphics.Camera camera, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 position, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 rotationOrigin, global::System.Single shadow, global::System.Single scale, global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> positionalOffsets) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r1829404551;
}
}
