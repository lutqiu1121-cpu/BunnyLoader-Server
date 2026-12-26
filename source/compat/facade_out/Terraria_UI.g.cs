#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.UI {
public unsafe struct StyleDimension {
	private readonly tml::Terraria.UI.StyleDimension __v;
	internal tml::Terraria.UI.StyleDimension __Tml => __v;
	public StyleDimension(tml::Terraria.UI.StyleDimension v) { this.__v = v; }
	public static global::Terraria.UI.StyleDimension Fill;
	public global::System.Single Pixels;
	public global::System.Single Precent;
	public StyleDimension(global::System.Single pixels, global::System.Single precent) { this.Pixels = pixels; this.Precent = precent; }
	public void Set(global::System.Single pixels, global::System.Single precent) { }
	public static global::Terraria.UI.StyleDimension FromPixelsAndPercent(global::System.Single pixels, global::System.Single percent) { return default!; }
}
public unsafe class UIElement : tml::Terraria.UI.UIElement {
	public global::Terraria.UI.StyleDimension Top;
	public global::Terraria.UI.StyleDimension Left;
	public global::Terraria.UI.StyleDimension Width;
	public global::Terraria.UI.StyleDimension Height;
	public global::Terraria.UI.StyleDimension MaxWidth;
	public global::Terraria.UI.StyleDimension MaxHeight;
	public unsafe delegate void MouseEvent(global::Terraria.UI.UIMouseEvent evt, global::Terraria.UI.UIElement listeningElement);
	public unsafe delegate void ElementEvent(global::Terraria.UI.UIElement affectedElement);
	public unsafe delegate void UIElementAction(global::Terraria.UI.UIElement element);
	public UIElement() : base() { }
	public new virtual global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.UI.SnapPoint> GetSnapPoints() { return default!; }
	public void add_OnLeftClick(global::Terraria.UI.UIElement.MouseEvent @value) { }
	public void add_OnUpdate(global::Terraria.UI.UIElement.ElementEvent @value) { }
	public virtual void ExecuteRecursively(global::Terraria.UI.UIElement.UIElementAction action) { }
	protected virtual void DrawSelf(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected virtual void DrawChildren(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public void Append(global::Terraria.UI.UIElement element) { }
	public void RemoveChild(global::Terraria.UI.UIElement child) { }
	public virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected virtual void ApplyClipping(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> clip) { }
	public virtual void Update(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	protected internal virtual global::System.Single GetChildMaxHeight(global::Terraria.UI.UIElement child, global::System.Single parentHeight) { return default!; }
	public virtual global::System.Boolean ContainsPoint(global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Rectangle GetViewCullingArea() { return default!; }
	public new global::Terraria.UI.CalculatedStyle GetDimensions() { return default!; }
	public virtual void LeftMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void LeftMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void LeftClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void LeftDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void RightMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void RightMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void RightClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void RightDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MiddleMouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MiddleMouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MiddleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MiddleDoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton1MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton1MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton1Click(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton1DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton2MouseDown(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton2MouseUp(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton2Click(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void XButton2DoubleClick(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MouseOver(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void MouseOut(global::Terraria.UI.UIMouseEvent evt) { }
	public virtual void ScrollWheel(global::Terraria.UI.UIScrollWheelEvent evt) { }
}
public unsafe class UIState : tml::Terraria.UI.UIState {
	public UIState() : base() { }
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
public unsafe class UserInterface : tml::Terraria.UI.UserInterface {
	public UserInterface() : base() { }
	public void set_DesignViewport(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public static global::Microsoft.Xna.Framework.Vector2 GetNativeViewport() { return default!; }
	public new global::Terraria.UI.UIState CurrentState { get { return default!; } }
	public void Update(global::Microsoft.Xna.Framework.GameTime time) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.GameTime time) { }
	public void SetState(global::Terraria.UI.UIState state) { }
}
public unsafe class UIMouseEvent : tml::Terraria.UI.UIMouseEvent {
	public UIMouseEvent(global::Terraria.UI.UIElement target, global::Microsoft.Xna.Framework.Vector2 mousePosition) : base((tml::Terraria.UI.UIElement)default!, (fna::Microsoft.Xna.Framework.Vector2)default!) { }
}
public sealed unsafe class MobileChoicePanel {
	public MobileChoicePanel() { }
	public static global::System.Int32 Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::System.String title, global::System.String titleZh, global::Microsoft.Xna.Framework.Graphics.Texture2D first, global::System.String firstLabel, global::System.String firstLabelZh, global::Microsoft.Xna.Framework.Graphics.Texture2D second, global::System.String secondLabel, global::System.String secondLabelZh, global::Microsoft.Xna.Framework.Graphics.Texture2D third, global::System.String thirdLabel, global::System.String thirdLabelZh) { return default!; }
}
public unsafe struct ItemSlot : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.UI.ItemSlot __v;
	internal tml::Terraria.UI.ItemSlot __Tml => __v;
	public ItemSlot(tml::Terraria.UI.ItemSlot v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ItemSlot(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void GetItemLight(ref global::Microsoft.Xna.Framework.Graphics.Color currentColor, global::Terraria.Item item, global::System.Boolean outInTheWorld, global::System.Single lightScalar) { }
	public static void GetItemLight(ref global::Microsoft.Xna.Framework.Graphics.Color currentColor, global::System.Int32 type, global::System.Boolean outInTheWorld, global::System.Single lightScalar) { }
	public static void GetItemLight(ref global::Microsoft.Xna.Framework.Graphics.Color currentColor, ref global::System.Single scale, global::Terraria.Item item, global::System.Boolean outInTheWorld, global::System.Single lightScalar) { }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetItemLight(ref global::Microsoft.Xna.Framework.Graphics.Color currentColor, ref global::System.Single scale, global::System.Int32 type, global::System.Boolean outInTheWorld, global::System.Single lightScalar) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class GameInterfaceLayer : tml::Terraria.UI.GameInterfaceLayer {
	public GameInterfaceLayer(global::System.String name, global::Terraria.UI.InterfaceScaleType scaleType) : base((global::System.String)name, (tml::Terraria.UI.InterfaceScaleType)default!) { }
}
public unsafe delegate global::System.Boolean GameInterfaceDrawMethod();
public unsafe class LegacyGameInterfaceLayer : tml::Terraria.UI.LegacyGameInterfaceLayer {
	public LegacyGameInterfaceLayer(global::System.String name, global::Terraria.UI.GameInterfaceDrawMethod drawMethod, global::Terraria.UI.InterfaceScaleType scaleType) : base((global::System.String)name, (tml::Terraria.UI.GameInterfaceDrawMethod)default!, (tml::Terraria.UI.InterfaceScaleType)default!) { }
}
public enum InterfaceScaleType : global::System.Int32 {
	Game = 0,
	UI = 1,
	None = 2,
}
public unsafe class MobileItemDrop {
	public static global::System.Boolean TryHandle(global::Microsoft.Xna.Framework.Rectangle bounds, global::System.Func<global::System.Boolean> accept) { return default!; }
}
public unsafe class On_ItemSlot {
	public unsafe delegate global::System.Boolean orig_OverrideLeftClick(global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot);
	public unsafe delegate global::System.Boolean hook_OverrideLeftClick(global::Terraria.UI.On_ItemSlot.orig_OverrideLeftClick orig, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot);
	public unsafe delegate void orig_LeftClick_ItemArray_int_int(global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot);
	public unsafe delegate void hook_LeftClick_ItemArray_int_int(global::Terraria.UI.On_ItemSlot.orig_LeftClick_ItemArray_int_int orig, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot);
	public unsafe delegate void orig_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color lightColor);
	public unsafe delegate void hook_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color(global::Terraria.UI.On_ItemSlot.orig_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color orig, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::System.Int32 context, global::System.Int32 slot, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color lightColor);
	public static void add_OverrideLeftClick(global::Terraria.UI.On_ItemSlot.hook_OverrideLeftClick @value) { }
	public static void remove_OverrideLeftClick(global::Terraria.UI.On_ItemSlot.hook_OverrideLeftClick @value) { }
	public static void add_LeftClick_ItemArray_int_int(global::Terraria.UI.On_ItemSlot.hook_LeftClick_ItemArray_int_int @value) { }
	public static void add_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color(global::Terraria.UI.On_ItemSlot.hook_Draw_SpriteBatch_ItemArray_int_int_Vector2_Color @value) { }
}
public unsafe struct CalculatedStyle {
	private readonly tml::Terraria.UI.CalculatedStyle __v;
	internal tml::Terraria.UI.CalculatedStyle __Tml => __v;
	public CalculatedStyle(tml::Terraria.UI.CalculatedStyle v) { this.__v = v; }
	public global::System.Single X;
	public global::System.Single Y;
	public global::System.Single Width;
	public global::System.Single Height;
	public CalculatedStyle(global::System.Single x, global::System.Single y, global::System.Single width, global::System.Single height) { this.X = x; this.Y = y; this.Width = width; this.Height = height; }
	public global::Microsoft.Xna.Framework.Rectangle ToRectangle() { return default!; }
}
public unsafe struct ItemTooltip : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.UI.ItemTooltip __v;
	internal tml::Terraria.UI.ItemTooltip __Tml => __v;
	public ItemTooltip(tml::Terraria.UI.ItemTooltip v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ItemTooltip(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static ref global::System.UInt64 get__globalValidatorKey() { return ref __r848489392; }
	public global::System.Int32 get_Lines() { return default!; }
	public global::System.String GetLine(global::System.Int32 line) { return default!; }
	public static global::Terraria.UI.ItemTooltip FromHardcodedText(global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameString> text) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.UInt64 __r848489392;
}
public unsafe class GameInterfaceModal {
	public static global::System.Boolean Open(global::Terraria.UI.UserInterface ui, global::System.String[] visibleLayers) { return default!; }
	public static global::System.Boolean IsOpen(global::Terraria.UI.UserInterface ui) { return default!; }
	public static void Close(global::Terraria.UI.UserInterface ui) { }
}
public unsafe class UIScrollWheelEvent : tml::Terraria.UI.UIScrollWheelEvent {
	public UIScrollWheelEvent(global::Terraria.UI.UIElement target, global::Microsoft.Xna.Framework.Vector2 mousePosition, global::System.Int32 scrollWheelValue) : base((tml::Terraria.UI.UIElement)default!, (fna::Microsoft.Xna.Framework.Vector2)default!, (global::System.Int32)scrollWheelValue) { }
}
public unsafe class UIEvent : tml::Terraria.UI.UIEvent {
	public UIEvent(global::Terraria.UI.UIElement target) : base((tml::Terraria.UI.UIElement)default!) { }
}
}
