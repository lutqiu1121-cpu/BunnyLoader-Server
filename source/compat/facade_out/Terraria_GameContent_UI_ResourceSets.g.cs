#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.UI.ResourceSets {
public unsafe struct PlayerStatsSnapshot {
	private readonly tml::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot __v;
	internal tml::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot __Tml => __v;
	public PlayerStatsSnapshot(tml::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot v) { this.__v = v; }
	public global::System.Int32 Life;
	public global::System.Int32 LifeMax;
	public global::System.Int32 LifeFruitCount;
	public global::System.Single LifePerSegment;
	public global::System.Int32 Mana;
	public global::System.Int32 ManaMax;
	public global::System.Single ManaPerSegment;
	public PlayerStatsSnapshot(global::Terraria.Player player) { }
	public global::System.Int32 get_AmountOfLifeHearts() { return default!; }
	public global::System.Int32 get_AmountOfManaStars() { return default!; }
}
public unsafe struct IPlayerResourcesDisplaySet : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet __v;
	internal tml::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet __Tml => __v;
	public IPlayerResourcesDisplaySet(tml::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IPlayerResourcesDisplaySet(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.String get_NameKey() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
