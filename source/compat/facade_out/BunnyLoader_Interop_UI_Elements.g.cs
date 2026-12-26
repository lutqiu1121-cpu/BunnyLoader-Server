#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Interop.UI.Elements {
public unsafe struct UIBestiaryEntryInfoPage : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public enum BestiaryInfoCategory : global::System.Int32 {
		Nameplate = 0,
		Portrait = 1,
		FlavorText = 2,
		Stats = 3,
		ItemsFromCatchingNPC = 4,
		ItemsFromDrops = 5,
		Misc = 6,
	}
	public UIBestiaryEntryInfoPage(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
