#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Generation.Dungeon {
public unsafe class On_DungeonCrawler {
	public unsafe delegate void orig_MakeDungeon(global::System.Int32 x, global::System.Int32 y, global::Terraria.WorldBuilding.GenerationProgress progress);
	public unsafe delegate void hook_MakeDungeon(global::Terraria.GameContent.Generation.Dungeon.On_DungeonCrawler.orig_MakeDungeon orig, global::System.Int32 x, global::System.Int32 y, global::Terraria.WorldBuilding.GenerationProgress progress);
	public static void add_MakeDungeon(global::Terraria.GameContent.Generation.Dungeon.On_DungeonCrawler.hook_MakeDungeon @value) { }
}
}
