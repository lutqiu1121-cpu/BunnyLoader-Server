#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Drawing {
public unsafe struct TileDrawInfo {
	public global::System.Int32 tileWidth;
	public global::System.Int32 tileHeight;
	public global::System.Int32 tileTop;
	public global::System.Int32 halfBrickHeight;
	public global::Microsoft.Xna.Framework.Graphics.Texture2D drawTexture;
	public global::System.Int32 tileFrameX;
	public global::System.Int32 tileFrameY;
	public global::System.Int32 addFrX;
	public global::System.Int32 addFrY;
	public global::System.Int32 typeCache;
	public global::Terraria.Tile tileCache;
	public global::Microsoft.Xna.Framework.Graphics.Color tileLight;
	public global::Microsoft.Xna.Framework.Graphics.SpriteEffects tileSpriteEffect;
}
}
