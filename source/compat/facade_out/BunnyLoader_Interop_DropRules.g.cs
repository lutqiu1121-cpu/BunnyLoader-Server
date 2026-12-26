#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Interop.DropRules {
public unsafe struct IItemDropRule : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IItemDropRule(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct DropAttemptInfo {
	public global::Terraria.NPC npc;
	public global::Terraria.Player player;
	public global::Terraria.Utilities.UnifiedRandom rng;
	public global::System.Boolean IsInSimulation;
	public global::System.Boolean IsExpertMode;
	public global::System.Boolean IsMasterMode;
}
}
