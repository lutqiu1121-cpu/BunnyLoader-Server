#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent {
public unsafe struct PlayerSittingHelper {
	private readonly tml::Terraria.GameContent.PlayerSittingHelper __v;
	internal tml::Terraria.GameContent.PlayerSittingHelper __Tml => __v;
	public PlayerSittingHelper(tml::Terraria.GameContent.PlayerSittingHelper v) { this.__v = v; }
	public global::System.Boolean isSitting;
	public global::Terraria.GameContent.ExtraSeatInfo details;
	public global::Microsoft.Xna.Framework.Vector2 offsetForSeat;
	public global::System.Int32 sittingIndex;
	public global::System.Boolean TryGetSittingBlock(global::Terraria.Player player, out global::Terraria.Tile tile) { tile = default!; return default!; }
	public void SitUp(global::Terraria.Player player, global::System.Boolean multiplayerBroadcast) { }
	public void SitDown(global::Terraria.Player player, global::System.Int32 x, global::System.Int32 y) { }
}
public unsafe class TextureAssets {
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public static global::Terraria.GameContent.TextureAssetArray get_Projectile() { return default!; }
	public static global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_MagicPixel() { return default!; }
}
public sealed unsafe class TextureAssetArray {
	public global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_Item(global::System.Int32 index) { return default!; }
}
public unsafe struct FlexibleTileWand : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.FlexibleTileWand __v;
	internal tml::Terraria.GameContent.FlexibleTileWand __Tml => __v;
	public FlexibleTileWand(tml::Terraria.GameContent.FlexibleTileWand v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public FlexibleTileWand(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameContent.FlexibleTileWand AddVariations(global::System.Int32 itemType, global::System.Int32 tileIdToPlace, global::System.Int32[] stylesToPlace) { return default!; }
	public static ref global::Terraria.GameContent.FlexibleTileWand get_RubblePlacementSmall() { return ref __r1999270570; }
	public static ref global::Terraria.GameContent.FlexibleTileWand get_RubblePlacementMedium() { return ref __r1299200977; }
	public static ref global::Terraria.GameContent.FlexibleTileWand get_RubblePlacementLarge() { return ref __r2115830906; }
	public void AddVariations(global::System.Int32 itemType, global::System.Int32 tileIdToPlace, global::BunnyLoader.Interop.GameArray<global::System.Int32> stylesToPlace) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.FlexibleTileWand __r1999270570;
	private static global::Terraria.GameContent.FlexibleTileWand __r1299200977;
	private static global::Terraria.GameContent.FlexibleTileWand __r2115830906;
}
public unsafe struct PlayerSleepingHelper {
	private readonly tml::Terraria.GameContent.PlayerSleepingHelper __v;
	internal tml::Terraria.GameContent.PlayerSleepingHelper __Tml => __v;
	public PlayerSleepingHelper(tml::Terraria.GameContent.PlayerSleepingHelper v) { this.__v = v; }
	public global::System.Boolean isSleeping;
	public global::System.Int32 sleepingIndex;
	public global::System.Int32 timeSleeping;
	public global::Microsoft.Xna.Framework.Vector2 visualOffsetOfBedBase;
	public void StartSleeping(global::Terraria.Player player, global::System.Int32 x, global::System.Int32 y) { }
}
public unsafe struct ExtraSeatInfo {
	private readonly tml::Terraria.GameContent.ExtraSeatInfo __v;
	internal tml::Terraria.GameContent.ExtraSeatInfo __Tml => __v;
	public ExtraSeatInfo(tml::Terraria.GameContent.ExtraSeatInfo v) { this.__v = v; }
	public global::System.Boolean IsAToilet;
}
public unsafe struct TeleportPylonInfo {
	private readonly tml::Terraria.GameContent.TeleportPylonInfo __v;
	internal tml::Terraria.GameContent.TeleportPylonInfo __Tml => __v;
	public TeleportPylonInfo(tml::Terraria.GameContent.TeleportPylonInfo v) { this.__v = v; }
	public global::Terraria.DataStructures.Point16 PositionInTiles;
	public global::Terraria.GameContent.TeleportPylonType TypeOfPylon;
}
public unsafe struct TreePaintingSettings : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.TreePaintingSettings __v;
	internal tml::Terraria.GameContent.TreePaintingSettings __Tml => __v;
	public TreePaintingSettings(tml::Terraria.GameContent.TreePaintingSettings v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TreePaintingSettings(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::System.Single get_SpecialGroupMinimalHueValue() { return ref __r702128109; }
	public ref global::System.Single get_SpecialGroupMaximumHueValue() { return ref __r810536541; }
	public ref global::System.Single get_SpecialGroupMinimumSaturationValue() { return ref __r1581760796; }
	public ref global::System.Single get_SpecialGroupMaximumSaturationValue() { return ref __r1286732141; }
	public ref global::System.Boolean get_UseSpecialGroups() { return ref __r488979663; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Single __r702128109;
	private static global::System.Single __r810536541;
	private static global::System.Single __r1581760796;
	private static global::System.Single __r1286732141;
	private static global::System.Boolean __r488979663;
}
public unsafe struct ChildSafety : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.ChildSafety __v;
	internal tml::Terraria.GameContent.ChildSafety __Tml => __v;
	public ChildSafety(tml::Terraria.GameContent.ChildSafety v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ChildSafety(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_SafeGore() { return ref __r1708092432; }
	public static global::System.Boolean get_Disabled() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1708092432;
}
public unsafe struct PlayerEyeHelper {
	private readonly tml::Terraria.GameContent.PlayerEyeHelper __v;
	internal tml::Terraria.GameContent.PlayerEyeHelper __Tml => __v;
	public PlayerEyeHelper(tml::Terraria.GameContent.PlayerEyeHelper v) { this.__v = v; }
	public global::Terraria.GameContent.PlayerEyeHelper.EyeState _state;
	public global::System.Int32 _timeInState;
	public global::System.Int32 __field8;
	public enum EyeFrame : global::System.Int32 {
		EyeOpen = 0,
		EyeHalfClosed = 1,
		EyeClosed = 2,
	}
	public enum EyeState : global::System.Int32 {
		NormalBlinking = 0,
		InStorm = 1,
		InBed = 2,
		JustTookDamage = 3,
		IsModeratelyDamaged = 4,
		IsBlind = 5,
		IsTipsy = 6,
		IsPoisoned = 7,
		LowMana = 8,
	}
	public global::Terraria.GameContent.PlayerEyeHelper.EyeFrame get_CurrentEyeFrame() { return default!; }
	public void set_CurrentEyeFrame(global::Terraria.GameContent.PlayerEyeHelper.EyeFrame @value) { }
}
public unsafe class FixExploitManEaters {
	public static void ProtectSpot(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.GameContent.FixExploitManEaters.ProtectSpot(x, y); return; }
}
public unsafe class On_ShopHelper {
	public unsafe delegate void orig_ProcessMood(global::Terraria.GameContent.ShopHelper self, global::Terraria.Player player, global::Terraria.NPC npc);
	public unsafe delegate void hook_ProcessMood(global::Terraria.GameContent.On_ShopHelper.orig_ProcessMood orig, global::Terraria.GameContent.ShopHelper self, global::Terraria.Player player, global::Terraria.NPC npc);
	public static void add_ProcessMood(global::Terraria.GameContent.On_ShopHelper.hook_ProcessMood @value) { }
}
public unsafe struct ShopHelper : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.ShopHelper __v;
	internal tml::Terraria.GameContent.ShopHelper __Tml => __v;
	public ShopHelper(tml::Terraria.GameContent.ShopHelper v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ShopHelper(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.String get__currentHappiness() { return default!; }
	public void set__currentHappiness(global::System.String @value) { }
	public ref global::System.Single get__currentPriceAdjustment() { return ref __r1698756743; }
	public global::System.Single LimitAndRoundMultiplier(global::System.Single priceAdjustment) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Single __r1698756743;
}
public unsafe struct ItemTrader : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.ItemTrader __v;
	internal tml::Terraria.GameContent.ItemTrader __Tml => __v;
	public ItemTrader(tml::Terraria.GameContent.ItemTrader v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ItemTrader(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Terraria.GameContent.ItemTrader get_ChlorophyteExtractinator() { return ref __r2106608333; }
	public void AddOption_OneWay(global::System.Int32 takingItemType, global::System.Int32 takingItemStack, global::System.Int32 givingItemType, global::System.Int32 givingItemStack) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.GameContent.ItemTrader __r2106608333;
}
public unsafe class On_ShimmerTransforms {
	public unsafe delegate global::System.Boolean orig_IsItemTransformLocked(global::System.Int32 type);
	public unsafe delegate global::System.Boolean hook_IsItemTransformLocked(global::Terraria.GameContent.On_ShimmerTransforms.orig_IsItemTransformLocked orig, global::System.Int32 type);
	public static void add_IsItemTransformLocked(global::Terraria.GameContent.On_ShimmerTransforms.hook_IsItemTransformLocked @value) { }
}
public unsafe struct PlayerNPCHitSource {
	private readonly tml::Terraria.GameContent.PlayerNPCHitSource __v;
	internal tml::Terraria.GameContent.PlayerNPCHitSource __Tml => __v;
	public PlayerNPCHitSource(tml::Terraria.GameContent.PlayerNPCHitSource v) { this.__v = v; }
	public global::System.Int32 ItemType;
	public global::System.Int32 ProjType;
	public global::BunnyLoader.Interop.GameString Other;
}
public unsafe interface ITownNPCProfile {
	public abstract global::System.Int32 RollVariation();
	public abstract global::System.String GetNameForVariant(global::Terraria.NPC npc);
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTextureNPCShouldUse(global::Terraria.NPC npc);
	public abstract global::System.Int32 GetHeadTextureIndex(global::Terraria.NPC npc);
}
public abstract unsafe class NPCInteraction : tml::Terraria.GameContent.NPCInteraction {
	public NPCInteraction() : base() { }
}
public enum TeleportPylonType : global::System.Byte {
	SurfacePurity = 0,
	Jungle = 1,
	Hallow = 2,
	Underground = 3,
	Beach = 4,
	Desert = 5,
	Snow = 6,
	GlowingMushroom = 7,
	Victory = 8,
	Underworld = 9,
	Shimmer = 10,
	Count = 11,
}
}
