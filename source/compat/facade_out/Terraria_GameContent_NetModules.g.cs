#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.NetModules {
public unsafe struct NetCreativePowersModule : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.NetModules.NetCreativePowersModule __v;
	internal tml::Terraria.GameContent.NetModules.NetCreativePowersModule __Tml => __v;
	public NetCreativePowersModule(tml::Terraria.GameContent.NetModules.NetCreativePowersModule v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NetCreativePowersModule(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.Net.NetPacket PreparePacket(global::System.UInt16 powerId, global::System.Int32 specificInfoBytesInPacketCount) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct NetCreativeUnlocksPlayerReportModule : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.NetModules.NetCreativeUnlocksPlayerReportModule __v;
	internal tml::Terraria.GameContent.NetModules.NetCreativeUnlocksPlayerReportModule __Tml => __v;
	public NetCreativeUnlocksPlayerReportModule(tml::Terraria.GameContent.NetModules.NetCreativeUnlocksPlayerReportModule v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NetCreativeUnlocksPlayerReportModule(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.Net.NetPacket SerializeSacrificeRequest(global::System.Int32 userId, global::System.Int32 itemId, global::System.Int32 amount) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
