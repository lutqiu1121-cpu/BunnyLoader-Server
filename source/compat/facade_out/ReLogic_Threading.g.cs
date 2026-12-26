#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace ReLogic.Threading {
public unsafe delegate void ParallelForAction(global::System.Int32 fromInclusive, global::System.Int32 toExclusive, global::System.Object context);
public unsafe class FastParallel {
	public static void For(global::System.Int32 fromInclusive, global::System.Int32 toExclusive, global::ReLogic.Threading.ParallelForAction callback, global::System.Object context) { }
}
}
