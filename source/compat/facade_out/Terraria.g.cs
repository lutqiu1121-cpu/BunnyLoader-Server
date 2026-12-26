#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria {
public unsafe struct Player : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Player __v;
	private global::Terraria.Item __heldItemWrapper;
	internal tml::Terraria.Player __Tml => __v;
	public Player(tml::Terraria.Player v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct HurtModifiers {
		private readonly tml::Terraria.Player.HurtModifiers __v;
		internal tml::Terraria.Player.HurtModifiers __Tml => __v;
		public HurtModifiers(tml::Terraria.Player.HurtModifiers v) { this.__v = v; }
		public global::Terraria.ModLoader.StatModifier SourceDamage;
		public global::Terraria.ModLoader.MultipliableFloat IncomingDamageMultiplier;
		public global::Terraria.ModLoader.StatModifier FinalDamage;
		public global::Terraria.ModLoader.AddableFloat ArmorPenetration;
		public global::Terraria.ModLoader.AddableFloat ScalingArmorPenetration;
		public global::Terraria.ModLoader.StatModifier Knockback;
		public global::Terraria.ModLoader.MultipliableFloat KnockbackImmunityEffectiveness;
		public unsafe delegate void HurtInfoModifier(ref global::Terraria.Player.HurtInfo info);
		public global::Terraria.DataStructures.PlayerDeathReason get_DamageSource() { return default!; }
		public global::System.Int32 get_InitialSourceDamage() { return default!; }
		public global::System.Boolean get_PvP() { return default!; }
		public global::System.Boolean get_Dodgeable() { return default!; }
		public void SetMaxDamage(global::System.Int32 limit) { }
		public void Cancel() { }
		public void DisableSound() { }
		public void add_ModifyHurtInfo(global::Terraria.Player.HurtModifiers.HurtInfoModifier @value) { }
		public global::System.Single GetDamage(global::System.Single baseDamage, global::System.Single defense, global::System.Single defenseEffectiveness) { return default!; }
	}
	public unsafe struct HurtInfo {
		private readonly tml::Terraria.Player.HurtInfo __v;
		internal tml::Terraria.Player.HurtInfo __Tml => __v;
		public HurtInfo(tml::Terraria.Player.HurtInfo v) { this.__v = v; }
		public global::Terraria.DataStructures.PlayerDeathReason DamageSource;
		public global::System.Boolean PvP;
		public global::System.Int32 CooldownCounter;
		public global::System.Boolean Dodgeable;
		public global::System.Int32 HitDirection;
		public global::System.Single Knockback;
		public global::System.Boolean Cancelled;
		public global::System.Boolean DustDisabled;
		public global::System.Boolean SoundDisabled;
		public global::System.Int32 get_SourceDamage() { return default!; }
		public global::System.Int32 get_Damage() { return default!; }
		public void set_Damage(global::System.Int32 @value) { }
		public void NullifyDamage() { }
	}
	public unsafe struct CompositeArmData {
		private readonly tml::Terraria.Player.CompositeArmData __v;
		internal tml::Terraria.Player.CompositeArmData __Tml => __v;
		public CompositeArmData(tml::Terraria.Player.CompositeArmData v) { this.__v = v; }
		public global::System.Boolean enabled;
		public global::Terraria.Player.CompositeArmStretchAmount stretch;
		public global::System.Single rotation;
	}
	public enum CompositeArmStretchAmount : global::System.Int32 {
		Full = 0,
		None = 1,
		Quarter = 2,
		ThreeQuarters = 3,
	}
	public unsafe struct DashStartAction : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Player.DashStartAction __v;
		internal tml::Terraria.Player.DashStartAction __Tml => __v;
		public DashStartAction(tml::Terraria.Player.DashStartAction v) { this.__v = v; }
		public static readonly global::BunnyLoader.Interop.GameClass Class;
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public DashStartAction(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public global::System.Boolean get_IsNull() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct ItemSpaceStatus {
		private readonly tml::Terraria.Player.ItemSpaceStatus __v;
		internal tml::Terraria.Player.ItemSpaceStatus __Tml => __v;
		public ItemSpaceStatus(tml::Terraria.Player.ItemSpaceStatus v) { this.__v = v; }
		public global::System.Boolean CanTakeItem;
		public global::System.Boolean ItemIsGoingToVoidVault;
		public global::System.Boolean get_CanTakeItemToPersonalInventory() { return default!; }
	}
	public unsafe struct SelectedItemState {
		private readonly tml::Terraria.Player.SelectedItemState __v;
		internal tml::Terraria.Player.SelectedItemState __Tml => __v;
		public SelectedItemState(tml::Terraria.Player.SelectedItemState v) { this.__v = v; }
		public global::Terraria.Player player;
		public global::System.Int32 selected;
		public global::System.Int32 hotbar;
		public global::System.Int32 buffered;
		public global::System.Int32 overridden;
		public void OverrideSelection(global::System.Int32 item) { }
	}
	public Player(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Buff(global::System.Int32 index) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_OnHit GetSource_OnHit(global::Terraria.Entity victim, global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Death GetSource_DeathOwned(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Death(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromAI(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent GetSource_FromThisOwned(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromThis(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse GetSource_ItemUseOwned(global::Terraria.Item item, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_ItemUse(global::Terraria.Item item, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_ItemUse_WithPotentialAmmo(global::Terraria.Item item, global::System.Int32 ammoItemId, global::System.String context) { return default!; }
	public static global::System.Int32 get_MaxBuffs() { return default!; }
	public void ApplyDamageToNPC(global::Terraria.NPC npc, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 direction, global::System.Boolean crit, global::Terraria.ModLoader.DamageClass damageType, global::System.Boolean damageVariation) { }
	public global::Terraria.Item get_equippedWings() { return default!; }
	public ref global::Terraria.ModLoader.MultipliableFloat get_DefenseEffectiveness() { return ref __r1030919318; }
	public global::System.Double Hurt(global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.Int32 damage, global::System.Int32 hitDirection, global::System.Int32 cooldownCounter, global::System.Boolean dodgeable, global::System.Single armorPenetration, global::System.Single scalingArmorPenetration, global::System.Single knockback) { return default!; }
	public global::System.Double Hurt(global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.Int32 damage, global::System.Int32 hitDirection, global::System.Boolean pvp, global::System.Boolean quiet, global::System.Int32 cooldownCounter, global::System.Boolean dodgeable, global::System.Single armorPenetration, global::System.Single scalingArmorPenetration, global::System.Single knockback) { return default!; }
	public global::Terraria.Item GetItem(global::System.Int32 plr, global::Terraria.Item newItem, global::Terraria.GetItemSettings settings) { return default!; }
	public global::System.Int32 get_ItemUsesThisAnimation() { return default!; }
	public ref global::Terraria.DataStructures.ExtraJumpState GetJumpState<M0>(M0 baseInstance) where M0 : global::Terraria.ModLoader.ExtraJump { return ref __r1435452947; }
	public ref global::Terraria.DataStructures.ExtraJumpState GetJumpState(global::Terraria.ModLoader.ExtraJump.Position position) { return ref __r1091279577; }
	public ref global::Terraria.DataStructures.ExtraJumpState GetJumpState<M0>() where M0 : global::Terraria.ModLoader.ExtraJump { return ref __r357101058; }
	public ref global::System.Boolean get_blockExtraJumps() { return ref __r1272811015; }
	public global::System.Boolean AnyExtraJumpUsable() { return default!; }
	public void StopExtraJumpInProgress() { }
	public global::System.Int32 GetManaCost(global::Terraria.Item item) { return default!; }
	public global::System.Boolean CheckMana(global::Terraria.Item item, global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana) { return default!; }
	public ref global::System.Single get_slotsMinions() { return ref __r1787302409; }
	public global::System.Int32 get_ConsumedLifeCrystals() { return default!; }
	public void set_ConsumedLifeCrystals(global::System.Int32 @value) { }
	public global::System.Int32 get_ConsumedLifeFruit() { return default!; }
	public void set_ConsumedLifeFruit(global::System.Int32 @value) { }
	public global::System.Int32 get_ConsumedManaCrystals() { return default!; }
	public void set_ConsumedManaCrystals(global::System.Int32 @value) { }
	public void UseHealthMaxIncreasingItem(global::System.Int32 increase) { }
	public void UseManaMaxIncreasingItem(global::System.Int32 increase) { }
	public global::System.Boolean HasAmmo(global::Terraria.Item item) { return default!; }
	public global::System.Boolean PickAmmo(global::Terraria.Item item, out global::System.Int32 projectile, out global::System.Single speed, out global::System.Int32 damage, out global::System.Single knockback, out global::System.Int32 usedAmmoItemId, global::System.Boolean dontConsume) { projectile = default!; speed = default!; damage = default!; knockback = default!; usedAmmoItemId = default!; return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Misc GetSource_Misc(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_TileInteraction GetSource_TileInteraction(global::System.Int32 x, global::System.Int32 y, global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_DropAsItem GetSource_DropAsItem(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_OnHurt GetSource_OnHurt(global::System.Nullable<global::Terraria.Entity> attacker, global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_OnHurt GetSource_OnHurt(global::Terraria.DataStructures.PlayerDeathReason reason, global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.IEntitySource GetSource_Accessory_OnHurtOwned(global::Terraria.Item item, global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Accessory_OnHurt(global::Terraria.Item item, global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.IEntitySource GetSource_Accessory_OnHurtOwned(global::Terraria.Item item, global::Terraria.Entity attacker, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Accessory_OnHurt(global::Terraria.Item item, global::Terraria.Entity attacker, global::System.String context) { return default!; }
	public void QuickSpawnItem<M0>(M0 source, global::System.Int32 item, global::System.Int32 stack) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { }
	public void QuickSpawnItem<M0>(M0 source, global::Terraria.Item item) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { }
	public void QuickSpawnItem<M0>(M0 source, global::Terraria.Item item, global::Terraria.GetItemSettings settings) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { }
	public void QuickSpawnItem<M0>(M0 source, global::Terraria.Item item, global::System.Int32 stack) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { }
	public void QuickSpawnItem(global::Terraria.DataStructures.IEntitySource source, global::Terraria.Item item, global::System.Int32 stack) { }
	public void QuickSpawnItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::System.Int32 item, global::System.Int32 stack) { }
	public void QuickSpawnItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Terraria.Item item) { }
	public void QuickSpawnItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Terraria.Item item, global::Terraria.GetItemSettings settings) { }
	public global::System.Boolean CanAfford(global::System.Int64 price, global::System.Int32 customCurrency) { return default!; }
	public global::System.Boolean get_ItemAnimationActive() { return default!; }
	public global::System.Single get_maxRegenDelay() { return default!; }
	public global::System.Single get_inverseMeleeSpeed() { return default!; }
	public global::System.Boolean get_ZoneNormalCaverns() { return default!; }
	public global::System.Boolean get_ZoneNormalUnderground() { return default!; }
	public global::System.Boolean get_ZoneForest() { return default!; }
	public global::System.Boolean get_ZonePurity() { return default!; }
	public global::System.Boolean get_DeadOrGhost() { return default!; }
	public void set_lastDeathTime(global::System.DateTime @value) { }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse GetSource_AccessoryOwned(global::Terraria.Item item, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Accessory(global::Terraria.Item item, global::System.String context) { return default!; }
	public global::System.Int32 GetHealLife(global::Terraria.Item item, global::System.Boolean quickHeal) { return default!; }
	public global::System.String get_setBonus() { return default!; }
	public void set_setBonus(global::System.String @value) { }
	public M0 GetModPlayer<M0>() where M0 : tml::Terraria.ModLoader.ModPlayer { return __v.GetModPlayer<M0>(); }
	public global::System.Boolean TryGetModPlayer<M0>(out M0 result) where M0 : tml::Terraria.ModLoader.ModPlayer { return __v.TryGetModPlayer<M0>(out result); }
	public global::System.Boolean HasBuff(global::System.Int32 type) { return default!; }
	public global::System.Boolean InModBiome(global::Terraria.ModLoader.ModBiome biome) { return default!; }
	public global::System.Boolean InModBiome<M0>() where M0 : tml::Terraria.ModLoader.ModBiome { return default!; }
	public ref global::Terraria.ModLoader.StatModifier GetDamage<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return ref __r1218858665; }
	public ref global::Terraria.ModLoader.StatModifier GetDamage(global::Terraria.ModLoader.DamageClass damageClass) { return ref __r861175257; }
	public ref global::Terraria.ModLoader.StatModifier get_specialistDamage() { return ref __r1113017333; }
	public ref global::System.Single GetCritChance<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return ref __r716724357; }
	public ref global::System.Single GetCritChance(global::Terraria.ModLoader.DamageClass damageClass) { return ref __r1686774082; }
	public ref global::System.Single GetAttackSpeed<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return ref __r1021226892; }
	public ref global::System.Single GetAttackSpeed(global::Terraria.ModLoader.DamageClass damageClass) { return ref __r1740760280; }
	public ref global::System.Single GetArmorPenetration<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return ref __r509199369; }
	public ref global::Terraria.ModLoader.StatModifier GetKnockback<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return ref __r1589680864; }
	public global::Terraria.ModLoader.StatModifier GetTotalDamage<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return default!; }
	public global::Terraria.ModLoader.StatModifier GetTotalDamage(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public global::System.Single GetTotalCritChance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public global::System.Single GetTotalAttackSpeed<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return default!; }
	public global::System.Single GetTotalAttackSpeed(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public global::System.Single GetTotalArmorPenetration(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public global::Terraria.ModLoader.StatModifier GetTotalKnockback<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return default!; }
	public global::Terraria.ModLoader.StatModifier GetTotalKnockback(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public global::System.Single GetWeaponAttackSpeed(global::Terraria.Item sItem) { return default!; }
	public void ManageSpecialBiomeVisuals(global::System.String biomeName, global::System.Boolean inZone, global::Microsoft.Xna.Framework.Vector2 activationSource) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Terraria.Player a, global::Terraria.Player b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Player a, global::Terraria.Player b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Player v) { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public ref global::System.Boolean get_active() { return ref __r700013618; }
	public ref global::System.Boolean get_GoingDownWithGrapple() { return ref __r1183461490; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_builderAccStatus() { return ref __r1648592357; }
	public ref global::System.Int64 get_lostCoins() { return ref __r1702789280; }
	public void set_lostCoinString(global::System.String @value) { }
	public global::System.String get_name() { return default!; }
	public ref global::System.Int32 get_taxMoney() { return ref __r818987066; }
	public ref global::System.Single get_basiliskCharge() { return ref __r415979643; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_lastDeathPostion() { return ref __r1460384469; }
	public ref global::System.Boolean get_showLastDeath() { return ref __r862619984; }
	public ref global::System.Boolean get_usedAegisCrystal() { return ref __r246621108; }
	public ref global::System.Boolean get_usedAegisFruit() { return ref __r654585435; }
	public ref global::System.Boolean get_usedArcaneCrystal() { return ref __r1448608625; }
	public ref global::System.Boolean get_usedGalaxyPearl() { return ref __r593422095; }
	public ref global::System.Boolean get_usedGummyWorm() { return ref __r1580603792; }
	public ref global::System.Boolean get_usedAmbrosia() { return ref __r1602539655; }
	public ref global::System.Boolean get_extraAccessory() { return ref __r1751171776; }
	public ref global::System.Int32 get_tankPet() { return ref __r1979545306; }
	public ref global::System.Boolean get_yoyoGlove() { return ref __r28168447; }
	public ref global::System.Int32 get_beetleOrbs() { return ref __r524666112; }
	public ref global::System.Boolean get_beetleDefense() { return ref __r1112000413; }
	public ref global::System.Int32 get_solarShields() { return ref __r1363536819; }
	public ref global::System.Int32 get_nebulaLevelLife() { return ref __r422167832; }
	public ref global::System.Boolean get_manaMagnet() { return ref __r1218182126; }
	public ref global::System.Boolean get_lifeMagnet() { return ref __r1539592289; }
	public ref global::System.Boolean get_chiselSpeed() { return ref __r1862272023; }
	public ref global::System.Boolean get_inferno() { return ref __r1703152059; }
	public ref global::System.Boolean get_outOfRange() { return ref __r7622914; }
	public ref global::System.Single get_lifeSteal() { return ref __r78535094; }
	public ref global::System.Single get_ghostDmg() { return ref __r148522230; }
	public ref global::System.Boolean get_chilled() { return ref __r777746339; }
	public ref global::System.Boolean get_frozen() { return ref __r20676691; }
	public ref global::System.Boolean get_stoned() { return ref __r140326316; }
	public ref global::System.Boolean get_ichor() { return ref __r1746843134; }
	public ref global::System.Boolean get_webbed() { return ref __r1197214032; }
	public ref global::System.Boolean get_tipsy() { return ref __r774930146; }
	public ref global::System.Boolean get_noBuilding() { return ref __r1868388366; }
	public ref global::System.Int32 get_ropeCount() { return ref __r617614139; }
	public ref global::System.Int32 get_manaRegenBonus() { return ref __r1043557759; }
	public ref global::System.Single get_manaRegenDelayBonus() { return ref __r1128976877; }
	public ref global::System.Int32 get_dashType() { return ref __r364262666; }
	public ref global::System.Int32 get_dash() { return ref __r179610608; }
	public ref global::System.Int32 get_dashTime() { return ref __r570187890; }
	public ref global::System.Int32 get_timeSinceLastDashStarted() { return ref __r1774754030; }
	public ref global::System.Int32 get_dashDelay() { return ref __r1150235307; }
	public ref global::System.Int32 get_eocDash() { return ref __r41928853; }
	public ref global::System.Int32 get_eocHit() { return ref __r1164443628; }
	public ref global::System.Single get_accRunSpeed() { return ref __r934261654; }
	public ref global::System.Boolean get_cordage() { return ref __r2079994556; }
	public ref global::System.Byte get_meleeEnchant() { return ref __r563984352; }
	public ref global::System.Boolean get_pulley() { return ref __r981304579; }
	public ref global::System.Boolean get_blackBelt() { return ref __r316782571; }
	public ref global::System.Boolean get_sliding() { return ref __r1438744817; }
	public ref global::System.Int32 get_slideDir() { return ref __r1886742771; }
	public ref global::System.Boolean get_iceSkate() { return ref __r184182119; }
	public ref global::System.Boolean get_carpet() { return ref __r2109625279; }
	public ref global::System.Int32 get_spikedBoots() { return ref __r1635131863; }
	public ref global::System.Boolean get_canCarpet() { return ref __r1022263688; }
	public ref global::System.Int32 get_carpetTime() { return ref __r443264781; }
	public ref global::System.Int32 get_miscCounter() { return ref __r1376715648; }
	public ref global::System.Boolean get_sandStorm() { return ref __r1364965881; }
	public ref global::System.Boolean get_slippy() { return ref __r1818357607; }
	public ref global::System.Boolean get_slippy2() { return ref __r1342012221; }
	public ref global::System.Boolean get_flapSound() { return ref __r1776448471; }
	public ref global::System.Boolean get_iceBarrier() { return ref __r2080048002; }
	public ref global::System.Boolean get_dangerSense() { return ref __r797320830; }
	public ref global::System.Single get_endurance() { return ref __r452512964; }
	public ref global::System.Single get_whipRangeMultiplier() { return ref __r728318031; }
	public ref global::System.Boolean get_loveStruck() { return ref __r778392446; }
	public ref global::System.Boolean get_resistCold() { return ref __r540545606; }
	public ref global::System.Boolean get_electrified() { return ref __r2135573113; }
	public ref global::System.Boolean get_panic() { return ref __r1728922006; }
	public ref global::Terraria.Item get_brainOfConfusionItem() { return ref __r112739209; }
	public ref global::System.Boolean get_shadowDodge() { return ref __r617479202; }
	public ref global::System.Boolean get_palladiumRegen() { return ref __r1417567890; }
	public ref global::System.Int32 get_shadowDodgeTimer() { return ref __r422453894; }
	public ref global::System.Int32 get_fishingSkill() { return ref __r1189264050; }
	public ref global::System.Boolean get_sonarPotion() { return ref __r1079829189; }
	public ref global::System.Boolean get_accFishingLine() { return ref __r861695026; }
	public ref global::System.Boolean get_accFishingBobber() { return ref __r911447293; }
	public ref global::System.Boolean get_accTackleBox() { return ref __r801321545; }
	public ref global::System.Boolean get_accLavaFishing() { return ref __r1526922329; }
	public ref global::System.Int32 get_maxMinions() { return ref __r796353097; }
	public ref global::System.Boolean get_raven() { return ref __r1284161276; }
	public ref global::System.Boolean get_hornetMinion() { return ref __r293371036; }
	public ref global::System.Boolean get_impMinion() { return ref __r306752960; }
	public ref global::System.Boolean get_spiderMinion() { return ref __r1183757953; }
	public ref global::System.Single get_wingTime() { return ref __r951235704; }
	public ref global::System.Int32 get_wings() { return ref __r1069299570; }
	public ref global::System.Int32 get_wingsLogic() { return ref __r224997013; }
	public ref global::System.Int32 get_wingTimeMax() { return ref __r422864187; }
	public ref global::System.Int32 get_wingFrame() { return ref __r1383202103; }
	public ref global::System.Int32 get_wingFrameCounter() { return ref __r43344893; }
	public ref global::System.Boolean get_ghost() { return ref __r533486889; }
	public ref global::Terraria.BitsByte get_zone2() { return ref __r1904625860; }
	public ref global::Terraria.BitsByte get_zone3() { return ref __r424458511; }
	public ref global::System.Boolean get_crystalLeaf() { return ref __r1549479912; }
	public ref global::Terraria.DataStructures.PortableStoolUsage get_portableStoolInfo() { return ref __r1408896422; }
	public ref global::System.Boolean get_dontHurtCritters() { return ref __r775304295; }
	public ref global::System.Boolean get_hasPaladinShield() { return ref __r381794461; }
	public ref global::System.Int32 get_townNPCs() { return ref __r1663698187; }
	public ref global::System.Boolean get_immune() { return ref __r109702812; }
	public ref global::System.Boolean get_immuneNoBlink() { return ref __r121412007; }
	public ref global::System.Int32 get_immuneTime() { return ref __r1779929395; }
	public ref global::System.Int32 get_immuneAlpha() { return ref __r1444787300; }
	public ref global::System.Int32 get_team() { return ref __r9160341; }
	public ref global::System.Int32 get_sign() { return ref __r584065199; }
	public ref global::System.Boolean get_editedChestName() { return ref __r1114599153; }
	public ref global::System.Int32 get_reuseDelay() { return ref __r794316140; }
	public ref global::System.Int32 get_aggro() { return ref __r71841914; }
	public ref global::System.Single get_nearbyActiveNPCs() { return ref __r1411791118; }
	public ref global::System.Boolean get_mouseInterface() { return ref __r815826624; }
	public ref global::System.Boolean get_lastMouseInterface() { return ref __r911002265; }
	public ref global::System.Int32 get_noThrow() { return ref __r416752407; }
	public ref global::Terraria.Player.SelectedItemState get_selectedItemState() { return ref __r1898682543; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_armor() { return ref __r257431797; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_dye() { return ref __r92198008; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_miscEquips() { return ref __r1733683921; }
	public ref global::Terraria.Item get_trashItem() { return ref __r1591818484; }
	public ref global::System.Single get_itemRotation() { return ref __r630433116; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_itemLocation() { return ref __r1342702947; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_buffType() { return ref __r1345399279; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_buffTime() { return ref __r582313428; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_buffImmune() { return ref __r1340125935; }
	public ref global::System.Int32 get_heldProj() { return ref __r606429240; }
	public ref global::System.Int32 get_breathMax() { return ref __r1555924093; }
	public ref global::System.Int32 get_breath() { return ref __r7434873; }
	public ref global::System.Int32 get_lavaMax() { return ref __r78950778; }
	public ref global::System.Int32 get_lavaTime() { return ref __r903438523; }
	public ref global::System.Boolean get_ignoreWater() { return ref __r501815572; }
	public ref global::System.Boolean get_armorEffectDrawShadow() { return ref __r1470741549; }
	public ref global::System.Boolean get_armorEffectDrawShadowSubtle() { return ref __r1751087852; }
	public ref global::System.Boolean get_armorEffectDrawOutlines() { return ref __r1716494487; }
	public ref global::System.Boolean get_armorEffectDrawShadowLokis() { return ref __r1127389870; }
	public ref global::System.Boolean get_armorEffectDrawOutlinesForbidden() { return ref __r764526592; }
	public ref global::System.Boolean get_socialShadowRocketBoots() { return ref __r1496347070; }
	public ref global::System.Boolean get_shroomiteStealth() { return ref __r238751794; }
	public ref global::System.Single get_stealth() { return ref __r1718274846; }
	public ref global::System.Boolean get_isDisplayDollOrInanimate() { return ref __r1306592464; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_inventory() { return ref __r1284197579; }
	public ref global::Terraria.InventoryStorage get_bank() { return ref __r728295796; }
	public ref global::Terraria.InventoryStorage get_bank2() { return ref __r120148833; }
	public ref global::Terraria.InventoryStorage get_bank3() { return ref __r412746636; }
	public ref global::Terraria.InventoryStorage get_bank4() { return ref __r704591643; }
	public ref global::System.Single get_headRotation() { return ref __r161060174; }
	public ref global::System.Single get_bodyRotation() { return ref __r2024818648; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_headPosition() { return ref __r2014050685; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_bodyPosition() { return ref __r1949888125; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_legPosition() { return ref __r1339427162; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_headVelocity() { return ref __r1950428536; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_bodyVelocity() { return ref __r165208831; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_legVelocity() { return ref __r732511903; }
	public ref global::System.Single get_fullRotation() { return ref __r1588634406; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_fullRotationOrigin() { return ref __r1896613244; }
	public ref global::System.Single get_gfxOffY() { return ref __r1168245998; }
	public ref global::System.Boolean get_dead() { return ref __r1594889051; }
	public ref global::System.Int32 get_respawnTimer() { return ref __r1410041724; }
	public ref global::System.Int32 get_potionDelay() { return ref __r1429806019; }
	public ref global::System.Byte get_difficulty() { return ref __r1411438037; }
	public ref global::Terraria.HitTile get_hitTile() { return ref __r484349559; }
	public ref global::System.Int32 get_jump() { return ref __r1584044154; }
	public ref global::System.Int32 get_head() { return ref __r1639162508; }
	public ref global::System.Int32 get_body() { return ref __r546292161; }
	public ref global::System.Int32 get_legs() { return ref __r1052019418; }
	public ref global::System.SByte get_handon() { return ref __r799367593; }
	public ref global::System.SByte get_handoff() { return ref __r1384034598; }
	public ref global::System.SByte get_back() { return ref __r897168961; }
	public ref global::System.SByte get_front() { return ref __r1533354151; }
	public ref global::System.SByte get_shoe() { return ref __r1482413447; }
	public ref global::System.SByte get_waist() { return ref __r1756808579; }
	public ref global::System.SByte get_shield() { return ref __r1568945837; }
	public ref global::System.SByte get_neck() { return ref __r588589315; }
	public ref global::System.SByte get_face() { return ref __r322645803; }
	public ref global::System.SByte get_balloon() { return ref __r1776748673; }
	public ref global::System.SByte get_beard() { return ref __r992530669; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_bodyFrame() { return ref __r1562323679; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_legFrame() { return ref __r1465779039; }
	public ref global::System.Boolean get_controlLeft() { return ref __r534170209; }
	public ref global::System.Boolean get_controlRight() { return ref __r1868196755; }
	public ref global::System.Boolean get_controlUp() { return ref __r1484146746; }
	public ref global::System.Boolean get_controlDown() { return ref __r1418923916; }
	public ref global::System.Boolean get_controlJump() { return ref __r1931945991; }
	public ref global::System.Boolean get_controlUseItem() { return ref __r1108335926; }
	public ref global::System.Boolean get_controlUseTile() { return ref __r1903255160; }
	public ref global::System.Boolean get_controlThrow() { return ref __r1184824950; }
	public ref global::System.Boolean get_controlHook() { return ref __r40943964; }
	public ref global::System.Boolean get_releaseJump() { return ref __r1504789263; }
	public ref global::System.Boolean get_releaseUp() { return ref __r74004104; }
	public ref global::System.Boolean get_releaseUseItem() { return ref __r852907628; }
	public ref global::System.Boolean get_releaseInventory() { return ref __r1585685029; }
	public ref global::System.Boolean get_releaseHook() { return ref __r159110983; }
	public ref global::System.Boolean get_controlQuickHeal() { return ref __r1898856846; }
	public ref global::System.Boolean get_tileInteractionHappened() { return ref __r808221701; }
	public ref global::System.Int32 get_altFunctionUse() { return ref __r460320335; }
	public ref global::System.Boolean get_cursorItemIconEnabled() { return ref __r365513599; }
	public ref global::System.Boolean get_cursorItemIconReversed() { return ref __r419730735; }
	public ref global::System.Int32 get_cursorItemIconID() { return ref __r1377414696; }
	public global::System.String get_cursorItemIconText() { return default!; }
	public void set_cursorItemIconText(global::System.String @value) { }
	public ref global::System.Single get_manaCost() { return ref __r1131319024; }
	public ref global::System.Boolean get_fireWalk() { return ref __r1054564489; }
	public ref global::System.Boolean get_channel() { return ref __r1612962537; }
	public ref global::System.Boolean get_creativeGodMode() { return ref __r1205597695; }
	public ref global::Terraria.Player.CompositeArmData get_compositeFrontArm() { return ref __r298243995; }
	public ref global::Terraria.Player.CompositeArmData get_compositeBackArm() { return ref __r265261883; }
	public ref global::System.Int32 get_statDefense() { return ref __r461238132; }
	public ref global::System.Int32 get_statLifeMax() { return ref __r1383349615; }
	public ref global::System.Int32 get_statLifeMax2() { return ref __r703006953; }
	public ref global::System.Int32 get_statLife() { return ref __r2145136203; }
	public ref global::System.Int32 get_statMana() { return ref __r1491713954; }
	public ref global::System.Int32 get_statManaMax2() { return ref __r1069475318; }
	public ref global::System.Int32 get_lifeRegen() { return ref __r2122420348; }
	public ref global::System.Int32 get_lifeRegenCount() { return ref __r2023847679; }
	public ref global::System.Single get_lifeRegenTime() { return ref __r30742506; }
	public ref global::System.Int32 get_manaRegen() { return ref __r948286075; }
	public ref global::System.Int32 get_manaRegenCount() { return ref __r857329886; }
	public ref global::System.Single get_manaRegenDelay() { return ref __r1851644383; }
	public ref global::System.Boolean get_manaRegenBuff() { return ref __r566413743; }
	public ref global::System.Boolean get_noKnockback() { return ref __r152751997; }
	public ref global::System.Boolean get_spaceGun() { return ref __r1938314886; }
	public ref global::System.Single get_gravDir() { return ref __r429557506; }
	public ref global::System.Boolean get_chloroAmmoCost80() { return ref __r220034225; }
	public ref global::System.Boolean get_huntressAmmoCost90() { return ref __r1440989331; }
	public ref global::System.Boolean get_ammoCost80() { return ref __r1688946425; }
	public ref global::System.Boolean get_ammoCost75() { return ref __r1781650040; }
	public ref global::System.Boolean get_magicQuiver() { return ref __r395439816; }
	public ref global::System.Boolean get_lavaRose() { return ref __r1933695624; }
	public ref global::System.Boolean get_hasMoltenQuiver() { return ref __r827631746; }
	public ref global::System.Int32 get_phantasmTime() { return ref __r185894911; }
	public ref global::System.Boolean get_ammoBox() { return ref __r1631807271; }
	public ref global::System.Boolean get_ammoPotion() { return ref __r1266998689; }
	public ref global::System.Boolean get_chaosState() { return ref __r2047647955; }
	public ref global::System.Boolean get_strongBees() { return ref __r297799925; }
	public ref global::System.Boolean get_shinyStone() { return ref __r883152407; }
	public ref global::System.Boolean get_empressBrooch() { return ref __r85128435; }
	public ref global::System.Boolean get_volatileGelatin() { return ref __r753418650; }
	public ref global::System.Int32 get_volatileGelatinCounter() { return ref __r1585404027; }
	public ref global::System.Int32 get_yoraiz0rEye() { return ref __r1459519736; }
	public ref global::System.Boolean get_hasRainbowCursor() { return ref __r652333088; }
	public ref global::System.Boolean get_shimmerMonolithShader() { return ref __r1163058496; }
	public ref global::System.Boolean get_ateArtisanBread() { return ref __r1661110357; }
	public ref global::System.Boolean get_wellFed() { return ref __r1388799208; }
	public ref global::System.Boolean get_arcticDivingGear() { return ref __r174309336; }
	public ref global::Terraria.Mount get_mount() { return ref __r514432556; }
	public ref global::System.Boolean get_blackCat() { return ref __r799214529; }
	public ref global::System.Boolean get_scope() { return ref __r642989841; }
	public ref global::System.Boolean get_poisoned() { return ref __r1000502781; }
	public ref global::System.Boolean get_venom() { return ref __r649884095; }
	public ref global::System.Boolean get_blind() { return ref __r1187116349; }
	public ref global::System.Boolean get_blackout() { return ref __r886378841; }
	public ref global::System.Boolean get_headcovered() { return ref __r1533439606; }
	public ref global::System.Boolean get_onFrostBurn() { return ref __r841789241; }
	public ref global::System.Boolean get_burned() { return ref __r2070853408; }
	public ref global::System.Boolean get_suffocating() { return ref __r2000911544; }
	public ref global::System.Boolean get_dripping() { return ref __r713214535; }
	public ref global::System.Boolean get_onFire() { return ref __r919067847; }
	public ref global::System.Boolean get_onFire2() { return ref __r566724529; }
	public ref global::System.Boolean get_noItems() { return ref __r1848323592; }
	public ref global::System.Boolean get_cursed() { return ref __r484684801; }
	public ref global::System.Boolean get_wereWolf() { return ref __r780524377; }
	public ref global::System.Boolean get_rulerGrid() { return ref __r664632958; }
	public ref global::System.Boolean get_bleed() { return ref __r1278562338; }
	public ref global::System.Boolean get_confused() { return ref __r806090866; }
	public ref global::System.Boolean get_accMerman() { return ref __r661270700; }
	public ref global::System.Boolean get_merman() { return ref __r101427093; }
	public ref global::System.Boolean get_trident() { return ref __r2090436138; }
	public ref global::System.Boolean get_brokenArmor() { return ref __r674086407; }
	public ref global::System.Boolean get_silence() { return ref __r1095386646; }
	public ref global::System.Boolean get_slow() { return ref __r974278578; }
	public ref global::System.Boolean get_gross() { return ref __r72073424; }
	public ref global::System.Boolean get_tongued() { return ref __r1715279411; }
	public ref global::System.Boolean get_kbGlove() { return ref __r558711545; }
	public ref global::System.Boolean get_autoReuseGlove() { return ref __r1112274173; }
	public ref global::System.Boolean get_meleeScaleGlove() { return ref __r1354719961; }
	public ref global::System.Boolean get_longInvince() { return ref __r872512971; }
	public ref global::System.Boolean get_pStone() { return ref __r887695260; }
	public ref global::System.Boolean get_manaFlower() { return ref __r712891781; }
	public ref global::System.Boolean get_moonLeech() { return ref __r191355104; }
	public ref global::System.Boolean get_vortexDebuff() { return ref __r1360832621; }
	public ref global::System.Boolean get_JustDroppedAnItem() { return ref __r1991383027; }
	public ref global::System.Single get_arrowDamage() { return ref __r1064479264; }
	public ref global::System.Single get_bulletDamage() { return ref __r1181569359; }
	public ref global::System.Single get_minionKB() { return ref __r406208985; }
	public ref global::System.Single get_meleeSpeed() { return ref __r1094602855; }
	public ref global::System.Single get_moveSpeed() { return ref __r2005207504; }
	public ref global::System.Single get_pickSpeed() { return ref __r905969171; }
	public ref global::System.Single get_wallSpeed() { return ref __r72452825; }
	public ref global::System.Single get_tileSpeed() { return ref __r684998508; }
	public ref global::System.Int32 get_SpawnX() { return ref __r70042036; }
	public ref global::System.Int32 get_SpawnY() { return ref __r1696090949; }
	public ref global::System.Single get_gravity() { return ref __r653629314; }
	public ref global::System.Single get_maxFallSpeed() { return ref __r103499607; }
	public ref global::System.Single get_maxRunSpeed() { return ref __r2140411265; }
	public ref global::System.Single get_runAcceleration() { return ref __r1349940348; }
	public ref global::System.Single get_runSlowdown() { return ref __r1312748712; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_adjTile() { return ref __r71759260; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_hairColor() { return ref __r1215048098; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_skinColor() { return ref __r1781881005; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_eyeColor() { return ref __r363488755; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_shirtColor() { return ref __r390317690; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_underShirtColor() { return ref __r1991084210; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_pantsColor() { return ref __r670186969; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_shoeColor() { return ref __r1877202750; }
	public ref global::System.Int32 get_hair() { return ref __r1535396548; }
	public ref global::System.Boolean get_hostile() { return ref __r964162990; }
	public ref global::System.Byte get_accCritterGuideNumber() { return ref __r1174026512; }
	public void set_displayedFishingInfo(global::System.String @value) { }
	public ref global::System.Boolean get_discountAvailable() { return ref __r2147298182; }
	public ref global::System.Boolean get_accDivingHelm() { return ref __r1834733183; }
	public ref global::System.Boolean get_accFlipper() { return ref __r4379829; }
	public ref global::System.Boolean get_autoJump() { return ref __r186559808; }
	public ref global::System.Boolean get_justJumped() { return ref __r779150920; }
	public ref global::System.Single get_jumpSpeedBoost() { return ref __r706817405; }
	public ref global::System.Int32 get_extraFall() { return ref __r821341793; }
	public ref global::System.Int32 get_blockRange() { return ref __r1919511618; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_grappling() { return ref __r1376642278; }
	public ref global::System.Int32 get_grapCount() { return ref __r1448407399; }
	public ref global::System.Int32 get_rocketTime() { return ref __r2117331841; }
	public ref global::System.Int32 get_rocketDelay2() { return ref __r1159847615; }
	public ref global::System.Int32 get_rocketBoots() { return ref __r475688753; }
	public ref global::System.Int32 get_vanityRocketBoots() { return ref __r244467727; }
	public ref global::System.Boolean get_jumpBoost() { return ref __r718032928; }
	public ref global::System.Boolean get_noFallDmg() { return ref __r601127220; }
	public ref global::System.Boolean get_killGuide() { return ref __r732577096; }
	public ref global::System.Boolean get_killClothier() { return ref __r855699410; }
	public ref global::System.Boolean get_lavaImmune() { return ref __r743918024; }
	public ref global::System.Boolean get_gills() { return ref __r77904826; }
	public ref global::System.Boolean get_slowFall() { return ref __r41828082; }
	public ref global::System.Boolean get_findTreasure() { return ref __r739741546; }
	public ref global::System.Boolean get_invis() { return ref __r128036152; }
	public ref global::System.Boolean get_detectCreature() { return ref __r1864441840; }
	public ref global::System.Boolean get_nightVision() { return ref __r1746495649; }
	public ref global::System.Single get_thorns() { return ref __r151809200; }
	public ref global::System.Boolean get_setVortex() { return ref __r835557931; }
	public ref global::System.Boolean get_setForbidden() { return ref __r285593615; }
	public ref global::System.Boolean get_setForbiddenCooldownLocked() { return ref __r30404698; }
	public ref global::System.Int32 get_maxTurrets() { return ref __r1943518704; }
	public ref global::System.Boolean get_vortexStealthActive() { return ref __r174486853; }
	public ref global::System.Boolean get_waterWalk() { return ref __r1681020594; }
	public ref global::System.Int32 get_forcedGravity() { return ref __r609858367; }
	public ref global::System.Boolean get_gravControl() { return ref __r1062247553; }
	public ref global::System.Boolean get_gravControl2() { return ref __r1124432406; }
	public ref global::Terraria.DataStructures.TrackedProjectileReference get_piggyBankProjTracker() { return ref __r620798797; }
	public ref global::Terraria.DataStructures.TrackedProjectileReference get_voidLensChest() { return ref __r407361691; }
	public ref global::System.Int32 get_chest() { return ref __r194060635; }
	public ref global::System.Int32 get_chestX() { return ref __r1898186404; }
	public ref global::System.Int32 get_chestY() { return ref __r1631441468; }
	public ref global::System.Int32 get_talkNPC() { return ref __r1385381951; }
	public ref global::System.Int32 get_fallStart() { return ref __r860450367; }
	public ref global::Terraria.GameContent.PlayerSittingHelper get_sitting() { return ref __r1230506027; }
	public ref global::Terraria.GameContent.PlayerSleepingHelper get_sleeping() { return ref __r821038690; }
	public ref global::Terraria.GameContent.PlayerEyeHelper get_eyeHelper() { return ref __r769265635; }
	public ref global::Terraria.ShoppingSettings get_currentShoppingSettings() { return ref __r1522176024; }
	public ref global::System.Int32 get_cHead() { return ref __r1339331954; }
	public ref global::System.Int32 get_cBody() { return ref __r1267847095; }
	public ref global::System.Int32 get_cLegs() { return ref __r839566639; }
	public ref global::System.Int32 get_cShoe() { return ref __r685681007; }
	public ref global::System.Int32 get_cShield() { return ref __r1141273923; }
	public ref global::System.Int32 get_cNeck() { return ref __r734663394; }
	public ref global::System.Int32 get_cWings() { return ref __r40629294; }
	public ref global::System.Int32 get_cMount() { return ref __r219687879; }
	public ref global::System.Int32 get_cMinion() { return ref __r1453012087; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_ownedProjectileCounts() { return ref __r1174225586; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_npcTypeNoAggro() { return ref __r1718995574; }
	public ref global::System.Int32 get_MinionAttackTargetNPC() { return ref __r1399812327; }
	public ref global::System.Int32 get_itemAnimation() { return ref __r232206808; }
	public ref global::System.Int32 get_itemAnimationMax() { return ref __r1610590523; }
	public ref global::System.Int32 get_itemTime() { return ref __r579150101; }
	public ref global::System.Int32 get_itemTimeMax() { return ref __r1570335670; }
	public ref global::System.Boolean get_happyFunTorchTime() { return ref __r2115464246; }
	public ref global::System.Single get_luck() { return ref __r1473274545; }
	public ref global::System.Boolean get_UsingAlternativeFire() { return ref __r618732851; }
	public ref global::System.Single get_wingAccRunSpeed() { return ref __r1174338231; }
	public ref global::System.Boolean get_hasRaisableShield() { return ref __r1878984777; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_hurtCooldowns() { return ref __r942510123; }
	public ref global::System.Int32 get_whoAmI() { return ref __r2076265517; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r932016483; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r1152459164; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldPosition() { return ref __r1059679194; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldVelocity() { return ref __r1634279111; }
	public ref global::System.Int32 get_direction() { return ref __r779981699; }
	public ref global::System.Int32 get_width() { return ref __r2062489551; }
	public ref global::System.Int32 get_height() { return ref __r481142724; }
	public ref global::System.Boolean get_wet() { return ref __r1226001365; }
	public ref global::System.Boolean get_honeyWet() { return ref __r1977656492; }
	public ref global::System.Byte get_wetCount() { return ref __r1078662964; }
	public ref global::System.Boolean get_lavaWet() { return ref __r1869686115; }
	public static global::System.Int32 get_tileRangeX() { return default!; }
	public static void set_tileRangeX(global::System.Int32 @value) { tml::Terraria.Player.tileRangeX = @value; return; }
	public static global::System.Int32 get_tileRangeY() { return default!; }
	public static void set_tileRangeY(global::System.Int32 @value) { tml::Terraria.Player.tileRangeY = @value; return; }
	public static global::System.Int32 get_tileTargetX() { return default!; }
	public static global::System.Int32 get_tileTargetY() { return default!; }
	public static global::System.Int32 get_jumpHeight() { return default!; }
	public static void set_jumpHeight(global::System.Int32 @value) { tml::Terraria.Player.jumpHeight = @value; return; }
	public static global::System.Single get_jumpSpeed() { return default!; }
	public global::System.Single get_HeightOffsetVisual() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_HitboxForBestiaryNearbyCheck() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_MountedCenter() { return default!; }
	public global::System.Boolean get_CCed() { return default!; }
	public global::System.Single get_miscCounterNormalized() { return default!; }
	public global::System.Boolean get_Male() { return default!; }
	public global::System.Boolean get_ZoneDungeon() { return default!; }
	public global::System.Boolean get_ZoneCorrupt() { return default!; }
	public global::System.Boolean get_ZoneHallow() { return default!; }
	public global::System.Boolean get_ZoneMeteor() { return default!; }
	public global::System.Boolean get_ZoneJungle() { return default!; }
	public global::System.Boolean get_ZoneSnow() { return default!; }
	public global::System.Boolean get_ZoneCrimson() { return default!; }
	public global::System.Boolean get_ZoneTowerSolar() { return default!; }
	public global::System.Boolean get_ZoneTowerVortex() { return default!; }
	public global::System.Boolean get_ZoneTowerNebula() { return default!; }
	public global::System.Boolean get_ZoneTowerStardust() { return default!; }
	public global::System.Boolean get_ZoneDesert() { return default!; }
	public global::System.Boolean get_ZoneGlowshroom() { return default!; }
	public global::System.Boolean get_ZoneUndergroundDesert() { return default!; }
	public global::System.Boolean get_ZoneSkyHeight() { return default!; }
	public global::System.Boolean get_ZoneOverworldHeight() { return default!; }
	public global::System.Boolean get_ZoneDirtLayerHeight() { return default!; }
	public global::System.Boolean get_ZoneRockLayerHeight() { return default!; }
	public global::System.Boolean get_ZoneUnderworldHeight() { return default!; }
	public global::System.Boolean get_ZoneBeach() { return default!; }
	public global::System.Boolean get_ZoneRain() { return default!; }
	public global::System.Boolean get_ZoneSandstorm() { return default!; }
	public global::System.Boolean get_ZoneOldOneArmy() { return default!; }
	public global::System.Boolean get_ZoneGranite() { return default!; }
	public global::System.Boolean get_ZoneMarble() { return default!; }
	public global::System.Boolean get_ZoneLihzhardTemple() { return default!; }
	public global::System.Boolean get_ZoneGraveyard() { return default!; }
	public global::System.Int32 get_selectedItem() { return default!; }
	public ref readonly global::Terraria.Item get_HeldItem() { __heldItemWrapper = new global::Terraria.Item(__v != null ? __v.HeldItem : default!); return ref __heldItemWrapper; }
	public global::System.Boolean get_TryingToHoverUp() { return default!; }
	public global::System.Boolean get_TryingToHoverDown() { return default!; }
	public global::System.Boolean get_ShouldNotDraw() { return default!; }
	public global::System.Boolean get_PortalPhysicsEnabled() { return default!; }
	public global::System.Boolean get_HasMinionAttackTargetNPC() { return default!; }
	public global::System.Boolean get_ItemTimeIsZero() { return default!; }
	public global::System.Boolean get_ItemAnimationJustStarted() { return default!; }
	public global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Vector2> get_HandPosition() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public void set_Center(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Left() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Right() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Top() { return default!; }
	public void set_Top(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_TopLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_TopRight() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Bottom() { return default!; }
	public void set_Bottom(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomRight() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Size() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_Hitbox() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 RotatedRelativePoint(global::Microsoft.Xna.Framework.Vector2 pos, global::System.Boolean reverseRotation, global::System.Boolean addGfxOffY, global::System.Int32 pushFromOriginHack) { return default!; }
	public void SetCompositeArmFront(global::System.Boolean enabled, global::Terraria.Player.CompositeArmStretchAmount stretch, global::System.Single rotation) { }
	public void SetCompositeArmBack(global::System.Boolean enabled, global::Terraria.Player.CompositeArmStretchAmount stretch, global::System.Single rotation) { }
	public void SetTalkNPC(global::System.Int32 npcIndex) { }
	public void ApplyItemTime(global::Terraria.Item sItem) { }
	public void ApplyItemTime(global::Terraria.Item sItem, global::System.Single multiplier) { }
	public void SetDummyItemTime(global::System.Int32 frames) { }
	public void SetItemAnimation(global::System.Int32 frames) { }
	public void ApplyItemAnimation(global::Terraria.Item sItem) { }
	public void HealEffect(global::System.Int32 healAmount, global::System.Boolean broadcast) { }
	public void ManaEffect(global::System.Int32 manaAmount) { }
	public static global::System.Byte FindClosest(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height) { return default!; }
	public void dropItemCheck() { }
	public global::System.Int32 FindBuffIndex(global::System.Int32 type) { return default!; }
	public void AddBuff(global::System.Int32 type, global::System.Int32 time, global::System.Boolean fromNetPvP) { }
	public void DelBuff(global::System.Int32 b) { }
	public void ClearBuff(global::System.Int32 type) { }
	public global::System.Int32 CountBuffs() { return default!; }
	public global::Terraria.Item QuickHeal_GetItemToUse() { return default!; }
	public void QuickMana() { }
	public void ClearGrapplingBlacklist() { }
	public global::System.Boolean IsBlacklistedForGrappling(global::Microsoft.Xna.Framework.Point p) { return default!; }
	public void UpdateBlacklistedTilesForGrappling() { }
	public void QuickSpawnItem(global::Terraria.DataStructures.IEntitySource source, global::System.Int32 item, global::System.Int32 stack) { }
	public void QuickSpawnItem(global::Terraria.DataStructures.IEntitySource source, global::Terraria.Item item) { }
	public void QuickSpawnItem(global::Terraria.DataStructures.IEntitySource source, global::Terraria.Item item, global::Terraria.GetItemSettings settings) { }
	public void GetOrDropItem(global::Terraria.Item item, global::Terraria.GetItemSettings settings) { }
	public global::System.Int32 CountItem(global::System.Int32 type, global::System.Int32 stopCountingAt) { return default!; }
	public global::System.Boolean ConsumeItem(global::System.Int32 type, global::System.Boolean reverseOrder, global::System.Boolean includeVoidBag) { return default!; }
	public void UpdateDyes() { }
	public global::System.Int32 ArmorSetDye() { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetProjectileSource_Item_WithPotentialAmmo(global::Terraria.Item item, global::System.Int32 ammoItemId) { return default!; }
	public void BuffHandle_SpawnPetIfNeededAndSetTime(global::System.Int32 buffIndex, ref global::System.Boolean petBool, global::System.Int32 petProjID, global::System.Int32 buffTimeToGive) { }
	public global::System.Int32 beeType() { return default!; }
	public global::System.Int32 beeDamage(global::System.Int32 dmg) { return default!; }
	public global::System.Single beeKB(global::System.Single KB) { return default!; }
	public void UpdateSocialShadow() { }
	public global::System.Boolean IsWithinSnappngRangeToTile(global::System.Int32 x, global::System.Int32 y, global::System.Int32 distanceInPixels) { return default!; }
	public global::System.Int32 RollLuck(global::System.Int32 range) { return default!; }
	public static global::System.Single GetClosestRollLuck(global::System.Int32 x, global::System.Int32 y, global::System.Int32 range) { return tml::Terraria.Player.GetClosestRollLuck(x, y, range); }
	public void ResetEffects() { }
	public global::System.Boolean GetBannerBuffEffect(global::Terraria.NPC npc, out global::Terraria.ID.ItemID.BannerEffect effect) { effect = default!; return default!; }
	public global::System.Boolean GetBannerBuffEffect(global::System.Int32 bannerType, out global::Terraria.ID.ItemID.BannerEffect effect) { effect = default!; return default!; }
	public void GiveImmuneTimeForCollisionAttack(global::System.Int32 time) { }
	public global::System.Boolean CanNPCBeHitByPlayerOrPlayerProjectile(global::Terraria.NPC npc, global::Terraria.Projectile projectile) { return default!; }
	public void DoCommonDashHandle(out global::System.Int32 dir, out global::System.Boolean dashing, global::Terraria.Player.DashStartAction dashStartAction) { dir = default!; dashing = default!; }
	public void DoCommonDashHandle(out global::System.Int32 dir, out global::System.Boolean dashing, global::System.Action<global::System.Int32> dashStartAction) { dir = default!; dashing = default!; }
	public void DoQueenSlimeHookTeleport(global::Microsoft.Xna.Framework.Vector2 targetPosition) { }
	public void RefreshMovementAbilities(global::System.Boolean doubleJumps) { }
	public void RefreshDoubleJumps() { }
	public void FloorVisuals(global::System.Boolean Falling) { }
	public void GamepadEnableGrappleCooldown() { }
	public void UpdatePortableStoolUsage() { }
	public void ResetVisibleAccessories() { }
	public global::System.Boolean IsInTileInteractionRange(global::System.Int32 targetX, global::System.Int32 targetY, global::Terraria.DataStructures.TileReachCheckSettings settings, global::System.Int32 TB) { return default!; }
	public static global::System.Boolean IsHoveringOverABottomSideOfABed(global::System.Int32 myX, global::System.Int32 myY) { return tml::Terraria.Player.IsHoveringOverABottomSideOfABed(myX, myY); }
	public void StopVanityActions(global::System.Boolean multiplayerBroadcast) { }
	public void RemoveAllGrapplingHooks() { }
	public void Heal(global::System.Int32 amount) { }
	public global::System.Boolean BuyItem(global::System.Int64 price, global::System.Int32 customCurrency) { return default!; }
	public void AdjTiles() { }
	public void DisplayDollUpdate() { }
	public void PlayerFrame() { }
	public void Teleport(global::Microsoft.Xna.Framework.Vector2 newPos, global::System.Int32 Style, global::System.Int32 extraInfo) { }
	public void DoPotionOfReturnTeleportationAndSetTheComebackPoint() { }
	public void SetImmuneTimeForAllTypes(global::System.Int32 time) { }
	public void ShadowDodge() { }
	public void BrainOfConfusionDodge() { }
	public void NinjaDodge() { }
	public global::System.Double Hurt(global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.Int32 Damage, global::System.Int32 hitDirection, global::System.Boolean pvp, global::System.Boolean quiet, global::System.Boolean Crit, global::System.Int32 cooldownCounter, global::System.Boolean dodgeable) { return default!; }
	public void KillMeForGood() { }
	public void KillMe(global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.Double dmg, global::System.Int32 hitDirection, global::System.Boolean pvp) { }
	public void DropTombstone(global::System.Int64 coinsOwned, global::Terraria.Localization.NetworkText deathText, global::System.Int32 hitDirection) { }
	public global::System.Boolean CanPullItem(global::Terraria.WorldItem item, global::Terraria.Player.ItemSpaceStatus status) { return default!; }
	public global::Terraria.Player.ItemSpaceStatus ItemSpace(global::Terraria.WorldItem newItem) { return default!; }
	public global::Terraria.Player.ItemSpaceStatus ItemSpace(global::Terraria.Item newItem) { return default!; }
	public global::Terraria.Item GetItem(global::Terraria.Item newItem, global::Terraria.GetItemSettings settings, global::System.Boolean disableMerge) { return default!; }
	public void ChangeDir(global::System.Int32 dir) { }
	public global::Microsoft.Xna.Framework.Rectangle getRect() { return default!; }
	public void PutItemInInventoryFromItemUsage(global::System.Int32 type, global::System.Int32 theSelectedItem) { }
	public global::Terraria.DataStructures.PlayerFishingConditions GetFishingConditions() { return default!; }
	public void Fishing_GetBait(out global::System.Int32 baitPower, out global::System.Int32 baitType) { baitPower = default!; baitType = default!; }
	public global::System.Boolean CanHit(global::Terraria.Entity ent) { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle GetItemDrawFrame(global::System.Int32 type) { return default!; }
	public global::System.Single GetAdjustedItemScale(global::Terraria.Item item) { return default!; }
	public void ApplyMeleeScale(ref global::System.Single scale) { }
	public void LimitPointToPlayerReachableArea(ref global::Microsoft.Xna.Framework.Vector2 pointPosition) { }
	public global::Microsoft.Xna.Framework.Vector2 GetFarthestSpawnPositionOnLine(global::Microsoft.Xna.Framework.Vector2 startPos, global::System.Single speedX, global::System.Single speedY) { return default!; }
	public global::System.Boolean CanVisuallyHoldItem(global::Terraria.Item item) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 GetFrontHandPosition(global::Terraria.Player.CompositeArmStretchAmount stretch, global::System.Single rotation) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 GetBackHandPosition(global::Terraria.Player.CompositeArmStretchAmount stretch, global::System.Single rotation) { return default!; }
	public global::System.Boolean CheckMana(global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana) { return default!; }
	public void FindSentryRestingSpot(global::System.Int32 checkProj, out global::System.Int32 worldX, out global::System.Int32 worldY, out global::System.Int32 pushYUp) { worldX = default!; worldY = default!; pushYUp = default!; }
	public void UpdateMaxTurrets() { }
	public global::System.Single GetWeaponKnockback(global::Terraria.Item sItem, global::System.Single KnockBack) { return default!; }
	public global::System.Int32 GetWeaponDamage(global::Terraria.Item sItem) { return default!; }
	public void PickTile(global::System.Int32 x, global::System.Int32 y, global::System.Int32 pickPower, global::System.Int32 dealDamageAsIfBaseNumberIs) { }
	public void ClearMiningCacheAt(global::System.Int32 x, global::System.Int32 y, global::System.Int32 hitTileCacheType) { }
	public global::System.Boolean isNearFairy() { return default!; }
	public global::System.Int32 GetPickaxeDamage(global::System.Int32 x, global::System.Int32 y, global::System.Int32 pickPower, global::System.Int32 hitBufferIndex, global::Terraria.Tile tileTarget) { return default!; }
	public global::System.Boolean DoesPickTargetTransformOnKill(global::Terraria.HitTile hitCounter, global::System.Int32 damage, global::System.Int32 x, global::System.Int32 y, global::System.Int32 pickPower, global::System.Int32 bufferIndex, global::Terraria.Tile tileTarget) { return default!; }
	public global::System.Int64 DropCoins() { return default!; }
	public void DropItems(global::System.Boolean gemsOnly) { }
	public void CopyVisuals(global::Terraria.Player other) { }
	public static global::System.Boolean CheckSpawn(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.Player.CheckSpawn(x, y); }
	public void FindSpawn() { }
	public void RemoveSpawn() { }
	public void ChangeSpawn(global::System.Int32 x, global::System.Int32 y) { }
	public global::System.Boolean HasItem(global::System.Int32 type) { return default!; }
	public global::System.Boolean HasItemInInventoryOrOpenVoidBag(global::System.Int32 type) { return default!; }
	public global::System.Boolean HasItemInAnyInventory(global::System.Int32 type) { return default!; }
	public global::System.Int32 FindItem(global::System.Int32 type) { return default!; }
	public global::System.Int32 FindItem(global::BunnyLoader.Interop.GameObject types) { return default!; }
	public global::System.Int32 FindItem(global::BunnyLoader.Interop.GameArray<global::System.Boolean> validtypes) { return default!; }
	public global::System.Int32 FindItem(global::System.Int32 type, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> collection) { return default!; }
	public global::System.Boolean DropAnglerAccByMissing(global::BunnyLoader.Interop.GameObject itemIdsOfAccsWeWant, global::System.Single totalChance, out global::System.Boolean botheredRollingForADrop, out global::System.Int32 itemIdToDrop) { botheredRollingForADrop = default!; itemIdToDrop = default!; return default!; }
	public void CommandForbiddenStorm() { }
	public void MinionNPCTargetAim(global::System.Boolean doNotDisableIfTheTargetIsTheSame) { }
	public void MinionRestTargetAim() { }
	public global::System.Single AngleTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::System.Single DistanceSQ(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionFrom(global::Microsoft.Xna.Framework.Vector2 Source) { return default!; }
	public global::System.Boolean WithinRange(global::Microsoft.Xna.Framework.Vector2 Target, global::System.Single MaxRange) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.ModLoader.MultipliableFloat __r1030919318;
	private static global::Terraria.DataStructures.ExtraJumpState __r1435452947;
	private static global::Terraria.DataStructures.ExtraJumpState __r1091279577;
	private static global::Terraria.DataStructures.ExtraJumpState __r357101058;
	private static global::System.Boolean __r1272811015;
	private static global::System.Single __r1787302409;
	private static global::Terraria.ModLoader.StatModifier __r1218858665;
	private static global::Terraria.ModLoader.StatModifier __r861175257;
	private static global::Terraria.ModLoader.StatModifier __r1113017333;
	private static global::System.Single __r716724357;
	private static global::System.Single __r1686774082;
	private static global::System.Single __r1021226892;
	private static global::System.Single __r1740760280;
	private static global::System.Single __r509199369;
	private static global::Terraria.ModLoader.StatModifier __r1589680864;
	private static global::System.Boolean __r700013618;
	private static global::System.Boolean __r1183461490;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1648592357;
	private static global::System.Int64 __r1702789280;
	private static global::System.Int32 __r818987066;
	private static global::System.Single __r415979643;
	private static global::Microsoft.Xna.Framework.Vector2 __r1460384469;
	private static global::System.Boolean __r862619984;
	private static global::System.Boolean __r246621108;
	private static global::System.Boolean __r654585435;
	private static global::System.Boolean __r1448608625;
	private static global::System.Boolean __r593422095;
	private static global::System.Boolean __r1580603792;
	private static global::System.Boolean __r1602539655;
	private static global::System.Boolean __r1751171776;
	private static global::System.Int32 __r1979545306;
	private static global::System.Boolean __r28168447;
	private static global::System.Int32 __r524666112;
	private static global::System.Boolean __r1112000413;
	private static global::System.Int32 __r1363536819;
	private static global::System.Int32 __r422167832;
	private static global::System.Boolean __r1218182126;
	private static global::System.Boolean __r1539592289;
	private static global::System.Boolean __r1862272023;
	private static global::System.Boolean __r1703152059;
	private static global::System.Boolean __r7622914;
	private static global::System.Single __r78535094;
	private static global::System.Single __r148522230;
	private static global::System.Boolean __r777746339;
	private static global::System.Boolean __r20676691;
	private static global::System.Boolean __r140326316;
	private static global::System.Boolean __r1746843134;
	private static global::System.Boolean __r1197214032;
	private static global::System.Boolean __r774930146;
	private static global::System.Boolean __r1868388366;
	private static global::System.Int32 __r617614139;
	private static global::System.Int32 __r1043557759;
	private static global::System.Single __r1128976877;
	private static global::System.Int32 __r364262666;
	private static global::System.Int32 __r179610608;
	private static global::System.Int32 __r570187890;
	private static global::System.Int32 __r1774754030;
	private static global::System.Int32 __r1150235307;
	private static global::System.Int32 __r41928853;
	private static global::System.Int32 __r1164443628;
	private static global::System.Single __r934261654;
	private static global::System.Boolean __r2079994556;
	private static global::System.Byte __r563984352;
	private static global::System.Boolean __r981304579;
	private static global::System.Boolean __r316782571;
	private static global::System.Boolean __r1438744817;
	private static global::System.Int32 __r1886742771;
	private static global::System.Boolean __r184182119;
	private static global::System.Boolean __r2109625279;
	private static global::System.Int32 __r1635131863;
	private static global::System.Boolean __r1022263688;
	private static global::System.Int32 __r443264781;
	private static global::System.Int32 __r1376715648;
	private static global::System.Boolean __r1364965881;
	private static global::System.Boolean __r1818357607;
	private static global::System.Boolean __r1342012221;
	private static global::System.Boolean __r1776448471;
	private static global::System.Boolean __r2080048002;
	private static global::System.Boolean __r797320830;
	private static global::System.Single __r452512964;
	private static global::System.Single __r728318031;
	private static global::System.Boolean __r778392446;
	private static global::System.Boolean __r540545606;
	private static global::System.Boolean __r2135573113;
	private static global::System.Boolean __r1728922006;
	private static global::Terraria.Item __r112739209;
	private static global::System.Boolean __r617479202;
	private static global::System.Boolean __r1417567890;
	private static global::System.Int32 __r422453894;
	private static global::System.Int32 __r1189264050;
	private static global::System.Boolean __r1079829189;
	private static global::System.Boolean __r861695026;
	private static global::System.Boolean __r911447293;
	private static global::System.Boolean __r801321545;
	private static global::System.Boolean __r1526922329;
	private static global::System.Int32 __r796353097;
	private static global::System.Boolean __r1284161276;
	private static global::System.Boolean __r293371036;
	private static global::System.Boolean __r306752960;
	private static global::System.Boolean __r1183757953;
	private static global::System.Single __r951235704;
	private static global::System.Int32 __r1069299570;
	private static global::System.Int32 __r224997013;
	private static global::System.Int32 __r422864187;
	private static global::System.Int32 __r1383202103;
	private static global::System.Int32 __r43344893;
	private static global::System.Boolean __r533486889;
	private static global::Terraria.BitsByte __r1904625860;
	private static global::Terraria.BitsByte __r424458511;
	private static global::System.Boolean __r1549479912;
	private static global::Terraria.DataStructures.PortableStoolUsage __r1408896422;
	private static global::System.Boolean __r775304295;
	private static global::System.Boolean __r381794461;
	private static global::System.Int32 __r1663698187;
	private static global::System.Boolean __r109702812;
	private static global::System.Boolean __r121412007;
	private static global::System.Int32 __r1779929395;
	private static global::System.Int32 __r1444787300;
	private static global::System.Int32 __r9160341;
	private static global::System.Int32 __r584065199;
	private static global::System.Boolean __r1114599153;
	private static global::System.Int32 __r794316140;
	private static global::System.Int32 __r71841914;
	private static global::System.Single __r1411791118;
	private static global::System.Boolean __r815826624;
	private static global::System.Boolean __r911002265;
	private static global::System.Int32 __r416752407;
	private static global::Terraria.Player.SelectedItemState __r1898682543;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r257431797;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r92198008;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r1733683921;
	private static global::Terraria.Item __r1591818484;
	private static global::System.Single __r630433116;
	private static global::Microsoft.Xna.Framework.Vector2 __r1342702947;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1345399279;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r582313428;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1340125935;
	private static global::System.Int32 __r606429240;
	private static global::System.Int32 __r1555924093;
	private static global::System.Int32 __r7434873;
	private static global::System.Int32 __r78950778;
	private static global::System.Int32 __r903438523;
	private static global::System.Boolean __r501815572;
	private static global::System.Boolean __r1470741549;
	private static global::System.Boolean __r1751087852;
	private static global::System.Boolean __r1716494487;
	private static global::System.Boolean __r1127389870;
	private static global::System.Boolean __r764526592;
	private static global::System.Boolean __r1496347070;
	private static global::System.Boolean __r238751794;
	private static global::System.Single __r1718274846;
	private static global::System.Boolean __r1306592464;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r1284197579;
	private static global::Terraria.InventoryStorage __r728295796;
	private static global::Terraria.InventoryStorage __r120148833;
	private static global::Terraria.InventoryStorage __r412746636;
	private static global::Terraria.InventoryStorage __r704591643;
	private static global::System.Single __r161060174;
	private static global::System.Single __r2024818648;
	private static global::Microsoft.Xna.Framework.Vector2 __r2014050685;
	private static global::Microsoft.Xna.Framework.Vector2 __r1949888125;
	private static global::Microsoft.Xna.Framework.Vector2 __r1339427162;
	private static global::Microsoft.Xna.Framework.Vector2 __r1950428536;
	private static global::Microsoft.Xna.Framework.Vector2 __r165208831;
	private static global::Microsoft.Xna.Framework.Vector2 __r732511903;
	private static global::System.Single __r1588634406;
	private static global::Microsoft.Xna.Framework.Vector2 __r1896613244;
	private static global::System.Single __r1168245998;
	private static global::System.Boolean __r1594889051;
	private static global::System.Int32 __r1410041724;
	private static global::System.Int32 __r1429806019;
	private static global::System.Byte __r1411438037;
	private static global::Terraria.HitTile __r484349559;
	private static global::System.Int32 __r1584044154;
	private static global::System.Int32 __r1639162508;
	private static global::System.Int32 __r546292161;
	private static global::System.Int32 __r1052019418;
	private static global::System.SByte __r799367593;
	private static global::System.SByte __r1384034598;
	private static global::System.SByte __r897168961;
	private static global::System.SByte __r1533354151;
	private static global::System.SByte __r1482413447;
	private static global::System.SByte __r1756808579;
	private static global::System.SByte __r1568945837;
	private static global::System.SByte __r588589315;
	private static global::System.SByte __r322645803;
	private static global::System.SByte __r1776748673;
	private static global::System.SByte __r992530669;
	private static global::Microsoft.Xna.Framework.Rectangle __r1562323679;
	private static global::Microsoft.Xna.Framework.Rectangle __r1465779039;
	private static global::System.Boolean __r534170209;
	private static global::System.Boolean __r1868196755;
	private static global::System.Boolean __r1484146746;
	private static global::System.Boolean __r1418923916;
	private static global::System.Boolean __r1931945991;
	private static global::System.Boolean __r1108335926;
	private static global::System.Boolean __r1903255160;
	private static global::System.Boolean __r1184824950;
	private static global::System.Boolean __r40943964;
	private static global::System.Boolean __r1504789263;
	private static global::System.Boolean __r74004104;
	private static global::System.Boolean __r852907628;
	private static global::System.Boolean __r1585685029;
	private static global::System.Boolean __r159110983;
	private static global::System.Boolean __r1898856846;
	private static global::System.Boolean __r808221701;
	private static global::System.Int32 __r460320335;
	private static global::System.Boolean __r365513599;
	private static global::System.Boolean __r419730735;
	private static global::System.Int32 __r1377414696;
	private static global::System.Single __r1131319024;
	private static global::System.Boolean __r1054564489;
	private static global::System.Boolean __r1612962537;
	private static global::System.Boolean __r1205597695;
	private static global::Terraria.Player.CompositeArmData __r298243995;
	private static global::Terraria.Player.CompositeArmData __r265261883;
	private static global::System.Int32 __r461238132;
	private static global::System.Int32 __r1383349615;
	private static global::System.Int32 __r703006953;
	private static global::System.Int32 __r2145136203;
	private static global::System.Int32 __r1491713954;
	private static global::System.Int32 __r1069475318;
	private static global::System.Int32 __r2122420348;
	private static global::System.Int32 __r2023847679;
	private static global::System.Single __r30742506;
	private static global::System.Int32 __r948286075;
	private static global::System.Int32 __r857329886;
	private static global::System.Single __r1851644383;
	private static global::System.Boolean __r566413743;
	private static global::System.Boolean __r152751997;
	private static global::System.Boolean __r1938314886;
	private static global::System.Single __r429557506;
	private static global::System.Boolean __r220034225;
	private static global::System.Boolean __r1440989331;
	private static global::System.Boolean __r1688946425;
	private static global::System.Boolean __r1781650040;
	private static global::System.Boolean __r395439816;
	private static global::System.Boolean __r1933695624;
	private static global::System.Boolean __r827631746;
	private static global::System.Int32 __r185894911;
	private static global::System.Boolean __r1631807271;
	private static global::System.Boolean __r1266998689;
	private static global::System.Boolean __r2047647955;
	private static global::System.Boolean __r297799925;
	private static global::System.Boolean __r883152407;
	private static global::System.Boolean __r85128435;
	private static global::System.Boolean __r753418650;
	private static global::System.Int32 __r1585404027;
	private static global::System.Int32 __r1459519736;
	private static global::System.Boolean __r652333088;
	private static global::System.Boolean __r1163058496;
	private static global::System.Boolean __r1661110357;
	private static global::System.Boolean __r1388799208;
	private static global::System.Boolean __r174309336;
	private static global::Terraria.Mount __r514432556;
	private static global::System.Boolean __r799214529;
	private static global::System.Boolean __r642989841;
	private static global::System.Boolean __r1000502781;
	private static global::System.Boolean __r649884095;
	private static global::System.Boolean __r1187116349;
	private static global::System.Boolean __r886378841;
	private static global::System.Boolean __r1533439606;
	private static global::System.Boolean __r841789241;
	private static global::System.Boolean __r2070853408;
	private static global::System.Boolean __r2000911544;
	private static global::System.Boolean __r713214535;
	private static global::System.Boolean __r919067847;
	private static global::System.Boolean __r566724529;
	private static global::System.Boolean __r1848323592;
	private static global::System.Boolean __r484684801;
	private static global::System.Boolean __r780524377;
	private static global::System.Boolean __r664632958;
	private static global::System.Boolean __r1278562338;
	private static global::System.Boolean __r806090866;
	private static global::System.Boolean __r661270700;
	private static global::System.Boolean __r101427093;
	private static global::System.Boolean __r2090436138;
	private static global::System.Boolean __r674086407;
	private static global::System.Boolean __r1095386646;
	private static global::System.Boolean __r974278578;
	private static global::System.Boolean __r72073424;
	private static global::System.Boolean __r1715279411;
	private static global::System.Boolean __r558711545;
	private static global::System.Boolean __r1112274173;
	private static global::System.Boolean __r1354719961;
	private static global::System.Boolean __r872512971;
	private static global::System.Boolean __r887695260;
	private static global::System.Boolean __r712891781;
	private static global::System.Boolean __r191355104;
	private static global::System.Boolean __r1360832621;
	private static global::System.Boolean __r1991383027;
	private static global::System.Single __r1064479264;
	private static global::System.Single __r1181569359;
	private static global::System.Single __r406208985;
	private static global::System.Single __r1094602855;
	private static global::System.Single __r2005207504;
	private static global::System.Single __r905969171;
	private static global::System.Single __r72452825;
	private static global::System.Single __r684998508;
	private static global::System.Int32 __r70042036;
	private static global::System.Int32 __r1696090949;
	private static global::System.Single __r653629314;
	private static global::System.Single __r103499607;
	private static global::System.Single __r2140411265;
	private static global::System.Single __r1349940348;
	private static global::System.Single __r1312748712;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r71759260;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1215048098;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1781881005;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r363488755;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r390317690;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1991084210;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r670186969;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1877202750;
	private static global::System.Int32 __r1535396548;
	private static global::System.Boolean __r964162990;
	private static global::System.Byte __r1174026512;
	private static global::System.Boolean __r2147298182;
	private static global::System.Boolean __r1834733183;
	private static global::System.Boolean __r4379829;
	private static global::System.Boolean __r186559808;
	private static global::System.Boolean __r779150920;
	private static global::System.Single __r706817405;
	private static global::System.Int32 __r821341793;
	private static global::System.Int32 __r1919511618;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1376642278;
	private static global::System.Int32 __r1448407399;
	private static global::System.Int32 __r2117331841;
	private static global::System.Int32 __r1159847615;
	private static global::System.Int32 __r475688753;
	private static global::System.Int32 __r244467727;
	private static global::System.Boolean __r718032928;
	private static global::System.Boolean __r601127220;
	private static global::System.Boolean __r732577096;
	private static global::System.Boolean __r855699410;
	private static global::System.Boolean __r743918024;
	private static global::System.Boolean __r77904826;
	private static global::System.Boolean __r41828082;
	private static global::System.Boolean __r739741546;
	private static global::System.Boolean __r128036152;
	private static global::System.Boolean __r1864441840;
	private static global::System.Boolean __r1746495649;
	private static global::System.Single __r151809200;
	private static global::System.Boolean __r835557931;
	private static global::System.Boolean __r285593615;
	private static global::System.Boolean __r30404698;
	private static global::System.Int32 __r1943518704;
	private static global::System.Boolean __r174486853;
	private static global::System.Boolean __r1681020594;
	private static global::System.Int32 __r609858367;
	private static global::System.Boolean __r1062247553;
	private static global::System.Boolean __r1124432406;
	private static global::Terraria.DataStructures.TrackedProjectileReference __r620798797;
	private static global::Terraria.DataStructures.TrackedProjectileReference __r407361691;
	private static global::System.Int32 __r194060635;
	private static global::System.Int32 __r1898186404;
	private static global::System.Int32 __r1631441468;
	private static global::System.Int32 __r1385381951;
	private static global::System.Int32 __r860450367;
	private static global::Terraria.GameContent.PlayerSittingHelper __r1230506027;
	private static global::Terraria.GameContent.PlayerSleepingHelper __r821038690;
	private static global::Terraria.GameContent.PlayerEyeHelper __r769265635;
	private static global::Terraria.ShoppingSettings __r1522176024;
	private static global::System.Int32 __r1339331954;
	private static global::System.Int32 __r1267847095;
	private static global::System.Int32 __r839566639;
	private static global::System.Int32 __r685681007;
	private static global::System.Int32 __r1141273923;
	private static global::System.Int32 __r734663394;
	private static global::System.Int32 __r40629294;
	private static global::System.Int32 __r219687879;
	private static global::System.Int32 __r1453012087;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1174225586;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1718995574;
	private static global::System.Int32 __r1399812327;
	private static global::System.Int32 __r232206808;
	private static global::System.Int32 __r1610590523;
	private static global::System.Int32 __r579150101;
	private static global::System.Int32 __r1570335670;
	private static global::System.Boolean __r2115464246;
	private static global::System.Single __r1473274545;
	private static global::System.Boolean __r618732851;
	private static global::System.Single __r1174338231;
	private static global::System.Boolean __r1878984777;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r942510123;
	private static global::System.Int32 __r2076265517;
	private static global::Microsoft.Xna.Framework.Vector2 __r932016483;
	private static global::Microsoft.Xna.Framework.Vector2 __r1152459164;
	private static global::Microsoft.Xna.Framework.Vector2 __r1059679194;
	private static global::Microsoft.Xna.Framework.Vector2 __r1634279111;
	private static global::System.Int32 __r779981699;
	private static global::System.Int32 __r2062489551;
	private static global::System.Int32 __r481142724;
	private static global::System.Boolean __r1226001365;
	private static global::System.Boolean __r1977656492;
	private static global::System.Byte __r1078662964;
	private static global::System.Boolean __r1869686115;
	private static global::Terraria.Item __r1069320134;
}
public unsafe struct Main : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Main __v;
	internal tml::Terraria.Main __Tml => __v;
	public Main(tml::Terraria.Main v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class CurrentFrameFlags {
		public static ref global::System.Int32 get_ActivePlayersCount() { return ref tml::Terraria.Main.CurrentFrameFlags.ActivePlayersCount; }
		public static ref global::System.Int32 get_SleepingPlayersCount() { return ref tml::Terraria.Main.CurrentFrameFlags.SleepingPlayersCount; }
	}
	public unsafe struct MouseTextCache {
		public global::System.Boolean noOverride;
		public global::System.Boolean isValid;
		public global::BunnyLoader.Interop.GameString cursorText;
		public global::System.Int32 rare;
		public global::System.Byte diff;
		public global::System.Int32 X;
		public global::System.Int32 Y;
		public global::System.Int32 hackedScreenWidth;
		public global::System.Int32 hackedScreenHeight;
		public global::BunnyLoader.Interop.GameString buffTooltip;
	}
	public unsafe struct SceneArea {
		private readonly tml::Terraria.Main.SceneArea __v;
		internal tml::Terraria.Main.SceneArea __Tml => __v;
		public SceneArea(tml::Terraria.Main.SceneArea v) { this.__v = v; }
		public global::Microsoft.Xna.Framework.Vector2 SceneLocalScreenPositionOffset;
		public global::System.Single totalWidth;
		public global::System.Single totalHeight;
		public global::System.Int32 bgTopY;
	}
	public Main(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Int32 get_DefaultDamageVariationPercent() { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color get_MouseTextColorReal() { return default!; }
	public void MouseTextHackZoom(global::System.String text) { }
	public static global::Microsoft.Xna.Framework.Vector2 GetPlayerArmPosition(global::Terraria.Projectile projectile) { return default!; }
	public static global::System.Collections.Generic.IEnumerable<global::Terraria.WorldItem> get_ActiveItems() { return default!; }
	public static ref global::Terraria.SceneMetrics get_SceneMetrics() { return ref __r960492310; }
	public static global::System.Collections.Generic.IEnumerable<global::Terraria.Player> get_ActivePlayers() { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color get_DiscoColor() { return default!; }
	public static global::System.Boolean IsTileSpelunkable(global::System.Int32 tileX, global::System.Int32 tileY) { return tml::Terraria.Main.IsTileSpelunkable(tileX, tileY); }
	public static void NewText(global::System.Object o, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> color) { }
	public static void EntitySpriteDraw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single worthless) { }
	public static void EntitySpriteDraw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single worthless) { }
	public static global::System.Collections.Generic.IEnumerable<global::Terraria.NPC> get_ActiveNPCs() { return default!; }
	public static global::System.Collections.Generic.IEnumerable<global::Terraria.Projectile> get_ActiveProjectiles() { return default!; }
	public static ref global::System.Int32 get_CurrentDrawnEntityShader() { return ref tml::Terraria.Main.CurrentDrawnEntityShader; }
	public static ref global::Terraria.Main get_instance() { return ref __r575611091; }
	public static ref global::System.Boolean get_drunkWorld() { return ref tml::Terraria.Main.drunkWorld; }
	public static ref global::System.Boolean get_getGoodWorld() { return ref tml::Terraria.Main.getGoodWorld; }
	public static ref global::System.Boolean get_ServerSideCharacter() { return ref tml::Terraria.Main.ServerSideCharacter; }
	public static ref global::System.Single get_GlobalTimeWrappedHourly() { return ref tml::Terraria.Main.GlobalTimeWrappedHourly; }
	public static ref global::Microsoft.Xna.Framework.GameTime get_gameTimeCache() { return ref __r1572776425; }
	public static ref global::System.UInt64 get_TileFrameSeed() { return ref tml::Terraria.Main.TileFrameSeed; }
	public static ref global::System.Int32 get_musicBox2() { return ref __r1689234448; }
	public static ref global::System.Boolean get_drawToScreen() { return ref tml::Terraria.Main.drawToScreen; }
	public static ref global::System.Single get_essScale() { return ref tml::Terraria.Main.essScale; }
	public static ref global::System.Single get_cloudBGActive() { return ref tml::Terraria.Main.cloudBGActive; }
	public static ref global::System.Int32 get_hellBackStyle() { return ref tml::Terraria.Main.hellBackStyle; }
	public static ref global::System.Boolean get_gamePad() { return ref tml::Terraria.Main.gamePad; }
	public static ref global::System.Boolean get_halloween() { return ref tml::Terraria.Main.halloween; }
	public static ref global::System.Int32 get_snowDust() { return ref tml::Terraria.Main.snowDust; }
	public static ref global::System.Int32 get_dayRate() { return ref __r1571277596; }
	public static ref global::System.Int32 get_desiredWorldTilesUpdateRate() { return ref __r1942124199; }
	public static ref global::System.Int32 get_maxScreenW() { return ref tml::Terraria.Main.maxScreenW; }
	public static ref global::System.Int32 get_buffScanAreaWidth() { return ref __r1460155960; }
	public static ref global::System.Int32 get_buffScanAreaHeight() { return ref __r1113354812; }
	public static ref global::System.Single get_musicPitch() { return ref tml::Terraria.Main.musicPitch; }
	public static ref global::System.Int32 get_EquipPage() { return ref tml::Terraria.Main.EquipPage; }
	public static ref global::System.Int32 get_wofNPCIndex() { return ref tml::Terraria.Main.wofNPCIndex; }
	public static ref global::System.Int32 get_wofDrawAreaTop() { return ref tml::Terraria.Main.wofDrawAreaTop; }
	public static ref global::System.Int32 get_wofDrawAreaBottom() { return ref tml::Terraria.Main.wofDrawAreaBottom; }
	public static ref global::System.Int32 get_offScreenRange() { return ref tml::Terraria.Main.offScreenRange; }
	public static ref global::Microsoft.Xna.Framework.Input.KeyboardState get_keyState() { return ref __r355337470; }
	public static ref global::Microsoft.Xna.Framework.Input.KeyboardState get_oldKeyState() { return ref __r1308017308; }
	public static ref global::System.Boolean get_hardMode() { return ref tml::Terraria.Main.hardMode; }
	public static ref global::System.Int32 get_DiscoR() { return ref tml::Terraria.Main.DiscoR; }
	public static ref global::System.Int32 get_DiscoB() { return ref tml::Terraria.Main.DiscoB; }
	public static ref global::System.Int32 get_DiscoG() { return ref tml::Terraria.Main.DiscoG; }
	public static ref global::System.Boolean get_gamePaused() { return ref tml::Terraria.Main.gamePaused; }
	public static ref global::System.Boolean get_gameInactive() { return ref __r341789389; }
	public static ref global::System.Single get_topWorld() { return ref tml::Terraria.Main.topWorld; }
	public static ref global::System.Int32 get_maxTilesX() { return ref tml::Terraria.Main.maxTilesX; }
	public static ref global::System.Int32 get_maxTilesY() { return ref tml::Terraria.Main.maxTilesY; }
	public static ref global::System.Int32 get_maxDustToDraw() { return ref tml::Terraria.Main.maxDustToDraw; }
	public static ref global::System.Boolean get_slimeRain() { return ref tml::Terraria.Main.slimeRain; }
	public static ref global::System.Int32 get_dungeonX() { return ref tml::Terraria.Main.dungeonX; }
	public static ref global::System.Int32 get_dungeonY() { return ref tml::Terraria.Main.dungeonY; }
	public static ref global::System.Boolean get_dedServ() { return ref tml::Terraria.Main.dedServ; }
	public static ref global::System.Int32 get_newMusic() { return ref tml::Terraria.Main.newMusic; }
	public static ref global::System.Int32 get_curMusic() { return ref tml::Terraria.Main.curMusic; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_tileColor() { return ref __r1506340887; }
	public static ref global::System.Double get_worldSurface() { return ref tml::Terraria.Main.worldSurface; }
	public static ref global::System.Double get_rockLayer() { return ref tml::Terraria.Main.rockLayer; }
	public static ref global::System.Boolean get_dayTime() { return ref tml::Terraria.Main.dayTime; }
	public static ref global::System.Double get_time() { return ref tml::Terraria.Main.time; }
	public static ref global::System.Double get_timeForVisualEffects() { return ref tml::Terraria.Main.timeForVisualEffects; }
	public static ref global::System.Int32 get_moonPhase() { return ref tml::Terraria.Main.moonPhase; }
	public static ref global::System.Boolean get_bloodMoon() { return ref tml::Terraria.Main.bloodMoon; }
	public static ref global::System.Boolean get_pumpkinMoon() { return ref tml::Terraria.Main.pumpkinMoon; }
	public static ref global::System.Boolean get_snowMoon() { return ref tml::Terraria.Main.snowMoon; }
	public static ref global::System.Single get_cloudAlpha() { return ref tml::Terraria.Main.cloudAlpha; }
	public static ref global::System.Single get_maxRaining() { return ref tml::Terraria.Main.maxRaining; }
	public static ref global::System.Int32 get_rainTime() { return ref __r1185751400; }
	public static ref global::System.Boolean get_raining() { return ref tml::Terraria.Main.raining; }
	public static ref global::System.Boolean get_eclipse() { return ref tml::Terraria.Main.eclipse; }
	public static ref global::System.Int32 get_weatherCounter() { return ref tml::Terraria.Main.weatherCounter; }
	public static ref global::System.Int32 get_numClouds() { return ref tml::Terraria.Main.numClouds; }
	public static ref global::System.Int32 get_numCloudsTemp() { return ref tml::Terraria.Main.numCloudsTemp; }
	public static ref global::System.Single get_windSpeedCurrent() { return ref tml::Terraria.Main.windSpeedCurrent; }
	public static ref global::System.Single get_windSpeedTarget() { return ref tml::Terraria.Main.windSpeedTarget; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_musicFade() { return ref __r1342800325; }
	public static ref global::Terraria.TileData get_tile() { return ref __r1382273524; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Dust> get_dust() { return ref __r235574881; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Star> get_star() { return ref __r430063156; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.WorldItem> get_item() { return ref __r147102382; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_timeItemSlotCannotBeReusedFor() { return ref __r1888545552; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.NPC> __npcArray;
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.NPC> get_npc() { if (__npcArray.get_IsNull()) { var src = tml::Terraria.Main.npc; var arr = new global::Terraria.NPC[src.Length]; for (int i = 0; i < src.Length; i++) arr[i] = new global::Terraria.NPC(src[i]); __npcArray = new global::BunnyLoader.Interop.GameArray<global::Terraria.NPC>(arr); } return ref __npcArray; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Gore> get_gore() { return ref __r1061437811; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Projectile> __projectileArray;
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Projectile> get_projectile() { if (__projectileArray.get_IsNull()) { var src = tml::Terraria.Main.projectile; var arr = new global::Terraria.Projectile[src.Length]; for (int i = 0; i < src.Length; i++) arr[i] = new global::Terraria.Projectile(src[i]); __projectileArray = new global::BunnyLoader.Interop.GameArray<global::Terraria.Projectile>(arr); } return ref __projectileArray; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.CombatText> get_combatText() { return ref __r489201918; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Chest> __chestArray;
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Chest> get_chest() { if (__chestArray.get_IsNull()) { var src = tml::Terraria.Main.chest; var arr = new global::Terraria.Chest[src.Length]; for (int i = 0; i < src.Length; i++) arr[i] = new global::Terraria.Chest(src[i]); __chestArray = new global::BunnyLoader.Interop.GameArray<global::Terraria.Chest>(arr); } return ref __chestArray; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_itemFrameCounter() { return ref __r568677692; }
	public static ref global::System.Byte get_mouseTextColor() { return ref tml::Terraria.Main.mouseTextColor; }
	public static ref global::System.Boolean get_recBigList() { return ref __r480110472; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Recipe> get_recipe() { if (__r976456217.get_IsNull()) __r976456217 = new global::BunnyLoader.Interop.GameArray<global::Terraria.Recipe>(new global::Terraria.Recipe[tml::Terraria.Recipe.maxRecipes]); return ref __r976456217; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Player> __playerArray;
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Player> get_player() { if (__playerArray.get_IsNull()) { var src = tml::Terraria.Main.player; var arr = new global::Terraria.Player[src.Length]; for (int i = 0; i < src.Length; i++) arr[i] = new global::Terraria.Player(src[i]); __playerArray = new global::BunnyLoader.Interop.GameArray<global::Terraria.Player>(arr); } return ref __playerArray; }
	public static ref global::Terraria.GameContent.ItemDropRules.ItemDropDatabase get_ItemDropsDB() { return ref __r1971092614; }
	public static ref global::Terraria.GameContent.Bestiary.BestiaryUnlocksTracker get_BestiaryTracker() { return ref __r1344765594; }
	public static ref global::System.Int32 get_LogicCheckScreenWidth() { return ref __r1449051736; }
	public static ref global::System.Int32 get_LogicCheckScreenHeight() { return ref __r606810293; }
	public static ref global::Terraria.Item get_HoverItem() { return ref __r634734672; }
	public static ref global::Terraria.IO.WorldFileData get_ActiveWorldFileData() { return ref __r1718459538; }
	public static ref global::System.Int32 get_invasionType() { return ref tml::Terraria.Main.invasionType; }
	public static ref global::System.Int32 get_invasionSize() { return ref tml::Terraria.Main.invasionSize; }
	public static ref global::System.Int32 get_invasionDelay() { return ref tml::Terraria.Main.invasionDelay; }
	public static ref global::System.Single get_invasionProgressAlpha() { return ref tml::Terraria.Main.invasionProgressAlpha; }
	public static ref global::System.Boolean get_menuMultiplayer() { return ref tml::Terraria.Main.menuMultiplayer; }
	public static ref global::System.Boolean get_menuServer() { return ref tml::Terraria.Main.menuServer; }
	public static ref global::System.Int32 get_netMode() { return ref tml::Terraria.Main.netMode; }
	public static ref global::System.Boolean get_hideUI() { return ref tml::Terraria.Main.hideUI; }
	public static ref global::System.Boolean get_LocalModeServer() { return ref tml::Terraria.Main.LocalModeServer; }
	public static ref global::Terraria.Graphics.Renderers.LegacyPlayerRenderer get_PlayerRenderer() { return ref __r2145691734; }
	public static ref global::System.Boolean get__shouldUseWindyDayMusic() { return ref tml::Terraria.Main._shouldUseWindyDayMusic; }
	public static void set_hoverItemName(global::System.String @value) { tml::Terraria.Main.hoverItemName = @value; return; }
	public static ref global::System.Boolean get_mouseText() { return ref tml::Terraria.Main.mouseText; }
	public static ref global::System.Boolean get_blockMouse() { return ref tml::Terraria.Main.blockMouse; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_ColorOfTheSkies() { return ref __r1290054715; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_ColorOfSurfaceBackgroundsModified() { return ref __r541082214; }
	public static ref global::ReLogic.Content.IAssetRepository get_Assets() { return ref __r1737337810; }
	public static ref global::Terraria.Graphics.SpriteViewMatrix get_GameViewMatrix() { return ref __r293802031; }
	public static ref global::Terraria.Graphics.SpriteViewMatrix get_BackgroundViewMatrix() { return ref __r358575001; }
	public static ref global::System.Single get_GameZoomTarget() { return ref tml::Terraria.Main.GameZoomTarget; }
	public static ref global::System.Boolean get_tenthAnniversaryWorld() { return ref tml::Terraria.Main.tenthAnniversaryWorld; }
	public static ref global::System.Boolean get_remixWorld() { return ref tml::Terraria.Main.remixWorld; }
	public static ref global::System.Boolean get_noTrapsWorld() { return ref tml::Terraria.Main.noTrapsWorld; }
	public static ref global::System.Boolean get_zenithWorld() { return ref tml::Terraria.Main.zenithWorld; }
	public static ref global::BunnyLoader.Interop.UI.UserInterface get_MenuUI() { return ref __r876229491; }
	public static ref global::BunnyLoader.Interop.UI.UserInterface get_InGameUI() { return ref __r59872211; }
	public static ref global::System.Int32 get_offLimitBorderTiles() { return ref __r1906226203; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> get_OffsetsPlayerOnhand() { return ref __r998388370; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> get_OffsetsPlayerHeadgear() { return ref __r911931763; }
	public static ref global::Microsoft.Xna.Framework.Graphics.RasterizerState get_Rasterizer() { return ref __r2012041955; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_projHook() { return ref __r207177914; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_pvpBuff() { return ref __r90769052; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_persistentBuff() { return ref __r477675368; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_vanityPet() { return ref __r399671835; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_lightPet() { return ref __r1897072531; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_meleeBuff() { return ref __r2106951944; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_debuff() { return ref __r37575872; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_buffNoSave() { return ref __r1239131927; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_buffNoTimeDisplay() { return ref __r553907183; }
	public ref global::Microsoft.Xna.Framework.Graphics.RenderTarget2D get_tileTarget() { return ref __r886530484; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_OurFavoriteColor() { return ref __r1750246529; }
	public static ref global::Microsoft.Xna.Framework.GraphicsDeviceManager get_graphics() { return ref __r1385656917; }
	public static ref global::Microsoft.Xna.Framework.Graphics.SpriteBatch get_spriteBatch() { return ref __r1650327730; }
	public static ref global::Terraria.Graphics.TileBatch get_tileBatch() { return ref __r984455764; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_mcColor() { return ref __r483106983; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_hcColor() { return ref __r564777423; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_creativeModeColor() { return ref __r59372680; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_legendaryModeColor() { return ref __r1471087754; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_projFrames() { return ref __r1825330931; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_projPet() { return ref __r238313781; }
	public static global::Terraria.Utilities.UnifiedRandom get_rand() { return default!; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileLighted() { return ref __r1067799019; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileMergeDirt() { return ref __r2147199738; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileCut() { return ref __r442363274; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileAlch() { return ref __r1487368853; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_tileShine() { return ref __r1797743775; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileShine2() { return ref __r1560256018; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_wallHouse() { return ref __r818409076; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_wallDungeon() { return ref __r1918855834; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_wallLight() { return ref __r120195912; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileStone() { return ref __r1904342982; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileAxe() { return ref __r1597836847; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileHammer() { return ref __r882114719; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileWaterDeath() { return ref __r1763383905; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileLavaDeath() { return ref __r1657458206; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileTable() { return ref __r1659647208; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileBlockLight() { return ref __r644818193; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileNoSunLight() { return ref __r4960576; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileDungeon() { return ref __r1597833497; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileSpelunker() { return ref __r676702053; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileSolidTop() { return ref __r1072486096; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileSolid() { return ref __r1047888316; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int16> get_tileOreFinderPriority() { return ref __r1860550634; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Byte> get_tileLargeFrames() { return ref __r1327882977; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Byte> get_wallLargeFrames() { return ref __r2085227395; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileBrick() { return ref __r1545088674; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileMoss() { return ref __r1860526024; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileNoAttach() { return ref __r949525032; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileNoFail() { return ref __r1428851763; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileObsidianKill() { return ref __r607337209; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileFrameImportant() { return ref __r326589548; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileBlendAll() { return ref __r469786118; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileContainer() { return ref __r1667827807; }
	public static ref global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::System.Boolean>> get_tileMerge() {
		if (__tileMerge.get_IsNull()) {
			var src = tml::Terraria.Main.tileMerge;
			var rows = new global::BunnyLoader.Interop.GameArray<global::System.Boolean>[src.Length];
			for (int i = 0; i < src.Length; i++) rows[i] = new global::BunnyLoader.Interop.GameArray<global::System.Boolean>(src[i]);
			__tileMerge = new global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::System.Boolean>>(rows);
		}
		return ref __tileMerge;
	}
	private static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::System.Boolean>> __tileMerge;
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_tileSand() { return ref __r1665314707; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_npcCatchable() { return ref __r381954474; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_tileFrame() { return ref __r1021809449; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_tileFrameCounter() { return ref __r1113013355; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.DrawAnimation> get_itemAnimations() { return ref __r1198690640; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_npcFrameCount() { return ref __r960299503; }
	public ref global::BunnyLoader.Interop.GameObject get_DrawCacheNPCProjectiles() { return ref __r1990252406; }
	public ref global::BunnyLoader.Interop.GameObject get_DrawCacheNPCsBehindNonSolidTiles() { return ref __r401201970; }
	public ref global::Terraria.GameContent.Drawing.TileDrawing get_TilesRenderer() { return ref __r1358654299; }
	public static ref global::Microsoft.Xna.Framework.GameTime get__drawInterfaceGameTime() { return ref __r1460032031; }
	public ref global::System.Single get_screenOff() { return ref __r1040173121; }
	public ref global::System.Single get_scAdj() { return ref __r2020929718; }
	public ref global::Terraria.Graphics.CameraModifiers.CameraModifierStack get_CameraModifiers() { return ref __r2063851382; }
	public static global::System.Boolean get_ReversedUpDownArmorSetBonuses() { return default!; }
	public static global::Terraria.Graphics.Camera get_Camera() { return default!; }
	public static global::Terraria.GameContent.UI.BigProgressBar.BigProgressBarSystem get_BigBossProgressBar() { return default!; }
	public static global::System.Int32 get_WaveQuality() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_CurrentPan() { return default!; }
	public static global::System.Int32 get_mouseX() { return default!; }
	public static global::System.Int32 get_mouseY() { return default!; }
	public static void set_mouseY(global::System.Int32 @value) { tml::Terraria.Main.mouseY = @value; return; }
	public static global::System.Boolean get_mouseLeft() { return default!; }
	public static void set_mouseLeft(global::System.Boolean @value) { tml::Terraria.Main.mouseLeft = @value; return; }
	public static global::System.Boolean get_mouseRight() { return default!; }
	public static global::System.Boolean get_DisableIntenseVisualEffects() { return default!; }
	public static global::System.Boolean get_clothesWindow() { return default!; }
	public static global::System.Boolean get_ingameOptionsWindow() { return default!; }
	public static global::System.Boolean get_inFancyUI() { return default!; }
	public static global::System.Int32 get_qaStyle() { return default!; }
	public static global::System.Boolean get_BackgroundEnabled() { return default!; }
	public static void set_BackgroundEnabled(global::System.Boolean @value) { tml::Terraria.Main.BackgroundEnabled = @value; return; }
	public static global::System.Int32 get_mapStyle() { return default!; }
	public static global::System.Boolean get_mapFullscreen() { return default!; }
	public static void set_mapFullscreen(global::System.Boolean @value) { tml::Terraria.Main.mapFullscreen = @value; return; }
	public static global::System.Single get_shimmerDarken() { return default!; }
	public static void set_shimmerDarken(global::System.Single @value) { tml::Terraria.Main.shimmerDarken = @value; return; }
	public static global::System.Single get_gfxQuality() { return default!; }
	public static global::System.Int32 get_waterStyle() { return default!; }
	public static global::System.Single get_caveParallax() { return default!; }
	public static global::System.Int32 get_worldID() { return default!; }
	public static global::System.Single get_ambientVolume() { return default!; }
	public static global::System.Single get_soundVolume() { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Rain> get_rain() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_screenPosition() { return default!; }
	public static void set_screenPosition(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public static global::Microsoft.Xna.Framework.Vector2 get_screenLastPosition() { return default!; }
	public static global::System.Int32 get_screenWidth() { return default!; }
	public static global::System.Int32 get_screenHeight() { return default!; }
	public static global::System.Boolean get_mouseLeftRelease() { return default!; }
	public static void set_mouseLeftRelease(global::System.Boolean @value) { tml::Terraria.Main.mouseLeftRelease = @value; return; }
	public static global::System.Boolean get_mouseRightRelease() { return default!; }
	public static void set_mouseRightRelease(global::System.Boolean @value) { tml::Terraria.Main.mouseRightRelease = @value; return; }
	public static global::System.Boolean get_playerInventory() { return default!; }
	public static void set_playerInventory(global::System.Boolean @value) { tml::Terraria.Main.playerInventory = @value; return; }
	public static void set_stackSplit(global::System.Int32 @value) { tml::Terraria.Main.stackSplit = @value; return; }
	public static global::Terraria.Item get_mouseItem() { return default!; }
	public static void set_mouseItem(global::Terraria.Item @value) { }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_mouseItemSource() { return default!; }
	public static void set_mouseItemSource(global::BunnyLoader.Interop.GameArray<global::Terraria.Item> @value) { }
	public static global::System.Int32 get_mouseItemSourceIndex() { return default!; }
	public static void set_mouseItemSourceIndex(global::System.Int32 @value) { }
	public static void set_mouseItemSourceContext(global::System.Int32 @value) { }
	public static global::System.Single get_inventoryScale() { return default!; }
	public static global::System.Int32 get_myPlayer() { return default!; }
	public static global::System.Int32 get_spawnTileX() { return default!; }
	public static void set_spawnTileX(global::System.Int32 @value) { tml::Terraria.Main.spawnTileX = @value; return; }
	public static void set_spawnTileY(global::System.Int32 @value) { tml::Terraria.Main.spawnTileY = @value; return; }
	public static global::System.Boolean get_npcChatRelease() { return default!; }
	public static void set_npcChatRelease(global::System.Boolean @value) { tml::Terraria.Main.npcChatRelease = @value; return; }
	public static void set_editSign(global::System.Boolean @value) { tml::Terraria.Main.editSign = @value; return; }
	public static global::System.Boolean get_editChest() { return default!; }
	public static void set_editChest(global::System.Boolean @value) { tml::Terraria.Main.editChest = @value; return; }
	public static void set_npcChatText(global::System.String @value) { tml::Terraria.Main.npcChatText = @value; return; }
	public static global::System.Int32 get_npcShop() { return default!; }
	public static global::System.Boolean get_InGuideCraftMenu() { return default!; }
	public static global::System.Boolean get_gameMenu() { return default!; }
	public static global::System.Boolean get_invasionProgressNearInvasion() { return default!; }
	public static global::System.Int32 get_invasionProgressMode() { return default!; }
	public static global::System.Boolean get_SmartInteractShowingGenuine() { return default!; }
	public static global::System.Boolean get_SmartInteractShowingFake() { return default!; }
	public static global::System.Int32 get_SmartInteractNPC() { return default!; }
	public static void set_TileInteractionLX(global::System.Int32 @value) { tml::Terraria.Main.TileInteractionLX = @value; return; }
	public static void set_TileInteractionLY(global::System.Int32 @value) { tml::Terraria.Main.TileInteractionLY = @value; return; }
	public static void set_TileInteractionHX(global::System.Int32 @value) { tml::Terraria.Main.TileInteractionHX = @value; return; }
	public static void set_TileInteractionHY(global::System.Int32 @value) { tml::Terraria.Main.TileInteractionHY = @value; return; }
	public static global::System.Single get_cursorScale() { return default!; }
	public static global::System.Boolean get_HoveringOverAnNPC() { return default!; }
	public static void set_interactedDresserTopLeftX(global::System.Int32 @value) { tml::Terraria.Main.interactedDresserTopLeftX = @value; return; }
	public static void set_interactedDresserTopLeftY(global::System.Int32 @value) { tml::Terraria.Main.interactedDresserTopLeftY = @value; return; }
	public static global::System.Single get_GamepadCursorAlpha() { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix get_UIScaleMatrix() { return default!; }
	public static global::System.Single get_UIScale() { return default!; }
	public static global::System.Boolean get_IsItRaining() { return default!; }
	public static global::System.Boolean get_ThickMouse() { return default!; }
	public static global::System.String get_SavePath() { return default!; }
	public static global::System.Int32 get_GameMode() { return default!; }
	public static void set_GameMode(global::System.Int32 @value) { }
	public static global::System.Boolean get_IsJourneyMode() { return default!; }
	public static global::System.Boolean get_masterMode() { return default!; }
	public static global::System.Boolean get_expertMode() { return default!; }
	public static global::System.Single get_Difficulty() { return default!; }
	public static ref readonly global::Microsoft.Xna.Framework.Graphics.Effect get_pixelShader() { return ref __r274775421; }
	public static ref readonly global::Microsoft.Xna.Framework.Graphics.Effect get_tileShader() { return ref __r730550569; }
	public static global::Microsoft.Xna.Framework.Matrix get_Transform() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_MouseScreen() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_MouseWorld() { return default!; }
	public static global::System.UInt32 get_GameUpdateCount() { return default!; }
	public static ref readonly global::Microsoft.Xna.Framework.Graphics.SamplerState get_DefaultSamplerState() { return ref __r476539071; }
	public static global::System.Int32 get_UnderworldLayer() { return default!; }
	public static global::System.Single get_WindForVisuals() { return default!; }
	public static ref readonly global::Terraria.Player get_LocalPlayer() { return ref __r247035233; }
	public static ref readonly global::Terraria.GameContent.Creative.CreativeUnlocksTracker get_LocalPlayerCreativeTracker() { return ref __r1754558107; }
	public static global::System.String get_worldPathName() { return default!; }
	public static global::System.Boolean get_NetClientHost() { return default!; }
	public static global::System.Boolean get_SmartCursorIsUsed() { return default!; }
	public static global::System.Boolean get_IsItStorming() { return default!; }
	public static global::Microsoft.Xna.Framework.Point get_ScreenSize() { return default!; }
	public ref readonly global::Microsoft.Xna.Framework.Graphics.GraphicsDevice get_GraphicsDevice() { return ref __r1197785731; }
	public global::System.Boolean get_IsActive() { return default!; }
	public static global::Terraria.Enums.MoonPhase GetMoonPhase() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 DrawPlayerItemPos(global::System.Single gravdir, global::System.Int32 itemtype) { return default!; }
	public static void RegisterItemAnimation(global::System.Int32 index, global::Terraria.DataStructures.DrawAnimation animation) { }
	public static global::System.Boolean InSmartCursorHighlightArea(global::System.Int32 x, global::System.Int32 y, out global::System.Boolean actuallySelected) { actuallySelected = default!; return default!; }
	public static global::System.Boolean IsFastForwardingTime() { return tml::Terraria.Main.IsFastForwardingTime(); }
	public static void QueueMainThreadAction(global::BunnyLoader.Interop.GameObject action) { }
	public static void QueueMainThreadAction(global::System.Action action) { tml::Terraria.Main.QueueMainThreadAction(action); return; }
	public static global::BunnyLoader.Interop.GameObject RunOnMainThread(global::BunnyLoader.Interop.GameObject action) { return default!; }
	public static global::BunnyLoader.Interop.GameObject RunOnMainThread(global::System.Action action) { return default!; }
	public void MouseText(global::System.String cursorText, global::System.Int32 rare, global::System.Byte diff, global::System.Int32 hackedMouseX, global::System.Int32 hackedMouseY, global::System.Int32 hackedScreenWidth, global::System.Int32 hackedScreenHeight, global::System.Int32 pushWidthX) { }
	public void DrawHealthBar(global::System.Single X, global::System.Single Y, global::System.Int32 Health, global::System.Int32 MaxHealth, global::System.Single alpha, global::System.Single scale, global::System.Boolean noFlip, global::System.Boolean inUISpace) { }
	public void DrawNPCDirect(global::Microsoft.Xna.Framework.Graphics.SpriteBatch mySpriteBatch, global::Terraria.NPC rCurrentNPC, global::System.Boolean behindTiles, global::Microsoft.Xna.Framework.Vector2 screenPos) { }
	public static void GetItemDrawFrame(global::System.Int32 item, out global::Microsoft.Xna.Framework.Graphics.Texture2D itemTexture, out global::Microsoft.Xna.Framework.Rectangle itemFrame) { itemTexture = default!; itemFrame = default!; }
	public void DrawProjDirect(global::Terraria.Projectile proj, global::Terraria.Player overridePlayer) { }
	public static void EntitySpriteDraw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single worthless) { }
	public static void EntitySpriteDraw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single worthless) { }
	public static void CloseNPCChatOrSign() { }
	public static void OpenClothesWindow() { tml::Terraria.Main.OpenClothesWindow(); return; }
	public static void CancelClothesWindow(global::System.Boolean quiet) { tml::Terraria.Main.CancelClothesWindow(quiet); return; }
	public static global::Microsoft.Xna.Framework.Graphics.Color hslToRgb(global::Microsoft.Xna.Framework.Vector3 hslVector) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color hslToRgb(global::System.Single Hue, global::System.Single Saturation, global::System.Single Luminosity, global::System.Byte a) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 rgbToHsl(global::Microsoft.Xna.Framework.Graphics.Color newColor) { return default!; }
	public static void ClearSmartInteract() { tml::Terraria.Main.ClearSmartInteract(); return; }
	public static global::System.String ValueToCoins(global::System.Int64 @value) { return tml::Terraria.Main.ValueToCoins(@value); }
	public static global::System.Boolean ShouldShowInvisibleBlocksAndWalls() { return tml::Terraria.Main.ShouldShowInvisibleBlocksAndWalls(); }
	public static global::System.Int32 ConvertPaintIdToTileShaderIndex(global::System.Int32 paintIndexOnTile, global::System.Boolean isUsedForPaintingGrass, global::System.Boolean useWallShaderHacks) { return tml::Terraria.Main.ConvertPaintIdToTileShaderIndex(paintIndexOnTile, isUsedForPaintingGrass, useWallShaderHacks); }
	public void LoadItem(global::System.Int32 i) { }
	public void LoadNPC(global::System.Int32 i) { }
	public void LoadProjectile(global::System.Int32 i) { }
	public void LoadArmorHead(global::System.Int32 i) { }
	public static global::System.Boolean IsItDay() { return tml::Terraria.Main.IsItDay(); }
	public static void StartInvasion(global::System.Int32 type) { tml::Terraria.Main.StartInvasion(type); return; }
	public static void NewText(global::System.String newText, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Boolean onlyCurrentPlayer) { }
	public static void NewText(global::System.String newText, global::System.Byte R, global::System.Byte G, global::System.Byte B, global::System.Boolean onlyCurrentPlayer) { }
	public static void StopRain(global::System.Boolean instant) { tml::Terraria.Main.StopRain(instant); return; }
	public static void StopSlimeRain(global::System.Boolean announce) { tml::Terraria.Main.StopSlimeRain(announce); return; }
	public static global::System.Boolean ShouldNormalEventsBeAbleToStart() { return tml::Terraria.Main.ShouldNormalEventsBeAbleToStart(); }
	public static void UpdateTime_SpawnTownNPCs() { }
	public static global::System.Int32 DamageVar(global::System.Single dmg, global::System.Single luck) { return tml::Terraria.Main.DamageVar(dmg, luck); }
	public static void add_OnTickForThirdPartySoftwareOnly(global::System.Action @value) { }
	public static void remove_OnTickForThirdPartySoftwareOnly(global::System.Action @value) { }
	public static void add_OnPreDraw(global::System.Action<global::Microsoft.Xna.Framework.GameTime> @value) { }
	public static void remove_OnPreDraw(global::System.Action<global::Microsoft.Xna.Framework.GameTime> @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.SceneMetrics __r960492310;
	private static global::Terraria.Main __r575611091;
	private static global::Microsoft.Xna.Framework.GameTime __r1572776425;
	private static global::System.Int32 __r1689234448;
	private static global::System.Int32 __r1571277596;
	private static global::System.Int32 __r1942124199;
	private static global::System.Int32 __r1460155960;
	private static global::System.Int32 __r1113354812;
	private static global::Microsoft.Xna.Framework.Input.KeyboardState __r355337470;
	private static global::Microsoft.Xna.Framework.Input.KeyboardState __r1308017308;
	private static global::System.Boolean __r341789389;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1506340887;
	private static global::System.Int32 __r1185751400;
	private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1342800325;
	private static global::Terraria.TileData __r1382273524;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Dust> __r235574881;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Star> __r430063156;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.WorldItem> __r147102382;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1888545552;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.NPC> __r1301491192;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Gore> __r1061437811;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Projectile> __r1196410617;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.CombatText> __r489201918;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Chest> __r1091095409;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r568677692;
	private static global::System.Boolean __r480110472;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Recipe> __r976456217;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Player> __r655777417;
	private static global::Terraria.GameContent.ItemDropRules.ItemDropDatabase __r1971092614;
	private static global::Terraria.GameContent.Bestiary.BestiaryUnlocksTracker __r1344765594;
	private static global::System.Int32 __r1449051736;
	private static global::System.Int32 __r606810293;
	private static global::Terraria.Item __r634734672;
	private static global::Terraria.IO.WorldFileData __r1718459538;
	private static global::Terraria.Graphics.Renderers.LegacyPlayerRenderer __r2145691734;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1290054715;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r541082214;
	private static global::ReLogic.Content.IAssetRepository __r1737337810;
	private static global::Terraria.Graphics.SpriteViewMatrix __r293802031;
	private static global::Terraria.Graphics.SpriteViewMatrix __r358575001;
	private static global::BunnyLoader.Interop.UI.UserInterface __r876229491;
	private static global::BunnyLoader.Interop.UI.UserInterface __r59872211;
	private static global::System.Int32 __r1906226203;
	private static global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> __r998388370;
	private static global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> __r911931763;
	private static global::Microsoft.Xna.Framework.Graphics.RasterizerState __r2012041955;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r207177914;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r90769052;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r477675368;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r399671835;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1897072531;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2106951944;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r37575872;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1239131927;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r553907183;
	private static global::Microsoft.Xna.Framework.Graphics.RenderTarget2D __r886530484;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1750246529;
	private static global::Microsoft.Xna.Framework.GraphicsDeviceManager __r1385656917;
	private static global::Microsoft.Xna.Framework.Graphics.SpriteBatch __r1650327730;
	private static global::Terraria.Graphics.TileBatch __r984455764;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r483106983;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r564777423;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r59372680;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1471087754;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1825330931;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r238313781;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1067799019;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2147199738;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r442363274;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1487368853;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1797743775;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1560256018;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r818409076;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1918855834;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r120195912;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1904342982;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1597836847;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r882114719;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1763383905;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1657458206;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1659647208;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r644818193;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r4960576;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1597833497;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r676702053;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1072486096;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1047888316;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int16> __r1860550634;
	private static global::BunnyLoader.Interop.GameArray<global::System.Byte> __r1327882977;
	private static global::BunnyLoader.Interop.GameArray<global::System.Byte> __r2085227395;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1545088674;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1860526024;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r949525032;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1428851763;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r607337209;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r326589548;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r469786118;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1667827807;
	private static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::System.Boolean>> __r1180912727;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1665314707;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r381954474;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1021809449;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1113013355;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.DrawAnimation> __r1198690640;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r960299503;
	private static global::BunnyLoader.Interop.GameObject __r1990252406;
	private static global::BunnyLoader.Interop.GameObject __r401201970;
	private static global::Terraria.GameContent.Drawing.TileDrawing __r1358654299;
	private static global::Microsoft.Xna.Framework.GameTime __r1460032031;
	private static global::System.Single __r1040173121;
	private static global::System.Single __r2020929718;
	private static global::Terraria.Graphics.CameraModifiers.CameraModifierStack __r2063851382;
	private static global::Microsoft.Xna.Framework.Graphics.Effect __r274775421;
	private static global::Microsoft.Xna.Framework.Graphics.Effect __r730550569;
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r476539071;
	private static global::Terraria.Player __r247035233;
	private static global::Terraria.GameContent.Creative.CreativeUnlocksTracker __r1754558107;
	private static global::Microsoft.Xna.Framework.Graphics.GraphicsDevice __r1197785731;
}
public unsafe struct NPC : global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalNPC>, global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.NPC __v;
	private global::BunnyLoader.Interop.GameArray<global::System.Single> __npcAI;
	private global::BunnyLoader.Interop.GameArray<global::System.Single> __npcLocalAI;
	internal tml::Terraria.NPC __Tml => __v;
	public NPC(tml::Terraria.NPC v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct HitModifiers {
		private readonly tml::Terraria.NPC.HitModifiers __v;
		internal tml::Terraria.NPC.HitModifiers __Tml => __v;
		public HitModifiers(tml::Terraria.NPC.HitModifiers v) { this.__v = v; }
		public global::Terraria.ModLoader.StatModifier SourceDamage;
		public global::Terraria.ModLoader.AddableFloat FlatBonusDamage;
		public global::Terraria.ModLoader.AddableFloat ScalingBonusDamage;
		public global::Terraria.ModLoader.MultipliableFloat TargetDamageMultiplier;
		public global::Terraria.ModLoader.StatModifier Defense;
		public global::Terraria.ModLoader.AddableFloat ArmorPenetration;
		public global::Terraria.ModLoader.AddableFloat ScalingArmorPenetration;
		public global::Terraria.ModLoader.MultipliableFloat DefenseEffectiveness;
		public global::Terraria.ModLoader.StatModifier CritDamage;
		public global::Terraria.ModLoader.StatModifier NonCritDamage;
		public global::Terraria.ModLoader.StatModifier FinalDamage;
		public global::Terraria.ModLoader.MultipliableFloat DamageVariationScale;
		public global::Terraria.ModLoader.StatModifier Knockback;
		public unsafe delegate void HitInfoModifier(ref global::Terraria.NPC.HitInfo info);
		public global::Terraria.ModLoader.DamageClass get_DamageType() { return default!; }
		public global::System.Boolean get_SuperArmor() { return default!; }
		public void SetMaxDamage(global::System.Int32 limit) { }
		public void DisableCrit() { }
		public void SetCrit() { }
		public void set_HitDirectionOverride(global::System.Nullable<global::System.Int32> @value) { }
		public void SetInstantKill() { }
		public void HideCombatText() { }
		public void add_ModifyHitInfo(global::Terraria.NPC.HitModifiers.HitInfoModifier @value) { }
		public global::System.Int32 GetDamage(global::System.Single baseDamage, global::System.Boolean crit, global::System.Boolean damageVariation, global::System.Single luck) { return default!; }
	}
	public unsafe struct HitInfo {
		private readonly tml::Terraria.NPC.HitInfo __v;
		internal tml::Terraria.NPC.HitInfo __Tml => __v;
		public HitInfo(tml::Terraria.NPC.HitInfo v) { this.__v = v; }
		public global::Terraria.ModLoader.DamageClass DamageType;
		public global::System.Boolean Crit;
		public global::System.Int32 HitDirection;
		public global::System.Single Knockback;
		public global::System.Boolean InstantKill;
		public global::System.Boolean HideCombatText;
		public global::System.Int32 get_SourceDamage() { return default!; }
		public global::System.Int32 get_Damage() { return default!; }
		public void set_Damage(global::System.Int32 @value) { }
	}
	public unsafe struct Spawner : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.NPC.Spawner __v;
		internal tml::Terraria.NPC.Spawner __Tml => __v;
		public Spawner(tml::Terraria.NPC.Spawner v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public Spawner(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public NPC(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean CanBeChasedBy(global::System.Object attacker, global::System.Boolean ignoreDontTakeDamage) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Misc GetSource_Misc(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_OnHurt GetSource_OnHurt(global::System.Nullable<global::Terraria.Entity> attacker, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Death(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent GetSource_FromAIOwned(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromAI(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent GetSource_FromThisOwned(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromThis(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Loot(global::System.String context) { return default!; }
	public static global::System.Int32 NewNPC<M0>(M0 source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public global::System.Boolean CanBeChasedBy() { return default!; }
	public void CloneDefaults(global::System.Int32 type) { }
	public static global::Terraria.NPC NewNPCDirect(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 type, global::System.Int32 start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 target) { return default!; }
	public void StrikeInstantKill() { }
	public global::System.Int32 SimpleStrikeNPC(global::System.Int32 damage, global::System.Int32 hitDirection, global::System.Boolean crit, global::System.Single knockBack, global::Terraria.ModLoader.DamageClass damageType, global::System.Boolean damageVariation, global::System.Single luck, global::System.Boolean noPlayerInteraction) { return default!; }
	public ref global::Terraria.ModLoader.MultipliableFloat get_GravityMultiplier() { return ref __r48132222; }
	public void set_GravityIgnoresLiquid(global::System.Boolean @value) { }
	public void HitEffect(global::System.Int32 direction, global::System.Double damage) { }
	public void HitEffect(global::System.Int32 hitDirection, global::System.Double dmg, global::System.Nullable<global::System.Boolean> instantKill) { }
	public global::System.Boolean get_ShowNameOnHover() { return default!; }
	public void set_ShowNameOnHover(global::System.Boolean @value) { }
	public static global::Terraria.NPC NewNPCDirect(global::Terraria.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target) { return default!; }
	public static global::Terraria.NPC NewNPCDirect(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target) { return default!; }
	public global::System.Boolean get_SuperArmor() { return default!; }
	public void set_SuperArmor(global::System.Boolean @value) { }
	public void RefreshBuffImmunity() { }
	public global::System.Boolean HasBuff(global::System.Int32 type) { return default!; }
	public global::System.Boolean HasBuff<M0>() where M0 : tml::Terraria.ModLoader.ModBuff { return default!; }
	public global::System.Boolean TryGetGlobalNPC<M0>(M0 baseInstance, out M0 result) where M0 : tml::Terraria.ModLoader.GlobalNPC { return __v.TryGetGlobalNPC<M0>(baseInstance, out result); }
	public void SetDefaults(global::System.Int32 type) { }
	public void SetDefaultsKeepPlayerInteraction(global::System.Int32 type) { }
	public M0 GetGlobalNPC<M0>() where M0 : tml::Terraria.ModLoader.GlobalNPC { return __v.GetGlobalNPC<M0>(); }
	public global::System.Boolean TryGetGlobalNPC<M0>(out M0 result) where M0 : tml::Terraria.ModLoader.GlobalNPC { return __v.TryGetGlobalNPC<M0>(out result); }
	public void set_BossBar(global::Terraria.ModLoader.ModBossBar @value) { }
	public global::Terraria.ModLoader.ModNPC get_ModNPC() { return default!; }
	public global::Terraria.ModLoader.NPCHappiness get_Happiness() { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_GiftOrReward(global::System.String context) { return default!; }
	public global::System.Boolean get_IsNull() { return __v == null; }
	public static global::System.Boolean op_Equality(global::Terraria.NPC a, global::Terraria.NPC b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.NPC a, global::Terraria.NPC b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.NPC v) { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public static global::Terraria.NPC op_Explicit(global::Terraria.Entity v) { return default!; }
	public static global::Terraria.NPC op_Explicit(global::Terraria.IEntitySourceTarget v) { return default!; }
	public static ref global::System.Int32 get_MoonLordCountdown() { return ref tml::Terraria.NPC.MoonLordCountdown; }
	public static ref global::System.Single get_gravity() { return ref __r544943296; }
	public static ref global::System.Int32 get_golemBoss() { return ref tml::Terraria.NPC.golemBoss; }
	public static ref global::System.Int32 get_plantBoss() { return ref tml::Terraria.NPC.plantBoss; }
	public static ref global::System.Int32 get_crimsonBoss() { return ref tml::Terraria.NPC.crimsonBoss; }
	public static ref global::System.Int32 get_deerclopsBoss() { return ref tml::Terraria.NPC.deerclopsBoss; }
	public static ref global::System.Int32 get_sWidth() { return ref __r685857158; }
	public static ref global::System.Int32 get_sHeight() { return ref __r1751600507; }
	public static ref global::System.Int32 get_safeRangeX() { return ref tml::Terraria.NPC.safeRangeX; }
	public static ref global::System.Int32 get_safeRangeY() { return ref tml::Terraria.NPC.safeRangeY; }
	public static ref global::System.Int32 get_activeTime() { return ref tml::Terraria.NPC.activeTime; }
	public static ref global::System.Boolean get_savedGoblin() { return ref tml::Terraria.NPC.savedGoblin; }
	public static ref global::System.Boolean get_savedWizard() { return ref tml::Terraria.NPC.savedWizard; }
	public static ref global::System.Boolean get_savedAngler() { return ref tml::Terraria.NPC.savedAngler; }
	public static ref global::System.Boolean get_savedStylist() { return ref tml::Terraria.NPC.savedStylist; }
	public static ref global::System.Boolean get_savedGolfer() { return ref tml::Terraria.NPC.savedGolfer; }
	public static ref global::System.Boolean get_combatBookWasUsed() { return ref tml::Terraria.NPC.combatBookWasUsed; }
	public static ref global::System.Boolean get_combatBookVolumeTwoWasUsed() { return ref tml::Terraria.NPC.combatBookVolumeTwoWasUsed; }
	public static ref global::System.Boolean get_peddlersSatchelWasUsed() { return ref tml::Terraria.NPC.peddlersSatchelWasUsed; }
	public static ref global::System.Boolean get_downedBoss1() { return ref tml::Terraria.NPC.downedBoss1; }
	public static ref global::System.Boolean get_downedBoss2() { return ref tml::Terraria.NPC.downedBoss2; }
	public static ref global::System.Boolean get_downedBoss3() { return ref tml::Terraria.NPC.downedBoss3; }
	public static ref global::System.Boolean get_downedQueenBee() { return ref tml::Terraria.NPC.downedQueenBee; }
	public static ref global::System.Boolean get_downedSlimeKing() { return ref tml::Terraria.NPC.downedSlimeKing; }
	public static ref global::System.Boolean get_downedGoblins() { return ref tml::Terraria.NPC.downedGoblins; }
	public static ref global::System.Boolean get_downedPlantBoss() { return ref tml::Terraria.NPC.downedPlantBoss; }
	public static ref global::System.Boolean get_downedGolemBoss() { return ref tml::Terraria.NPC.downedGolemBoss; }
	public static ref global::System.Boolean get_downedFishron() { return ref tml::Terraria.NPC.downedFishron; }
	public static ref global::System.Boolean get_downedChristmasIceQueen() { return ref tml::Terraria.NPC.downedChristmasIceQueen; }
	public static ref global::System.Boolean get_downedChristmasTree() { return ref tml::Terraria.NPC.downedChristmasTree; }
	public static ref global::System.Boolean get_downedChristmasSantank() { return ref tml::Terraria.NPC.downedChristmasSantank; }
	public static ref global::System.Boolean get_downedAncientCultist() { return ref tml::Terraria.NPC.downedAncientCultist; }
	public static ref global::System.Boolean get_downedMoonlord() { return ref tml::Terraria.NPC.downedMoonlord; }
	public static ref global::System.Boolean get_downedTowerSolar() { return ref tml::Terraria.NPC.downedTowerSolar; }
	public static ref global::System.Boolean get_downedEmpressOfLight() { return ref tml::Terraria.NPC.downedEmpressOfLight; }
	public static ref global::System.Boolean get_downedQueenSlime() { return ref tml::Terraria.NPC.downedQueenSlime; }
	public static ref global::System.Boolean get_downedDeerclops() { return ref tml::Terraria.NPC.downedDeerclops; }
	public static ref global::System.Int32 get_ShieldStrengthTowerSolar() { return ref tml::Terraria.NPC.ShieldStrengthTowerSolar; }
	public static ref global::System.Int32 get_ShieldStrengthTowerVortex() { return ref tml::Terraria.NPC.ShieldStrengthTowerVortex; }
	public static ref global::System.Int32 get_ShieldStrengthTowerNebula() { return ref tml::Terraria.NPC.ShieldStrengthTowerNebula; }
	public static ref global::System.Int32 get_ShieldStrengthTowerStardust() { return ref tml::Terraria.NPC.ShieldStrengthTowerStardust; }
	public static ref global::System.Boolean get_LunarApocalypseIsUp() { return ref tml::Terraria.NPC.LunarApocalypseIsUp; }
	public static ref global::System.Boolean get_downedMechBossAny() { return ref tml::Terraria.NPC.downedMechBossAny; }
	public static ref global::System.Boolean get_downedMechBoss1() { return ref tml::Terraria.NPC.downedMechBoss1; }
	public static ref global::System.Boolean get_downedMechBoss2() { return ref tml::Terraria.NPC.downedMechBoss2; }
	public static ref global::System.Boolean get_downedMechBoss3() { return ref tml::Terraria.NPC.downedMechBoss3; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_npcsFoundForCheckActive() { return ref __r427702928; }
	public static ref global::System.Int32 get_maxSpawns() { return ref __r731767496; }
	public ref global::System.Boolean get_active() { return ref __v.active; }
	public void set_active(global::System.Boolean @value) { __v.active = @value; }
	public ref global::System.Boolean get_IsABestiaryIconDummy() { return ref __r1507719935; }
	public ref global::System.Single get_waterMovementSpeed() { return ref __r921203651; }
	public static ref global::BunnyLoader.Interop.GameObject get_MoonLordAttacksArray() { return ref __r700374187; }
	public static ref global::BunnyLoader.Interop.GameArray2D<global::System.Int32> get_MoonLordAttacksArray2() { return ref __r974999037; }
	public ref global::System.Boolean get_SpawnedFromStatue() { return ref __r1544324302; }
	public ref global::System.Boolean get_dripping() { return ref __r570748749; }
	public ref global::System.Boolean get_drippingSlime() { return ref __r342273946; }
	public ref global::System.Boolean get_drippingSparkleSlime() { return ref __r1001909698; }
	public ref global::System.Int32 get_townNpcVariationIndex() { return ref __r1738143008; }
	public ref global::System.Int16 get_catchItem() { return ref __r1309964979; }
	public ref global::System.Int16 get_releaseOwner() { return ref __r1386581103; }
	public ref global::System.Int32 get_rarity() { return ref __r1438499382; }
	public ref global::System.Int32 get_lastInteraction() { return ref __r87842219; }
	public ref global::System.Single get_takenDamageMultiplier() { return ref __r675019810; }
	public ref global::System.Single get_gfxOffY() { return ref __r1526899542; }
	public ref global::System.Single get_stepSpeed() { return ref __r650610556; }
	public ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> get_oldPos() { return ref __r1095233390; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_oldRot() { return ref __r1886161588; }
	public ref global::System.Boolean get_netUpdate() { return ref __r363654528; }
	public ref global::System.Int32 get_netSpam() { return ref __r104098335; }
	public ref global::System.Boolean get_netAlways() { return ref __r355943502; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_netOffset() { return ref __r751188080; }
	public ref global::System.Int32 get_realLife() { return ref __r1417551407; }
	public ref global::System.Single get_npcSlots() { return ref __v.npcSlots; }
	public ref global::System.Single get_shimmerTransparency() { return ref __r86513932; }
	public ref global::System.Boolean get_dontCountMe() { return ref __r252785517; }
	public static ref global::System.Int32 get_maxBuffs() { return ref __r1319814475; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_buffType() { return ref __r1034168006; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_buffTime() { return ref __r1118853039; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_buffImmune() { return ref __r552220369; }
	public ref global::System.Boolean get_canDisplayBuffs() { return ref __r2129029064; }
	public ref global::System.Boolean get_midas() { return ref __r642335611; }
	public ref global::System.Boolean get_ichor() { return ref __r711588027; }
	public ref global::System.Boolean get_onFire() { return ref __r1585110516; }
	public ref global::System.Boolean get_onFire2() { return ref __r1258695669; }
	public ref global::System.Boolean get_onFire3() { return ref __r1510471081; }
	public ref global::System.Boolean get_onFrostBurn() { return ref __r979167245; }
	public ref global::System.Boolean get_onFrostBurn2() { return ref __r1378793049; }
	public ref global::System.Boolean get_poisoned() { return ref __r716816915; }
	public ref global::System.Boolean get_venom() { return ref __r717954786; }
	public ref global::System.Boolean get_shadowFlame() { return ref __r1598159597; }
	public ref global::System.Boolean get_soulDrain() { return ref __r1202537982; }
	public ref global::System.Int32 get_lifeRegen() { return ref __r1954165395; }
	public ref global::System.Int32 get_lifeRegenCount() { return ref __r1549470812; }
	public ref global::System.Boolean get_confused() { return ref __r931785752; }
	public ref global::System.Boolean get_loveStruck() { return ref __r922024326; }
	public ref global::System.Boolean get_stinky() { return ref __r2039495969; }
	public ref global::System.Boolean get_dryadWard() { return ref __r1339205239; }
	public ref global::System.Boolean get_immortal() { return ref __r660181891; }
	public ref global::System.Boolean get_chaseable() { return ref __v.chaseable; }
	public ref global::System.Boolean get_canGhostHeal() { return ref __r1760757305; }
	public ref global::System.Boolean get_javelined() { return ref __r741874565; }
	public ref global::System.Boolean get_tentacleSpiked() { return ref __r1299266993; }
	public ref global::System.Boolean get_celled() { return ref __r302490019; }
	public ref global::System.Boolean get_dryadBane() { return ref __r278688763; }
	public ref global::System.Boolean get_daybreak() { return ref __r1287839616; }
	public ref global::System.Boolean get_dontTakeDamageFromHostiles() { return ref __r444645160; }
	public ref global::System.Boolean get_betsysCurse() { return ref __r929439028; }
	public ref global::System.Boolean get_oiled() { return ref __r600892510; }
	public static ref global::System.Boolean get_unlockedSlimeRedSpawn() { return ref tml::Terraria.NPC.unlockedSlimeRedSpawn; }
	public ref global::System.Int32 get_soundDelay() { return ref __r274085230; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_immune() { return ref __r166054092; }
	public ref global::System.Int32 get_directionY() { return ref __r1060447818; }
	public ref global::System.Int32 get_type() { return ref __v.type; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_ai() { if (__npcAI.get_IsNull() && __v != null) __npcAI = new global::BunnyLoader.Interop.GameArray<global::System.Single>(__v.ai); return ref __npcAI; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_localAI() { if (__npcLocalAI.get_IsNull() && __v != null) __npcLocalAI = new global::BunnyLoader.Interop.GameArray<global::System.Single>(__v.localAI); return ref __npcLocalAI; }
	public ref global::System.Int32 get_aiAction() { return ref __r1682144684; }
	public ref global::System.Int32 get_aiStyle() { return ref __v.aiStyle; }
	public ref global::System.Boolean get_justHit() { return ref __r675870407; }
	public ref global::System.Int32 get_timeLeft() { return ref __r96328443; }
	public ref global::System.Int32 get_target() { return ref __r1118039006; }
	public ref global::System.Int32 get_damage() { return ref __v.damage; }
	public ref global::System.Int32 get_defense() { return ref __v.defense; }
	public ref global::System.Int32 get_defDamage() { return ref __r1913858170; }
	public ref global::System.Int32 get_defDefense() { return ref __r310426410; }
	public ref global::System.Boolean get_coldDamage() { return ref __r777615166; }
	public ref global::Terraria.Audio.LegacySoundStyle get_HitSound() { return ref __r1018569869; }
	public ref global::Terraria.Audio.LegacySoundStyle get_DeathSound() { return ref __r435918349; }
	public ref global::System.Int32 get_life() { return ref __r2028784576; }
	public ref global::System.Int32 get_lifeMax() { return ref __v.lifeMax; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_targetRect() { return ref __r642495754; }
	public ref global::System.Double get_frameCounter() { return ref __r73706456; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_frame() { return ref __r249220316; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_color() { return ref __r655507103; }
	public ref global::System.Int32 get_alpha() { return ref __v.alpha; }
	public ref global::System.Boolean get_hide() { return ref __r372118873; }
	public ref global::System.Single get_scale() { return ref __r506813299; }
	public ref global::System.Single get_knockBackResist() { return ref __v.knockBackResist; }
	public ref global::System.Int32 get_oldDirectionY() { return ref __r1026252904; }
	public ref global::System.Int32 get_oldTarget() { return ref __r1857436945; }
	public ref global::System.Single get_rotation() { return ref __r790774883; }
	public ref global::System.Boolean get_noGravity() { return ref __v.noGravity; }
	public ref global::System.Boolean get_noTileCollide() { return ref __r1362468851; }
	public ref global::System.Boolean get_collideX() { return ref __r1130069455; }
	public ref global::System.Boolean get_collideY() { return ref __r1798738806; }
	public ref global::System.Boolean get_boss() { return ref __r1745679618; }
	public ref global::System.Int32 get_spriteDirection() { return ref __r2095852108; }
	public ref global::System.Boolean get_behindTiles() { return ref __r1899482537; }
	public ref global::System.Boolean get_lavaImmune() { return ref __r1769145721; }
	public ref global::System.Single get_value() { return ref __r2121690325; }
	public ref global::System.Int32 get_extraValue() { return ref __r1508635490; }
	public ref global::System.Boolean get_dontTakeDamage() { return ref __r819629779; }
	public ref global::System.Int32 get_netID() { return ref __r1026571177; }
	public ref global::System.Boolean get_townNPC() { return ref __r926821406; }
	public ref global::System.Boolean get_homeless() { return ref __r109822745; }
	public ref global::System.Int32 get_homeTileX() { return ref __r270980503; }
	public ref global::System.Int32 get_homeTileY() { return ref __r1914269332; }
	public ref global::System.Int32 get_housingCategory() { return ref __r1825900213; }
	public ref global::System.Boolean get_friendly() { return ref __r1797413979; }
	public ref global::System.Int32 get_breath() { return ref __r1316222540; }
	public ref global::System.Boolean get_reflectsProjectiles() { return ref __r673901118; }
	public static ref global::System.Int32 get_mechQueen() { return ref tml::Terraria.NPC.mechQueen; }
	public ref global::System.Int32 get_whoAmI() { return ref __r1543121631; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r1162342585; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r1370674130; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldPosition() { return ref __r448458821; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldVelocity() { return ref __r544937971; }
	public ref global::System.Int32 get_oldDirection() { return ref __r1126574301; }
	public ref global::System.Int32 get_direction() { return ref __r1945234438; }
	public ref global::System.Int32 get_width() { return ref __v.width; }
	public ref global::System.Int32 get_height() { return ref __v.height; }
	public ref global::System.Boolean get_wet() { return ref __r204441755; }
	public ref global::System.Boolean get_honeyWet() { return ref __r1497281604; }
	public ref global::System.Boolean get_lavaWet() { return ref __r1617342020; }
	public global::System.Boolean get_CanTalk() { return default!; }
	public global::System.Boolean get_HasValidTarget() { return default!; }
	public global::System.Boolean get_HasPlayerTarget() { return default!; }
	public global::System.Int32 get_TranslatedTargetIndex() { return default!; }
	public global::System.Byte get_generation() { return default!; }
	public global::System.String get_TypeName() { return default!; }
	public global::System.String get_FullName() { return default!; }
	public global::System.String get_GivenOrTypeName() { return default!; }
	public global::System.String get_GivenName() { return default!; }
	public void set_GivenName(global::System.String @value) { }
	public global::System.Single get_Opacity() { return default!; }
	public void set_Opacity(global::System.Single @value) { }
	public global::System.Boolean get_isLikeATownNPC() { return default!; }
	public static global::System.Boolean get_IsMechQueenUp() { return default!; }
	public global::System.Boolean get_CountsAsACritter() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public void set_Center(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Left() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Right() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Top() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_TopLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Bottom() { return default!; }
	public void set_Bottom(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomRight() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Size() { return default!; }
	public void set_Size(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Rectangle get_Hitbox() { return default!; }
	public global::Terraria.DataStructures.NPCAimedTarget GetTargetData(global::System.Boolean ignorePlayerTankPets) { return default!; }
	public static global::BunnyLoader.Interop.GameObject InitializeMoonLordAttacks() { return default!; }
	public global::System.Int32 GetAttackDamage_ForProjectiles(global::System.Single normalDamage, global::System.Single expertDamage) { return default!; }
	public void EncourageDespawn(global::System.Int32 despawnTime) { }
	public global::Terraria.Localization.NetworkText GetTypeNetName() { return default!; }
	public global::System.Single GetLifePercent() { return default!; }
	public global::Terraria.Localization.NetworkText GetFullNetName() { return default!; }
	public static global::System.Int32 TypeToDefaultHeadIndex(global::System.Int32 type) { return tml::Terraria.NPC.TypeToDefaultHeadIndex(type); }
	public void SetDefaults(global::System.Int32 Type, global::Terraria.NPCSpawnParams spawnparams) { }
	public global::Terraria.NPCSpawnParams GetMatchingSpawnParams() { return default!; }
	public void PopAllAttachedProjectilesAndTakeDamageForThem() { }
	public global::System.Boolean AI_AttemptToFindTeleportSpot(ref global::Microsoft.Xna.Framework.Vector2 chosenTile, global::System.Int32 targetTileX, global::System.Int32 targetTileY, global::System.Int32 rangeFromTargetTile, global::System.Int32 telefragPreventionDistanceInTiles, global::System.Int32 solidTileCheckFluff, global::System.Boolean solidTileCheckCentered, global::System.Boolean teleportInAir) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color AI_121_QueenSlime_GetDustColor() { return default!; }
	public global::System.Boolean AI_120_HallowBoss_IsInPhase2() { return default!; }
	public global::System.Boolean AI_120_HallowBoss_IsGenuinelyEnraged() { return default!; }
	public static global::System.Boolean ShouldEmpressBeEnraged() { return tml::Terraria.NPC.ShouldEmpressBeEnraged(); }
	public global::System.Boolean Boss_CanShootExtraAt(global::System.Int32 playerIndex, global::System.Int32 rotationIndexToAttack, global::System.Int32 rotationSize, global::System.Single attackScanDistance, global::System.Boolean alwaysSkipMainTarget) { return default!; }
	public void CopyInteractions(global::Terraria.NPC npc) { }
	public global::Microsoft.Xna.Framework.Vector2 GetMechQueenCenter() { return default!; }
	public void UpdateHomeTileState(global::System.Boolean homeless, global::System.Int32 x, global::System.Int32 y) { }
	public void ReflectProjectiles(global::Microsoft.Xna.Framework.Rectangle myRect) { }
	public void BloodNautilus_GetMouthPositionAndRotation(out global::Microsoft.Xna.Framework.Vector2 mouthPosition, out global::Microsoft.Xna.Framework.Vector2 mouthDirection) { mouthPosition = default!; mouthDirection = default!; }
	public void ReflectProjectile(global::Terraria.Projectile proj) { }
	public global::System.Int32 GetShootingFrame(global::System.Single circleY) { return default!; }
	public void SimpleFlyMovement(global::Microsoft.Xna.Framework.Vector2 desiredVelocity, global::System.Single moveSpeed) { }
	public void HealEffect(global::System.Int32 healAmount, global::System.Boolean broadcast) { }
	public static void HealEffect(global::Microsoft.Xna.Framework.Rectangle r, global::System.Int32 healAmount, global::System.Boolean broadcast) { }
	public global::System.Int32 FindClosestPlayer() { return default!; }
	public global::System.Int32 FindClosestPlayer(out global::System.Single distanceToPlayer) { distanceToPlayer = default!; return default!; }
	public void TargetClosest(global::System.Boolean faceTarget) { }
	public void TargetClosest_WOF(global::System.Boolean faceTarget) { }
	public void checkDead() { }
	public static void SetEventFlagCleared(ref global::System.Boolean eventFlag, global::System.Int32 gameEventId) { }
	public void NPCLoot() { }
	public void ApplyInteraction(global::System.Int32 player, global::System.Boolean localOnly) { }
	public static void SpawnWOF(global::Microsoft.Xna.Framework.Vector2 pos) { }
	public static void SpawnOnPlayer(global::System.Int32 plr, global::System.Int32 npcType, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3) { tml::Terraria.NPC.SpawnOnPlayer(plr, npcType, ai0, ai1, ai2, ai3); return; }
	public static global::System.Int32 GetAvailableAmountOfNPCsToSpawnUpToSlot(global::System.Int32 amountWeWant, global::System.Int32 highestNPCSlotIndexWeWillPick) { return tml::Terraria.NPC.GetAvailableAmountOfNPCsToSpawnUpToSlot(amountWeWant, highestNPCSlotIndexWeWillPick); }
	public static global::Terraria.DataStructures.IEntitySource GetBossSpawnSource(global::System.Int32 targetPlayerIndex) { return default!; }
	public static global::System.Int32 NewNPC(global::Terraria.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target) { return default!; }
	public void Transform(global::System.Int32 newType, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Boolean withReposition) { }
	public static global::System.Int32 CountNPCS(global::System.Int32 Type) { return tml::Terraria.NPC.CountNPCS(Type); }
	public static global::System.Boolean AnyNPCs(global::System.Int32 Type) { return tml::Terraria.NPC.AnyNPCs(Type); }
	public static global::System.Int32 FindFirstNPC(global::System.Int32 Type) { return tml::Terraria.NPC.FindFirstNPC(Type); }
	public global::System.Int32 FindBuffIndex(global::System.Int32 type) { return default!; }
	public void AddBuff(global::System.Int32 type, global::System.Int32 time, global::System.Boolean quiet) { }
	public void RequestBuffRemoval(global::System.Int32 buffTypeToRemove) { }
	public void DelBuff(global::System.Int32 buffIndex, global::System.Boolean quiet) { }
	public global::Microsoft.Xna.Framework.Rectangle getRect() { return default!; }
	public global::System.Boolean CanBeChasedBy(global::BunnyLoader.Interop.GameObject attacker, global::System.Boolean ignoreDontTakeDamage) { return default!; }
	public static global::Terraria.DataStructures.IEntitySource GetSpawnSource_NPCRelease(global::System.Int32 whoReleasedIt) { return default!; }
	public static global::Terraria.DataStructures.IEntitySource GetSpawnSourceForTownSpawn() { return default!; }
	public global::System.Boolean CanApplyHunterPotionEffects() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Color GetNPCColorTintedByBuffs(global::Microsoft.Xna.Framework.Graphics.Color npcColor) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.Color GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color newColor) { return default!; }
	public static global::System.Boolean ShouldBestiaryGirlBeLycantrope() { return tml::Terraria.NPC.ShouldBestiaryGirlBeLycantrope(); }
	public global::System.Single AngleTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::System.Single AngleFrom(global::Microsoft.Xna.Framework.Vector2 Source) { return default!; }
	public global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::System.Single DistanceSQ(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionFrom(global::Microsoft.Xna.Framework.Vector2 Source) { return default!; }
	public global::System.Boolean WithinRange(global::Microsoft.Xna.Framework.Vector2 Target, global::System.Single MaxRange) { return default!; }
	public static global::Terraria.NPC New() { return default!; }
	global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.GlobalNPC> global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalNPC>.get_EntityGlobals() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.ModLoader.MultipliableFloat __r48132222;
	private static global::System.Single __r544943296;
	private static global::System.Int32 __r685857158;
	private static global::System.Int32 __r1751600507;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r427702928;
	private static global::System.Int32 __r731767496;
	private static global::System.Boolean __r100514563;
	private static global::System.Boolean __r1507719935;
	private static global::System.Single __r921203651;
	private static global::BunnyLoader.Interop.GameObject __r700374187;
	private static global::BunnyLoader.Interop.GameArray2D<global::System.Int32> __r974999037;
	private static global::System.Boolean __r1544324302;
	private static global::System.Boolean __r570748749;
	private static global::System.Boolean __r342273946;
	private static global::System.Boolean __r1001909698;
	private static global::System.Int32 __r1738143008;
	private static global::System.Int16 __r1309964979;
	private static global::System.Int16 __r1386581103;
	private static global::System.Int32 __r1438499382;
	private static global::System.Int32 __r87842219;
	private static global::System.Single __r675019810;
	private static global::System.Single __r1526899542;
	private static global::System.Single __r650610556;
	private static global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> __r1095233390;
	private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1886161588;
	private static global::System.Boolean __r363654528;
	private static global::System.Int32 __r104098335;
	private static global::System.Boolean __r355943502;
	private static global::Microsoft.Xna.Framework.Vector2 __r751188080;
	private static global::System.Int32 __r1417551407;
	private static global::System.Single __r123220739;
	private static global::System.Single __r86513932;
	private static global::System.Boolean __r252785517;
	private static global::System.Int32 __r1319814475;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1034168006;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1118853039;
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r552220369;
	private static global::System.Boolean __r2129029064;
	private static global::System.Boolean __r642335611;
	private static global::System.Boolean __r711588027;
	private static global::System.Boolean __r1585110516;
	private static global::System.Boolean __r1258695669;
	private static global::System.Boolean __r1510471081;
	private static global::System.Boolean __r979167245;
	private static global::System.Boolean __r1378793049;
	private static global::System.Boolean __r716816915;
	private static global::System.Boolean __r717954786;
	private static global::System.Boolean __r1598159597;
	private static global::System.Boolean __r1202537982;
	private static global::System.Int32 __r1954165395;
	private static global::System.Int32 __r1549470812;
	private static global::System.Boolean __r931785752;
	private static global::System.Boolean __r922024326;
	private static global::System.Boolean __r2039495969;
	private static global::System.Boolean __r1339205239;
	private static global::System.Boolean __r660181891;
	private static global::System.Boolean __r311686779;
	private static global::System.Boolean __r1760757305;
	private static global::System.Boolean __r741874565;
	private static global::System.Boolean __r1299266993;
	private static global::System.Boolean __r302490019;
	private static global::System.Boolean __r278688763;
	private static global::System.Boolean __r1287839616;
	private static global::System.Boolean __r444645160;
	private static global::System.Boolean __r929439028;
	private static global::System.Boolean __r600892510;
	private static global::System.Int32 __r274085230;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r166054092;
	private static global::System.Int32 __r1060447818;
	private static global::System.Int32 __r1322279012;
	private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r178434520;
	private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1634496139;
	private static global::System.Int32 __r1682144684;
	private static global::System.Int32 __r299067058;
	private static global::System.Boolean __r675870407;
	private static global::System.Int32 __r96328443;
	private static global::System.Int32 __r1118039006;
	private static global::System.Int32 __r2139266717;
	private static global::System.Int32 __r370086533;
	private static global::System.Int32 __r1913858170;
	private static global::System.Int32 __r310426410;
	private static global::System.Boolean __r777615166;
	private static global::Terraria.Audio.LegacySoundStyle __r1018569869;
	private static global::Terraria.Audio.LegacySoundStyle __r435918349;
	private static global::System.Int32 __r2028784576;
	private static global::System.Int32 __r1684837629;
	private static global::Microsoft.Xna.Framework.Rectangle __r642495754;
	private static global::System.Double __r73706456;
	private static global::Microsoft.Xna.Framework.Rectangle __r249220316;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r655507103;
	private static global::System.Int32 __r438780182;
	private static global::System.Boolean __r372118873;
	private static global::System.Single __r506813299;
	private static global::System.Single __r1370457489;
	private static global::System.Int32 __r1026252904;
	private static global::System.Int32 __r1857436945;
	private static global::System.Single __r790774883;
	private static global::System.Boolean __r2022514354;
	private static global::System.Boolean __r1362468851;
	private static global::System.Boolean __r1130069455;
	private static global::System.Boolean __r1798738806;
	private static global::System.Boolean __r1745679618;
	private static global::System.Int32 __r2095852108;
	private static global::System.Boolean __r1899482537;
	private static global::System.Boolean __r1769145721;
	private static global::System.Single __r2121690325;
	private static global::System.Int32 __r1508635490;
	private static global::System.Boolean __r819629779;
	private static global::System.Int32 __r1026571177;
	private static global::System.Boolean __r926821406;
	private static global::System.Boolean __r109822745;
	private static global::System.Int32 __r270980503;
	private static global::System.Int32 __r1914269332;
	private static global::System.Int32 __r1825900213;
	private static global::System.Boolean __r1797413979;
	private static global::System.Int32 __r1316222540;
	private static global::System.Boolean __r673901118;
	private static global::System.Int32 __r1543121631;
	private static global::Microsoft.Xna.Framework.Vector2 __r1162342585;
	private static global::Microsoft.Xna.Framework.Vector2 __r1370674130;
	private static global::Microsoft.Xna.Framework.Vector2 __r448458821;
	private static global::Microsoft.Xna.Framework.Vector2 __r544937971;
	private static global::System.Int32 __r1126574301;
	private static global::System.Int32 __r1945234438;
	private static global::System.Int32 __r2026947878;
	private static global::System.Int32 __r57058656;
	private static global::System.Boolean __r204441755;
	private static global::System.Boolean __r1497281604;
	private static global::System.Boolean __r1617342020;
}
public unsafe struct Item : global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalItem>, global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Item __v;
	internal tml::Terraria.Item __Tml => __v;
	public Item(tml::Terraria.Item v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct NewItemModifier : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Item.NewItemModifier __v;
		internal tml::Terraria.Item.NewItemModifier __Tml => __v;
		public NewItemModifier(tml::Terraria.Item.NewItemModifier v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public NewItemModifier(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public Item(global::System.Int32 type, global::System.Int32 stack, global::System.Int32 prefix) { }
	public Item(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void SetDefaults(global::System.Int32 Type) { }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Rectangle rectangle, global::Terraria.Item item, global::System.Boolean noBroadcast) { return default!; }
	public static global::System.Int32 NewItem(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::Terraria.Item item, global::System.Boolean noBroadcast) { return default!; }
	public static global::System.Int32 NewItem(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 position, global::Terraria.Item item, global::System.Boolean noBroadcast) { return default!; }
	public void NetStateChanged() { }
	public global::System.Int32 get_ArmorPenetration() { return default!; }
	public global::Terraria.ModLoader.ModItem get_ModItem() { return default!; }
	public M0 GetGlobalItem<M0>() where M0 : tml::Terraria.ModLoader.GlobalItem { return __v.GetGlobalItem<M0>(); }
	public global::System.Boolean TryGetGlobalItem<M0>(out M0 result) where M0 : tml::Terraria.ModLoader.GlobalItem { return __v.TryGetGlobalItem<M0>(out result); }
	public global::Terraria.ModLoader.DamageClass get_DamageType() { return default!; }
	public global::System.Boolean CountsAsClass<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Terraria.Item a, global::Terraria.Item b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Item a, global::Terraria.Item b) { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public static ref global::System.Int32 get_CommonMaxStack() { return ref tml::Terraria.Item.CommonMaxStack; }
	public ref global::System.Byte get_dye() { return ref __r1386458483; }
	public ref global::System.Int32 get_fishingPole() { return ref __r1699149506; }
	public ref global::System.Int16 get_makeNPC() { return ref __r521338871; }
	public ref global::System.Int32 get_type() { return ref __r1601552645; }
	public ref global::System.Boolean get_favorited() { return ref __r1080583367; }
	public ref global::System.Boolean get_accessory() { return ref __r376002722; }
	public ref global::System.Int32 get_useAnimation() { return ref __r1220732613; }
	public ref global::System.Int32 get_useTime() { return ref __r200700130; }
	public ref global::System.Int32 get_stack() { return ref __r11636323; }
	public ref global::System.Int32 get_maxStack() { return ref __r1580108254; }
	public ref global::System.Int32 get_pick() { return ref __r1472847592; }
	public ref global::System.Int32 get_axe() { return ref __r104904333; }
	public ref global::System.Int32 get_hammer() { return ref __r21862358; }
	public ref global::System.Int32 get_tileBoost() { return ref __r1762233082; }
	public ref global::System.Int32 get_createTile() { return ref __r486476699; }
	public ref global::System.Int32 get_damage() { return ref __r1372941016; }
	public ref global::System.Single get_knockBack() { return ref __r2105381989; }
	public ref global::System.Int32 get_healLife() { return ref __r1150794566; }
	public ref global::System.Boolean get_consumable() { return ref __r884493811; }
	public ref global::System.Single get_scale() { return ref __r2079882080; }
	public ref global::Terraria.Audio.LegacySoundStyle get_UseSound() { return ref __r1786865095; }
	public ref global::Terraria.UI.ItemTooltip get_ToolTip() { return ref __r1231273576; }
	public ref global::System.Int32 get_shoot() { return ref __r1778661847; }
	public ref global::System.Single get_shootSpeed() { return ref __r273962492; }
	public ref global::System.Int32 get_ammo() { return ref __r1858539719; }
	public ref global::System.Int32 get_useAmmo() { return ref __r729329488; }
	public ref global::System.Int32 get_mana() { return ref __r1291962419; }
	public ref global::System.Int32 get_buffType() { return ref __r1746166835; }
	public ref global::System.Int32 get_buffTime() { return ref __r1232885584; }
	public ref global::System.Int32 get_crit() { return ref __r152098049; }
	public ref global::System.Byte get_prefix() { return ref __r2023903379; }
	public global::System.Boolean get_IsAir() { return default!; }
	public void TurnToAir() { }
	public static global::Terraria.Item New() { return default!; }
	global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.GlobalItem> global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalItem>.get_EntityGlobals() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Byte __r1386458483;
	private static global::System.Int32 __r1699149506;
	private static global::System.Int16 __r521338871;
	private static global::System.Int32 __r1601552645;
	private static global::System.Boolean __r1080583367;
	private static global::System.Boolean __r376002722;
	private static global::System.Int32 __r1220732613;
	private static global::System.Int32 __r200700130;
	private static global::System.Int32 __r11636323;
	private static global::System.Int32 __r1580108254;
	private static global::System.Int32 __r1472847592;
	private static global::System.Int32 __r104904333;
	private static global::System.Int32 __r21862358;
	private static global::System.Int32 __r1762233082;
	private static global::System.Int32 __r486476699;
	private static global::System.Int32 __r1372941016;
	private static global::System.Single __r2105381989;
	private static global::System.Int32 __r1150794566;
	private static global::System.Boolean __r884493811;
	private static global::System.Single __r2079882080;
	private static global::Terraria.Audio.LegacySoundStyle __r1786865095;
	private static global::Terraria.UI.ItemTooltip __r1231273576;
	private static global::System.Int32 __r1778661847;
	private static global::System.Single __r273962492;
	private static global::System.Int32 __r1858539719;
	private static global::System.Int32 __r729329488;
	private static global::System.Int32 __r1291962419;
	private static global::System.Int32 __r1746166835;
	private static global::System.Int32 __r1232885584;
	private static global::System.Int32 __r152098049;
	private static global::System.Byte __r2023903379;
}
public unsafe struct Projectile : global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalProjectile>, global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Projectile __v;
	internal tml::Terraria.Projectile __Tml => __v;
	public Projectile(tml::Terraria.Projectile v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Projectile(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_OnHit GetSource_OnHit(global::Terraria.Entity victim, global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromAI(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_DropAsItem(global::System.String context) { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent GetSource_FromThisOwned(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_FromThis(global::System.String context) { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetSource_Death(global::System.String context) { return default!; }
	public static global::System.Int32 NewProjectile(global::Terraria.DataStructures.IEntitySource spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::System.Int32 NewProjectile(global::Terraria.DataStructures.IEntitySource spawnSource, global::System.Single X, global::System.Single Y, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::System.Int32 NewProjectile(global::BunnyLoader.Compatibility.DataStructures.IEntitySource spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::System.Int32 NewProjectile(global::BunnyLoader.Compatibility.DataStructures.IEntitySource spawnSource, global::System.Single X, global::System.Single Y, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::System.Int32 NewProjectile<M0>(M0 spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static global::System.Int32 NewProjectile<M0>(M0 spawnSource, global::System.Single X, global::System.Single Y, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static global::Terraria.Projectile NewProjectileDirect(global::BunnyLoader.Compatibility.DataStructures.IEntitySource spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::Terraria.Projectile NewProjectileDirect(global::Terraria.DataStructures.IEntitySource spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) { return default!; }
	public static global::Terraria.Projectile NewProjectileDirect<M0>(M0 spawnSource, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public ref global::System.Single get_minionSlots() { return ref __r620938251; }
	public void Minion_FindTargetInRange(global::System.Int32 startAttackRange, ref global::System.Int32 attackTarget, global::System.Boolean skipIfCannotHitWithOwnBody) { }
	public global::System.Boolean get_IsMinionOrSentryRelated() { return default!; }
	public global::System.Boolean get_ContinuouslyUpdateDamageStats() { return default!; }
	public void set_ContinuouslyUpdateDamageStats(global::System.Boolean @value) { }
	public void set_OriginalCritChance(global::System.Int32 @value) { }
	public global::System.Int32 get_CritChance() { return default!; }
	public void set_CritChance(global::System.Int32 @value) { }
	public global::System.Int32 get_ArmorPenetration() { return default!; }
	public void set_ArmorPenetration(global::System.Int32 @value) { }
	public void set_OriginalArmorPenetration(global::System.Int32 @value) { }
	public void CloneDefaults(global::System.Int32 typeToClone) { }
	public M0 GetGlobalProjectile<M0>() where M0 : tml::Terraria.ModLoader.GlobalProjectile { return __v.GetGlobalProjectile<M0>(); }
	public global::System.Boolean TryGetGlobalProjectile<M0>(out M0 result) where M0 : tml::Terraria.ModLoader.GlobalProjectile { return __v.TryGetGlobalProjectile<M0>(out result); }
	public global::Terraria.ModLoader.ModProjectile get_ModProjectile() { return default!; }
	public global::Terraria.ModLoader.DamageClass get_DamageType() { return default!; }
	public void set_DamageType(global::Terraria.ModLoader.DamageClass @value) { __v.DamageType = @value; }
	public global::System.Boolean CountsAsClass<M0>() where M0 : tml::Terraria.ModLoader.DamageClass { return default!; }
	public global::System.Boolean CountsAsClass(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public ref global::Terraria.WhipSettings get_WhipSettings() { return ref __r1184519463; }
	public static void FillWhipControlPoints(global::Terraria.Projectile proj, global::System.Collections.Generic.List<global::Microsoft.Xna.Framework.Vector2> controlPoints, global::Terraria.Player owner, global::System.Boolean getActualCollisionPoints, global::System.Int32 frameOffset) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Terraria.Projectile a, global::Terraria.Projectile b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.Projectile a, global::Terraria.Projectile b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Projectile v) { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public static global::Terraria.Projectile op_Explicit(global::Terraria.Entity v) { return default!; }
	public static global::Terraria.Projectile op_Explicit(global::Terraria.IEntitySourceTarget v) { return default!; }
	public static ref global::BunnyLoader.Interop.GameArray2D<global::System.UInt32> get_perIDStaticNPCImmunity() { return ref __r290997614; }
	public ref global::System.Boolean get_active() { return ref __r1386820557; }
	public ref global::System.Boolean get_arrow() { return ref __r503049561; }
	public ref global::System.Int32 get_numHits() { return ref __r627684138; }
	public ref global::System.Boolean get_bobber() { return ref __r1042010422; }
	public ref global::System.Boolean get_netImportant() { return ref __r241339255; }
	public ref global::System.Boolean get_noDropItem() { return ref __r1288088131; }
	public ref global::System.Boolean get_counterweight() { return ref __r1613232621; }
	public ref global::System.Single get_scale() { return ref __r2047507402; }
	public ref global::System.Single get_rotation() { return ref __r275647039; }
	public ref global::System.Int32 get_type() { return ref __r922719833; }
	public ref global::System.Int32 get_alpha() { return ref __r693994355; }
	public ref global::System.Boolean get_sentry() { return ref __r1631094908; }
	public ref global::System.Int32 get_owner() { return ref __r488432914; }
	public ref global::Float_FixedArray_3 get_ai() { return ref __r1310260739; }
	public ref global::Float_FixedArray_3 get_localAI() { return ref __r410955386; }
	public ref global::System.Single get_gfxOffY() { return ref __r283268915; }
	public ref global::System.Single get_stepSpeed() { return ref __r2062535925; }
	public ref global::System.Int32 get_aiStyle() { return ref __r1005134683; }
	public ref global::System.Int32 get_timeLeft() { return ref __r647549168; }
	public ref global::System.Int32 get_soundDelay() { return ref __r131324445; }
	public ref global::System.Int32 get_damage() { return ref __r58137347; }
	public ref global::System.Int32 get_originalDamage() { return ref __r1789726595; }
	public ref global::System.Int32 get_spriteDirection() { return ref __r1369479109; }
	public ref global::System.Boolean get_hostile() { return ref __r1518567705; }
	public ref global::System.Single get_knockBack() { return ref __r1464557078; }
	public ref global::System.Boolean get_friendly() { return ref __v.friendly; }
	public ref global::System.Int32 get_penetrate() { return ref __v.penetrate; }
	public ref global::DictionaryIntArray get_localNPCImmunity() { return ref __r820372569; }
	public ref global::System.Boolean get_usesLocalNPCImmunity() { return ref __v.usesLocalNPCImmunity; }
	public ref global::System.Boolean get_usesIDStaticNPCImmunity() { return ref __r818236808; }
	public ref global::System.Boolean get_appliesImmunityTimeOnSingleHits() { return ref __r759874866; }
	public ref global::System.Int32 get_maxPenetrate() { return ref __r1657124154; }
	public ref global::Terraria.DataStructures.ProjectileKey get_key() { return ref __r1858918492; }
	public ref global::System.Single get_light() { return ref __r1113737298; }
	public ref global::System.Boolean get_netUpdate() { return ref __r1221643689; }
	public ref global::System.Int32 get_netSpam() { return ref __r668430869; }
	public ref global::Vector2_DynamicArray_120 get_oldPos() { return ref __r2094337938; }
	public ref global::Float_DynamicArray_120 get_oldRot() { return ref __r1086431052; }
	public ref global::Int_DynamicArray_120 get_oldSpriteDirection() { return ref __r1352987158; }
	public ref global::System.Boolean get_minion() { return ref __r693797329; }
	public ref global::System.Int32 get_minionPos() { return ref __r127161033; }
	public ref global::System.Boolean get_tileCollide() { return ref __v.tileCollide; }
	public ref global::System.Int32 get_extraUpdates() { return ref __r2087381204; }
	public ref global::System.Boolean get_stopsDealingDamageAfterPenetrateHits() { return ref __r1017925679; }
	public ref global::System.Int32 get_numUpdates() { return ref __r1882726541; }
	public ref global::System.Boolean get_ignoreWater() { return ref __r114219253; }
	public ref global::System.Int32 get_drawLayer() { return ref __r1661437164; }
	public ref global::System.Boolean get_hide() { return ref __r1724728909; }
	public ref global::System.Boolean get_ownerHitCheck() { return ref __r1881235819; }
	public ref global::System.Boolean get_magic() { return ref __r1820099619; }
	public ref global::System.Boolean get_coldDamage() { return ref __r1690485411; }
	public ref global::System.Boolean get_noEnchantments() { return ref __r1232611932; }
	public ref global::System.Boolean get_noEnchantmentVisuals() { return ref __r1241411013; }
	public ref global::System.Boolean get_trap() { return ref __r942795219; }
	public ref global::System.Boolean get_npcProj() { return ref __r846185108; }
	public ref global::System.Boolean get_originatedFromActivableTile() { return ref __r1911081812; }
	public ref global::System.Int32 get_frameCounter() { return ref __r454292494; }
	public ref global::System.Int32 get_frame() { return ref __r1163974976; }
	public ref global::System.Int32 get_localNPCHitCooldown() { return ref __v.localNPCHitCooldown; }
	public ref global::System.Int32 get_idStaticNPCHitCooldown() { return ref __r980515068; }
	public ref global::System.Int32 get_whoAmI() { return ref __r887919677; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r640899684; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r287815298; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldPosition() { return ref __r1562762627; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_oldVelocity() { return ref __r440386625; }
	public ref global::System.Int32 get_direction() { return ref __r2122658326; }
	public ref global::System.Int32 get_width() { return ref __v.width; }
	public ref global::System.Int32 get_height() { return ref __v.height; }
	public ref global::System.Boolean get_wet() { return ref __r600881854; }
	public ref global::System.Boolean get_honeyWet() { return ref __r2073852471; }
	public ref global::System.Boolean get_lavaWet() { return ref __r343269603; }
	public global::System.String get_Name() { return default!; }
	public global::System.Single get_Opacity() { return default!; }
	public void set_Opacity(global::System.Single @value) { }
	public global::System.Int32 get_MaxUpdates() { return default!; }
	public void set_MaxUpdates(global::System.Int32 @value) { }
	public ref readonly global::Terraria.NPC get_OwnerMinionAttackTargetNPC() { return ref __r2027920051; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public void set_Center(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Left() { return default!; }
	public void set_Left(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Right() { return default!; }
	public void set_Right(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Top() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_TopLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_TopRight() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Bottom() { return default!; }
	public void set_Bottom(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomLeft() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_BottomRight() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Size() { return default!; }
	public void set_Size(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Rectangle get_Hitbox() { return default!; }
	public void set_Hitbox(global::Microsoft.Xna.Framework.Rectangle @value) { }
	public void SetDefaults(global::System.Int32 Type) { }
	public void DefaultToSpray() { }
	public void DefaultToWhip() { }
	public void ApplyStatsFromSource(global::Terraria.DataStructures.IEntitySource spawnSource) { }
	public void Damage() { }
	public global::System.Boolean Colliding(global::Microsoft.Xna.Framework.Rectangle myRect, global::Microsoft.Xna.Framework.Rectangle targetRect) { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle getRect() { return default!; }
	public void EmitEnchantmentVisualsAt(global::Microsoft.Xna.Framework.Vector2 boxPosition, global::System.Int32 boxWidth, global::System.Int32 boxHeight) { }
	public void FishingCheck() { }
	public global::System.Boolean CanBeReflected() { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetItemSource_DropAsItem() { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetItemSource_FromThis() { return default!; }
	public global::Terraria.DataStructures.IEntitySource GetProjectileSource_OnHit(global::Terraria.Entity victim, global::System.Int32 projectileSourceId) { return default!; }
	public void Resize(global::System.Int32 newWidth, global::System.Int32 newHeight) { }
	public void ResetLocalNPCHitImmunity() { }
	public global::Terraria.NPC FindTargetWithinRange(global::System.Single maxRange, global::System.Boolean checkCanHit) { return default!; }
	public global::System.Int32 FindTargetWithLineOfSight(global::System.Single maxRange, global::BunnyLoader.Interop.GameObject ignoreTargets) { return default!; }
	public static void FillWhipControlPoints(global::Terraria.Projectile proj, global::BunnyLoader.Interop.GameObject controlPoints, global::Terraria.Player owner, global::System.Boolean getActualCollisionPoints, global::System.Int32 frameOffset) { }
	public static void GetWhipSettings(global::Terraria.Projectile proj, out global::System.Single timeToFlyOut, out global::System.Int32 segments, out global::System.Single rangeMultiplier) { timeToFlyOut = default!; segments = default!; rangeMultiplier = default!; }
	public global::System.Boolean IsInRangeOfMeOrMyOwner(global::Terraria.Entity entity, global::System.Single maxDistance, out global::System.Single myDistance, out global::System.Single playerDistance, out global::System.Boolean closerIsMe) { myDistance = default!; playerDistance = default!; closerIsMe = default!; return default!; }
	public void CreateImpactExplosion(global::System.Int32 dustAmountMultiplier, global::Microsoft.Xna.Framework.Vector2 explosionOrigin, ref global::Microsoft.Xna.Framework.Point scanAreaStart, ref global::Microsoft.Xna.Framework.Point scanAreaEnd, global::System.Int32 explosionRange, out global::System.Boolean causedShockwaves) { causedShockwaves = default!; }
	public void CreateImpactExplosion2_FlailTileCollision(global::Microsoft.Xna.Framework.Vector2 explosionOrigin, global::System.Boolean causedShockwaves, global::Microsoft.Xna.Framework.Vector2 velocityBeforeCollision) { }
	public void Kill() { }
	public global::Microsoft.Xna.Framework.Graphics.Color GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color newColor) { return default!; }
	public global::System.Single AngleTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::System.Single AngleFrom(global::Microsoft.Xna.Framework.Vector2 Source) { return default!; }
	public global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::System.Single DistanceSQ(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionTo(global::Microsoft.Xna.Framework.Vector2 Destination) { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 DirectionFrom(global::Microsoft.Xna.Framework.Vector2 Source) { return default!; }
	public global::System.Boolean WithinRange(global::Microsoft.Xna.Framework.Vector2 Target, global::System.Single MaxRange) { return default!; }
	public static global::Terraria.Projectile New() { return default!; }
	global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.GlobalProjectile> global::Terraria.ModLoader.IEntityWithGlobals<global::Terraria.ModLoader.GlobalProjectile>.get_EntityGlobals() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Single __r620938251;
	private static global::Terraria.WhipSettings __r1184519463;
	private static global::BunnyLoader.Interop.GameArray2D<global::System.UInt32> __r290997614;
	private static global::System.Boolean __r1386820557;
	private static global::System.Boolean __r503049561;
	private static global::System.Int32 __r627684138;
	private static global::System.Boolean __r1042010422;
	private static global::System.Boolean __r241339255;
	private static global::System.Boolean __r1288088131;
	private static global::System.Boolean __r1613232621;
	private static global::System.Single __r2047507402;
	private static global::System.Single __r275647039;
	private static global::System.Int32 __r922719833;
	private static global::System.Int32 __r693994355;
	private static global::System.Boolean __r1631094908;
	private static global::System.Int32 __r488432914;
	private static global::Float_FixedArray_3 __r1310260739;
	private static global::Float_FixedArray_3 __r410955386;
	private static global::System.Single __r283268915;
	private static global::System.Single __r2062535925;
	private static global::System.Int32 __r1005134683;
	private static global::System.Int32 __r647549168;
	private static global::System.Int32 __r131324445;
	private static global::System.Int32 __r58137347;
	private static global::System.Int32 __r1789726595;
	private static global::System.Int32 __r1369479109;
	private static global::System.Boolean __r1518567705;
	private static global::System.Single __r1464557078;
	private static global::System.Boolean __r404648150;
	private static global::System.Int32 __r1178344905;
	private static global::DictionaryIntArray __r820372569;
	private static global::System.Boolean __r304953758;
	private static global::System.Boolean __r818236808;
	private static global::System.Boolean __r759874866;
	private static global::System.Int32 __r1657124154;
	private static global::Terraria.DataStructures.ProjectileKey __r1858918492;
	private static global::System.Single __r1113737298;
	private static global::System.Boolean __r1221643689;
	private static global::System.Int32 __r668430869;
	private static global::Vector2_DynamicArray_120 __r2094337938;
	private static global::Float_DynamicArray_120 __r1086431052;
	private static global::Int_DynamicArray_120 __r1352987158;
	private static global::System.Boolean __r693797329;
	private static global::System.Int32 __r127161033;
	private static global::System.Boolean __r289669658;
	private static global::System.Int32 __r2087381204;
	private static global::System.Boolean __r1017925679;
	private static global::System.Int32 __r1882726541;
	private static global::System.Boolean __r114219253;
	private static global::System.Int32 __r1661437164;
	private static global::System.Boolean __r1724728909;
	private static global::System.Boolean __r1881235819;
	private static global::System.Boolean __r1820099619;
	private static global::System.Boolean __r1690485411;
	private static global::System.Boolean __r1232611932;
	private static global::System.Boolean __r1241411013;
	private static global::System.Boolean __r942795219;
	private static global::System.Boolean __r846185108;
	private static global::System.Boolean __r1911081812;
	private static global::System.Int32 __r454292494;
	private static global::System.Int32 __r1163974976;
	private static global::System.Int32 __r2069088672;
	private static global::System.Int32 __r980515068;
	private static global::System.Int32 __r887919677;
	private static global::Microsoft.Xna.Framework.Vector2 __r640899684;
	private static global::Microsoft.Xna.Framework.Vector2 __r287815298;
	private static global::Microsoft.Xna.Framework.Vector2 __r1562762627;
	private static global::Microsoft.Xna.Framework.Vector2 __r440386625;
	private static global::System.Int32 __r2122658326;
	private static global::System.Int32 __r1131576470;
	private static global::System.Int32 __r1432392025;
	private static global::System.Boolean __r600881854;
	private static global::System.Boolean __r2073852471;
	private static global::System.Boolean __r343269603;
	private static global::Terraria.NPC __r2027920051;
}
public unsafe struct TileReadState {
	public readonly global::System.UInt16 Type;
	public readonly global::System.UInt16 Wall;
	public readonly global::System.Int16 FrameX;
	public readonly global::System.Int16 FrameY;
	public readonly global::System.Int16 Header;
	public readonly global::System.Byte Liquid;
	public readonly global::System.Byte Header1;
	public readonly global::System.Byte Header2;
	public readonly global::System.Byte Header3;
	public global::System.Boolean get_Active() { return default!; }
}
public unsafe struct TileData : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct TileDataPointers {
		public global::System.Int32 maxX;
		public global::System.Int32 maxY;
		public global::System.IntPtr searchUID;
		public global::System.IntPtr wall;
		public global::System.IntPtr liquid;
		public global::System.IntPtr palette;
		public global::System.IntPtr type;
		public global::System.IntPtr sHeader;
		public global::System.IntPtr frameX;
		public global::System.IntPtr frameY;
		public global::System.IntPtr bHeader;
		public global::System.IntPtr bHeader2;
		public global::System.IntPtr bHeader3;
	}
	public TileData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Terraria.Tile get_Item(global::Microsoft.Xna.Framework.Point point) { return ref __r1967830672; }
	public global::System.Int32 get_Width() { return default!; }
	public global::System.Int32 get_Height() { return default!; }
	public ref global::Terraria.Tile get_Item(global::System.Int32 x, global::System.Int32 y) { return ref __r290290867; }
	public global::System.Boolean TryReadStates(global::System.Int32 x, global::System.Int32 y, global::System.Int32 width, global::System.Int32 height, global::System.Span<global::Terraria.TileReadState> destination) { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Inequality(global::Terraria.TileData a, global::Terraria.TileData b) { return default!; }
	public ref global::System.Int32 get__width() { return ref __r321934511; }
	public ref global::System.Int32 get__height() { return ref __r381834468; }
	public ref global::System.IntPtr get_memorybuffer() { return ref __r380297578; }
	public ref global::System.Int64 get_actualBufferSize() { return ref __r1242267246; }
	public static ref global::System.IntPtr get_TileLookup() { return ref __r277523950; }
	public static ref global::System.IntPtr get_TileType() { return ref __r1485836514; }
	public static ref global::System.IntPtr get_TileSHeader() { return ref __r1701064447; }
	public static ref global::System.IntPtr get_TileLiquid() { return ref __r377362865; }
	public static ref global::System.IntPtr get_TileBHeader() { return ref __r522740035; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Tile __r1967830672;
	private static global::Terraria.Tile __r290290867;
	private static global::System.Int32 __r321934511;
	private static global::System.Int32 __r381834468;
	private static global::System.IntPtr __r380297578;
	private static global::System.Int64 __r1242267246;
	private static global::System.IntPtr __r277523950;
	private static global::System.IntPtr __r1485836514;
	private static global::System.IntPtr __r1701064447;
	private static global::System.IntPtr __r377362865;
	private static global::System.IntPtr __r522740035;
}
public unsafe class Utils {
	public unsafe delegate void ManagedLaserFraming(global::System.Int32 stage, out global::System.Single distanceCovered, out global::Microsoft.Xna.Framework.Rectangle frame, out global::Microsoft.Xna.Framework.Vector2 origin, out global::Microsoft.Xna.Framework.Graphics.Color color);
	public unsafe struct LaserLineFraming : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Utils.LaserLineFraming __v;
		internal tml::Terraria.Utils.LaserLineFraming __Tml => __v;
		public LaserLineFraming(tml::Terraria.Utils.LaserLineFraming v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public LaserLineFraming(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct RandomTeleportationAttemptSettings : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Utils.RandomTeleportationAttemptSettings __v;
		internal tml::Terraria.Utils.RandomTeleportationAttemptSettings __Tml => __v;
		public RandomTeleportationAttemptSettings(tml::Terraria.Utils.RandomTeleportationAttemptSettings v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public RandomTeleportationAttemptSettings(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public ref global::Microsoft.Xna.Framework.Vector2 get_teleporteeSize() { return ref __r2027559170; }
		public ref global::Microsoft.Xna.Framework.Vector2 get_teleporteeVelocity() { return ref __r1289083138; }
		public ref global::System.Single get_teleporteeGravityDirection() { return ref __r1201313810; }
		public ref global::System.Boolean get_mostlySolidFloor() { return ref __r565515379; }
		public ref global::System.Boolean get_avoidLava() { return ref __r84121948; }
		public ref global::System.Boolean get_avoidAnyLiquid() { return ref __r873313397; }
		public ref global::System.Boolean get_avoidHurtTiles() { return ref __r963776345; }
		public ref global::System.Boolean get_avoidWalls() { return ref __r2111969431; }
		public ref global::System.Int32 get_attemptsBeforeGivingUp() { return ref __r1880190467; }
		public ref global::System.Int32 get_maximumFallDistanceFromOrignalPoint() { return ref __r40526778; }
		public static global::Terraria.Utils.RandomTeleportationAttemptSettings New() { return default!; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::Microsoft.Xna.Framework.Vector2 __r2027559170;
		private static global::Microsoft.Xna.Framework.Vector2 __r1289083138;
		private static global::System.Single __r1201313810;
		private static global::System.Boolean __r565515379;
		private static global::System.Boolean __r84121948;
		private static global::System.Boolean __r873313397;
		private static global::System.Boolean __r963776345;
		private static global::System.Boolean __r2111969431;
		private static global::System.Int32 __r1880190467;
		private static global::System.Int32 __r40526778;
	}
	public unsafe struct TileActionAttempt : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Utils.TileActionAttempt __v;
		internal tml::Terraria.Utils.TileActionAttempt __Tml => __v;
		public TileActionAttempt(tml::Terraria.Utils.TileActionAttempt v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public TileActionAttempt(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public static global::Microsoft.Xna.Framework.Vector2 Size(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> asset) { return default!; }
	public static global::System.Int64 CoinsCount(out global::System.Boolean overFlowing, global::BunnyLoader.Interop.GameArray<global::Terraria.Item> inv, global::BunnyLoader.Interop.GameArray<global::System.Int32> ignoreSlots) { overFlowing = default!; return default!; }
	public static void DrawLaser(global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::Microsoft.Xna.Framework.Vector2 scale, global::Terraria.Utils.ManagedLaserFraming framing) { }
	public static global::System.Boolean PlotTileArea(global::System.Int32 x, global::System.Int32 y, global::System.Func<global::System.Int32, global::System.Int32, global::System.Boolean> plot) { return default!; }
	public static global::System.Boolean NextBool(global::Terraria.Utilities.UnifiedRandom random, global::System.Int32 consequent) { return default!; }
	public static M0 NextFromList<M0>(global::Terraria.Utilities.UnifiedRandom random, M0[] list) { return default!; }
	public static M0 SelectRandom<M0>(global::Terraria.Utilities.UnifiedRandom random, M0[] choices) { return default!; }
	public static M0 SelectRandom<M0>(global::BunnyLoader.Compatibility.Utilities.UnifiedRandom random, M0[] choices) { return default!; }
	public static global::System.Boolean IndexInRange<M0>(M0[] values, global::System.Int32 index) { return tml::Terraria.Utils.IndexInRange<M0>(values, index); }
	public static global::System.Boolean IndexInRange<M0>(global::System.Collections.Generic.List<M0> values, global::System.Int32 index) { return tml::Terraria.Utils.IndexInRange<M0>(values, index); }
	public static global::System.Boolean IndexInRange<M0>(global::BunnyLoader.Interop.GameArray<M0> values, global::System.Int32 index) where M0 : struct { return default!; }
	public static void Swap<M0>(ref M0 t1, ref M0 t2) { }
	public static M0 Clamp<M0>(M0 @value, M0 min, M0 max) where M0 : global::System.IComparable<M0> { return tml::Terraria.Utils.Clamp<M0>(@value, min, max); }
	public static global::System.Double Lerp(global::System.Double value1, global::System.Double value2, global::System.Double amount) { return tml::Terraria.Utils.Lerp(value1, value2, amount); }
	public static global::System.Single SmoothStep(global::System.Single min, global::System.Single max, global::System.Single x) { return tml::Terraria.Utils.SmoothStep(min, max, x); }
	public static global::System.Double SmoothStep(global::System.Double min, global::System.Double max, global::System.Double x) { return tml::Terraria.Utils.SmoothStep(min, max, x); }
	public static global::System.Single WrappedLerp(global::System.Single value1, global::System.Single value2, global::System.Single percent) { return tml::Terraria.Utils.WrappedLerp(value1, value2, percent); }
	public static global::System.Single GetLerpValue(global::System.Single @from, global::System.Single to, global::System.Single t, global::System.Boolean clamped) { return tml::Terraria.Utils.GetLerpValue(@from, to, t, clamped); }
	public static global::System.Single Remap(global::System.Single fromValue, global::System.Single fromMin, global::System.Single fromMax, global::System.Single toMin, global::System.Single toMax, global::System.Boolean clamped) { return tml::Terraria.Utils.Remap(fromValue, fromMin, fromMax, toMin, toMax, clamped); }
	public static global::System.Double Remap(global::System.Double fromValue, global::System.Double fromMin, global::System.Double fromMax, global::System.Double toMin, global::System.Double toMax, global::System.Boolean clamped) { return tml::Terraria.Utils.Remap(fromValue, fromMin, fromMax, toMin, toMax, clamped); }
	public static global::Microsoft.Xna.Framework.Vector2 CheckForGoodTeleportationSpot(ref global::System.Boolean canSpawn, global::System.Int32 teleportStartX, global::System.Int32 teleportRangeX, global::System.Int32 teleportStartY, global::System.Int32 teleportRangeY, global::Terraria.Utils.RandomTeleportationAttemptSettings settings) { return default!; }
	public static global::System.Double GetLerpValue(global::System.Double @from, global::System.Double to, global::System.Double t, global::System.Boolean clamped) { return tml::Terraria.Utils.GetLerpValue(@from, to, t, clamped); }
	public static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameString> WordwrapString(global::System.String text, global::Microsoft.Xna.Framework.Graphics.SpriteFont font, global::System.Int32 maxWidth, global::System.Int32 maxLines, out global::System.Int32 lineAmount) { lineAmount = default!; return default!; }
	public static global::Microsoft.Xna.Framework.Rectangle CenteredRectangle(global::Microsoft.Xna.Framework.Vector2 center, global::Microsoft.Xna.Framework.Vector2 size) { return default!; }
	public static global::Microsoft.Xna.Framework.Rectangle CenteredRectangle(global::Microsoft.Xna.Framework.Point center, global::Microsoft.Xna.Framework.Point size) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Vector2FromElipse(global::Microsoft.Xna.Framework.Vector2 angleVector, global::Microsoft.Xna.Framework.Vector2 elipseSizes) { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::System.Int32> CoinsSplit(global::System.Int64 count) { return default!; }
	public static void PoofOfSmoke(global::Microsoft.Xna.Framework.Vector2 position) { }
	public static global::Microsoft.Xna.Framework.Vector2 ToScreenPosition(global::Microsoft.Xna.Framework.Vector2 worldPosition) { return default!; }
	public static global::System.Single NextFloat(global::Terraria.Utilities.UnifiedRandom r) { return default!; }
	public static global::System.Single NextFloatDirection(global::Terraria.Utilities.UnifiedRandom r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 NextVector2Square(global::Terraria.Utilities.UnifiedRandom r, global::System.Single min, global::System.Single max) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 NextVector2FromRectangle(global::Terraria.Utilities.UnifiedRandom r, global::Microsoft.Xna.Framework.Rectangle rect) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 NextVector2Unit(global::Terraria.Utilities.UnifiedRandom r, global::System.Single startRotation, global::System.Single rotationRange) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 NextVector2Circular(global::Terraria.Utilities.UnifiedRandom r, global::System.Single circleHalfWidth, global::System.Single circleHalfHeight) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 NextVector2CircularEdge(global::Terraria.Utilities.UnifiedRandom r, global::System.Single circleHalfWidth, global::System.Single circleHalfHeight) { return default!; }
	public static global::System.Int32 Width(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> asset) { return default!; }
	public static global::System.Int32 Height(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> asset) { return default!; }
	public static global::Microsoft.Xna.Framework.Rectangle Frame(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> tex, global::System.Int32 horizontalFrames, global::System.Int32 verticalFrames, global::System.Int32 frameX, global::System.Int32 frameY, global::System.Int32 sizeOffsetX, global::System.Int32 sizeOffsetY) { return default!; }
	public static global::Microsoft.Xna.Framework.Rectangle Frame(global::Microsoft.Xna.Framework.Graphics.Texture2D tex, global::System.Int32 horizontalFrames, global::System.Int32 verticalFrames, global::System.Int32 frameX, global::System.Int32 frameY, global::System.Int32 sizeOffsetX, global::System.Int32 sizeOffsetY) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Size(global::Microsoft.Xna.Framework.Graphics.Texture2D tex) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Left(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Right(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Top(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Bottom(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 TopLeft(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 TopRight(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 BottomLeft(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 BottomRight(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Center(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Size(global::Microsoft.Xna.Framework.Rectangle r) { return default!; }
	public static global::System.Single Distance(global::Microsoft.Xna.Framework.Rectangle r, global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public static global::System.Double Distance(global::Microsoft.Xna.Framework.Rectangle r, global::ReLogic.Utilities.Vector2D point) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ClosestPointInRect(global::Microsoft.Xna.Framework.Rectangle r, global::Microsoft.Xna.Framework.Vector2 point) { return default!; }
	public static global::System.Boolean IntersectsConeFastInaccurate(global::Microsoft.Xna.Framework.Rectangle targetRect, global::Microsoft.Xna.Framework.Vector2 coneCenter, global::System.Single coneLength, global::System.Single coneRotation, global::System.Single maximumAngle) { return default!; }
	public static global::System.Boolean IntersectsConeSlowMoreAccurate(global::Microsoft.Xna.Framework.Rectangle targetRect, global::Microsoft.Xna.Framework.Vector2 coneCenter, global::System.Single coneLength, global::System.Single coneRotation, global::System.Single maximumAngle) { return default!; }
	public static global::System.Single ToRotation(global::Microsoft.Xna.Framework.Vector2 v) { return default!; }
	public static global::System.Double ToRotation(global::ReLogic.Utilities.Vector2D v) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToRotationVector2(global::System.Single f) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 RotatedBy(global::Microsoft.Xna.Framework.Vector2 spinningpoint, global::System.Double radians, global::Microsoft.Xna.Framework.Vector2 center) { return default!; }
	public static global::ReLogic.Utilities.Vector2D RotatedBy(global::ReLogic.Utilities.Vector2D spinningpoint, global::System.Double radians, global::ReLogic.Utilities.Vector2D center) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 RotatedByRandom(global::Microsoft.Xna.Framework.Vector2 spinninpoint, global::System.Double maxRadians) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Floor(global::Microsoft.Xna.Framework.Vector2 vec) { return default!; }
	public static global::System.Boolean HasNaNs(global::Microsoft.Xna.Framework.Vector2 vec) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToVector2(global::Microsoft.Xna.Framework.Point p) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToVector2(global::Terraria.DataStructures.Point16 p) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToWorldCoordinates(global::Microsoft.Xna.Framework.Point p, global::System.Single autoAddX, global::System.Single autoAddY) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToWorldCoordinates(global::Terraria.DataStructures.Point16 p, global::System.Single autoAddX, global::System.Single autoAddY) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 MoveTowards(global::Microsoft.Xna.Framework.Vector2 currentPosition, global::Microsoft.Xna.Framework.Vector2 targetPosition, global::System.Single maxAmountAllowedToMove) { return default!; }
	public static global::System.Single MoveTowards(global::System.Single original, global::System.Single target, global::System.Single amount) { return tml::Terraria.Utils.MoveTowards(original, target, amount); }
	public static global::Microsoft.Xna.Framework.Point ToTileCoordinates(global::Microsoft.Xna.Framework.Vector2 vec) { return default!; }
	public static global::Microsoft.Xna.Framework.Point ToTileCoordinates(global::ReLogic.Utilities.Vector2D vec) { return default!; }
	public static global::Microsoft.Xna.Framework.Point ToPoint(global::Microsoft.Xna.Framework.Vector2 v) { return default!; }
	public static global::Microsoft.Xna.Framework.Point ToPoint(global::ReLogic.Utilities.Vector2D v) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ToVector2(global::ReLogic.Utilities.Vector2D v) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 SafeNormalize(global::Microsoft.Xna.Framework.Vector2 v, global::Microsoft.Xna.Framework.Vector2 defaultValue) { return default!; }
	public static global::ReLogic.Utilities.Vector2D SafeNormalize(global::ReLogic.Utilities.Vector2D v, global::ReLogic.Utilities.Vector2D defaultValue) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 RotateRandom(global::Microsoft.Xna.Framework.Vector2 spinninpoint, global::System.Double maxRadians) { return default!; }
	public static global::System.Single AngleTo(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target) { return default!; }
	public static global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target) { return default!; }
	public static global::System.Double Distance(global::ReLogic.Utilities.Vector2D Origin, global::ReLogic.Utilities.Vector2D Target) { return default!; }
	public static global::System.Single DistanceSQ(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 DirectionTo(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 DirectionFrom(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target) { return default!; }
	public static global::System.Boolean WithinRange(global::Microsoft.Xna.Framework.Vector2 Origin, global::Microsoft.Xna.Framework.Vector2 Target, global::System.Single MaxRange) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 XY(global::Microsoft.Xna.Framework.Vector4 vec) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 ZW(global::Microsoft.Xna.Framework.Vector4 vec) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color MultiplyRGB(global::Microsoft.Xna.Framework.Graphics.Color firstColor, global::Microsoft.Xna.Framework.Graphics.Color secondColor) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color MultiplyRGBA(global::Microsoft.Xna.Framework.Graphics.Color firstColor, global::Microsoft.Xna.Framework.Graphics.Color secondColor) { return default!; }
	public static global::System.String Hex3(global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public static global::System.Int32 ToDirectionInt(global::System.Boolean @value) { return tml::Terraria.Utils.ToDirectionInt(@value); }
	public static global::System.Int32 ToInt(global::System.Boolean @value) { return tml::Terraria.Utils.ToInt(@value); }
	public static global::System.Single AngleLerp(global::System.Single curAngle, global::System.Single targetAngle, global::System.Single amount) { return tml::Terraria.Utils.AngleLerp(curAngle, targetAngle, amount); }
	public static global::System.Single AngleTowards(global::System.Single curAngle, global::System.Single targetAngle, global::System.Single maxChange) { return tml::Terraria.Utils.AngleTowards(curAngle, targetAngle, maxChange); }
	public static global::System.Boolean PressingShift(global::Microsoft.Xna.Framework.Input.KeyboardState kb) { return default!; }
	public static global::System.Boolean PlotLine(global::Terraria.DataStructures.Point16 p0, global::Terraria.DataStructures.Point16 p1, global::Terraria.Utils.TileActionAttempt plot, global::System.Boolean jump) { return default!; }
	public static global::System.Boolean PlotLine(global::Terraria.DataStructures.Point16 p0, global::Terraria.DataStructures.Point16 p1, global::System.Func<global::System.Int32, global::System.Int32, global::System.Boolean> plot, global::System.Boolean jump) { return default!; }
	public static global::System.Boolean PlotLine(global::Microsoft.Xna.Framework.Point p0, global::Microsoft.Xna.Framework.Point p1, global::Terraria.Utils.TileActionAttempt plot, global::System.Boolean jump) { return default!; }
	public static global::System.Boolean PlotLine(global::Microsoft.Xna.Framework.Point p0, global::Microsoft.Xna.Framework.Point p1, global::System.Func<global::System.Int32, global::System.Int32, global::System.Boolean> plot, global::System.Boolean jump) { return default!; }
	public static global::System.Int32 RandomInt(ref global::System.UInt64 seed, global::System.Int32 min, global::System.Int32 max) { return default!; }
	public static global::System.Boolean PlotTileLine(global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::System.Single width, global::Terraria.Utils.TileActionAttempt plot) { return default!; }
	public static global::System.Boolean PlotTileLine(global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::System.Single width, global::System.Func<global::System.Int32, global::System.Int32, global::System.Boolean> plot) { return default!; }
	public static global::System.Boolean PlotTileLine(global::ReLogic.Utilities.Vector2D start, global::ReLogic.Utilities.Vector2D end, global::System.Double width, global::Terraria.Utils.TileActionAttempt plot) { return default!; }
	public static global::System.Boolean PlotTileLine(global::ReLogic.Utilities.Vector2D start, global::ReLogic.Utilities.Vector2D end, global::System.Double width, global::System.Func<global::System.Int32, global::System.Int32, global::System.Boolean> plot) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 RandomVector2(global::Terraria.Utilities.UnifiedRandom random, global::System.Single min, global::System.Single max) { return default!; }
	public static void DrawBorderStringFourWay(global::Microsoft.Xna.Framework.Graphics.SpriteBatch sb, global::Microsoft.Xna.Framework.Graphics.SpriteFont font, global::System.String text, global::System.Single x, global::System.Single y, global::Microsoft.Xna.Framework.Graphics.Color textColor, global::Microsoft.Xna.Framework.Graphics.Color borderColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { }
	public static global::Microsoft.Xna.Framework.Vector2 DrawBorderString(global::Microsoft.Xna.Framework.Graphics.SpriteBatch sb, global::System.String text, global::Microsoft.Xna.Framework.Vector2 pos, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single scale, global::System.Single anchorx, global::System.Single anchory, global::System.Int32 maxCharactersDisplayed) { return default!; }
	public static void DrawInvBG(global::Microsoft.Xna.Framework.Graphics.SpriteBatch sb, global::Microsoft.Xna.Framework.Rectangle R, global::Microsoft.Xna.Framework.Graphics.Color c) { }
	public static void DrawLaser(global::Microsoft.Xna.Framework.Graphics.SpriteBatch sb, global::Microsoft.Xna.Framework.Graphics.Texture2D tex, global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::Microsoft.Xna.Framework.Vector2 scale, global::Terraria.Utils.LaserLineFraming framing) { }
	public static void DrawLine(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Point start, global::Microsoft.Xna.Framework.Point end, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public static void DrawLine(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public static M0 NextFromList<M0>(global::Terraria.Utilities.UnifiedRandom random, global::BunnyLoader.Interop.GameArray<M0> objs) where M0 : struct { return default!; }
	public static M0 SelectRandom<M0>(global::Terraria.Utilities.UnifiedRandom random, global::BunnyLoader.Interop.GameArray<M0> choices) where M0 : struct { return default!; }
}
public unsafe class On_Projectile {
	public unsafe delegate global::System.Int32 orig_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier(global::Terraria.DataStructures.IEntitySource spawnSource, global::System.Single X, global::System.Single Y, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::Terraria.NewProjectileModifier modifier);
	public unsafe delegate global::System.Int32 hook_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier(global::Terraria.On_Projectile.orig_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier orig, global::Terraria.DataStructures.IEntitySource spawnSource, global::System.Single X, global::System.Single Y, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Type, global::System.Int32 Damage, global::System.Single KnockBack, global::System.Int32 Owner, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::Terraria.NewProjectileModifier modifier);
	public unsafe delegate void orig_ghostHeal(global::Terraria.Projectile self, global::System.Int32 dmg, global::Microsoft.Xna.Framework.Vector2 Position, global::Terraria.Entity victim);
	public unsafe delegate void hook_ghostHeal(global::Terraria.On_Projectile.orig_ghostHeal orig, global::Terraria.Projectile self, global::System.Int32 dmg, global::Microsoft.Xna.Framework.Vector2 Position, global::Terraria.Entity victim);
	public unsafe delegate void orig_vampireHeal(global::Terraria.Projectile self, global::System.Int32 dmg, global::Microsoft.Xna.Framework.Vector2 Position, global::Terraria.Entity victim);
	public unsafe delegate void hook_vampireHeal(global::Terraria.On_Projectile.orig_vampireHeal orig, global::Terraria.Projectile self, global::System.Int32 dmg, global::Microsoft.Xna.Framework.Vector2 Position, global::Terraria.Entity victim);
	public unsafe delegate void orig_Damage_PVE(global::Terraria.Projectile self, ref global::Microsoft.Xna.Framework.Rectangle projRectangle, global::System.Single projectileSpecificDamageMultiplier);
	public unsafe delegate void hook_Damage_PVE(global::Terraria.On_Projectile.orig_Damage_PVE orig, global::Terraria.Projectile self, ref global::Microsoft.Xna.Framework.Rectangle projRectangle, global::System.Single projectileSpecificDamageMultiplier);
	public unsafe delegate global::System.Boolean orig_IsDamageDodgeable(global::Terraria.Projectile self);
	public unsafe delegate global::System.Boolean hook_IsDamageDodgeable(global::Terraria.On_Projectile.orig_IsDamageDodgeable orig, global::Terraria.Projectile self);
	public unsafe delegate global::System.Boolean orig_Colliding(global::Terraria.Projectile self, global::Microsoft.Xna.Framework.Rectangle myRect, global::Microsoft.Xna.Framework.Rectangle targetRect);
	public unsafe delegate global::System.Boolean hook_Colliding(global::Terraria.On_Projectile.orig_Colliding orig, global::Terraria.Projectile self, global::Microsoft.Xna.Framework.Rectangle myRect, global::Microsoft.Xna.Framework.Rectangle targetRect);
	public unsafe delegate void orig_AI_015_Flails(global::Terraria.Projectile self);
	public unsafe delegate void hook_AI_015_Flails(global::Terraria.On_Projectile.orig_AI_015_Flails orig, global::Terraria.Projectile self);
	public unsafe delegate void orig_AI_007_GrapplingHooks(global::Terraria.Projectile self);
	public unsafe delegate void hook_AI_007_GrapplingHooks(global::Terraria.On_Projectile.orig_AI_007_GrapplingHooks orig, global::Terraria.Projectile self);
	public static void add_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier(global::Terraria.On_Projectile.hook_NewProjectile_IEntitySource_float_float_float_float_int_int_float_int_float_float_float_NewProjectileModifier @value) { }
	public static void add_ghostHeal(global::Terraria.On_Projectile.hook_ghostHeal @value) { }
	public static void add_vampireHeal(global::Terraria.On_Projectile.hook_vampireHeal @value) { }
	public static void add_IsDamageDodgeable(global::Terraria.On_Projectile.hook_IsDamageDodgeable @value) { }
	public static void add_AI_015_Flails(global::Terraria.On_Projectile.hook_AI_015_Flails @value) { }
	public static void add_AI_007_GrapplingHooks(global::Terraria.On_Projectile.hook_AI_007_GrapplingHooks @value) { }
}
public unsafe class On_WaterfallManager {
	public unsafe delegate void orig_DrawWaterfall_int_int_int_float_Vector2_Rectangle_Color_SpriteEffects(global::Terraria.WaterfallManager self, global::System.Int32 waterfallType, global::System.Int32 x, global::System.Int32 y, global::System.Single opacity, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects);
	public unsafe delegate void hook_DrawWaterfall_int_int_int_float_Vector2_Rectangle_Color_SpriteEffects(global::Terraria.On_WaterfallManager.orig_DrawWaterfall_int_int_int_float_Vector2_Rectangle_Color_SpriteEffects orig, global::Terraria.WaterfallManager self, global::System.Int32 waterfallType, global::System.Int32 x, global::System.Int32 y, global::System.Single opacity, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects);
	public unsafe delegate void orig_AddLight(global::System.Int32 waterfallType, global::System.Int32 x, global::System.Int32 y);
	public unsafe delegate void hook_AddLight(global::Terraria.On_WaterfallManager.orig_AddLight orig, global::System.Int32 waterfallType, global::System.Int32 x, global::System.Int32 y);
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color orig_StylizeColor(global::System.Single alpha, global::System.Int32 maxSteps, global::System.Int32 waterfallType, global::System.Int32 y, global::System.Int32 s, global::Terraria.Tile tileCache, global::Microsoft.Xna.Framework.Graphics.Color aColor);
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color hook_StylizeColor(global::Terraria.On_WaterfallManager.orig_StylizeColor orig, global::System.Single alpha, global::System.Int32 maxSteps, global::System.Int32 waterfallType, global::System.Int32 y, global::System.Int32 s, global::Terraria.Tile tileCache, global::Microsoft.Xna.Framework.Graphics.Color aColor);
	public static void add_DrawWaterfall_int_int_int_float_Vector2_Rectangle_Color_SpriteEffects(global::Terraria.On_WaterfallManager.hook_DrawWaterfall_int_int_int_float_Vector2_Rectangle_Color_SpriteEffects @value) { }
	public static void add_AddLight(global::Terraria.On_WaterfallManager.hook_AddLight @value) { }
	public static void add_StylizeColor(global::Terraria.On_WaterfallManager.hook_StylizeColor @value) { }
}
public unsafe class On_WorldGen {
	public unsafe delegate void orig_FinaliseOnMainThread(global::BunnyLoader.Interop.GameObject threadContext);
	public unsafe delegate void hook_FinaliseOnMainThread(global::Terraria.On_WorldGen.orig_FinaliseOnMainThread orig, global::BunnyLoader.Interop.GameObject threadContext);
	public unsafe delegate global::System.Boolean orig_CloseDoor(global::System.Int32 i, global::System.Int32 j, global::System.Boolean forced);
	public unsafe delegate global::System.Boolean hook_CloseDoor(global::Terraria.On_WorldGen.orig_CloseDoor orig, global::System.Int32 i, global::System.Int32 j, global::System.Boolean forced);
	public unsafe delegate global::System.Boolean orig_OpenDoor(global::System.Int32 i, global::System.Int32 j, global::System.Int32 direction);
	public unsafe delegate global::System.Boolean hook_OpenDoor(global::Terraria.On_WorldGen.orig_OpenDoor orig, global::System.Int32 i, global::System.Int32 j, global::System.Int32 direction);
	public unsafe delegate void orig_SmashAltar(global::System.Int32 i, global::System.Int32 j);
	public unsafe delegate void hook_SmashAltar(global::Terraria.On_WorldGen.orig_SmashAltar orig, global::System.Int32 i, global::System.Int32 j);
	public static void add_FinaliseOnMainThread(global::Terraria.On_WorldGen.hook_FinaliseOnMainThread @value) { }
	public static void remove_FinaliseOnMainThread(global::Terraria.On_WorldGen.hook_FinaliseOnMainThread @value) { }
	public static void add_CloseDoor(global::Terraria.On_WorldGen.hook_CloseDoor @value) { }
	public static void add_OpenDoor(global::Terraria.On_WorldGen.hook_OpenDoor @value) { }
	public static void add_SmashAltar(global::Terraria.On_WorldGen.hook_SmashAltar @value) { }
}
public unsafe struct Chest : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Chest __v;
	internal tml::Terraria.Chest __Tml => __v;
	public Chest(tml::Terraria.Chest v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Chest(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Int32 FindChestByGuessing(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public global::System.Boolean get_IsNull() { return __v == null; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.ChestItem> get_item() { return ref __r2036558770; }
	private static global::System.Int32 __chestX;
	private static global::System.Int32 __chestY;
	public ref global::System.Int32 get_x() { __chestX = __v != null ? __v.x : 0; return ref __chestX; }
	public ref global::System.Int32 get_y() { __chestY = __v != null ? __v.y : 0; return ref __chestY; }
	public global::System.String get_name() { return __v != null ? __v.name : null; }
	private static global::System.Int32 __chestFrame;
	public ref global::System.Int32 get_frame() { __chestFrame = __v != null ? __v.frame : 0; return ref __chestFrame; }
	public static global::System.Boolean IsLocked(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.Chest.IsLocked(x, y); }
	public static global::System.Boolean Unlock(global::System.Int32 X, global::System.Int32 Y) { return tml::Terraria.Chest.Unlock(X, Y); }
	public static global::System.Int32 FindChest(global::System.Int32 X, global::System.Int32 Y) { return tml::Terraria.Chest.FindChest(X, Y); }
	public static global::System.Int32 FindEmptyChest(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, global::System.Int32 style, global::System.Int32 direction, global::System.Int32 alternate) { return tml::Terraria.Chest.FindEmptyChest(x, y, type, style, direction, alternate); }
	public static global::System.Int32 AfterPlacement_Hook(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, global::System.Int32 style, global::System.Int32 direction, global::System.Int32 alternate) { return tml::Terraria.Chest.AfterPlacement_Hook(x, y, type, style, direction, alternate); }
	public static global::System.Int32 CreateChest(global::System.Int32 X, global::System.Int32 Y, global::System.Int32 id) { return tml::Terraria.Chest.CreateChest(X, Y, id); }
	public static global::System.Boolean DestroyChest(global::System.Int32 X, global::System.Int32 Y) { return tml::Terraria.Chest.DestroyChest(X, Y); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.ChestItem> __r2036558770;
	private static global::System.Int32 __r314983125;
	private static global::System.Int32 __r531569572;
	private static global::System.Int32 __r2092474165;
}
public unsafe struct Tile {
	private readonly tml::Terraria.Tile __v;
	internal tml::Terraria.Tile __Tml => __v;
	public Tile(tml::Terraria.Tile v) { this.__v = v; }
	public global::System.Int32 _tileOffset;
	public global::System.Int16 get_TileFrameX() { return default!; }
	public void set_TileFrameX(global::System.Int16 @value) { }
	public global::System.Int16 get_TileFrameY() { return default!; }
	public void set_TileFrameY(global::System.Int16 @value) { }
	public global::System.Byte get_LiquidAmount() { return default!; }
	public void set_LiquidAmount(global::System.Byte @value) { }
	public global::System.Int32 get_LiquidType() { return default!; }
	public void set_LiquidType(global::System.Int32 @value) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public global::System.Boolean get_IsHalfBlock() { return default!; }
	public void set_IsHalfBlock(global::System.Boolean @value) { }
	public global::System.Boolean get_IsTileInvisible() { return default!; }
	public global::System.Boolean get_IsTileFullbright() { return default!; }
	public global::System.UInt16 get_TileType() { return default!; }
	public void set_TileType(global::System.UInt16 @value) { }
	public global::System.UInt16 get_WallType() { return default!; }
	public void set_WallType(global::System.UInt16 @value) { }
	public global::System.Byte get_TileColor() { return default!; }
	public global::System.Byte get_WallColor() { return default!; }
	public void set_WallColor(global::System.Byte @value) { }
	public global::System.Int32 get_TileFrameNumber() { return default!; }
	public void set_TileFrameNumber(global::System.Int32 @value) { }
	public global::Terraria.BlockType get_BlockType() { return default!; }
	public global::System.Int32 get_WallFrameX() { return default!; }
	public global::System.Int32 get_WallFrameY() { return default!; }
	public global::System.Boolean get_HasTile() { return default!; }
	public void set_HasTile(global::System.Boolean @value) { }
	public global::Terraria.SlopeType get_Slope() { return default!; }
	public void set_Slope(global::Terraria.SlopeType @value) { }
	public global::System.Boolean get_TopSlope() { return default!; }
	public global::System.Boolean get_BottomSlope() { return default!; }
	public global::System.Boolean get_LeftSlope() { return default!; }
	public global::System.Boolean get_RightSlope() { return default!; }
	public global::System.Boolean get_HasUnactuatedTile() { return default!; }
	public global::System.Boolean get_HasActuator() { return default!; }
	public global::System.Boolean get_IsActuated() { return default!; }
	public global::System.UInt16 get_type() { return default!; }
	public void set_type(global::System.UInt16 @value) { }
	public global::System.UInt16 get_wall() { return default!; }
	public global::System.Int16 get_frameX() { return default!; }
	public global::System.Int16 get_frameY() { return default!; }
	public void ClearEverything() { }
	public global::System.Int32 wallFrameX() { return default!; }
	public void wallFrameX(global::System.Int32 wallFrameX) { }
	public global::System.Int32 wallFrameY() { return default!; }
	public void wallFrameY(global::System.Int32 wallFrameY) { }
	public global::System.Boolean invisibleBlock() { return default!; }
	public void invisibleBlock(global::System.Boolean invisibleBlock) { }
	public global::System.Boolean invisibleWall() { return default!; }
	public void invisibleWall(global::System.Boolean invisibleWall) { }
	public global::System.Boolean fullbrightBlock() { return default!; }
	public void fullbrightBlock(global::System.Boolean fullbrightBlock) { }
	public global::System.Boolean fullbrightWall() { return default!; }
	public void fullbrightWall(global::System.Boolean fullbrightWall) { }
	public global::System.Byte frameNumber() { return default!; }
	public void frameNumber(global::System.Byte frameNumber) { }
	public global::System.Byte wallFrameNumber() { return default!; }
	public void wallFrameNumber(global::System.Byte wallFrameNumber) { }
	public global::System.Byte slope() { return default!; }
	public void slope(global::System.Byte slope) { }
	public global::System.Byte color() { return default!; }
	public void color(global::System.Byte color) { }
	public global::System.Byte wallColor() { return default!; }
	public void wallColor(global::System.Byte wallColor) { }
	public void liquidType(global::System.Int32 liquidType) { }
	public global::System.Boolean wire() { return default!; }
	public void wire(global::System.Boolean wire) { }
	public global::System.Boolean wire2() { return default!; }
	public void wire2(global::System.Boolean wire2) { }
	public global::System.Boolean wire3() { return default!; }
	public void wire3(global::System.Boolean wire3) { }
	public global::System.Boolean wire4() { return default!; }
	public void wire4(global::System.Boolean wire4) { }
	public global::System.Boolean halfBrick() { return default!; }
	public void halfBrick(global::System.Boolean halfBrick) { }
	public global::System.Boolean actuator() { return default!; }
	public void actuator(global::System.Boolean actuator) { }
	public global::System.Boolean inActive() { return default!; }
	public void inActive(global::System.Boolean inActive) { }
	public global::System.Boolean active() { return default!; }
	public void active(global::System.Boolean active) { }
	public void ResetToType(global::System.UInt16 type) { }
	public static void SmoothSlope(global::System.Int32 x, global::System.Int32 y, global::System.Boolean applyToNeighbors, global::System.Boolean sync) { tml::Terraria.Tile.SmoothSlope(x, y, applyToNeighbors, sync); return; }
}
public unsafe struct ChestItem {
	public global::System.Int16 type;
	public global::System.Int16 stack;
	public global::System.Byte prefix;
	public global::System.Boolean favorited;
	public global::System.Boolean get_IsAir() { return default!; }
	public void SetDefaults(global::System.Int32 id) { }
	public global::System.Boolean Prefix(global::System.Int32 prefixWeWant) { return default!; }
}
public unsafe struct WorldGen : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldGen __v;
	internal tml::Terraria.WorldGen __Tml => __v;
	public WorldGen(tml::Terraria.WorldGen v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class SavedOreTiers {
		public static ref global::System.Int32 get_Copper() { return ref tml::Terraria.WorldGen.SavedOreTiers.Copper; }
		public static ref global::System.Int32 get_Iron() { return ref tml::Terraria.WorldGen.SavedOreTiers.Iron; }
		public static ref global::System.Int32 get_Gold() { return ref tml::Terraria.WorldGen.SavedOreTiers.Gold; }
	}
	public WorldGen(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void GetCactusType(global::System.Int32 tileX, global::System.Int32 tileY, global::System.Int32 frameX, global::System.Int32 frameY, out global::System.Int32 type) { type = default!; }
	public static ref global::System.Int32 get_beachDistance() { return ref __r1607012991; }
	public static ref global::System.Boolean get_crimson() { return ref tml::Terraria.WorldGen.crimson; }
	public static ref global::System.Int32 get_altarCount() { return ref tml::Terraria.WorldGen.altarCount; }
	public static ref global::System.Boolean get_loadSuccess() { return ref __r807979805; }
	public static ref global::System.Boolean get_generatingWorld() { return ref tml::Terraria.WorldGen.generatingWorld; }
	public static global::System.Boolean get_generatingWorldOnThisThread() { return default!; }
	public static void set_generatingWorldOnThisThread(global::System.Boolean @value) { tml::Terraria.WorldGen.generatingWorldOnThisThread = @value; return; }
	public static ref global::System.Boolean get_remixWorldGen() { return ref tml::Terraria.WorldGen.remixWorldGen; }
	public static ref global::System.Boolean get_everythingWorldGen() { return ref tml::Terraria.WorldGen.everythingWorldGen; }
	public static ref global::System.Boolean get_drunkWorldGen() { return ref tml::Terraria.WorldGen.drunkWorldGen; }
	public static ref global::System.Boolean get_getGoodWorldGen() { return ref tml::Terraria.WorldGen.getGoodWorldGen; }
	public static ref global::System.Boolean get_tenthAnniversaryWorldGen() { return ref tml::Terraria.WorldGen.tenthAnniversaryWorldGen; }
	public static ref readonly global::Terraria.Utilities.UnifiedRandom get_genRand() { return ref __r1970252291; }
	public static void CheckAchievement_RealEstateAndTownSlimes() { tml::Terraria.WorldGen.CheckAchievement_RealEstateAndTownSlimes(); return; }
	public static global::System.Int32 GetWorldSize() { return tml::Terraria.WorldGen.GetWorldSize(); }
	public static void saveToonWhilePlaying() { tml::Terraria.WorldGen.saveToonWhilePlaying(); return; }
	public static global::System.Boolean mayanTrap(global::System.Int32 x2, global::System.Int32 y2) { return tml::Terraria.WorldGen.mayanTrap(x2, y2); }
	public static global::System.Boolean InWorld(global::System.Int32 x, global::System.Int32 y, global::System.Int32 fluff) { return tml::Terraria.WorldGen.InWorld(x, y, fluff); }
	public static global::Microsoft.Xna.Framework.Point RandomWorldPoint(global::System.Int32 top, global::System.Int32 right, global::System.Int32 bottom, global::System.Int32 left) { return default!; }
	public static global::System.Boolean GrowPalmTree(global::System.Int32 i, global::System.Int32 y, global::System.Int32 treeHeightAddon, global::System.Boolean ignoreWalls) { return tml::Terraria.WorldGen.GrowPalmTree(i, y, treeHeightAddon, ignoreWalls); }
	public static global::System.Boolean IsPalmOasisTree(global::System.Int32 x) { return tml::Terraria.WorldGen.IsPalmOasisTree(x); }
	public static void TreeGrowFXCheck(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.WorldGen.TreeGrowFXCheck(x, y); return; }
	public static global::System.Boolean GrowTree(global::System.Int32 i, global::System.Int32 y, global::System.Int32 treeHeightAddon, global::System.Boolean ignoreWalls) { return tml::Terraria.WorldGen.GrowTree(i, y, treeHeightAddon, ignoreWalls); }
	public static global::System.Boolean GemTreeGroundTest(global::System.Int32 tileType) { return tml::Terraria.WorldGen.GemTreeGroundTest(tileType); }
	public static global::System.Boolean EmptyTileCheck(global::System.Int32 startX, global::System.Int32 endX, global::System.Int32 startY, global::System.Int32 endY, global::System.Int32 ignoreID) { return tml::Terraria.WorldGen.EmptyTileCheck(startX, endX, startY, endY, ignoreID); }
	public static global::System.Boolean AddLifeCrystal(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.WorldGen.AddLifeCrystal(i, j); }
	public static void templeCleaner(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.WorldGen.templeCleaner(x, y); return; }
	public static global::ReLogic.Utilities.Vector2D templePather(global::ReLogic.Utilities.Vector2D templePath, global::System.Int32 destX, global::System.Int32 destY) { return default!; }
	public static void outerTempled(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.WorldGen.outerTempled(x, y); return; }
	public static global::System.Boolean AddBuriedChest(global::System.Int32 i, global::System.Int32 j, global::System.Int32 mainItemInChest, global::System.Boolean notNearOtherChests, global::System.Int32 chestStyle, global::System.Boolean trySlope, global::System.UInt16 chestTileType) { return tml::Terraria.WorldGen.AddBuriedChest(i, j, mainItemInChest, notNearOtherChests, chestStyle, trySlope, chestTileType); }
	public static global::System.Boolean OpenDoor(global::System.Int32 i, global::System.Int32 j, global::System.Int32 direction) { return tml::Terraria.WorldGen.OpenDoor(i, j, direction); }
	public static void CheckStalactite(global::System.Int32 x, global::System.Int32 j) { tml::Terraria.WorldGen.CheckStalactite(x, j); return; }
	public static global::Microsoft.Xna.Framework.Graphics.Color paintColor(global::System.Int32 color) { return default!; }
	public static global::System.Boolean paintTile(global::System.Int32 x, global::System.Int32 y, global::System.Byte color, global::System.Boolean broadCast, global::System.Boolean paintEffects) { return tml::Terraria.WorldGen.paintTile(x, y, color, broadCast, paintEffects); }
	public static void Check1x1(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type) { tml::Terraria.WorldGen.Check1x1(x, y, type); return; }
	public static void GrowAlch(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.WorldGen.GrowAlch(x, y); return; }
	public static void PlantAlch() { tml::Terraria.WorldGen.PlantAlch(); return; }
	public static void PlaceJunglePlant(global::System.Int32 X2, global::System.Int32 Y2, global::System.UInt16 type, global::System.Int32 styleX, global::System.Int32 styleY, global::System.Boolean inheritPaint) { tml::Terraria.WorldGen.PlaceJunglePlant(X2, Y2, type, styleX, styleY, inheritPaint); return; }
	public static void OreRunner(global::System.Int32 i, global::System.Int32 j, global::System.Double strength, global::System.Int32 steps, global::System.Int32 tileType, global::System.Int32 wallType, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> stayInArea, global::System.Int32 onlyReplaceTileType, global::System.Int32 onlyReplaceWallType) { }
	public static global::System.Boolean PlaceObject(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, global::System.Boolean mute, global::System.Int32 style, global::System.Int32 alternate, global::System.Int32 random, global::System.Int32 direction) { return tml::Terraria.WorldGen.PlaceObject(x, y, type, mute, style, alternate, random, direction); }
	public static global::System.Boolean ShiftTallGate(global::System.Int32 x, global::System.Int32 y, global::System.Boolean closing, global::System.Boolean forced) { return tml::Terraria.WorldGen.ShiftTallGate(x, y, closing, forced); }
	public static void Place3x2(global::System.Int32 x, global::System.Int32 y, global::System.UInt16 type, global::System.Int32 style) { tml::Terraria.WorldGen.Place3x2(x, y, type, style); return; }
	public static global::System.Boolean PlacePot(global::System.Int32 x, global::System.Int32 y, global::System.UInt16 type, global::System.Int32 style) { return tml::Terraria.WorldGen.PlacePot(x, y, type, style); }
	public static void Convert(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType, global::System.Int32 size, global::System.Boolean tiles, global::System.Boolean walls) { tml::Terraria.WorldGen.Convert(i, j, conversionType, size, tiles, walls); return; }
	public static void Convert(global::System.Int32 i2, global::System.Int32 j2, global::System.Int32 conversionType, global::System.Boolean tiles, global::System.Boolean walls) { tml::Terraria.WorldGen.Convert(i2, j2, conversionType, tiles, walls); return; }
	public static global::System.Int32 PlaceChest(global::System.Int32 x, global::System.Int32 y, global::System.UInt16 type, global::System.Boolean notNearOtherChests, global::System.Int32 style) { return tml::Terraria.WorldGen.PlaceChest(x, y, type, notNearOtherChests, style); }
	public static global::System.Boolean PlaceTile(global::System.Int32 i, global::System.Int32 j, global::System.Int32 Type, global::System.Boolean mute, global::System.Boolean forced, global::System.Int32 plr, global::System.Int32 style) { return tml::Terraria.WorldGen.PlaceTile(i, j, Type, mute, forced, plr, style); }
	public static void KillWall(global::System.Int32 i, global::System.Int32 j, global::System.Boolean fail) { tml::Terraria.WorldGen.KillWall(i, j, fail); return; }
	public static global::System.Boolean CanKillTile(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.WorldGen.CanKillTile(i, j); }
	public static void GetTreeBottom(global::System.Int32 i, global::System.Int32 j, out global::System.Int32 x, out global::System.Int32 y) { x = default!; y = default!; }
	public static void KillTile(global::System.Int32 i, global::System.Int32 j, global::System.Boolean fail, global::System.Boolean effectOnly, global::System.Boolean noItem) { tml::Terraria.WorldGen.KillTile(i, j, fail, effectOnly, noItem); return; }
	public static global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> GetTileVisualHitbox(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public static global::System.Int32 KillTile_GetTileDustAmount(global::System.Boolean fail, global::Terraria.Tile tileCache) { return default!; }
	public static global::System.Int32 KillTile_MakeTileDust(global::System.Int32 i, global::System.Int32 j, global::Terraria.Tile tileCache) { return default!; }
	public static global::Terraria.DataStructures.IEntitySource GetItemSource_FromTreeShake(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public static global::System.Boolean PlayerLOS(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.WorldGen.PlayerLOS(x, y); }
	public static global::System.Boolean SolidTile(global::Terraria.Tile testTile) { return default!; }
	public static global::System.Boolean SolidOrSlopedTile(global::System.Int32 x, global::System.Int32 y, global::System.Boolean includePlatforms) { return tml::Terraria.WorldGen.SolidOrSlopedTile(x, y, includePlatforms); }
	public static global::System.Boolean IsRope(global::System.Int32 x, global::System.Int32 y, global::System.Int32 rangeToCheck) { return tml::Terraria.WorldGen.IsRope(x, y, rangeToCheck); }
	public static global::System.Boolean SolidTile(global::Microsoft.Xna.Framework.Point p) { return default!; }
	public static global::System.Boolean SolidTile(global::System.Int32 i, global::System.Int32 j, global::System.Boolean noDoors) { return tml::Terraria.WorldGen.SolidTile(i, j, noDoors); }
	public static global::System.Boolean ActiveAndWalkableTile(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.WorldGen.ActiveAndWalkableTile(i, j); }
	public static global::System.Boolean SolidTile2(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.WorldGen.SolidTile2(i, j); }
	public static global::System.Int32 GetWorldUpdateRate() { return default!; }
	public static void SpreadGrass(global::System.Int32 i, global::System.Int32 j, global::System.Int32 dirt, global::System.Int32 grass, global::System.Boolean repeat, global::Terraria.TileColorCache color) { }
	public static void SpawnPlanteraThorns(global::Microsoft.Xna.Framework.Vector2 position) { }
	public static void TileRunner(global::System.Int32 i, global::System.Int32 j, global::System.Double strength, global::System.Int32 steps, global::System.Int32 type, global::System.Boolean addTile, global::System.Double speedX, global::System.Double speedY, global::System.Boolean noYChange, global::System.Boolean overRide, global::System.Int32 ignoreTileType) { tml::Terraria.WorldGen.TileRunner(i, j, strength, steps, type, addTile, speedX, speedY, noYChange, overRide, ignoreTileType); return; }
	public static global::ReLogic.Utilities.Vector2D digTunnel(global::System.Double X, global::System.Double Y, global::System.Double xDir, global::System.Double yDir, global::System.Int32 Steps, global::System.Int32 Size, global::System.Boolean Wet) { return default!; }
	public static void SquareTileFrame(global::System.Int32 i, global::System.Int32 j, global::System.Boolean resetFrame) { tml::Terraria.WorldGen.SquareTileFrame(i, j, resetFrame); return; }
	public static void SquareWallFrame(global::System.Int32 i, global::System.Int32 j, global::System.Boolean resetFrame) { tml::Terraria.WorldGen.SquareWallFrame(i, j, resetFrame); return; }
	public static void SectionTileFrameWithCheck(global::System.Int32 startX, global::System.Int32 startY, global::System.Int32 endX, global::System.Int32 endY) { tml::Terraria.WorldGen.SectionTileFrameWithCheck(startX, startY, endX, endY); return; }
	public static void RangeFrame(global::System.Int32 startX, global::System.Int32 startY, global::System.Int32 endX, global::System.Int32 endY) { tml::Terraria.WorldGen.RangeFrame(startX, startY, endX, endY); return; }
	public static void WaterCheck() { tml::Terraria.WorldGen.WaterCheck(); return; }
	public static global::System.Boolean SlopeTile(global::System.Int32 i, global::System.Int32 j, global::System.Int32 slope, global::System.Boolean noEffects, global::System.Boolean quiet) { return tml::Terraria.WorldGen.SlopeTile(i, j, slope, noEffects, quiet); }
	public static global::System.Boolean PoundTile(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.WorldGen.PoundTile(i, j); }
	public static void TileFrame(global::System.Int32 i, global::System.Int32 j, global::System.Boolean resetFrame, global::System.Boolean noBreak) { tml::Terraria.WorldGen.TileFrame(i, j, resetFrame, noBreak); return; }
	public static void GetRidOfCultists() { tml::Terraria.WorldGen.GetRidOfCultists(); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r1607012991;
	private static global::System.Boolean __r807979805;
	private static global::Terraria.Utilities.UnifiedRandom __r1970252291;
}
public unsafe class On_Main {
	public unsafe delegate global::System.Int32 orig_DamageVar_float_int_float(global::System.Single dmg, global::System.Int32 percent, global::System.Single luck);
	public unsafe delegate global::System.Int32 hook_DamageVar_float_int_float(global::Terraria.On_Main.orig_DamageVar_float_int_float orig, global::System.Single dmg, global::System.Int32 percent, global::System.Single luck);
	public unsafe delegate void orig_DrawItem(global::Terraria.Main self, global::Terraria.WorldItem item, global::System.Int32 whoami);
	public unsafe delegate void hook_DrawItem(global::Terraria.On_Main.orig_DrawItem orig, global::Terraria.Main self, global::Terraria.WorldItem item, global::System.Int32 whoami);
	public unsafe delegate void orig_UpdateAudio_DecideOnTOWMusic(global::Terraria.Main self);
	public unsafe delegate void hook_UpdateAudio_DecideOnTOWMusic(global::Terraria.On_Main.orig_UpdateAudio_DecideOnTOWMusic orig, global::Terraria.Main self);
	public unsafe delegate void orig_UpdateAudio_DecideOnNewMusic(global::Terraria.Main self);
	public unsafe delegate void hook_UpdateAudio_DecideOnNewMusic(global::Terraria.On_Main.orig_UpdateAudio_DecideOnNewMusic orig, global::Terraria.Main self);
	public unsafe delegate void orig_DoUpdate(global::Terraria.Main self, global::Microsoft.Xna.Framework.GameTime gameTime);
	public unsafe delegate void hook_DoUpdate(global::Terraria.On_Main.orig_DoUpdate orig, global::Terraria.Main self, global::Microsoft.Xna.Framework.GameTime gameTime);
	public unsafe delegate void orig_MouseTextInner(global::Terraria.Main self, global::Terraria.Main.MouseTextCache info, global::System.Boolean worldMouse);
	public unsafe delegate void hook_MouseTextInner(global::Terraria.On_Main.orig_MouseTextInner orig, global::Terraria.Main self, global::Terraria.Main.MouseTextCache info, global::System.Boolean worldMouse);
	public unsafe delegate void orig_DrawTiles(global::Terraria.Main self, global::System.Boolean solidLayer, global::System.Boolean forRenderTargets, global::System.Boolean intoRenderTargets, global::System.Int32 waterStyleOverride);
	public unsafe delegate void hook_DrawTiles(global::Terraria.On_Main.orig_DrawTiles orig, global::Terraria.Main self, global::System.Boolean solidLayer, global::System.Boolean forRenderTargets, global::System.Boolean intoRenderTargets, global::System.Int32 waterStyleOverride);
	public unsafe delegate void orig_DrawProjectiles(global::Terraria.Main self);
	public unsafe delegate void hook_DrawProjectiles(global::Terraria.On_Main.orig_DrawProjectiles orig, global::Terraria.Main self);
	public unsafe delegate void orig_DrawPlayers_AfterProjectiles(global::Terraria.Main self);
	public unsafe delegate void hook_DrawPlayers_AfterProjectiles(global::Terraria.On_Main.orig_DrawPlayers_AfterProjectiles orig, global::Terraria.Main self);
	public unsafe delegate void orig_DrawNPC(global::Terraria.Main self, global::Terraria.NPC npc, global::System.Boolean behindTiles, global::Terraria.Graphics.Light.LightMap lightMap, ref global::Microsoft.Xna.Framework.Rectangle lightRegion);
	public unsafe delegate void hook_DrawNPC(global::Terraria.On_Main.orig_DrawNPC orig, global::Terraria.Main self, global::Terraria.NPC npc, global::System.Boolean behindTiles, global::Terraria.Graphics.Light.LightMap lightMap, ref global::Microsoft.Xna.Framework.Rectangle lightRegion);
	public unsafe delegate void orig_DrawProj(global::Terraria.Main self, global::System.Int32 i);
	public unsafe delegate void hook_DrawProj(global::Terraria.On_Main.orig_DrawProj orig, global::Terraria.Main self, global::System.Int32 i);
	public unsafe delegate void orig_SortDrawCacheWorms(global::Terraria.Main self);
	public unsafe delegate void hook_SortDrawCacheWorms(global::Terraria.On_Main.orig_SortDrawCacheWorms orig, global::Terraria.Main self);
	public unsafe delegate void orig_DrawDust(global::Terraria.Main self);
	public unsafe delegate void hook_DrawDust(global::Terraria.On_Main.orig_DrawDust orig, global::Terraria.Main self);
	public unsafe delegate void orig_HoverOverNPCs(global::Terraria.Main self, global::Microsoft.Xna.Framework.Rectangle mouseRectangle);
	public unsafe delegate void hook_HoverOverNPCs(global::Terraria.On_Main.orig_HoverOverNPCs orig, global::Terraria.Main self, global::Microsoft.Xna.Framework.Rectangle mouseRectangle);
	public unsafe delegate void orig_DrawPendingMouseText(global::System.Boolean worldMouse);
	public unsafe delegate void hook_DrawPendingMouseText(global::Terraria.On_Main.orig_DrawPendingMouseText orig, global::System.Boolean worldMouse);
	public unsafe delegate void orig_DrawCursor(global::Microsoft.Xna.Framework.Vector2 bonus, global::System.Boolean smart);
	public unsafe delegate void hook_DrawCursor(global::Terraria.On_Main.orig_DrawCursor orig, global::Microsoft.Xna.Framework.Vector2 bonus, global::System.Boolean smart);
	public unsafe delegate void orig_oldDrawWater(global::Terraria.Main self, global::System.Boolean bg, global::System.Int32 Style, global::System.Single Alpha);
	public unsafe delegate void hook_oldDrawWater(global::Terraria.On_Main.orig_oldDrawWater orig, global::Terraria.Main self, global::System.Boolean bg, global::System.Int32 Style, global::System.Single Alpha);
	public unsafe delegate void orig_DrawBlack(global::Terraria.Main self, global::System.Boolean force);
	public unsafe delegate void hook_DrawBlack(global::Terraria.On_Main.orig_DrawBlack orig, global::Terraria.Main self, global::System.Boolean force);
	public unsafe delegate void orig_DrawWalls(global::Terraria.Main self);
	public unsafe delegate void hook_DrawWalls(global::Terraria.On_Main.orig_DrawWalls orig, global::Terraria.Main self);
	public unsafe delegate void orig_EnsureRenderTargetContent(global::Terraria.Main self);
	public unsafe delegate void hook_EnsureRenderTargetContent(global::Terraria.On_Main.orig_EnsureRenderTargetContent orig, global::Terraria.Main self);
	public unsafe delegate void orig_DrawBackgroundBlackFill(global::Terraria.Main self);
	public unsafe delegate void hook_DrawBackgroundBlackFill(global::Terraria.On_Main.orig_DrawBackgroundBlackFill orig, global::Terraria.Main self);
	public unsafe delegate void orig_DoDraw(global::Terraria.Main self, global::Microsoft.Xna.Framework.GameTime gameTime);
	public unsafe delegate void hook_DoDraw(global::Terraria.On_Main.orig_DoDraw orig, global::Terraria.Main self, global::Microsoft.Xna.Framework.GameTime gameTime);
	public unsafe delegate void orig_DrawSunAndMoon(global::Terraria.Main self, global::Terraria.Main.SceneArea sceneArea, global::Microsoft.Xna.Framework.Graphics.Color moonColor, global::Microsoft.Xna.Framework.Graphics.Color sunColor, global::System.Single tempMushroomInfluence);
	public unsafe delegate void hook_DrawSunAndMoon(global::Terraria.On_Main.orig_DrawSunAndMoon orig, global::Terraria.Main self, global::Terraria.Main.SceneArea sceneArea, global::Microsoft.Xna.Framework.Graphics.Color moonColor, global::Microsoft.Xna.Framework.Graphics.Color sunColor, global::System.Single tempMushroomInfluence);
	public unsafe delegate void orig_DoDraw_Tiles_Solid(global::Terraria.Main self);
	public unsafe delegate void hook_DoDraw_Tiles_Solid(global::Terraria.On_Main.orig_DoDraw_Tiles_Solid orig, global::Terraria.Main self);
	public unsafe delegate void orig_DoDraw_DrawNPCsOverTiles(global::Terraria.Main self);
	public unsafe delegate void hook_DoDraw_DrawNPCsOverTiles(global::Terraria.On_Main.orig_DoDraw_DrawNPCsOverTiles orig, global::Terraria.Main self);
	public unsafe delegate void orig_DrawInfernoRings(global::Terraria.Main self);
	public unsafe delegate void hook_DrawInfernoRings(global::Terraria.On_Main.orig_DrawInfernoRings orig, global::Terraria.Main self);
	public unsafe delegate void orig_StopRain(global::System.Boolean instant);
	public unsafe delegate void hook_StopRain(global::Terraria.On_Main.orig_StopRain orig, global::System.Boolean instant);
	public unsafe delegate void orig_UpdateTime_SpawnTownNPCs();
	public unsafe delegate void hook_UpdateTime_SpawnTownNPCs(global::Terraria.On_Main.orig_UpdateTime_SpawnTownNPCs orig);
	public static void add_DamageVar_float_int_float(global::Terraria.On_Main.hook_DamageVar_float_int_float @value) { }
	public static void add_DrawItem(global::Terraria.On_Main.hook_DrawItem @value) { }
	public static void remove_DrawItem(global::Terraria.On_Main.hook_DrawItem @value) { }
	public static void add_UpdateAudio_DecideOnTOWMusic(global::Terraria.On_Main.hook_UpdateAudio_DecideOnTOWMusic @value) { }
	public static void add_UpdateAudio_DecideOnNewMusic(global::Terraria.On_Main.hook_UpdateAudio_DecideOnNewMusic @value) { }
	public static void add_DoUpdate(global::Terraria.On_Main.hook_DoUpdate @value) { }
	public static void remove_DoUpdate(global::Terraria.On_Main.hook_DoUpdate @value) { }
	public static void add_MouseTextInner(global::Terraria.On_Main.hook_MouseTextInner @value) { }
	public static void remove_MouseTextInner(global::Terraria.On_Main.hook_MouseTextInner @value) { }
	public static void add_DrawTiles(global::Terraria.On_Main.hook_DrawTiles @value) { }
	public static void add_DrawProjectiles(global::Terraria.On_Main.hook_DrawProjectiles @value) { }
	public static void add_DrawPlayers_AfterProjectiles(global::Terraria.On_Main.hook_DrawPlayers_AfterProjectiles @value) { }
	public static void add_DrawNPC(global::Terraria.On_Main.hook_DrawNPC @value) { }
	public static void remove_DrawNPC(global::Terraria.On_Main.hook_DrawNPC @value) { }
	public static void add_DrawProj(global::Terraria.On_Main.hook_DrawProj @value) { }
	public static void remove_DrawProj(global::Terraria.On_Main.hook_DrawProj @value) { }
	public static void add_SortDrawCacheWorms(global::Terraria.On_Main.hook_SortDrawCacheWorms @value) { }
	public static void add_DrawDust(global::Terraria.On_Main.hook_DrawDust @value) { }
	public static void remove_DrawDust(global::Terraria.On_Main.hook_DrawDust @value) { }
	public static void add_HoverOverNPCs(global::Terraria.On_Main.hook_HoverOverNPCs @value) { }
	public static void add_DrawPendingMouseText(global::Terraria.On_Main.hook_DrawPendingMouseText @value) { }
	public static void add_DrawCursor(global::Terraria.On_Main.hook_DrawCursor @value) { }
	public static void add_oldDrawWater(global::Terraria.On_Main.hook_oldDrawWater @value) { }
	public static void remove_oldDrawWater(global::Terraria.On_Main.hook_oldDrawWater @value) { }
	public static void add_DrawBlack(global::Terraria.On_Main.hook_DrawBlack @value) { }
	public static void remove_DrawBlack(global::Terraria.On_Main.hook_DrawBlack @value) { }
	public static void add_DrawWalls(global::Terraria.On_Main.hook_DrawWalls @value) { }
	public static void add_EnsureRenderTargetContent(global::Terraria.On_Main.hook_EnsureRenderTargetContent @value) { }
	public static void remove_EnsureRenderTargetContent(global::Terraria.On_Main.hook_EnsureRenderTargetContent @value) { }
	public static void add_DrawBackgroundBlackFill(global::Terraria.On_Main.hook_DrawBackgroundBlackFill @value) { }
	public static void remove_DrawBackgroundBlackFill(global::Terraria.On_Main.hook_DrawBackgroundBlackFill @value) { }
	public static void add_DoDraw(global::Terraria.On_Main.hook_DoDraw @value) { }
	public static void remove_DoDraw(global::Terraria.On_Main.hook_DoDraw @value) { }
	public static void add_DrawSunAndMoon(global::Terraria.On_Main.hook_DrawSunAndMoon @value) { }
	public static void remove_DrawSunAndMoon(global::Terraria.On_Main.hook_DrawSunAndMoon @value) { }
	public static void add_DoDraw_Tiles_Solid(global::Terraria.On_Main.hook_DoDraw_Tiles_Solid @value) { }
	public static void add_DoDraw_DrawNPCsOverTiles(global::Terraria.On_Main.hook_DoDraw_DrawNPCsOverTiles @value) { }
	public static void add_DrawInfernoRings(global::Terraria.On_Main.hook_DrawInfernoRings @value) { }
	public static void add_StopRain(global::Terraria.On_Main.hook_StopRain @value) { }
	public static void remove_StopRain(global::Terraria.On_Main.hook_StopRain @value) { }
	public static void add_UpdateTime_SpawnTownNPCs(global::Terraria.On_Main.hook_UpdateTime_SpawnTownNPCs @value) { }
}
public unsafe struct Lighting : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Lighting __v;
	internal tml::Terraria.Lighting __Tml => __v;
	public Lighting(tml::Terraria.Lighting v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Lighting(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref readonly global::Terraria.Graphics.Light.LegacyLighting get_LegacyEngine() { return ref __r224699978; }
	public static global::Terraria.Graphics.Light.LightMode get_Mode() { return default!; }
	public static global::System.Boolean get_NotRetro() { return default!; }
	public static global::System.Boolean get_UpdateEveryFrame() { return default!; }
	public static global::System.Single Brightness(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.Lighting.Brightness(x, y); }
	public static void AddLight(global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector3 rgb) { }
	public static void AddLight(global::Microsoft.Xna.Framework.Vector2 position, global::System.Single r, global::System.Single g, global::System.Single b) { }
	public static void AddLight(global::System.Int32 i, global::System.Int32 j, global::System.Int32 torchID, global::System.Single lightAmount) { tml::Terraria.Lighting.AddLight(i, j, torchID, lightAmount); return; }
	public static void AddLight(global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 torchID) { }
	public static void AddLight(global::System.Int32 i, global::System.Int32 j, global::System.Single r, global::System.Single g, global::System.Single b) { tml::Terraria.Lighting.AddLight(i, j, r, g, b); return; }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetColor(global::Microsoft.Xna.Framework.Point tileCoords) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetColor(global::Microsoft.Xna.Framework.Point tileCoords, global::Microsoft.Xna.Framework.Graphics.Color originalColor) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetColor(global::System.Int32 x, global::System.Int32 y, global::Microsoft.Xna.Framework.Graphics.Color oldColor) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetColor(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public static void GetColor9Slice(global::System.Int32 centerX, global::System.Int32 centerY, ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color> slices) { }
	public static void GetColor9Slice(global::System.Int32 x, global::System.Int32 y, ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector3> slices) { }
	public static void GetCornerColors(global::System.Int32 centerX, global::System.Int32 centerY, out global::Terraria.Graphics.VertexColors vertices, global::System.Single scale) { vertices = default!; }
	public static void GetColor4Slice(global::System.Int32 centerX, global::System.Int32 centerY, ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color> slices) { }
	public static void GetColor4Slice(global::System.Int32 x, global::System.Int32 y, ref global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector3> slices) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Graphics.Light.LegacyLighting __r224699978;
}
public unsafe struct GetItemSettings {
	private readonly tml::Terraria.GetItemSettings __v;
	internal tml::Terraria.GetItemSettings __Tml => __v;
	public GetItemSettings(tml::Terraria.GetItemSettings v) { this.__v = v; }
	public global::System.Boolean LongText;
	public global::System.Boolean NoText;
	public global::System.Boolean CanGoIntoVoidVault;
	public global::System.Boolean NoSound;
	public global::System.Boolean NoCoinMerge;
	public global::BunnyLoader.Interop.GameObject StepAfterHandlingSlotNormally;
	public static ref global::Terraria.GetItemSettings get_GiftRecieved() { return ref __r231385295; }
	public static ref global::Terraria.GetItemSettings get_ReturnItemFromSlot() { return ref __r2110158390; }
	public static ref global::Terraria.GetItemSettings get_GetItemInDropItemCheck() { return ref __r248468357; }
	private static global::Terraria.GetItemSettings __r231385295;
	private static global::Terraria.GetItemSettings __r2110158390;
	private static global::Terraria.GetItemSettings __r248468357;
}
public sealed unsafe class Condition {
	public static readonly global::Terraria.Condition AnotherTownNPCNearby;
	public static readonly global::Terraria.Condition HappyEnoughToSellPylons;
	public static readonly global::Terraria.Condition NearShimmer;
	public static readonly global::Terraria.Condition NearWater;
	public static readonly global::Terraria.Condition InGraveyard;
	public static readonly global::Terraria.Condition Hardmode;
	public static readonly global::Terraria.Condition PreHardmode;
	public static readonly global::Terraria.Condition CrimsonWorld;
	public static readonly global::Terraria.Condition CorruptWorld;
	public static readonly global::Terraria.Condition RemixWorld;
	public static readonly global::Terraria.Condition ZenithWorld;
	public static readonly global::Terraria.Condition NotRemixWorld;
	public static readonly global::Terraria.Condition BloodMoon;
	public static readonly global::Terraria.Condition NotBloodMoon;
	public static readonly global::Terraria.Condition DownedKingSlime;
	public static readonly global::Terraria.Condition DownedEyeOfCthulhu;
	public static readonly global::Terraria.Condition DownedEowOrBoc;
	public static readonly global::Terraria.Condition DownedQueenBee;
	public static readonly global::Terraria.Condition DownedSkeletron;
	public static readonly global::Terraria.Condition DownedDeerclops;
	public static readonly global::Terraria.Condition DownedQueenSlime;
	public static readonly global::Terraria.Condition DownedMechBossAny;
	public static readonly global::Terraria.Condition DownedTwins;
	public static readonly global::Terraria.Condition DownedDestroyer;
	public static readonly global::Terraria.Condition DownedSkeletronPrime;
	public static readonly global::Terraria.Condition DownedMechBossAll;
	public static readonly global::Terraria.Condition DownedPlantera;
	public static readonly global::Terraria.Condition DownedEmpressOfLight;
	public static readonly global::Terraria.Condition DownedDukeFishron;
	public static readonly global::Terraria.Condition DownedGolem;
	public static readonly global::Terraria.Condition DownedEverscream;
	public static readonly global::Terraria.Condition DownedSantaNK1;
	public static readonly global::Terraria.Condition DownedIceQueen;
	public static readonly global::Terraria.Condition DownedCultist;
	public static readonly global::Terraria.Condition DownedMoonLord;
	public static readonly global::Terraria.Condition DownedGoblinArmy;
	public static readonly global::Terraria.Condition DownedPirates;
	public static readonly global::Terraria.Condition MoonPhasesHalf0;
	public static readonly global::Terraria.Condition MoonPhasesHalf1;
	public static readonly global::Terraria.Condition MoonPhasesEven;
	public static readonly global::Terraria.Condition MoonPhasesOdd;
	public static readonly global::Terraria.Condition MoonPhases26;
	private readonly tml::Terraria.Condition __v;
	internal tml::Terraria.Condition __Tml => __v;
	static Condition() {
		AnotherTownNPCNearby = new global::Terraria.Condition(tml::Terraria.Condition.AnotherTownNPCNearby);
		HappyEnoughToSellPylons = new global::Terraria.Condition("Conditions.HappyEnoughForPylons", () => tml::Terraria.Main.remixWorld || tml::Terraria.Main.LocalPlayer.currentShoppingSettings.PriceAdjustment <= 0.9);
		NearShimmer = new global::Terraria.Condition(tml::Terraria.Condition.NearShimmer);
		NearWater = new global::Terraria.Condition(tml::Terraria.Condition.NearWater);
		InGraveyard = new global::Terraria.Condition(tml::Terraria.Condition.InGraveyard);
		Hardmode = new global::Terraria.Condition(tml::Terraria.Condition.Hardmode);
		PreHardmode = new global::Terraria.Condition(tml::Terraria.Condition.PreHardmode);
		CrimsonWorld = new global::Terraria.Condition(tml::Terraria.Condition.CrimsonWorld);
		CorruptWorld = new global::Terraria.Condition(tml::Terraria.Condition.CorruptWorld);
		RemixWorld = new global::Terraria.Condition(tml::Terraria.Condition.RemixWorld);
		ZenithWorld = new global::Terraria.Condition(tml::Terraria.Condition.ZenithWorld);
		NotRemixWorld = new global::Terraria.Condition(tml::Terraria.Condition.NotRemixWorld);
		BloodMoon = new global::Terraria.Condition(tml::Terraria.Condition.BloodMoon);
		NotBloodMoon = new global::Terraria.Condition(tml::Terraria.Condition.NotBloodMoon);
		DownedKingSlime = new global::Terraria.Condition(tml::Terraria.Condition.DownedKingSlime);
		DownedEyeOfCthulhu = new global::Terraria.Condition(tml::Terraria.Condition.DownedEyeOfCthulhu);
		DownedEowOrBoc = new global::Terraria.Condition(tml::Terraria.Condition.DownedEowOrBoc);
		DownedQueenBee = new global::Terraria.Condition(tml::Terraria.Condition.DownedQueenBee);
		DownedSkeletron = new global::Terraria.Condition(tml::Terraria.Condition.DownedSkeletron);
		DownedDeerclops = new global::Terraria.Condition(tml::Terraria.Condition.DownedDeerclops);
		DownedQueenSlime = new global::Terraria.Condition(tml::Terraria.Condition.DownedQueenSlime);
		DownedMechBossAny = new global::Terraria.Condition(tml::Terraria.Condition.DownedMechBossAny);
		DownedTwins = new global::Terraria.Condition(tml::Terraria.Condition.DownedTwins);
		DownedDestroyer = new global::Terraria.Condition(tml::Terraria.Condition.DownedDestroyer);
		DownedSkeletronPrime = new global::Terraria.Condition(tml::Terraria.Condition.DownedSkeletronPrime);
		DownedMechBossAll = new global::Terraria.Condition(tml::Terraria.Condition.DownedMechBossAll);
		DownedPlantera = new global::Terraria.Condition(tml::Terraria.Condition.DownedPlantera);
		DownedEmpressOfLight = new global::Terraria.Condition(tml::Terraria.Condition.DownedEmpressOfLight);
		DownedDukeFishron = new global::Terraria.Condition(tml::Terraria.Condition.DownedDukeFishron);
		DownedGolem = new global::Terraria.Condition(tml::Terraria.Condition.DownedGolem);
		DownedEverscream = new global::Terraria.Condition(tml::Terraria.Condition.DownedEverscream);
		DownedSantaNK1 = new global::Terraria.Condition(tml::Terraria.Condition.DownedSantaNK1);
		DownedIceQueen = new global::Terraria.Condition(tml::Terraria.Condition.DownedIceQueen);
		DownedCultist = new global::Terraria.Condition(tml::Terraria.Condition.DownedCultist);
		DownedMoonLord = new global::Terraria.Condition(tml::Terraria.Condition.DownedMoonLord);
		DownedGoblinArmy = new global::Terraria.Condition(tml::Terraria.Condition.DownedGoblinArmy);
		DownedPirates = new global::Terraria.Condition(tml::Terraria.Condition.DownedPirates);
		MoonPhasesHalf0 = new global::Terraria.Condition(tml::Terraria.Condition.MoonPhasesHalf0);
		MoonPhasesHalf1 = new global::Terraria.Condition(tml::Terraria.Condition.MoonPhasesHalf1);
		MoonPhasesEven = new global::Terraria.Condition(tml::Terraria.Condition.MoonPhasesEven);
		MoonPhasesOdd = new global::Terraria.Condition(tml::Terraria.Condition.MoonPhasesOdd);
		MoonPhases26 = new global::Terraria.Condition(tml::Terraria.Condition.MoonPhases26);
	}
	public Condition(tml::Terraria.Condition v) { __v = v; }
	public Condition(global::Terraria.Localization.LocalizedText Description, global::System.Func<global::System.Boolean> Predicate) { __v = new tml::Terraria.Condition(Description.__Tml, Predicate); }
	public Condition(global::System.String LocalizationKey, global::System.Func<global::System.Boolean> Predicate) { __v = new tml::Terraria.Condition(LocalizationKey, Predicate); }
	public static global::Terraria.Condition BestiaryFilledPercent(global::System.Int32 percent) { return new global::Terraria.Condition(tml::Terraria.Condition.BestiaryFilledPercent(percent)); }
	public global::System.Boolean IsMet() { return __v.IsMet(); }
	public static global::Terraria.Condition PlayerCarriesItem(global::System.Int32 itemId) { return new global::Terraria.Condition(tml::Terraria.Condition.PlayerCarriesItem(itemId)); }
	public static global::Terraria.Condition NpcIsPresent(global::System.Int32 npcId) { return new global::Terraria.Condition(tml::Terraria.Condition.NpcIsPresent(npcId)); }
}
public unsafe struct NetMessage : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.NetMessage __v;
	internal tml::Terraria.NetMessage __Tml => __v;
	public NetMessage(tml::Terraria.NetMessage v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NetMessage(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void SendData(global::System.Int32 msgType, global::System.Int32 remoteClient, global::System.Int32 ignoreClient, global::System.Nullable<global::Terraria.Localization.NetworkText> text, global::System.Int32 number, global::System.Single number2, global::System.Single number3, global::System.Single number4, global::System.Int32 number5, global::System.Int32 number6, global::System.Int32 number7) { }
	public static global::System.Boolean TrySendData(global::System.Int32 msgType, global::System.Int32 remoteClient, global::System.Int32 ignoreClient, global::Terraria.Localization.NetworkText text, global::System.Int32 number, global::System.Single number2, global::System.Single number3, global::System.Single number4, global::System.Int32 number5, global::System.Int32 number6, global::System.Int32 number7) { return default!; }
	public static void SendData(global::System.Int32 msgType, global::System.Int32 remoteClient, global::System.Int32 ignoreClient, global::Terraria.Localization.NetworkText text, global::System.Int32 number, global::System.Single number2, global::System.Single number3, global::System.Single number4, global::System.Int32 number5, global::System.Int32 number6, global::System.Int32 number7) { }
	public static void SendObjectPlacement(global::System.Int32 whoAmi, global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, global::System.Int32 style, global::System.Int32 alternative, global::System.Int32 random, global::System.Int32 direction) { tml::Terraria.NetMessage.SendObjectPlacement(whoAmi, x, y, type, style, alternative, random, direction); return; }
	public static void SendPlayerDeath(global::System.Int32 playerTargetIndex, global::Terraria.DataStructures.PlayerDeathReason reason, global::System.Int32 damage, global::System.Int32 direction, global::System.Boolean pvp, global::System.Int32 remoteClient, global::System.Int32 ignoreClient) { }
	public static void SendTileSquare(global::System.Int32 whoAmi, global::System.Int32 tileX, global::System.Int32 tileY, global::System.Int32 xSize, global::System.Int32 ySize, global::Terraria.ID.TileChangeType changeType) { }
	public static void SendTileSquare(global::System.Int32 whoAmi, global::System.Int32 tileX, global::System.Int32 tileY, global::System.Int32 centeredSquareSize, global::Terraria.ID.TileChangeType changeType) { }
	public static void SendTileSquare(global::System.Int32 whoAmi, global::System.Int32 tileX, global::System.Int32 tileY, global::Terraria.ID.TileChangeType changeType) { }
	public static void sendWater(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.NetMessage.sendWater(x, y); return; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BitsByte {
	private readonly tml::Terraria.BitsByte __v;
	internal tml::Terraria.BitsByte __Tml => __v;
	public BitsByte(tml::Terraria.BitsByte v) { this.__v = v; }
	public global::System.Byte @value;
	public BitsByte(global::System.Boolean b1, global::System.Boolean b2, global::System.Boolean b3, global::System.Boolean b4, global::System.Boolean b5, global::System.Boolean b6, global::System.Boolean b7, global::System.Boolean b8) { }
	public global::System.Boolean get_Item(global::System.Int32 key) { return default!; }
	public void set_Item(global::System.Int32 key, global::System.Boolean @value) { }
	public static global::System.Byte op_Implicit(global::Terraria.BitsByte bits) { return default!; }
	public static global::Terraria.BitsByte op_Implicit(global::System.Byte bits) { return default!; }
}
public unsafe class BinaryExtensions {
	public static void WriteVector2(global::System.IO.BinaryWriter writer, global::Microsoft.Xna.Framework.Vector2 @value) { }
	public static global::Microsoft.Xna.Framework.Vector2 ReadVector2(global::System.IO.BinaryReader reader) { return default!; }
	public static void WriteRGB(global::System.IO.BinaryWriter writer, global::Microsoft.Xna.Framework.Graphics.Color @value) { }
	public static global::Microsoft.Xna.Framework.Graphics.Color ReadRGB(global::System.IO.BinaryReader reader) { return default!; }
}
public unsafe struct WorldItem : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldItem __v;
	internal tml::Terraria.WorldItem __Tml => __v;
	public WorldItem(tml::Terraria.WorldItem v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WorldItem(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void set_noGrabDelay(global::System.Int32 @value) { }
	public static global::Terraria.Item op_Implicit(global::Terraria.WorldItem slot) { return default!; }
	public void TryCombiningIntoNearbyItems() { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public ref global::Terraria.Item get_inner() { return ref __r769578391; }
	public ref global::System.Boolean get_beingGrabbed() { return ref __r912310891; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r628500851; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r1768972409; }
	public ref global::System.Int32 get_width() { return ref __r1768747665; }
	public ref global::System.Int32 get_height() { return ref __r1777442354; }
	public global::System.Boolean get_active() { return default!; }
	public void set_favorited(global::System.Boolean @value) { }
	public void set_newAndShiny(global::System.Boolean @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public void set_Center(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public global::Microsoft.Xna.Framework.Vector2 get_Top() { return default!; }
	public void ReplaceWith(global::Terraria.Item item) { }
	public void TurnToAir() { }
	public void SyncItem() { }
	public global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 Other) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Item __r769578391;
	private static global::System.Boolean __r912310891;
	private static global::Microsoft.Xna.Framework.Vector2 __r628500851;
	private static global::Microsoft.Xna.Framework.Vector2 __r1768972409;
	private static global::System.Int32 __r1768747665;
	private static global::System.Int32 __r1777442354;
}
public enum NewItemOwnership : global::System.Int32 {
	None = 0,
	ReserveForLocalPlayer = 1,
	GrabDelayForLocalPlayer = 2,
	GrabDelayForAllPlayers = 3,
}
public unsafe struct Gore : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Gore __v;
	internal tml::Terraria.Gore __Tml => __v;
	public Gore(tml::Terraria.Gore v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Gore(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Int32 NewGore<M0>(M0 source, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static global::System.Int32 NewGore(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) { return default!; }
	public static global::Terraria.Gore NewGoreDirect<M0>(M0 source, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) where M0 : global::BunnyLoader.Compatibility.DataStructures.IEntitySource { return default!; }
	public static global::Terraria.Gore NewGoreDirect(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) { return default!; }
	public static global::Terraria.Gore NewGorePerfect(global::Terraria.DataStructures.IEntitySource source, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) { return default!; }
	public static ref global::System.Int32 get_goreTime() { return ref tml::Terraria.Gore.goreTime; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r510480978; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r977555033; }
	public ref global::System.Single get_scale() { return ref __r504124053; }
	public ref global::System.Int32 get_alpha() { return ref __r782558270; }
	public ref global::System.Int32 get_type() { return ref __r448375971; }
	public ref global::System.Boolean get_active() { return ref __r1193882021; }
	public ref global::System.Boolean get_sticky() { return ref __r431625737; }
	public ref global::System.Int32 get_timeLeft() { return ref __r1816938557; }
	public ref global::System.Boolean get_behindTiles() { return ref __r690537474; }
	public ref global::System.Byte get_frameCounter() { return ref __r1991684740; }
	public global::System.Byte get_frame() { return default!; }
	public void set_frame(global::System.Byte @value) { }
	public void set_numFrames(global::System.Byte @value) { }
	public static global::Terraria.Gore NewGorePerfect(global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) { return default!; }
	public static global::System.Int32 NewGore(global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Type, global::System.Single Scale) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector2 __r510480978;
	private static global::Microsoft.Xna.Framework.Vector2 __r977555033;
	private static global::System.Single __r504124053;
	private static global::System.Int32 __r782558270;
	private static global::System.Int32 __r448375971;
	private static global::System.Boolean __r1193882021;
	private static global::System.Boolean __r431625737;
	private static global::System.Int32 __r1816938557;
	private static global::System.Boolean __r690537474;
	private static global::System.Byte __r1991684740;
}
public unsafe struct Dust : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Dust __v;
	internal tml::Terraria.Dust __Tml => __v;
	public Dust(tml::Terraria.Dust v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Dust(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Object get_CustomData() { return default!; }
	public void SetCustomData(global::System.Object @value) { }
	public static global::System.Int32 NewDust(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Alpha, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> newColor, global::System.Single Scale) { return default!; }
	public static global::Terraria.Dust NewDustDirect(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Alpha, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> newColor, global::System.Single Scale) { return default!; }
	public static global::Terraria.Dust NewDustPerfect(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Type, global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> Velocity, global::System.Int32 Alpha, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> newColor, global::System.Single Scale) { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static ref global::System.Single get_dCount() { return ref tml::Terraria.Dust.dCount; }
	public static ref global::System.Int32 get_lavaBubbles() { return ref tml::Terraria.Dust.lavaBubbles; }
	public ref global::System.Int32 get_dustIndex() { return ref __r1942824065; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r1525207092; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r1099193527; }
	public ref global::System.Single get_fadeIn() { return ref __r185474324; }
	public ref global::System.Boolean get_noGravity() { return ref __r2118649843; }
	public ref global::System.Single get_scale() { return ref __r1540372751; }
	public ref global::System.Single get_rotation() { return ref __r294921166; }
	public ref global::System.Boolean get_noLight() { return ref __r352350315; }
	public ref global::System.Boolean get_noLightEmittance() { return ref __r1570621503; }
	public ref global::System.Boolean get_active() { return ref __r1361013354; }
	public ref global::System.Int32 get_type() { return ref __r1311317001; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_color() { return ref __r976647868; }
	public ref global::System.Int32 get_alpha() { return ref __r1545074633; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_frame() { return ref __r1476116770; }
	public ref global::Terraria.Graphics.Shaders.ArmorShaderData get_shader() { return ref __r602164413; }
	public static global::Terraria.Dust NewDustPerfect(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Type, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Vector2> Velocity, global::System.Int32 Alpha, global::Microsoft.Xna.Framework.Graphics.Color newColor, global::System.Single Scale) { return default!; }
	public static global::Terraria.Dust NewDustDirect(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Alpha, global::Microsoft.Xna.Framework.Graphics.Color newColor, global::System.Single Scale) { return default!; }
	public static global::System.Int32 NewDust(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Int32 Type, global::System.Single SpeedX, global::System.Single SpeedY, global::System.Int32 Alpha, global::Microsoft.Xna.Framework.Graphics.Color newColor, global::System.Single Scale) { return default!; }
	public static global::Terraria.Dust QuickDust(global::Microsoft.Xna.Framework.Point tileCoords, global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public static global::Terraria.Dust QuickDust(global::Microsoft.Xna.Framework.Vector2 pos, global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public static void QuickDustLine(global::Microsoft.Xna.Framework.Vector2 start, global::Microsoft.Xna.Framework.Vector2 end, global::System.Single splits, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public static global::System.Int32 dustWater() { return tml::Terraria.Dust.dustWater(); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r1942824065;
	private static global::Microsoft.Xna.Framework.Vector2 __r1525207092;
	private static global::Microsoft.Xna.Framework.Vector2 __r1099193527;
	private static global::System.Single __r185474324;
	private static global::System.Boolean __r2118649843;
	private static global::System.Single __r1540372751;
	private static global::System.Single __r294921166;
	private static global::System.Boolean __r352350315;
	private static global::System.Boolean __r1570621503;
	private static global::System.Boolean __r1361013354;
	private static global::System.Int32 __r1311317001;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r976647868;
	private static global::System.Int32 __r1545074633;
	private static global::Microsoft.Xna.Framework.Rectangle __r1476116770;
	private static global::Terraria.Graphics.Shaders.ArmorShaderData __r602164413;
}
public unsafe struct Entity : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Entity __v;
	internal tml::Terraria.Entity __Tml => __v;
	public Entity(tml::Terraria.Entity v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Entity(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_active() { return default!; }
	public static global::Terraria.DataStructures.IEntitySource GetSource_NaturalSpawn() { return default!; }
	public static global::BunnyLoader.Compatibility.DataStructures.IEntitySource GetSource_None() { return default!; }
	public global::BunnyLoader.Compatibility.DataStructures.EntitySource_Death GetSource_DeathOwned(global::System.String context) { return default!; }
	public static global::Terraria.DataStructures.IEntitySource GetSource_TownSpawn() { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Terraria.Entity a, global::Terraria.Entity b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Entity v) { return default!; }
	public ref global::System.Int32 get_whoAmI() { return ref __r317469196; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r1575361754; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r1953575512; }
	public ref global::System.Int32 get_width() { return ref __r237759242; }
	public ref global::System.Int32 get_height() { return ref __r1180199079; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Top() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 get_Size() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_Hitbox() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r317469196;
	private static global::Microsoft.Xna.Framework.Vector2 __r1575361754;
	private static global::Microsoft.Xna.Framework.Vector2 __r1953575512;
	private static global::System.Int32 __r237759242;
	private static global::System.Int32 __r1180199079;
}
public unsafe struct Collision : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Collision __v;
	internal tml::Terraria.Collision __Tml => __v;
	public Collision(tml::Terraria.Collision v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct HurtTile {
		private readonly tml::Terraria.Collision.HurtTile __v;
		internal tml::Terraria.Collision.HurtTile __Tml => __v;
		public HurtTile(tml::Terraria.Collision.HurtTile v) { this.__v = v; }
		public global::System.Int32 type;
		public global::System.Int32 x;
		public global::System.Int32 y;
	}
	public Collision(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void LaserScan(global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 direction, global::System.Single width, global::System.Single distance, global::System.Single[] samples) { }
	public static void GetEntityEdgeTiles(global::System.Collections.Generic.List<global::Microsoft.Xna.Framework.Point> points, global::Terraria.Entity entity, global::System.Boolean left, global::System.Boolean right, global::System.Boolean up, global::System.Boolean down) { }
	public static global::System.Boolean CheckAABBvLineCollision(global::Microsoft.Xna.Framework.Vector2 boxPosition, global::Microsoft.Xna.Framework.Vector2 boxDimensions, global::Microsoft.Xna.Framework.Vector2 lineStart, global::Microsoft.Xna.Framework.Vector2 lineEnd, global::System.Single lineWidth, ref global::System.Single collisionPoint) { return default!; }
	public static global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Vector2> CheckLinevLine(global::Microsoft.Xna.Framework.Vector2 a1, global::Microsoft.Xna.Framework.Vector2 a2, global::Microsoft.Xna.Framework.Vector2 b1, global::Microsoft.Xna.Framework.Vector2 b2) { return default!; }
	public static global::System.Boolean CheckAABBvAABBCollision(global::Microsoft.Xna.Framework.Vector2 position1, global::Microsoft.Xna.Framework.Vector2 dimensions1, global::Microsoft.Xna.Framework.Vector2 position2, global::Microsoft.Xna.Framework.Vector2 dimensions2) { return default!; }
	public static global::System.Boolean CheckAABBvLineCollision(global::Microsoft.Xna.Framework.Vector2 aabbPosition, global::Microsoft.Xna.Framework.Vector2 aabbDimensions, global::Microsoft.Xna.Framework.Vector2 lineStart, global::Microsoft.Xna.Framework.Vector2 lineEnd) { return default!; }
	public static global::System.Boolean CanHit(global::Terraria.Entity source, global::Terraria.Entity target) { return default!; }
	public static global::System.Boolean CanHit(global::Terraria.Entity source, global::Terraria.DataStructures.NPCAimedTarget target) { return default!; }
	public static global::System.Boolean CanHit(global::Microsoft.Xna.Framework.Vector2 Position1, global::System.Int32 Width1, global::System.Int32 Height1, global::Microsoft.Xna.Framework.Vector2 Position2, global::System.Int32 Width2, global::System.Int32 Height2) { return default!; }
	public static global::System.Boolean CanHit(global::Microsoft.Xna.Framework.Point Position1, global::System.Int32 Width1, global::System.Int32 Height1, global::Microsoft.Xna.Framework.Point Position2, global::System.Int32 Width2, global::System.Int32 Height2) { return default!; }
	public static global::System.Boolean CanHitLine(ref global::Microsoft.Xna.Framework.Vector2 Position1, global::System.Int32 Width1, global::System.Int32 Height1, ref global::Microsoft.Xna.Framework.Vector2 Position2, global::System.Int32 Width2, global::System.Int32 Height2) { return default!; }
	public static global::System.Boolean CanHitLine(global::Microsoft.Xna.Framework.Vector2 Position1, global::System.Int32 Width1, global::System.Int32 Height1, global::Microsoft.Xna.Framework.Vector2 Position2, global::System.Int32 Width2, global::System.Int32 Height2) { return default!; }
	public static global::System.Boolean DrownCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Single gravDir, global::System.Boolean includeSlopes) { return default!; }
	public static global::System.Boolean IsWorldPointSolid(global::Microsoft.Xna.Framework.Vector2 pos, global::System.Boolean treatPlatformsAsNonSolid) { return default!; }
	public static global::System.Boolean WetCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height) { return default!; }
	public static global::System.Boolean LavaCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 WalkDownSlope(global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Single gravity) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 SlopeCollision(global::Microsoft.Xna.Framework.Vector2 oldPosition, global::Microsoft.Xna.Framework.Vector2 oldVelocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Single gravity, global::System.Boolean fall, global::System.Boolean ignoreAetheriumPlatforms) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 noSlopeCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean fallThrough, global::System.Boolean fall2) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 TileCollision(global::Microsoft.Xna.Framework.Vector2 oldPosition, global::Microsoft.Xna.Framework.Vector2 oldVelocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean fallThrough, global::System.Boolean fall2, global::System.Int32 gravDir, global::System.Boolean ignoreDoors, global::System.Boolean ignoreAetheriumPlatforms, global::System.Boolean hoik) { return default!; }
	public static global::System.Boolean SolidCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height) { return default!; }
	public static global::System.Boolean SolidCollision(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean acceptTopSurfaces) { return default!; }
	public static void HitTiles(global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Width, global::System.Int32 Height) { }
	public static global::System.Boolean AnyHurtingTiles(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height) { return default!; }
	public static global::Terraria.Collision.HurtTile HurtTiles(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::Terraria.Player player) { return default!; }
	public static global::System.Boolean SolidTiles(global::System.Int32 startX, global::System.Int32 endX, global::System.Int32 startY, global::System.Int32 endY) { return tml::Terraria.Collision.SolidTiles(startX, endX, startY, endY); }
	public static global::System.Boolean SolidTiles(global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 width, global::System.Int32 height, global::System.Boolean allowTopSurfaces) { return default!; }
	public static void StepUp(ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 width, global::System.Int32 height, ref global::System.Single stepSpeed, ref global::System.Single gfxOffY, global::System.Int32 gravDir, global::System.Boolean holdsMatching, global::System.Int32 specialChecksMode) { }
	public static void GetEntityEdgeTiles(global::BunnyLoader.Interop.GameObject p, global::Terraria.Entity entity, global::System.Boolean left, global::System.Boolean right, global::System.Boolean up, global::System.Boolean down) { }
	public static void ExpandVertically(global::System.Int32 startX, global::System.Int32 startY, out global::System.Int32 topY, out global::System.Int32 bottomY, global::System.Int32 maxExpandUp, global::System.Int32 maxExpandDown) { topY = default!; bottomY = default!; }
	public static global::Microsoft.Xna.Framework.Vector2 AdvancedTileCollision(global::BunnyLoader.Interop.GameArray<global::System.Boolean> forcedIgnoredTiles, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Vector2 Velocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean fallThrough, global::System.Boolean fall2, global::System.Int32 gravDir) { return default!; }
	public static void LaserScan(global::Microsoft.Xna.Framework.Vector2 samplingPoint, global::Microsoft.Xna.Framework.Vector2 directionUnit, global::System.Single samplingWidth, global::System.Single maxDistance, global::BunnyLoader.Interop.GameArray<global::System.Single> samples) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum SlopeType : global::System.Byte {
	Solid = 0,
	SlopeDownLeft = 1,
	SlopeDownRight = 2,
	SlopeUpLeft = 3,
	SlopeUpRight = 4,
}
public unsafe struct Mount : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Mount __v;
	internal tml::Terraria.Mount __Tml => __v;
	public Mount(tml::Terraria.Mount v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct MountDelegatesData : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Mount.MountDelegatesData __v;
		internal tml::Terraria.Mount.MountDelegatesData __Tml => __v;
		public MountDelegatesData(tml::Terraria.Mount.MountDelegatesData v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public MountDelegatesData(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public void set_MinecartDust(global::System.Action<global::Microsoft.Xna.Framework.Vector2> @value) { }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct MountData : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.Mount.MountData __v;
		internal tml::Terraria.Mount.MountData __Tml => __v;
		public MountData(tml::Terraria.Mount.MountData v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public MountData(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public ref global::System.Single get_MinecartUpgradeRunSpeed() { return ref __r403494579; }
		public ref global::System.Single get_MinecartUpgradeAcceleration() { return ref __r1169802703; }
		public void set_playerYOffsets(global::System.Int32[] @value) { }
		public global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_backTexture() { return default!; }
		public void set_backTextureExtra(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public void set_backTextureExtraGlow(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_frontTexture() { return default!; }
		public void set_frontTexture(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_frontTextureGlow() { return default!; }
		public void set_frontTextureGlow(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public void set_frontTextureExtra(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public void set_frontTextureExtraGlow(global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
		public ref global::System.Int32 get_textureWidth() { return ref __r1622947571; }
		public ref global::System.Int32 get_textureHeight() { return ref __r2069629785; }
		public ref global::System.Int32 get_xOffset() { return ref __r1773694628; }
		public ref global::System.Int32 get_yOffset() { return ref __r2143076689; }
		public ref global::System.Int32 get_bodyFrame() { return ref __r703204789; }
		public ref global::System.Int32 get_playerHeadOffset() { return ref __r1658114230; }
		public ref global::System.Int32 get_heightBoost() { return ref __r1562225112; }
		public ref global::System.Int32 get_buff() { return ref __r48142385; }
		public ref global::System.Int32 get_flightTimeMax() { return ref __r1300065268; }
		public ref global::System.Boolean get_usesHover() { return ref __r867139206; }
		public ref global::System.Single get_runSpeed() { return ref __r1954129181; }
		public ref global::System.Single get_dashSpeed() { return ref __r1129847847; }
		public ref global::System.Single get_swimSpeed() { return ref __r328720017; }
		public ref global::System.Single get_acceleration() { return ref __r711449719; }
		public ref global::System.Single get_jumpSpeed() { return ref __r915265132; }
		public ref global::System.Int32 get_jumpHeight() { return ref __r1603696917; }
		public ref global::System.Single get_fallDamage() { return ref __r1484918846; }
		public ref global::System.Int32 get_fatigueMax() { return ref __r1379458629; }
		public ref global::System.Boolean get_constantJump() { return ref __r1039997314; }
		public ref global::System.Boolean get_blockExtraJumps() { return ref __r1757767779; }
		public ref global::System.Int32 get_abilityCooldown() { return ref __r1876905657; }
		public ref global::System.Int32 get_spawnDust() { return ref __r930756882; }
		public ref global::System.Boolean get_spawnDustNoGravity() { return ref __r1630683877; }
		public ref global::System.Int32 get_totalFrames() { return ref __r1879839127; }
		public ref global::System.Int32 get_standingFrameStart() { return ref __r1016988855; }
		public ref global::System.Int32 get_standingFrameCount() { return ref __r1978887584; }
		public ref global::System.Int32 get_standingFrameDelay() { return ref __r840508843; }
		public ref global::System.Int32 get_runningFrameStart() { return ref __r1232092699; }
		public ref global::System.Int32 get_runningFrameCount() { return ref __r14928469; }
		public ref global::System.Int32 get_runningFrameDelay() { return ref __r351871165; }
		public ref global::System.Int32 get_flyingFrameStart() { return ref __r634707371; }
		public ref global::System.Int32 get_flyingFrameCount() { return ref __r1432886463; }
		public ref global::System.Int32 get_flyingFrameDelay() { return ref __r1971334732; }
		public ref global::System.Int32 get_inAirFrameStart() { return ref __r1328022452; }
		public ref global::System.Int32 get_inAirFrameCount() { return ref __r2081225379; }
		public ref global::System.Int32 get_inAirFrameDelay() { return ref __r529324923; }
		public ref global::System.Int32 get_idleFrameStart() { return ref __r1474802290; }
		public ref global::System.Int32 get_idleFrameCount() { return ref __r591265629; }
		public ref global::System.Int32 get_idleFrameDelay() { return ref __r1008619252; }
		public ref global::System.Boolean get_idleFrameLoop() { return ref __r1364969902; }
		public ref global::System.Int32 get_swimFrameStart() { return ref __r788998263; }
		public ref global::System.Int32 get_swimFrameCount() { return ref __r2127343822; }
		public ref global::System.Int32 get_swimFrameDelay() { return ref __r372622463; }
		public ref global::System.Int32 get_dashingFrameStart() { return ref __r1578830710; }
		public ref global::System.Int32 get_dashingFrameCount() { return ref __r1855103055; }
		public ref global::System.Int32 get_dashingFrameDelay() { return ref __r1182590220; }
		public ref global::Terraria.Mount.MountDelegatesData get_delegations() { return ref __r68957163; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::System.Single __r403494579;
		private static global::System.Single __r1169802703;
		private static global::System.Int32 __r1622947571;
		private static global::System.Int32 __r2069629785;
		private static global::System.Int32 __r1773694628;
		private static global::System.Int32 __r2143076689;
		private static global::System.Int32 __r703204789;
		private static global::System.Int32 __r1658114230;
		private static global::System.Int32 __r1562225112;
		private static global::System.Int32 __r48142385;
		private static global::System.Int32 __r1300065268;
		private static global::System.Boolean __r867139206;
		private static global::System.Single __r1954129181;
		private static global::System.Single __r1129847847;
		private static global::System.Single __r328720017;
		private static global::System.Single __r711449719;
		private static global::System.Single __r915265132;
		private static global::System.Int32 __r1603696917;
		private static global::System.Single __r1484918846;
		private static global::System.Int32 __r1379458629;
		private static global::System.Boolean __r1039997314;
		private static global::System.Boolean __r1757767779;
		private static global::System.Int32 __r1876905657;
		private static global::System.Int32 __r930756882;
		private static global::System.Boolean __r1630683877;
		private static global::System.Int32 __r1879839127;
		private static global::System.Int32 __r1016988855;
		private static global::System.Int32 __r1978887584;
		private static global::System.Int32 __r840508843;
		private static global::System.Int32 __r1232092699;
		private static global::System.Int32 __r14928469;
		private static global::System.Int32 __r351871165;
		private static global::System.Int32 __r634707371;
		private static global::System.Int32 __r1432886463;
		private static global::System.Int32 __r1971334732;
		private static global::System.Int32 __r1328022452;
		private static global::System.Int32 __r2081225379;
		private static global::System.Int32 __r529324923;
		private static global::System.Int32 __r1474802290;
		private static global::System.Int32 __r591265629;
		private static global::System.Int32 __r1008619252;
		private static global::System.Boolean __r1364969902;
		private static global::System.Int32 __r788998263;
		private static global::System.Int32 __r2127343822;
		private static global::System.Int32 __r372622463;
		private static global::System.Int32 __r1578830710;
		private static global::System.Int32 __r1855103055;
		private static global::System.Int32 __r1182590220;
		private static global::Terraria.Mount.MountDelegatesData __r68957163;
	}
	public Mount(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Object get__mountSpecificData() { return default!; }
	public void set__mountSpecificData(global::System.Object @value) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.Mount v) { return default!; }
	public static ref global::System.Int32 get_currentShader() { return ref tml::Terraria.Mount.currentShader; }
	public static ref global::System.Int32 get_drillPickPower() { return ref tml::Terraria.Mount.drillPickPower; }
	public ref global::Terraria.Mount.MountData get__data() { return ref __r1466638407; }
	public ref global::System.Int32 get__type() { return ref __r1055466490; }
	public ref global::System.Int32 get__frameExtra() { return ref __r626391127; }
	public ref global::System.Single get__frameExtraCounter() { return ref __r1252470945; }
	public ref global::System.Int32 get__flyTime() { return ref __r1766412219; }
	public ref global::System.Single get__fatigue() { return ref __r16806961; }
	public ref global::System.Int32 get__abilityCooldown() { return ref __r63267; }
	public ref global::System.Boolean get__aiming() { return ref __r113651574; }
	public global::System.Boolean get_Active() { return default!; }
	public global::System.Int32 get_Type() { return default!; }
	public global::System.Int32 get_YOffset() { return default!; }
	public global::System.Int32 get_PlayerOffset() { return default!; }
	public global::System.Int32 get_PlayerOffsetHitbox() { return default!; }
	public global::System.Single get_RunSpeed() { return default!; }
	public global::System.Boolean get_Cart() { return default!; }
	public static void SetAsMinecart(global::Terraria.Mount.MountData newMount, global::System.Int32 buff, global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> texture, global::System.Int32 verticalOffset, global::System.Int32 playerVerticalOffset) { }
	public void Draw(global::Terraria.DataStructures.PlayerDrawSet playerDrawData, global::System.Int32 drawType, global::Terraria.Player drawPlayer, global::Microsoft.Xna.Framework.Vector2 Position, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.SpriteEffects playerEffect, global::System.Single shadow) { }
	public void Dismount(global::Terraria.Player mountedPlayer, global::System.Boolean ignoreEffect) { }
	public void SetMount(global::System.Int32 m, global::Terraria.Player mountedPlayer, global::System.Boolean ignoreEffect) { }
	public global::System.Boolean CanMount(global::System.Int32 m, global::Terraria.Player mountingPlayer) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Mount.MountData __r1466638407;
	private static global::System.Int32 __r1055466490;
	private static global::System.Int32 __r626391127;
	private static global::System.Single __r1252470945;
	private static global::System.Int32 __r1766412219;
	private static global::System.Single __r16806961;
	private static global::System.Int32 __r63267;
	private static global::System.Boolean __r113651574;
}
public unsafe class SourcePortRandomExtensions {
	public static global::Microsoft.Xna.Framework.Vector2 ToWorldCoordinates(global::Microsoft.Xna.Framework.Vector2 @value, global::System.Single autoAddX, global::System.Single autoAddY) { return default!; }
	public static global::System.Boolean NextBool(global::Terraria.Utilities.UnifiedRandom random) { return default!; }
	public static global::System.Boolean NextBool(global::Terraria.Utilities.UnifiedRandom random, global::System.Int32 numerator, global::System.Int32 denominator) { return default!; }
	public static global::System.Single NextFloat(global::Terraria.Utilities.UnifiedRandom random, global::System.Single maximum) { return default!; }
	public static global::System.Single NextFloat(global::Terraria.Utilities.UnifiedRandom random, global::System.Single minimum, global::System.Single maximum) { return default!; }
	public static M0 Next<M0>(global::Terraria.Utilities.UnifiedRandom random, global::System.Collections.Generic.IList<M0> choices) { return default!; }
}
public unsafe struct Recipe : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Recipe __v;
	internal tml::Terraria.Recipe __Tml => __v;
	public Recipe(tml::Terraria.Recipe v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class IngredientQuantityRules {
		public static global::Terraria.Recipe.IngredientQuantityCallback Alchemy;
	}
	public unsafe delegate void IngredientQuantityCallback(global::Terraria.Recipe recipe, global::System.Int32 type, ref global::System.Int32 amount, global::System.Boolean isDecrafting);
	public Recipe(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean ReplaceTile(global::System.Int32 oldTile, global::System.Int32 newTile) { return default!; }
	public global::Terraria.ModLoader.Mod get_Mod() { return default!; }
	public static global::Terraria.Recipe Create(global::System.Int32 result, global::System.Int32 amount) { return default!; }
	public global::Terraria.Recipe AddIngredient(global::System.Int32 itemID, global::System.Int32 stack) { return default!; }
	public global::Terraria.Recipe AddIngredient(global::Terraria.ModLoader.ModItem item, global::System.Int32 stack) { return default!; }
	public global::Terraria.Recipe AddIngredient<M0>(global::System.Int32 stack) where M0 : tml::Terraria.ModLoader.ModItem { return default!; }
	public global::Terraria.Recipe AddRecipeGroup(global::System.String name, global::System.Int32 stack) { return default!; }
	public global::Terraria.Recipe AddRecipeGroup(global::System.Int32 recipeGroupId, global::System.Int32 stack) { return default!; }
	public global::Terraria.Recipe AddRecipeGroup(global::Terraria.RecipeGroup recipeGroup, global::System.Int32 stack) { return default!; }
	public global::Terraria.Recipe AddTile<M0>() where M0 : tml::Terraria.ModLoader.ModTile { return default!; }
	public global::Terraria.Recipe AddTile(global::System.Int32 tileID) { return default!; }
	public global::Terraria.Recipe AddCustomShimmerResult(global::System.Int32 itemType, global::System.Int32 itemStack) { return default!; }
	public global::Terraria.Recipe AddCondition(global::Terraria.Localization.LocalizedText description, global::System.Func<global::System.Boolean> condition) { return default!; }
	public global::Terraria.Recipe AddCondition(global::Terraria.Condition[] conditions) { return default!; }
	public global::Terraria.Recipe AddCondition(global::Terraria.Condition condition) { return default!; }
	public global::Terraria.Recipe AddCondition(global::System.Collections.Generic.IEnumerable<global::Terraria.Condition> conditions) { return default!; }
	public global::Terraria.Recipe AddDecraftCondition(global::Terraria.Condition[] conditions) { return default!; }
	public global::Terraria.Recipe AddDecraftCondition(global::Terraria.Condition condition) { return default!; }
	public global::Terraria.Recipe AddDecraftCondition(global::System.Collections.Generic.IEnumerable<global::Terraria.Condition> conditions) { return default!; }
	public global::Terraria.Recipe DisableDecraft() { return default!; }
	public global::Terraria.Recipe AddConsumeIngredientCallback(global::Terraria.Recipe.IngredientQuantityCallback callback) { return default!; }
	public global::Terraria.Recipe SortBeforeFirstRecipesOf(global::System.Int32 itemId) { return default!; }
	public global::Terraria.Recipe SortAfterFirstRecipesOf(global::System.Int32 itemId) { return default!; }
	public global::Terraria.Recipe SortAfter(global::Terraria.Recipe recipe) { return default!; }
	public global::Terraria.Recipe Register() { return default!; }
	public global::System.Boolean HasResult(global::System.Int32 itemID) { return default!; }
	public global::System.Boolean HasResult(global::Terraria.ModLoader.ModItem item) { return default!; }
	public global::System.Boolean HasIngredient(global::System.Int32 itemID) { return default!; }
	public global::System.Boolean HasIngredient(global::Terraria.ModLoader.ModItem item) { return default!; }
	public global::System.Boolean RemoveIngredient(global::Terraria.Item item) { return default!; }
	public global::System.Boolean RemoveIngredient(global::System.Int32 itemID) { return default!; }
	public void DisableRecipe() { }
	public ref global::Terraria.Item get_createItem() { return ref __r638627710; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_requiredItem() { return ref __r1525292865; }
	public static void FindRecipes(global::System.Boolean canDelayCheck) { }
	public global::System.Boolean ContainsIngredient(global::System.Int32 itemType) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Item __r638627710;
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r1525292865;
}
public unsafe struct CombatText : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.CombatText __v;
	internal tml::Terraria.CombatText __Tml => __v;
	public CombatText(tml::Terraria.CombatText v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CombatText(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DamagedFriendly() { return ref __r681999974; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r1086308025; }
	public global::System.String get_text() { return default!; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_color() { return ref __r1588781348; }
	public ref global::System.Boolean get_active() { return ref __r1324995360; }
	public ref global::System.Int32 get_lifeTime() { return ref __r1165107573; }
	public ref global::System.Boolean get_crit() { return ref __r47649283; }
	public static global::System.Int32 NewText(global::Microsoft.Xna.Framework.Rectangle location, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Int32 amount, global::System.Boolean dramatic, global::System.Boolean dot) { return default!; }
	public static global::System.Int32 NewText(global::Microsoft.Xna.Framework.Rectangle location, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.String text, global::System.Boolean dramatic, global::System.Boolean dot) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.Color __r681999974;
	private static global::Microsoft.Xna.Framework.Vector2 __r1086308025;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1588781348;
	private static global::System.Boolean __r1324995360;
	private static global::System.Int32 __r1165107573;
	private static global::System.Boolean __r47649283;
}
public unsafe struct InventoryStorage : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public InventoryStorage(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::BunnyLoader.Interop.GameArray<global::Terraria.Item> get_item() { return ref __r811728684; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Item> __r811728684;
}
public unsafe struct Framing : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Framing __v;
	internal tml::Terraria.Framing __Tml => __v;
	public Framing(tml::Terraria.Framing v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Framing(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.Tile GetTileSafely(global::Microsoft.Xna.Framework.Vector2 position) { return default!; }
	public static global::Terraria.Tile GetTileSafely(global::Microsoft.Xna.Framework.Point pt) { return default!; }
	public static global::Terraria.Tile GetTileSafely(global::Terraria.DataStructures.Point16 pt) { return default!; }
	public static global::Terraria.Tile GetTileSafely(global::System.Int32 i, global::System.Int32 j) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class DelegateMethods {
	public unsafe class Minecart {
		public static ref global::System.Single get_rotation() { return ref tml::Terraria.DelegateMethods.Minecart.rotation; }
	}
	public static ref global::Microsoft.Xna.Framework.Vector3 get_v3_1() { return ref __r447138515; }
	public static ref global::Microsoft.Xna.Framework.Vector2 get_v2_1() { return ref __r445789911; }
	public static ref global::System.Single get_f_1() { return ref tml::Terraria.DelegateMethods.f_1; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_c_1() { return ref __r575836335; }
	public static ref global::Terraria.Enums.TileCuttingContext get_tilecut_0() { return ref __r224298162; }
	public static ref global::Terraria.Utils.TileActionAttempt get_CastLight() { return ref __r1462130200; }
	public static ref global::Terraria.Utils.TileActionAttempt get_CastLightOpen() { return ref __r141623510; }
	public static ref global::Terraria.Utils.TileActionAttempt get_CutTiles() { return ref __r431720226; }
	public static global::System.Boolean SpreadWater(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.DelegateMethods.SpreadWater(x, y); }
	public static global::System.Boolean SpreadHoney(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.DelegateMethods.SpreadHoney(x, y); }
	public static global::System.Boolean SpreadLava(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.DelegateMethods.SpreadLava(x, y); }
	public static global::System.Boolean SpreadDry(global::System.Int32 x, global::System.Int32 y) { return tml::Terraria.DelegateMethods.SpreadDry(x, y); }
	public static global::System.Boolean CastLightOpenFunc(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public static void RainbowLaserDraw(global::System.Int32 stage, out global::System.Single distCovered, out global::Microsoft.Xna.Framework.Rectangle frame, out global::Microsoft.Xna.Framework.Vector2 origin, out global::Microsoft.Xna.Framework.Graphics.Color color) { distCovered = default!; frame = default!; origin = default!; color = default!; }
	public static void LightningLaserDraw(global::System.Int32 stage, out global::System.Single distCovered, out global::Microsoft.Xna.Framework.Rectangle frame, out global::Microsoft.Xna.Framework.Vector2 origin, out global::Microsoft.Xna.Framework.Graphics.Color color) { distCovered = default!; frame = default!; origin = default!; color = default!; }
	private static global::Microsoft.Xna.Framework.Vector3 __r447138515;
	private static global::Microsoft.Xna.Framework.Vector2 __r445789911;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r575836335;
	private static global::Terraria.Enums.TileCuttingContext __r224298162;
	private static global::Terraria.Utils.TileActionAttempt __r1462130200;
	private static global::Terraria.Utils.TileActionAttempt __r141623510;
	private static global::Terraria.Utils.TileActionAttempt __r431720226;
}
public unsafe struct Liquid {
	private readonly tml::Terraria.Liquid __v;
	internal tml::Terraria.Liquid __Tml => __v;
	public Liquid(tml::Terraria.Liquid v) { this.__v = v; }
	public global::System.Int32 x;
	public global::System.Int32 y;
	public global::System.Int32 kill;
	public global::System.Int32 delay;
	public static ref global::System.Int32 get_numLiquid() { return ref tml::Terraria.Liquid.numLiquid; }
	public static ref global::System.Boolean get_quickSettle() { return ref tml::Terraria.Liquid.quickSettle; }
	public static void worldGenTilesIgnoreWater(global::System.Boolean ignoreSolids) { tml::Terraria.Liquid.worldGenTilesIgnoreWater(ignoreSolids); return; }
	public static void QuickWater(global::System.Int32 verbose, global::System.Int32 minY, global::System.Int32 maxY) { tml::Terraria.Liquid.QuickWater(verbose, minY, maxY); return; }
	public static void UpdateLiquid() { tml::Terraria.Liquid.UpdateLiquid(); return; }
}
public unsafe struct LiquidBuffer {
	private readonly tml::Terraria.LiquidBuffer __v;
	internal tml::Terraria.LiquidBuffer __Tml => __v;
	public LiquidBuffer(tml::Terraria.LiquidBuffer v) { this.__v = v; }
	public global::System.Int32 x;
	public global::System.Int32 y;
	public static ref global::System.Int32 get_numLiquidBuffer() { return ref tml::Terraria.LiquidBuffer.numLiquidBuffer; }
}
public unsafe class Ref<T0> {
	public T0 Value;
	public Ref() { }
	public Ref(T0 @value) { }
}
public unsafe struct NPCSpawnParams {
	private readonly tml::Terraria.NPCSpawnParams __v;
	internal tml::Terraria.NPCSpawnParams __Tml => __v;
	public NPCSpawnParams(tml::Terraria.NPCSpawnParams v) { this.__v = v; }
	public global::BunnyLoader.Interop.GameNullable<global::System.Single> sizeScaleOverride;
	public global::BunnyLoader.Interop.GameNullable<global::System.Int32> playerCountForMultiplayerDifficultyOverride;
	public global::BunnyLoader.Interop.GameNullable<global::System.Single> difficultyOverride;
}
public unsafe class UpstreamAssetExtensions {
	public static global::ReLogic.Content.Asset<M0> Request<M0>(global::ReLogic.Content.IAssetRepository repository, global::System.String assetName, global::ReLogic.Content.AssetRequestMode mode) where M0 : global::BunnyLoader.Interop.IGameObject { return default!; }
}
public unsafe struct ShoppingSettings {
	private readonly tml::Terraria.ShoppingSettings __v;
	internal tml::Terraria.ShoppingSettings __Tml => __v;
	public ShoppingSettings(tml::Terraria.ShoppingSettings v) { this.__v = v; }
	public global::System.Single PriceAdjustment;
	public global::BunnyLoader.Interop.GameString HappinessReport;
}
public unsafe class Wiring {
	public static void HitSwitchAndSync(global::System.Int32 i, global::System.Int32 j) { tml::Terraria.Wiring.HitSwitchAndSync(i, j); return; }
	public static ref global::System.Boolean get_running() { return ref tml::Terraria.Wiring.running; }
	public static void SkipWire(global::System.Int32 x, global::System.Int32 y) { tml::Terraria.Wiring.SkipWire(x, y); return; }
	public static global::System.Boolean CheckMech(global::System.Int32 i, global::System.Int32 j, global::System.Int32 time) { return tml::Terraria.Wiring.CheckMech(i, j, time); }
	public static global::Terraria.DataStructures.IEntitySource GetProjectileSource(global::System.Int32 sourceTileX, global::System.Int32 sourceTileY) { return default!; }
}
public unsafe struct SceneMetrics : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.SceneMetrics __v;
	internal tml::Terraria.SceneMetrics __Tml => __v;
	public SceneMetrics(tml::Terraria.SceneMetrics v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SceneMetrics(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.Int32 get_GraveyardTileMax() { return ref tml::Terraria.SceneMetrics.GraveyardTileMax; }
	public static ref global::System.Int32 get_GraveyardTileMin() { return ref tml::Terraria.SceneMetrics.GraveyardTileMin; }
	public static ref global::System.Int32 get_GraveyardTileThreshold() { return ref tml::Terraria.SceneMetrics.GraveyardTileThreshold; }
	public ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NPCBannerBuff() { return ref __r745086060; }
	public ref global::System.Boolean get_hasBanner() { return ref __r242965009; }
	public global::System.Int32 get_SandTileCount() { return default!; }
	public void set_SandTileCount(global::System.Int32 @value) { }
	public global::System.Int32 get_SnowTileCount() { return default!; }
	public void set_SnowTileCount(global::System.Int32 @value) { }
	public void set_HasClock(global::System.Boolean @value) { }
	public void set_HasCampfire(global::System.Boolean @value) { }
	public void set_HasHeartLantern(global::System.Boolean @value) { }
	public void set_ActiveFountainColor(global::System.Int32 @value) { }
	public global::System.Int32 GetTileCount(global::System.UInt16 tileId) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r745086060;
	private static global::System.Boolean __r242965009;
}
public unsafe class On_Player {
	public unsafe delegate global::System.Boolean orig_CheckMana_Item_int_bool_bool(global::Terraria.Player self, global::Terraria.Item item, global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana);
	public unsafe delegate global::System.Boolean hook_CheckMana_Item_int_bool_bool(global::Terraria.On_Player.orig_CheckMana_Item_int_bool_bool original, global::Terraria.Player self, global::Terraria.Item item, global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana);
	public unsafe delegate global::System.Boolean orig_CheckMana_int_bool_bool(global::Terraria.Player self, global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana);
	public unsafe delegate global::System.Boolean hook_CheckMana_int_bool_bool(global::Terraria.On_Player.orig_CheckMana_int_bool_bool orig, global::Terraria.Player self, global::System.Int32 amount, global::System.Boolean pay, global::System.Boolean blockQuickMana);
	public unsafe delegate global::System.Boolean orig_ItemCheck_CheckCanUse(global::Terraria.Player self, global::BunnyLoader.Compatibility.Items.Item sItem);
	public unsafe delegate global::System.Boolean hook_ItemCheck_CheckCanUse(global::Terraria.On_Player.orig_ItemCheck_CheckCanUse orig, global::Terraria.Player self, global::BunnyLoader.Compatibility.Items.Item sItem);
	public unsafe delegate void orig_dropItemCheck(global::Terraria.Player self);
	public unsafe delegate void hook_dropItemCheck(global::Terraria.On_Player.orig_dropItemCheck orig, global::Terraria.Player self);
	public unsafe delegate void orig_QuickMount(global::Terraria.Player self);
	public unsafe delegate void hook_QuickMount(global::Terraria.On_Player.orig_QuickMount orig, global::Terraria.Player self);
	public unsafe delegate void orig_QuickGrapple(global::Terraria.Player self);
	public unsafe delegate void hook_QuickGrapple(global::Terraria.On_Player.orig_QuickGrapple orig, global::Terraria.Player self);
	public unsafe delegate global::System.Boolean orig_IsItemSlotUnlockedAndUsable(global::Terraria.Player self, global::System.Int32 slot);
	public unsafe delegate global::System.Boolean hook_IsItemSlotUnlockedAndUsable(global::Terraria.On_Player.orig_IsItemSlotUnlockedAndUsable orig, global::Terraria.Player self, global::System.Int32 slot);
	public unsafe delegate void orig_GrantPrefixBenefits(global::Terraria.Player self, global::Terraria.Item item);
	public unsafe delegate void hook_GrantPrefixBenefits(global::Terraria.On_Player.orig_GrantPrefixBenefits orig, global::Terraria.Player self, global::Terraria.Item item);
	public unsafe delegate void orig_UpdateBiomes(global::Terraria.Player self);
	public unsafe delegate void hook_UpdateBiomes(global::Terraria.On_Player.orig_UpdateBiomes orig, global::Terraria.Player self);
	public unsafe delegate void orig_ApplyDamageToNPC_NPC_int_float_int_bool_PlayerNPCHitSource(global::Terraria.Player self, global::Terraria.NPC npc, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 direction, global::System.Boolean crit, global::Terraria.GameContent.PlayerNPCHitSource hitSource);
	public unsafe delegate void hook_ApplyDamageToNPC_NPC_int_float_int_bool_PlayerNPCHitSource(global::Terraria.On_Player.orig_ApplyDamageToNPC_NPC_int_float_int_bool_PlayerNPCHitSource orig, global::Terraria.Player self, global::Terraria.NPC npc, global::System.Int32 damage, global::System.Single knockback, global::System.Int32 direction, global::System.Boolean crit, global::Terraria.GameContent.PlayerNPCHitSource hitSource);
	public unsafe delegate void orig_DashMovement(global::Terraria.Player self);
	public unsafe delegate void hook_DashMovement(global::Terraria.On_Player.orig_DashMovement orig, global::Terraria.Player self);
	public unsafe delegate void orig_DoCommonDashHandle(global::Terraria.Player self, out global::System.Int32 dir, out global::System.Boolean dashing, global::Terraria.Player.DashStartAction dashStartAction);
	public unsafe delegate void hook_DoCommonDashHandle(global::Terraria.On_Player.orig_DoCommonDashHandle orig, global::Terraria.Player self, out global::System.Int32 dir, out global::System.Boolean dashing, global::Terraria.Player.DashStartAction dashStartAction);
	public unsafe delegate void orig_GrappleMovement(global::Terraria.Player self);
	public unsafe delegate void hook_GrappleMovement(global::Terraria.On_Player.orig_GrappleMovement orig, global::Terraria.Player self);
	public unsafe delegate void orig_SlopeDownMovement(global::Terraria.Player self);
	public unsafe delegate void hook_SlopeDownMovement(global::Terraria.On_Player.orig_SlopeDownMovement orig, global::Terraria.Player self);
	public unsafe delegate void orig_CollectTaxes(global::Terraria.Player self);
	public unsafe delegate void hook_CollectTaxes(global::Terraria.On_Player.orig_CollectTaxes orig, global::Terraria.Player self);
	public unsafe delegate void orig_UpdateControlHolds(global::Terraria.Player self);
	public unsafe delegate void hook_UpdateControlHolds(global::Terraria.On_Player.orig_UpdateControlHolds orig, global::Terraria.Player self);
	public unsafe delegate void orig_ResetVisibleAccessories(global::Terraria.Player self);
	public unsafe delegate void hook_ResetVisibleAccessories(global::Terraria.On_Player.orig_ResetVisibleAccessories orig, global::Terraria.Player self);
	public unsafe delegate void orig_UpdatePettingAnimal(global::Terraria.Player self);
	public unsafe delegate void hook_UpdatePettingAnimal(global::Terraria.On_Player.orig_UpdatePettingAnimal orig, global::Terraria.Player self);
	public unsafe delegate void orig_PlayerFrame(global::Terraria.Player self);
	public unsafe delegate void hook_PlayerFrame(global::Terraria.On_Player.orig_PlayerFrame orig, global::Terraria.Player self);
	public unsafe delegate void orig_UpdateVisibleAccessory(global::Terraria.Player self, global::System.Int32 itemSlot, global::Terraria.Item item);
	public unsafe delegate void hook_UpdateVisibleAccessory(global::Terraria.On_Player.orig_UpdateVisibleAccessory orig, global::Terraria.Player self, global::System.Int32 itemSlot, global::Terraria.Item item);
	public unsafe delegate void orig_Teleport(global::Terraria.Player self, global::Microsoft.Xna.Framework.Vector2 newPos, global::System.Int32 Style, global::System.Int32 extraInfo);
	public unsafe delegate void hook_Teleport(global::Terraria.On_Player.orig_Teleport orig, global::Terraria.Player self, global::Microsoft.Xna.Framework.Vector2 newPos, global::System.Int32 Style, global::System.Int32 extraInfo);
	public unsafe delegate void orig_PutHallowedArmorSetBonusOnCooldown(global::Terraria.Player self);
	public unsafe delegate void hook_PutHallowedArmorSetBonusOnCooldown(global::Terraria.On_Player.orig_PutHallowedArmorSetBonusOnCooldown orig, global::Terraria.Player self);
	public unsafe delegate void orig_PlaceThing_CannonBall(global::Terraria.Player self);
	public unsafe delegate void hook_PlaceThing_CannonBall(global::Terraria.On_Player.orig_PlaceThing_CannonBall orig, global::Terraria.Player self);
	public unsafe delegate void orig_ItemCheck_UseBossSpawners(global::Terraria.Player self, global::System.Int32 onWhichPlayer, global::Terraria.Item sItem);
	public unsafe delegate void hook_ItemCheck_UseBossSpawners(global::Terraria.On_Player.orig_ItemCheck_UseBossSpawners orig, global::Terraria.Player self, global::System.Int32 onWhichPlayer, global::Terraria.Item sItem);
	public unsafe delegate void orig_ItemCheck_UseEventItems(global::Terraria.Player self, global::Terraria.Item sItem);
	public unsafe delegate void hook_ItemCheck_UseEventItems(global::Terraria.On_Player.orig_ItemCheck_UseEventItems orig, global::Terraria.Player self, global::Terraria.Item sItem);
	public unsafe delegate void orig_ProcessHitAgainstNPC(global::Terraria.Player self, global::Terraria.Item sItem, global::Microsoft.Xna.Framework.Rectangle itemRectangle, global::System.Int32 originalDamage, global::System.Single knockBack, global::System.Int32 npcIndex);
	public unsafe delegate void hook_ProcessHitAgainstNPC(global::Terraria.On_Player.orig_ProcessHitAgainstNPC orig, global::Terraria.Player self, global::Terraria.Item sItem, global::Microsoft.Xna.Framework.Rectangle itemRectangle, global::System.Int32 originalDamage, global::System.Single knockBack, global::System.Int32 npcIndex);
	public unsafe delegate void orig_TryReplantingTree(global::Terraria.Player self);
	public unsafe delegate void hook_TryReplantingTree(global::Terraria.On_Player.orig_TryReplantingTree orig, global::Terraria.Player self);
	public unsafe delegate global::System.Int32 orig_GetPickaxeDamage(global::Terraria.Player self, global::System.Int32 x, global::System.Int32 y, global::System.Int32 pickPower, global::System.Int32 hitBufferIndex, global::Terraria.Tile tileTarget);
	public unsafe delegate global::System.Int32 hook_GetPickaxeDamage(global::Terraria.On_Player.orig_GetPickaxeDamage orig, global::Terraria.Player self, global::System.Int32 x, global::System.Int32 y, global::System.Int32 pickPower, global::System.Int32 hitBufferIndex, global::Terraria.Tile tileTarget);
	public unsafe delegate void orig_addDPS(global::Terraria.Player self, global::System.Int32 dmg);
	public unsafe delegate void hook_addDPS(global::Terraria.On_Player.orig_addDPS orig, global::Terraria.Player self, global::System.Int32 dmg);
	public unsafe delegate global::System.Int32 orig_getDPS(global::Terraria.Player self);
	public unsafe delegate global::System.Int32 hook_getDPS(global::Terraria.On_Player.orig_getDPS orig, global::Terraria.Player self);
	public unsafe delegate void orig_GetAnglerReward_MainReward(global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, global::System.Int32 questItemType, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate void hook_GetAnglerReward_MainReward(global::Terraria.On_Player.orig_GetAnglerReward_MainReward orig, global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, global::System.Int32 questItemType, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate void orig_GetAnglerReward_Bait(global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate void hook_GetAnglerReward_Bait(global::Terraria.On_Player.orig_GetAnglerReward_Bait orig, global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate void orig_GetAnglerReward_Money(global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate void hook_GetAnglerReward_Money(global::Terraria.On_Player.orig_GetAnglerReward_Money orig, global::Terraria.Player self, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 questsDone, global::System.Single rarityReduction, ref global::Terraria.GetItemSettings anglerRewardSettings);
	public unsafe delegate global::System.Boolean orig_ConsumeSolarFlare(global::Terraria.Player self);
	public unsafe delegate global::System.Boolean hook_ConsumeSolarFlare(global::Terraria.On_Player.orig_ConsumeSolarFlare orig, global::Terraria.Player self);
	public unsafe delegate void orig_KeyDoubleTap(global::Terraria.Player self, global::System.Int32 keyDir);
	public unsafe delegate void hook_KeyDoubleTap(global::Terraria.On_Player.orig_KeyDoubleTap orig, global::Terraria.Player self, global::System.Int32 keyDir);
	public static void add_CheckMana_Item_int_bool_bool(global::Terraria.On_Player.hook_CheckMana_Item_int_bool_bool @value) { }
	public static void add_CheckMana_int_bool_bool(global::Terraria.On_Player.hook_CheckMana_int_bool_bool @value) { }
	public static void add_ItemCheck_CheckCanUse(global::Terraria.On_Player.hook_ItemCheck_CheckCanUse @value) { }
	public static void add_dropItemCheck(global::Terraria.On_Player.hook_dropItemCheck @value) { }
	public static void add_QuickMount(global::Terraria.On_Player.hook_QuickMount @value) { }
	public static void add_QuickGrapple(global::Terraria.On_Player.hook_QuickGrapple @value) { }
	public static void add_IsItemSlotUnlockedAndUsable(global::Terraria.On_Player.hook_IsItemSlotUnlockedAndUsable @value) { }
	public static void add_GrantPrefixBenefits(global::Terraria.On_Player.hook_GrantPrefixBenefits @value) { }
	public static void add_UpdateBiomes(global::Terraria.On_Player.hook_UpdateBiomes @value) { }
	public static void remove_UpdateBiomes(global::Terraria.On_Player.hook_UpdateBiomes @value) { }
	public static void add_ApplyDamageToNPC_NPC_int_float_int_bool_PlayerNPCHitSource(global::Terraria.On_Player.hook_ApplyDamageToNPC_NPC_int_float_int_bool_PlayerNPCHitSource @value) { }
	public static void add_DashMovement(global::Terraria.On_Player.hook_DashMovement @value) { }
	public static void add_DoCommonDashHandle(global::Terraria.On_Player.hook_DoCommonDashHandle @value) { }
	public static void add_GrappleMovement(global::Terraria.On_Player.hook_GrappleMovement @value) { }
	public static void add_SlopeDownMovement(global::Terraria.On_Player.hook_SlopeDownMovement @value) { }
	public static void add_CollectTaxes(global::Terraria.On_Player.hook_CollectTaxes @value) { }
	public static void add_UpdateControlHolds(global::Terraria.On_Player.hook_UpdateControlHolds @value) { }
	public static void remove_UpdateControlHolds(global::Terraria.On_Player.hook_UpdateControlHolds @value) { }
	public static void add_ResetVisibleAccessories(global::Terraria.On_Player.hook_ResetVisibleAccessories @value) { }
	public static void add_UpdatePettingAnimal(global::Terraria.On_Player.hook_UpdatePettingAnimal @value) { }
	public static void add_PlayerFrame(global::Terraria.On_Player.hook_PlayerFrame @value) { }
	public static void add_UpdateVisibleAccessory(global::Terraria.On_Player.hook_UpdateVisibleAccessory @value) { }
	public static void add_Teleport(global::Terraria.On_Player.hook_Teleport @value) { }
	public static void add_PutHallowedArmorSetBonusOnCooldown(global::Terraria.On_Player.hook_PutHallowedArmorSetBonusOnCooldown @value) { }
	public static void add_PlaceThing_CannonBall(global::Terraria.On_Player.hook_PlaceThing_CannonBall @value) { }
	public static void add_ItemCheck_UseBossSpawners(global::Terraria.On_Player.hook_ItemCheck_UseBossSpawners @value) { }
	public static void add_ItemCheck_UseEventItems(global::Terraria.On_Player.hook_ItemCheck_UseEventItems @value) { }
	public static void add_ProcessHitAgainstNPC(global::Terraria.On_Player.hook_ProcessHitAgainstNPC @value) { }
	public static void add_TryReplantingTree(global::Terraria.On_Player.hook_TryReplantingTree @value) { }
	public static void add_GetPickaxeDamage(global::Terraria.On_Player.hook_GetPickaxeDamage @value) { }
	public static void add_addDPS(global::Terraria.On_Player.hook_addDPS @value) { }
	public static void remove_addDPS(global::Terraria.On_Player.hook_addDPS @value) { }
	public static void add_getDPS(global::Terraria.On_Player.hook_getDPS @value) { }
	public static void remove_getDPS(global::Terraria.On_Player.hook_getDPS @value) { }
	public static void add_GetAnglerReward_MainReward(global::Terraria.On_Player.hook_GetAnglerReward_MainReward @value) { }
	public static void add_GetAnglerReward_Bait(global::Terraria.On_Player.hook_GetAnglerReward_Bait @value) { }
	public static void add_GetAnglerReward_Money(global::Terraria.On_Player.hook_GetAnglerReward_Money @value) { }
	public static void add_ConsumeSolarFlare(global::Terraria.On_Player.hook_ConsumeSolarFlare @value) { }
	public static void add_KeyDoubleTap(global::Terraria.On_Player.hook_KeyDoubleTap @value) { }
}
public unsafe struct TileObject {
	private readonly tml::Terraria.TileObject __v;
	internal tml::Terraria.TileObject __Tml => __v;
	public TileObject(tml::Terraria.TileObject v) { this.__v = v; }
	public global::System.Int32 xCoord;
	public global::System.Int32 yCoord;
	public global::System.Int32 type;
	public global::System.Int32 style;
	public global::System.Int32 alternate;
	public global::System.Int32 random;
	public static global::System.Boolean Place(global::Terraria.TileObject toBePlaced) { return default!; }
	public static global::System.Boolean CanPlace(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, global::System.Int32 style, global::System.Int32 dir, out global::Terraria.TileObject objectData, global::System.Boolean onlyCheck, global::BunnyLoader.Interop.GameNullable<global::System.Int32> forcedRandom) { objectData = default!; return default!; }
}
public unsafe struct Lang : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Lang __v;
	internal tml::Terraria.Lang __Tml => __v;
	public Lang(tml::Terraria.Lang v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Lang(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.String SupportGlyphs(global::System.String text) { return default!; }
	public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> get_prefix() { return ref __r8679404; }
	public static global::Terraria.Localization.LocalizedText GetNPCName(global::System.Int32 netID) { return default!; }
	public static global::Terraria.Localization.LocalizedText GetItemName(global::System.Int32 id) { return default!; }
	public static global::System.String GetItemNameValue(global::System.Int32 id) { return tml::Terraria.Lang.GetItemNameValue(id); }
	public static global::System.String GetBuffName(global::System.Int32 id) { return tml::Terraria.Lang.GetBuffName(id); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameArray<global::Terraria.Localization.LocalizedText> __r8679404;
}
public unsafe struct TileColorCache {
	private readonly tml::Terraria.TileColorCache __v;
	internal tml::Terraria.TileColorCache __Tml => __v;
	public TileColorCache(tml::Terraria.TileColorCache v) { this.__v = v; }
	public global::System.Byte Color;
	public global::System.Boolean FullBright;
	public global::System.Boolean Invisible;
}
public enum BlockType : global::System.Int32 {
	Solid = 0,
	HalfBlock = 1,
	SlopeDownLeft = 2,
	SlopeDownRight = 3,
	SlopeUpLeft = 4,
	SlopeUpRight = 5,
}
public unsafe struct RecipeGroup : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.RecipeGroup __v;
	internal tml::Terraria.RecipeGroup __Tml => __v;
	public RecipeGroup(tml::Terraria.RecipeGroup v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public RecipeGroup(global::System.Func<global::System.String> getName, global::System.Int32[] validItems) { }
	public RecipeGroup(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Int32 RegisterGroup(global::System.String name, global::Terraria.RecipeGroup @group) { return default!; }
	public global::Terraria.RecipeGroup Add(global::System.Int32 itemID) { return default!; }
	public global::System.Int32 get_RegisteredId() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe interface ITileData {
}
public unsafe struct WaterfallManager : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WaterfallManager __v;
	internal tml::Terraria.WaterfallManager __Tml => __v;
	public WaterfallManager(tml::Terraria.WaterfallManager v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WaterfallManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::ReLogic.Content.AssetArray<global::Microsoft.Xna.Framework.Graphics.Texture2D> get_waterfallTexture() { return ref __r797409067; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::ReLogic.Content.AssetArray<global::Microsoft.Xna.Framework.Graphics.Texture2D> __r797409067;
}
public unsafe struct Star : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Star __v;
	internal tml::Terraria.Star __Tml => __v;
	public Star(tml::Terraria.Star v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Star(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r1962721653; }
	public ref global::System.Single get_scale() { return ref __r1000605938; }
	public ref global::System.Single get_rotation() { return ref __r1650042332; }
	public ref global::System.Int32 get_type() { return ref __r660977796; }
	public ref global::System.Single get_twinkle() { return ref __r1749771014; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector2 __r1962721653;
	private static global::System.Single __r1000605938;
	private static global::System.Single __r1650042332;
	private static global::System.Int32 __r660977796;
	private static global::System.Single __r1749771014;
}
public unsafe struct TileWallBrightnessInvisibilityData : global::Terraria.ITileData {
	private readonly tml::Terraria.TileWallBrightnessInvisibilityData __v;
	internal tml::Terraria.TileWallBrightnessInvisibilityData __Tml => __v;
	public TileWallBrightnessInvisibilityData(tml::Terraria.TileWallBrightnessInvisibilityData v) { this.__v = v; }
	public global::System.Byte get_Data() { return default!; }
	public global::System.Boolean get_IsTileInvisible() { return default!; }
	public void set_IsTileInvisible(global::System.Boolean @value) { }
	public global::System.Boolean get_IsWallInvisible() { return default!; }
	public void set_IsWallInvisible(global::System.Boolean @value) { }
	public global::System.Boolean get_IsTileFullbright() { return default!; }
	public void set_IsTileFullbright(global::System.Boolean @value) { }
	public global::System.Boolean get_IsWallFullbright() { return default!; }
	public void set_IsWallFullbright(global::System.Boolean @value) { }
}
public unsafe struct TileWallWireStateData : global::Terraria.ITileData {
	private readonly tml::Terraria.TileWallWireStateData __v;
	internal tml::Terraria.TileWallWireStateData __Tml => __v;
	public TileWallWireStateData(tml::Terraria.TileWallWireStateData v) { this.__v = v; }
	public global::System.Int16 TileFrameX;
	public global::System.Int16 TileFrameY;
	public global::System.Boolean get_HasTile() { return default!; }
	public void set_HasTile(global::System.Boolean @value) { }
	public global::System.Boolean get_IsActuated() { return default!; }
	public void set_IsActuated(global::System.Boolean @value) { }
	public global::System.Boolean get_HasActuator() { return default!; }
	public void set_HasActuator(global::System.Boolean @value) { }
	public global::System.Byte get_TileColor() { return default!; }
	public void set_TileColor(global::System.Byte @value) { }
	public global::System.Byte get_WallColor() { return default!; }
	public void set_WallColor(global::System.Byte @value) { }
	public global::System.Int32 get_TileFrameNumber() { return default!; }
	public void set_TileFrameNumber(global::System.Int32 @value) { }
	public global::System.Int32 get_WallFrameNumber() { return default!; }
	public void set_WallFrameNumber(global::System.Int32 @value) { }
	public global::System.Int32 get_WallFrameX() { return default!; }
	public void set_WallFrameX(global::System.Int32 @value) { }
	public global::System.Int32 get_WallFrameY() { return default!; }
	public void set_WallFrameY(global::System.Int32 @value) { }
	public global::System.Boolean get_IsHalfBlock() { return default!; }
	public void set_IsHalfBlock(global::System.Boolean @value) { }
	public global::Terraria.ID.SlopeType get_Slope() { return default!; }
	public void set_Slope(global::Terraria.ID.SlopeType @value) { }
	public global::System.Int32 get_WireData() { return default!; }
	public void set_WireData(global::System.Int32 @value) { }
	public global::System.Boolean get_RedWire() { return default!; }
	public void set_RedWire(global::System.Boolean @value) { }
	public global::System.Boolean get_GreenWire() { return default!; }
	public void set_GreenWire(global::System.Boolean @value) { }
	public global::System.Boolean get_BlueWire() { return default!; }
	public void set_BlueWire(global::System.Boolean @value) { }
	public global::System.Boolean get_YellowWire() { return default!; }
	public void set_YellowWire(global::System.Boolean @value) { }
	public global::System.Int32 get_NonFrameBits() { return default!; }
	public void SetAllBitsClearFrame(global::System.Int32 nonFrameBits) { }
}
public unsafe struct PopupText : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.PopupText __v;
	internal tml::Terraria.PopupText __Tml => __v;
	public PopupText(tml::Terraria.PopupText v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PopupText(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_position() { return ref __r2042451124; }
	public global::System.String get_name() { return default!; }
	public ref global::System.Boolean get_sonar() { return ref __r1825507995; }
	public static global::BunnyLoader.Interop.GameArray<global::Terraria.PopupText> get_popupText() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector2 __r2042451124;
	private static global::System.Boolean __r1825507995;
}
public unsafe struct IEntitySourceTarget : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.IEntitySourceTarget __v;
	internal tml::Terraria.IEntitySourceTarget __Tml => __v;
	public IEntitySourceTarget(tml::Terraria.IEntitySourceTarget v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IEntitySourceTarget(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct WhipSettings {
	private readonly tml::Terraria.WhipSettings __v;
	internal tml::Terraria.WhipSettings __Tml => __v;
	public WhipSettings(tml::Terraria.WhipSettings v) { this.__v = v; }
	public global::System.Int32 Segments;
	public global::System.Single RangeMultiplier;
}
public unsafe class BinaryVectorExtensions {
	public static void WritePackedVector2(global::System.IO.BinaryWriter writer, global::Microsoft.Xna.Framework.Vector2 @value) { }
	public static global::Microsoft.Xna.Framework.Vector2 ReadPackedVector2(global::System.IO.BinaryReader reader) { return default!; }
}
public unsafe class On_NPC {
	public unsafe delegate void orig_HitEffect_HitInfo(global::Terraria.NPC self, global::Terraria.NPC.HitInfo hit);
	public unsafe delegate void hook_HitEffect_HitInfo(global::Terraria.On_NPC.orig_HitEffect_HitInfo original, global::Terraria.NPC self, global::Terraria.NPC.HitInfo hit);
	public unsafe delegate void orig_SlimeRainSpawns(global::System.Int32 plr);
	public unsafe delegate void hook_SlimeRainSpawns(global::Terraria.On_NPC.orig_SlimeRainSpawns orig, global::System.Int32 plr);
	public unsafe delegate void orig_NPCLoot(global::Terraria.NPC self);
	public unsafe delegate void hook_NPCLoot(global::Terraria.On_NPC.orig_NPCLoot orig, global::Terraria.NPC self);
	public unsafe delegate void orig_SpawnBoss(global::System.Int32 spawnPositionX, global::System.Int32 spawnPositionY, global::System.Int32 Type, global::System.Int32 targetPlayerIndex, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3);
	public unsafe delegate void hook_SpawnBoss(global::Terraria.On_NPC.orig_SpawnBoss orig, global::System.Int32 spawnPositionX, global::System.Int32 spawnPositionY, global::System.Int32 Type, global::System.Int32 targetPlayerIndex, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3);
	public unsafe delegate global::System.Int32 orig_NewNPC(global::Terraria.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target);
	public unsafe delegate global::System.Int32 hook_NewNPC(global::Terraria.On_NPC.orig_NewNPC orig, global::Terraria.DataStructures.IEntitySource source, global::System.Int32 X, global::System.Int32 Y, global::System.Int32 Type, global::System.Int32 Start, global::System.Single ai0, global::System.Single ai1, global::System.Single ai2, global::System.Single ai3, global::System.Int32 Target);
	public unsafe delegate global::System.Boolean orig_RerollVariation(global::Terraria.NPC self);
	public unsafe delegate global::System.Boolean hook_RerollVariation(global::Terraria.On_NPC.orig_RerollVariation orig, global::Terraria.NPC self);
	public unsafe delegate void orig_ApplyTileCollision(global::Terraria.NPC self, global::System.Boolean fall, global::Microsoft.Xna.Framework.Vector2 cPosition, global::System.Int32 cWidth, global::System.Int32 cHeight);
	public unsafe delegate void hook_ApplyTileCollision(global::Terraria.On_NPC.orig_ApplyTileCollision orig, global::Terraria.NPC self, global::System.Boolean fall, global::Microsoft.Xna.Framework.Vector2 cPosition, global::System.Int32 cWidth, global::System.Int32 cHeight);
	public static void add_HitEffect_HitInfo(global::Terraria.On_NPC.hook_HitEffect_HitInfo @value) { }
	public static void add_SlimeRainSpawns(global::Terraria.On_NPC.hook_SlimeRainSpawns @value) { }
	public static void add_NPCLoot(global::Terraria.On_NPC.hook_NPCLoot @value) { }
	public static void add_SpawnBoss(global::Terraria.On_NPC.hook_SpawnBoss @value) { }
	public static void add_NewNPC(global::Terraria.On_NPC.hook_NewNPC @value) { }
	public static void add_RerollVariation(global::Terraria.On_NPC.hook_RerollVariation @value) { }
	public static void add_ApplyTileCollision(global::Terraria.On_NPC.hook_ApplyTileCollision @value) { }
}
public unsafe class On_Item {
	public unsafe delegate void orig_GetShimmered(global::BunnyLoader.Compatibility.Items.Item self);
	public unsafe delegate void hook_GetShimmered(global::Terraria.On_Item.orig_GetShimmered orig, global::BunnyLoader.Compatibility.Items.Item self);
	public unsafe delegate global::System.String orig_AffixName(global::Terraria.Item self);
	public unsafe delegate global::System.String hook_AffixName(global::Terraria.On_Item.orig_AffixName orig, global::Terraria.Item self);
	public unsafe delegate global::System.Boolean orig_CanFillEmptyAmmoSlot(global::Terraria.Item self);
	public unsafe delegate global::System.Boolean hook_CanFillEmptyAmmoSlot(global::Terraria.On_Item.orig_CanFillEmptyAmmoSlot orig, global::Terraria.Item self);
	public static void add_GetShimmered(global::Terraria.On_Item.hook_GetShimmered @value) { }
	public static void add_AffixName(global::Terraria.On_Item.hook_AffixName @value) { }
	public static void add_CanFillEmptyAmmoSlot(global::Terraria.On_Item.hook_CanFillEmptyAmmoSlot @value) { }
}
public unsafe struct HitTile : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.HitTile __v;
	internal tml::Terraria.HitTile __Tml => __v;
	public HitTile(tml::Terraria.HitTile v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public HitTile(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Int32 HitObject(global::System.Int32 x, global::System.Int32 y, global::System.Int32 hitType) { return default!; }
	public global::System.Int32 AddDamage(global::System.Int32 tileId, global::System.Int32 damageAmount, global::System.Boolean updateAmount) { return default!; }
	public void Prune() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class On_Collision {
	public unsafe delegate global::Microsoft.Xna.Framework.Vector2 orig_TileCollision(global::Microsoft.Xna.Framework.Vector2 oldPosition, global::Microsoft.Xna.Framework.Vector2 oldVelocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean fallThrough, global::System.Boolean fall2, global::System.Int32 gravDir, global::System.Boolean ignoreDoors, global::System.Boolean ignoreAetheriumPlatforms, global::System.Boolean hoik);
	public unsafe delegate global::Microsoft.Xna.Framework.Vector2 hook_TileCollision(global::Terraria.On_Collision.orig_TileCollision orig, global::Microsoft.Xna.Framework.Vector2 oldPosition, global::Microsoft.Xna.Framework.Vector2 oldVelocity, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean fallThrough, global::System.Boolean fall2, global::System.Int32 gravDir, global::System.Boolean ignoreDoors, global::System.Boolean ignoreAetheriumPlatforms, global::System.Boolean hoik);
	public unsafe delegate global::System.Boolean orig_SolidCollision_Vector2_int_int(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height);
	public unsafe delegate global::System.Boolean hook_SolidCollision_Vector2_int_int(global::Terraria.On_Collision.orig_SolidCollision_Vector2_int_int orig, global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height);
	public unsafe delegate global::System.Boolean orig_SolidCollision_Vector2_int_int_bool(global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean acceptTopSurfaces);
	public unsafe delegate global::System.Boolean hook_SolidCollision_Vector2_int_int_bool(global::Terraria.On_Collision.orig_SolidCollision_Vector2_int_int_bool orig, global::Microsoft.Xna.Framework.Vector2 Position, global::System.Int32 Width, global::System.Int32 Height, global::System.Boolean acceptTopSurfaces);
	public static void add_TileCollision(global::Terraria.On_Collision.hook_TileCollision @value) { }
	public static void add_SolidCollision_Vector2_int_int(global::Terraria.On_Collision.hook_SolidCollision_Vector2_int_int @value) { }
	public static void add_SolidCollision_Vector2_int_int_bool(global::Terraria.On_Collision.hook_SolidCollision_Vector2_int_int_bool @value) { }
}
public unsafe struct NewProjectileModifier : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.NewProjectileModifier __v;
	internal tml::Terraria.NewProjectileModifier __Tml => __v;
	public NewProjectileModifier(tml::Terraria.NewProjectileModifier v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public NewProjectileModifier(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct Rain : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.Rain __v;
	internal tml::Terraria.Rain __Tml => __v;
	public Rain(tml::Terraria.Rain v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Rain(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_velocity() { return ref __r73476266; }
	public ref global::System.Single get_rotation() { return ref __r1299170626; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Vector2 __r73476266;
	private static global::System.Single __r1299170626;
}
public unsafe struct RemoteClient : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.RemoteClient __v;
	internal tml::Terraria.RemoteClient __Tml => __v;
	public RemoteClient(tml::Terraria.RemoteClient v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public RemoteClient(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void CheckSection(global::System.Int32 playerIndex, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 fluff) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct AdvancedPopupRequest {
	private readonly tml::Terraria.AdvancedPopupRequest __v;
	internal tml::Terraria.AdvancedPopupRequest __Tml => __v;
	public AdvancedPopupRequest(tml::Terraria.AdvancedPopupRequest v) { this.__v = v; }
	public global::BunnyLoader.Interop.GameString Text;
	public global::Microsoft.Xna.Framework.Graphics.Color Color;
	public global::System.Int32 DurationInFrames;
	public global::Microsoft.Xna.Framework.Vector2 Velocity;
}
}
