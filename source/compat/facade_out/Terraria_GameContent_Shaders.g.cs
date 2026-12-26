#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Shaders {
public sealed unsafe class WaterShaderData : tml::Terraria.GameContent.Shaders.WaterShaderData, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public WaterShaderData() : base((global::System.String)default!) { }
	public void QueueRipple(global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color waveData, global::Microsoft.Xna.Framework.Vector2 size, global::Terraria.GameContent.Shaders.RippleShape shape, global::System.Single rotation) { }
	public void QueueRipple(global::Microsoft.Xna.Framework.Vector2 position, global::System.Single strength, global::Microsoft.Xna.Framework.Vector2 size, global::Terraria.GameContent.Shaders.RippleShape shape, global::System.Single rotation) { }
	public global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Effect> Shader { get { return default!; } }
	public global::Microsoft.Xna.Framework.Graphics.Effect RequiredShader { get { return default!; } }
	public global::System.Boolean IsLoaded { get { return default!; } }
	public void Load() { }
	public void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum RippleShape : global::System.Int32 {
	None = 0,
	Square = 1,
	Circle = 2,
}
}
