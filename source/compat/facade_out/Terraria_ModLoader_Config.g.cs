#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ModLoader.Config {
public abstract unsafe class ModConfig : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModConfig() : base() { }
	public virtual global::System.Boolean Autoload(ref global::System.String name) { return default!; }
	public abstract global::Terraria.ModLoader.Config.ConfigScope get_Mode();
	public virtual global::System.String get_LocalizationCategory() { return default!; }
	public virtual global::System.Boolean AcceptClientChanges(global::Terraria.ModLoader.Config.ModConfig pendingConfig, global::System.Int32 whoAmI, ref global::Terraria.Localization.NetworkText message) { return default!; }
	public virtual global::System.Boolean AcceptClientChanges(global::Terraria.ModLoader.Config.ModConfig pendingConfig, global::System.Int32 whoAmI, ref global::System.String message) { return default!; }
	public virtual global::System.Boolean NeedsReload(global::Terraria.ModLoader.Config.ModConfig pendingConfig) { return default!; }
	public virtual void OnLoaded() { }
	public virtual void OnChanged() { }
	public virtual void HandleAcceptClientChangesReply(global::System.Boolean success, global::System.Int32 player, global::Terraria.Localization.NetworkText message) { }
	public virtual global::Terraria.ModLoader.Config.ModConfig Clone() { return default!; }
	public virtual global::Terraria.Localization.LocalizedText get_DisplayName() { return default!; }
	public global::Terraria.ModLoader.Config.ConfigSaveResult SaveChanges(global::Terraria.ModLoader.Config.ModConfig pendingConfig, global::System.Action<global::System.String, global::Microsoft.Xna.Framework.Graphics.Color> status, global::System.Boolean silent, global::System.Boolean broadcast) { return default!; }
	protected override void Register() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public enum ConfigScope : global::System.Int32 {
	ServerSide = 0,
	ClientSide = 1,
}
public unsafe class HeaderAttribute : tml::Terraria.ModLoader.Config.HeaderAttribute {
	public HeaderAttribute(global::System.String identifierOrKey) : base((global::System.String)identifierOrKey) { }
}
public unsafe class BackgroundColorAttribute : tml::Terraria.ModLoader.Config.BackgroundColorAttribute {
	public BackgroundColorAttribute(global::System.Int32 r, global::System.Int32 g, global::System.Int32 b, global::System.Int32 a) : base((global::System.Int32)r, (global::System.Int32)g, (global::System.Int32)b, (global::System.Int32)a) { }
}
public unsafe class SliderColorAttribute : tml::Terraria.ModLoader.Config.SliderColorAttribute {
	public SliderColorAttribute(global::System.Int32 r, global::System.Int32 g, global::System.Int32 b, global::System.Int32 a) : base((global::System.Int32)r, (global::System.Int32)g, (global::System.Int32)b, (global::System.Int32)a) { }
}
public unsafe class RangeAttribute : tml::Terraria.ModLoader.Config.RangeAttribute {
	public RangeAttribute(global::System.Int32 min, global::System.Int32 max) : base((global::System.Int32)min, (global::System.Int32)max) { }
	public RangeAttribute(global::System.Single min, global::System.Single max) : base((global::System.Int32)default!, (global::System.Int32)default!) { }
	public RangeAttribute(global::System.UInt32 min, global::System.UInt32 max) : base((global::System.Int32)default!, (global::System.Int32)default!) { }
	public RangeAttribute(global::System.Int64 min, global::System.Int64 max) : base((global::System.Int32)default!, (global::System.Int32)default!) { }
	public RangeAttribute(global::System.UInt64 min, global::System.UInt64 max) : base((global::System.Int32)default!, (global::System.Int32)default!) { }
	public RangeAttribute(global::System.Byte min, global::System.Byte max) : base((global::System.Int32)default!, (global::System.Int32)default!) { }
}
public unsafe class IncrementAttribute : tml::Terraria.ModLoader.Config.IncrementAttribute {
	public IncrementAttribute(global::System.Int32 increment) : base((global::System.Int32)increment) { }
	public IncrementAttribute(global::System.Single increment) : base((global::System.Int32)default!) { }
	public IncrementAttribute(global::System.UInt32 increment) : base((global::System.Int32)default!) { }
	public IncrementAttribute(global::System.Int64 increment) : base((global::System.Int32)default!) { }
	public IncrementAttribute(global::System.UInt64 increment) : base((global::System.Int32)default!) { }
	public IncrementAttribute(global::System.Byte increment) : base((global::System.Int32)default!) { }
}
public unsafe class DrawTicksAttribute : tml::Terraria.ModLoader.Config.DrawTicksAttribute {
	public DrawTicksAttribute() : base() { }
}
public enum ConfigSaveResult : global::System.Int32 {
	Success = 0,
	NeedsReload = 1,
	RequestSentToServer = 2,
}
}
