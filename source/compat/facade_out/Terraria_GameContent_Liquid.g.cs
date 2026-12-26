#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Liquid {
public unsafe struct LiquidRenderer : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Liquid.LiquidRenderer __v;
	internal tml::Terraria.GameContent.Liquid.LiquidRenderer __Tml => __v;
	public LiquidRenderer(tml::Terraria.GameContent.Liquid.LiquidRenderer v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LiquidRenderer(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::ReLogic.Content.AssetArray<global::Microsoft.Xna.Framework.Graphics.Texture2D> get__liquidTextures() { return ref __r130147831; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::ReLogic.Content.AssetArray<global::Microsoft.Xna.Framework.Graphics.Texture2D> __r130147831;
}
}
