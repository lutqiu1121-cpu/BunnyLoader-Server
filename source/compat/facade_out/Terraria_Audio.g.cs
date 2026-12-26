#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Audio {
public unsafe struct LegacySoundStyle : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LegacySoundStyle(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_HasValue() { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Audio.LegacySoundStyle a, global::Terraria.Audio.LegacySoundStyle b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Audio.LegacySoundStyle v) { return default!; }
	public global::System.Single get_Volume() { return default!; }
	public static global::Terraria.Audio.LegacySoundStyle New(global::System.Int32 soundId, global::System.Int32 style, global::Terraria.Audio.SoundType type, global::System.Int32 maxTrackedInstances) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class SoundEngine {
	public static global::BunnyLoader.Compatibility.Audio.AndroidSoundHandle PlaySound(in global::BunnyLoader.Compatibility.Audio.SoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position) { return default!; }
	public static global::Microsoft.Xna.Framework.Audio.SoundEffectInstance PlaySound(in global::Terraria.Audio.LegacySoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position) { return default!; }
	public static global::Terraria.Audio.PortSoundVoice PlaySound(in global::BunnyLoader.Compatibility.Audio.PortSoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position) { return default!; }
	public static global::ReLogic.Utilities.SlotId PlaySound(in global::Terraria.Audio.SoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position) { return default!; }
	public static global::Microsoft.Xna.Framework.Audio.SoundEffectInstance PlaySound(global::System.Int32 type, global::System.Int32 x, global::System.Int32 y, global::System.Int32 Style, global::System.Single volumeScale, global::System.Single pitchOffset) { return default!; }
}
public enum SoundType : global::System.Int32 {
	Sound = 0,
	Ambient = 1,
	Music = 2,
}
public unsafe struct SoundStyle : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Audio.SoundStyle __v;
	internal tml::Terraria.Audio.SoundStyle __Tml => __v;
	public SoundStyle(tml::Terraria.Audio.SoundStyle v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SoundStyle(global::System.String soundPath, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.Int32 numberOfVariants, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.Int32 variantSuffixesStart, global::System.Int32 numberOfVariants, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.ReadOnlySpan<global::System.Int32> variants, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Single get_Volume() { return default!; }
	public global::System.Single get_Pitch() { return default!; }
	public static global::Terraria.Audio.SoundStyle op_Implicit(global::System.Int32 type) { return default!; }
	public static global::Terraria.Audio.LegacySoundStyle op_Implicit(global::Terraria.Audio.SoundStyle style) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ProjectileAudioTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Audio.ProjectileAudioTracker __v;
	internal tml::Terraria.Audio.ProjectileAudioTracker __Tml => __v;
	public ProjectileAudioTracker(tml::Terraria.Audio.ProjectileAudioTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ProjectileAudioTracker(global::Terraria.Projectile projectile) { }
	public ProjectileAudioTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean IsActiveAndInGame() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class PortSoundFields {
	public static void SetItemUseSound(global::Terraria.Item item, global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style) { }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle SetItemUseSoundAndReturn(global::Terraria.Item item, global::BunnyLoader.Compatibility.Audio.PortSoundStyle style) { return default!; }
	public static void SetNpcHitSound(global::Terraria.NPC npc, global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style) { }
	public static void SetNpcDeathSound(global::Terraria.NPC npc, global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style) { }
	public static void SetNpcHitSoundIfChanged(global::Terraria.NPC npc, global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style) { }
	public static void SetNpcDeathSoundIfChanged(global::Terraria.NPC npc, global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style) { }
}
public unsafe struct PortSoundVoice {
	public readonly global::BunnyLoader.Compatibility.Audio.AndroidSoundHandle Android;
	public readonly global::System.Boolean IsNative;
}
}
