#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Chat {
public unsafe class ChatManager {
	public static readonly global::Microsoft.Xna.Framework.Vector2[] ShadowDirections;
	public static void Register<M0>(global::System.String[] names) where M0 : global::BunnyLoader.Compatibility.Chat.ITagHandler, new() { }
	public static global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.Chat.TextSnippet> ParseMessage(global::System.String text, global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public static void ConvertNormalSnippets(global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets) { }
	public static global::Microsoft.Xna.Framework.Vector2 GetStringSize(global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 GetStringSize(global::ReLogic.Graphics.DynamicSpriteFont font, global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 DrawColorCodedString(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, out global::System.Int32 hoveredSnippet, global::System.Single maxWidth, global::System.Boolean ignoreColors, global::System.Int32 maxLines) { hoveredSnippet = default!; return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 DrawColorCodedString(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Boolean ignoreColors, global::System.Int32 maxLines) { return default!; }
	public static void DrawColorCodedStringShadow(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Single spread, global::System.Int32 maxLines) { }
	public static void DrawColorCodedStringShadow(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Single spread) { }
	public static global::Microsoft.Xna.Framework.Vector2 DrawColorCodedStringWithShadow(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Single spread) { return default!; }
}
public unsafe class TextSnippet {
	public global::System.String Text;
	public global::Microsoft.Xna.Framework.Graphics.Color Color;
	public global::System.Single Scale;
	public TextSnippet(global::System.String text) { }
	public TextSnippet(global::System.String text, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single scale) { }
	public virtual void Update() { }
	public virtual void OnHover() { }
	public virtual void OnClick() { }
	public virtual global::Microsoft.Xna.Framework.Graphics.Color GetVisibleColor() { return default!; }
	public virtual global::System.Boolean UniqueDraw(global::System.Boolean justCheckingString, out global::Microsoft.Xna.Framework.Vector2 size, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single scale) { size = default!; return default!; }
	public virtual global::BunnyLoader.Compatibility.Chat.TextSnippet CopyMorph(global::System.String newText) { return default!; }
	public virtual global::System.Single GetStringLength(global::ReLogic.Graphics.DynamicSpriteFont font) { return default!; }
	public virtual global::System.String ToString() { return default!; }
	internal virtual global::Terraria.UI.Chat.TextSnippet ToNative() { return default!; }
}
public unsafe class On_ChatManager {
	public unsafe delegate void orig_DrawColorCodedStringShadow_SpriteBatch_DynamicSpriteFont_TextSnippetArray_Vector2_Color_float_Vector2_Vector2_float_float(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Single spread);
	public unsafe delegate void hook_DrawColorCodedStringShadow_SpriteBatch_DynamicSpriteFont_TextSnippetArray_Vector2_Color_float_Vector2_Vector2_float_float(global::BunnyLoader.Compatibility.Chat.On_ChatManager.orig_DrawColorCodedStringShadow_SpriteBatch_DynamicSpriteFont_TextSnippetArray_Vector2_Color_float_Vector2_Vector2_float_float orig, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::ReLogic.Graphics.DynamicSpriteFont font, global::BunnyLoader.Compatibility.Chat.TextSnippet[] snippets, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 baseScale, global::System.Single maxWidth, global::System.Single spread);
	public static void add_DrawColorCodedStringShadow_SpriteBatch_DynamicSpriteFont_TextSnippetArray_Vector2_Color_float_Vector2_Vector2_float_float(global::BunnyLoader.Compatibility.Chat.On_ChatManager.hook_DrawColorCodedStringShadow_SpriteBatch_DynamicSpriteFont_TextSnippetArray_Vector2_Color_float_Vector2_Vector2_float_float @value) { }
}
public unsafe interface ITagHandler {
	public abstract global::BunnyLoader.Compatibility.Chat.TextSnippet Parse(global::System.String text, global::Microsoft.Xna.Framework.Graphics.Color baseColor, global::System.String options);
}
}
