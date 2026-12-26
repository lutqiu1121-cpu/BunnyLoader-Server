#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.UI.BigProgressBar {
public unsafe struct IBigProgressBar : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.BigProgressBar.IBigProgressBar __v;
	internal tml::Terraria.GameContent.UI.BigProgressBar.IBigProgressBar __Tml => __v;
	public IBigProgressBar(tml::Terraria.GameContent.UI.BigProgressBar.IBigProgressBar v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IBigProgressBar(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BigProgressBarInfo {
	private readonly tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo __v;
	internal tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo __Tml => __v;
	public BigProgressBarInfo(tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo v) { this.__v = v; }
	public global::System.Int32 npcIndexToAimAt;
	public global::System.Boolean validatedAtLeastOnce;
	public global::System.Boolean showText;
}
public unsafe struct BigProgressBarSystem : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarSystem __v;
	internal tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarSystem __Tml => __v;
	public BigProgressBarSystem(tml::Terraria.GameContent.UI.BigProgressBar.BigProgressBarSystem v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BigProgressBarSystem(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameContent.UI.BigProgressBar.NeverValidProgressBar get_NeverValid() { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::BunnyLoader.Interop.GameObject get__bossBarsByNpcNetId() { return ref __r647136726; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameObject __r647136726;
}
public unsafe struct MoonLordProgressBar : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.BigProgressBar.MoonLordProgressBar __v;
	internal tml::Terraria.GameContent.UI.BigProgressBar.MoonLordProgressBar __Tml => __v;
	public MoonLordProgressBar(tml::Terraria.GameContent.UI.BigProgressBar.MoonLordProgressBar v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public MoonLordProgressBar(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct NeverValidProgressBar : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.BigProgressBar.NeverValidProgressBar __v;
	internal tml::Terraria.GameContent.UI.BigProgressBar.NeverValidProgressBar __Tml => __v;
	public NeverValidProgressBar(tml::Terraria.GameContent.UI.BigProgressBar.NeverValidProgressBar v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NeverValidProgressBar(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
