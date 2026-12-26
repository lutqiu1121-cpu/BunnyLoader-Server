#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Utilities {
public unsafe class UnifiedRandom {
	public UnifiedRandom() { }
	public UnifiedRandom(global::System.Int32 Seed) { }
	public static global::BunnyLoader.Compatibility.Utilities.UnifiedRandom op_Implicit(global::Terraria.Utilities.UnifiedRandom @value) { return default!; }
	public static global::Terraria.Utilities.UnifiedRandom op_Implicit(global::BunnyLoader.Compatibility.Utilities.UnifiedRandom @value) { return default!; }
	public void SetSeed(global::System.Int32 Seed) { }
	public virtual global::System.Int32 Next() { return default!; }
	public virtual global::System.Int32 Next(global::System.Int32 maxValue) { return default!; }
	public virtual global::System.Int32 Next(global::System.Int32 minValue, global::System.Int32 maxValue) { return default!; }
	public global::System.Single NextFloat() { return default!; }
	public global::System.Single NextFloat(global::System.Single maxValue) { return default!; }
	public global::System.Single NextFloat(global::System.Single minValue, global::System.Single maxValue) { return default!; }
	public global::System.Single NextFloatDirection() { return default!; }
	public global::System.Boolean NextBool() { return default!; }
	public global::System.Boolean NextBool(global::System.Int32 consequent) { return default!; }
}
}
