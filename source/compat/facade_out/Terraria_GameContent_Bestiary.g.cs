#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Bestiary {
public unsafe struct FlavorTextBestiaryInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.FlavorTextBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.FlavorTextBestiaryInfoElement __Tml => __v;
	public FlavorTextBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.FlavorTextBestiaryInfoElement v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public FlavorTextBestiaryInfoElement(global::System.String key) { }
	public FlavorTextBestiaryInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct IBestiaryInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.IBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.IBestiaryInfoElement __Tml => __v;
	public IBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.IBestiaryInfoElement v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IBestiaryInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct MoonLordPortraitBackgroundProviderBestiaryInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.MoonLordPortraitBackgroundProviderBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.MoonLordPortraitBackgroundProviderBestiaryInfoElement __Tml => __v;
	public MoonLordPortraitBackgroundProviderBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.MoonLordPortraitBackgroundProviderBestiaryInfoElement v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public MoonLordPortraitBackgroundProviderBestiaryInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BestiaryUICollectionInfo {
	private readonly tml::Terraria.GameContent.Bestiary.BestiaryUICollectionInfo __v;
	internal tml::Terraria.GameContent.Bestiary.BestiaryUICollectionInfo __Tml => __v;
	public BestiaryUICollectionInfo(tml::Terraria.GameContent.Bestiary.BestiaryUICollectionInfo v) { this.__v = v; }
	public global::Terraria.GameContent.Bestiary.BestiaryEntry OwnerEntry;
	public global::Terraria.GameContent.Bestiary.BestiaryEntryUnlockState UnlockState;
}
public enum BestiaryEntryUnlockState : global::System.Int32 {
	NotKnownAtAll_0 = 0,
	CanShowPortraitOnly_1 = 1,
	CanShowStats_2 = 2,
	CanShowDropsWithoutDropRates_3 = 3,
	CanShowDropsWithDropRates_4 = 4,
}
public unsafe struct BestiaryEntry : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.BestiaryEntry __v;
	internal tml::Terraria.GameContent.Bestiary.BestiaryEntry __Tml => __v;
	public BestiaryEntry(tml::Terraria.GameContent.Bestiary.BestiaryEntry v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BestiaryEntry(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameContent.Bestiary.NativeBestiaryInfoList get_InfoElements() { return default!; }
	public void AddTags(global::Terraria.GameContent.Bestiary.IBestiaryInfoElement[] elements) { }
	public void SetCommonEnemyUIInfoProvider(global::System.String persistentId, global::System.Boolean quickUnlock) { }
	public global::Terraria.GameContent.Bestiary.BestiaryInfoList get_Info() { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::Terraria.GameContent.Bestiary.IBestiaryUICollectionInfoProvider get_UIInfoProvider() { return ref __r1728410240; }
	public void AddTags(global::BunnyLoader.Interop.GameArray<global::Terraria.GameContent.Bestiary.IBestiaryInfoElement> elements) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.Bestiary.IBestiaryUICollectionInfoProvider __r1728410240;
}
public unsafe struct IBestiaryUICollectionInfoProvider : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.IBestiaryUICollectionInfoProvider __v;
	internal tml::Terraria.GameContent.Bestiary.IBestiaryUICollectionInfoProvider __Tml => __v;
	public IBestiaryUICollectionInfoProvider(tml::Terraria.GameContent.Bestiary.IBestiaryUICollectionInfoProvider v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IBestiaryUICollectionInfoProvider(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public global::Terraria.GameContent.Bestiary.BestiaryUICollectionInfo GetEntryUICollectionInfo() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class On_NPCWasNearPlayerTracker {
	public unsafe delegate void orig_ScanWorldForFinds(global::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker self);
	public unsafe delegate void hook_ScanWorldForFinds(global::Terraria.GameContent.Bestiary.On_NPCWasNearPlayerTracker.orig_ScanWorldForFinds orig, global::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker self);
	public static void add_ScanWorldForFinds(global::Terraria.GameContent.Bestiary.On_NPCWasNearPlayerTracker.hook_ScanWorldForFinds @value) { }
}
public unsafe struct NPCWasNearPlayerTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker __v;
	internal tml::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker __Tml => __v;
	public NPCWasNearPlayerTracker(tml::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NPCWasNearPlayerTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::BunnyLoader.Interop.GameList<global::System.Int32> get__wasSeenNearPlayerByNetId() { return default!; }
	public global::BunnyLoader.Interop.GameList<global::Microsoft.Xna.Framework.Rectangle> get__playerHitboxesForBestiary() { return default!; }
	public void RegisterWasNearby(global::Terraria.NPC npc) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BestiaryInfoList {
	public global::System.Int32 RemoveAll(global::System.Predicate<global::Terraria.GameContent.Bestiary.IBestiaryInfoElement> match) { return default!; }
}
public unsafe struct NativeBestiaryInfoList {
	public void Add(global::Terraria.GameContent.Bestiary.IBestiaryInfoElement element) { }
	public void Add(global::Terraria.GameContent.Bestiary.FlavorTextBestiaryInfoElement element) { }
	public void AddRange(global::System.Collections.Generic.IEnumerable<global::Terraria.GameContent.Bestiary.IBestiaryInfoElement> elements) { }
}
public unsafe struct ModBiomeBestiaryInfoElement {
	private readonly tml::Terraria.GameContent.Bestiary.ModBiomeBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.ModBiomeBestiaryInfoElement __Tml => __v;
	public ModBiomeBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.ModBiomeBestiaryInfoElement v) { this.__v = v; }
	public readonly global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement Element;
	public static global::Terraria.GameContent.Bestiary.IBestiaryInfoElement op_Implicit(global::Terraria.GameContent.Bestiary.ModBiomeBestiaryInfoElement element) { return default!; }
}
public unsafe struct BestiaryDatabaseNPCsPopulator : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator __v;
	internal tml::Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator __Tml => __v;
	public BestiaryDatabaseNPCsPopulator(tml::Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class CommonTags {
		public unsafe class SpawnConditions {
			public unsafe class Biomes {
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheCorruption() { return ref __r619815985; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheCrimson() { return ref __r2088475955; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Surface() { return ref __r932861995; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundJungle() { return ref __r985080380; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheUnderworld() { return ref __r1395107291; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheDungeon() { return ref __r1649142122; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Underground() { return ref __r1902484328; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheHallow() { return ref __r1094985855; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundMushroom() { return ref __r1136014831; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Jungle() { return ref __r912973414; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Caverns() { return ref __r697437084; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundSnow() { return ref __r319302205; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Ocean() { return ref __r1197852412; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_SurfaceMushroom() { return ref __r1215864022; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundDesert() { return ref __r1114048448; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Snow() { return ref __r1470816940; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Desert() { return ref __r2005971454; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_TheTemple() { return ref __r501194091; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundCorruption() { return ref __r876534971; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundCrimson() { return ref __r1490230653; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_UndergroundHallow() { return ref __r1796762135; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_Sky() { return ref __r1179101889; }
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r619815985;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r2088475955;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r932861995;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r985080380;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1395107291;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1649142122;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1902484328;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1094985855;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1136014831;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r912973414;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r697437084;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r319302205;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1197852412;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1215864022;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1114048448;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1470816940;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r2005971454;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r501194091;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r876534971;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1490230653;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1796762135;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1179101889;
			}
			public unsafe class Events {
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_BloodMoon() { return ref __r2043555967; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement get_Rain() { return ref __r1268879013; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement get_Sandstorm() { return ref __r573217199; }
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r2043555967;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement __r1268879013;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement __r573217199;
			}
			public unsafe class Times {
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_DayTime() { return ref __r992053608; }
				public static ref global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement get_NightTime() { return ref __r1724152082; }
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r992053608;
				private static global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __r1724152082;
			}
		}
	}
	public BestiaryDatabaseNPCsPopulator(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct SpawnConditionBestiaryInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement __Tml => __v;
	public SpawnConditionBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpawnConditionBestiaryInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryInfoElement v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BestiaryDatabase : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.BestiaryDatabase __v;
	internal tml::Terraria.GameContent.Bestiary.BestiaryDatabase __Tml => __v;
	public BestiaryDatabase(tml::Terraria.GameContent.Bestiary.BestiaryDatabase v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BestiaryDatabase(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct SpawnConditionBestiaryOverlayInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement __Tml => __v;
	public SpawnConditionBestiaryOverlayInfoElement(tml::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpawnConditionBestiaryOverlayInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.GameContent.Bestiary.SpawnConditionBestiaryOverlayInfoElement v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BestiaryUnlocksTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.BestiaryUnlocksTracker __v;
	internal tml::Terraria.GameContent.Bestiary.BestiaryUnlocksTracker __Tml => __v;
	public BestiaryUnlocksTracker(tml::Terraria.GameContent.Bestiary.BestiaryUnlocksTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BestiaryUnlocksTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameContent.Bestiary.NPCWasNearPlayerTracker get_Sights() { return default!; }
	public ref global::Terraria.GameContent.Bestiary.NPCKillsTracker get_Kills() { return ref __r1832315442; }
	public ref global::Terraria.GameContent.Bestiary.NPCWasChatWithTracker get_Chats() { return ref __r563275724; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.Bestiary.NPCKillsTracker __r1832315442;
	private static global::Terraria.GameContent.Bestiary.NPCWasChatWithTracker __r563275724;
}
public unsafe struct NPCKillsTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.NPCKillsTracker __v;
	internal tml::Terraria.GameContent.Bestiary.NPCKillsTracker __Tml => __v;
	public NPCKillsTracker(tml::Terraria.GameContent.Bestiary.NPCKillsTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NPCKillsTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void RegisterKill(global::Terraria.NPC npc) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct NPCWasChatWithTracker : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.NPCWasChatWithTracker __v;
	internal tml::Terraria.GameContent.Bestiary.NPCWasChatWithTracker __Tml => __v;
	public NPCWasChatWithTracker(tml::Terraria.GameContent.Bestiary.NPCWasChatWithTracker v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NPCWasChatWithTracker(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void RegisterChatStartWith(global::Terraria.NPC npc) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BossBestiaryInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.BossBestiaryInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.BossBestiaryInfoElement __Tml => __v;
	public BossBestiaryInfoElement(tml::Terraria.GameContent.Bestiary.BossBestiaryInfoElement v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BossBestiaryInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.GameContent.Bestiary.BossBestiaryInfoElement v) { return default!; }
	public static global::Terraria.GameContent.Bestiary.BossBestiaryInfoElement New() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct FilterProviderInfoElement : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.FilterProviderInfoElement __v;
	internal tml::Terraria.GameContent.Bestiary.FilterProviderInfoElement __Tml => __v;
	public FilterProviderInfoElement(tml::Terraria.GameContent.Bestiary.FilterProviderInfoElement v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public FilterProviderInfoElement(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct IBestiaryBackgroundImagePathAndColorProvider : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundImagePathAndColorProvider __v;
	internal tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundImagePathAndColorProvider __Tml => __v;
	public IBestiaryBackgroundImagePathAndColorProvider(tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundImagePathAndColorProvider v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IBestiaryBackgroundImagePathAndColorProvider(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct IBestiaryBackgroundOverlayAndColorProvider : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundOverlayAndColorProvider __v;
	internal tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundOverlayAndColorProvider __Tml => __v;
	public IBestiaryBackgroundOverlayAndColorProvider(tml::Terraria.GameContent.Bestiary.IBestiaryBackgroundOverlayAndColorProvider v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IBestiaryBackgroundOverlayAndColorProvider(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
