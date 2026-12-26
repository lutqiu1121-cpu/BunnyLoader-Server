#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Tile_Entities {
public unsafe struct TECritterAnchor : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Tile_Entities.TECritterAnchor __v;
	internal tml::Terraria.GameContent.Tile_Entities.TECritterAnchor __Tml => __v;
	public TECritterAnchor(tml::Terraria.GameContent.Tile_Entities.TECritterAnchor v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TECritterAnchor(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.GameContent.LeashedEntities.LeashedCritter> get_CritterPrototypes() { return ref __r385097475; }
	public static global::Terraria.GameContent.LeashedEntities.LeashedCritter GetLeashedCritterPrototype(global::System.Int32 itemType) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.GameContent.LeashedEntities.LeashedCritter> __r385097475;
}
public unsafe struct TEDisplayDoll : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll __v;
	internal tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll __Tml => __v;
	public TEDisplayDoll(tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct DisplayDollPose {
		private readonly tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll.DisplayDollPose __v;
		internal tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll.DisplayDollPose __Tml => __v;
		public DisplayDollPose(tml::Terraria.GameContent.Tile_Entities.TEDisplayDoll.DisplayDollPose v) { this.__v = v; }
		public global::Terraria.GameContent.Tile_Entities.DisplayDollPoseID Pose;
		public global::System.Single ItemAnimationPercent;
		public global::BunnyLoader.Interop.GameNullable<global::System.Single> ItemAimRadians;
	}
	public TEDisplayDoll(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum DisplayDollPoseID : global::System.Int32 {
	Standing = 0,
	Sitting = 1,
	Jumping = 2,
	Walking = 3,
	Use1 = 4,
	Use2 = 5,
	Use3 = 6,
	Use4 = 7,
	Use5 = 8,
}
}
