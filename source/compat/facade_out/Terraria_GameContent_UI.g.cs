#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.UI {
public unsafe struct WorldUIAnchor : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.WorldUIAnchor __v;
	internal tml::Terraria.GameContent.UI.WorldUIAnchor __Tml => __v;
	public WorldUIAnchor(tml::Terraria.GameContent.UI.WorldUIAnchor v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WorldUIAnchor(global::Terraria.Entity anchor) { }
	public WorldUIAnchor(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct EmoteBubble : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.EmoteBubble __v;
	internal tml::Terraria.GameContent.UI.EmoteBubble __Tml => __v;
	public EmoteBubble(tml::Terraria.GameContent.UI.EmoteBubble v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EmoteBubble(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Int32 NewBubble(global::System.Int32 emoticon, global::Terraria.GameContent.UI.WorldUIAnchor bubbleAnchor, global::System.Int32 time) { return default!; }
	public static global::System.Int32 NewBubbleNPC(global::Terraria.GameContent.UI.WorldUIAnchor bubbleAnchor, global::System.Int32 time, global::Terraria.GameContent.UI.WorldUIAnchor other) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct WiresUI : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.WiresUI __v;
	internal tml::Terraria.GameContent.UI.WiresUI __Tml => __v;
	public WiresUI(tml::Terraria.GameContent.UI.WiresUI v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class Settings {
		public static global::System.Boolean get_DrawToolModeUI() { return default!; }
	}
	public WiresUI(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
