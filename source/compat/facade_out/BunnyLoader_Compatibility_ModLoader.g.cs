#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.ModLoader {
public abstract unsafe class GlobalItem : global::Terraria.ModLoader.GlobalItem, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalItem() : base() { }
	public virtual global::System.Boolean AppliesToEntity(global::Terraria.Item entity, global::System.Boolean lateInstantiation) { return default!; }
	public virtual global::System.Boolean AppliesToEntity(global::BunnyLoader.Compatibility.Items.Item entity, global::System.Boolean lateInstantiation) { return default!; }
	public virtual global::Terraria.ModLoader.GlobalItem NewInstance(global::Terraria.Item entity) { return default!; }
	public virtual global::BunnyLoader.Compatibility.ModLoader.GlobalItem NewInstance(global::BunnyLoader.Compatibility.Items.Item entity) { return default!; }
	public virtual global::Terraria.ModLoader.GlobalItem Clone(global::Terraria.Item @from, global::Terraria.Item to) { return default!; }
	public virtual global::BunnyLoader.Compatibility.ModLoader.GlobalItem Clone(global::BunnyLoader.Compatibility.Items.Item @from, global::BunnyLoader.Compatibility.Items.Item to) { return default!; }
	public virtual void SetDefaults(global::BunnyLoader.Compatibility.Items.Item entity) { }
	public virtual global::System.Boolean CanStack(global::BunnyLoader.Compatibility.Items.Item destination, global::BunnyLoader.Compatibility.Items.Item source) { return default!; }
	public virtual void OnStack(global::BunnyLoader.Compatibility.Items.Item destination, global::BunnyLoader.Compatibility.Items.Item source, global::System.Int32 numToTransfer) { }
	public virtual void SplitStack(global::BunnyLoader.Compatibility.Items.Item destination, global::BunnyLoader.Compatibility.Items.Item source, global::System.Int32 numToTransfer) { }
	public virtual void OnConsumeItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual void OnCreated(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.DataStructures.ItemCreationContext context) { }
	public virtual void OnSpawn(global::BunnyLoader.Compatibility.Items.Item item, global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean CanUseItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyWeaponDamage(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier damage) { }
	public virtual void ModifyWeaponCrit(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Single crit) { }
	public virtual void ModifyWeaponKnockback(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier knockback) { }
	public virtual void ModifyItemScale(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Single scale) { }
	public virtual void UseItemHitbox(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Rectangle hitbox, ref global::System.Boolean noHitbox) { }
	public virtual void MeleeEffects(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual void PreReforge(global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual void PostReforge(global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual global::System.Boolean CanResearch(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void OnResearched(global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean fullyResearched) { }
	public virtual void UseItemFrame(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual void HoldItemFrame(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual global::System.Boolean AltFunctionUse(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseTimeMultiplier(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseAnimationMultiplier(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseSpeedMultiplier(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanAutoReuseItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanConsumeBait(global::BunnyLoader.Compatibility.Items.Item bait, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean NeedsAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanChooseAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeChosenAsAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void PickAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player, ref global::System.Int32 type, ref global::System.Single speed, ref global::Terraria.ModLoader.StatModifier damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean CanConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanBeConsumedAsAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void OnConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { }
	public virtual void OnConsumedAsAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { }
	public virtual void ModifyManaCost(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Single reduce, ref global::System.Single mult) { }
	public virtual void OnMissingMana(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Int32 neededMana) { }
	public virtual void OnConsumeMana(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Int32 manaConsumed) { }
	public virtual global::System.Boolean CanShoot(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyShootStats(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean Shoot(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> UseItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void UseAnimation(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> AltFunctionIcon(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Boolean alternative) { return default!; }
	public virtual void HoldItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual void UseStyle(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public virtual void HoldStyle(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public virtual void UpdateInventory(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual void UpdateEquip(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual void UpdateAccessory(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateVanity(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual global::System.String IsArmorSet(global::BunnyLoader.Compatibility.Items.Item head, global::BunnyLoader.Compatibility.Items.Item body, global::BunnyLoader.Compatibility.Items.Item legs) { return default!; }
	public virtual void VerticalWingSpeeds(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Single ascentWhenFalling, ref global::System.Single ascentWhenRising, ref global::System.Single maxCanAscendMultiplier, ref global::System.Single maxAscentMultiplier, ref global::System.Single constantAscend) { }
	public virtual void HorizontalWingSpeeds(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Single speed, ref global::System.Single acceleration) { }
	public virtual global::System.Boolean CanAccessoryBeEquippedWith(global::BunnyLoader.Compatibility.Items.Item equippedItem, global::BunnyLoader.Compatibility.Items.Item incomingItem, global::Terraria.Player player) { return default!; }
	public virtual void GetHealLife(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void GetHealMana(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void ModifyPotionDelay(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Int32 baseDelay) { }
	public virtual global::System.Boolean ApplyPotionDelay(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Int32 potionDelay) { return default!; }
	public virtual void GrabRange(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, ref global::System.Int32 grabRange) { }
	public virtual global::System.Boolean GrabStyle(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanPickup(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean OnPickup(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean ItemSpace(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void NetSend(global::BunnyLoader.Compatibility.Items.Item item, global::System.IO.BinaryWriter writer) { }
	public virtual void NetReceive(global::BunnyLoader.Compatibility.Items.Item item, global::System.IO.BinaryReader reader) { }
	public virtual void SaveData(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void Update(global::BunnyLoader.Compatibility.Items.Item item, ref global::System.Single gravity, ref global::System.Single maxFallSpeed) { }
	public virtual void PostUpdate(global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual global::System.Boolean CanStackInWorld(global::BunnyLoader.Compatibility.Items.Item destination, global::BunnyLoader.Compatibility.Items.Item source) { return default!; }
	public virtual void ModifyItemLoot(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.ModLoader.ItemLoot itemLoot) { }
	public virtual global::System.Boolean AllowPrefix(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 pre) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::BunnyLoader.Compatibility.Items.Item item, global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 pre, global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 pre, global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Boolean CanRightClick(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void RightClick(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual global::System.Boolean ConsumeItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyTooltips(global::BunnyLoader.Compatibility.Items.Item item, global::System.Collections.Generic.List<global::Terraria.ModLoader.TooltipLine> tooltips) { }
	public virtual global::System.Boolean PreDrawTooltip(global::BunnyLoader.Compatibility.Items.Item item, global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.TooltipLine> lines, ref global::System.Int32 x, ref global::System.Int32 y) { return default!; }
	public virtual void PostDrawTooltip(global::BunnyLoader.Compatibility.Items.Item item, global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.DrawableTooltipLine> lines) { }
	public virtual global::System.Boolean PreDrawTooltipLine(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.ModLoader.DrawableTooltipLine line, ref global::System.Int32 yOffset) { return default!; }
	public virtual void PostDrawTooltipLine(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.ModLoader.DrawableTooltipLine line) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Boolean PreDrawInInventory(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { return default!; }
	public virtual void PostDrawInInventory(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { }
	public virtual global::System.Boolean DrawInventorySprite(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { return default!; }
	public virtual global::System.Boolean CanEquipAccessory(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Int32 slot, global::System.Boolean modded) { return default!; }
	public virtual void UpdateVisibleAccessory(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateItemDye(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::System.Int32 dye, global::System.Boolean hideVisual) { }
	public virtual void UpdateInfoAccessory(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { }
	public virtual global::System.Nullable<global::System.Boolean> CanCatchNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC target, global::Terraria.Player player) { return default!; }
	public virtual void OnCatchNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC npc, global::Terraria.Player player, global::System.Boolean failed) { }
	public virtual void ModifyResearchSorting(global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.ID.ContentSamples.CreativeHelper.ItemGroup itemGroup) { }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanMeleeAttackCollideWithNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox, global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual void ModifyHitNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Boolean CanHitPvp(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.Player target) { return default!; }
	public virtual void ModifyHitPvp(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void OnHitPvp(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.Player target, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual global::System.Boolean ReforgePrice(global::BunnyLoader.Compatibility.Items.Item item, ref global::System.Int64 reforgePrice, ref global::System.Boolean canApplyDiscount) { return default!; }
	public virtual global::System.Boolean CanReforge(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void ApplyPrefix(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 pre) { }
	public virtual void PreModifyItemDraw(global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::Terraria.DataStructures.DrawData drawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> coloredDrawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> glowMaskDrawData) { }
	public virtual void PostModifyItemDraw(global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, global::Terraria.DataStructures.DrawData drawData, global::System.Nullable<global::Terraria.DataStructures.DrawData> coloredDrawData, global::System.Nullable<global::Terraria.DataStructures.DrawData> glowmaskDrawData) { }
	public virtual global::System.Boolean Shoot(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player, global::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Boolean PreDrawInWorld(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, ref global::System.Single rotation, ref global::System.Single scale, global::System.Int32 whoAmI) { return default!; }
	public virtual void PostDrawInWorld(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, global::System.Single rotation, global::System.Single scale, global::System.Int32 whoAmI) { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe interface ILoot {
	public abstract global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> Get(global::System.Boolean includeGlobalDrops);
	public abstract global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry);
	public virtual global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::BunnyLoader.Interop.DropRules.IItemDropRule entry) { return default!; }
	public abstract global::Terraria.GameContent.ItemDropRules.IItemDropRule Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry);
	public abstract void RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops);
}
public abstract unsafe class ModPrefix : global::Terraria.ModLoader.ModPrefix, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModPrefix() : base() { }
	public virtual global::System.Single RollChance(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Boolean CanRoll(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Boolean AllStatChangesHaveEffectOn(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void Apply(global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.TooltipLine> GetTooltipLines(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModPlayer : global::Terraria.ModLoader.ModPlayer, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModPlayer() : base() { }
	public new virtual global::System.Collections.Generic.IEnumerable<global::BunnyLoader.Compatibility.Items.Item> AddStartingItems(global::System.Boolean mediumCoreDeath) { return default!; }
	public virtual void ModifyStartingInventory(global::System.Collections.Generic.IReadOnlyDictionary<global::System.String, global::System.Collections.Generic.List<global::BunnyLoader.Compatibility.Items.Item>> itemsByMod, global::System.Boolean mediumCoreDeath) { }
	public virtual void ModifyCaughtFish(global::BunnyLoader.Compatibility.Items.Item fish) { }
	public virtual global::System.Nullable<global::System.Boolean> CanConsumeBait(global::BunnyLoader.Compatibility.Items.Item bait) { return default!; }
	public virtual void GetFishingLevel(global::BunnyLoader.Compatibility.Items.Item fishingRod, global::BunnyLoader.Compatibility.Items.Item bait, ref global::System.Single fishingLevel) { }
	public virtual void OnConsumeMana(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 manaConsumed) { }
	public virtual void ModifyManaCost(global::BunnyLoader.Compatibility.Items.Item item, ref global::System.Single reduce, ref global::System.Single mult) { }
	public virtual void OnMissingMana(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 neededMana) { }
	public virtual void GetHealLife(global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void GetHealMana(global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual global::System.Boolean CanUseItem(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Boolean CanConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo) { return default!; }
	public virtual void OnConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::BunnyLoader.Compatibility.Items.Item ammo) { }
	public virtual void ModifyWeaponDamage(global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.ModLoader.StatModifier damage) { }
	public virtual void ModifyWeaponCrit(global::BunnyLoader.Compatibility.Items.Item item, ref global::System.Single crit) { }
	public virtual void ModifyWeaponKnockback(global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.ModLoader.StatModifier knockback) { }
	public virtual void ModifyItemScale(global::BunnyLoader.Compatibility.Items.Item item, ref global::System.Single scale) { }
	public virtual void MeleeEffects(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual global::System.Single UseTimeMultiplier(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Single UseAnimationMultiplier(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Single UseSpeedMultiplier(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanAutoReuseItem(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void CopyClientState(global::BunnyLoader.Compatibility.ModLoader.ModPlayer targetCopy) { }
	public virtual void SendClientChanges(global::BunnyLoader.Compatibility.ModLoader.ModPlayer clientPlayer) { }
	public virtual global::System.Boolean ApplyPotionDelay(global::BunnyLoader.Compatibility.Items.Item item, global::System.Int32 potionDelay) { return default!; }
	public virtual global::System.Boolean Shoot(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Boolean CanShoot(global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void ModifyShootStats(global::BunnyLoader.Compatibility.Items.Item item, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean Shoot(global::BunnyLoader.Compatibility.Items.Item item, global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Boolean HoverSlot(global::BunnyLoader.Compatibility.Items.Item[] inventory, global::System.Int32 context, global::System.Int32 slot) { return default!; }
	public virtual global::System.Boolean ShiftClickSlot(global::BunnyLoader.Compatibility.Items.Item[] inventory, global::System.Int32 context, global::System.Int32 slot) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanCatchNPC(global::Terraria.NPC target, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void OnCatchNPC(global::Terraria.NPC npc, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean failed) { }
	public virtual global::System.Boolean CanBuyItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Boolean CanBuyItem(global::Terraria.NPC vendor, global::BunnyLoader.Compatibility.Items.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void PostBuyItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual void PostBuyItem(global::Terraria.NPC vendor, global::BunnyLoader.Compatibility.Items.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual global::System.Boolean CanSellItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Boolean CanSellItem(global::Terraria.NPC vendor, global::BunnyLoader.Compatibility.Items.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void PostSellItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual void PostSellItem(global::Terraria.NPC vendor, global::BunnyLoader.Compatibility.Items.Item[] shopInventory, global::BunnyLoader.Compatibility.Items.Item item) { }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPCWithItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanMeleeAttackCollideWithNPC(global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox, global::Terraria.NPC target) { return default!; }
	public virtual void ModifyHitNPCWithItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitNPCWithItem(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Boolean CanHitPvp(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player target) { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModNPC : global::Terraria.ModLoader.ModNPC, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModNPC() : base() { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeCaughtBy(global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void OnCaughtBy(global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean failed) { }
	public virtual global::System.Nullable<global::System.Boolean> CanCollideWithPlayerMeleeAttack(global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Rectangle meleeAttackHitbox) { return default!; }
	public virtual void ModifyHitByItem(global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitByItem(global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void ModifyActiveShop(global::System.String shopName, global::BunnyLoader.Compatibility.Items.Item[] items) { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModGore : global::Terraria.ModLoader.ModGore, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModGore() : base() { }
	public virtual void OnSpawn(global::Terraria.Gore gore, global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModTile : global::Terraria.ModLoader.ModTile, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModTile() : base() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class GlobalNPC : global::Terraria.ModLoader.GlobalNPC, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalNPC() : base() { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeCaughtBy(global::Terraria.NPC npc, global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.Player player) { return default!; }
	public virtual void OnCaughtBy(global::Terraria.NPC npc, global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::System.Boolean failed) { }
	public virtual void ModifyActiveShop(global::Terraria.NPC npc, global::System.String shopName, global::BunnyLoader.Compatibility.Items.Item[] items) { }
	public virtual void ModifyHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual void OnHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Nullable<global::System.Boolean> CanCollideWithPlayerMeleeAttack(global::Terraria.NPC npc, global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item, global::Microsoft.Xna.Framework.Rectangle meleeAttackHitbox) { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModItem : global::Terraria.ModLoader.ModItem, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModItem() : base() { }
	public new global::BunnyLoader.Compatibility.Items.Item Item { get { return new global::BunnyLoader.Compatibility.Items.Item(((tml::Terraria.ModLoader.ModItem)this).Item); } }
	public virtual global::Terraria.ModLoader.ModItem Clone(global::Terraria.Item entity) { return default!; }
	public virtual global::BunnyLoader.Compatibility.ModLoader.ModItem Clone(global::BunnyLoader.Compatibility.Items.Item entity) { return default!; }
	public virtual global::System.Boolean CanStack(global::BunnyLoader.Compatibility.Items.Item source) { return default!; }
	public virtual global::System.Boolean CanStackInWorld(global::BunnyLoader.Compatibility.Items.Item source) { return default!; }
	public virtual void OnStack(global::BunnyLoader.Compatibility.Items.Item source, global::System.Int32 numToTransfer) { }
	public virtual void SplitStack(global::BunnyLoader.Compatibility.Items.Item source, global::System.Int32 numToTransfer) { }
	public virtual global::System.Boolean CanConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanChooseAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeChosenAsAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void PickAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player, ref global::System.Int32 type, ref global::System.Single speed, ref global::Terraria.ModLoader.StatModifier damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean CanBeConsumedAsAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void OnConsumeAmmo(global::BunnyLoader.Compatibility.Items.Item ammo, global::Terraria.Player player) { }
	public virtual void OnConsumedAsAmmo(global::BunnyLoader.Compatibility.Items.Item weapon, global::Terraria.Player player) { }
	public virtual global::System.Boolean IsArmorSet(global::BunnyLoader.Compatibility.Items.Item head, global::BunnyLoader.Compatibility.Items.Item body, global::BunnyLoader.Compatibility.Items.Item legs) { return default!; }
	public virtual global::System.Boolean CanAccessoryBeEquippedWith(global::BunnyLoader.Compatibility.Items.Item equippedItem, global::BunnyLoader.Compatibility.Items.Item incomingItem, global::Terraria.Player player) { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModWall : global::Terraria.ModLoader.ModWall, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModWall() : base() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe struct NPCLoot : global::BunnyLoader.Compatibility.ModLoader.ILoot {
	public NPCLoot(global::System.Int32 npcNetId, global::Terraria.GameContent.ItemDropRules.ItemDropDatabase database) { }
	public global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> Get(global::System.Boolean includeGlobalDrops) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::BunnyLoader.Interop.DropRules.IItemDropRule entry) { return default!; }
	public void RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public unsafe struct GlobalLoot : global::BunnyLoader.Compatibility.ModLoader.ILoot {
	public GlobalLoot(global::Terraria.GameContent.ItemDropRules.ItemDropDatabase database) { }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::BunnyLoader.Interop.DropRules.IItemDropRule entry) { return default!; }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public unsafe class AutoloadBossHeadAttribute {
	public AutoloadBossHeadAttribute() { }
}
public unsafe class AutoloadHeadAttribute {
	public AutoloadHeadAttribute() { }
}
}
