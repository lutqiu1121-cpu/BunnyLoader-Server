#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Creative {
public unsafe struct CreativePowerManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Creative.CreativePowerManager __v;
	internal tml::Terraria.GameContent.Creative.CreativePowerManager __Tml => __v;
	public CreativePowerManager(tml::Terraria.GameContent.Creative.CreativePowerManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CreativePowerManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public M0 GetPower<M0>() where M0 : struct, global::BunnyLoader.Interop.IGameObject { return default!; }
	public static ref readonly global::Terraria.GameContent.Creative.CreativePowerManager get_Instance() { return ref __r1806481818; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.Creative.CreativePowerManager __r1806481818;
}
public unsafe struct CreativePowers : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Creative.CreativePowers __v;
	internal tml::Terraria.GameContent.Creative.CreativePowers __Tml => __v;
	public CreativePowers(tml::Terraria.GameContent.Creative.CreativePowers v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct ASharedSliderPower : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Creative.CreativePowers.ASharedSliderPower __v;
		internal tml::Terraria.GameContent.Creative.CreativePowers.ASharedSliderPower __Tml => __v;
		public ASharedSliderPower(tml::Terraria.GameContent.Creative.CreativePowers.ASharedSliderPower v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public ASharedSliderPower(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public ref global::System.Single get__sliderCurrentValueCache() { return ref __r1535469555; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::System.Single __r1535469555;
	}
	public unsafe struct DifficultySliderPower : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Creative.CreativePowers.DifficultySliderPower __v;
		internal tml::Terraria.GameContent.Creative.CreativePowers.DifficultySliderPower __Tml => __v;
		public DifficultySliderPower(tml::Terraria.GameContent.Creative.CreativePowers.DifficultySliderPower v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public DifficultySliderPower(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.GameContent.Creative.CreativePowers.DifficultySliderPower v) { return default!; }
		public global::System.Boolean GetIsUnlocked() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct FreezeRainPower : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Creative.CreativePowers.FreezeRainPower __v;
		internal tml::Terraria.GameContent.Creative.CreativePowers.FreezeRainPower __Tml => __v;
		public FreezeRainPower(tml::Terraria.GameContent.Creative.CreativePowers.FreezeRainPower v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public FreezeRainPower(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public global::System.Boolean get_Enabled() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct FreezeTime : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Creative.CreativePowers.FreezeTime __v;
		internal tml::Terraria.GameContent.Creative.CreativePowers.FreezeTime __Tml => __v;
		public FreezeTime(tml::Terraria.GameContent.Creative.CreativePowers.FreezeTime v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public FreezeTime(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public global::System.UInt16 get_PowerId() { return default!; }
		public global::System.Boolean get_Enabled() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct ModifyTimeRate : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Creative.CreativePowers.ModifyTimeRate __v;
		internal tml::Terraria.GameContent.Creative.CreativePowers.ModifyTimeRate __Tml => __v;
		public ModifyTimeRate(tml::Terraria.GameContent.Creative.CreativePowers.ModifyTimeRate v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public ModifyTimeRate(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public global::System.Int32 get_TargetTimeRate() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public CreativePowers(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct CreativeUnlocksTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Creative.CreativeUnlocksTracker __v;
	internal tml::Terraria.GameContent.Creative.CreativeUnlocksTracker __Tml => __v;
	public CreativeUnlocksTracker(tml::Terraria.GameContent.Creative.CreativeUnlocksTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CreativeUnlocksTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Terraria.GameContent.Creative.ItemsSacrificedUnlocksTracker get_ItemSacrifices() { return ref __r350247963; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.Creative.ItemsSacrificedUnlocksTracker __r350247963;
}
public unsafe struct ItemsSacrificedUnlocksTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Creative.ItemsSacrificedUnlocksTracker __v;
	internal tml::Terraria.GameContent.Creative.ItemsSacrificedUnlocksTracker __Tml => __v;
	public ItemsSacrificedUnlocksTracker(tml::Terraria.GameContent.Creative.ItemsSacrificedUnlocksTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ItemsSacrificedUnlocksTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void RegisterItemSacrifice(global::System.Int32 itemId, global::System.Int32 amount, global::System.String teammateName) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ICreativePower : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Creative.ICreativePower __v;
	internal tml::Terraria.GameContent.Creative.ICreativePower __Tml => __v;
	public ICreativePower(tml::Terraria.GameContent.Creative.ICreativePower v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ICreativePower(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
