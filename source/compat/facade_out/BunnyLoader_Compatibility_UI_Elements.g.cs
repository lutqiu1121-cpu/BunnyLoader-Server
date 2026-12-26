#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.UI.Elements {
public unsafe class UIPanel : global::Terraria.GameContent.UI.Elements.UIPanel {
	public UIPanel() : base() { }
	public UIPanel(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> background, global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> border, global::System.Int32 cornerSize, global::System.Int32 barSize) : base() { }
}
public unsafe class UIText : global::Terraria.GameContent.UI.Elements.UIText {
	public UIText(global::System.String text, global::System.Single textScale, global::System.Boolean large) : base((global::System.String)text, (global::System.Single)textScale, (global::System.Boolean)large) { }
	public UIText(global::Terraria.Localization.LocalizedText text, global::System.Single textScale, global::System.Boolean large) : base((global::System.String)default!, (global::System.Single)textScale, (global::System.Boolean)large) { }
}
public unsafe class UIImage : global::Terraria.GameContent.UI.Elements.UIImage {
	public UIImage() : base() { }
	public UIImage(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> texture) : base() { }
	public UIImage(global::Microsoft.Xna.Framework.Graphics.Texture2D texture) : base() { }
}
}
