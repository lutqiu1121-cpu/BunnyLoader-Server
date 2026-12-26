#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ModLoader.Default {
public abstract unsafe class TEModdedPylon : tml::Terraria.ModLoader.Default.TEModdedPylon, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public TEModdedPylon() : base() { }
	public new virtual global::System.Int32 ID { get { return default!; } set { } }
	public new virtual global::Terraria.DataStructures.Point16 Position { get { return default!; } set { } }
	public new virtual global::System.Boolean RequiresUpdates { get { return default!; } set { } }
	public new virtual global::Terraria.DataStructures.PlacementHook Generic_HookPostPlaceMyPlayer { get { return default!; } }
	public new virtual global::System.Boolean NewInstanceOnNetReceive { get { return default!; } }
	protected new virtual void Register() { }
	public new virtual void SaveData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public new virtual void LoadData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public new virtual void OnNetReceiveApplied() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return default!; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return default!; }
	public new virtual void SetupContent() { }
	public new virtual void SetStaticDefaults() { }
	protected new virtual void InitTemplateInstance() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
}
