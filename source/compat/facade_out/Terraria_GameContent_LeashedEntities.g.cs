#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.LeashedEntities {
public unsafe struct LeashedCritter : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.LeashedEntities.LeashedCritter __v;
	internal tml::Terraria.GameContent.LeashedEntities.LeashedCritter __Tml => __v;
	public LeashedCritter(tml::Terraria.GameContent.LeashedEntities.LeashedCritter v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LeashedCritter(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
