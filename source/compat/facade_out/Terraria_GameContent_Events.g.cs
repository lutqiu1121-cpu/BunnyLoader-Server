#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Events {
public unsafe struct DD2Event : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.DD2Event __v;
	internal tml::Terraria.GameContent.Events.DD2Event __Tml => __v;
	public DD2Event(tml::Terraria.GameContent.Events.DD2Event v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public DD2Event(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.Boolean get_Ongoing() { return ref tml::Terraria.GameContent.Events.DD2Event.Ongoing; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct Sandstorm : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.Sandstorm __v;
	internal tml::Terraria.GameContent.Events.Sandstorm __Tml => __v;
	public Sandstorm(tml::Terraria.GameContent.Events.Sandstorm v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Sandstorm(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.Boolean get_Happening() { return ref tml::Terraria.GameContent.Events.Sandstorm.Happening; }
	public static void StartSandstorm() { tml::Terraria.GameContent.Events.Sandstorm.StartSandstorm(); return; }
	public static void StopSandstorm() { tml::Terraria.GameContent.Events.Sandstorm.StopSandstorm(); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct LanternNight : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.LanternNight __v;
	internal tml::Terraria.GameContent.Events.LanternNight __Tml => __v;
	public LanternNight(tml::Terraria.GameContent.Events.LanternNight v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LanternNight(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean get_LanternsUp() { return default!; }
	public static void ToggleManualLanterns() { tml::Terraria.GameContent.Events.LanternNight.ToggleManualLanterns(); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct CultistRitual : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.CultistRitual __v;
	internal tml::Terraria.GameContent.Events.CultistRitual __Tml => __v;
	public CultistRitual(tml::Terraria.GameContent.Events.CultistRitual v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CultistRitual(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.Int32 get_delay() { return ref __r1213556704; }
	public static ref global::System.Int32 get_recheck() { return ref __r1031914710; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r1213556704;
	private static global::System.Int32 __r1031914710;
}
public unsafe struct MoonlordDeathDrama : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.MoonlordDeathDrama __v;
	internal tml::Terraria.GameContent.Events.MoonlordDeathDrama __Tml => __v;
	public MoonlordDeathDrama(tml::Terraria.GameContent.Events.MoonlordDeathDrama v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public MoonlordDeathDrama(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void RequestLight(global::System.Single light, global::Microsoft.Xna.Framework.Vector2 spot) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BirthdayParty : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.BirthdayParty __v;
	internal tml::Terraria.GameContent.Events.BirthdayParty __Tml => __v;
	public BirthdayParty(tml::Terraria.GameContent.Events.BirthdayParty v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BirthdayParty(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean get_PartyIsUp() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class On_MoonlordDeathDrama {
	public unsafe delegate void orig_RequestLight(global::System.Single light, global::Microsoft.Xna.Framework.Vector2 spot);
	public unsafe delegate void hook_RequestLight(global::Terraria.GameContent.Events.On_MoonlordDeathDrama.orig_RequestLight orig, global::System.Single light, global::Microsoft.Xna.Framework.Vector2 spot);
	public static void add_RequestLight(global::Terraria.GameContent.Events.On_MoonlordDeathDrama.hook_RequestLight @value) { }
}
public unsafe struct CreditsRollEvent : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.CreditsRollEvent __v;
	internal tml::Terraria.GameContent.Events.CreditsRollEvent __Tml => __v;
	public CreditsRollEvent(tml::Terraria.GameContent.Events.CreditsRollEvent v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CreditsRollEvent(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean get_IsEventOngoing() { return default!; }
	public static void SetRemainingTimeDirect(global::System.Int32 time) { tml::Terraria.GameContent.Events.CreditsRollEvent.SetRemainingTimeDirect(time); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ScreenObstruction : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Events.ScreenObstruction __v;
	internal tml::Terraria.GameContent.Events.ScreenObstruction __Tml => __v;
	public ScreenObstruction(tml::Terraria.GameContent.Events.ScreenObstruction v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ScreenObstruction(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.Single get_screenObstruction() { return ref tml::Terraria.GameContent.Events.ScreenObstruction.screenObstruction; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
