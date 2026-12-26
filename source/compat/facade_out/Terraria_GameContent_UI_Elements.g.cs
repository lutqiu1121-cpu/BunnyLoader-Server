#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.UI.Elements {
public unsafe class AWorldListItem : tml::Terraria.GameContent.UI.Elements.AWorldListItem {
	public AWorldListItem() : base() { }
	public AWorldListItem(global::Terraria.IO.WorldFileData data) : base() { }
	public new global::Terraria.IO.WorldFileData Data { get { return default!; } }
	public global::Terraria.IO.WorldFileData get__data() { return default!; }
}
public unsafe class UIPanel : tml::Terraria.GameContent.UI.Elements.UIPanel {
	public global::Microsoft.Xna.Framework.Graphics.Color BorderColor;
	public global::Microsoft.Xna.Framework.Graphics.Color BackgroundColor;
	public UIPanel() : base() { }
	public UIPanel(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> customBackground, global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> customBorder, global::System.Int32 customCornerSize, global::System.Int32 customBarSize) : base() { }
	public new virtual global::Terraria.UI.UIElement Parent { get { return default!; } }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.UI.UIElement> Children { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.UI.SnapPoint> GetSnapPoints() { return default!; }
	public new virtual void ExecuteRecursively(global::Terraria.UI.UIElement.UIElementAction action) { }
	protected new virtual void DrawSelf(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void DrawChildren(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void ApplyClipping(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> clip) { }
	public new virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	protected internal new virtual global::System.Single GetChildMaxHeight(global::Terraria.UI.UIElement child, global::System.Single parentHeight) { return default!; }
	public new virtual global::System.Boolean ContainsPoint(global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Rectangle GetViewCullingArea() { return default!; }
	public new virtual void LeftMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOver(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOut(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void ScrollWheel(global::Terraria.UI.UIScrollWheelEvent evt) { }
}
public unsafe class UIText : tml::Terraria.GameContent.UI.Elements.UIText {
	public UIText(global::System.String text, global::System.Single textScale, global::System.Boolean large) : base((global::System.String)text, (global::System.Single)textScale, (global::System.Boolean)large) { }
	public UIText(global::Terraria.Localization.LocalizedText text, global::System.Single textScale, global::System.Boolean large) : base((global::System.String)default!, (global::System.Single)textScale, (global::System.Boolean)large) { }
	public void SetText(global::Terraria.Localization.LocalizedText text) { }
	public new virtual global::Terraria.UI.UIElement Parent { get { return default!; } }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.UI.UIElement> Children { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.UI.SnapPoint> GetSnapPoints() { return default!; }
	public new virtual void ExecuteRecursively(global::Terraria.UI.UIElement.UIElementAction action) { }
	protected new virtual void DrawSelf(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void DrawChildren(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void ApplyClipping(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> clip) { }
	public new virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	protected internal new virtual global::System.Single GetChildMaxHeight(global::Terraria.UI.UIElement child, global::System.Single parentHeight) { return default!; }
	public new virtual global::System.Boolean ContainsPoint(global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Rectangle GetViewCullingArea() { return default!; }
	public new virtual void LeftMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOver(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOut(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void ScrollWheel(global::Terraria.UI.UIScrollWheelEvent evt) { }
}
public unsafe class UIImage : tml::Terraria.GameContent.UI.Elements.UIImage {
	public UIImage() : base() { }
	public UIImage(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> texture) : base() { }
	public UIImage(global::Microsoft.Xna.Framework.Graphics.Texture2D nonReloadingTexture) : base() { }
	public new virtual global::Terraria.UI.UIElement Parent { get { return default!; } }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.UI.UIElement> Children { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.UI.SnapPoint> GetSnapPoints() { return default!; }
	public new virtual void ExecuteRecursively(global::Terraria.UI.UIElement.UIElementAction action) { }
	protected new virtual void DrawSelf(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void DrawChildren(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void ApplyClipping(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> clip) { }
	public new virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	protected internal new virtual global::System.Single GetChildMaxHeight(global::Terraria.UI.UIElement child, global::System.Single parentHeight) { return default!; }
	public new virtual global::System.Boolean ContainsPoint(global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Rectangle GetViewCullingArea() { return default!; }
	public new virtual void LeftMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOver(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOut(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void ScrollWheel(global::Terraria.UI.UIScrollWheelEvent evt) { }
}
public unsafe class UIList : tml::Terraria.GameContent.UI.Elements.UIList {
	public UIList() : base() { }
	public virtual void Add(global::Terraria.UI.UIElement item) { }
	public new virtual global::Terraria.UI.UIElement Parent { get { return default!; } }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.UI.UIElement> Children { get { return default!; } }
	public new virtual global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.UI.SnapPoint> GetSnapPoints() { return default!; }
	public new virtual void ExecuteRecursively(global::Terraria.UI.UIElement.UIElementAction action) { }
	protected new virtual void DrawSelf(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void DrawChildren(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected new virtual void ApplyClipping(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> clip) { }
	public new virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	protected internal new virtual global::System.Single GetChildMaxHeight(global::Terraria.UI.UIElement child, global::System.Single parentHeight) { return default!; }
	public new virtual global::System.Boolean ContainsPoint(global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Rectangle GetViewCullingArea() { return default!; }
	public new virtual void LeftMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void LeftDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void RightDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MiddleDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton1DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2Click(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void XButton2DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOver(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void MouseOut(global::Terraria.UI.UIMouseEvent evt) { }
	public new virtual void ScrollWheel(global::Terraria.UI.UIScrollWheelEvent evt) { }
}
}
