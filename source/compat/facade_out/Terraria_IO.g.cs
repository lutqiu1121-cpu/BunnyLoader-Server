#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.IO {
public unsafe struct WorldFileData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.IO.WorldFileData __v;
	internal tml::Terraria.IO.WorldFileData __Tml => __v;
	public WorldFileData(tml::Terraria.IO.WorldFileData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WorldFileData(global::System.String path, global::System.Boolean cloudSave) { }
	public WorldFileData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean TryGetHeaderData<M0>(out global::Terraria.ModLoader.IO.TagCompound tag) where M0 : tml::Terraria.ModLoader.ModSystem { tag = default!; return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::System.Guid get_UniqueId() { return ref __r1221461855; }
	public ref global::System.Int32 get_GameMode() { return ref __r226389217; }
	public ref global::System.Boolean get_ForTheWorthy() { return ref __r1456027981; }
	public global::System.String get_SeedText() { return default!; }
	public global::System.String get_Path() { return default!; }
	public global::System.Boolean get_IsCloudSave() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Guid __r1221461855;
	private static global::System.Int32 __r226389217;
	private static global::System.Boolean __r1456027981;
}
public unsafe struct GameConfiguration : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.IO.GameConfiguration __v;
	internal tml::Terraria.IO.GameConfiguration __Tml => __v;
	public GameConfiguration(tml::Terraria.IO.GameConfiguration v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameConfiguration(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct PlayerFileData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.IO.PlayerFileData __v;
	internal tml::Terraria.IO.PlayerFileData __Tml => __v;
	public PlayerFileData(tml::Terraria.IO.PlayerFileData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PlayerFileData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
