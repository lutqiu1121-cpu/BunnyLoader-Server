#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Graphics.CameraModifiers {
public unsafe class On_PunchCameraModifier {
	public unsafe delegate void orig_Update(global::Terraria.Graphics.CameraModifiers.PunchCameraModifier self, ref global::Terraria.Graphics.CameraModifiers.CameraInfo cameraInfo);
	public unsafe delegate void hook_Update(global::Terraria.Graphics.CameraModifiers.On_PunchCameraModifier.orig_Update orig, global::Terraria.Graphics.CameraModifiers.PunchCameraModifier self, ref global::Terraria.Graphics.CameraModifiers.CameraInfo cameraInfo);
	public static void add_Update(global::Terraria.Graphics.CameraModifiers.On_PunchCameraModifier.hook_Update @value) { }
	public static void remove_Update(global::Terraria.Graphics.CameraModifiers.On_PunchCameraModifier.hook_Update @value) { }
}
public unsafe struct PunchCameraModifier : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.CameraModifiers.PunchCameraModifier __v;
	internal tml::Terraria.Graphics.CameraModifiers.PunchCameraModifier __Tml => __v;
	public PunchCameraModifier(tml::Terraria.Graphics.CameraModifiers.PunchCameraModifier v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PunchCameraModifier(global::Microsoft.Xna.Framework.Vector2 startPosition, global::Microsoft.Xna.Framework.Vector2 direction, global::System.Single strength, global::System.Single vibrationCyclesPerSecond, global::System.Int32 frames, global::System.Single distanceFalloff, global::System.String uniqueIdentity) { }
	public PunchCameraModifier(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Graphics.CameraModifiers.PunchCameraModifier v) { return default!; }
	public ref global::System.Single get__strength() { return ref __r1776937406; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Single __r1776937406;
}
public unsafe struct CameraInfo {
	private readonly tml::Terraria.Graphics.CameraModifiers.CameraInfo __v;
	internal tml::Terraria.Graphics.CameraModifiers.CameraInfo __Tml => __v;
	public CameraInfo(tml::Terraria.Graphics.CameraModifiers.CameraInfo v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Vector2 CameraPosition;
	public global::Microsoft.Xna.Framework.Vector2 OriginalCameraCenter;
	public global::Microsoft.Xna.Framework.Vector2 OriginalCameraPosition;
}
public unsafe struct CameraModifierStack : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.CameraModifiers.CameraModifierStack __v;
	internal tml::Terraria.Graphics.CameraModifiers.CameraModifierStack __Tml => __v;
	public CameraModifierStack(tml::Terraria.Graphics.CameraModifiers.CameraModifierStack v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CameraModifierStack(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void Add(global::Terraria.Graphics.CameraModifiers.IModCameraModifier modifier) { }
	public void Add(global::Terraria.Graphics.CameraModifiers.ICameraModifier modifier) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ICameraModifier : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Graphics.CameraModifiers.ICameraModifier __v;
	internal tml::Terraria.Graphics.CameraModifiers.ICameraModifier __Tml => __v;
	public ICameraModifier(tml::Terraria.Graphics.CameraModifiers.ICameraModifier v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ICameraModifier(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe interface IModCameraModifier {
	public abstract global::System.String get_UniqueIdentity();
	public virtual global::System.Boolean get_IsAScreenShake() { return default!; }
	public abstract global::System.Boolean get_Finished();
	public abstract void Update(ref global::Terraria.Graphics.CameraModifiers.CameraInfo cameraInfo);
}
}
