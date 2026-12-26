#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace ReLogic.Content {
public sealed unsafe class Asset<T0> where T0 : global::BunnyLoader.Interop.IGameObject {
	public static global::System.IntPtr ToGame(global::ReLogic.Content.Asset<T0> @value) { return default!; }
	public global::System.String get_Name() { return default!; }
	public global::System.Boolean get_IsLoaded() { return default!; }
	public global::System.Boolean get_IsDisposed() { return default!; }
	public T0 get_Value() { return default!; }
	public static global::System.Boolean op_Equality(global::ReLogic.Content.Asset<T0> a, global::ReLogic.Content.Asset<T0> b) { return default!; }
	public static global::System.Boolean op_Inequality(global::ReLogic.Content.Asset<T0> a, global::ReLogic.Content.Asset<T0> b) { return default!; }
	public static global::ReLogic.Content.Asset<T0> FromNative(global::BunnyLoader.Interop.GameObject @value) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::ReLogic.Content.Asset<T0> @value) { return default!; }
	public static global::ReLogic.Content.Asset<T0> op_Implicit(global::BunnyLoader.Interop.GameObject @value) { return default!; }
}
public enum AssetRequestMode : global::System.Int32 {
	DoNotLoad = 0,
	AsyncLoad = 1,
	ImmediateLoad = 2,
}
public unsafe struct IAssetRepository : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IAssetRepository(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct AssetArray<T0> : global::BunnyLoader.Interop.IGameObject where T0 : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public AssetArray(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::ReLogic.Content.Asset<T0> get_Item(global::System.Int32 index) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
