#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Net {
public unsafe struct NetPacket {
	private readonly tml::Terraria.Net.NetPacket __v;
	internal tml::Terraria.Net.NetPacket __Tml => __v;
	public NetPacket(tml::Terraria.Net.NetPacket v) { this.__v = v; }
	public global::System.UInt16 Id;
	public global::System.Int32 __field4;
	public global::Terraria.DataStructures.CachedBuffer Buffer;
	public void WriteBoolean(global::System.Boolean @value) { }
}
public unsafe struct NetManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Net.NetManager __v;
	internal tml::Terraria.Net.NetManager __Tml => __v;
	public NetManager(tml::Terraria.Net.NetManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NetManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Terraria.Net.NetManager get_Instance() { return ref __r1868782226; }
	public void SendToServerOrLoopback(global::Terraria.Net.NetPacket packet) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Net.NetManager __r1868782226;
}
}
