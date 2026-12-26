#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Achievements {
public unsafe struct AchievementsHelper : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Achievements.AchievementsHelper __v;
	internal tml::Terraria.GameContent.Achievements.AchievementsHelper __Tml => __v;
	public AchievementsHelper(tml::Terraria.GameContent.Achievements.AchievementsHelper v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public AchievementsHelper(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void set_CurrentlyMining(global::System.Boolean @value) { }
	public static void NotifyProgressionEvent(global::System.Int32 eventID) { tml::Terraria.GameContent.Achievements.AchievementsHelper.NotifyProgressionEvent(eventID); return; }
	public static void HandleSpecialEvent(global::Terraria.Player player, global::System.Int32 eventID) { }
	public static void HandleMining() { tml::Terraria.GameContent.Achievements.AchievementsHelper.HandleMining(); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
