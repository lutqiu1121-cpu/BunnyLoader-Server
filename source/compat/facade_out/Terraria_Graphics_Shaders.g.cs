#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.Shaders {
public unsafe struct ArmorShaderDataSet : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.ArmorShaderDataSet __v;
	internal tml::Terraria.Graphics.Shaders.ArmorShaderDataSet __Tml => __v;
	public ArmorShaderDataSet(tml::Terraria.Graphics.Shaders.ArmorShaderDataSet v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ArmorShaderDataSet(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public M0 BindShader<M0>(global::System.Int32 itemId, M0 shaderData) where M0 : global::BunnyLoader.Interop.IGameObject { return default!; }
	public void Apply(global::System.Int32 shaderId, global::Terraria.Entity entity, global::BunnyLoader.Interop.GameNullable<global::Terraria.DataStructures.DrawData> drawData) { }
	public void ApplySecondary(global::System.Int32 shaderId, global::Terraria.Entity entity, global::BunnyLoader.Interop.GameNullable<global::Terraria.DataStructures.DrawData> drawData) { }
	public global::Terraria.Graphics.Shaders.ArmorShaderData GetShaderFromItemId(global::System.Int32 type) { return default!; }
	public global::System.Int32 GetShaderIdFromItemId(global::System.Int32 type) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData GetSecondaryShader(global::System.Int32 id, global::Terraria.Player player) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ArmorShaderData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.ArmorShaderData __v;
	internal tml::Terraria.Graphics.Shaders.ArmorShaderData __Tml => __v;
	public ArmorShaderData(tml::Terraria.Graphics.Shaders.ArmorShaderData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ArmorShaderData(global::BunnyLoader.Interop.GameObject shader, global::System.String passName) { }
	public ArmorShaderData(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public ArmorShaderData(global::Terraria.Ref<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public ArmorShaderData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseImage(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> image) { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public void set__uImage(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
	public void Apply(global::Terraria.Entity entity, global::BunnyLoader.Interop.GameNullable<global::Terraria.DataStructures.DrawData> drawData) { }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseColor(global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseColor(global::Microsoft.Xna.Framework.Vector3 color) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseImage(global::System.String path) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseSecondaryColor(global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseSecondaryColor(global::Microsoft.Xna.Framework.Vector3 color) { return default!; }
	public global::Terraria.Graphics.Shaders.ArmorShaderData UseSaturation(global::System.Single saturation) { return default!; }
	public void Apply() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ShaderData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.ShaderData __v;
	internal tml::Terraria.Graphics.Shaders.ShaderData __Tml => __v;
	public ShaderData(tml::Terraria.Graphics.Shaders.ShaderData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ShaderData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void Apply() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct HairShaderDataSet : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.HairShaderDataSet __v;
	internal tml::Terraria.Graphics.Shaders.HairShaderDataSet __Tml => __v;
	public HairShaderDataSet(tml::Terraria.Graphics.Shaders.HairShaderDataSet v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public HairShaderDataSet(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public M0 BindShader<M0>(global::System.Int32 itemId, M0 shaderData) where M0 : global::BunnyLoader.Interop.IGameObject { return default!; }
	public void Apply(global::System.Int16 shaderId, global::Terraria.Player player, global::BunnyLoader.Interop.GameNullable<global::Terraria.DataStructures.DrawData> drawData) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ScreenShaderData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.ScreenShaderData __v;
	internal tml::Terraria.Graphics.Shaders.ScreenShaderData __Tml => __v;
	public ScreenShaderData(tml::Terraria.Graphics.Shaders.ScreenShaderData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ScreenShaderData(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public ScreenShaderData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref readonly global::Microsoft.Xna.Framework.Graphics.Effect get_Shader() { return ref __r2051768714; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.Effect __r2051768714;
}
public unsafe struct MiscShaderData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.Shaders.MiscShaderData __v;
	internal tml::Terraria.Graphics.Shaders.MiscShaderData __Tml => __v;
	public MiscShaderData(tml::Terraria.Graphics.Shaders.MiscShaderData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public MiscShaderData(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public MiscShaderData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Microsoft.Xna.Framework.Vector3 get__uColor() { return ref __r1372792412; }
	public ref global::System.Single get__uSaturation() { return ref __r744374967; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector3 __r1372792412;
	private static global::System.Single __r744374967;
}
}
