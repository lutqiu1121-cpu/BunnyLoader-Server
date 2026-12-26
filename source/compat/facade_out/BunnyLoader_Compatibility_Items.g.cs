#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.Items {
public sealed unsafe class Item {
	private readonly tml::Terraria.Item __v;
	private int __width, __height, __whoAmI, __playerIndex, __timeSinceItemSpawned, __noGrabDelay;
	private bool __active, __beingGrabbed, __wet, __shimmerWet;
	public Item(tml::Terraria.Item v) { __v = v; }
	public Item() { __v = new tml::Terraria.Item(); }
	public Item(global::System.Int32 setDefaultsToType, global::System.Int32 stack, global::System.Int32 prefix) { __v = new tml::Terraria.Item(setDefaultsToType, stack, prefix); }
	public static global::BunnyLoader.Compatibility.Items.Item FromNative(global::Terraria.Item @value) { return new Item(@value.__Tml); }
	public static global::Terraria.Item ToNative(global::BunnyLoader.Compatibility.Items.Item item) { return new global::Terraria.Item(item.__v); }
	public static global::BunnyLoader.Compatibility.Items.Item op_Implicit(global::Terraria.Item item) { return new Item(item.__Tml); }
	public static global::BunnyLoader.Compatibility.Items.Item op_Implicit(global::Terraria.WorldItem item) { return default!; }
	public static global::Terraria.Item op_Implicit(global::BunnyLoader.Compatibility.Items.Item item) { return new global::Terraria.Item(item.__v); }
	public global::System.Collections.Generic.List<global::Terraria.ModLoader.PrefixCategory> GetPrefixCategories() { return default!; }
	public global::Terraria.ModLoader.ModItem get_ModItem() { return __v.ModItem as global::Terraria.ModLoader.ModItem; }
	public global::Terraria.ModLoader.DamageClass get_DamageType() { return default!; }
	public void set_DamageType(global::Terraria.ModLoader.DamageClass @value) { }
	public void set_ResearchUnlockCount(global::System.Int32 @value) { __v.ResearchUnlockCount = @value; }
	public void set_attackSpeedOnlyAffectsWeaponAnimation(global::System.Boolean @value) { __v.attackSpeedOnlyAffectsWeaponAnimation = @value; }
	public M0 GetGlobalItem<M0>() where M0 : tml::Terraria.ModLoader.GlobalItem { return __v.GetGlobalItem<M0>(); }
	public global::System.Boolean TryGetGlobalItem<M0>(out M0 result) where M0 : tml::Terraria.ModLoader.GlobalItem { return __v.TryGetGlobalItem(out result); }
	public global::System.Boolean CountsAsClass<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return __v.CountsAsClass<M0>(); }
	public void SetDefaults(global::System.Int32 Type, global::Terraria.GameContent.Items.ItemVariant variant) { }
	public void CloneDefaults(global::System.Int32 typeToClone) { }
	public global::BunnyLoader.Compatibility.Items.Item Clone() { return new Item(__v.Clone()); }
	public global::Terraria.WorldItem GetWorldItem() { return default!; }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean noBroadcast) { return default!; }
	public static global::System.Int32 NewItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean noBroadcast) { return default!; }
	public static global::System.Int32 NewItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Compatibility.Items.Item item, global::System.Nullable<global::System.Int32> stackOverride, global::System.Boolean noBroadcast) { return default!; }
	public static global::System.Int32 NewItem(global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean noBroadcast) { return default!; }
	public global::System.Nullable<global::System.Int32> get_useLimitPerAnimation() { return __v.useLimitPerAnimation; }
	public void set_useLimitPerAnimation(global::System.Nullable<global::System.Int32> @value) { __v.useLimitPerAnimation = @value; }
	public void set_consumeAmmoOnFirstShotOnly(global::System.Boolean @value) { __v.consumeAmmoOnFirstShotOnly = @value; }
	public void set_consumeAmmoOnLastShotOnly(global::System.Boolean @value) { __v.consumeAmmoOnLastShotOnly = @value; }
	public void DefaultToTorch(global::System.Int32 tileIDToPlace, global::System.Int32 tileStyleToPlace, global::System.Boolean allowWaterPlacement) { __v.DefaultToTorch(tileIDToPlace, tileStyleToPlace, allowWaterPlacement); }
	public void DefaultToCapturedCritter(global::System.Int32 npcIdToSpawnOnUse) { __v.DefaultToCapturedCritter(npcIdToSpawnOnUse); }
	public void DefaultToPlaceableWall(global::System.Int32 wallToPlace) { __v.DefaultToPlaceableWall(wallToPlace); }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Rectangle bounds, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix) { return default!; }
	public static global::System.Int32 NewItem<M0>(M0 source, global::Microsoft.Xna.Framework.Rectangle bounds, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static global::System.Int32 NewItem<M0>(M0 source, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static void RequestNewItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 type, global::System.Int32 stack, global::System.Int32 prefix, global::Terraria.NewItemOwnership ownership, global::Microsoft.Xna.Framework.Vector2 velocity) { }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix) { return default!; }
	public static global::System.Int32 NewItem<M0>(M0 source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public global::System.Int32 get_ArmorPenetration() { return default!; }
	public void set_ArmorPenetration(global::System.Int32 @value) { }
	public global::System.Int32 get_whoAmI() { return __whoAmI; }
	public global::System.Int32 get_playerIndexTheItemIsReservedFor() { return __playerIndex; }
	public global::Microsoft.Xna.Framework.Vector2 get_Size() { return default!; }
	public global::System.Int32 get_width() { return __width; }
	public void set_width(global::System.Int32 @value) { __width = @value; }
	public global::System.Int32 get_height() { return __height; }
	public void set_height(global::System.Int32 @value) { __height = @value; }
	public global::Microsoft.Xna.Framework.Vector2 get_Bottom() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_Hitbox() { return default!; }
	public global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 destination) { return default!; }
	public global::System.Int32 get_timeSinceItemSpawned() { return __timeSinceItemSpawned; }
	public global::System.Int32 get_noGrabDelay() { return __noGrabDelay; }
	public void set_noGrabDelay(global::System.Int32 @value) { __noGrabDelay = @value; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_position() { return default!; }
	public void set_position(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_velocity() { return default!; }
	public void set_velocity(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::System.Boolean get_active() { return __active; }
	public global::System.Boolean get_beingGrabbed() { return __beingGrabbed; }
	public void set_beingGrabbed(global::System.Boolean @value) { __beingGrabbed = @value; }
	public void RemoveFromWorld() { }
	public global::System.Boolean get_wet() { return __wet; }
	public void set_wet(global::System.Boolean @value) { __wet = @value; }
	public void set_shimmerWet(global::System.Boolean @value) { __shimmerWet = @value; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromThis() { return default!; }
	public static void ShimmerEffect(global::Microsoft.Xna.Framework.Vector2 position) { }
	public static global::System.Int32 NPCtoBanner(global::System.Int32 npcType) { return default!; }
	public static ref global::System.Int32 get_CommonMaxStack() { return ref tml::Terraria.Item.CommonMaxStack; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_staff() { __r1757680649 = new global::BunnyLoader.Interop.GameArray<global::System.Boolean>(tml::Terraria.Item.staff); return ref __r1757680649; }
	public void set_mech(global::System.Boolean @value) { __v.mech = @value; }
	public global::System.Byte get_dye() { return (byte)__v.dye; }
	public void set_dye(global::System.Byte @value) { __v.dye = @value; }
	public global::System.Int32 get_fishingPole() { return __v.fishingPole; }
	public void set_fishingPole(global::System.Int32 @value) { __v.fishingPole = @value; }
	public void set_bait(global::System.Int32 @value) { __v.bait = @value; }
	public global::System.Int16 get_makeNPC() { return (short)__v.makeNPC; }
	public void set_makeNPC(global::System.Int16 @value) { __v.makeNPC = @value; }
	public global::System.Boolean get_expertOnly() { return __v.expertOnly; }
	public global::System.Boolean get_expert() { return __v.expert; }
	public void set_expert(global::System.Boolean @value) { __v.expert = @value; }
	public global::System.Int32 get_type() { return __v.type; }
	public void set_type(global::System.Int32 @value) { __v.type = @value; }
	public global::System.Boolean get_favorited() { return __v.favorited; }
	public void set_favorited(global::System.Boolean @value) { __v.favorited = @value; }
	public global::System.Byte get_holdStyle() { return (byte)__v.holdStyle; }
	public void set_holdStyle(global::System.Byte @value) { __v.holdStyle = @value; }
	public global::System.Byte get_useStyle() { return (byte)__v.useStyle; }
	public void set_useStyle(global::System.Byte @value) { __v.useStyle = @value; }
	public global::System.Boolean get_channel() { return __v.channel; }
	public void set_channel(global::System.Boolean @value) { __v.channel = @value; }
	public global::System.Boolean get_accessory() { return __v.accessory; }
	public void set_accessory(global::System.Boolean @value) { __v.accessory = @value; }
	public global::System.Int32 get_useAnimation() { return __v.useAnimation; }
	public void set_useAnimation(global::System.Int32 @value) { __v.useAnimation = @value; }
	public global::System.Int32 get_useTime() { return __v.useTime; }
	public void set_useTime(global::System.Int32 @value) { __v.useTime = @value; }
	public global::System.Int32 get_stack() { return __v.stack; }
	public void set_stack(global::System.Int32 @value) { __v.stack = @value; }
	public global::System.Int32 get_maxStack() { return __v.maxStack; }
	public void set_maxStack(global::System.Int32 @value) { __v.maxStack = @value; }
	public global::System.Int32 get_pick() { return __v.pick; }
	public void set_pick(global::System.Int32 @value) { __v.pick = @value; }
	public global::System.Int32 get_axe() { return __v.axe; }
	public void set_axe(global::System.Int32 @value) { __v.axe = @value; }
	public global::System.Int32 get_hammer() { return __v.hammer; }
	public void set_hammer(global::System.Int32 @value) { __v.hammer = @value; }
	public global::System.Int32 get_tileBoost() { return __v.tileBoost; }
	public void set_tileBoost(global::System.Int32 @value) { __v.tileBoost = @value; }
	public global::System.Int32 get_createTile() { return __v.createTile; }
	public void set_createTile(global::System.Int32 @value) { __v.createTile = @value; }
	public global::System.Int32 get_createWall() { return __v.createWall; }
	public void set_createWall(global::System.Int32 @value) { __v.createWall = @value; }
	public void set_placeStyle(global::System.Int32 @value) { __v.placeStyle = @value; }
	public global::System.Int32 get_damage() { return __v.damage; }
	public void set_damage(global::System.Int32 @value) { __v.damage = @value; }
	public global::System.Single get_knockBack() { return __v.knockBack; }
	public void set_knockBack(global::System.Single @value) { __v.knockBack = @value; }
	public global::System.Int32 get_healLife() { return __v.healLife; }
	public void set_healLife(global::System.Int32 @value) { __v.healLife = @value; }
	public global::System.Int32 get_healMana() { return __v.healMana; }
	public void set_healMana(global::System.Int32 @value) { __v.healMana = @value; }
	public global::System.Boolean get_potion() { return __v.potion; }
	public void set_potion(global::System.Boolean @value) { __v.potion = @value; }
	public global::System.Boolean get_consumable() { return __v.consumable; }
	public void set_consumable(global::System.Boolean @value) { __v.consumable = @value; }
	public global::System.Boolean get_autoReuse() { return __v.autoReuse; }
	public void set_autoReuse(global::System.Boolean @value) { __v.autoReuse = @value; }
	public void set_useTurn(global::System.Boolean @value) { __v.useTurn = @value; }
	public void set_color(global::Microsoft.Xna.Framework.Graphics.Color @value) { }
	public global::System.Int32 get_alpha() { return __v.alpha; }
	public global::System.Single get_scale() { return __v.scale; }
	public void set_scale(global::System.Single @value) { __v.scale = @value; }
	public global::Terraria.Audio.LegacySoundStyle get_UseSound() { return default!; }
	public void set_UseSound(global::Terraria.Audio.LegacySoundStyle @value) { }
	public global::System.Int32 get_defense() { return __v.defense; }
	public void set_defense(global::System.Int32 @value) { __v.defense = @value; }
	public global::System.Int32 get_headSlot() { return __v.headSlot; }
	public global::System.Int32 get_bodySlot() { return __v.bodySlot; }
	public global::System.Int32 get_legSlot() { return __v.legSlot; }
	public global::System.SByte get_wingSlot() { return (sbyte)__v.wingSlot; }
	public void set_wingSlot(global::System.SByte @value) { __v.wingSlot = @value; }
	public global::System.Int32 get_rare() { return __v.rare; }
	public void set_rare(global::System.Int32 @value) { __v.rare = @value; }
	public global::System.Int32 get_shoot() { return __v.shoot; }
	public void set_shoot(global::System.Int32 @value) { __v.shoot = @value; }
	public global::System.Single get_shootSpeed() { return __v.shootSpeed; }
	public void set_shootSpeed(global::System.Single @value) { __v.shootSpeed = @value; }
	public global::System.Int32 get_ammo() { return __v.ammo; }
	public void set_ammo(global::System.Int32 @value) { __v.ammo = @value; }
	public global::System.Boolean get_notAmmo() { return __v.notAmmo; }
	public void set_notAmmo(global::System.Boolean @value) { __v.notAmmo = @value; }
	public global::System.Int32 get_useAmmo() { return __v.useAmmo; }
	public void set_useAmmo(global::System.Int32 @value) { __v.useAmmo = @value; }
	public void set_lifeRegen(global::System.Int32 @value) { __v.lifeRegen = @value; }
	public global::System.Int32 get_mana() { return __v.mana; }
	public void set_mana(global::System.Int32 @value) { __v.mana = @value; }
	public global::System.Boolean get_noUseGraphic() { return __v.noUseGraphic; }
	public void set_noUseGraphic(global::System.Boolean @value) { __v.noUseGraphic = @value; }
	public global::System.Boolean get_noMelee() { return __v.noMelee; }
	public void set_noMelee(global::System.Boolean @value) { __v.noMelee = @value; }
	public global::System.Int32 get_value() { return __v.value; }
	public void set_value(global::System.Int32 @value) { __v.value = @value; }
	public global::System.Boolean get_social() { return __v.social; }
	public global::System.Boolean get_vanity() { return __v.vanity; }
	public void set_vanity(global::System.Boolean @value) { __v.vanity = @value; }
	public global::System.Boolean get_noWet() { return __v.noWet; }
	public global::System.Int32 get_buffType() { return __v.buffType; }
	public void set_buffType(global::System.Int32 @value) { __v.buffType = @value; }
	public global::System.Int32 get_buffTime() { return __v.buffTime; }
	public void set_buffTime(global::System.Int32 @value) { __v.buffTime = @value; }
	public void set_mountType(global::System.Int32 @value) { __v.mountType = @value; }
	public void set_shopCustomPrice(global::BunnyLoader.Interop.GameNullable<global::System.Int32> @value) { }
	public void set_shootsEveryUse(global::System.Boolean @value) { __v.shootsEveryUse = @value; }
	public global::System.Int32 get_crit() { return __v.crit; }
	public void set_crit(global::System.Int32 @value) { __v.crit = @value; }
	public global::System.Byte get_prefix() { return (byte)__v.prefix; }
	public void set_prefix(global::System.Byte @value) { __v.prefix = @value; }
	public void set_sentry(global::System.Boolean @value) { __v.sentry = @value; }
	public global::System.Int32 get_reuseDelay() { return __v.reuseDelay; }
	public void set_reuseDelay(global::System.Int32 @value) { __v.reuseDelay = @value; }
	public global::System.String get_Name() { return __v.Name; }
	public global::System.Int32 get_OriginalDamage() { return __v.OriginalDamage; }
	public global::System.Boolean get_IsACoin() { return __v.IsACoin; }
	public global::System.Boolean get_IsAir() { return __v.IsAir; }
	public global::System.Boolean CanHavePrefixes() { return __v.CanHavePrefixes(); }
	public global::System.Boolean Prefix(global::System.Int32 prefixWeWant) { return __v.Prefix(prefixWeWant); }
	public void DefaultToQuestFish() { __v.DefaultToQuestFish(); }
	public void DefaultToSolution(global::System.Int32 projectileId) { __v.DefaultToSolution(projectileId); }
	public void DefaultToVanitypet(global::System.Int32 projId, global::System.Int32 buffID) { __v.DefaultToVanitypet(projId, buffID); }
	public void DefaultToCapturedCritter(global::System.Int16 npcIdToSpawnOnUse) { __v.DefaultToCapturedCritter(npcIdToSpawnOnUse); }
	public void DefaultToPlaceableWall(global::System.UInt16 wallToPlace) { __v.DefaultToPlaceableWall(wallToPlace); }
	public void DefaultToPlaceableTile(global::System.Int32 tileIDToPlace, global::System.Int32 tileStyleToPlace) { __v.DefaultToPlaceableTile(tileIDToPlace, tileStyleToPlace); }
	public void DefaultToPlaceableTile(global::System.UInt16 tileIDToPlace, global::System.Int32 tileStyleToPlace) { __v.DefaultToPlaceableTile(tileIDToPlace, tileStyleToPlace); }
	public void MakeUsableWithChlorophyteExtractinator() { __v.MakeUsableWithChlorophyteExtractinator(); }
	public void SetShopValues(global::Terraria.Enums.ItemRarityColor rarity, global::System.Int32 coinValue) { }
	public void DefaultToMusicBox(global::System.Int32 style) { __v.DefaultToMusicBox(style); }
	public global::Microsoft.Xna.Framework.Graphics.Color GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color newColor) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Color GetColor(global::Microsoft.Xna.Framework.Graphics.Color newColor) { return default!; }
	public static global::System.Int32 buyPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return tml::Terraria.Item.buyPrice(platinum, gold, silver, copper); }
	public static global::System.Int32 sellPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return tml::Terraria.Item.sellPrice(platinum, gold, silver, copper); }
	public static global::Microsoft.Xna.Framework.Rectangle GetDrawHitbox(global::System.Int32 type, global::Terraria.Player user) { return default!; }
	public static global::System.Int32 NewItem(global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Int32 Stack, global::System.Boolean noBroadcast, global::System.Int32 pfix, global::Terraria.NewItemOwnership ownership) { return default!; }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 center, global::System.Int32 type, global::System.Int32 stack, global::System.Int32 prefix, global::Terraria.NewItemOwnership ownership, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Vector2> velocity, global::Terraria.Item.NewItemModifier modifier, global::System.Boolean noBroadcast) { return default!; }
	public void SetNameOverride(global::System.String name) { __v.SetNameOverride(name); }
	public void ClearNameOverride() { __v.ClearNameOverride(); }
	public void TurnToAir() { __v.TurnToAir(); }
	public void DefaultToFood(global::System.Int32 newwidth, global::System.Int32 newheight, global::System.Int32 foodbuff, global::System.Int32 foodbuffduration, global::System.Boolean useGulpSound, global::System.Int32 animationTime) { }
	public void DefaultToHealingPotion(global::System.Int32 newwidth, global::System.Int32 newheight, global::System.Int32 healingAmount, global::System.Int32 animationTime) { }
	private static global::System.Int32 __r348951733;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1757680649;
}
public unsafe class PrefixRules {
	public unsafe delegate void ModifyRequirements(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 prefix, ref global::BunnyLoader.Compatibility.Items.PrefixRequirementChecks checks);
	public unsafe delegate void ModifyVanillaValue(global::System.Int32 prefix, ref global::System.Single multiplier);
	public static global::System.IDisposable RegisterRequirements(global::Terraria.ModLoader.Mod owner, global::System.String name, global::BunnyLoader.Compatibility.Items.PrefixRules.ModifyRequirements handler) { return default!; }
	public static global::System.IDisposable RegisterVanillaValue(global::Terraria.ModLoader.Mod owner, global::System.String name, global::BunnyLoader.Compatibility.Items.PrefixRules.ModifyVanillaValue handler) { return default!; }
}
public unsafe struct PrefixRequirementChecks {
	public readonly global::System.Single DamageMultiplier;
	public readonly global::System.Single KnockbackMultiplier;
	public readonly global::System.Single UseTimeMultiplier;
	public readonly global::System.Single ManaMultiplier;
	public global::System.Boolean DamageChanges;
	public global::System.Boolean UseTimeChanges;
	public global::System.Boolean ManaChanges;
	public global::System.Boolean KnockbackChanges;
}
}
