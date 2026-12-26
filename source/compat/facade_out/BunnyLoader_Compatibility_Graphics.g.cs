#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Graphics {
public sealed unsafe class NativeUiCanvas {
	public NativeUiCanvas(global::BunnyLoader.Interop.GameObject template) { }
	public static global::BunnyLoader.Compatibility.Graphics.NativeUiCanvas CreateForCurrentUi() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeTextureReadback {
	public NativeTextureReadback(global::Microsoft.Xna.Framework.Graphics.Texture2D source, global::BunnyLoader.Compatibility.Graphics.NativeUiCanvas canvas) { }
	public global::System.Int32 get_Width() { return default!; }
	public global::System.Int32 get_Height() { return default!; }
	public global::System.Boolean TryGetRgba(out global::System.Byte[] pixels) { pixels = default!; return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeSpriteShader {
	public unsafe struct Resources {
		public Resources(global::System.Int64 Definitions, global::System.Int64 Controls, global::System.Int64 CompiledPrograms, global::System.Int64 Retiring, global::System.Int64 DeletedPrograms, global::System.Int64 ContextEpoch) { }
		public global::System.Int64 get_ContextEpoch() { return default!; }
	}
	public NativeSpriteShader(global::System.String name, global::System.String source) { }
	public NativeSpriteShader(global::System.String name, global::System.String vertexSource, global::System.String fragmentSource) { }
	public global::BunnyLoader.Compatibility.Graphics.NativeSpriteShaderTexture CreateProceduralTexture(global::System.ReadOnlySpan<global::System.Single> parameters) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.NativeSpriteShaderTexture CreateImageTexture(global::Microsoft.Xna.Framework.Graphics.Texture2D source, global::System.ReadOnlySpan<global::System.Single> parameters) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.NativeSpriteShaderTexture CreateAdditiveImageTexture(global::Microsoft.Xna.Framework.Graphics.Texture2D source) { return default!; }
	public void Dispose() { }
	public static global::BunnyLoader.Compatibility.Graphics.NativeSpriteShader.Resources GetResources() { return default!; }
}
public sealed unsafe class NativeRgbaTexture {
	public NativeRgbaTexture(global::System.Int32 width, global::System.Int32 height, global::System.ReadOnlySpan<global::System.Byte> rgba) { }
	public global::Microsoft.Xna.Framework.Graphics.Texture2D get_Texture() { return default!; }
	public static global::BunnyLoader.Compatibility.Graphics.NativeRgbaTexture FromColors(global::System.Int32 width, global::System.Int32 height, global::System.ReadOnlySpan<global::Microsoft.Xna.Framework.Graphics.Color> colors) { return default!; }
	public void Dispose() { }
}
public sealed unsafe class SpriteBatchSnapshot {
	public static void Watch() { }
	public static global::BunnyLoader.Compatibility.Graphics.SpriteBatchSnapshot Capture(global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch) { return default!; }
	public void Resume(global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.SpriteSortMode> sorting) { }
}
public unsafe class GameShaders {
	public sealed unsafe class MiscShaderDictionary {
		public global::BunnyLoader.Compatibility.Graphics.MiscShaderData get_Item(global::System.String key) { return default!; }
		public void set_Item(global::System.String key, global::BunnyLoader.Compatibility.Graphics.MiscShaderData @value) { }
	}
	public static global::Terraria.Graphics.Shaders.ArmorShaderDataSet get_Armor() { return default!; }
	public static global::Terraria.Graphics.Shaders.HairShaderDataSet get_Hair() { return default!; }
	public static global::BunnyLoader.Compatibility.Graphics.GameShaders.MiscShaderDictionary get_Misc() { return default!; }
}
public unsafe class MiscShaderData : global::BunnyLoader.Interop.IGameObject {
	public MiscShaderData(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public virtual global::System.IntPtr get_Pointer() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Effect get_Shader() { return default!; }
	public virtual void Apply(global::System.Nullable<global::Terraria.DataStructures.DrawData> drawData) { }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseColor(global::Microsoft.Xna.Framework.Graphics.Color @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseColor(global::Microsoft.Xna.Framework.Vector3 @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseSecondaryColor(global::Microsoft.Xna.Framework.Graphics.Color @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseSecondaryColor(global::Microsoft.Xna.Framework.Vector3 @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseOpacity(global::System.Single @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseSaturation(global::System.Single @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseShaderSpecificData(global::Microsoft.Xna.Framework.Vector4 @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage0(global::System.String path) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage1(global::System.String path) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage2(global::System.String path) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage0(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage1(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage2(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage0(global::Microsoft.Xna.Framework.Graphics.Texture2D @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage1(global::Microsoft.Xna.Framework.Graphics.Texture2D @value) { return default!; }
	public global::BunnyLoader.Compatibility.Graphics.MiscShaderData UseImage2(global::Microsoft.Xna.Framework.Graphics.Texture2D @value) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class OwnedRasterizerState {
	public OwnedRasterizerState() { }
	public static global::Microsoft.Xna.Framework.Graphics.RasterizerState WithScissor(global::Microsoft.Xna.Framework.Graphics.RasterizerState source) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.RasterizerState get_Value() { return default!; }
}
public sealed unsafe class DynamicLightQueue {
	public DynamicLightQueue() { }
	public void Dispose() { }
}
public sealed unsafe class SkyManager : global::BunnyLoader.Compatibility.Graphics.EffectManager<global::BunnyLoader.Compatibility.Graphics.CustomSky> {
	public SkyManager() : base() { }
	private static global::BunnyLoader.Compatibility.Graphics.SkyManager __instance;
	public static global::BunnyLoader.Compatibility.Graphics.SkyManager get_Instance() { global::System.Console.WriteLine("[SKY] get Instance"); return __instance ??= new global::BunnyLoader.Compatibility.Graphics.SkyManager(); }
}
public abstract unsafe class EffectManager<T0> where T0 : global::BunnyLoader.Compatibility.Graphics.GameEffect {
	private readonly global::System.Collections.Generic.Dictionary<global::System.String, T0> __effects = new global::System.Collections.Generic.Dictionary<global::System.String, T0>();
	public EffectManager() { }
	public global::System.Collections.Generic.IReadOnlyDictionary<global::System.String, T0> get_Effects() { return __effects; }
	public T0 get_Item(global::System.String key) { return __effects.TryGetValue(key, out var v) ? v : default!; }
	public void set_Item(global::System.String key, T0 @value) { global::System.Console.WriteLine("[EM] set " + key); __effects[key] = @value; }
	public T0 Activate(global::System.String name, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return __effects.TryGetValue(name, out var v) ? v : default!; }
	public void Deactivate(global::System.String name, global::System.Object[] args) { __effects.Remove(name); }
	public virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	public virtual void DrawToDepth(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Single depth) { }
}
public abstract unsafe class CustomSky : global::BunnyLoader.Compatibility.Graphics.GameEffect {
	public CustomSky() : base() { }
	public abstract void Update(global::Microsoft.Xna.Framework.GameTime gameTime);
	public abstract void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Single minDepth, global::System.Single maxDepth);
	public abstract global::System.Boolean IsActive();
	public abstract void Reset();
	public virtual global::Microsoft.Xna.Framework.Graphics.Color OnTileColor(global::Microsoft.Xna.Framework.Graphics.Color inColor) { return default!; }
	public virtual global::System.Single GetCloudAlpha() { return default!; }
	public override global::System.Boolean IsVisible() { return default!; }
}
public abstract unsafe class GameEffect {
	public GameEffect() { }
	public global::System.Single get_Opacity() { return default!; }
	public void set_Opacity(global::System.Single @value) { }
	public virtual void OnLoad() { }
	public abstract global::System.Boolean IsVisible();
	public abstract void Activate(global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args);
	public abstract void Deactivate(global::System.Object[] args);
}
public sealed unsafe class Filter {
	public Filter(global::BunnyLoader.Compatibility.Graphics.ScreenShaderData shader, global::BunnyLoader.Compatibility.Graphics.EffectPriority priority) { global::System.Console.WriteLine("[FILTER] ctor compat"); }
	public Filter(global::Terraria.Graphics.Shaders.ScreenShaderData shader, global::BunnyLoader.Compatibility.Graphics.EffectPriority priority) { }
	public void Load() { }
	public global::System.Boolean get_IsLoaded() { return default!; }
	public global::System.Boolean IsActive() { return default!; }
	public void Activate(global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { }
	public void Deactivate() { }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData GetShader() { return default!; }
}
public unsafe class Filters {
	private static global::BunnyLoader.Compatibility.Graphics.FilterCollection __scene;
	public static global::BunnyLoader.Compatibility.Graphics.FilterCollection get_Scene() { global::System.Console.WriteLine("[FC] get Scene"); return __scene ??= new global::BunnyLoader.Compatibility.Graphics.FilterCollection(); }
}
public sealed unsafe class FilterCollection {
	private readonly global::System.Collections.Generic.Dictionary<global::System.String, global::BunnyLoader.Compatibility.Graphics.Filter> __items = new global::System.Collections.Generic.Dictionary<global::System.String, global::BunnyLoader.Compatibility.Graphics.Filter>();
	public FilterCollection() { }
	public global::BunnyLoader.Compatibility.Graphics.Filter get_Item(global::System.String key) { return __items.TryGetValue(key, out var v) ? v : default!; }
	public void set_Item(global::System.String key, global::BunnyLoader.Compatibility.Graphics.Filter @value) { global::System.Console.WriteLine("[FC] set " + key); __items[key] = @value; }
	public global::BunnyLoader.Compatibility.Graphics.Filter Activate(global::System.String key, global::Microsoft.Xna.Framework.Vector2 position, global::System.Object[] args) { return __items.TryGetValue(key, out var v) ? v : default!; }
	public void Deactivate(global::System.String key) { __items.Remove(key); }
}
public unsafe class ScreenShaderData : global::BunnyLoader.Interop.IGameObject {
	public ScreenShaderData(global::System.String passName) { global::System.Console.WriteLine("[SSD] " + passName); }
	public ScreenShaderData(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public ScreenShaderData(global::Terraria.Ref<global::Microsoft.Xna.Framework.Graphics.Effect> shader, global::System.String passName) { }
	public virtual global::System.IntPtr get_Pointer() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Effect get_RequiredShader() { return default!; }
	public global::System.Single get_Intensity() { return default!; }
	public virtual void Load() { }
	public virtual void Apply() { }
	public virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseColor(global::Microsoft.Xna.Framework.Vector3 @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseColor(global::System.Single r, global::System.Single g, global::System.Single b) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseColor(global::Microsoft.Xna.Framework.Graphics.Color @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseOpacity(global::System.Single @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseIntensity(global::System.Single @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseProgress(global::System.Single @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseTargetPosition(global::Microsoft.Xna.Framework.Vector2 @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseDirection(global::Microsoft.Xna.Framework.Vector2 @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseSecondaryColor(global::Microsoft.Xna.Framework.Graphics.Color @value) { return this; }
	public global::BunnyLoader.Compatibility.Graphics.ScreenShaderData UseImage(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { return this; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum EffectPriority : global::System.Int32 {
	VeryLow = 0,
	Low = 1,
	Medium = 2,
	High = 3,
	VeryHigh = 4,
}
public sealed unsafe class VertexStrip : global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color StripColorFunction(global::System.Single progressOnStrip);
	public unsafe delegate global::System.Single StripHalfWidthFunction(global::System.Single progressOnStrip);
	public VertexStrip() { }
	public void PrepareStrip(global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> positions, global::BunnyLoader.Interop.GameArray<global::System.Single> rotations, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripColorFunction colorFunction, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripHalfWidthFunction widthFunction, global::Microsoft.Xna.Framework.Vector2 offsetForAllPositions, global::System.Nullable<global::System.Int32> expectedVertexPairsAmount, global::System.Boolean includeBacksides) { }
	public void PrepareStrip(global::Microsoft.Xna.Framework.Vector2[] positions, global::System.Single[] rotations, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripColorFunction colorFunction, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripHalfWidthFunction widthFunction, global::Microsoft.Xna.Framework.Vector2 offsetForAllPositions, global::System.Nullable<global::System.Int32> expectedVertexPairsAmount, global::System.Boolean includeBacksides) { }
	public void PrepareStrip(global::Vector2_DynamicArray_120 positions, global::Float_DynamicArray_120 rotations, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripColorFunction colorFunction, global::BunnyLoader.Compatibility.Graphics.VertexStrip.StripHalfWidthFunction widthFunction, global::Microsoft.Xna.Framework.Vector2 offsetForAllPositions, global::System.Nullable<global::System.Int32> expectedVertexPairsAmount, global::System.Boolean includeBacksides) { }
	public void DrawTrail() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class NativeSpriteShaderTexture {
	public global::System.Boolean get_IsDisposed() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Texture2D get_Texture() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class ScopedAdditiveSubmission {
	public ScopedAdditiveSubmission(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.BlendState additiveState, global::System.Func<global::Microsoft.Xna.Framework.Graphics.Texture2D, global::BunnyLoader.Compatibility.Graphics.NativeSpriteShaderTexture> factory) { }
	public global::System.Collections.Generic.IReadOnlyList<global::System.String> get_Errors() { return default!; }
	public static global::System.Int32 get_CachedViews() { return default!; }
	public static void SetDrainedCallback(global::System.Action callback) { }
	public static void Install() { }
	public static global::BunnyLoader.Compatibility.Graphics.ScopedAdditiveSubmission ForFrame(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.BlendState additiveState, global::System.Func<global::Microsoft.Xna.Framework.Graphics.Texture2D, global::BunnyLoader.Compatibility.Graphics.NativeSpriteShaderTexture> factory) { return default!; }
	public static void RetireAll() { }
	public void Dispose() { }
}
public unsafe class On_OverlayManager {
	public unsafe delegate void orig_Draw(global::Terraria.Graphics.Effects.OverlayManager self, global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::Terraria.Graphics.Effects.RenderLayers layer, global::System.Boolean beginSpriteBatch);
	public unsafe delegate void hook_Draw(global::BunnyLoader.Compatibility.Graphics.On_OverlayManager.orig_Draw original, global::Terraria.Graphics.Effects.OverlayManager self, global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::Terraria.Graphics.Effects.RenderLayers layer, global::System.Boolean beginSpriteBatch);
	public static void add_Draw(global::BunnyLoader.Compatibility.Graphics.On_OverlayManager.hook_Draw @value) { }
}
public unsafe class NativeSpriteGeometry {
}
public sealed unsafe class PrimitiveEffect {
	public PrimitiveEffect(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.String name, global::System.String vertexSource, global::System.String fragmentSource) { }
	public void ApplyWithBlend(global::System.ReadOnlySpan<global::System.Single> parameters, global::System.ReadOnlySpan<global::Microsoft.Xna.Framework.Graphics.Texture2D> inputs, global::Microsoft.Xna.Framework.Graphics.BlendState blend, global::System.Int32 inputFlipParameter, global::System.Boolean staticPixels) { }
	public void Dispose() { }
}
}
