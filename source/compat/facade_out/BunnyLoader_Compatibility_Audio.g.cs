#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Audio {
public unsafe class PortSoundEngine {
	public static void Preload(in global::BunnyLoader.Compatibility.Audio.PortSoundStyle style) { }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::BunnyLoader.Compatibility.Audio.PortSoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::BunnyLoader.Compatibility.Audio.PortSoundUpdateCallback updateCallback) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::Terraria.Audio.LegacySoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::BunnyLoader.Compatibility.Audio.PortSoundUpdateCallback updateCallback) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::Terraria.Audio.SoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::BunnyLoader.Compatibility.Audio.PortSoundUpdateCallback updateCallback) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::System.Int32 type, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::System.Int32 style, global::System.Single pitchOffset) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::BunnyLoader.Compatibility.Audio.PortSoundUpdateCallback updateCallback) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle PlaySound(in global::BunnyLoader.Compatibility.Audio.SoundStyle style, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> position, global::BunnyLoader.Compatibility.Audio.PortSoundUpdateCallback updateCallback) { return default!; }
	public static global::System.Boolean TryGetActiveSound(global::BunnyLoader.Compatibility.Audio.PortSoundHandle handle, out global::BunnyLoader.Compatibility.Audio.PortActiveSound sound) { sound = default!; return default!; }
}
public unsafe struct PortSoundHandle {
	public global::System.Boolean get_IsValid() { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundHandle get_Invalid() { return default!; }
}
public unsafe struct PortSoundStyle {
	public PortSoundStyle(global::System.String path, global::Terraria.Audio.SoundType type) { }
	public PortSoundStyle(global::System.String path, global::System.Int32 variants, global::Terraria.Audio.SoundType type) { }
	public PortSoundStyle(global::System.String path, global::System.Int32 start, global::System.Int32 variants, global::Terraria.Audio.SoundType type) { }
	public PortSoundStyle(global::System.String path, global::System.ReadOnlySpan<global::System.Int32> variants, global::Terraria.Audio.SoundType type) { }
	public void set_IsLooped(global::System.Boolean @value) { }
	public void set_PauseBehavior(global::BunnyLoader.Compatibility.Audio.PauseBehavior @value) { }
	public void set_Identifier(global::System.String @value) { }
	public void set_LimitsArePerVariant(global::System.Boolean @value) { }
	public void set_VariantsWeights(global::System.ReadOnlySpan<global::System.Single> @value) { }
	public void set_Type(global::Terraria.Audio.SoundType @value) { }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle FromVanilla(global::Terraria.Audio.LegacySoundStyle style) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle op_Implicit(global::Terraria.Audio.LegacySoundStyle style) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle op_Implicit(global::Terraria.Audio.SoundStyle style) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle FromVanilla(global::System.Int32 legacyId) { return default!; }
	public static global::BunnyLoader.Compatibility.Audio.PortSoundStyle op_Implicit(global::System.Int32 legacyId) { return default!; }
	public global::System.Single get_Volume() { return default!; }
	public void set_Volume(global::System.Single @value) { }
	public global::System.Single get_Pitch() { return default!; }
	public void set_Pitch(global::System.Single @value) { }
	public void set_PitchVariance(global::System.Single @value) { }
	public void set_MaxInstances(global::System.Int32 @value) { }
	public void set_SoundLimitBehavior(global::BunnyLoader.Compatibility.Audio.SoundLimitBehavior @value) { }
	public global::BunnyLoader.Compatibility.Audio.PortSoundStyle WithVolumeScale(global::System.Single scale) { return default!; }
	public global::BunnyLoader.Compatibility.Audio.PortSoundStyle WithPitchOffset(global::System.Single offset) { return default!; }
	public static global::System.Boolean op_Equality(global::BunnyLoader.Compatibility.Audio.PortSoundStyle left, global::BunnyLoader.Compatibility.Audio.PortSoundStyle right) { return default!; }
}
public unsafe delegate global::System.Boolean PortSoundUpdateCallback(global::BunnyLoader.Compatibility.Audio.PortActiveSound sound);
public sealed unsafe class PortActiveSound {
	public global::BunnyLoader.Compatibility.Audio.PortSoundStyle get_Style() { return default!; }
	public void set_Position(global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> @value) { }
	public global::System.Single get_Volume() { return default!; }
	public void set_Volume(global::System.Single @value) { }
	public global::System.Single get_Pitch() { return default!; }
	public void set_Pitch(global::System.Single @value) { }
	public global::System.Boolean get_IsPlaying() { return default!; }
	public void Stop() { }
	public void Resume() { }
	public void Update() { }
}
public unsafe struct SoundStyle {
	public SoundStyle(global::System.String soundPath, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.Int32 numberOfVariants, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.Int32 start, global::System.Int32 numberOfVariants, global::Terraria.Audio.SoundType type) { }
	public SoundStyle(global::System.String soundPath, global::System.ReadOnlySpan<global::System.Int32> variants, global::Terraria.Audio.SoundType type) { }
}
public enum SoundLimitBehavior : global::System.Int32 {
	IgnoreNew = 0,
	ReplaceOldest = 1,
}
public enum PauseBehavior : global::System.Int32 {
	KeepPlaying = 0,
	PauseWithGame = 1,
	StopWhenGamePaused = 2,
}
public unsafe struct AndroidSoundHandle {
}
}
