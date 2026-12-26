#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Utilities {
public unsafe struct UnifiedRandom : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Utilities.UnifiedRandom __v;
	internal tml::Terraria.Utilities.UnifiedRandom __Tml => __v;
	public UnifiedRandom(tml::Terraria.Utilities.UnifiedRandom v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public UnifiedRandom(global::System.Int32 Seed) { }
	public UnifiedRandom(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::System.UInt32 get_inext() { return ref __r1397573925; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_SeedArray() { return ref __r1907518080; }
	public global::System.Int32 Next() { return default!; }
	public global::System.Int32 Next(global::System.Int32 minValue, global::System.Int32 maxValue) { return default!; }
	public void Next2(global::System.Int32 minX, global::System.Int32 maxX, global::System.Int32 minY, global::System.Int32 maxY, out global::System.Int32 x, out global::System.Int32 y) { x = default!; y = default!; }
	public global::System.Int32 Next(global::System.Int32 maxValue) { return default!; }
	public global::System.Double NextDouble() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.UInt32 __r1397573925;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1907518080;
}
public unsafe struct FastRandom {
	private readonly tml::Terraria.Utilities.FastRandom __v;
	internal tml::Terraria.Utilities.FastRandom __Tml => __v;
	public FastRandom(tml::Terraria.Utilities.FastRandom v) { this.__v = v; }
	public global::System.UInt64 __field0;
	public FastRandom(global::System.Int32 seed) { }
	public FastRandom(global::System.UInt64 seed) { }
	public global::Terraria.Utilities.FastRandom WithModifier(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public global::System.Single NextFloat() { return default!; }
	public global::System.Int32 Next(global::System.Int32 max) { return default!; }
}
public unsafe class WeightedRandom<T0> {
	public WeightedRandom() { }
	public WeightedRandom(global::System.Int32 seed) { }
	public WeightedRandom(global::Terraria.Utilities.UnifiedRandom random) { }
	public void Add(T0 element, global::System.Double weight) { }
	public T0 Get() { return default!; }
	public static T0 op_Implicit(global::Terraria.Utilities.WeightedRandom<T0> weightedRandom) { return default!; }
}
public unsafe class NPCUtils {
	public enum TargetSearchFlag : global::System.Int32 {
		None = 0,
		NPCs = 1,
		Players = 2,
		All = 3,
	}
	public unsafe struct TargetSearchResults {
		private readonly tml::Terraria.Utilities.NPCUtils.TargetSearchResults __v;
		internal tml::Terraria.Utilities.NPCUtils.TargetSearchResults __Tml => __v;
		public TargetSearchResults(tml::Terraria.Utilities.NPCUtils.TargetSearchResults v) { this.__v = v; }
		public global::Terraria.Utilities.NPCUtils.TargetType _nearestTargetType;
		public global::System.Int32 _nearestNPCIndex;
		public global::System.Single _nearestNPCDistance;
		public global::System.Int32 _nearestTankIndex;
		public global::System.Single _nearestTankDistance;
		public global::System.Single _adjustedTankDistance;
		public global::Terraria.Utilities.NPCUtils.TargetType _nearestTankType;
		public global::System.Boolean get_FoundTarget() { return default!; }
		public ref readonly global::Terraria.NPC get_NearestNPC() { return ref __r1611170949; }
		public global::System.Boolean get_FoundNPC() { return default!; }
		public ref readonly global::Terraria.Player get_NearestTankOwner() { return ref __r748492447; }
		private static global::Terraria.NPC __r1611170949;
		private static global::Terraria.Player __r748492447;
	}
	public enum TargetType : global::System.Int32 {
		None = 0,
		NPC = 1,
		Player = 2,
		TankPet = 3,
	}
	public static global::Terraria.Utilities.NPCUtils.TargetSearchResults SearchForTarget(global::Microsoft.Xna.Framework.Vector2 position, global::Terraria.Utilities.NPCUtils.TargetSearchFlag flags, global::BunnyLoader.Interop.GameObject playerFilter, global::BunnyLoader.Interop.GameObject npcFilter) { return default!; }
	public static global::Terraria.Utilities.NPCUtils.TargetSearchResults SearchForTarget(global::Microsoft.Xna.Framework.Vector2 position, global::Terraria.Utilities.NPCUtils.TargetSearchFlag flags, global::System.Func<global::Terraria.Player, global::System.Boolean> playerFilter, global::System.Func<global::Terraria.NPC, global::System.Boolean> npcFilter) { return default!; }
	public static global::Terraria.Utilities.NPCUtils.TargetSearchResults SearchForTarget(global::Terraria.NPC searcher, global::Terraria.Utilities.NPCUtils.TargetSearchFlag flags, global::BunnyLoader.Interop.GameObject playerFilter, global::BunnyLoader.Interop.GameObject npcFilter) { return default!; }
	public static global::Terraria.Utilities.NPCUtils.TargetSearchResults SearchForTarget(global::Terraria.NPC searcher, global::Terraria.Utilities.NPCUtils.TargetSearchFlag flags, global::System.Func<global::Terraria.Player, global::System.Boolean> playerFilter, global::System.Func<global::Terraria.NPC, global::System.Boolean> npcFilter) { return default!; }
}
}
