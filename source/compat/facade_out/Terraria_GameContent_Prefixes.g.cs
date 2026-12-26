#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Prefixes {
public unsafe struct PrefixLegacy : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Prefixes.PrefixLegacy __v;
	internal tml::Terraria.GameContent.Prefixes.PrefixLegacy __Tml => __v;
	public PrefixLegacy(tml::Terraria.GameContent.Prefixes.PrefixLegacy v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct ItemSets : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Prefixes.PrefixLegacy.ItemSets __v;
		internal tml::Terraria.GameContent.Prefixes.PrefixLegacy.ItemSets __Tml => __v;
		public ItemSets(tml::Terraria.GameContent.Prefixes.PrefixLegacy.ItemSets v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public ItemSets(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemsThatCanHaveLegendary2() { return ref __r704630594; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_SwordsHammersAxesPicks() { return ref __r1298340087; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r704630594;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1298340087;
	}
	public PrefixLegacy(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
