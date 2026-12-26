#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace ReLogic.Graphics {
public sealed unsafe class DynamicSpriteFont : global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public sealed unsafe class SpriteCharacterCollection {
		public SpriteCharacterCollection() { }
		public global::ReLogic.Graphics.DynamicSpriteFont.SpriteCharacterData get_Item(global::System.Char character) { return default!; }
	}
	public unsafe struct SpriteCharacterData {
		public global::Microsoft.Xna.Framework.Vector3 Kerning;
		public global::Microsoft.Xna.Framework.Rectangle Padding;
		public global::Microsoft.Xna.Framework.Rectangle Glyph;
		public global::Microsoft.Xna.Framework.Graphics.Texture2D Texture;
	}
	public DynamicSpriteFont() { }
	public DynamicSpriteFont(global::Microsoft.Xna.Framework.Graphics.SpriteFont font) { }
	public global::ReLogic.Graphics.DynamicSpriteFont.SpriteCharacterCollection get_SpriteCharacters() { return default!; }
	public global::System.Int32 get_LineSpacing() { return default!; }
	public global::System.Single get_CharacterSpacing() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 MeasureString(global::System.String text) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 MeasureString(global::System.Text.StringBuilder text) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.SpriteFont op_Implicit(global::ReLogic.Graphics.DynamicSpriteFont font) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
