#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameInput {
public unsafe struct PlayerInput : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameInput.PlayerInput __v;
	internal tml::Terraria.GameInput.PlayerInput __Tml => __v;
	public PlayerInput(tml::Terraria.GameInput.PlayerInput v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PlayerInput(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.String GetFirstBinding(global::Terraria.GameInput.InputMode mode, global::Terraria.GameInput.TriggerNames trigger) { return default!; }
	public static ref global::System.Boolean get_GrappleAndInteractAreShared() { return ref tml::Terraria.GameInput.PlayerInput.GrappleAndInteractAreShared; }
	public static ref global::System.Int32 get_ScrollWheelDeltaForUI() { return ref tml::Terraria.GameInput.PlayerInput.ScrollWheelDeltaForUI; }
	public static ref global::Microsoft.Xna.Framework.Vector2 get_GamepadThumbstickRight() { return ref __r400965168; }
	public static global::Terraria.GameInput.TriggersPack get_Triggers() { return default!; }
	public static global::System.Boolean get_InvisibleGamepadInMenus() { return default!; }
	public static global::Terraria.GameInput.InputMode get_CurrentInputMode() { return default!; }
	public static global::System.Boolean get_UsingGamepad() { return default!; }
	public static global::System.Boolean get_InBuildingMode() { return default!; }
	public static void SetZoom_MouseInWorld() { tml::Terraria.GameInput.PlayerInput.SetZoom_MouseInWorld(); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector2 __r400965168;
}
public enum InputMode : global::System.Int32 {
	Keyboard = 0,
	KeyboardUI = 1,
	Mouse = 2,
	XBoxGamepad = 3,
	XBoxGamepadUI = 4,
}
public unsafe class On_PlayerInput {
	public unsafe delegate void orig_SetZoom_MouseInWorld();
	public unsafe delegate void hook_SetZoom_MouseInWorld(global::Terraria.GameInput.On_PlayerInput.orig_SetZoom_MouseInWorld orig);
	public static void add_SetZoom_MouseInWorld(global::Terraria.GameInput.On_PlayerInput.hook_SetZoom_MouseInWorld @value) { }
	public static void remove_SetZoom_MouseInWorld(global::Terraria.GameInput.On_PlayerInput.hook_SetZoom_MouseInWorld @value) { }
}
public unsafe struct TriggersPack : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameInput.TriggersPack __v;
	internal tml::Terraria.GameInput.TriggersPack __Tml => __v;
	public TriggersPack(tml::Terraria.GameInput.TriggersPack v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TriggersPack(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameInput.TriggersSet get_Current() { return default!; }
	public global::Terraria.GameInput.TriggersSet get_JustPressed() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct TriggersSet : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameInput.TriggersSet __v;
	internal tml::Terraria.GameInput.TriggersSet __Tml => __v;
	public TriggersSet(tml::Terraria.GameInput.TriggersSet v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TriggersSet(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_MouseRight() { return default!; }
	public global::System.Boolean get_Up() { return default!; }
	public global::System.Boolean get_Down() { return default!; }
	public global::System.Boolean get_Jump() { return default!; }
	public global::System.Boolean get_SmartCursor() { return default!; }
	public global::System.Boolean get_QuickBuff() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum TriggerNames : global::System.Int32 {
	MouseLeft = 0,
	MouseRight = 1,
	Up = 2,
	Down = 3,
	Left = 4,
	Right = 5,
	Jump = 6,
	Throw = 7,
	Inventory = 8,
	Grapple = 9,
	SmartSelect = 10,
	SmartCursor = 11,
	QuickMount = 12,
	QuickHeal = 13,
	QuickMana = 14,
	QuickBuff = 15,
	MapZoomIn = 16,
	MapZoomOut = 17,
	MapAlphaUp = 18,
	MapAlphaDown = 19,
	MapFull = 20,
	MapStyle = 21,
	Hotbar1 = 22,
	Hotbar2 = 23,
	Hotbar3 = 24,
	Hotbar4 = 25,
	Hotbar5 = 26,
	Hotbar6 = 27,
	Hotbar7 = 28,
	Hotbar8 = 29,
	Hotbar9 = 30,
	Hotbar10 = 31,
	HotbarMinus = 32,
	HotbarPlus = 33,
	DpadRadial1 = 34,
	DpadRadial2 = 35,
	DpadRadial3 = 36,
	DpadRadial4 = 37,
	DpadMouseSnap1 = 38,
	DpadMouseSnap2 = 39,
	DpadMouseSnap3 = 40,
	DpadMouseSnap4 = 41,
	MenuUp = 42,
	MenuDown = 43,
	MenuLeft = 44,
	MenuRight = 45,
	RadialHotbar = 46,
	RadialQuickbar = 47,
	LockOn = 48,
	ViewZoomIn = 49,
	ViewZoomOut = 50,
	ToggleCreativeMenu = 51,
	Loadout1 = 52,
	Loadout2 = 53,
	Loadout3 = 54,
	NextLoadout = 55,
	PreviousLoadout = 56,
	Dash = 57,
	ArmorSetAbility = 58,
	ToggleCameraMode = 59,
	Count = 60,
}
public unsafe struct LockOnHelper : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameInput.LockOnHelper __v;
	internal tml::Terraria.GameInput.LockOnHelper __Tml => __v;
	public LockOnHelper(tml::Terraria.GameInput.LockOnHelper v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LockOnHelper(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void set_ForceUsability(global::System.Boolean @value) { tml::Terraria.GameInput.LockOnHelper.ForceUsability = @value; return; }
	public static ref readonly global::Terraria.NPC get_AimedTarget() { return ref __r1365866123; }
	public static global::Microsoft.Xna.Framework.Vector2 get_PredictedPosition() { return default!; }
	public static global::System.Boolean get_Enabled() { return default!; }
	public static void Toggle(global::System.Boolean forceOff) { tml::Terraria.GameInput.LockOnHelper.Toggle(forceOff); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.NPC __r1365866123;
}
}
