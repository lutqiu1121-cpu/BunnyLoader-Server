#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.DataStructures {
public unsafe struct PlayerDrawSet : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.PlayerDrawSet __v;
	internal tml::Terraria.DataStructures.PlayerDrawSet __Tml => __v;
	public PlayerDrawSet(tml::Terraria.DataStructures.PlayerDrawSet v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PlayerDrawSet(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.DataStructures.DrawDataList get_DrawDataCache() { return default!; }
	public ref global::BunnyLoader.Interop.GameObject get_DustCache() { return ref __r1806679976; }
	public ref global::BunnyLoader.Interop.GameObject get_GoreCache() { return ref __r1045288636; }
	public ref global::Terraria.Player get_drawPlayer() { return ref __r490111154; }
	public ref global::System.Single get_shadow() { return ref __r1287949180; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_Position() { return ref __r1921593253; }
	public ref global::System.Int32 get_projectileDrawPosition() { return ref __r2042702924; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_ItemLocation() { return ref __r1175265709; }
	public ref global::System.Boolean get_missingHand() { return ref __r911510999; }
	public ref global::System.Boolean get_missingArm() { return ref __r1211657454; }
	public ref global::System.Boolean get_fullHair() { return ref __r1513756015; }
	public ref global::System.Boolean get_drawsBackHairWithoutHeadgear() { return ref __r586851204; }
	public ref global::System.Boolean get_hatHair() { return ref __r1665524356; }
	public ref global::System.Int32 get_cBody() { return ref __r546008674; }
	public ref global::System.Int32 get_cShield() { return ref __r1553833328; }
	public ref global::System.Int32 get_cPortableStool() { return ref __r561547352; }
	public ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects get_playerEffect() { return ref __r895621819; }
	public ref global::Microsoft.Xna.Framework.Graphics.SpriteEffects get_itemEffect() { return ref __r766526958; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorHead() { return ref __r799048758; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorPants() { return ref __r1923941131; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorArmorHead() { return ref __r409144680; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorArmorBody() { return ref __r707041568; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorMount() { return ref __r1304332264; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_colorArmorLegs() { return ref __r162359791; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_bodyVect() { return ref __r620627827; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_headVect() { return ref __r1891676548; }
	public ref global::System.Boolean get_hidesTopSkin() { return ref __r1193605356; }
	public ref global::System.Boolean get_hidesBottomSkin() { return ref __r1144422379; }
	public ref global::System.Boolean get_backHairDraw() { return ref __r1661574372; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get_itemColor() { return ref __r1951900949; }
	public ref global::Microsoft.Xna.Framework.Rectangle get_compFrontArmFrame() { return ref __r577511; }
	public ref global::System.Single get_compositeFrontArmRotation() { return ref __r1666222553; }
	public ref global::System.Boolean get_hideCompositeShoulders() { return ref __r775887375; }
	public ref global::Microsoft.Xna.Framework.Vector2 get_frontShoulderOffset() { return ref __r22150856; }
	public ref global::Terraria.Item get_heldItem() { return ref __r1767224753; }
	public ref global::Terraria.Projectile get_SelectedDrawnProjectile() { return ref __r1715049981; }
	public global::Microsoft.Xna.Framework.Vector2 get_Center() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::BunnyLoader.Interop.GameObject __r1806679976;
	private static global::BunnyLoader.Interop.GameObject __r1045288636;
	private static global::Terraria.Player __r490111154;
	private static global::System.Single __r1287949180;
	private static global::Microsoft.Xna.Framework.Vector2 __r1921593253;
	private static global::System.Int32 __r2042702924;
	private static global::Microsoft.Xna.Framework.Vector2 __r1175265709;
	private static global::System.Boolean __r911510999;
	private static global::System.Boolean __r1211657454;
	private static global::System.Boolean __r1513756015;
	private static global::System.Boolean __r586851204;
	private static global::System.Boolean __r1665524356;
	private static global::System.Int32 __r546008674;
	private static global::System.Int32 __r1553833328;
	private static global::System.Int32 __r561547352;
	private static global::Microsoft.Xna.Framework.Graphics.SpriteEffects __r895621819;
	private static global::Microsoft.Xna.Framework.Graphics.SpriteEffects __r766526958;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r799048758;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1923941131;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r409144680;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r707041568;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1304332264;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r162359791;
	private static global::Microsoft.Xna.Framework.Vector2 __r620627827;
	private static global::Microsoft.Xna.Framework.Vector2 __r1891676548;
	private static global::System.Boolean __r1193605356;
	private static global::System.Boolean __r1144422379;
	private static global::System.Boolean __r1661574372;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1951900949;
	private static global::Microsoft.Xna.Framework.Rectangle __r577511;
	private static global::System.Single __r1666222553;
	private static global::System.Boolean __r775887375;
	private static global::Microsoft.Xna.Framework.Vector2 __r22150856;
	private static global::Terraria.Item __r1767224753;
	private static global::Terraria.Projectile __r1715049981;
}
public unsafe struct Point16 {
	private readonly tml::Terraria.DataStructures.Point16 __v;
	internal tml::Terraria.DataStructures.Point16 __Tml => __v;
	public Point16(tml::Terraria.DataStructures.Point16 v) { this.__v = v; }
	public global::System.Int16 X;
	public global::System.Int16 Y;
	public Point16(global::System.Int32 x, global::System.Int32 y) { }
	public Point16(global::System.Int16 x, global::System.Int16 y) { this.X = x; this.Y = y; }
	public Point16(global::Microsoft.Xna.Framework.Point point) { }
	public Point16(global::System.Int32 size) { }
	public Point16(global::System.Int16 size) { }
	public static global::System.Boolean op_Inequality(global::Terraria.DataStructures.Point16 left, global::Terraria.DataStructures.Point16 right) { return default!; }
	public global::Microsoft.Xna.Framework.Point ToPoint() { return default!; }
}
public unsafe struct IEntitySource : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.IEntitySource __v;
	internal tml::Terraria.DataStructures.IEntitySource __Tml => __v;
	public IEntitySource(tml::Terraria.DataStructures.IEntitySource v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public IEntitySource(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.DataStructures.IEntitySource v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct DrawData {
	private readonly tml::Terraria.DataStructures.DrawData __v;
	internal tml::Terraria.DataStructures.DrawData __Tml => __v;
	public DrawData(tml::Terraria.DataStructures.DrawData v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Graphics.Texture2D texture;
	public global::Microsoft.Xna.Framework.Vector2 position;
	public global::Microsoft.Xna.Framework.Rectangle sourceRect;
	public global::Microsoft.Xna.Framework.Graphics.Color color;
	public global::System.Single rotation;
	public global::Microsoft.Xna.Framework.Vector2 origin;
	public global::Microsoft.Xna.Framework.Vector2 scale;
	public global::Microsoft.Xna.Framework.Graphics.SpriteEffects effect;
	public global::System.Int32 shader;
	public global::System.Boolean ignorePlayerRotation;
	public DrawData(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Rectangle destinationRectangle, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effect, global::System.Single inactiveLayerDepth) { this.texture = texture; this.color = color; this.rotation = rotation; this.origin = origin; this.effect = effect; }
	public DrawData(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color) { this.texture = texture; this.position = position; this.color = color; }
	public DrawData(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color) { this.texture = texture; this.position = position; this.color = color; }
	public DrawData(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effect, global::System.Single inactiveLayerDepth) { this.texture = texture; this.position = position; this.color = color; this.rotation = rotation; this.origin = origin; this.effect = effect; }
	public DrawData(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::System.Nullable<global::Microsoft.Xna.Framework.Rectangle> sourceRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effect, global::System.Single inactiveLayerDepth) { this.texture = texture; this.position = position; this.color = color; this.rotation = rotation; this.origin = origin; this.scale = scale; this.effect = effect; }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.SpriteBatch sb) { }
}
public unsafe struct DrawAnimation : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.DrawAnimation __v;
	internal tml::Terraria.DataStructures.DrawAnimation __Tml => __v;
	public DrawAnimation(tml::Terraria.DataStructures.DrawAnimation v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public DrawAnimation(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::System.Int32 get_FrameCount() { return ref __r244828092; }
	public global::Microsoft.Xna.Framework.Rectangle GetFrame(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::System.Int32 frameCounterOverride) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r244828092;
}
public unsafe struct ProjectileKey {
	private readonly tml::Terraria.DataStructures.ProjectileKey __v;
	internal tml::Terraria.DataStructures.ProjectileKey __Tml => __v;
	public ProjectileKey(tml::Terraria.DataStructures.ProjectileKey v) { this.__v = v; }
	public global::System.UInt32 bits;
	public global::System.Single floatBits;
	public global::System.Int32 get_Index() { return default!; }
	public global::System.Boolean Matches(global::System.Single storedKey) { return default!; }
	public global::System.Boolean TryGetActive(out global::Terraria.Projectile projectile) { projectile = default!; return default!; }
}
public unsafe struct NPCAimedTarget {
	private readonly tml::Terraria.DataStructures.NPCAimedTarget __v;
	internal tml::Terraria.DataStructures.NPCAimedTarget __Tml => __v;
	public NPCAimedTarget(tml::Terraria.DataStructures.NPCAimedTarget v) { this.__v = v; }
	public global::Terraria.Enums.NPCTargetType Type;
	public global::Microsoft.Xna.Framework.Rectangle Hitbox;
	public global::System.Int32 Width;
	public global::System.Int32 Height;
	public global::Microsoft.Xna.Framework.Vector2 Position;
	public global::Microsoft.Xna.Framework.Vector2 Velocity;
	public global::System.Boolean get_Invalid() { return default!; }
}
public unsafe struct DrawAnimationVertical : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.DrawAnimationVertical __v;
	internal tml::Terraria.DataStructures.DrawAnimationVertical __Tml => __v;
	public DrawAnimationVertical(tml::Terraria.DataStructures.DrawAnimationVertical v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public DrawAnimationVertical(global::System.Int32 ticksPerFrame, global::System.Int32 frameCount) { }
	public DrawAnimationVertical(global::System.Int32 ticksPerFrame, global::System.Int32 frameCount, global::System.Boolean pingPong) { }
	public DrawAnimationVertical(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.DataStructures.DrawAnimationVertical v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct PlayerDrawHelper : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.PlayerDrawHelper __v;
	internal tml::Terraria.DataStructures.PlayerDrawHelper __Tml => __v;
	public PlayerDrawHelper(tml::Terraria.DataStructures.PlayerDrawHelper v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public enum ShaderConfiguration : global::System.Int32 {
		ArmorShader = 0,
		HairShader = 1,
		TileShader = 2,
		TilePaintID = 3,
		Misc = 4,
	}
	public PlayerDrawHelper(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct PlacementHook {
	private readonly tml::Terraria.DataStructures.PlacementHook __v;
	internal tml::Terraria.DataStructures.PlacementHook __Tml => __v;
	public PlacementHook(tml::Terraria.DataStructures.PlacementHook v) { this.__v = v; }
	public global::Terraria.DataStructures.PlacementHook.HookFormat hook;
	public global::System.Int32 badReturn;
	public global::System.Int32 badResponse;
	public global::System.Boolean processedCoordinates;
	public unsafe struct HookFormat : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.DataStructures.PlacementHook.HookFormat __v;
		internal tml::Terraria.DataStructures.PlacementHook.HookFormat __Tml => __v;
		public HookFormat(tml::Terraria.DataStructures.PlacementHook.HookFormat v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public HookFormat(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public PlacementHook(global::System.Func<global::System.Int32, global::System.Int32, global::System.Int32, global::System.Int32, global::System.Int32, global::System.Int32, global::System.Int32> hook, global::System.Int32 badReturn, global::System.Int32 badResponse, global::System.Boolean processedCoordinates) { this.badReturn = badReturn; this.badResponse = badResponse; this.processedCoordinates = processedCoordinates; }
}
public unsafe struct TileEntity : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.TileEntity __v;
	internal tml::Terraria.DataStructures.TileEntity __Tml => __v;
	public TileEntity(tml::Terraria.DataStructures.TileEntity v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TileEntity(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean TryGet<M0>(global::Terraria.DataStructures.Point16 position, out M0 tileEntity) where M0 : tml::Terraria.ModLoader.ModTileEntity { tileEntity = default!; return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct TileReachCheckSettings {
	private readonly tml::Terraria.DataStructures.TileReachCheckSettings __v;
	internal tml::Terraria.DataStructures.TileReachCheckSettings __Tml => __v;
	public TileReachCheckSettings(tml::Terraria.DataStructures.TileReachCheckSettings v) { this.__v = v; }
	public global::System.Int32 TileRangeMultiplier;
	public global::BunnyLoader.Interop.GameNullable<global::System.Int32> TileReachLimit;
	public global::BunnyLoader.Interop.GameNullable<global::System.Int32> OverrideXReach;
	public global::BunnyLoader.Interop.GameNullable<global::System.Int32> OverrideYReach;
	public static ref global::Terraria.DataStructures.TileReachCheckSettings get_Simple() { return ref __r2082234074; }
	private static global::Terraria.DataStructures.TileReachCheckSettings __r2082234074;
}
public unsafe struct TileDrawInfo : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.TileDrawInfo __v;
	internal tml::Terraria.DataStructures.TileDrawInfo __Tml => __v;
	public TileDrawInfo(tml::Terraria.DataStructures.TileDrawInfo v) { this.__v = v; }
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TileDrawInfo(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::System.Int32 get_tileIndex() { return ref __r1251989984; }
	public ref global::System.UInt16 get_typeCache() { return ref __r377221737; }
	public ref global::System.Int16 get_tileFrameX() { return ref __r1636909517; }
	public ref global::System.Int16 get_tileFrameY() { return ref __r1842256050; }
	public ref global::Microsoft.Xna.Framework.Graphics.Texture2D get_drawTexture() { return ref __r74430644; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r1251989984;
	private static global::System.UInt16 __r377221737;
	private static global::System.Int16 __r1636909517;
	private static global::System.Int16 __r1842256050;
	private static global::Microsoft.Xna.Framework.Graphics.Texture2D __r74430644;
}
public unsafe struct EntitySource_TileUpdate {
	private readonly tml::Terraria.DataStructures.EntitySource_TileUpdate __v;
	internal tml::Terraria.DataStructures.EntitySource_TileUpdate __Tml => __v;
	public EntitySource_TileUpdate(tml::Terraria.DataStructures.EntitySource_TileUpdate v) { this.__v = v; }
	public EntitySource_TileUpdate(global::System.Int32 x, global::System.Int32 y) { }
	public static global::Terraria.DataStructures.IEntitySource op_Implicit(global::Terraria.DataStructures.EntitySource_TileUpdate source) { return default!; }
}
public unsafe struct TileRestingInfo {
	private readonly tml::Terraria.DataStructures.TileRestingInfo __v;
	internal tml::Terraria.DataStructures.TileRestingInfo __Tml => __v;
	public TileRestingInfo(tml::Terraria.DataStructures.TileRestingInfo v) { this.__v = v; }
	public global::Terraria.Entity RestingEntity;
	public global::Microsoft.Xna.Framework.Point AnchorTilePosition;
	public global::Microsoft.Xna.Framework.Vector2 VisualOffset;
	public global::System.Int32 TargetDirection;
	public global::System.Int32 DirectionOffset;
	public global::Microsoft.Xna.Framework.Vector2 FinalOffset;
	public global::Terraria.GameContent.ExtraSeatInfo ExtraInfo;
	public TileRestingInfo(global::Terraria.Entity restingEntity, global::Microsoft.Xna.Framework.Point anchorTilePosition, global::Microsoft.Xna.Framework.Vector2 visualOffset, global::System.Int32 targetDirection, global::System.Int32 directionOffset, global::Microsoft.Xna.Framework.Vector2 finalOffset, global::Terraria.GameContent.ExtraSeatInfo extraInfo) { this.RestingEntity = restingEntity; this.AnchorTilePosition = anchorTilePosition; this.VisualOffset = visualOffset; this.TargetDirection = targetDirection; this.DirectionOffset = directionOffset; this.FinalOffset = finalOffset; this.ExtraInfo = extraInfo; }
	public TileRestingInfo(global::System.Nullable<global::Terraria.Entity> restingEntity, global::Microsoft.Xna.Framework.Point anchorTilePosition, global::Microsoft.Xna.Framework.Vector2 visualOffset, global::System.Int32 targetDirection, global::System.Int32 directionOffset, global::Microsoft.Xna.Framework.Vector2 finalOffset, global::Terraria.GameContent.ExtraSeatInfo extraInfo) { this.AnchorTilePosition = anchorTilePosition; this.VisualOffset = visualOffset; this.TargetDirection = targetDirection; this.DirectionOffset = directionOffset; this.FinalOffset = finalOffset; this.ExtraInfo = extraInfo; }
}
public unsafe struct TrackedProjectileReference {
	private readonly tml::Terraria.DataStructures.TrackedProjectileReference __v;
	internal tml::Terraria.DataStructures.TrackedProjectileReference __Tml => __v;
	public TrackedProjectileReference(tml::Terraria.DataStructures.TrackedProjectileReference v) { this.__v = v; }
	public global::Terraria.DataStructures.ProjectileKey __field0;
	public global::System.Int32 __field4;
	public void Clear() { }
}
public unsafe struct AnchorData {
	private readonly tml::Terraria.DataStructures.AnchorData __v;
	internal tml::Terraria.DataStructures.AnchorData __Tml => __v;
	public AnchorData(tml::Terraria.DataStructures.AnchorData v) { this.__v = v; }
	public global::Terraria.Enums.AnchorType type;
	public global::System.Int32 tileCount;
	public global::System.Int32 checkStart;
	public AnchorData(global::Terraria.Enums.AnchorType type, global::System.Int32 count, global::System.Int32 start) { this.type = type; this.tileCount = count; this.checkStart = start; __v = new tml::Terraria.DataStructures.AnchorData((tml::Terraria.Enums.AnchorType)(int)type, count, start); }
	public static global::Terraria.DataStructures.AnchorData get_Empty() { return new global::Terraria.DataStructures.AnchorData(tml::Terraria.DataStructures.AnchorData.Empty); }
}
public unsafe struct EntitySource_ShakeTree : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.EntitySource_ShakeTree __v;
	internal tml::Terraria.DataStructures.EntitySource_ShakeTree __Tml => __v;
	public EntitySource_ShakeTree(tml::Terraria.DataStructures.EntitySource_ShakeTree v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EntitySource_ShakeTree(global::System.Int32 x, global::System.Int32 y) { }
	public EntitySource_ShakeTree(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.DataStructures.EntitySource_ShakeTree v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class GameDifficultyData {
	public unsafe struct LinearCurve {
		private readonly tml::Terraria.DataStructures.GameDifficultyData.LinearCurve __v;
		internal tml::Terraria.DataStructures.GameDifficultyData.LinearCurve __Tml => __v;
		public LinearCurve(tml::Terraria.DataStructures.GameDifficultyData.LinearCurve v) { this.__v = v; }
		public global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.GameDifficultyData.LinearCurve.Key> keys;
		public unsafe struct Key {
			private readonly tml::Terraria.DataStructures.GameDifficultyData.LinearCurve.Key __v;
			internal tml::Terraria.DataStructures.GameDifficultyData.LinearCurve.Key __Tml => __v;
			public Key(tml::Terraria.DataStructures.GameDifficultyData.LinearCurve.Key v) { this.__v = v; }
			public global::System.Single input;
			public global::System.Single output;
		}
		public global::System.Single Sample(global::System.Single @value) { return default!; }
	}
	public static ref global::Terraria.DataStructures.GameDifficultyData.LinearCurve get_EnemyDamageMultiplier() { return ref __r1189999220; }
	public static ref global::Terraria.DataStructures.GameDifficultyData.LinearCurve get_KnockbackToEnemiesMultiplier() { return ref __r318473664; }
	public static ref global::Terraria.DataStructures.GameDifficultyData.LinearCurve get_TownNPCDamageMultiplier() { return ref __r1683166364; }
	public static ref global::Terraria.DataStructures.GameDifficultyData.LinearCurve get_DebuffTimeMultiplier() { return ref __r1343018321; }
	private static global::Terraria.DataStructures.GameDifficultyData.LinearCurve __r1189999220;
	private static global::Terraria.DataStructures.GameDifficultyData.LinearCurve __r318473664;
	private static global::Terraria.DataStructures.GameDifficultyData.LinearCurve __r1683166364;
	private static global::Terraria.DataStructures.GameDifficultyData.LinearCurve __r1343018321;
}
public unsafe class GameDifficultyLevel {
	public static ref global::System.Single get_Expert() { return ref __r573597162; }
	public static ref global::System.Single get_Master() { return ref __r755731539; }
	private static global::System.Single __r573597162;
	private static global::System.Single __r755731539;
}
public unsafe struct PlayerFishingConditions {
	private readonly tml::Terraria.DataStructures.PlayerFishingConditions __v;
	internal tml::Terraria.DataStructures.PlayerFishingConditions __Tml => __v;
	public PlayerFishingConditions(tml::Terraria.DataStructures.PlayerFishingConditions v) { this.__v = v; }
	public global::System.Int32 PolePower;
	public global::System.Int32 PoleItemType;
	public global::System.Int32 BaitPower;
	public global::System.Int32 BaitItemType;
	public global::System.Single LevelMultipliers;
	public global::System.Int32 FinalFishingLevel;
}
public unsafe struct EntitySource_FishedOut : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.EntitySource_FishedOut __v;
	internal tml::Terraria.DataStructures.EntitySource_FishedOut __Tml => __v;
	public EntitySource_FishedOut(tml::Terraria.DataStructures.EntitySource_FishedOut v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EntitySource_FishedOut(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Terraria.DataStructures.EntitySource_FishedOut v) { return default!; }
	public static global::Terraria.DataStructures.EntitySource_FishedOut New(global::Terraria.IEntitySourceTarget entity) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct ExtraJumpState {
	private readonly tml::Terraria.DataStructures.ExtraJumpState __v;
	internal tml::Terraria.DataStructures.ExtraJumpState __Tml => __v;
	public ExtraJumpState(tml::Terraria.DataStructures.ExtraJumpState v) { this.__v = v; }
	public global::System.Boolean get_Enabled() { return default!; }
	public void set_Available(global::System.Boolean @value) { }
	public void Enable() { }
}
public unsafe struct PlayerDeathReason : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.PlayerDeathReason __v;
	internal tml::Terraria.DataStructures.PlayerDeathReason __Tml => __v;
	public PlayerDeathReason(tml::Terraria.DataStructures.PlayerDeathReason v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PlayerDeathReason(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.DataStructures.PlayerDeathReason ByCustomReason(global::Terraria.Localization.NetworkText reason) { return default!; }
	public global::BunnyLoader.Interop.GameNullable<global::System.Int32> get_SourceOtherIndex() { return default!; }
	public global::System.Boolean TryGetCausingEntity(out global::Terraria.Entity entity) { entity = default!; return default!; }
	public static global::Terraria.DataStructures.PlayerDeathReason ByNPC(global::System.Int32 index) { return default!; }
	public static global::Terraria.DataStructures.PlayerDeathReason ByCustomReason(global::System.String reasonInEnglish) { return default!; }
	public static global::Terraria.DataStructures.PlayerDeathReason ByOther(global::System.Int32 type) { return default!; }
	public global::Terraria.Localization.NetworkText GetDeathText(global::System.String deadPlayerName) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct SettingsForCharacterPreview : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.SettingsForCharacterPreview __v;
	internal tml::Terraria.DataStructures.SettingsForCharacterPreview __Tml => __v;
	public SettingsForCharacterPreview(tml::Terraria.DataStructures.SettingsForCharacterPreview v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SettingsForCharacterPreview(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.DataStructures.SettingsForCharacterPreview WhenNotSelected(global::BunnyLoader.Interop.GameNullable<global::System.Int32> startFrame, global::BunnyLoader.Interop.GameNullable<global::System.Int32> frameCount, global::BunnyLoader.Interop.GameNullable<global::System.Int32> delayPerFrame) { return new global::Terraria.DataStructures.SettingsForCharacterPreview(__v.WhenNotSelected(global::BunnyLoader.Interop.GameNullable<global::System.Int32>.op_Implicit(startFrame), global::BunnyLoader.Interop.GameNullable<global::System.Int32>.op_Implicit(frameCount), global::BunnyLoader.Interop.GameNullable<global::System.Int32>.op_Implicit(delayPerFrame))); }
	public global::Terraria.DataStructures.SettingsForCharacterPreview WithOffset(global::System.Single x, global::System.Single y) { return new global::Terraria.DataStructures.SettingsForCharacterPreview(__v.WithOffset(x, y)); }
	public global::Terraria.DataStructures.SettingsForCharacterPreview WithSpriteDirection(global::System.Int32 spriteDirection) { return new global::Terraria.DataStructures.SettingsForCharacterPreview(__v.WithSpriteDirection(spriteDirection)); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
[global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Explicit, Size = 24)]
public unsafe struct WingStats {
	[global::System.Runtime.InteropServices.FieldOffset(0)] public global::System.Int32 FlyTime;
	[global::System.Runtime.InteropServices.FieldOffset(4)] public global::System.Single AccRunSpeedOverride;
	[global::System.Runtime.InteropServices.FieldOffset(8)] public global::System.Single AccRunAccelerationMult;
	[global::System.Runtime.InteropServices.FieldOffset(12)] public global::System.Boolean HasDownHoverStats;
	[global::System.Runtime.InteropServices.FieldOffset(16)] public global::System.Single DownHoverSpeedOverride;
	[global::System.Runtime.InteropServices.FieldOffset(20)] public global::System.Single DownHoverAccelerationMult;
	public WingStats(global::System.Int32 flyTime, global::System.Single flySpeedOverride, global::System.Single accelerationMultiplier, global::System.Boolean hasHoldDownHoverFeatures, global::System.Single hoverFlySpeedOverride, global::System.Single hoverAccelerationMultiplier) { this.FlyTime = flyTime; this.AccRunSpeedOverride = flySpeedOverride; this.AccRunAccelerationMult = accelerationMultiplier; this.HasDownHoverStats = hasHoldDownHoverFeatures; this.DownHoverSpeedOverride = hoverFlySpeedOverride; this.DownHoverAccelerationMult = hoverAccelerationMultiplier; }
}
public unsafe class RecipeItemCreationContext : tml::Terraria.DataStructures.RecipeItemCreationContext {
	public RecipeItemCreationContext(global::Terraria.Recipe recipe, global::System.Collections.Generic.List<global::Terraria.Item> consumedItems, global::Terraria.Item destinationStack) : base((tml::Terraria.Recipe)default!, (global::System.Collections.Generic.List<tml::Terraria.Item>)default!) { }
}
public abstract unsafe class ItemCreationContext : tml::Terraria.DataStructures.ItemCreationContext {
	public ItemCreationContext() : base() { }
}
public unsafe struct PlayerDrawLayers : global::BunnyLoader.Interop.IGameObject {
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer PortableStool;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer ForbiddenSetRing;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer LeinforsHairShampoo;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer Wings;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer BackAcc;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer Skin;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer Shoes;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer Head;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer ArmOverItem;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer HandOnAcc;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer FrontAccFront;
	public static readonly global::Terraria.ModLoader.PlayerDrawLayer HeldItem;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PlayerDrawLayers(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct DrawDataList {
	public global::System.Int32 get_Count() { return default!; }
	public void Add(global::Terraria.DataStructures.DrawData item) { }
	public void AddRange(global::System.Collections.Generic.IEnumerable<global::Terraria.DataStructures.DrawData> items) { }
	public void Clear() { }
}
public unsafe class On_PlayerDrawLayers {
	public unsafe delegate void orig_DrawPlayer_03_PortableStool(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_03_PortableStool(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_03_PortableStool orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_12_Skin(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_12_Skin(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_12_Skin orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_12_SkinComposite_BackArmShirt(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_12_SkinComposite_BackArmShirt(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_12_SkinComposite_BackArmShirt orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_13_Leggings(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_13_Leggings(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_13_Leggings orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_17_Torso(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_17_Torso(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_17_Torso orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_21_Head(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_21_Head(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_21_Head orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawPlayer_28_ArmOverItem(global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void hook_DrawPlayer_28_ArmOverItem(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawPlayer_28_ArmOverItem orig, global::Terraria.DataStructures.PlayerDrawSet drawinfo);
	public unsafe delegate void orig_DrawHeldProj(ref global::Terraria.DataStructures.PlayerDrawSet drawinfo, global::Terraria.Projectile proj);
	public unsafe delegate void hook_DrawHeldProj(global::Terraria.DataStructures.On_PlayerDrawLayers.orig_DrawHeldProj orig, ref global::Terraria.DataStructures.PlayerDrawSet drawinfo, global::Terraria.Projectile proj);
	public static void add_DrawPlayer_03_PortableStool(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_03_PortableStool @value) { }
	public static void add_DrawPlayer_12_Skin(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_12_Skin @value) { }
	public static void add_DrawPlayer_12_SkinComposite_BackArmShirt(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_12_SkinComposite_BackArmShirt @value) { }
	public static void add_DrawPlayer_13_Leggings(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_13_Leggings @value) { }
	public static void add_DrawPlayer_17_Torso(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_17_Torso @value) { }
	public static void add_DrawPlayer_21_Head(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_21_Head @value) { }
	public static void add_DrawPlayer_28_ArmOverItem(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawPlayer_28_ArmOverItem @value) { }
	public static void add_DrawHeldProj(global::Terraria.DataStructures.On_PlayerDrawLayers.hook_DrawHeldProj @value) { }
}
public unsafe struct PortableStoolUsage {
	private readonly tml::Terraria.DataStructures.PortableStoolUsage __v;
	internal tml::Terraria.DataStructures.PortableStoolUsage __Tml => __v;
	public PortableStoolUsage(tml::Terraria.DataStructures.PortableStoolUsage v) { this.__v = v; }
	public global::System.Boolean HasAStool;
	public global::System.Boolean IsInUse;
	public global::System.Int32 HeightBoost;
	public global::System.Int32 VisualYOffset;
	public global::System.Int32 MapYOffset;
}
public unsafe struct EntitySource_Parent : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.EntitySource_Parent __v;
	internal tml::Terraria.DataStructures.EntitySource_Parent __Tml => __v;
	public EntitySource_Parent(tml::Terraria.DataStructures.EntitySource_Parent v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EntitySource_Parent(global::Terraria.IEntitySourceTarget entity, global::System.String context) { }
	public EntitySource_Parent(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public ref global::Terraria.IEntitySourceTarget get_Entity() { return ref __r1222241725; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.IEntitySourceTarget __r1222241725;
}
public unsafe struct EntitySource_ItemUse : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.EntitySource_ItemUse __v;
	internal tml::Terraria.DataStructures.EntitySource_ItemUse __Tml => __v;
	public EntitySource_ItemUse(tml::Terraria.DataStructures.EntitySource_ItemUse v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EntitySource_ItemUse(global::Terraria.Player player, global::Terraria.Item item, global::System.String context) { }
	public EntitySource_ItemUse(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public ref global::Terraria.Item get_Item() { return ref __r760473837; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Item __r760473837;
}
public unsafe struct FishingAttempt {
	private readonly tml::Terraria.DataStructures.FishingAttempt __v;
	internal tml::Terraria.DataStructures.FishingAttempt __Tml => __v;
	public FishingAttempt(tml::Terraria.DataStructures.FishingAttempt v) { this.__v = v; }
	public global::Terraria.DataStructures.PlayerFishingConditions playerFishingConditions;
	public global::System.Int32 X;
	public global::System.Int32 Y;
	public global::System.Int32 bobberType;
	public global::System.Boolean common;
	public global::System.Boolean uncommon;
	public global::System.Boolean rare;
	public global::System.Boolean veryrare;
	public global::System.Boolean legendary;
	public global::System.Boolean crate;
	public global::System.Boolean junk;
	public global::System.Boolean inLava;
	public global::System.Boolean inHoney;
	public global::System.Int32 waterTilesCount;
	public global::System.Int32 waterNeededToFish;
	public global::System.Single waterQuality;
	public global::System.Int32 chumsInWater;
	public global::System.Int32 fishingLevel;
	public global::System.Boolean CanFishInLava;
	public global::System.Single atmo;
	public global::System.Int32 questFish;
	public global::System.Int32 heightLevel;
	public global::System.Int32 rolledItemDrop;
	public global::System.Int32 rolledEnemySpawn;
}
public unsafe struct EntitySource_ItemUse_WithAmmo : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo __v;
	internal tml::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo __Tml => __v;
	public EntitySource_ItemUse_WithAmmo(tml::Terraria.DataStructures.EntitySource_ItemUse_WithAmmo v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EntitySource_ItemUse_WithAmmo(global::Terraria.Player player, global::Terraria.Item item, global::System.Int32 ammoItemIdUsed, global::System.String context) { }
	public EntitySource_ItemUse_WithAmmo(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BossBarDrawParams {
	private readonly tml::Terraria.DataStructures.BossBarDrawParams __v;
	internal tml::Terraria.DataStructures.BossBarDrawParams __Tml => __v;
	public BossBarDrawParams(tml::Terraria.DataStructures.BossBarDrawParams v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Graphics.Texture2D BarTexture;
	public global::Microsoft.Xna.Framework.Vector2 BarCenter;
	public global::Microsoft.Xna.Framework.Graphics.Color BarColor;
	public global::Microsoft.Xna.Framework.Graphics.Texture2D IconTexture;
	public global::Microsoft.Xna.Framework.Rectangle IconFrame;
	public global::Microsoft.Xna.Framework.Graphics.Color IconColor;
	public global::System.Single Life;
	public global::System.Single LifeMax;
	public global::System.Single Shield;
	public global::System.Single ShieldMax;
	public global::System.Single IconScale;
	public global::System.Boolean ShowText;
	public global::Microsoft.Xna.Framework.Vector2 TextOffset;
	public BossBarDrawParams(global::Microsoft.Xna.Framework.Graphics.Texture2D barTexture, global::Microsoft.Xna.Framework.Vector2 barCenter, global::Microsoft.Xna.Framework.Graphics.Texture2D iconTexture, global::Microsoft.Xna.Framework.Rectangle iconFrame, global::Microsoft.Xna.Framework.Graphics.Color iconColor, global::System.Single life, global::System.Single lifeMax, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Color> barColor, global::System.Single shield, global::System.Single shieldMax, global::System.Single iconScale, global::System.Boolean showText, global::Microsoft.Xna.Framework.Vector2 textOffset) { this.BarTexture = barTexture; this.BarCenter = barCenter; this.IconTexture = iconTexture; this.IconFrame = iconFrame; this.IconColor = iconColor; this.Life = life; this.LifeMax = lifeMax; this.Shield = shield; this.ShieldMax = shieldMax; this.IconScale = iconScale; this.ShowText = showText; this.TextOffset = textOffset; }
}
public unsafe struct AEntitySource_Tile : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.AEntitySource_Tile __v;
	internal tml::Terraria.DataStructures.AEntitySource_Tile __Tml => __v;
	public AEntitySource_Tile(tml::Terraria.DataStructures.AEntitySource_Tile v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public AEntitySource_Tile(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct BuffDrawParams {
	private readonly tml::Terraria.DataStructures.BuffDrawParams __v;
	internal tml::Terraria.DataStructures.BuffDrawParams __Tml => __v;
	public BuffDrawParams(tml::Terraria.DataStructures.BuffDrawParams v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Graphics.Texture2D Texture;
	public global::Microsoft.Xna.Framework.Vector2 Position;
	public global::Microsoft.Xna.Framework.Vector2 TextPosition;
	public global::Microsoft.Xna.Framework.Rectangle SourceRectangle;
	public global::Microsoft.Xna.Framework.Rectangle MouseRectangle;
	public global::Microsoft.Xna.Framework.Graphics.Color DrawColor;
	public BuffDrawParams(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Vector2 textPosition, global::Microsoft.Xna.Framework.Rectangle sourceRectangle, global::Microsoft.Xna.Framework.Rectangle mouseRectangle, global::Microsoft.Xna.Framework.Graphics.Color drawColor) { this.Texture = texture; this.Position = position; this.TextPosition = textPosition; this.SourceRectangle = sourceRectangle; this.MouseRectangle = mouseRectangle; this.DrawColor = drawColor; }
}
public unsafe struct CachedBuffer : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.DataStructures.CachedBuffer __v;
	internal tml::Terraria.DataStructures.CachedBuffer __Tml => __v;
	public CachedBuffer(tml::Terraria.DataStructures.CachedBuffer v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public CachedBuffer(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
}
