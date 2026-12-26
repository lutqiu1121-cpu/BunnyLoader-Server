#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Localization {
public unsafe class Language {
	public static global::System.String GetTextValue(global::System.String key, global::System.Object[] args) { return tml::Terraria.Localization.Language.GetTextValue(key, args); }
	public static global::Terraria.Localization.LocalizedText GetOrRegister(global::System.String key, global::System.Func<global::System.String> makeDefaultValue) { return default!; }
	public static ref readonly global::Terraria.Localization.GameCulture get_ActiveCulture() { return ref __r1503181262; }
	public static global::Terraria.Localization.LocalizedText GetText(global::System.String key) { return default!; }
	public static global::System.String GetTextValue(global::System.String key) { return tml::Terraria.Localization.Language.GetTextValue(key); }
	public static global::System.String GetTextValue(global::System.String key, global::BunnyLoader.Interop.GameObject arg0) { return default!; }
	public static global::System.String GetTextValue(global::System.String key, global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameObject> args) { return default!; }
	public static global::System.Boolean Exists(global::System.String key) { return tml::Terraria.Localization.Language.Exists(key); }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> FindAll(global::BunnyLoader.Interop.GameObject regex) { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> FindAll(global::Terraria.Localization.LanguageSearchFilter filter) { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> FindAll(global::System.Func<global::System.String, global::Terraria.Localization.LocalizedText, global::System.Boolean> filter) { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> FindAll(global::System.String categoryName) { return default!; }
	private static global::Terraria.Localization.GameCulture __r1503181262;
}
public unsafe struct LocalizedText : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Localization.LocalizedText __v;
	internal tml::Terraria.Localization.LocalizedText __Tml => __v;
	public LocalizedText(tml::Terraria.Localization.LocalizedText v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LocalizedText(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.String Format(global::System.Object[] args) { return default!; }
	public global::Terraria.Localization.LocalizedText WithFormatArgs(global::System.Object[] args) { return default!; }
	public global::Terraria.Localization.NetworkText ToNetworkText(global::System.String[] substitutions) { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Terraria.Localization.LocalizedText a, global::Terraria.Localization.LocalizedText b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Localization.LocalizedText a, global::Terraria.Localization.LocalizedText b) { return default!; }
	public static ref global::Terraria.Localization.LocalizedText get_Empty() { return ref __r280901348; }
	public global::System.String get_Key() { return default!; }
	public global::System.String get_Value() { return default!; }
	public global::Terraria.Localization.NetworkText ToNetworkText() { return default!; }
	public global::Terraria.Localization.NetworkText ToNetworkText(global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameObject> substitutions) { return default!; }
	public global::System.String Format(global::BunnyLoader.Interop.GameObject arg0) { return default!; }
	public global::System.String Format(global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameObject> args) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Localization.LocalizedText __r280901348;
}
public unsafe struct NetworkText : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Localization.NetworkText __v;
	internal tml::Terraria.Localization.NetworkText __Tml => __v;
	public NetworkText(tml::Terraria.Localization.NetworkText v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NetworkText(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.Localization.NetworkText FromKey(global::System.String key, global::System.Object[] substitutions) { return default!; }
	public static global::Terraria.Localization.NetworkText FromLiteral(global::System.String text) { return default!; }
	public static global::Terraria.Localization.NetworkText FromKey(global::System.String key, global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameObject> substitutions) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct GameCulture : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Localization.GameCulture __v;
	internal tml::Terraria.Localization.GameCulture __Tml => __v;
	public GameCulture(tml::Terraria.Localization.GameCulture v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameCulture(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean op_Equality(global::Terraria.Localization.GameCulture a, global::Terraria.Localization.GameCulture b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Localization.GameCulture a, global::Terraria.Localization.GameCulture b) { return default!; }
	public static global::Terraria.Localization.GameCulture get_DefaultCulture() { return default!; }
	public global::System.String get_Name() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct LanguageManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Localization.LanguageManager __v;
	internal tml::Terraria.Localization.LanguageManager __Tml => __v;
	public LanguageManager(tml::Terraria.Localization.LanguageManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LanguageManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Terraria.Localization.LanguageManager get_Instance() { return ref __r1245092008; }
	public global::Terraria.Localization.GameCulture get_ActiveCulture() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Localization.LanguageManager __r1245092008;
}
public unsafe struct LanguageSearchFilter : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Localization.LanguageSearchFilter __v;
	internal tml::Terraria.Localization.LanguageSearchFilter __Tml => __v;
	public LanguageSearchFilter(tml::Terraria.Localization.LanguageSearchFilter v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public LanguageSearchFilter(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
