#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ModLoader {
public abstract unsafe class ModItem : tml::Terraria.ModLoader.ModItem, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModItem() : base() { }
	public virtual void Update(ref global::System.Single gravity, ref global::System.Single maxFallSpeed) { }
	public virtual void Update(global::Terraria.WorldItem item, ref global::System.Single gravity, ref global::System.Single maxFallSpeed) { }
	public virtual void PostUpdate() { }
	public new ref global::Terraria.Item Item { get { return ref __p1743674566; } }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public new virtual global::Terraria.Localization.LocalizedText Tooltip { get { return default!; } }
	protected new virtual global::Terraria.Item CreateTemplateEntity() { return default!; }
	public virtual void OnCraft(global::Terraria.Recipe recipe) { }
	public virtual global::System.Boolean AltFunctionUse(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanHitPvp(global::Terraria.Player player, global::Terraria.Player target) { return default!; }
	public virtual void UseItemFrame(global::Terraria.Player player) { }
	public virtual void MeleeEffects(global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual void ModifyManaCost(global::Terraria.Player player, ref global::System.Single reduce, ref global::System.Single mult) { }
	public virtual void OnConsumeMana(global::Terraria.Player player, global::System.Int32 manaConsumed) { }
	public virtual void OnMissingMana(global::Terraria.Player player, global::System.Int32 neededMana) { }
	public virtual void OnConsumeItem(global::Terraria.Player player) { }
	public virtual global::System.Boolean CanStack(global::Terraria.Item source) { return default!; }
	public virtual global::System.Boolean CanStackInWorld(global::Terraria.WorldItem destination, global::Terraria.WorldItem source) { return default!; }
	public virtual global::System.Boolean CanStackInWorld(global::Terraria.Item source) { return default!; }
	public virtual void OnStack(global::Terraria.Item source, global::System.Int32 numToTransfer) { }
	public virtual void SplitStack(global::Terraria.Item source, global::System.Int32 numToTransfer) { }
	public new global::Terraria.Recipe CreateRecipe(global::System.Int32 amount) { return default!; }
	public virtual void OnCreated(global::Terraria.DataStructures.ItemCreationContext context) { }
	public virtual void OnSpawn(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean CanUseItem(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanShoot(global::Terraria.Player player) { return default!; }
	public virtual void ModifyShootStats(global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean Shoot(global::Terraria.Player player, global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual void UseItemHitbox(global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Rectangle hitbox, ref global::System.Boolean noHitbox) { }
	public virtual global::System.Boolean CanConsumeAmmo(global::Terraria.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean NeedsAmmo(global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanChooseAmmo(global::Terraria.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeChosenAsAmmo(global::Terraria.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void PickAmmo(global::Terraria.Item weapon, global::Terraria.Player player, ref global::System.Int32 type, ref global::System.Single speed, ref global::Terraria.ModLoader.StatModifier damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean CanBeConsumedAsAmmo(global::Terraria.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void OnConsumeAmmo(global::Terraria.Item ammo, global::Terraria.Player player) { }
	public virtual void OnConsumedAsAmmo(global::Terraria.Item weapon, global::Terraria.Player player) { }
	public virtual global::System.Single UseTimeMultiplier(global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseAnimationMultiplier(global::Terraria.Player player) { return default!; }
	public virtual void HoldItemFrame(global::Terraria.Player player) { }
	public virtual global::System.Single UseSpeedMultiplier(global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanCatchNPC(global::Terraria.NPC target, global::Terraria.Player player) { return default!; }
	public virtual void OnCatchNPC(global::Terraria.NPC npc, global::Terraria.Player player, global::System.Boolean failed) { }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPC(global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanMeleeAttackCollideWithNPC(global::Microsoft.Xna.Framework.Rectangle meleeAttackHitbox, global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual void OnHitNPC(global::Terraria.Player player, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void ModifyHitNPC(global::Terraria.Player player, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void ModifyItemScale(global::Terraria.Player player, ref global::System.Single scale) { }
	public virtual void OnHitPvp(global::Terraria.Player player, global::Terraria.Player target, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual void ModifyHitPvp(global::Terraria.Player player, global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual global::System.Nullable<global::System.Boolean> CanAutoReuseItem(global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> UseItem(global::Terraria.Player player) { return default!; }
	public virtual void UseAnimation(global::Terraria.Player player) { }
	public virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> AltFunctionIcon(global::Terraria.Player player, global::System.Boolean alternative) { return default!; }
	public virtual void HoldItem(global::Terraria.Player player) { }
	public virtual void UseStyle(global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public virtual void HoldStyle(global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public new virtual global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> HoldoutOffset() { return default!; }
	public new virtual global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> HoldoutOrigin() { return default!; }
	public virtual void UpdateInventory(global::Terraria.Player player) { }
	public virtual void UpdateEquip(global::Terraria.Player player) { }
	public virtual void UpdateAccessory(global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateVanity(global::Terraria.Player player) { }
	public virtual void EquipFrameEffects(global::Terraria.Player player, global::Terraria.ModLoader.EquipType type) { }
	public virtual global::System.Boolean IsArmorSet(global::Terraria.Item head, global::Terraria.Item body, global::Terraria.Item legs) { return default!; }
	public virtual void UpdateArmorSet(global::Terraria.Player player) { }
	public virtual void PreUpdateVanitySet(global::Terraria.Player player) { }
	public virtual void UpdateVanitySet(global::Terraria.Player player) { }
	public virtual void ArmorSetShadows(global::Terraria.Player player) { }
	public virtual void VerticalWingSpeeds(global::Terraria.Player player, ref global::System.Single ascentWhenFalling, ref global::System.Single ascentWhenRising, ref global::System.Single maxCanAscendMultiplier, ref global::System.Single maxAscentMultiplier, ref global::System.Single constantAscend) { }
	public virtual void HorizontalWingSpeeds(global::Terraria.Player player, ref global::System.Single speed, ref global::System.Single acceleration) { }
	public virtual global::System.Boolean WingUpdate(global::Terraria.Player player, global::System.Boolean inUse) { return default!; }
	public virtual global::System.Boolean CanAccessoryBeEquippedWith(global::Terraria.Item equippedItem, global::Terraria.Item incomingItem, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanEquipAccessory(global::Terraria.Player player, global::System.Int32 slot, global::System.Boolean modded) { return default!; }
	public virtual void ModifyFishingLine(global::Terraria.Projectile bobber, ref global::Microsoft.Xna.Framework.Vector2 lineOriginOffset, ref global::Microsoft.Xna.Framework.Graphics.Color lineColor) { }
	public virtual void GetHealLife(global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void GetHealMana(global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void ModifyPotionDelay(global::Terraria.Player player, ref global::System.Int32 baseDelay) { }
	public virtual void ModifyWeaponDamage(global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier damage) { }
	public virtual void ModifyWeaponCrit(global::Terraria.Player player, ref global::System.Single crit) { }
	public virtual void ModifyWeaponKnockback(global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier knockback) { }
	public virtual global::System.Boolean ApplyPotionDelay(global::Terraria.Player player, global::System.Int32 potionDelay) { return default!; }
	public virtual void GrabRange(global::Terraria.Player player, ref global::System.Int32 grabRange) { }
	public virtual global::System.Boolean GrabStyle(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanPickup(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean OnPickup(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean ItemSpace(global::Terraria.Player player) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::System.Int32 pre, global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::System.Int32 pre, global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual void ModifyItemLoot(global::Terraria.ModLoader.ItemLoot itemLoot) { }
	public virtual global::System.Boolean IsQuestFish() { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanConsumeBait(global::Terraria.Player player) { return default!; }
	public virtual void RightClick(global::Terraria.Player player) { }
	public virtual global::System.Boolean ConsumeItem(global::Terraria.Player player) { return default!; }
	public virtual void ModifyTooltips(global::System.Collections.Generic.List<global::Terraria.ModLoader.TooltipLine> tooltips) { }
	public virtual global::System.Boolean PreDrawTooltip(global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.TooltipLine> lines, ref global::System.Int32 x, ref global::System.Int32 y) { return default!; }
	public virtual void PostDrawTooltip(global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.DrawableTooltipLine> lines) { }
	public virtual global::System.Boolean PreDrawTooltipLine(global::Terraria.ModLoader.DrawableTooltipLine line, ref global::System.Int32 yOffset) { return default!; }
	public virtual void PostDrawTooltipLine(global::Terraria.ModLoader.DrawableTooltipLine line) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Boolean PreDrawInWorld(global::Terraria.WorldItem item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, ref global::System.Single rotation, ref global::System.Single scale, global::System.Int32 whoAmI) { return default!; }
	public virtual void PostDrawInWorld(global::Terraria.WorldItem item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, global::System.Single rotation, global::System.Single scale, global::System.Int32 whoAmI) { }
	public virtual global::System.Boolean PreDrawInInventory(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { return default!; }
	public virtual void PostDrawInInventory(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { }
	public virtual void SaveData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void UpdateVisibleAccessory(global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateItemDye(global::Terraria.Player player, global::System.Int32 dye, global::System.Boolean hideVisual) { }
	public virtual void UpdateInfoAccessory(global::Terraria.Player player) { }
	public virtual void ModifyResearchSorting(ref global::Terraria.ID.ContentSamples.CreativeHelper.ItemGroup itemGroup) { }
	public new virtual global::System.Nullable<global::Terraria.GameContent.Golf.GolfHelper.ClubProperties> GetGolfClubProperties() { return default!; }
	public virtual void DrawArmorColor(global::Terraria.Player player, global::System.Single shadow, ref global::Microsoft.Xna.Framework.Graphics.Color color, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color glowMaskColor) { }
	public virtual void ArmorArmGlowMask(global::Terraria.Player player, global::System.Single shadow, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public virtual global::System.Boolean ModifyEquipTextureDraw(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::Terraria.DataStructures.DrawData drawData, global::Terraria.ModLoader.EquipTexture equipTexture, global::System.String methodName) { return default!; }
	public virtual void OnSpawn(global::Terraria.WorldItem item, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean ModifyItemDraw(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::Terraria.DataStructures.DrawData drawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> coloredDrawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> glowMaskDrawData) { return default!; }
	public virtual global::System.Boolean Shoot(global::Terraria.Player player, global::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual void PostUpdate(global::Terraria.WorldItem item) { }
	public virtual void GrabRange(global::Terraria.WorldItem item, global::Terraria.Player player, ref global::System.Int32 grabRange) { }
	public virtual global::System.Boolean GrabStyle(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanPickup(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean OnPickup(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean PreDrawInWorld(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, ref global::System.Single rotation, ref global::System.Single scale, global::System.Int32 whoAmI) { return default!; }
	public virtual void PostDrawInWorld(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, global::System.Single rotation, global::System.Single scale, global::System.Int32 whoAmI) { }
	public new virtual global::Terraria.Item Entity { get { return default!; } set { } }
	public new virtual global::Terraria.ModLoader.ModItem Clone(global::Terraria.Item newEntity) { return default!; }
	public new virtual global::Terraria.ModLoader.ModItem NewInstance(global::Terraria.Item entity) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	private static global::Terraria.Item __p1743674566;
}
public abstract unsafe class ModType : tml::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModType() : base() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	protected abstract override void Register();
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModNPC : tml::Terraria.ModLoader.ModNPC, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModNPC() : base() { }
	public new ref global::Terraria.NPC NPC { get { __p1163094099 = new global::Terraria.NPC(((tml::Terraria.ModLoader.ModNPC)this).NPC); return ref __p1163094099; } }
	public void set_SceneEffectPriority(global::Terraria.ModLoader.SceneEffectPriority @value) { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public new virtual global::Terraria.GameContent.ITownNPCProfile TownNPCProfile() { return default!; }
	public virtual void ChatBubblePosition(ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	protected new virtual global::Terraria.NPC CreateTemplateEntity() { return default!; }
	public virtual void OnSpawn(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.DataStructures.IEntitySource source) { }
	public new virtual global::Terraria.Localization.LocalizedText DeathMessage { get { return default!; } }
	public virtual global::System.Boolean ModifyDeathMessage(ref global::Terraria.Localization.NetworkText customText, ref global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeCaughtBy(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void OnCaughtBy(global::Terraria.Player player, global::Terraria.Item item, global::System.Boolean failed) { }
	public virtual global::System.Nullable<global::System.Int32> PickEmote(global::Terraria.Player closestPlayer, global::System.Collections.Generic.List<global::System.Int32> emoteList, global::Terraria.GameContent.UI.WorldUIAnchor otherAnchor) { return default!; }
	public virtual void EmoteBubblePosition(ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual void SaveData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void SetBestiary(global::Terraria.GameContent.Bestiary.BestiaryDatabase database, global::Terraria.GameContent.Bestiary.BestiaryEntry bestiaryEntry) { }
	public void set_UseCritterBestiaryEntry(global::System.Boolean @value) { }
	public virtual void RegisterChatButtons(global::Terraria.ModLoader.NPCInteractionList interactions) { }
	public virtual void OnChatButtonClicked(global::Terraria.GameContent.NPCInteraction interaction) { }
	public virtual void SetChatButtons(ref global::System.String button, ref global::System.String button2) { }
	public virtual void OnChatButtonClicked(global::System.Boolean firstButton, ref global::System.String shopName) { }
	public virtual void ModifyHoverBoundingBox(ref global::Microsoft.Xna.Framework.Rectangle boundingBox) { }
	public virtual global::System.Boolean CanHitNPC(global::Terraria.NPC target) { return default!; }
	public virtual global::System.Boolean CanBeHitByNPC(global::Terraria.NPC attacker) { return default!; }
	public virtual void ModifyHitNPC(global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitNPC(global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit) { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByItem(global::Terraria.Player player, global::Terraria.Item item) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByItem(global::Terraria.Player player, global::BunnyLoader.Compatibility.Items.Item item) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanCollideWithPlayerMeleeAttack(global::Terraria.Player player, global::Terraria.Item item, global::Microsoft.Xna.Framework.Rectangle meleeAttackHitbox) { return default!; }
	public virtual void ModifyHitByItem(global::Terraria.Player player, global::Terraria.Item item, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitByItem(global::Terraria.Player player, global::Terraria.Item item, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByProjectile(global::Terraria.Projectile projectile) { return default!; }
	public virtual void ModifyHitByProjectile(global::Terraria.Projectile projectile, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitByProjectile(global::Terraria.Projectile projectile, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void ModifyIncomingHit(ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual global::System.Single SpawnChance(global::Terraria.ModLoader.NPCSpawnInfo spawnInfo) { return default!; }
	public virtual void DrawTownAttackGun(ref global::Microsoft.Xna.Framework.Graphics.Texture2D item, ref global::Microsoft.Xna.Framework.Rectangle itemFrame, ref global::System.Single scale, ref global::System.Int32 horizontalHoldoutOffset) { }
	public virtual void DrawTownAttackSwing(ref global::Microsoft.Xna.Framework.Graphics.Texture2D item, ref global::Microsoft.Xna.Framework.Rectangle itemFrame, ref global::System.Int32 itemSize, ref global::System.Single scale, ref global::Microsoft.Xna.Framework.Vector2 offset) { }
	public virtual void HitEffect(global::Terraria.NPC.HitInfo hit) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color drawColor) { return default!; }
	public virtual void DrawEffects(ref global::Microsoft.Xna.Framework.Graphics.Color drawColor) { }
	public virtual global::System.Boolean PreDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 screenPos, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { return default!; }
	public virtual void PostDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 screenPos, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { }
	public virtual void BossHeadSpriteEffects(ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual void PartyHatPosition(ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual global::System.Nullable<global::System.Boolean> DrawHealthBar(global::System.Byte hbPosition, ref global::System.Single scale, ref global::Microsoft.Xna.Framework.Vector2 position) { return default!; }
	public virtual void OnHitPlayer(global::Terraria.Player target, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual void ModifyHitPlayer(global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual global::System.Boolean CanHitPlayer(global::Terraria.Player target, ref global::System.Int32 cooldownSlot) { return default!; }
	public virtual void ModifyNPCLoot(global::Terraria.ModLoader.NPCLoot npcLoot) { }
	public virtual void ModifyNPCLoot(global::BunnyLoader.Compatibility.ModLoader.NPCLoot npcLoot) { }
	public virtual void ModifyActiveShop(global::System.String shopName, global::Terraria.Item[] items) { }
	public new global::System.Int32 DrawOffsetY { get { return default!; } set { } }
	public virtual global::System.Boolean ModifyCollisionData(global::Microsoft.Xna.Framework.Rectangle victimHitbox, ref global::System.Int32 immunityCooldownSlot, ref global::Terraria.ModLoader.MultipliableFloat damageMultiplier, ref global::Microsoft.Xna.Framework.Rectangle npcHitbox) { return default!; }
	public virtual global::System.Single SpawnChance(global::Terraria.NPC.Spawner spawner) { return default!; }
	public virtual void ModifyNPCHappiness(global::System.Int32 primaryPlayerBiome, global::Terraria.GameContent.ShopHelper shopHelperInstance, global::System.Boolean[] nearbyNPCsByType) { }
	public new virtual global::Terraria.NPC Entity { get { return default!; } set { } }
	public new virtual global::Terraria.ModLoader.ModNPC Clone(global::Terraria.NPC newEntity) { return default!; }
	public new virtual global::Terraria.ModLoader.ModNPC NewInstance(global::Terraria.NPC entity) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	private global::Terraria.NPC __p1163094099;
}
public unsafe class ModContent {
	public static global::System.Collections.Generic.IEnumerable<M0> GetContent<M0>() where M0 : class, global::Terraria.ModLoader.ILoadable { return global::System.Linq.Enumerable.OfType<M0>(tml::Terraria.ModLoader.ModContent.GetContent<tml::Terraria.ModLoader.ILoadable>()); }
	public static M0 GetInstance<M0>() where M0 : class { return tml::Terraria.ModLoader.ModContent.GetInstance<M0>(); }
	public static global::System.Int32 ItemType<M0>() where M0 : tml::Terraria.ModLoader.ModItem { return tml::Terraria.ModLoader.ModContent.ItemType<M0>(); }
	public static global::System.Int32 NPCType<M0>() where M0 : tml::Terraria.ModLoader.ModNPC { return tml::Terraria.ModLoader.ModContent.NPCType<M0>(); }
	public static global::Terraria.ModLoader.ModNPC GetModNPC(global::System.Int32 type) { return (global::Terraria.ModLoader.ModNPC)tml::Terraria.ModLoader.ModContent.GetModNPC(type); }
	public static global::System.Int32 ProjectileType<M0>() where M0 : tml::Terraria.ModLoader.ModProjectile { return tml::Terraria.ModLoader.ModContent.ProjectileType<M0>(); }
	public static global::System.Int32 TileType<M0>() where M0 : tml::Terraria.ModLoader.ModTile { return tml::Terraria.ModLoader.ModContent.TileType<M0>(); }
	public static global::Terraria.ModLoader.ModTile GetModTile(global::System.Int32 type) { return (global::Terraria.ModLoader.ModTile)tml::Terraria.ModLoader.ModContent.GetModTile(type); }
	public static global::System.Int32 WallType<M0>() where M0 : tml::Terraria.ModLoader.ModWall { return tml::Terraria.ModLoader.ModContent.WallType<M0>(); }
	public static global::Terraria.ModLoader.ModWall GetModWall(global::System.Int32 type) { return (global::Terraria.ModLoader.ModWall)tml::Terraria.ModLoader.ModContent.GetModWall(type); }
	public static global::System.Int32 BuffType<M0>() where M0 : tml::Terraria.ModLoader.ModBuff { return tml::Terraria.ModLoader.ModContent.BuffType<M0>(); }
	public static global::Terraria.ModLoader.ModBuff GetModBuff(global::System.Int32 type) { return (global::Terraria.ModLoader.ModBuff)tml::Terraria.ModLoader.ModContent.GetModBuff(type); }
	public static global::System.Int32 DustType<M0>() where M0 : tml::Terraria.ModLoader.ModDust { return tml::Terraria.ModLoader.ModContent.DustType<M0>(); }
	public static global::System.Int32 GoreType<M0>() where M0 : tml::Terraria.ModLoader.ModGore { return tml::Terraria.ModLoader.ModContent.GoreType<M0>(); }
	public static global::System.Int32 MountType<M0>() where M0 : tml::Terraria.ModLoader.ModMount { return tml::Terraria.ModLoader.ModContent.MountType<M0>(); }
	public static global::System.Int32 RarityType<M0>() where M0 : tml::Terraria.ModLoader.ModRarity { return tml::Terraria.ModLoader.ModContent.RarityType<M0>(); }
	public static global::System.Int32 PrefixType<M0>() where M0 : tml::Terraria.ModLoader.ModPrefix { return tml::Terraria.ModLoader.ModContent.PrefixType<M0>(); }
	public static global::Terraria.ModLoader.ModItem GetModItem(global::System.Int32 type) { return (global::Terraria.ModLoader.ModItem)tml::Terraria.ModLoader.ModContent.GetModItem(type); }
	public static M0 Find<M0>(global::System.String fullname) where M0 : global::Terraria.ModLoader.IModType {
		var parts = global::Terraria.ModLoader.ModContent.SplitName(fullname);
		return Find<M0>(parts.Item1, parts.Item2);
	}
	public static M0 Find<M0>(global::System.String modName, global::System.String contentName) where M0 : global::Terraria.ModLoader.IModType {
		M0 value;
		if (!TryFind<M0>(modName, contentName, out value))
			throw new global::System.Collections.Generic.KeyNotFoundException(modName + "/" + contentName);
		return value;
	}
	public static global::System.Boolean TryFind<M0>(global::System.String fullname, out M0 @value) where M0 : global::Terraria.ModLoader.IModType {
		string modName, contentName;
		tml::Terraria.ModLoader.ModContent.SplitName(fullname, out modName, out contentName);
		return TryFind<M0>(modName, contentName, out @value);
	}
	private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, object>> __findCaches = new global::System.Collections.Generic.Dictionary<global::System.Type, global::System.Collections.Generic.Dictionary<string, object>>();
	private static global::System.Collections.Generic.Dictionary<string, object> __GetFindCache(global::System.Type t) {
		var cache = __findCaches;
		lock (cache) {
			if (cache.TryGetValue(t, out var d)) return d;
			d = new global::System.Collections.Generic.Dictionary<string, object>();
			foreach (var mod in tml::Terraria.ModLoader.ModLoader.Mods) {
				foreach (var c in mod.GetContent<tml::Terraria.ModLoader.ILoadable>()) {
					if (t.IsInstanceOfType(c) && c is tml::Terraria.ModLoader.IModType mt) d[mt.FullName] = c;
				}
			}
			cache[t] = d;
			return d;
		}
	}
	public static global::System.Boolean TryFind<M0>(global::System.String modName, global::System.String contentName, out M0 @value) where M0 : global::Terraria.ModLoader.IModType {
		@value = default!;
		var cache = __GetFindCache(typeof(M0));
		if (!cache.TryGetValue(modName + "/" + contentName, out var obj)) return false;
		@value = (M0)obj;
		return true;
	}
	public static global::ReLogic.Content.Asset<M0> Request<M0>(global::System.String name, global::ReLogic.Content.AssetRequestMode mode) where M0 : global::BunnyLoader.Interop.IGameObject { return new global::ReLogic.Content.Asset<M0>(); }
	public static global::System.Boolean RequestIfExists<M0>(global::System.String name, out global::ReLogic.Content.Asset<M0> asset, global::ReLogic.Content.AssetRequestMode mode) where M0 : global::BunnyLoader.Interop.IGameObject { asset = new global::ReLogic.Content.Asset<M0>(); return true; }
	public static global::System.ValueTuple<global::System.String, global::System.String> SplitName(global::System.String name) {
		string modName, contentName;
		tml::Terraria.ModLoader.ModContent.SplitName(name, out modName, out contentName);
		return (modName, contentName);
	}
}
public unsafe class ModLoader {
	public static global::Terraria.ModLoader.Mod[] get_Mods() {
		var arr = tml::Terraria.ModLoader.ModLoader.Mods;
		var list = new global::System.Collections.Generic.List<global::Terraria.ModLoader.Mod>();
		foreach (var m in arr) if (m is global::Terraria.ModLoader.Mod fm) list.Add(fm);
		return list.ToArray();
	}
	public static global::Terraria.ModLoader.Mod GetMod(global::System.String name) {
		foreach (var m in tml::Terraria.ModLoader.ModLoader.Mods) if (m.Name == name && m is global::Terraria.ModLoader.Mod fm) return fm;
		return default!;
	}
	public static global::System.Boolean TryGetMod(global::System.String name, out global::Terraria.ModLoader.Mod result) { result = GetMod(name); return result != null; }
	public static global::System.Boolean HasMod(global::System.String name) { return tml::Terraria.ModLoader.ModLoader.HasMod(name); }
}
public abstract unsafe class Mod : tml::Terraria.ModLoader.Mod {
	public Mod() : base() { }
	public new T Find<T>(global::System.String name) where T : global::Terraria.ModLoader.IModType {
		return global::Terraria.ModLoader.ModContent.Find<T>(this.Name, name);
	}
	public new global::System.Boolean TryFind<T>(global::System.String name, out T value) where T : global::Terraria.ModLoader.IModType {
		return global::Terraria.ModLoader.ModContent.TryFind<T>(this.Name, name, out value);
	}
	public global::System.String get_Uid() { return default!; }
	public new global::log4net.ILog Logger { get { return default!; } set { } }
	public global::System.String get_Folder() { return default!; }
	public new global::BunnyLoader.ModAssets Assets { get { return default!; } set { } }
	public new virtual global::ReLogic.Content.Sources.IContentSource CreateDefaultContentSource() { return default!; }
	public new global::Terraria.ModLoader.ModPacket GetPacket(global::System.Int32 capacity) { return new global::Terraria.ModLoader.ModPacket(base.GetPacket(capacity)); }
	public global::System.Boolean AddContent(global::Terraria.ModLoader.ILoadable instance) { return default!; }
	public new global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.ILoadable> GetContent() { return default!; }
	public new global::Terraria.Localization.LocalizedText GetLocalization(global::System.String suffix, global::System.Func<global::System.String> makeDefaultValue) { return default!; }
}
public abstract unsafe class GlobalNPC : tml::Terraria.ModLoader.GlobalNPC, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalNPC() : base() { }
	public virtual void DrawTownAttackGun(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Graphics.Texture2D item, ref global::Microsoft.Xna.Framework.Rectangle itemFrame, ref global::System.Single scale, ref global::System.Int32 horizontalHoldoutOffset) { }
	public virtual void DrawTownAttackSwing(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Graphics.Texture2D item, ref global::Microsoft.Xna.Framework.Rectangle itemFrame, ref global::System.Int32 itemSize, ref global::System.Single scale, ref global::Microsoft.Xna.Framework.Vector2 offset) { }
	public virtual void TownNPCAttackStrength(global::Terraria.NPC npc, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual void BuffTownNPC(ref global::System.Single damageMult, ref global::System.Int32 defense) { }
	public virtual void TownNPCAttackCooldown(global::Terraria.NPC npc, ref global::System.Int32 cooldown, ref global::System.Int32 randExtraCooldown) { }
	public virtual void TownNPCAttackProj(global::Terraria.NPC npc, ref global::System.Int32 projType, ref global::System.Int32 attackDelay) { }
	public virtual void TownNPCAttackProjSpeed(global::Terraria.NPC npc, ref global::System.Single multiplier, ref global::System.Single gravityCorrection, ref global::System.Single randomOffset) { }
	public virtual void TownNPCAttackShoot(global::Terraria.NPC npc, ref global::System.Boolean inBetweenShots) { }
	public virtual void TownNPCAttackMagic(global::Terraria.NPC npc, ref global::System.Single auraLightMultiplier) { }
	public virtual void TownNPCAttackSwing(global::Terraria.NPC npc, ref global::System.Int32 itemWidth, ref global::System.Int32 itemHeight) { }
	public virtual void SetDefaults(global::Terraria.NPC npc) { }
	public virtual void SetDefaultsFromNetId(global::Terraria.NPC npc) { }
	public virtual void EditSpawnFlags(global::Terraria.NPC.Spawner spawner) { }
	public virtual void EditSpawnInfo(global::Terraria.NPC.Spawner spawner) { }
	public virtual global::System.Boolean ModifyDeathMessage(global::Terraria.NPC npc, ref global::Terraria.Localization.NetworkText customText, ref global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeCaughtBy(global::Terraria.NPC npc, global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void OnCaughtBy(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item, global::System.Boolean failed) { }
	public virtual global::System.Nullable<global::System.Int32> PickEmote(global::Terraria.NPC npc, global::Terraria.Player closestPlayer, global::System.Collections.Generic.List<global::System.Int32> emoteList, global::Terraria.GameContent.UI.WorldUIAnchor otherAnchor) { return default!; }
	public virtual void EmoteBubblePosition(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual global::System.Boolean NeedSaving(global::Terraria.NPC npc) { return default!; }
	public virtual void SaveData(global::Terraria.NPC npc, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.NPC npc, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void SendExtraAI(global::Terraria.NPC npc, global::Terraria.ModLoader.IO.BitWriter bitWriter, global::System.IO.BinaryWriter binaryWriter) { }
	public virtual void ReceiveExtraAI(global::Terraria.NPC npc, global::Terraria.ModLoader.IO.BitReader bitReader, global::System.IO.BinaryReader binaryReader) { }
	public virtual void OnHitPlayer(global::Terraria.NPC npc, global::Terraria.Player target, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual global::System.Boolean CanHitPlayer(global::Terraria.NPC npc, global::Terraria.Player target, ref global::System.Int32 cooldownSlot) { return default!; }
	public virtual global::System.Boolean PreAI(global::Terraria.NPC npc) { return default!; }
	public virtual void AI(global::Terraria.NPC npc) { }
	public virtual void PostAI(global::Terraria.NPC npc) { }
	public virtual void ResetEffects(global::Terraria.NPC npc) { }
	public virtual void OnSpawn(global::Terraria.NPC npc, global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.NPC npc, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual void EditSpawnPool(global::System.Collections.Generic.IDictionary<global::System.Int32, global::System.Single> pool, global::Terraria.ModLoader.NPCSpawnInfo spawnInfo) { }
	public virtual void SpawnNPC(global::Terraria.NPC npc, global::System.Int32 tileX, global::System.Int32 tileY) { }
	public virtual void HitEffect(global::Terraria.NPC npc, global::Terraria.NPC.HitInfo hit) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Terraria.NPC npc, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { return default!; }
	public virtual void DrawEffects(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Graphics.Color drawColor) { }
	public virtual global::System.Boolean PreDraw(global::Terraria.NPC npc, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 screenPos, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { return default!; }
	public virtual void PostDraw(global::Terraria.NPC npc, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 screenPos, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { }
	public virtual global::System.Nullable<global::System.Boolean> DrawHealthBar(global::Terraria.NPC npc, global::System.Byte hbPosition, ref global::System.Single scale, ref global::Microsoft.Xna.Framework.Vector2 position) { return default!; }
	public virtual global::System.Boolean CheckActive(global::Terraria.NPC npc) { return default!; }
	public virtual global::System.Boolean CheckDead(global::Terraria.NPC npc) { return default!; }
	public virtual global::System.Boolean PreKill(global::Terraria.NPC npc) { return default!; }
	public virtual void OnKill(global::Terraria.NPC npc) { }
	public virtual void ModifyNPCLoot(global::Terraria.NPC npc, global::Terraria.ModLoader.NPCLoot npcLoot) { }
	public virtual void ModifyNPCLoot(global::Terraria.NPC npc, global::BunnyLoader.Compatibility.ModLoader.NPCLoot npcLoot) { }
	public virtual void ModifyGlobalLoot(global::Terraria.ModLoader.GlobalLoot globalLoot) { }
	public virtual void ModifyGlobalLoot(global::BunnyLoader.Compatibility.ModLoader.GlobalLoot globalLoot) { }
	public virtual void DrawBehind(global::Terraria.NPC npc, global::System.Int32 index) { }
	public virtual void BossHeadSlot(global::Terraria.NPC npc, ref global::System.Int32 index) { }
	public virtual void BossHeadRotation(global::Terraria.NPC npc, ref global::System.Single rotation) { }
	public virtual void BossHeadSpriteEffects(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public virtual void PartyHatPosition(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public virtual global::System.Nullable<global::System.Boolean> CanGoToStatue(global::Terraria.NPC npc, global::System.Boolean toKingStatue) { return default!; }
	public virtual void OnGoToStatue(global::Terraria.NPC npc, global::System.Boolean toKingStatue) { }
	public virtual void ModifyHoverBoundingBox(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Rectangle box) { }
	public virtual void ModifyTypeName(global::Terraria.NPC npc, ref global::System.String name) { }
	public virtual global::System.Nullable<global::System.Boolean> CanFallThroughPlatforms(global::Terraria.NPC npc) { return default!; }
	public virtual void ModifyShop(global::Terraria.ModLoader.NPCShop shop) { }
	public virtual void ModifyActiveShop(global::Terraria.NPC npc, global::System.String shopName, global::Terraria.Item[] items) { }
	public virtual global::Terraria.GameContent.ITownNPCProfile ModifyTownNPCProfile(global::Terraria.NPC npc) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanChat(global::Terraria.NPC npc) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> UsesPartyHat(global::Terraria.NPC npc) { return default!; }
	public virtual void ChatBubblePosition(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual global::System.Boolean PreHoverInteract(global::Terraria.NPC npc, global::System.Boolean mouseIntersects) { return default!; }
	public virtual void RegisterChatButtons(global::Terraria.NPC npc, global::Terraria.ModLoader.NPCInteractionList interactions) { }
	public virtual global::System.Boolean PreChatButtonClicked(global::Terraria.NPC npc, global::Terraria.GameContent.NPCInteraction interaction) { return default!; }
	public virtual global::System.Boolean PreChatButtonClicked(global::Terraria.NPC npc, global::System.Boolean firstButton) { return default!; }
	public virtual void OnChatButtonClicked(global::Terraria.NPC npc, global::Terraria.GameContent.NPCInteraction interaction) { }
	public virtual void OnChatButtonClicked(global::Terraria.NPC npc, global::System.Boolean firstButton) { }
	public virtual void GetChat(global::Terraria.NPC npc, ref global::System.String chat) { }
	public virtual void ModifyNPCNameList(global::Terraria.NPC npc, global::System.Collections.Generic.List<global::System.String> names) { }
	public virtual void UpdateLifeRegen(global::Terraria.NPC npc, ref global::System.Int32 damage) { }
	public virtual void ApplyDifficultyAndPlayerScaling(global::Terraria.NPC npc, global::System.Int32 numPlayers, global::System.Single balance, global::System.Single bossAdjustment) { }
	public virtual void ModifyIncomingHit(global::Terraria.NPC npc, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void ModifyHitPlayer(global::Terraria.NPC npc, global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void OnHitNPC(global::Terraria.NPC npc, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit) { }
	public virtual void ModifyHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item) { return default!; }
	public virtual void OnHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Nullable<global::System.Boolean> CanBeHitByProjectile(global::Terraria.NPC npc, global::Terraria.Projectile projectile) { return default!; }
	public virtual global::System.Boolean AppliesToProjectileHitPermission(global::Terraria.NPC npc, global::Terraria.Projectile projectile) { return default!; }
	public virtual void ModifyHitByProjectile(global::Terraria.NPC npc, global::Terraria.Projectile projectile, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitByProjectile(global::Terraria.NPC npc, global::Terraria.Projectile projectile, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Boolean AppliesToFindFrame(global::Terraria.NPC npc) { return default!; }
	public virtual void FindFrame(global::Terraria.NPC npc, global::System.Int32 frameHeight) { }
	public virtual void SetBestiary(global::Terraria.NPC npc, global::Terraria.GameContent.Bestiary.BestiaryDatabase database, global::Terraria.GameContent.Bestiary.BestiaryEntry bestiaryEntry) { }
	public virtual void EditSpawnRate(global::Terraria.Player player, ref global::System.Int32 spawnRate, ref global::System.Int32 maxSpawns) { }
	public virtual void EditSpawnRange(global::Terraria.Player player, ref global::System.Int32 spawnRangeX, ref global::System.Int32 spawnRangeY, ref global::System.Int32 safeRangeX, ref global::System.Int32 safeRangeY) { }
	public virtual global::System.Boolean ModifyCollisionData(global::Terraria.NPC npc, global::Microsoft.Xna.Framework.Rectangle victimHitbox, ref global::System.Int32 immunityCooldownSlot, ref global::Terraria.ModLoader.MultipliableFloat damageMultiplier, ref global::Microsoft.Xna.Framework.Rectangle npcHitbox) { return default!; }
	public virtual global::System.Boolean SpecialOnKill(global::Terraria.NPC npc) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanCollideWithPlayerMeleeAttack(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item, global::Microsoft.Xna.Framework.Rectangle meleeAttackHitbox) { return default!; }
	public virtual global::System.Boolean CanHitNPC(global::Terraria.NPC npc, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Boolean CanBeHitByNPC(global::Terraria.NPC npc, global::Terraria.NPC attacker) { return default!; }
	public virtual void ModifyHitNPC(global::Terraria.NPC npc, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void EditSpawnPool(global::System.Collections.Generic.IDictionary<global::System.Int32, global::System.Single> pool, global::Terraria.NPC.Spawner spawner) { }
	public virtual void ModifyNPCHappiness(global::Terraria.NPC npc, global::System.Int32 primaryPlayerBiome, global::Terraria.GameContent.ShopHelper shopHelperInstance, global::System.Boolean[] nearbyNPCsByType) { }
	public new virtual global::System.Boolean AppliesToEntity(global::Terraria.NPC entity, global::System.Boolean lateInstantiation) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalNPC NewInstance(global::Terraria.NPC target) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalNPC Clone(global::Terraria.NPC @from, global::Terraria.NPC to) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModProjectile : tml::Terraria.ModLoader.ModProjectile, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModProjectile() : base() { }
	public new ref global::Terraria.Projectile Projectile { get { __p1891754478 = new global::Terraria.Projectile(((tml::Terraria.ModLoader.ModProjectile)this).Projectile); return ref __p1891754478; } }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::Terraria.Projectile CreateTemplateEntity() { return default!; }
	public virtual global::System.Boolean DisplayDollSettings(global::Terraria.Player doll, global::Terraria.GameContent.Tile_Entities.TEDisplayDoll.DisplayDollPose pose, ref global::System.Int32 aiStyle, ref global::System.Int32 aiType) { return default!; }
	public virtual void OnSpawn(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Nullable<global::System.Boolean> Colliding(global::Microsoft.Xna.Framework.Rectangle projHitbox, global::Microsoft.Xna.Framework.Rectangle targetHitbox) { return default!; }
	public virtual void ModifyDamageHitbox(ref global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPC(global::Terraria.NPC target) { return default!; }
	public virtual global::System.Boolean PreDrawExtras() { return default!; }
	public virtual void DrawBehind(global::System.Int32 index, global::System.Collections.Generic.List<global::System.Int32> behindNPCsAndTiles, global::System.Collections.Generic.List<global::System.Int32> behindNPCs, global::System.Collections.Generic.List<global::System.Int32> behindProjectiles, global::System.Collections.Generic.List<global::System.Int32> overPlayers, global::System.Collections.Generic.List<global::System.Int32> overWiresUI) { }
	public virtual global::System.Boolean PreDraw(ref global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual void PostDraw(global::Terraria.Player player, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { }
	public virtual global::System.Boolean PreDrawExtras(global::Terraria.Player player) { return default!; }
	public virtual void PostDraw(global::Microsoft.Xna.Framework.Graphics.Color lightColor) { }
	public virtual void OnHitNPC(global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void ModifyHitNPC(global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void ModifyHitPlayer(global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void OnHitPlayer(global::Terraria.Player target, global::Terraria.Player.HurtInfo info) { }
	public virtual global::System.Boolean CanHitPlayer(global::Terraria.Player target) { return default!; }
	public virtual global::System.Boolean CanHitPvp(global::Terraria.Player target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanUseGrapple(global::Terraria.Player player) { return default!; }
	public virtual void GrappleRetreatSpeed(global::Terraria.Player player, ref global::System.Single speed) { }
	public virtual void GrapplePullSpeed(global::Terraria.Player player, ref global::System.Single speed) { }
	public virtual void UseGrapple(global::Terraria.Player player, ref global::System.Int32 type) { }
	public virtual void GrappleTargetPoint(global::Terraria.Player player, ref global::System.Single grappleX, ref global::System.Single grappleY) { }
	public virtual global::System.Nullable<global::System.Boolean> GrappleCanLatchOnTo(global::Terraria.Player player, global::System.Int32 x, global::System.Int32 y) { return default!; }
	public virtual void NumGrappleHooks(global::Terraria.Player player, ref global::System.Int32 numHooks) { }
	public virtual global::System.Boolean OnTileCollide(global::Microsoft.Xna.Framework.Vector2 oldVelocity) { return default!; }
	public virtual global::System.Boolean TileCollideStyle(ref global::System.Int32 width, ref global::System.Int32 height, ref global::System.Boolean fallThrough, ref global::Microsoft.Xna.Framework.Vector2 hitboxCenterFrac) { return default!; }
	public virtual void ModifyFishingLine(ref global::Microsoft.Xna.Framework.Vector2 lineOriginOffset, ref global::Microsoft.Xna.Framework.Graphics.Color lineColor) { }
	public virtual void ModifyFishingLine(ref global::System.Single polePosX, ref global::System.Single polePosY, ref global::Microsoft.Xna.Framework.Graphics.Color lineColor) { }
	public new virtual global::Terraria.Projectile Entity { get { return default!; } set { } }
	public new virtual global::Terraria.ModLoader.ModProjectile Clone(global::Terraria.Projectile newEntity) { return default!; }
	public new virtual global::Terraria.ModLoader.ModProjectile NewInstance(global::Terraria.Projectile entity) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	private global::Terraria.Projectile __p1891754478;
}
public abstract unsafe class GlobalProjectile : tml::Terraria.ModLoader.GlobalProjectile, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalProjectile() : base() { }
	public virtual void SetDefaults(global::Terraria.Projectile projectile) { }
	public virtual void SendExtraAI(global::Terraria.Projectile projectile, global::Terraria.ModLoader.IO.BitWriter bitWriter, global::System.IO.BinaryWriter binaryWriter) { }
	public virtual void ReceiveExtraAI(global::Terraria.Projectile projectile, global::Terraria.ModLoader.IO.BitReader bitReader, global::System.IO.BinaryReader binaryReader) { }
	public virtual void OnSpawn(global::Terraria.Projectile projectile, global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.Projectile projectile, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean PreAI(global::Terraria.Projectile projectile) { return default!; }
	public virtual void AI(global::Terraria.Projectile projectile) { }
	public virtual void PostAI(global::Terraria.Projectile projectile) { }
	public virtual global::System.Boolean PreKill(global::Terraria.Projectile projectile, global::System.Int32 timeLeft) { return default!; }
	public virtual void OnKill(global::Terraria.Projectile projectile, global::System.Int32 timeLeft) { }
	public virtual global::System.Nullable<global::System.Boolean> CanCutTiles(global::Terraria.Projectile projectile) { return default!; }
	public virtual void CutTiles(global::Terraria.Projectile projectile) { }
	public virtual global::System.Nullable<global::System.Boolean> CanUseGrapple(global::System.Int32 type, global::Terraria.Player player) { return default!; }
	public virtual void UseGrapple(global::Terraria.Player player, ref global::System.Int32 type) { }
	public virtual void NumGrappleHooks(global::Terraria.Projectile projectile, global::Terraria.Player player, ref global::System.Int32 numHooks) { }
	public virtual void GrappleRetreatSpeed(global::Terraria.Projectile projectile, global::Terraria.Player player, ref global::System.Single speed) { }
	public virtual void GrapplePullSpeed(global::Terraria.Projectile projectile, global::Terraria.Player player, ref global::System.Single speed) { }
	public virtual void GrappleTargetPoint(global::Terraria.Projectile projectile, global::Terraria.Player player, ref global::System.Single grappleX, ref global::System.Single grappleY) { }
	public virtual global::System.Nullable<global::System.Boolean> GrappleCanLatchOnTo(global::Terraria.Projectile projectile, global::Terraria.Player player, global::System.Int32 x, global::System.Int32 y) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> Colliding(global::Terraria.Projectile projectile, global::Microsoft.Xna.Framework.Rectangle projHitbox, global::Microsoft.Xna.Framework.Rectangle targetHitbox) { return default!; }
	public virtual void ModifyDamageHitbox(global::Terraria.Projectile projectile, ref global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Terraria.Projectile projectile, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanDamage(global::Terraria.Projectile projectile) { return default!; }
	public virtual global::System.Boolean MinionContactDamage(global::Terraria.Projectile projectile) { return default!; }
	public virtual void PrepareBombToBlow(global::Terraria.Projectile projectile) { }
	public virtual global::System.Boolean DisplayDollSettings(global::Terraria.Projectile projectile, global::Terraria.Player doll, global::Terraria.GameContent.Tile_Entities.TEDisplayDoll.DisplayDollPose pose, ref global::System.Int32 aiStyle, ref global::System.Int32 aiType) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Terraria.Projectile projectile, ref global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Terraria.Projectile projectile, global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual void PostDraw(global::Terraria.Projectile projectile, global::Terraria.Player player, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { }
	public virtual global::System.Boolean PreDrawExtras(global::Terraria.Projectile projectile, global::Terraria.Player player) { return default!; }
	public virtual void PostDraw(global::Terraria.Projectile projectile, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { }
	public virtual global::System.Boolean PreDrawExtras(global::Terraria.Projectile projectile) { return default!; }
	public virtual void DrawBehind(global::Terraria.Projectile projectile, global::System.Int32 index, global::System.Collections.Generic.List<global::System.Int32> behindNPCsAndTiles, global::System.Collections.Generic.List<global::System.Int32> behindNPCs, global::System.Collections.Generic.List<global::System.Int32> behindProjectiles, global::System.Collections.Generic.List<global::System.Int32> overPlayers, global::System.Collections.Generic.List<global::System.Int32> overWiresUI) { }
	public virtual void OnHitNPC(global::Terraria.Projectile projectile, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void ModifyHitNPC(global::Terraria.Projectile projectile, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitPlayer(global::Terraria.Projectile projectile, global::Terraria.Player target, global::Terraria.Player.HurtInfo info) { }
	public virtual global::System.Boolean CanHitPlayer(global::Terraria.Projectile projectile, global::Terraria.Player target) { return default!; }
	public virtual global::System.Boolean AppliesToTileCollision(global::Terraria.Projectile projectile) { return default!; }
	public virtual global::System.Boolean OnTileCollide(global::Terraria.Projectile projectile, global::Microsoft.Xna.Framework.Vector2 oldVelocity) { return default!; }
	public virtual global::System.Boolean ShouldUpdatePosition(global::Terraria.Projectile projectile) { return default!; }
	public virtual global::System.Boolean TileCollideStyle(global::Terraria.Projectile projectile, ref global::System.Int32 width, ref global::System.Int32 height, ref global::System.Boolean fallThrough, ref global::Microsoft.Xna.Framework.Vector2 hitboxCenterFrac) { return default!; }
	public virtual void ModifyFishingLine(global::Terraria.Projectile projectile, ref global::System.Single polePosX, ref global::System.Single polePosY, ref global::Microsoft.Xna.Framework.Graphics.Color lineColor) { }
	public virtual void ModifyHitPlayer(global::Terraria.Projectile projectile, global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPC(global::Terraria.Projectile projectile, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Boolean AppliesToNpcHitPermission(global::Terraria.Projectile projectile, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Boolean CanHitPvp(global::Terraria.Projectile projectile, global::Terraria.Player target) { return default!; }
	public virtual void FlailStats(global::Terraria.Projectile projectile, ref global::System.Int32 launchTimeLimit, ref global::System.Single launchSpeed, ref global::System.Single maxLaunchLength, ref global::System.Single retractAcceleration, ref global::System.Single maxRetractSpeed, ref global::System.Single forcedRetractAcceleration, ref global::System.Single maxForcedRetractSpeed, ref global::System.Int32 ricochetTimeLimit, ref global::System.Single spinVisualDistance) { }
	public new virtual global::System.Boolean AppliesToEntity(global::Terraria.Projectile entity, global::System.Boolean lateInstantiation) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalProjectile NewInstance(global::Terraria.Projectile target) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalProjectile Clone(global::Terraria.Projectile @from, global::Terraria.Projectile to) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModPlayer : tml::Terraria.ModLoader.ModPlayer, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public unsafe delegate void ItemConsumedCallback(global::Terraria.Item item, global::System.Int32 index);
	public ModPlayer() : base() { }
	public new global::Terraria.Player Player { get { return default!; } }
	public ref global::Terraria.Player get_PlayerRef() { return ref __r687616654; }
	protected new virtual global::Terraria.Player CreateTemplateEntity() { return default!; }
	public virtual global::Terraria.ModLoader.ModPlayer NewInstance(global::Terraria.Player player) { return default!; }
	public virtual void SaveData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void HideDrawLayers(global::Terraria.DataStructures.PlayerDrawSet drawInfo) { }
	public virtual void ModifyDrawLayerOrdering(global::System.Collections.Generic.IDictionary<global::Terraria.ModLoader.PlayerDrawLayer, global::Terraria.ModLoader.PlayerDrawLayer.Position> positions) { }
	public virtual void ModifyDrawInfo(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo) { }
	public virtual void TransformDrawData(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo) { }
	public virtual void OnExtraJumpStarted(global::Terraria.ModLoader.ExtraJump jump, ref global::System.Boolean playSound) { }
	public virtual void ModifyExtraJumpDurationMultiplier(global::Terraria.ModLoader.ExtraJump jump, ref global::System.Single duration) { }
	public virtual global::System.Boolean CanStartExtraJump(global::Terraria.ModLoader.ExtraJump jump) { return default!; }
	public virtual global::System.Boolean CanShowExtraJumpVisuals(global::Terraria.ModLoader.ExtraJump jump) { return default!; }
	public virtual void OnExtraJumpEnded(global::Terraria.ModLoader.ExtraJump jump) { }
	public virtual void OnExtraJumpRefreshed(global::Terraria.ModLoader.ExtraJump jump) { }
	public virtual void ExtraJumpVisuals(global::Terraria.ModLoader.ExtraJump jump) { }
	public virtual void OnExtraJumpCleared(global::Terraria.ModLoader.ExtraJump jump) { }
	public virtual void ProcessTriggers(global::Terraria.GameInput.TriggersSet triggersSet) { }
	public virtual void ModifyMaxStats(out global::Terraria.ModLoader.StatModifier health, out global::Terraria.ModLoader.StatModifier mana) { health = default!; mana = default!; }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> AddStartingItems(global::System.Boolean mediumcoreDeath) { return default!; }
	public virtual void OnHurt(global::Terraria.Player.HurtInfo info) { }
	public virtual void PostHurt(global::Terraria.Player.HurtInfo info) { }
	public virtual global::System.Boolean ImmuneTo(global::Terraria.DataStructures.PlayerDeathReason damageSource, global::System.Int32 cooldownCounter, global::System.Boolean dodgeable) { return default!; }
	public virtual global::System.Boolean PreKill(global::System.Double damage, global::System.Int32 hitDirection, global::System.Boolean pvp, ref global::System.Boolean playSound, ref global::System.Boolean genDust, ref global::Terraria.DataStructures.PlayerDeathReason damageSource) { return default!; }
	public virtual void Kill(global::System.Double damage, global::System.Int32 hitDirection, global::System.Boolean pvp, global::Terraria.DataStructures.PlayerDeathReason damageSource) { }
	public virtual void OnHitNPC(global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void OnHitNPCWithProj(global::Terraria.Projectile proj, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual void OnHitAnything(global::System.Single x, global::System.Single y, global::Terraria.Entity victim) { }
	public virtual void ModifyHurt(ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void ModifyFishingAttempt(ref global::Terraria.DataStructures.FishingAttempt attempt) { }
	public virtual void CatchFish(global::Terraria.DataStructures.FishingAttempt attempt, ref global::System.Int32 itemDrop, ref global::System.Int32 npcSpawn, ref global::Terraria.AdvancedPopupRequest sonar, ref global::Microsoft.Xna.Framework.Vector2 sonarPosition) { }
	public virtual void ModifyCaughtFish(global::Terraria.Item fish) { }
	public virtual global::System.Nullable<global::System.Boolean> CanConsumeBait(global::Terraria.Item bait) { return default!; }
	public virtual void GetFishingLevel(global::Terraria.Item fishingRod, global::Terraria.Item bait, ref global::System.Single fishingLevel) { }
	public virtual void AnglerQuestReward(global::System.Single rareMultiplier, global::System.Collections.Generic.List<global::Terraria.Item> rewardItems) { }
	public virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> AddMaterialsForCrafting(out global::Terraria.ModLoader.ModPlayer.ItemConsumedCallback itemConsumedCallback) { itemConsumedCallback = default!; return default!; }
	public virtual void OnConsumeMana(global::Terraria.Item item, global::System.Int32 manaConsumed) { }
	public virtual void ModifyManaCost(global::Terraria.Item item, ref global::System.Single reduce, ref global::System.Single mult) { }
	public virtual void OnMissingMana(global::Terraria.Item item, global::System.Int32 neededMana) { }
	public virtual void GetHealLife(global::Terraria.Item item, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void GetHealMana(global::Terraria.Item item, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual global::System.Boolean CanUseItem(global::Terraria.Item item) { return default!; }
	public virtual global::System.Boolean CanConsumeAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo) { return default!; }
	public virtual void OnConsumeAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo) { }
	public virtual void ModifyWeaponDamage(global::Terraria.Item item, ref global::Terraria.ModLoader.StatModifier damage) { }
	public virtual void ModifyWeaponCrit(global::Terraria.Item item, ref global::System.Single crit) { }
	public virtual void ModifyWeaponKnockback(global::Terraria.Item item, ref global::Terraria.ModLoader.StatModifier knockback) { }
	public virtual void ModifyItemScale(global::Terraria.Item item, ref global::System.Single scale) { }
	public virtual void MeleeEffects(global::Terraria.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual global::System.Single UseTimeMultiplier(global::Terraria.Item item) { return default!; }
	public virtual global::System.Single UseAnimationMultiplier(global::Terraria.Item item) { return default!; }
	public virtual global::System.Single UseSpeedMultiplier(global::Terraria.Item item) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanAutoReuseItem(global::Terraria.Item item) { return default!; }
	public virtual global::System.Boolean FreeDodge(global::Terraria.Player.HurtInfo info) { return default!; }
	public virtual global::System.Boolean ConsumableDodge(global::Terraria.Player.HurtInfo info) { return default!; }
	public virtual void ModifyHitByNPC(global::Terraria.NPC npc, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void ModifyHitByProjectile(global::Terraria.Projectile proj, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void ModifyHitNPC(global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void ModifyHitNPCWithProj(global::Terraria.Projectile proj, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void CopyClientState(global::Terraria.ModLoader.ModPlayer targetCopy) { }
	public virtual void SendClientChanges(global::Terraria.ModLoader.ModPlayer clientPlayer) { }
	public virtual void PostNurseHeal(global::Terraria.NPC nurse, global::System.Int32 health, global::System.Boolean removeDebuffs, global::System.Int32 price) { }
	public virtual void ModifyNursePrice(global::Terraria.NPC nurse, global::System.Int32 health, global::System.Boolean removeDebuffs, ref global::System.Int32 price) { }
	public virtual global::System.Boolean ModifyNurseHeal(global::Terraria.NPC nurse, ref global::System.Int32 health, ref global::System.Boolean removeDebuffs, ref global::System.String chatText) { return default!; }
	public virtual void OnHitByNPC(global::Terraria.NPC npc, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual void OnHitByProjectile(global::Terraria.Projectile proj, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual global::System.Boolean CanBeHitByNPC(global::Terraria.NPC npc, ref global::System.Int32 cooldownSlot) { return default!; }
	public virtual global::System.Boolean CanBeHitByProjectile(global::Terraria.Projectile proj) { return default!; }
	public virtual global::System.Boolean ApplyPotionDelay(global::Terraria.Item item, global::System.Int32 potionDelay) { return default!; }
	public virtual global::System.Boolean Shoot(global::Terraria.Item item, global::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Boolean CanShoot(global::Terraria.Item item) { return default!; }
	public virtual void ModifyShootStats(global::Terraria.Item item, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean Shoot(global::Terraria.Item item, global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Boolean OnPickup(global::Terraria.WorldItem item) { return default!; }
	public virtual global::System.Boolean HoverSlot(global::Terraria.Item[] inventory, global::System.Int32 context, global::System.Int32 slot) { return default!; }
	public virtual global::System.Boolean ShiftClickSlot(global::Terraria.Item[] inventory, global::System.Int32 context, global::System.Int32 slot) { return default!; }
	public virtual global::System.Boolean CanBeTeleportedTo(global::Microsoft.Xna.Framework.Vector2 teleportPosition, global::System.String context) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanCatchNPC(global::Terraria.NPC target, global::Terraria.Item item) { return default!; }
	public virtual void OnCatchNPC(global::Terraria.NPC npc, global::Terraria.Item item, global::System.Boolean failed) { }
	public virtual global::System.Boolean CanBuyItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::Terraria.Item item) { return default!; }
	public virtual void PostBuyItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::Terraria.Item item) { }
	public virtual global::System.Boolean CanSellItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::Terraria.Item item) { return default!; }
	public virtual void PostSellItem(global::Terraria.NPC vendor, global::Terraria.Item[] shopInventory, global::Terraria.Item item) { }
	public virtual void ModifyStartingInventory(global::System.Collections.Generic.IReadOnlyDictionary<global::System.String, global::System.Collections.Generic.List<global::Terraria.Item>> itemsByMod, global::System.Boolean mediumCoreDeath) { }
	public virtual void DrawEffects(global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::System.Single r, ref global::System.Single g, ref global::System.Single b, ref global::System.Single a, ref global::System.Boolean fullBright) { }
	public virtual void DrawPlayer(global::Terraria.Graphics.Camera camera) { }
	public virtual void ModifyZoom(ref global::System.Single zoom) { }
	public virtual void RefreshInfoAccessoriesFromTeamPlayers(global::Terraria.Player otherPlayer) { }
	public virtual void EmitEnchantmentVisualsAt(global::Terraria.Projectile projectile, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 width, global::System.Int32 height) { }
	public virtual global::System.Boolean CanHitNPC(global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPCWithItem(global::Terraria.Item item, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPCWithProj(global::Terraria.Projectile projectile, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanMeleeAttackCollideWithNPC(global::Terraria.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox, global::Terraria.NPC target) { return default!; }
	public virtual void ModifyHitNPCWithItem(global::Terraria.Item item, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitNPCWithItem(global::Terraria.Item item, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Boolean CanHitPvp(global::Terraria.Item item, global::Terraria.Player target) { return default!; }
	public virtual global::System.Boolean CanHitPvpWithProj(global::Terraria.Projectile projectile, global::Terraria.Player target) { return default!; }
	public new virtual global::Terraria.Player Entity { get { return default!; } set { } }
	public new virtual global::Terraria.ModLoader.ModPlayer Clone(global::Terraria.Player newEntity) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	private static global::Terraria.Player __r687616654;
}
public abstract unsafe class GlobalType<T0, T1> : global::Terraria.ModLoader.GlobalType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> where T0 : tml::Terraria.ModLoader.IEntityWithGlobals<T1> where T1 : tml::Terraria.ModLoader.GlobalType<T0, T1> {
	public GlobalType() : base() { }
	public virtual global::System.Boolean AppliesToEntity(T0 entity, global::System.Boolean lateInstantiation) { return default!; }
	protected virtual global::System.Boolean get_CloneNewInstances() { return default!; }
	public virtual T1 NewInstance(T0 target) { return default!; }
	public virtual T1 Clone(T0 @from, T0 to) { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModTile : tml::Terraria.ModLoader.ModTile, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public global::System.Int32 AnimationFrameHeight;
	public global::System.Int32[] AdjTiles;
	public global::System.Single MineResist;
	public global::System.Int32 MinPick;
	public ModTile() : base() { }
	public void AddToArray(ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> values) { }
	public void AddMapEntry(global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Nullable<global::Terraria.Localization.LocalizedText> name) { }
	public virtual void PlaceInWorld(global::System.Int32 i, global::System.Int32 j, global::Terraria.Item item) { }
	public virtual void RandomUpdate(global::System.Int32 i, global::System.Int32 j) { }
	public virtual global::System.Boolean IsTileDangerous(global::System.Int32 i, global::System.Int32 j, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean IsTileBiomeSightable(global::System.Int32 i, global::System.Int32 j, ref global::Microsoft.Xna.Framework.Graphics.Color sightColor) { return default!; }
	public virtual void SetSpriteEffects(global::System.Int32 i, global::System.Int32 j, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public virtual void AdjustMultiTileVineParameters(global::System.Int32 i, global::System.Int32 j, ref global::System.Nullable<global::System.Single> overrideWindCycle, ref global::System.Single windPushPowerX, ref global::System.Single windPushPowerY, ref global::System.Boolean dontRotateTopTiles, ref global::System.Single totalWindMultiplier, ref global::Microsoft.Xna.Framework.Graphics.Texture2D glowTexture, ref global::Microsoft.Xna.Framework.Graphics.Color glowColor) { }
	public virtual void GetTileFlameData(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.GameContent.Drawing.TileDrawing.TileFlameData tileFlameData) { }
	public virtual global::System.Boolean PreDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public virtual void EmitParticles(global::System.Int32 i, global::System.Int32 j, global::Terraria.Tile tileCache, global::System.Int16 tileFrameX, global::System.Int16 tileFrameY, global::Microsoft.Xna.Framework.Graphics.Color tileLight, global::System.Boolean visible) { }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::BunnyLoader.Compatibility.Drawing.TileDrawInfo drawData) { }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::Terraria.DataStructures.TileDrawInfo drawData) { }
	public virtual void SpecialDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	protected static void AddSpecialDrawPoint(global::System.Int32 i, global::System.Int32 j) { }
	public virtual void PostDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual global::System.Boolean HasSmartInteract(global::System.Int32 i, global::System.Int32 j, global::Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings settings) { return default!; }
	public virtual void ModifySittingTargetInfo(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.DataStructures.TileRestingInfo info) { }
	public virtual void ModifySleepingTargetInfo(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.DataStructures.TileRestingInfo info) { }
	public virtual global::System.Single GetTorchLuck(global::Terraria.Player player) { return default!; }
	public virtual void FloorVisuals(global::Terraria.Player player) { }
	public virtual global::System.Boolean HasWalkDust() { return default!; }
	public virtual void WalkDust(ref global::System.Int32 dustType, ref global::System.Boolean makeDust, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public virtual global::System.Boolean SwitchTiles(global::System.Int32 i, global::System.Int32 j, global::Terraria.Entity entity, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 width, global::System.Int32 height, global::Microsoft.Xna.Framework.Vector2 oldPosition, global::System.Int32 objType) { return default!; }
	public virtual void ConvertSource(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { }
	public virtual global::System.Boolean ConvertLegacy(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { return default!; }
	public virtual void DropCritterChance(global::System.Int32 i, global::System.Int32 j, ref global::System.Int32 wormChance, ref global::System.Int32 grassHopperChance, ref global::System.Int32 jungleGrubChance) { }
	public new virtual global::Terraria.Localization.LocalizedText DefaultContainerName(global::System.Int32 frameX, global::System.Int32 frameY) { return default!; }
	public virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> GetItemDropsNative(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public virtual global::System.Collections.Generic.IEnumerable<global::BunnyLoader.Compatibility.Items.Item> GetItemDropsOwned(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> GetItemDrops(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public void AddMapEntry(global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Nullable<global::Terraria.Localization.LocalizedText> name, global::System.Func<global::System.String, global::System.Int32, global::System.Int32, global::System.String> nameFunc) { }
	public new virtual global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> PortHitSound { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModBlockType : tml::Terraria.ModLoader.ModBlockType, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public global::System.Nullable<global::Terraria.Audio.SoundStyle> HitSound;
	public global::System.Int32 DustType;
	public ModBlockType() : base() { }
	public void SetPortHitSound(global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> @value) { }
	public abstract override global::System.String LocalizationCategory { get; }
	public new global::Terraria.Localization.LocalizedText CreateMapEntryName() { return default!; }
	public virtual global::System.Boolean KillSound(global::System.Int32 i, global::System.Int32 j, global::System.Boolean fail) { return default!; }
	public virtual void NumDust(global::System.Int32 i, global::System.Int32 j, global::System.Boolean fail, ref global::System.Int32 num) { }
	public virtual global::System.Boolean CreateDust(global::System.Int32 i, global::System.Int32 j, ref global::System.Int32 type) { return default!; }
	public virtual global::System.Boolean CanPlace(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public virtual global::System.Boolean CanExplode(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public virtual global::System.Boolean PreDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public virtual void PostDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual void RandomUpdate(global::System.Int32 i, global::System.Int32 j, global::System.Boolean underground) { }
	public virtual void PlaceInWorld(global::System.Int32 i, global::System.Int32 j, global::Terraria.Item item) { }
	public virtual void Convert(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	protected override void Register() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class NPCLoader {
	public static readonly global::System.Collections.Generic.HashSet<global::System.Int32> blockLoot;
	public static global::System.Int32 get_NPCCount() { return default!; }
	public static global::Terraria.ModLoader.ModNPC GetNPC(global::System.Int32 type) { return default!; }
	public static global::System.Boolean CheckDead(global::Terraria.NPC npc) { return default!; }
	public static void ModifyHoverBoundingBox(global::Terraria.NPC npc, ref global::Microsoft.Xna.Framework.Rectangle box) { }
	public static void OnHitByItem(global::Terraria.NPC npc, global::Terraria.Player player, global::Terraria.Item item, in global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public static void EditSpawnRate(global::Terraria.Player player, ref global::System.Int32 spawnRate, ref global::System.Int32 maxSpawns) { }
	public static global::System.Int32 SpawnNPC(global::System.Int32 type, global::System.Int32 tileX, global::System.Int32 tileY) { return tml::Terraria.ModLoader.NPCLoader.SpawnNPC(type, tileX, tileY); }
}
public unsafe class ModTouchButton : global::Terraria.ModLoader.ModKeybind {
	public ModTouchButton() : base() { }
	public void set_Icon(global::System.String @value) { }
	public void set_Label(global::System.Func<global::System.String> @value) { }
	public global::System.Boolean get_IsBound() { return default!; }
}
public unsafe class TouchButtonLoader {
	public static global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.ModTouchButton> get_Buttons() { return default!; }
	public static global::Terraria.ModLoader.ModTouchButton RegisterEquipmentInteraction(global::Terraria.ModLoader.Mod mod, global::System.String name, global::System.Func<global::Terraria.Player, global::System.Boolean> available, global::System.Action<global::Terraria.Player> activate) { return default!; }
}
public unsafe class ModKeybind {
	public global::System.Collections.Generic.List<global::System.String> GetAssignedKeys(global::Terraria.GameInput.InputMode mode) { return default!; }
	public global::System.Boolean get_Current() { return default!; }
	public global::System.Boolean get_JustPressed() { return default!; }
	public global::System.Boolean get_JustReleased() { return default!; }
}
public abstract unsafe class DamageClass : tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public DamageClass() : base() { }
	public new static global::Terraria.ModLoader.DamageClass get_Default() { var v = tml::Terraria.ModLoader.DamageClass.Default; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Generic() { var v = tml::Terraria.ModLoader.DamageClass.Generic; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Melee() { var v = tml::Terraria.ModLoader.DamageClass.Melee; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_MeleeNoSpeed() { var v = tml::Terraria.ModLoader.DamageClass.MeleeNoSpeed; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Ranged() { var v = tml::Terraria.ModLoader.DamageClass.Ranged; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Magic() { var v = tml::Terraria.ModLoader.DamageClass.Magic; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Summon() { var v = tml::Terraria.ModLoader.DamageClass.Summon; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_SummonMeleeSpeed() { var v = tml::Terraria.ModLoader.DamageClass.SummonMeleeSpeed; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new static global::Terraria.ModLoader.DamageClass get_Throwing() { var v = tml::Terraria.ModLoader.DamageClass.Throwing; return global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.DamageClass>(ref v); }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public virtual void SetDefaultStats(global::Terraria.Player player) { }
	public virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	public global::System.Boolean CountsAsClass(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe struct StatInheritanceData {
	private readonly tml::Terraria.ModLoader.StatInheritanceData __v;
	internal tml::Terraria.ModLoader.StatInheritanceData __Tml => __v;
	public StatInheritanceData(tml::Terraria.ModLoader.StatInheritanceData v) { this.__v = v; }
	public static readonly global::Terraria.ModLoader.StatInheritanceData Full;
	public static readonly global::Terraria.ModLoader.StatInheritanceData None;
	public global::System.Single damageInheritance;
	public global::System.Single critChanceInheritance;
	public global::System.Single attackSpeedInheritance;
	public global::System.Single armorPenInheritance;
	public global::System.Single knockbackInheritance;
	public StatInheritanceData(global::System.Single damageInheritance, global::System.Single critChanceInheritance, global::System.Single attackSpeedInheritance, global::System.Single armorPenInheritance, global::System.Single knockbackInheritance) { this.damageInheritance = damageInheritance; this.critChanceInheritance = critChanceInheritance; this.attackSpeedInheritance = attackSpeedInheritance; this.armorPenInheritance = armorPenInheritance; this.knockbackInheritance = knockbackInheritance; }
}
public abstract unsafe class ModSystem : tml::Terraria.ModLoader.ModSystem, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModSystem() : base() { }
	public virtual void SaveWorldData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadWorldData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void SaveWorldHeader(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void ModifyWorldGenTasks(global::System.Collections.Generic.List<global::Terraria.WorldBuilding.GenPass> tasks) { }
	public virtual void ModifyWorldGenTasks(global::System.Collections.Generic.List<global::Terraria.WorldBuilding.GenPass> tasks, ref global::System.Double totalWeight) { }
	public virtual void ModifyHardmodeTasks(global::System.Collections.Generic.List<global::Terraria.WorldBuilding.GenPass> tasks) { }
	public virtual void ModifySunLightColor(ref global::Microsoft.Xna.Framework.Graphics.Color tileColor, ref global::Microsoft.Xna.Framework.Graphics.Color backgroundColor) { }
	public virtual void UpdateUI(global::Microsoft.Xna.Framework.GameTime gameTime) { }
	public virtual void ModifyInterfaceLayers(global::System.Collections.Generic.List<global::Terraria.UI.GameInterfaceLayer> layers) { }
	public virtual void ModifyTransformMatrix(ref global::Terraria.Graphics.SpriteViewMatrix transform) { }
	public virtual void PostDrawInterface(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual void PreDrawMapIconOverlay(global::System.Collections.Generic.IReadOnlyList<global::Terraria.Map.IMapLayer> layers, global::Terraria.Map.MapOverlayDrawContext context) { }
	public virtual void ModifyGameTipVisibility(global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.GameTipData> gameTips) { }
	public virtual global::System.Boolean HijackSendData(global::System.Int32 whoAmI, global::System.Int32 msgType, global::System.Int32 remoteClient, global::System.Int32 ignoreClient, global::Terraria.Localization.NetworkText text, global::System.Int32 number, global::System.Single number2, global::System.Single number3, global::System.Single number4, global::System.Int32 number5, global::System.Int32 number6, global::System.Int32 number7) { return default!; }
	public virtual global::System.Boolean CanWorldBePlayed(global::Terraria.IO.PlayerFileData playerData, global::Terraria.IO.WorldFileData worldFileData) { return default!; }
	public virtual global::System.String WorldCanBePlayedRejectionMessage(global::Terraria.IO.PlayerFileData playerData, global::Terraria.IO.WorldFileData worldFileData) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class KeybindLoader {
	public static global::Terraria.ModLoader.ModKeybind RegisterKeybind(global::Terraria.ModLoader.Mod mod, global::System.String name, global::Microsoft.Xna.Framework.Input.Keys defaultBinding) { return default!; }
	public static global::Terraria.ModLoader.ModKeybind RegisterKeybind(global::Terraria.ModLoader.Mod mod, global::System.String name, global::System.String defaultBinding) { return default!; }
}
public unsafe class MusicLoader {
	public static global::System.Int32 GetMusicSlot(global::Terraria.ModLoader.Mod mod, global::System.String musicPath) { return default!; }
	public static global::System.Int32 GetMusicSlot(global::System.String musicPath) { return tml::Terraria.ModLoader.MusicLoader.GetMusicSlot(musicPath); }
	public static void AddMusicBox(global::Terraria.ModLoader.Mod mod, global::System.Int32 musicSlot, global::System.Int32 itemType, global::System.Int32 tileType, global::System.Int32 tileFrameY) { }
	public static void SetFade(global::System.Int32 slot, global::System.Single fade) { }
}
public abstract unsafe class ModTexturedType : tml::Terraria.ModLoader.ModTexturedType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModTexturedType() : base() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	protected override void Register() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe struct StatModifier {
	private readonly tml::Terraria.ModLoader.StatModifier __v;
	internal tml::Terraria.ModLoader.StatModifier __Tml => __v;
	public StatModifier(tml::Terraria.ModLoader.StatModifier v) { this.__v = v; }
	public static readonly global::Terraria.ModLoader.StatModifier Default;
	public global::System.Single Base;
	public global::System.Single Flat;
	public StatModifier(global::System.Single additive, global::System.Single multiplicative, global::System.Single flat, global::System.Single @base) { this.Flat = flat; this.Base = @base; }
	public global::System.Single get_Additive() { return default!; }
	public global::System.Single get_Multiplicative() { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Addition(global::Terraria.ModLoader.StatModifier m, global::System.Single @add) { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Subtraction(global::Terraria.ModLoader.StatModifier m, global::System.Single sub) { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Multiply(global::Terraria.ModLoader.StatModifier m, global::System.Single mul) { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Division(global::Terraria.ModLoader.StatModifier m, global::System.Single div) { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Addition(global::System.Single @add, global::Terraria.ModLoader.StatModifier m) { return default!; }
	public static global::Terraria.ModLoader.StatModifier op_Multiply(global::System.Single mul, global::Terraria.ModLoader.StatModifier m) { return default!; }
	public global::System.Single ApplyTo(global::System.Single baseValue) { return default!; }
	public global::Terraria.ModLoader.StatModifier CombineWith(global::Terraria.ModLoader.StatModifier m) { return default!; }
}
public unsafe class ItemLoader {
	public static global::System.Boolean ReforgePrice(global::Terraria.Item item, ref global::System.Int32 reforgePrice, ref global::System.Boolean canApplyDiscount) { return default!; }
	public static global::System.Boolean CanPickup(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public static global::System.Boolean OnPickup(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public static void OnHitNPC(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.NPC target, in global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public static global::Terraria.Player get_ArmorSetPlayer() { return default!; }
	public static global::Terraria.ModLoader.ModItem GetItem(global::System.Int32 type) {
		var r = tml::Terraria.ModLoader.ItemLoader.GetItem(type);
		return r == null ? null : global::System.Runtime.CompilerServices.Unsafe.As<tml::Terraria.ModLoader.ModItem, global::Terraria.ModLoader.ModItem>(ref r);
	}
	public static global::System.Int32 get_ItemCount() { return default!; }
	public static void HoldoutOrigin(global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Vector2 origin) { }
	public static global::System.Boolean ReforgePrice(global::Terraria.Item item, ref global::System.Int64 reforgePrice, ref global::System.Boolean canApplyDiscount) { return default!; }
	public static global::System.Boolean PreDrawInInventory(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch batch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { return default!; }
	public static global::System.Boolean ConsumeItem(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
}
public unsafe class TooltipLine : tml::Terraria.ModLoader.TooltipLine {
	public global::System.Boolean IsModifier;
	public global::System.Boolean IsModifierBad;
	public global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> OverrideColor;
	public TooltipLine(global::Terraria.ModLoader.Mod mod, global::System.String name, global::System.String text) : base((tml::Terraria.ModLoader.Mod)default!, (global::System.String)name, (global::System.String)text) { }
}
public abstract unsafe class ModPrefix : tml::Terraria.ModLoader.ModPrefix, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModPrefix() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public new virtual global::Terraria.ModLoader.PrefixCategory Category { get { return default!; } }
	public virtual global::System.Single RollChance(global::Terraria.Item item) { return default!; }
	public virtual global::System.Boolean CanRoll(global::Terraria.Item item) { return default!; }
	public virtual global::System.Boolean AllStatChangesHaveEffectOn(global::Terraria.Item item) { return default!; }
	public virtual void Apply(global::Terraria.Item item) { }
	public virtual void ApplyAccessoryEffects(global::Terraria.Player player) { }
	public virtual global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.TooltipLine> GetTooltipLines(global::Terraria.Item item) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class ILocalizedModTypeExtensions {
	public static global::Terraria.Localization.LocalizedText GetLocalization(global::Terraria.ModLoader.ILocalizedModType self, global::System.String suffix, global::System.Func<global::System.String> makeDefaultValue) { return default!; }
	public static global::System.String GetLocalizedValue(global::Terraria.ModLoader.ILocalizedModType self, global::System.String suffix) { return default!; }
}
public unsafe interface ILocalizedModType : global::Terraria.ModLoader.IModType {
	public abstract global::System.String get_LocalizationCategory();
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
}
public abstract unsafe class ModTileEntity : tml::Terraria.ModLoader.ModTileEntity, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModTileEntity() : base() { }
	public global::System.Int32 get_ID() { return default!; }
	public global::Terraria.DataStructures.Point16 get_Position() { return default!; }
	protected virtual void Register() { }
	public static global::System.Boolean TryGetByID(global::System.Int32 id, out global::Terraria.ModLoader.ModTileEntity entity) { entity = default!; return default!; }
	public override global::System.Boolean IsTileValidForEntity(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public new global::Terraria.DataStructures.PlacementHook Generic_HookPostPlaceMyPlayer { get { return default!; } }
	public virtual void SaveData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual global::System.Boolean get_NewInstanceOnNetReceive() { return default!; }
	public virtual void OnNetReceiveApplied() { }
	public static global::System.Collections.Generic.IReadOnlyDictionary<global::System.Int32, global::Terraria.ModLoader.ModTileEntity> get_ByID() { return default!; }
	public static global::System.Collections.Generic.IReadOnlyDictionary<global::Terraria.DataStructures.Point16, global::Terraria.ModLoader.ModTileEntity> get_ByPosition() { return default!; }
	public static global::System.Boolean TryGet(global::Terraria.DataStructures.Point16 position, out global::Terraria.ModLoader.ModTileEntity entity) { entity = default!; return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModTileEntity)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	public new virtual void SetupContent() { }
	public new virtual void SetStaticDefaults() { }
	protected new virtual void InitTemplateInstance() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModGore : tml::Terraria.ModLoader.ModGore, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModGore() : base() { }
	public virtual void OnSpawn(global::Terraria.Gore gore, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean Update(global::Terraria.Gore gore) { return default!; }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Terraria.Gore gore, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class NPCShop : global::Terraria.ModLoader.AbstractNPCShop {
	public unsafe class Entry : tml::Terraria.ModLoader.NPCShop.Entry {
		public Entry(global::System.Int32 item, global::Terraria.Condition[] conditions) : base(item, AbstractNPCShop.__Conds(conditions)) { }
		public Entry(global::Terraria.Item item, global::Terraria.Condition[] conditions) : base(item.__Tml, AbstractNPCShop.__Conds(conditions)) { }
		protected new virtual global::Terraria.Condition[] RawConditions { get { return default!; } }
		public new virtual global::Terraria.Item Item { get { return default!; } }
		public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Condition> Conditions { get { return default!; } }
	}
	public NPCShop(global::System.Int32 npcType) : base(npcType, "Shop") { }
	public NPCShop(global::System.Int32 npcType, global::System.String name) : base(npcType, name) { }
	public global::System.Boolean TryGetEntry(global::System.Int32 item, out global::Terraria.ModLoader.NPCShop.Entry entry) { entry = default!; return false; }
	public global::Terraria.ModLoader.NPCShop Add(global::Terraria.ModLoader.NPCShop.Entry[] added) { ((tml::Terraria.ModLoader.NPCShop)this).Add((tml::Terraria.ModLoader.NPCShop.Entry[])(object)added); return this; }
	public global::Terraria.ModLoader.NPCShop Add(global::Terraria.Item item, global::Terraria.Condition[] conditions) { ((tml::Terraria.ModLoader.NPCShop)this).Add(item.__Tml, AbstractNPCShop.__Conds(conditions)); return this; }
	public global::Terraria.ModLoader.NPCShop Add(global::System.Int32 item, global::Terraria.Condition[] conditions) { ((tml::Terraria.ModLoader.NPCShop)this).Add(item, AbstractNPCShop.__Conds(conditions)); return this; }
	public global::Terraria.ModLoader.NPCShop Add<M0>(global::Terraria.Condition[] conditions) where M0 : tml::Terraria.ModLoader.ModItem { ((tml::Terraria.ModLoader.NPCShop)this).Add<M0>(AbstractNPCShop.__Conds(conditions)); return this; }
	public global::Terraria.ModLoader.NPCShop InsertAfter(global::System.Int32 target, global::System.Int32 item, global::Terraria.Condition[] conditions) { ((tml::Terraria.ModLoader.NPCShop)this).InsertAfter(target, item, AbstractNPCShop.__Conds(conditions)); return this; }
	public global::Terraria.ModLoader.NPCShop InsertAfter(global::System.Int32 target, global::Terraria.Item item, global::Terraria.Condition[] conditions) { ((tml::Terraria.ModLoader.NPCShop)this).InsertAfter(target, item.__Tml, AbstractNPCShop.__Conds(conditions)); return this; }
	public global::Terraria.ModLoader.NPCShop InsertAfter(global::Terraria.ModLoader.NPCShop.Entry target, global::Terraria.Item item, global::Terraria.Condition[] conditions) { ((tml::Terraria.ModLoader.NPCShop)this).InsertAfter((tml::Terraria.ModLoader.NPCShop.Entry)target, item.__Tml, AbstractNPCShop.__Conds(conditions)); return this; }
	protected new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.AbstractNPCShop.Entry> AllEntries { get { return default!; } }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.AbstractNPCShop.Entry> ActiveEntries { get { return default!; } }
	public new virtual void FillShop(global::System.Collections.Generic.ICollection<global::Terraria.Item> items, global::Terraria.NPC npc) { }
	public new virtual void FillShop(global::Terraria.Item[] items, global::Terraria.NPC npc, out global::System.Boolean overflow) { overflow = default!; }
}
public unsafe class MeleeDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public MeleeDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class RangedDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public RangedDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class MagicDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public MagicDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class SummonDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public SummonDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class GenericDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GenericDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class ThrowingDamageClass : global::Terraria.ModLoader.VanillaDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ThrowingDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public sealed unsafe class ModPacket : global::System.IO.BinaryWriter {
	private readonly tml::Terraria.ModLoader.ModPacket __inner;
	internal ModPacket(tml::Terraria.ModLoader.ModPacket inner) : base(inner.BaseStream, global::System.Text.Encoding.UTF8, true) { __inner = inner; }
	public new void Send(global::System.Int32 toClient = -1, global::System.Int32 ignoreClient = -1) { Flush(); __inner.Send(toClient, ignoreClient); }
}
public unsafe class TileLoader {
	public unsafe delegate global::System.Boolean ConvertTile(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::System.Int32 conversionType);
	public static void RegisterConversion(global::System.Int32 tileType, global::System.Int32 conversionType, global::Terraria.ModLoader.TileLoader.ConvertTile conversionDelegate) { }
	public static void RegisterConversion(global::System.Int32 tileType, global::System.Int32 conversionType, global::System.Int32 toType) { tml::Terraria.ModLoader.TileLoader.RegisterConversion(tileType, conversionType, toType); return; }
	public static void RegisterSimpleConversion(global::System.Int32 tileType, global::System.Int32 conversionType, global::System.Int32 toType, global::System.Boolean purification) { tml::Terraria.ModLoader.TileLoader.RegisterSimpleConversion(tileType, conversionType, toType, purification); return; }
	public static global::System.Boolean CanKillTile(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, ref global::System.Boolean blockDamaged) { return default!; }
	public static global::System.String DefaultContainerName(global::System.Int32 type, global::System.Int32 frameX, global::System.Int32 frameY) { return tml::Terraria.ModLoader.TileLoader.DefaultContainerName(type, frameX, frameY); }
	public static global::System.Int32 get_TileCount() { return default!; }
	public static global::System.Boolean CanExplode(global::System.Int32 i, global::System.Int32 j) { return tml::Terraria.ModLoader.TileLoader.CanExplode(i, j); }
	public static global::Terraria.ModLoader.ModTile GetTile(global::System.Int32 type) { return default!; }
	public static global::System.Int32 GetItemDropFromTypeAndStyle(global::System.Int32 type, global::System.Int32 style) { return tml::Terraria.ModLoader.TileLoader.GetItemDropFromTypeAndStyle(type, style); }
}
public unsafe class WallLoader {
	public static void RegisterSimpleConversion(global::System.Int32 wallType, global::System.Int32 conversionType, global::System.Int32 toType, global::System.Boolean purification) { tml::Terraria.ModLoader.WallLoader.RegisterSimpleConversion(wallType, conversionType, toType, purification); return; }
	public static global::System.Int32 get_WallCount() { return default!; }
	public static global::Terraria.ModLoader.ModWall GetWall(global::System.Int32 type) { return default!; }
	public static global::System.Boolean CanExplode(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type) { return tml::Terraria.ModLoader.WallLoader.CanExplode(i, j, type); }
}
public abstract unsafe class ModBiomeConversion : tml::Terraria.ModLoader.ModBiomeConversion, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBiomeConversion() : base() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModWaterStyle : tml::Terraria.ModLoader.ModWaterStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModWaterStyle() : base() { }
	public override global::System.Int32 ChooseWaterfallStyle() { return default!; }
	public override global::System.Int32 GetSplashDust() { return default!; }
	public override global::System.Int32 GetDropletGore() { return default!; }
	public new virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetRainTexture() { return default!; }
	public new virtual global::Microsoft.Xna.Framework.Graphics.Color BiomeHairColor() { return default!; }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModWaterfallStyle : tml::Terraria.ModLoader.ModWaterfallStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModWaterfallStyle() : base() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModWall : tml::Terraria.ModLoader.ModWall, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModWall() : base() { }
	public void AddMapEntry(global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Nullable<global::Terraria.Localization.LocalizedText> name) { }
	public virtual void ConvertSource(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { }
	public virtual global::System.Boolean ConvertLegacy(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { return default!; }
	public virtual void RandomUpdate(global::System.Int32 i, global::System.Int32 j) { }
	public virtual void PlaceInWorld(global::System.Int32 i, global::System.Int32 j, global::Terraria.Item item) { }
	public virtual global::System.Boolean PreDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public virtual void PostDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual global::System.Boolean CanBeTeleportedTo(global::System.Int32 i, global::System.Int32 j, global::Terraria.Player player, global::System.String context) { return default!; }
	public new virtual global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> PortHitSound { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe interface ILoadable : tml::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	void tml::Terraria.ModLoader.ILoadable.Load(tml::Terraria.ModLoader.Mod mod) { this.Load((global::Terraria.ModLoader.Mod)mod); }
	void tml::Terraria.ModLoader.ILoadable.Unload() { this.Unload(); }
	public sealed unsafe class AutoloadImpl : tml::Terraria.ModLoader.ILoadable.AutoloadImpl, global::Terraria.ModLoader.IAutoloader {
		public AutoloadImpl() : base() { }
		static void global::Terraria.ModLoader.IAutoloader.Autoload(global::Terraria.ModLoader.Mod mod, global::System.Type type) { }
	}
	public virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public abstract void Load(global::Terraria.ModLoader.Mod mod);
	public abstract void Unload();
}
public unsafe interface IAutoload<T0> {
}
public sealed unsafe class LegacyNameAttribute {
	public LegacyNameAttribute(global::System.String[] names) { }
}
public sealed unsafe class NativeWaterVisibleWall {
	public NativeWaterVisibleWall(global::System.Int32 wall, delegate* unmanaged<global::System.Int32, global::System.Int32> callback) { }
	public void Dispose() { }
}
public unsafe class ModTypeLookup<T0> where T0 : tml::Terraria.ModLoader.IModType {
	public static void Register(T0 instance) { }
}
public abstract unsafe class ModBossBarStyle : tml::Terraria.ModLoader.ModBossBarStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBossBarStyle() : base() { }
	public virtual void Update(global::Terraria.GameContent.UI.BigProgressBar.IBigProgressBar currentBar, ref global::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo info) { }
	public virtual void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Terraria.GameContent.UI.BigProgressBar.IBigProgressBar currentBar, global::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo info) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class GameWindowTitles {
	public static global::System.IDisposable Push(global::System.String title) { return default!; }
}
public abstract unsafe class ModBossBar : tml::Terraria.ModLoader.ModBossBar, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBossBar() : base() { }
	public virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetIconTexture(ref global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> iconFrame) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> ModifyInfo(ref global::Terraria.GameContent.UI.BigProgressBar.BigProgressBarInfo info, ref global::System.Single life, ref global::System.Single lifeMax, ref global::System.Single shield, ref global::System.Single shieldMax) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Terraria.NPC npc, ref global::Terraria.DataStructures.BossBarDrawParams drawParams) { return default!; }
	public virtual void PostDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Terraria.NPC npc, global::Terraria.DataStructures.BossBarDrawParams drawParams) { }
	public static global::Terraria.ModLoader.ModBossBar op_Implicit(global::Terraria.GameContent.UI.BigProgressBar.NeverValidProgressBar bar) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModResourceOverlay : tml::Terraria.ModLoader.ModResourceOverlay, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModResourceOverlay() : base() { }
	public virtual global::System.Boolean AppliesToResourceDisplay(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean PreDrawResource(global::Terraria.ModLoader.ResourceOverlayDrawContext context) { return default!; }
	public virtual void PostDrawResource(global::Terraria.ModLoader.ResourceOverlayDrawContext context) { }
	public virtual global::System.Boolean PreDrawResourceDisplay(global::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot snapshot, global::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet displaySet, global::System.Boolean drawingLife, ref global::Microsoft.Xna.Framework.Graphics.Color textColor, out global::System.Boolean drawText) { drawText = default!; return default!; }
	public virtual void PostDrawResourceDisplay(global::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot snapshot, global::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet displaySet, global::System.Boolean drawingLife, global::Microsoft.Xna.Framework.Graphics.Color textColor, global::System.Boolean drawText) { }
	public virtual global::System.Boolean DisplayHoverText(global::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot snapshot, global::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet displaySet, global::System.Boolean drawingLife) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe struct ResourceOverlayDrawContext {
	private readonly tml::Terraria.ModLoader.ResourceOverlayDrawContext __v;
	internal tml::Terraria.ModLoader.ResourceOverlayDrawContext __Tml => __v;
	public ResourceOverlayDrawContext(tml::Terraria.ModLoader.ResourceOverlayDrawContext v) { this.__v = v; }
	public readonly global::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot snapshot;
	public readonly global::System.Int32 resourceNumber;
	public global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> texture;
	public global::Microsoft.Xna.Framework.Vector2 position;
	public global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> source;
	public global::Microsoft.Xna.Framework.Graphics.Color color;
	public global::System.Single rotation;
	public global::Microsoft.Xna.Framework.Vector2 origin;
	public global::Microsoft.Xna.Framework.Vector2 scale;
	public global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects;
	public ResourceOverlayDrawContext(global::Terraria.GameContent.UI.ResourceSets.PlayerStatsSnapshot snapshot, global::Terraria.GameContent.UI.ResourceSets.IPlayerResourcesDisplaySet displaySet, global::System.Int32 resourceNumber, global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> texture) { this.snapshot = snapshot; this.resourceNumber = resourceNumber; this.texture = texture; }
	public void Draw() { }
}
public unsafe interface IModType {
	public abstract global::Terraria.ModLoader.Mod get_Mod();
	public abstract global::System.String get_Name();
	public abstract global::System.String get_FullName();
}
public abstract unsafe class ModCactus : global::Terraria.ModLoader.IPlant, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModCactus() { }
	public virtual global::System.Int32 get_PlantTileId() { return default!; }
	public virtual global::System.Int32 get_VanillaCount() { return default!; }
	public virtual global::System.Int32[] get_GrowsOnTileId() { return default!; }
	public virtual void set_GrowsOnTileId(global::System.Int32[] @value) { }
	public abstract void SetStaticDefaults();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTexture();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetFruitTexture();
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_PlantTileId() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_VanillaCount() { return default!; }
	global::System.Int32[] global::Terraria.ModLoader.IPlant.get_GrowsOnTileId() { return default!; }
	void global::Terraria.ModLoader.IPlant.set_GrowsOnTileId(global::System.Int32[] @value) { }
	global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> global::Terraria.ModLoader.IPlant.GetTexture() { return default!; }
	void global::Terraria.ModLoader.IPlant.SetStaticDefaults() { }
}
public abstract unsafe class ModPalmTree : global::Terraria.ModLoader.ITree, global::Terraria.ModLoader.IPlant, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModPalmTree() { }
	public virtual global::System.Int32 get_PlantTileId() { return default!; }
	public virtual global::System.Int32 get_VanillaCount() { return default!; }
	public virtual global::System.Int32[] get_GrowsOnTileId() { return default!; }
	public virtual void set_GrowsOnTileId(global::System.Int32[] @value) { }
	public abstract global::Terraria.GameContent.TreePaintingSettings get_TreeShaderSettings();
	public virtual global::Terraria.Enums.TreeTypes get_CountsAsTreeType() { return default!; }
	public abstract void SetStaticDefaults();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTexture();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTopTextures();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetOasisTopTextures();
	public abstract global::System.Int32 DropWood();
	public virtual global::System.Int32 CreateDust() { return default!; }
	public virtual global::System.Int32 TreeLeaf() { return default!; }
	public virtual global::System.Boolean Shake(global::System.Int32 x, global::System.Int32 y, ref global::System.Boolean createLeaves) { return default!; }
	public virtual global::System.Int32 SaplingGrowthType(ref global::System.Int32 style) { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_PlantTileId() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_VanillaCount() { return default!; }
	global::System.Int32[] global::Terraria.ModLoader.IPlant.get_GrowsOnTileId() { return default!; }
	void global::Terraria.ModLoader.IPlant.set_GrowsOnTileId(global::System.Int32[] @value) { }
	global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> global::Terraria.ModLoader.IPlant.GetTexture() { return default!; }
	void global::Terraria.ModLoader.IPlant.SetStaticDefaults() { }
	global::Terraria.Enums.TreeTypes global::Terraria.ModLoader.ITree.get_CountsAsTreeType() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.ITree.TreeLeaf() { return default!; }
	global::System.Boolean global::Terraria.ModLoader.ITree.Shake(global::System.Int32 x, global::System.Int32 y, ref global::System.Boolean createLeaves) { return default!; }
}
public abstract unsafe class ModTree : global::Terraria.ModLoader.ITree, global::Terraria.ModLoader.IPlant, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModTree() { }
	public virtual global::System.Int32 get_PlantTileId() { return default!; }
	public virtual global::System.Int32 get_VanillaCount() { return default!; }
	public abstract global::Terraria.GameContent.TreePaintingSettings get_TreeShaderSettings();
	public virtual global::System.Int32[] get_GrowsOnTileId() { return default!; }
	public virtual void set_GrowsOnTileId(global::System.Int32[] @value) { }
	public abstract void SetStaticDefaults();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTexture();
	public virtual global::Terraria.Enums.TreeTypes get_CountsAsTreeType() { return default!; }
	public virtual global::System.Int32 CreateDust() { return default!; }
	public virtual global::System.Int32 TreeLeaf() { return default!; }
	public virtual global::System.Boolean Shake(global::System.Int32 x, global::System.Int32 y, ref global::System.Boolean createLeaves) { return default!; }
	public virtual global::System.Boolean CanDropAcorn() { return default!; }
	public virtual global::System.Int32 SaplingGrowthType(ref global::System.Int32 style) { return default!; }
	public abstract global::System.Int32 DropWood();
	public virtual void SetTreeFoliageSettings(global::System.Int32 i, global::System.Int32 j, global::Terraria.Tile tile, global::System.Int32 xoffset, ref global::System.Int32 treeFrame, global::System.Int32 floorY, ref global::System.Int32 topTextureFrameWidth, ref global::System.Int32 topTextureFrameHeight) { }
	public virtual void SetTreeFoliageSettings(global::Terraria.Tile tile, ref global::System.Int32 xoffset, ref global::System.Int32 treeFrame, ref global::System.Int32 floorY, ref global::System.Int32 topTextureFrameWidth, ref global::System.Int32 topTextureFrameHeight) { }
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTopTextures();
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetBranchTextures();
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_PlantTileId() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_VanillaCount() { return default!; }
	global::System.Int32[] global::Terraria.ModLoader.IPlant.get_GrowsOnTileId() { return default!; }
	void global::Terraria.ModLoader.IPlant.set_GrowsOnTileId(global::System.Int32[] @value) { }
	global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> global::Terraria.ModLoader.IPlant.GetTexture() { return default!; }
	void global::Terraria.ModLoader.IPlant.SetStaticDefaults() { }
	global::Terraria.Enums.TreeTypes global::Terraria.ModLoader.ITree.get_CountsAsTreeType() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.ITree.TreeLeaf() { return default!; }
	global::System.Boolean global::Terraria.ModLoader.ITree.Shake(global::System.Int32 x, global::System.Int32 y, ref global::System.Boolean createLeaves) { return default!; }
}
public abstract unsafe class ModPylon : tml::Terraria.ModLoader.ModPylon, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModPylon() : base() { }
	public new virtual global::Terraria.ModLoader.NPCShop.Entry GetNPCShopEntry() { return default!; }
	public virtual global::System.Boolean ValidTeleportCheck_NPCCount(global::Terraria.GameContent.TeleportPylonInfo pylonInfo, global::System.Int32 defaultNecessaryNPCCount) { return default!; }
	public virtual global::System.Boolean ValidTeleportCheck_BiomeRequirements(global::Terraria.GameContent.TeleportPylonInfo pylonInfo, global::Terraria.SceneMetrics sceneData) { return default!; }
	public virtual global::System.Boolean ValidTeleportCheck_AnyDanger(global::Terraria.GameContent.TeleportPylonInfo pylonInfo) { return default!; }
	public virtual void ValidTeleportCheck_DestinationPostCheck(global::Terraria.GameContent.TeleportPylonInfo destinationPylonInfo, ref global::System.Boolean destinationPylonValid, ref global::System.String errorKey) { }
	public virtual void ValidTeleportCheck_NearbyPostCheck(global::Terraria.GameContent.TeleportPylonInfo nearbyPylonInfo, ref global::System.Boolean destinationPylonValid, ref global::System.Boolean anyNearbyValidPylon, ref global::System.String errorKey) { }
	public virtual void ModifyTeleportationPosition(global::Terraria.GameContent.TeleportPylonInfo destinationPylonInfo, ref global::Microsoft.Xna.Framework.Vector2 teleportationPosition) { }
	public virtual void DrawMapIcon(ref global::Terraria.Map.MapOverlayDrawContext context, ref global::System.String mouseOverText, global::Terraria.GameContent.TeleportPylonInfo pylonInfo, global::System.Boolean isNearPylon, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::System.Single deselectedScale, global::System.Single selectedScale) { }
	public virtual global::System.Boolean HasSmartInteract(global::System.Int32 i, global::System.Int32 j, global::Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings settings) { return default!; }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::BunnyLoader.Compatibility.Drawing.TileDrawInfo drawData) { }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::Terraria.DataStructures.TileDrawInfo drawData) { }
	public global::System.Boolean DefaultDrawMapIcon(ref global::Terraria.Map.MapOverlayDrawContext context, global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> mapIcon, global::Microsoft.Xna.Framework.Vector2 drawCenter, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::System.Single deselectedScale, global::System.Single selectedScale) { return default!; }
	public void DefaultMapClickHandle(global::System.Boolean mouseIsHovering, global::Terraria.GameContent.TeleportPylonInfo pylonInfo, global::System.String hoveringTextKey, ref global::System.String mouseOverText) { }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual void PlaceInWorld(global::System.Int32 i, global::System.Int32 j, global::Terraria.Item item) { }
	public new virtual void RandomUpdate(global::System.Int32 i, global::System.Int32 j) { }
	public new virtual global::System.Boolean IsTileDangerous(global::System.Int32 i, global::System.Int32 j, global::Terraria.Player player) { return default!; }
	public new virtual global::System.Boolean IsTileBiomeSightable(global::System.Int32 i, global::System.Int32 j, ref global::Microsoft.Xna.Framework.Graphics.Color sightColor) { return default!; }
	public new virtual void SetSpriteEffects(global::System.Int32 i, global::System.Int32 j, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public new virtual void AdjustMultiTileVineParameters(global::System.Int32 i, global::System.Int32 j, ref global::System.Nullable<global::System.Single> overrideWindCycle, ref global::System.Single windPushPowerX, ref global::System.Single windPushPowerY, ref global::System.Boolean dontRotateTopTiles, ref global::System.Single totalWindMultiplier, ref global::Microsoft.Xna.Framework.Graphics.Texture2D glowTexture, ref global::Microsoft.Xna.Framework.Graphics.Color glowColor) { }
	public new virtual void GetTileFlameData(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.GameContent.Drawing.TileDrawing.TileFlameData tileFlameData) { }
	public new virtual global::System.Boolean PreDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public new virtual void EmitParticles(global::System.Int32 i, global::System.Int32 j, global::Terraria.Tile tileCache, global::System.Int16 tileFrameX, global::System.Int16 tileFrameY, global::Microsoft.Xna.Framework.Graphics.Color tileLight, global::System.Boolean visible) { }
	public new virtual void SpecialDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void PostDraw(global::System.Int32 i, global::System.Int32 j, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public new virtual void ModifySittingTargetInfo(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.DataStructures.TileRestingInfo info) { }
	public new virtual void ModifySleepingTargetInfo(global::System.Int32 i, global::System.Int32 j, ref global::Terraria.DataStructures.TileRestingInfo info) { }
	public new virtual global::System.Single GetTorchLuck(global::Terraria.Player player) { return default!; }
	public new virtual void FloorVisuals(global::Terraria.Player player) { }
	public new virtual global::System.Boolean HasWalkDust() { return default!; }
	public new virtual void WalkDust(ref global::System.Int32 dustType, ref global::System.Boolean makeDust, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public new virtual global::System.Boolean SwitchTiles(global::System.Int32 i, global::System.Int32 j, global::Terraria.Entity entity, global::Microsoft.Xna.Framework.Vector2 position, global::System.Int32 width, global::System.Int32 height, global::Microsoft.Xna.Framework.Vector2 oldPosition, global::System.Int32 objType) { return default!; }
	public new virtual void ConvertSource(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { }
	public new virtual global::System.Boolean ConvertLegacy(global::System.Int32 i, global::System.Int32 j, global::System.Int32 conversionType) { return default!; }
	public new virtual void DropCritterChance(global::System.Int32 i, global::System.Int32 j, ref global::System.Int32 wormChance, ref global::System.Int32 grassHopperChance, ref global::System.Int32 jungleGrubChance) { }
	public new virtual global::Terraria.Localization.LocalizedText DefaultContainerName(global::System.Int32 frameX, global::System.Int32 frameY) { return default!; }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> GetItemDropsNative(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public new virtual global::System.Collections.Generic.IEnumerable<global::BunnyLoader.Compatibility.Items.Item> GetItemDropsOwned(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public new virtual global::System.Collections.Generic.IEnumerable<global::Terraria.Item> GetItemDrops(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public new virtual global::System.Nullable<global::BunnyLoader.Compatibility.Audio.PortSoundStyle> PortHitSound { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class GlobalTile : tml::Terraria.ModLoader.GlobalTile, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalTile() : base() { }
	public virtual void PlaceInWorld(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Terraria.Item item) { }
	public virtual global::System.Boolean get_FiltersRandomUpdateTypes() { return default!; }
	public virtual void RandomUpdate(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type) { }
	public virtual void FloorVisuals(global::System.Int32 type, global::Terraria.Player player) { }
	public virtual global::System.Nullable<global::System.Boolean> IsTileDangerous(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> IsTileBiomeSightable(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, ref global::Microsoft.Xna.Framework.Graphics.Color sightColor) { return default!; }
	public virtual global::System.ReadOnlySpan<global::System.Int32> get_ModifyLightTileTypes() { return default!; }
	public virtual global::System.Boolean PreDraw(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public virtual void PostDraw(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual global::System.Boolean HasPostDrawForType(global::System.Int32 type) { return default!; }
	public virtual global::System.Boolean CanSkipPostDrawInArea(global::System.Int32 left, global::System.Int32 top, global::System.Int32 right, global::System.Int32 bottom) { return default!; }
	public virtual void EmitParticles(global::System.Int32 i, global::System.Int32 j, global::Terraria.Tile tileCache, global::System.UInt16 typeCache, global::System.Int16 tileFrameX, global::System.Int16 tileFrameY, global::Microsoft.Xna.Framework.Graphics.Color tileLight, global::System.Boolean visible) { }
	public virtual global::System.Boolean get_IsDrawEffectsActive() { return default!; }
	public virtual global::System.Boolean get_DrawEffectsModifiesTileData() { return default!; }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::BunnyLoader.Compatibility.Drawing.TileDrawInfo drawData) { }
	public virtual void DrawEffects(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::Terraria.DataStructures.TileDrawInfo drawData) { }
	public virtual void SpecialDraw(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { }
	public virtual void PreShakeTree(global::System.Int32 x, global::System.Int32 y, global::Terraria.Enums.TreeTypes treeType) { }
	public virtual global::System.Boolean ShakeTree(global::System.Int32 x, global::System.Int32 y, global::Terraria.Enums.TreeTypes treeType) { return default!; }
	public virtual void SetSpriteEffects(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModBiome : tml::Terraria.ModLoader.ModBiome, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBiome() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public virtual void OnEnter(global::Terraria.Player player) { }
	public virtual void OnInBiome(global::Terraria.Player player) { }
	public virtual void OnLeave(global::Terraria.Player player) { }
	public virtual global::System.Boolean IsBiomeActive(global::Terraria.Player player) { return default!; }
	public new virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> BackgroundColor { get { return default!; } }
	public new global::Terraria.GameContent.Bestiary.ModBiomeBestiaryInfoElement ModBiomeBestiaryInfoElement { get { return default!; } set { } }
	public new virtual global::Terraria.ModLoader.SceneEffectPriority Priority { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModWaterStyle WaterStyle { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModSurfaceBackgroundStyle SurfaceBackgroundStyle { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModUndergroundBackgroundStyle UndergroundBackgroundStyle { get { return default!; } }
	public virtual global::System.Boolean IsSceneEffectActive(global::Terraria.Player player) { return default!; }
	public new virtual global::Terraria.Graphics.Capture.CaptureBiome.TileColorStyle TileColorStyle { get { return default!; } }
	public new virtual void MapBackgroundColor(ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public new virtual global::System.Single GetWeight(global::Terraria.Player player) { return default!; }
	public new virtual void SpecialVisuals(global::Terraria.Player player, global::System.Boolean isActive) { }
	protected new virtual void Register() { }
	public new virtual global::System.String Texture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public enum SceneEffectPriority : global::System.Int32 {
	None = 0,
	Environment = 1,
	BiomeLow = 2,
	BiomeHigh = 3,
	BossLow = 4,
	BossMedium = 5,
	BossHigh = 6,
	Event = 7,
	BiomeMedium = 8,
}
public abstract unsafe class ModSceneEffect : tml::Terraria.ModLoader.ModSceneEffect, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModSceneEffect() : base() { }
	public new virtual global::Terraria.ModLoader.ModWaterStyle WaterStyle { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModSurfaceBackgroundStyle SurfaceBackgroundStyle { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModUndergroundBackgroundStyle UndergroundBackgroundStyle { get { return default!; } }
	public virtual void MapBackgroundColor(ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public new virtual global::Terraria.Graphics.Capture.CaptureBiome.TileColorStyle TileColorStyle { get { return default!; } }
	public new virtual global::Terraria.ModLoader.SceneEffectPriority Priority { get { return default!; } }
	public virtual global::System.Single GetWeight(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean IsSceneEffectActive(global::Terraria.Player player) { return default!; }
	public virtual void SpecialVisuals(global::Terraria.Player player, global::System.Boolean isActive) { }
	public new virtual global::System.String Texture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class WallFrameVariant {
	public unsafe delegate void Callback(global::System.Int32 x, global::System.Int32 y, global::System.Int32 type, ref global::Microsoft.Xna.Framework.Rectangle source);
	public static void Register(global::System.Int32 type, global::Terraria.ModLoader.WallFrameVariant.Callback callback) { }
	public static void Unregister(global::System.Int32 type, global::Terraria.ModLoader.WallFrameVariant.Callback callback) { }
}
public unsafe class WorldDrawPrepareStage {
	public static void add_Prepare(global::System.Action @value) { }
	public static void remove_Prepare(global::System.Action @value) { }
}
public unsafe class NormalLiquidTextureStage {
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Texture2D Callback(global::Microsoft.Xna.Framework.Graphics.Texture2D original, global::System.Int32 textureStyle);
	public static void add_SelectTexture(global::Terraria.ModLoader.NormalLiquidTextureStage.Callback @value) { }
	public static void remove_SelectTexture(global::Terraria.ModLoader.NormalLiquidTextureStage.Callback @value) { }
}
public unsafe class PartialLiquidTextureStage {
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Texture2D Callback(global::Microsoft.Xna.Framework.Graphics.Texture2D original, global::System.Int32 style, global::System.Int32 kind);
	public static void add_SelectTexture(global::Terraria.ModLoader.PartialLiquidTextureStage.Callback @value) { }
	public static void remove_SelectTexture(global::Terraria.ModLoader.PartialLiquidTextureStage.Callback @value) { }
}
public unsafe class OldLiquidTextureStages {
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Texture2D Callback(global::Microsoft.Xna.Framework.Graphics.Texture2D original, global::System.Int32 style, global::System.Int32 kind);
	public static void add_SelectTexture(global::Terraria.ModLoader.OldLiquidTextureStages.Callback @value) { }
	public static void remove_SelectTexture(global::Terraria.ModLoader.OldLiquidTextureStages.Callback @value) { }
}
public unsafe class AmbientLavaIdStages {
	public unsafe delegate global::System.Int32 Callback(global::System.Int32 kind, global::System.Int32 original);
	public static void add_SelectId(global::Terraria.ModLoader.AmbientLavaIdStages.Callback @value) { }
	public static void remove_SelectId(global::Terraria.ModLoader.AmbientLavaIdStages.Callback @value) { }
}
public unsafe class EntityLavaSplashStage {
	public unsafe delegate global::System.Int32 Callback(global::System.Int32 vanillaDustType);
	public static void add_SelectDust(global::Terraria.ModLoader.EntityLavaSplashStage.Callback @value) { }
	public static void remove_SelectDust(global::Terraria.ModLoader.EntityLavaSplashStage.Callback @value) { }
}
public unsafe class PlayerLavaBurnStage {
	public unsafe delegate void Callback(global::Terraria.Player player, global::System.Int32 onFireTime);
	public static void add_BeforeOnFire(global::Terraria.ModLoader.PlayerLavaBurnStage.Callback @value) { }
	public static void remove_BeforeOnFire(global::Terraria.ModLoader.PlayerLavaBurnStage.Callback @value) { }
}
public unsafe class NormalLiquidDrawStages {
	public unsafe delegate void ColorCallback(global::System.Int32 x, global::System.Int32 y, global::System.Int32 style, ref global::Terraria.Graphics.VertexColors colors);
	public unsafe delegate void PostCallback(global::System.Int32 x, global::System.Int32 y, global::System.Int32 style);
	public static void add_ModifyColor(global::Terraria.ModLoader.NormalLiquidDrawStages.ColorCallback @value) { }
	public static void remove_ModifyColor(global::Terraria.ModLoader.NormalLiquidDrawStages.ColorCallback @value) { }
	public static void add_AfterDraw(global::Terraria.ModLoader.NormalLiquidDrawStages.PostCallback @value) { }
	public static void remove_AfterDraw(global::Terraria.ModLoader.NormalLiquidDrawStages.PostCallback @value) { }
}
public unsafe class OldLiquidTileStages {
	public unsafe delegate void Callback(global::System.Int32 phase, global::System.Int32 x, global::System.Int32 y, global::System.Int32 style, global::System.Boolean background);
	public static void add_TileStage(global::Terraria.ModLoader.OldLiquidTileStages.Callback @value) { }
	public static void remove_TileStage(global::Terraria.ModLoader.OldLiquidTileStages.Callback @value) { }
}
public unsafe class WaterStylesLoader {
	public new static global::Terraria.ModLoader.ModWaterStyle Get(global::System.Int32 type) { return default!; }
}
public unsafe class WaterFallStylesLoader {
	public new static global::Terraria.ModLoader.ModWaterfallStyle Get(global::System.Int32 type) { return default!; }
}
public sealed unsafe class ReinitializeDuringResizeArraysAttribute {
	public ReinitializeDuringResizeArraysAttribute() { }
}
public unsafe class EquipLoader {
	public static global::System.Int32 AddEquipTexture(global::Terraria.ModLoader.Mod mod, global::System.String texture, global::Terraria.ModLoader.EquipType type, global::Terraria.ModLoader.ModItem item, global::System.String name, global::Terraria.ModLoader.EquipTexture equipTexture) { return default!; }
	public static global::Terraria.ModLoader.EquipTexture GetEquipTexture(global::Terraria.ModLoader.EquipType type, global::System.Int32 slot) { return default!; }
	public static global::System.Int32 GetEquipSlot(global::Terraria.ModLoader.Mod mod, global::System.String name, global::Terraria.ModLoader.EquipType type) { return default!; }
}
public enum EquipType : global::System.Int32 {
	Head = 0,
	Body = 1,
	Legs = 2,
	HandsOn = 3,
	HandsOff = 4,
	Back = 5,
	Front = 6,
	Shoes = 7,
	Waist = 8,
	Wings = 9,
	Shield = 10,
	Neck = 11,
	Face = 12,
	Balloon = 13,
	Beard = 14,
}
public unsafe struct NPCSpawnInfo {
	public global::System.Boolean PlayerSafe;
	public global::Terraria.NPC.Spawner Spawner;
	public global::System.Int32 SpawnTileX;
	public global::System.Int32 SpawnTileY;
	public global::System.Int32 SpawnTileType;
	public global::System.Int32 SpawnWallType;
	public global::System.Int32 GroundTileY;
	public global::System.Boolean SafeRangeX;
	public global::Terraria.Player Player;
	public global::System.Int32 PlayerFloorX;
	public global::System.Int32 PlayerFloorY;
	public global::System.Boolean Sky;
	public global::System.Boolean Invasion;
	public global::System.Boolean Water;
	public global::System.Boolean Granite;
	public global::System.Boolean Marble;
	public global::System.Boolean SpiderCave;
	public global::System.Boolean Lihzahrd;
	public global::System.Boolean DesertCave;
	public global::System.Boolean PlayerInTown;
}
public abstract unsafe class ModRarity : tml::Terraria.ModLoader.ModRarity, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModRarity() : base() { }
	public new virtual global::Microsoft.Xna.Framework.Graphics.Color RarityColor { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class DrawableTooltipLine : global::Terraria.ModLoader.TooltipLine {
	public global::System.Int32 X;
	public global::System.Int32 Y;
	public global::Microsoft.Xna.Framework.Graphics.Color Color;
	public global::System.Single Rotation;
	public global::Microsoft.Xna.Framework.Vector2 Origin;
	public global::Microsoft.Xna.Framework.Vector2 BaseScale;
	public global::System.Single MaxWidth;
	public global::System.Single Spread;
	public DrawableTooltipLine(global::Terraria.ModLoader.TooltipLine parent, global::System.Int32 index, global::System.Int32 x, global::System.Int32 y, global::Microsoft.Xna.Framework.Graphics.Color color) : base((global::Terraria.ModLoader.Mod)default!, (global::System.String)default!, (global::System.String)default!) { }
	public global::ReLogic.Graphics.DynamicSpriteFont get_DynamicFont() { return default!; }
}
public unsafe struct AddableFloat {
	private readonly tml::Terraria.ModLoader.AddableFloat __v;
	internal tml::Terraria.ModLoader.AddableFloat __Tml => __v;
	public AddableFloat(tml::Terraria.ModLoader.AddableFloat v) { this.__v = v; }
	public global::System.Single get_Value() { return default!; }
	public static global::Terraria.ModLoader.AddableFloat op_Addition(global::Terraria.ModLoader.AddableFloat f1, global::Terraria.ModLoader.AddableFloat f2) { return default!; }
	public static global::Terraria.ModLoader.AddableFloat op_Addition(global::Terraria.ModLoader.AddableFloat f1, global::System.Single f2) { return default!; }
}
public abstract unsafe class ModBuff : tml::Terraria.ModLoader.ModBuff, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBuff() : base() { }
	public virtual global::System.Boolean ReApply(global::Terraria.Player player, global::System.Int32 time, global::System.Int32 buffIndex) { return default!; }
	public virtual global::System.Boolean ReApply(global::Terraria.NPC npc, global::System.Int32 time, global::System.Int32 buffIndex) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Int32 buffIndex, ref global::Terraria.DataStructures.BuffDrawParams drawParams) { return default!; }
	public virtual void PostDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Int32 buffIndex, global::Terraria.DataStructures.BuffDrawParams drawParams) { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	public new virtual global::Terraria.Localization.LocalizedText Description { get { return default!; } }
	public virtual void Update(global::Terraria.Player player, ref global::System.Int32 buffIndex) { }
	public virtual void Update(global::Terraria.NPC npc, ref global::System.Int32 buffIndex) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class ExtraJumpLoader {
	public static global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.ExtraJump> get_OrderedJumps() { return default!; }
}
public abstract unsafe class ExtraJump : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public static readonly global::Terraria.ModLoader.ExtraJump.Position BeforeBottleJumps;
	public abstract unsafe class Position : tml::Terraria.ModLoader.ExtraJump.Position {
		public Position() : base() { }
	}
	public sealed unsafe class Before : global::Terraria.ModLoader.ExtraJump.Position {
		public Before(global::Terraria.ModLoader.ExtraJump.Position parent) : base() { }
		public Before(global::Terraria.ModLoader.ExtraJump parent) : base() { }
	}
	public ExtraJump() : base() { }
	public static global::Terraria.ModLoader.ExtraJump get_SandstormInABottle() { return default!; }
	public static global::Terraria.ModLoader.ExtraJump get_CloudInABottle() { return default!; }
	public static global::Terraria.ModLoader.ExtraJump get_BlizzardInABottle() { return default!; }
	protected override void Register() { }
	public virtual global::System.String ToString() { return default!; }
	public abstract global::Terraria.ModLoader.ExtraJump.Position GetDefaultPosition();
	public virtual global::System.Collections.Generic.IEnumerable<global::Terraria.ModLoader.ExtraJump.Position> GetModdedConstraints() { return default!; }
	public virtual void ShowVisuals(global::Terraria.Player player) { }
	public virtual global::System.Boolean CanShowVisuals(global::Terraria.Player player) { return default!; }
	public virtual global::System.Single GetDurationMultiplier(global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanStart(global::Terraria.Player player) { return default!; }
	public virtual void OnStarted(global::Terraria.Player player, ref global::System.Boolean playSound) { }
	public virtual void OnEnded(global::Terraria.Player player) { }
	public virtual void UpdateHorizontalSpeeds(global::Terraria.Player player) { }
	public virtual void OnRefreshed(global::Terraria.Player player) { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe struct MultipliableFloat {
	private readonly tml::Terraria.ModLoader.MultipliableFloat __v;
	internal tml::Terraria.ModLoader.MultipliableFloat __Tml => __v;
	public MultipliableFloat(tml::Terraria.ModLoader.MultipliableFloat v) { this.__v = v; }
	public global::System.Single get_Value() { return default!; }
	public static global::Terraria.ModLoader.MultipliableFloat op_Multiply(global::Terraria.ModLoader.MultipliableFloat f1, global::Terraria.ModLoader.MultipliableFloat f2) { return default!; }
	public static global::Terraria.ModLoader.MultipliableFloat op_Multiply(global::Terraria.ModLoader.MultipliableFloat f1, global::System.Single f2) { return default!; }
}
public unsafe class PlayerLoader {
	public static void OnHitNPC(global::Terraria.Player player, global::Terraria.NPC target, in global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public static void ArmorSetBonusActivated(global::Terraria.Player player) { }
	public static void ArmorSetBonusHeld(global::Terraria.Player player, global::System.Int32 holdTime) { }
	public static void ModifyShootStats(global::Terraria.Player player, global::Terraria.Item item, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
}
public unsafe class ProjectileLoader {
	public static global::Terraria.ModLoader.ModProjectile GetProjectile(global::System.Int32 type) { return default!; }
	public static global::System.Nullable<global::System.Boolean> CanHitNPC(global::Terraria.Projectile projectile, global::Terraria.NPC target) { return default!; }
}
public enum PrefixCategory : global::System.Int32 {
	AnyWeapon = 0,
	Melee = 1,
	Ranged = 2,
	Magic = 3,
	Summon = 4,
	Accessory = 5,
	Custom = 6,
}
public unsafe class SummonMeleeSpeedDamageClass : tml::Terraria.ModLoader.SummonMeleeSpeedDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public SummonMeleeSpeedDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class MagicSummonHybridDamageClass : tml::Terraria.ModLoader.MagicSummonHybridDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public MagicSummonHybridDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class BuffLoader {
	public static global::System.Int32 get_BuffCount() { return default!; }
	public static global::Terraria.ModLoader.ModBuff GetBuff(global::System.Int32 type) { return default!; }
}
public sealed unsafe class AutoloadBossHead : tml::Terraria.ModLoader.AutoloadBossHead {
	public AutoloadBossHead() : base() { }
}
public sealed unsafe class AutoloadHead : tml::Terraria.ModLoader.AutoloadHead {
	public AutoloadHead() : base() { }
}
public abstract unsafe class AbstractNPCShop : tml::Terraria.ModLoader.NPCShop {
	internal static tml::Terraria.Condition[] __Conds(global::Terraria.Condition[] conditions) {
		if (conditions == null) return null;
		var r = new tml::Terraria.Condition[conditions.Length];
		for (int i = 0; i < conditions.Length; i++) r[i] = conditions[i]?.__Tml;
		return r;
	}
	public unsafe class Entry : tml::Terraria.ModLoader.AbstractNPCShop.Entry {
		public Entry(global::Terraria.Item item, global::Terraria.Condition[] conditions) : base(item.__Tml, __Conds(conditions)) { }
		public Entry(global::System.Int32 type, global::Terraria.Condition[] conditions) : base(new tml::Terraria.Item(type), __Conds(conditions)) { }
	}
	public AbstractNPCShop(global::System.Int32 npcType, global::System.String name) : base(npcType, name ?? "Shop") { }
	public new void Register() { ((tml::Terraria.ModLoader.NPCShop)this).Register(); }
}
public unsafe struct NPCHappiness {
	private readonly tml::Terraria.ModLoader.NPCHappiness __v;
	internal tml::Terraria.ModLoader.NPCHappiness __Tml => __v;
	public NPCHappiness(tml::Terraria.ModLoader.NPCHappiness v) { this.__v = v; }
	public readonly global::System.Int32 NpcType;
	public global::Terraria.ModLoader.NPCHappiness SetNPCAffection(global::System.Int32 npcId, global::Terraria.GameContent.Personalities.AffectionLevel affectionLevel) { return default!; }
	public global::Terraria.ModLoader.NPCHappiness SetBiomeAffection<M0>(global::Terraria.GameContent.Personalities.AffectionLevel affectionLevel) { return default!; }
}
public abstract unsafe class GlobalInfoDisplay : tml::Terraria.ModLoader.GlobalInfoDisplay, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalInfoDisplay() : base() { }
	public virtual global::System.Nullable<global::System.Boolean> Active(global::Terraria.ModLoader.InfoDisplay currentDisplay) { return default!; }
	public virtual void ModifyDisplayParameters(global::Terraria.ModLoader.InfoDisplay currentDisplay, ref global::System.String displayValue, ref global::System.String displayName, ref global::Microsoft.Xna.Framework.Graphics.Color displayColor, ref global::Microsoft.Xna.Framework.Graphics.Color displayShadowColor) { }
	public virtual global::System.Nullable<global::System.ValueTuple<global::System.String, global::System.Action>> GetNativeIconAction(global::Terraria.ModLoader.InfoDisplay currentDisplay) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class InfoDisplay : tml::Terraria.ModLoader.InfoDisplay, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public InfoDisplay() : base() { }
	public new static global::Terraria.ModLoader.InfoDisplay get_FishFinder() { return default!; }
	public new static global::Terraria.ModLoader.InfoDisplay get_LifeformAnalyzer() { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	public new virtual void SetupContent() { }
	protected new virtual void Register() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModMenu : tml::Terraria.ModLoader.ModMenu, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModMenu() : base() { }
	public new virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> Logo { get { return default!; } }
	public new virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> SunTexture { get { return default!; } }
	public new virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> MoonTexture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.ModSurfaceBackgroundStyle MenuBackgroundStyle { get { return default!; } }
	public virtual global::System.Boolean PreDrawLogo(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, ref global::Microsoft.Xna.Framework.Vector2 logoDrawCenter, ref global::System.Single logoRotation, ref global::System.Single logoScale, ref global::Microsoft.Xna.Framework.Graphics.Color drawColor) { return default!; }
	public virtual void PostDrawLogo(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 logoDrawCenter, global::System.Single logoRotation, global::System.Single logoScale, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModSurfaceBackgroundStyle : tml::Terraria.ModLoader.ModSurfaceBackgroundStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModSurfaceBackgroundStyle() : base() { }
	public override void ModifyFarFades(global::System.Single[] fades, global::System.Single transitionSpeed) { }
	public virtual global::System.Boolean PreDrawCloseBackground(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch) { return default!; }
	public new virtual void SetupContent() { }
	public new virtual global::System.String Texture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModBackgroundStyle : tml::Terraria.ModLoader.ModBackgroundStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModBackgroundStyle() : base() { }
	public new virtual global::System.String Texture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	protected override void Register() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class BackgroundTextureLoader {
	public static global::System.Int32 GetBackgroundSlot(global::System.String texture) { return tml::Terraria.ModLoader.BackgroundTextureLoader.GetBackgroundSlot(texture); }
}
public unsafe struct ItemLoot : global::Terraria.ModLoader.ILoot, global::BunnyLoader.Compatibility.ModLoader.ILoot {
	private readonly tml::Terraria.ModLoader.ItemLoot __v;
	internal tml::Terraria.ModLoader.ItemLoot __Tml => __v;
	public ItemLoot(tml::Terraria.ModLoader.ItemLoot v) { this.__v = v; }
	public ItemLoot(global::System.Int32 itemType, global::Terraria.GameContent.ItemDropRules.ItemDropDatabase itemDropDatabase) { }
	public global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> Get(global::System.Boolean includeGlobalDrops) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::BunnyLoader.Interop.DropRules.IItemDropRule entry) { return default!; }
	public global::Terraria.GameContent.ItemDropRules.IItemDropRule Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public unsafe class MeleeNoSpeedDamageClass : tml::Terraria.ModLoader.MeleeNoSpeedDamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public MeleeNoSpeedDamageClass() : base() { }
	public new virtual global::Terraria.Localization.LocalizedText DisplayName { get { return default!; } }
	protected new virtual global::System.Int32 LangKey { get { return default!; } }
	public new virtual global::Terraria.ModLoader.StatInheritanceData GetModifierInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetEffectInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual global::System.Boolean GetPrefixInheritance(global::Terraria.ModLoader.DamageClass damageClass) { return default!; }
	public new virtual void SetDefaultStats(global::Terraria.Player player) { }
	public new virtual global::System.Boolean ShowStatTooltipLine(global::Terraria.Player player, global::System.String lineName) { return default!; }
	protected new virtual void Register() { }
	public new virtual void SetupContent() { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class EquipTexture : tml::Terraria.ModLoader.EquipTexture {
	public EquipTexture() : base() { }
	public new global::Terraria.ModLoader.ModItem Item { get { return default!; } set { } }
	public virtual void FrameEffects(global::Terraria.Player player, global::Terraria.ModLoader.EquipType type) { }
	public virtual void PreUpdateVanitySet(global::Terraria.Player player) { }
	public virtual void UpdateVanitySet(global::Terraria.Player player) { }
	public virtual void ArmorSetShadows(global::Terraria.Player player) { }
	public virtual void VerticalWingSpeeds(global::Terraria.Player player, ref global::System.Single ascentWhenFalling, ref global::System.Single ascentWhenRising, ref global::System.Single maxCanAscendMultiplier, ref global::System.Single maxAscentMultiplier, ref global::System.Single constantAscend) { }
	public virtual void HorizontalWingSpeeds(global::Terraria.Player player, ref global::System.Single speed, ref global::System.Single acceleration) { }
	public virtual global::System.Boolean WingUpdate(global::Terraria.Player player, global::System.Boolean inUse) { return default!; }
	public virtual void DrawArmorColor(global::Terraria.Player player, global::System.Single shadow, ref global::Microsoft.Xna.Framework.Graphics.Color color, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color glowColor) { }
	public virtual void ArmorArmGlowMask(global::Terraria.Player player, global::System.Single shadow, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public virtual global::System.Boolean ModifyDraw(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::Terraria.DataStructures.DrawData drawData, global::System.String methodName) { return default!; }
}
public unsafe class AutoloadEquip : tml::Terraria.ModLoader.AutoloadEquip {
	public AutoloadEquip(global::Terraria.ModLoader.EquipType[] equipTypes) : base(equipTypes == null ? null : global::System.Array.ConvertAll(equipTypes, e => (tml::Terraria.ModLoader.EquipType)(int)e)) { }
}
public unsafe class CloneByReference : tml::Terraria.ModLoader.CloneByReference {
	public CloneByReference() : base() { }
}
public abstract unsafe class PlayerDrawLayer : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public abstract unsafe class Transformation {
		public Transformation() { }
	}
	public abstract unsafe class Position : tml::Terraria.ModLoader.PlayerDrawLayer.Position {
		public Position() : base() { }
	}
	public unsafe class BeforeParent : tml::Terraria.ModLoader.PlayerDrawLayer.BeforeParent {
		public BeforeParent(global::Terraria.ModLoader.PlayerDrawLayer parent) : base((tml::Terraria.ModLoader.PlayerDrawLayer)default!) { }
	}
	public unsafe class AfterParent : tml::Terraria.ModLoader.PlayerDrawLayer.AfterParent {
		public AfterParent(global::Terraria.ModLoader.PlayerDrawLayer parent) : base((tml::Terraria.ModLoader.PlayerDrawLayer)default!) { }
	}
	public PlayerDrawLayer() : base() { }
	protected override void Register() { }
	public virtual global::Terraria.ModLoader.PlayerDrawLayer.Transformation get_Transform() { return default!; }
	public virtual global::System.Boolean get_IsHeadLayer() { return default!; }
	public void Hide() { }
	public virtual global::System.Boolean GetDefaultVisibility(global::Terraria.DataStructures.PlayerDrawSet drawInfo) { return default!; }
	public abstract global::Terraria.ModLoader.PlayerDrawLayer.Position GetDefaultPosition();
	protected virtual void Draw(ref global::Terraria.DataStructures.PlayerDrawSet drawInfo) { }
	public virtual global::System.String ToString() { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModMount : tml::Terraria.ModLoader.ModMount, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModMount() : base() { }
	public virtual void JumpHeight(global::Terraria.Player player, ref global::System.Int32 jumpHeight, global::System.Single xVelocity) { }
	public virtual void JumpSpeed(global::Terraria.Player player, ref global::System.Single jumpSpeed, global::System.Single xVelocity) { }
	public virtual void AimAbility(global::Terraria.Player player, global::Microsoft.Xna.Framework.Vector2 mousePosition) { }
	protected virtual global::System.String GetExtraTexture(global::Terraria.ModLoader.MountTextureType textureType) { return default!; }
	public new ref global::Terraria.Mount.MountData MountData { get { return ref __p188465073; } }
	public virtual void SetMount(global::Terraria.Player player, ref global::System.Boolean skipDust) { }
	public virtual void Dismount(global::Terraria.Player player, ref global::System.Boolean skipDust) { }
	public virtual void UpdateEffects(global::Terraria.Player player) { }
	public virtual global::System.Boolean UpdateFrame(global::Terraria.Player mountedPlayer, global::System.Int32 state, global::Microsoft.Xna.Framework.Vector2 velocity) { return default!; }
	public virtual global::System.Boolean Draw(global::System.Collections.Generic.List<global::Terraria.DataStructures.DrawData> playerDrawData, global::System.Int32 drawType, global::Terraria.Player drawPlayer, ref global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Graphics.Texture2D glowTexture, ref global::Microsoft.Xna.Framework.Vector2 drawPosition, ref global::Microsoft.Xna.Framework.Rectangle frame, ref global::Microsoft.Xna.Framework.Graphics.Color drawColor, ref global::Microsoft.Xna.Framework.Graphics.Color glowColor, ref global::System.Single rotation, ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects spriteEffects, ref global::Microsoft.Xna.Framework.Vector2 drawOrigin, ref global::System.Single drawScale, global::System.Single shadow) { return default!; }
	public virtual void UseAbility(global::Terraria.Player player, global::Microsoft.Xna.Framework.Vector2 mousePosition, global::System.Boolean toggleOn) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	private static global::Terraria.Mount.MountData __p188465073;
}
public sealed unsafe class NativeWingFlightRules {
	public NativeWingFlightRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeJumpHeightRules {
	public NativeJumpHeightRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeRunSurface {
	public NativeRunSurface() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeAccelerationRules {
	public NativeAccelerationRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeLifeRegenRules {
	public NativeLifeRegenRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeManaDelay {
	public NativeManaDelay() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeManaRegeneration {
	public NativeManaRegeneration(global::System.Int32 nebulaCounterThreshold, global::System.Single minimumManaFraction) { }
	public void Dispose() { }
}
public sealed unsafe class NativeExpertNpcRules {
	public NativeExpertNpcRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeFlowerPowRules {
	public NativeFlowerPowRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeTerrarianYoyoRules {
	public NativeTerrarianYoyoRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeBuffRules {
	public NativeBuffRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeStardustGuardianRules {
	public NativeStardustGuardianRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeShieldDRRules {
	public NativeShieldDRRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeIceSpikeStatusRules {
	public NativeIceSpikeStatusRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativePygmyDistanceStage {
	public NativePygmyDistanceStage(delegate* unmanaged<global::System.Int32, global::System.IntPtr, global::System.IntPtr, global::System.IntPtr, global::System.Single, global::System.Single> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeWhipCritStage {
	public NativeWhipCritStage() { }
	public void Dispose() { }
}
public sealed unsafe class NativeShieldCollisionRules {
	public NativeShieldCollisionRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeDashRules {
	public NativeDashRules(delegate* unmanaged<global::System.IntPtr, global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeTownSpawnTimeStage {
	public NativeTownSpawnTimeStage(delegate* unmanaged<global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeChaliceHealStage {
	public NativeChaliceHealStage(delegate* unmanaged<global::System.IntPtr, void> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeFireflyStatueStage {
	public NativeFireflyStatueStage(delegate* unmanaged<global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeTaxCollectionStage {
	public NativeTaxCollectionStage(delegate* unmanaged<global::System.Int32, global::System.Int32, global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeVisibleScopeStage {
	public NativeVisibleScopeStage() { }
	public void Dispose() { }
}
public sealed unsafe class NativeTruffleBobberRules {
	public NativeTruffleBobberRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeWorldEventRules {
	public NativeWorldEventRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeNpcStrikePolicies {
	public NativeNpcStrikePolicies(delegate* unmanaged<global::System.Int32, global::System.IntPtr, global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeMeteoriteExplosionRules {
	public NativeMeteoriteExplosionRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeWetMountRules {
	public NativeWetMountRules() { }
	public static global::System.Int32 RetryPendingRecovery() { return default!; }
	public void Dispose() { }
}
public sealed unsafe class NativeMagmaVisualRules {
	public NativeMagmaVisualRules(delegate* unmanaged<global::System.IntPtr, global::System.Int32> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeAltarRadarRules {
	public NativeAltarRadarRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeLivingTreeStage {
	public NativeLivingTreeStage() { }
	public void Dispose() { }
}
public sealed unsafe class NativeCalamityWorldGenRules {
	public NativeCalamityWorldGenRules() { }
	public void Dispose() { }
}
public sealed unsafe class NativeDefaultWorldSizeStage {
	public NativeDefaultWorldSizeStage() { }
	public void Dispose() { }
}
public sealed unsafe class NativeSmallWorldWarningStage {
	public NativeSmallWorldWarningStage(delegate* unmanaged<global::System.IntPtr> callback) { }
	public void Dispose() { }
}
public sealed unsafe class NativeSkyChestRules {
	public NativeSkyChestRules(delegate* unmanaged<global::System.Int32, global::System.Int32> callback) { }
	public void Dispose() { }
}
public unsafe class PlayerBaseJumpStage {
	public unsafe delegate global::System.Single Callback(global::Terraria.Player player, global::System.Single @value);
	public static void add_Modify(global::Terraria.ModLoader.PlayerBaseJumpStage.Callback @value) { }
	public static void remove_Modify(global::Terraria.ModLoader.PlayerBaseJumpStage.Callback @value) { }
}
public enum ProjectileResistanceStage : global::System.Int32 {
	EaterOfWorldsDivisor = 0,
	LunaticCultistMultiplier = 1,
}
public unsafe class VanillaRuleStages {
	public static void add_AllowDeathProgression(global::System.Func<global::Terraria.NPC, global::System.Boolean> @value) { }
	public static void remove_AllowDeathProgression(global::System.Func<global::Terraria.NPC, global::System.Boolean> @value) { }
	public static void add_ModifyDungeonHallStartX(global::System.Func<global::System.Int32, global::System.Int32> @value) { }
	public static void remove_ModifyDungeonHallStartX(global::System.Func<global::System.Int32, global::System.Int32> @value) { }
	public static void add_ModifyPlayerDodge(global::System.Func<global::Terraria.Player, global::Terraria.ModLoader.PlayerDodgePolicy> @value) { }
	public static void remove_ModifyPlayerDodge(global::System.Func<global::Terraria.Player, global::Terraria.ModLoader.PlayerDodgePolicy> @value) { }
	public static void add_ModifyProjectileResistance(global::System.Func<global::Terraria.ModLoader.ProjectileResistanceStage, global::System.Single, global::System.Single> @value) { }
	public static void remove_ModifyProjectileResistance(global::System.Func<global::Terraria.ModLoader.ProjectileResistanceStage, global::System.Single, global::System.Single> @value) { }
}
public enum PlayerDodgePolicy : global::System.Int32 {
	Vanilla = 0,
	SkipBlackBeltAndBrain = 1,
	SkipAll = 2,
}
public unsafe class HealingSourceContext {
	public static global::System.Boolean EnsureInstalled() { return default!; }
	public static global::System.Boolean WithOriginalItem(global::Terraria.Player player, global::System.Action<global::Terraria.Player, global::Terraria.Item> callback) { return default!; }
}
public unsafe class CombinedHooks {
	public static void OnConsumeMana(global::Terraria.Player player, global::Terraria.Item item, global::System.Int32 manaConsumed) { }
}
public unsafe class PlantLoader {
	public static M0 Get<M0>(global::System.Int32 plantTileID, global::System.Int32 growsOnTileID) where M0 : global::Terraria.ModLoader.IPlant { return default!; }
}
public unsafe class TileInlineStages {
	public unsafe delegate global::System.Boolean VisibilityHandler(global::Terraria.GameContent.Drawing.TileDrawing self, global::System.Int32 type, global::System.Int32 x, global::System.Int32 y, global::System.Boolean original);
	public unsafe delegate void BasicHandler(global::Terraria.GameContent.Drawing.TileDrawing self, global::Microsoft.Xna.Framework.Vector2 screen, global::Microsoft.Xna.Framework.Vector2 offset, global::System.Int32 x, global::System.Int32 y, global::BunnyLoader.Compatibility.Drawing.TileDrawInfo data, global::Microsoft.Xna.Framework.Rectangle normalRect, global::Microsoft.Xna.Framework.Vector2 normalPosition);
	public unsafe delegate void TileHandler(global::Terraria.GameContent.Drawing.TileDrawing self, global::BunnyLoader.Compatibility.Drawing.TileDrawInfo data, global::System.Boolean solid, global::System.Int32 water, global::Microsoft.Xna.Framework.Vector2 screen, global::Microsoft.Xna.Framework.Vector2 offset, global::System.Int32 x, global::System.Int32 y);
	public static void add_Visibility(global::Terraria.ModLoader.TileInlineStages.VisibilityHandler @value) { }
	public static void remove_Visibility(global::Terraria.ModLoader.TileInlineStages.VisibilityHandler @value) { }
	public static void add_AfterBasic(global::Terraria.ModLoader.TileInlineStages.BasicHandler @value) { }
	public static void remove_AfterBasic(global::Terraria.ModLoader.TileInlineStages.BasicHandler @value) { }
	public static void add_AfterTile(global::Terraria.ModLoader.TileInlineStages.TileHandler @value) { }
	public static void remove_AfterTile(global::Terraria.ModLoader.TileInlineStages.TileHandler @value) { }
}
public sealed unsafe class NativeTreeGlowStage {
	public NativeTreeGlowStage(delegate* unmanaged<global::System.Int32, global::System.Int32, global::System.Int32, global::System.Int32, global::System.IntPtr, void> callback) { }
	public void Dispose() { }
	public static global::Terraria.ModLoader.ModTree TreeForNativeStyle(global::System.Int32 style) { return default!; }
}
public sealed unsafe class NativeAdditiveDrawStage {
	public NativeAdditiveDrawStage(delegate* unmanaged<void> callback) { }
	public void Dispose() { }
}
public abstract unsafe class ModDust : tml::Terraria.ModLoader.ModDust, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModDust() : base() { }
	public virtual void OnSpawn(global::Terraria.Dust dust) { }
	public virtual global::System.Boolean Update(global::Terraria.Dust dust) { return default!; }
	public virtual global::System.Boolean MidUpdate(global::Terraria.Dust dust) { return default!; }
	public virtual global::System.Boolean PreDraw(global::Terraria.Dust dust) { return default!; }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Terraria.Dust dust, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class LocalizationPath {
	public static global::System.Boolean TryGetCultureAndPrefixFromPath(global::System.String path, out global::Terraria.Localization.GameCulture culture, out global::System.String prefix) { culture = default!; prefix = default!; return default!; }
}
public unsafe class SystemLoader {
	public static void ModifyTimeRate(ref global::System.Double time, ref global::System.Double tiles, ref global::System.Double events) { }
}
public unsafe class PlayerDrawLayerLoader {
	public static global::System.Collections.Generic.IReadOnlyList<global::Terraria.ModLoader.PlayerDrawLayer> get_Layers() { return default!; }
}
public abstract unsafe class GlobalBuff : tml::Terraria.ModLoader.GlobalBuff, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalBuff() : base() { }
	public virtual void Update(global::System.Int32 type, global::Terraria.Player player, ref global::System.Int32 buffIndex) { }
	public virtual void Update(global::System.Int32 type, global::Terraria.NPC npc, ref global::System.Int32 buffIndex) { }
	public virtual global::System.Boolean ReApply(global::System.Int32 type, global::Terraria.Player player, global::System.Int32 time, global::System.Int32 buffIndex) { return default!; }
	public virtual global::System.Boolean ReApply(global::System.Int32 type, global::Terraria.NPC npc, global::System.Int32 time, global::System.Int32 buffIndex) { return default!; }
	public virtual void CustomBuffTipSize(global::System.String buffTip, global::System.Collections.Generic.List<global::Microsoft.Xna.Framework.Vector2> sizes) { }
	public virtual void DrawCustomBuffTip(global::System.String buffTip, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Int32 originX, global::System.Int32 originY) { }
	public virtual global::System.Boolean PreDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Int32 type, global::System.Int32 buffIndex, ref global::Terraria.DataStructures.BuffDrawParams drawParams) { return default!; }
	public virtual void PostDraw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Int32 type, global::System.Int32 buffIndex, global::Terraria.DataStructures.BuffDrawParams drawParams) { }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModUndergroundBackgroundStyle : tml::Terraria.ModLoader.ModUndergroundBackgroundStyle, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public ModUndergroundBackgroundStyle() : base() { }
	public override void FillTextureArray(global::System.Int32[] textureSlots) { }
	public new virtual void SetupContent() { }
	public new virtual global::System.String Texture { get { return default!; } }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class SceneEffectLoader {
	public static global::System.Int32 get_Count() { return default!; }
}
public sealed unsafe class NPCSpawnPool {
}
public abstract unsafe class GlobalItem : tml::Terraria.ModLoader.GlobalItem, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalItem() : base() { }
	public virtual void SetDefaults(global::Terraria.Item entity) { }
	public virtual global::System.Boolean CanStack(global::Terraria.Item destination, global::Terraria.Item source) { return default!; }
	public virtual global::System.Boolean CanStackInWorld(global::Terraria.WorldItem destination, global::Terraria.WorldItem source) { return default!; }
	public virtual void OnStack(global::Terraria.Item destination, global::Terraria.Item source, global::System.Int32 numToTransfer) { }
	public virtual void SplitStack(global::Terraria.Item destination, global::Terraria.Item source, global::System.Int32 numToTransfer) { }
	public virtual void OnConsumeItem(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual void OnCreated(global::Terraria.Item item, global::Terraria.DataStructures.ItemCreationContext context) { }
	public virtual void OnSpawn(global::Terraria.Item item, global::BunnyLoader.Compatibility.DataStructures.IEntitySource source) { }
	public virtual void OnSpawn(global::Terraria.Item item, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean CanUseItem(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyWeaponDamage(global::Terraria.Item item, global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier damage) { }
	public virtual void ModifyWeaponCrit(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Single crit) { }
	public virtual void ModifyWeaponKnockback(global::Terraria.Item item, global::Terraria.Player player, ref global::Terraria.ModLoader.StatModifier knockback) { }
	public virtual void ModifyItemScale(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Single scale) { }
	public virtual void UseItemHitbox(global::Terraria.Item item, global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Rectangle hitbox, ref global::System.Boolean noHitbox) { }
	public virtual void MeleeEffects(global::Terraria.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle hitbox) { }
	public virtual void PreReforge(global::Terraria.Item item) { }
	public virtual void PostReforge(global::Terraria.Item item) { }
	public virtual global::System.Boolean CanResearch(global::Terraria.Item item) { return default!; }
	public virtual void OnResearched(global::Terraria.Item item, global::System.Boolean fullyResearched) { }
	public virtual void UseItemFrame(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual void HoldItemFrame(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual global::System.Boolean AltFunctionUse(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseTimeMultiplier(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseAnimationMultiplier(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Single UseSpeedMultiplier(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanAutoReuseItem(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanConsumeBait(global::Terraria.Item bait, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanConsumeAmmo(global::Terraria.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean NeedsAmmo(global::Terraria.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanChooseAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanBeChosenAsAmmo(global::Terraria.Item ammo, global::Terraria.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void PickAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo, global::Terraria.Player player, ref global::System.Int32 type, ref global::System.Single speed, ref global::Terraria.ModLoader.StatModifier damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean CanConsumeAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanBeConsumedAsAmmo(global::Terraria.Item ammo, global::Terraria.Item weapon, global::Terraria.Player player) { return default!; }
	public virtual void OnConsumeAmmo(global::Terraria.Item weapon, global::Terraria.Item ammo, global::Terraria.Player player) { }
	public virtual void OnConsumedAsAmmo(global::Terraria.Item ammo, global::Terraria.Item weapon, global::Terraria.Player player) { }
	public virtual void ModifyManaCost(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Single reduce, ref global::System.Single mult) { }
	public virtual void OnMissingMana(global::Terraria.Item item, global::Terraria.Player player, global::System.Int32 neededMana) { }
	public virtual void OnConsumeMana(global::Terraria.Item item, global::Terraria.Player player, global::System.Int32 manaConsumed) { }
	public virtual global::System.Boolean CanShoot(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyShootStats(global::Terraria.Item item, global::Terraria.Player player, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Vector2 velocity, ref global::System.Int32 type, ref global::System.Int32 damage, ref global::System.Single knockback) { }
	public virtual global::System.Boolean Shoot(global::Terraria.Item item, global::Terraria.Player player, global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> UseItem(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void UseAnimation(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> AltFunctionIcon(global::Terraria.Item item, global::Terraria.Player player, global::System.Boolean alternative) { return default!; }
	public virtual void HoldItem(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual void UseStyle(global::Terraria.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public virtual void HoldStyle(global::Terraria.Item item, global::Terraria.Player player, global::Microsoft.Xna.Framework.Rectangle heldItemFrame) { }
	public new virtual global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> HoldoutOffset(global::System.Int32 type) { return default!; }
	public virtual void UpdateInventory(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual void UpdateEquip(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual void UpdateAccessory(global::Terraria.Item item, global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateVanity(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual global::System.String IsArmorSet(global::Terraria.Item head, global::Terraria.Item body, global::Terraria.Item legs) { return default!; }
	public virtual void UpdateArmorSet(global::Terraria.Player player, global::System.String @set) { }
	public virtual void PreUpdateVanitySet(global::Terraria.Player player, global::System.String @set) { }
	public virtual void UpdateVanitySet(global::Terraria.Player player, global::System.String @set) { }
	public virtual void ArmorSetShadows(global::Terraria.Player player, global::System.String @set) { }
	public virtual void VerticalWingSpeeds(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Single ascentWhenFalling, ref global::System.Single ascentWhenRising, ref global::System.Single maxCanAscendMultiplier, ref global::System.Single maxAscentMultiplier, ref global::System.Single constantAscend) { }
	public virtual void HorizontalWingSpeeds(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Single speed, ref global::System.Single acceleration) { }
	public virtual global::System.Boolean WingUpdate(global::System.Int32 wings, global::Terraria.Player player, global::System.Boolean inUse) { return default!; }
	public virtual global::System.Boolean CanAccessoryBeEquippedWith(global::Terraria.Item equippedItem, global::Terraria.Item incomingItem, global::Terraria.Player player) { return default!; }
	public virtual void GetHealLife(global::Terraria.Item item, global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void GetHealMana(global::Terraria.Item item, global::Terraria.Player player, global::System.Boolean quickHeal, ref global::System.Int32 healValue) { }
	public virtual void ModifyPotionDelay(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Int32 baseDelay) { }
	public virtual global::System.Boolean ApplyPotionDelay(global::Terraria.Item item, global::Terraria.Player player, global::System.Int32 potionDelay) { return default!; }
	public virtual void GrabRange(global::Terraria.Item item, global::Terraria.Player player, ref global::System.Int32 grabRange) { }
	public virtual global::System.Boolean GrabStyle(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanPickup(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean OnPickup(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean ItemSpace(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void NetSend(global::Terraria.Item item, global::System.IO.BinaryWriter writer) { }
	public virtual void NetReceive(global::Terraria.Item item, global::System.IO.BinaryReader reader) { }
	public virtual void SaveData(global::Terraria.Item item, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void LoadData(global::Terraria.Item item, global::Terraria.ModLoader.IO.TagCompound tag) { }
	public virtual void Update(global::Terraria.Item item, ref global::System.Single gravity, ref global::System.Single maxFallSpeed) { }
	public virtual void PostUpdate(global::Terraria.Item item) { }
	public virtual global::System.Boolean CanStackInWorld(global::Terraria.Item destination, global::Terraria.Item source) { return default!; }
	public virtual void ModifyItemLoot(global::Terraria.Item item, global::Terraria.ModLoader.ItemLoot itemLoot) { }
	public virtual global::System.Boolean AllowPrefix(global::Terraria.Item item, global::System.Int32 pre) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::Terraria.Item item, global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Int32 ChoosePrefix(global::Terraria.Item item, global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::Terraria.Item item, global::System.Int32 pre, global::Terraria.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> PrefixChance(global::Terraria.Item item, global::System.Int32 pre, global::BunnyLoader.Compatibility.Utilities.UnifiedRandom rand) { return default!; }
	public virtual global::System.Boolean CanRightClick(global::Terraria.Item item) { return default!; }
	public virtual void RightClick(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual global::System.Boolean ConsumeItem(global::Terraria.Item item, global::Terraria.Player player) { return default!; }
	public virtual void ModifyTooltips(global::Terraria.Item item, global::System.Collections.Generic.List<global::Terraria.ModLoader.TooltipLine> tooltips) { }
	public virtual global::System.Boolean PreDrawTooltip(global::Terraria.Item item, global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.TooltipLine> lines, ref global::System.Int32 x, ref global::System.Int32 y) { return default!; }
	public virtual void PostDrawTooltip(global::Terraria.Item item, global::System.Collections.ObjectModel.ReadOnlyCollection<global::Terraria.ModLoader.DrawableTooltipLine> lines) { }
	public virtual global::System.Boolean PreDrawTooltipLine(global::Terraria.Item item, global::Terraria.ModLoader.DrawableTooltipLine line, ref global::System.Int32 yOffset) { return default!; }
	public virtual void PostDrawTooltipLine(global::Terraria.Item item, global::Terraria.ModLoader.DrawableTooltipLine line) { }
	public virtual global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> GetAlpha(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.Color lightColor) { return default!; }
	public virtual global::System.Boolean PreDrawInWorld(global::Terraria.WorldItem item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, ref global::System.Single rotation, ref global::System.Single scale, global::System.Int32 whoAmI) { return default!; }
	public virtual void PostDrawInWorld(global::Terraria.WorldItem item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, global::System.Single rotation, global::System.Single scale, global::System.Int32 whoAmI) { }
	public virtual global::System.Boolean PreDrawInInventory(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { return default!; }
	public virtual void PostDrawInInventory(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color drawColor, global::Microsoft.Xna.Framework.Graphics.Color itemColor, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale) { }
	public virtual global::System.Boolean DrawInventorySprite(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Rectangle frame, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { return default!; }
	public virtual global::System.Boolean CanEquipAccessory(global::Terraria.Item item, global::Terraria.Player player, global::System.Int32 slot, global::System.Boolean modded) { return default!; }
	public virtual void UpdateVisibleAccessory(global::Terraria.Item item, global::Terraria.Player player, global::System.Boolean hideVisual) { }
	public virtual void UpdateItemDye(global::Terraria.Item item, global::Terraria.Player player, global::System.Int32 dye, global::System.Boolean hideVisual) { }
	public virtual void UpdateInfoAccessory(global::Terraria.Item item, global::Terraria.Player player) { }
	public virtual global::System.Nullable<global::System.Boolean> CanCatchNPC(global::Terraria.Item item, global::Terraria.NPC target, global::Terraria.Player player) { return default!; }
	public virtual void OnCatchNPC(global::Terraria.Item item, global::Terraria.NPC npc, global::Terraria.Player player, global::System.Boolean failed) { }
	public virtual void ModifyResearchSorting(global::Terraria.Item item, ref global::Terraria.ID.ContentSamples.CreativeHelper.ItemGroup itemGroup) { }
	public virtual void DrawArmorColor(global::Terraria.ModLoader.EquipType type, global::System.Int32 slot, global::Terraria.Player player, global::System.Single shadow, ref global::Microsoft.Xna.Framework.Graphics.Color color, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color glowMaskColor) { }
	public virtual void ArmorArmGlowMask(global::System.Int32 slot, global::Terraria.Player player, global::System.Single shadow, ref global::System.Int32 glowMask, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public virtual global::System.Nullable<global::System.Boolean> CanHitNPC(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual global::System.Nullable<global::System.Boolean> CanMeleeAttackCollideWithNPC(global::Terraria.Item item, global::Microsoft.Xna.Framework.Rectangle hitbox, global::Terraria.Player player, global::Terraria.NPC target) { return default!; }
	public virtual void ModifyHitNPC(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.NPC target, ref global::Terraria.NPC.HitModifiers modifiers) { }
	public virtual void OnHitNPC(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.NPC target, global::Terraria.NPC.HitInfo hit, global::System.Int32 damageDone) { }
	public virtual global::System.Boolean CanHitPvp(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.Player target) { return default!; }
	public virtual void ModifyHitPvp(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.Player target, ref global::Terraria.Player.HurtModifiers modifiers) { }
	public virtual void OnHitPvp(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.Player target, global::Terraria.Player.HurtInfo hurtInfo) { }
	public virtual void OnSpawn(global::Terraria.WorldItem item, global::Terraria.DataStructures.IEntitySource source) { }
	public virtual global::System.Boolean ReforgePrice(global::Terraria.Item item, ref global::System.Int64 reforgePrice, ref global::System.Boolean canApplyDiscount) { return default!; }
	public virtual global::System.Boolean CanReforge(global::Terraria.Item item) { return default!; }
	public virtual void ApplyPrefix(global::Terraria.Item item, global::System.Int32 pre) { }
	public new virtual global::System.Nullable<global::Microsoft.Xna.Framework.Vector2> HoldoutOrigin(global::System.Int32 type) { return default!; }
	public virtual void PreModifyItemDraw(global::Terraria.Item item, ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, ref global::Terraria.DataStructures.DrawData drawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> coloredDrawData, ref global::System.Nullable<global::Terraria.DataStructures.DrawData> glowMaskDrawData) { }
	public virtual void PostModifyItemDraw(global::Terraria.Item item, ref global::Terraria.DataStructures.PlayerDrawSet drawInfo, global::Terraria.DataStructures.DrawData drawData, global::System.Nullable<global::Terraria.DataStructures.DrawData> coloredDrawData, global::System.Nullable<global::Terraria.DataStructures.DrawData> glowmaskDrawData) { }
	public virtual global::System.Boolean Shoot(global::Terraria.Item item, global::Terraria.Player player, global::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 velocity, global::System.Int32 type, global::System.Int32 damage, global::System.Single knockback) { return default!; }
	public virtual void Update(global::Terraria.WorldItem item, ref global::System.Single gravity, ref global::System.Single maxFallSpeed) { }
	public virtual void PostUpdate(global::Terraria.WorldItem item) { }
	public virtual void GrabRange(global::Terraria.WorldItem item, global::Terraria.Player player, ref global::System.Int32 grabRange) { }
	public virtual global::System.Boolean GrabStyle(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean CanPickup(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean OnPickup(global::Terraria.WorldItem item, global::Terraria.Player player) { return default!; }
	public virtual global::System.Boolean PreDrawInWorld(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, ref global::System.Single rotation, ref global::System.Single scale, global::System.Int32 whoAmI) { return default!; }
	public virtual void PostDrawInWorld(global::Terraria.Item item, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::Microsoft.Xna.Framework.Graphics.Color lightColor, global::Microsoft.Xna.Framework.Graphics.Color alphaColor, global::System.Single rotation, global::System.Single scale, global::System.Int32 whoAmI) { }
	public new virtual global::System.Boolean AppliesToEntity(global::Terraria.Item entity, global::System.Boolean lateInstantiation) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalItem NewInstance(global::Terraria.Item target) { return default!; }
	public new virtual global::Terraria.ModLoader.GlobalItem Clone(global::Terraria.Item @from, global::Terraria.Item to) { return default!; }
	public new virtual global::Terraria.ModLoader.Mod Mod { get { return (global::Terraria.ModLoader.Mod)((tml::Terraria.ModLoader.ModType)this).Mod; } set { } }
	public new virtual global::System.String FullName { get { return default!; } }
	public new virtual global::System.Boolean IsLoadingEnabled(global::Terraria.ModLoader.Mod mod) { return true;}
	public override global::System.Boolean IsLoadingEnabled(tml::Terraria.ModLoader.Mod mod) { return IsLoadingEnabled((global::Terraria.ModLoader.Mod)mod); }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe class PrefixLoader {
	public static global::System.Int32 get_VanillaCount() { return default!; }
	public static global::Terraria.ModLoader.ModPrefix GetPrefix(global::System.Int32 type) { return default!; }
}
public abstract unsafe class GlobalType : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalType() : base() { }
	public virtual global::System.Boolean get_InstancePerEntity() { return default!; }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class ModType<T0, T1> : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> where T1 : tml::Terraria.ModLoader.ModType<T0, T1> {
	public ModType() : base() { }
	protected virtual global::System.Boolean get_CloneNewInstances() { return default!; }
	public virtual T1 Clone(T0 newEntity) { return default!; }
	public virtual T1 NewInstance(T0 entity) { return default!; }
	protected abstract T0 CreateTemplateEntity();
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public abstract unsafe class GlobalBlockType : global::Terraria.ModLoader.ModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public GlobalBlockType() : base() { }
	public virtual global::System.Boolean KillSound(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::System.Boolean fail) { return default!; }
	public virtual void NumDust(global::System.Int32 i, global::System.Int32 j, global::System.Int32 type, global::System.Boolean fail, ref global::System.Int32 num) { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe interface IEntityWithGlobals<T0> {
	public abstract global::System.Collections.Generic.IReadOnlyList<T0> get_EntityGlobals();
}
public unsafe class NPCInteractionList : tml::Terraria.ModLoader.NPCInteractionList {
	public NPCInteractionList(global::System.Int32 type) : base((global::System.Int32)type) { }
}
public unsafe struct NPCLoot : global::Terraria.ModLoader.ILoot, global::BunnyLoader.Compatibility.ModLoader.ILoot {
	private readonly tml::Terraria.ModLoader.NPCLoot __v;
	internal tml::Terraria.ModLoader.NPCLoot __Tml => __v;
	public NPCLoot(tml::Terraria.ModLoader.NPCLoot v) { this.__v = v; }
	public NPCLoot(global::System.Int32 npcNetId, global::Terraria.GameContent.ItemDropRules.ItemDropDatabase database) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public unsafe struct GlobalLoot : global::Terraria.ModLoader.ILoot, global::BunnyLoader.Compatibility.ModLoader.ILoot {
	private readonly tml::Terraria.ModLoader.GlobalLoot __v;
	internal tml::Terraria.ModLoader.GlobalLoot __Tml => __v;
	public GlobalLoot(tml::Terraria.ModLoader.GlobalLoot v) { this.__v = v; }
	public GlobalLoot(global::Terraria.GameContent.ItemDropRules.ItemDropDatabase database) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public sealed unsafe class GameTipData {
	public GameTipData(global::Terraria.Localization.LocalizedText text, global::Terraria.ModLoader.Mod mod) { }
}
public abstract unsafe class VanillaDamageClass : global::Terraria.ModLoader.DamageClass, global::Terraria.ModLoader.ILocalizedModType, global::Terraria.ModLoader.IModType, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public VanillaDamageClass() : base() { }
	global::Terraria.ModLoader.Mod global::Terraria.ModLoader.IModType.get_Mod() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_Name() { return default!; }
	global::System.String global::Terraria.ModLoader.IModType.get_FullName() { return default!; }
	global::System.String global::Terraria.ModLoader.ILocalizedModType.get_LocalizationCategory() { return default!; }
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe interface IAutoloader {
	public static abstract void Autoload(global::Terraria.ModLoader.Mod mod, global::System.Type type);
}
public unsafe interface IPlant : global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public abstract global::System.Int32 get_PlantTileId();
	public abstract global::System.Int32 get_VanillaCount();
	public abstract global::System.Int32[] get_GrowsOnTileId();
	public abstract void set_GrowsOnTileId(global::System.Int32[] @value);
	public abstract global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> GetTexture();
	public abstract void SetStaticDefaults();
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
}
public unsafe interface ITree : global::Terraria.ModLoader.IPlant, global::Terraria.ModLoader.ILoadable, global::Terraria.ModLoader.IAutoload<global::Terraria.ModLoader.ILoadable.AutoloadImpl> {
	public abstract global::Terraria.Enums.TreeTypes get_CountsAsTreeType();
	public abstract global::System.Int32 TreeLeaf();
	public abstract global::System.Boolean Shake(global::System.Int32 x, global::System.Int32 y, ref global::System.Boolean createLeaves);
	void global::Terraria.ModLoader.ILoadable.Load(global::Terraria.ModLoader.Mod mod) { }
	void global::Terraria.ModLoader.ILoadable.Unload() { }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_PlantTileId() { return default!; }
	global::System.Int32 global::Terraria.ModLoader.IPlant.get_VanillaCount() { return default!; }
	global::System.Int32[] global::Terraria.ModLoader.IPlant.get_GrowsOnTileId() { return default!; }
	void global::Terraria.ModLoader.IPlant.set_GrowsOnTileId(global::System.Int32[] @value) { }
	global::ReLogic.Content.Asset<global::Microsoft.Xna.Framework.Graphics.Texture2D> global::Terraria.ModLoader.IPlant.GetTexture() { return default!; }
	void global::Terraria.ModLoader.IPlant.SetStaticDefaults() { }
}
public unsafe interface ILoot : global::BunnyLoader.Compatibility.ModLoader.ILoot {
	public virtual global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> Get(global::System.Boolean includeGlobalDrops) { return default!; }
	public virtual global::Terraria.GameContent.ItemDropRules.IItemDropRule Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	public virtual global::Terraria.GameContent.ItemDropRules.IItemDropRule Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	public virtual void RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
	global::System.Collections.Generic.List<global::Terraria.GameContent.ItemDropRules.IItemDropRule> global::BunnyLoader.Compatibility.ModLoader.ILoot.Get(global::System.Boolean includeGlobalDrops) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Add(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	global::Terraria.GameContent.ItemDropRules.IItemDropRule global::BunnyLoader.Compatibility.ModLoader.ILoot.Remove(global::Terraria.GameContent.ItemDropRules.IItemDropRule entry) { return default!; }
	void global::BunnyLoader.Compatibility.ModLoader.ILoot.RemoveWhere(global::System.Predicate<global::Terraria.GameContent.ItemDropRules.IItemDropRule> predicate, global::System.Boolean includeGlobalDrops) { }
}
public enum MountTextureType : global::System.Int32 {
	Back = 0,
	BackGlow = 1,
	BackExtra = 2,
	BackExtraGlow = 3,
	Front = 4,
	FrontGlow = 5,
	FrontExtra = 6,
	FrontExtraGlow = 7,
}
}
