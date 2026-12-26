#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics {
public unsafe struct SpriteViewMatrix : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.SpriteViewMatrix __v;
	internal tml::Terraria.Graphics.SpriteViewMatrix __Tml => __v;
	public SpriteViewMatrix(tml::Terraria.Graphics.SpriteViewMatrix v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpriteViewMatrix(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Vector2 get_Zoom() { return default!; }
	public void set_Zoom(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Translation() { return default!; }
	public global::Microsoft.Xna.Framework.Matrix get_ZoomMatrix() { return default!; }
	public global::Microsoft.Xna.Framework.Matrix get_TransformationMatrix() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.SpriteEffects get_Effects() { return default!; }
	public global::Microsoft.Xna.Framework.Matrix get_EffectMatrix() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct VertexColors {
	private readonly tml::Terraria.Graphics.VertexColors __v;
	internal tml::Terraria.Graphics.VertexColors __Tml => __v;
	public VertexColors(tml::Terraria.Graphics.VertexColors v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Graphics.Color TopLeftColor;
	public global::Microsoft.Xna.Framework.Graphics.Color TopRightColor;
	public global::Microsoft.Xna.Framework.Graphics.Color BottomLeftColor;
	public global::Microsoft.Xna.Framework.Graphics.Color BottomRightColor;
	public VertexColors(global::Microsoft.Xna.Framework.Graphics.Color color) { }
}
public unsafe struct Camera : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Camera __v;
	internal tml::Terraria.Graphics.Camera __Tml => __v;
	public Camera(tml::Terraria.Graphics.Camera v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Camera(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Vector2 get_UnscaledPosition() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_ScaledPosition() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_ScaledSize() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct TileBatch : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.TileBatch __v;
	internal tml::Terraria.Graphics.TileBatch __Tml => __v;
	public TileBatch(tml::Terraria.Graphics.TileBatch v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TileBatch(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Terraria.Graphics.VertexColors colors, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector4 destination, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Terraria.Graphics.VertexColors colors, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single rotation) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, ref global::Terraria.Graphics.VertexColors colors, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public void Begin(global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::Microsoft.Xna.Framework.Graphics.BlendState blendState, global::Microsoft.Xna.Framework.Graphics.SamplerState samplerState, global::Microsoft.Xna.Framework.Graphics.DepthStencilState depthStencilState, global::Microsoft.Xna.Framework.Graphics.RasterizerState rasterizerState, global::Microsoft.Xna.Framework.Graphics.Effect effect, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Matrix> transformMatrix, global::System.Boolean defferedBatch) { }
	public void End() { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
