#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Drawing {
public unsafe struct TileDrawing : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Drawing.TileDrawing __v;
	internal tml::Terraria.GameContent.Drawing.TileDrawing __Tml => __v;
	public TileDrawing(tml::Terraria.GameContent.Drawing.TileDrawing v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct TileFlameData {
		private readonly tml::Terraria.GameContent.Drawing.TileDrawing.TileFlameData __v;
		internal tml::Terraria.GameContent.Drawing.TileDrawing.TileFlameData __Tml => __v;
		public TileFlameData(tml::Terraria.GameContent.Drawing.TileDrawing.TileFlameData v) { this.__v = v; }
		public global::Microsoft.Xna.Framework.Graphics.Texture2D flameTexture;
		public global::System.UInt64 flameSeed;
		public global::System.Int32 flameCount;
		public global::Microsoft.Xna.Framework.Graphics.Color flameColor;
		public global::System.Int32 flameRangeXMin;
		public global::System.Int32 flameRangeXMax;
		public global::System.Int32 flameRangeYMin;
		public global::System.Int32 flameRangeYMax;
		public global::System.Single flameRangeMultX;
		public global::System.Single flameRangeMultY;
	}
	public enum TileCounterType : global::System.Int32 {
		Tree = 0,
		DisplayDoll = 1,
		HatRack = 2,
		WindyGrass = 3,
		MultiTileGrass = 4,
		MultiTileVine = 5,
		Vine = 6,
		BiomeGrass = 7,
		VoidLens = 8,
		ReverseVine = 9,
		TeleportationPylon = 10,
		MasterTrophy = 11,
		AnyDirectionalGrass = 12,
		Count = 13,
	}
	public TileDrawing(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void CrawlToTopOfVineAndAddSpecialPoint(global::System.Int32 j, global::System.Int32 i) { }
	public static global::System.Boolean IsVisible(global::Terraria.Tile tile) { return default!; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get__highQualityLightingRequirement() { return ref __r1014403507; }
	public ref global::Microsoft.Xna.Framework.Graphics.Color get__mediumQualityLightingRequirement() { return ref __r1686355094; }
	public global::Terraria.GameContent.Drawing.WindGrid get__windGrid() { return default!; }
	public void AddSpecialPoint(global::System.Int32 x, global::System.Int32 y, global::Terraria.GameContent.Drawing.TileDrawing.TileCounterType type) { }
	public void AddSpecialLegacyPoint(global::System.Int32 x, global::System.Int32 y) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1014403507;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1686355094;
}
public unsafe class On_TileDrawing {
	public unsafe delegate void orig_Update(global::Terraria.GameContent.Drawing.TileDrawing self);
	public unsafe delegate void orig_DrawNature(global::Terraria.GameContent.Drawing.TileDrawing self, global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, ref global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::Terraria.GameContent.Drawing.SideFlags seams);
	public unsafe delegate void hook_DrawNature(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_DrawNature orig, global::Terraria.GameContent.Drawing.TileDrawing self, global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, ref global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::Terraria.GameContent.Drawing.SideFlags seams);
	public unsafe delegate void orig_Draw(global::Terraria.GameContent.Drawing.TileDrawing self, global::System.Boolean solidLayer, global::System.Boolean forRenderTargets, global::System.Boolean intoRenderTargets, global::System.Int32 waterStyleOverride);
	public unsafe delegate void hook_Draw(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_Draw orig, global::Terraria.GameContent.Drawing.TileDrawing self, global::System.Boolean solidLayer, global::System.Boolean forRenderTargets, global::System.Boolean intoRenderTargets, global::System.Int32 waterStyleOverride);
	public unsafe delegate global::System.Int32 orig_GetPalmTreeBiome_TileDrawInfo_int(global::Terraria.GameContent.Drawing.TileDrawing self, global::Terraria.DataStructures.TileDrawInfo drawInfo, global::System.Int32 worldWidth);
	public unsafe delegate global::System.Int32 hook_GetPalmTreeBiome_TileDrawInfo_int(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_GetPalmTreeBiome_TileDrawInfo_int orig, global::Terraria.GameContent.Drawing.TileDrawing self, global::Terraria.DataStructures.TileDrawInfo drawInfo, global::System.Int32 worldWidth);
	public unsafe delegate void orig_DrawPartialLiquid(global::Terraria.GameContent.Drawing.TileDrawing self, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Boolean behindBlocks, global::Terraria.DataStructures.TileDrawInfo tileCache, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle liquidSize, global::System.Int32 liquidType, ref global::Terraria.Graphics.VertexColors colors);
	public unsafe delegate void hook_DrawPartialLiquid(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_DrawPartialLiquid orig, global::Terraria.GameContent.Drawing.TileDrawing self, global::Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch, global::System.Boolean behindBlocks, global::Terraria.DataStructures.TileDrawInfo tileCache, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle liquidSize, global::System.Int32 liquidType, ref global::Terraria.Graphics.VertexColors colors);
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color orig_DrawTiles_GetLightOverride(global::Terraria.GameContent.Drawing.TileDrawing self, global::System.Int32 j, global::System.Int32 i, global::System.Int16 sTileHeader, global::System.UInt16 typeCache, global::System.Int16 tileFrameX, global::System.Int16 tileFrameY, global::Microsoft.Xna.Framework.Graphics.Color tileLight, global::System.Boolean fullBrightBlock);
	public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color hook_DrawTiles_GetLightOverride(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_DrawTiles_GetLightOverride orig, global::Terraria.GameContent.Drawing.TileDrawing self, global::System.Int32 j, global::System.Int32 i, global::System.Int16 sTileHeader, global::System.UInt16 typeCache, global::System.Int16 tileFrameX, global::System.Int16 tileFrameY, global::Microsoft.Xna.Framework.Graphics.Color tileLight, global::System.Boolean fullBrightBlock);
	public unsafe delegate void orig_DrawTrees(global::Terraria.GameContent.Drawing.TileDrawing self);
	public unsafe delegate void hook_DrawTrees(global::Terraria.GameContent.Drawing.On_TileDrawing.orig_DrawTrees orig, global::Terraria.GameContent.Drawing.TileDrawing self);
	public static void add_DrawNature(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawNature @value) { }
	public static void remove_DrawNature(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawNature @value) { }
	public static void add_Draw(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_Draw @value) { }
	public static void add_GetPalmTreeBiome_TileDrawInfo_int(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_GetPalmTreeBiome_TileDrawInfo_int @value) { }
	public static void remove_GetPalmTreeBiome_TileDrawInfo_int(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_GetPalmTreeBiome_TileDrawInfo_int @value) { }
	public static void add_DrawPartialLiquid(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawPartialLiquid @value) { }
	public static void remove_DrawPartialLiquid(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawPartialLiquid @value) { }
	public static void add_DrawTiles_GetLightOverride(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawTiles_GetLightOverride @value) { }
	public static void remove_DrawTiles_GetLightOverride(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawTiles_GetLightOverride @value) { }
	public static void add_DrawTrees(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawTrees @value) { }
	public static void remove_DrawTrees(global::Terraria.GameContent.Drawing.On_TileDrawing.hook_DrawTrees @value) { }
}
public unsafe struct ParticleOrchestraSettings {
	private readonly tml::Terraria.GameContent.Drawing.ParticleOrchestraSettings __v;
	internal tml::Terraria.GameContent.Drawing.ParticleOrchestraSettings __Tml => __v;
	public ParticleOrchestraSettings(tml::Terraria.GameContent.Drawing.ParticleOrchestraSettings v) { this.__v = v; }
	public global::Microsoft.Xna.Framework.Vector2 PositionInWorld;
	public global::Microsoft.Xna.Framework.Vector2 MovementVector;
	public global::System.Int32 UniqueInfoPiece;
	public global::System.Byte IndexOfPlayerWhoInvokedThis;
}
public unsafe struct ParticleOrchestrator : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Drawing.ParticleOrchestrator __v;
	internal tml::Terraria.GameContent.Drawing.ParticleOrchestrator __Tml => __v;
	public ParticleOrchestrator(tml::Terraria.GameContent.Drawing.ParticleOrchestrator v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public ParticleOrchestrator(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static void RequestParticleSpawn(global::System.Boolean clientOnly, global::Terraria.GameContent.Drawing.ParticleOrchestraType type, global::Terraria.GameContent.Drawing.ParticleOrchestraSettings settings, global::BunnyLoader.Interop.GameNullable<global::System.Int32> overrideInvokingPlayerIndex) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum ParticleOrchestraType : global::System.Byte {
	Keybrand = 0,
	FlameWaders = 1,
	StellarTune = 2,
	WallOfFleshGoatMountFlames = 3,
	BlackLightningHit = 4,
	RainbowRodHit = 5,
	BlackLightningSmall = 6,
	StardustPunch = 7,
	PrincessWeapon = 8,
	PaladinsHammer = 9,
	NightsEdge = 10,
	SilverBulletSparkle = 11,
	TrueNightsEdge = 12,
	Excalibur = 13,
	TrueExcalibur = 14,
	TerraBlade = 15,
	ChlorophyteLeafCrystalPassive = 16,
	ChlorophyteLeafCrystalShot = 17,
	BestReforge = 18,
	PetExchange = 19,
	SlapHand = 20,
	FlyMeal = 21,
	VampireOnFire = 22,
	GasTrap = 23,
	ItemTransfer = 24,
	ShimmerArrow = 25,
	TownSlimeTransform = 26,
	LoadoutChange = 27,
	ShimmerBlock = 28,
	Digestion = 29,
	WaffleIron = 30,
	PooFly = 31,
	ShimmerTownNPC = 32,
	ShimmerTownNPCSend = 33,
	DeadCellsMushroomBoiExplosion = 34,
	DeadCellsDownDashExplosion = 35,
	DeadCellsBarnacleShotFiring = 36,
	BlueLightningSmall = 37,
	ShadowOrbExplosion = 38,
	UFOLaser = 39,
	DeadCellsBeheadedEffect = 40,
	DeadCellsFlint = 41,
	DeadCellsBarrelExplosion = 42,
	DeadCellsMushroomBoiTargetFound = 43,
	MoonLordWhipHit = 44,
	MoonLordWhipEye = 45,
	PlayerVoiceOverrideSound = 46,
	RainbowBoulder1 = 47,
	RainbowBoulder2 = 48,
	RainbowBoulder3 = 49,
	RainbowBoulder4 = 50,
	FakeFish = 51,
	LakeSparkle = 52,
	NatureFly = 53,
	FakeFishJump = 54,
	ClassyCane = 55,
	MagnetSphereBolt = 56,
	HeatRay = 57,
	ShadowbeamHostile = 58,
	ShadowbeamFriendly = 59,
	RainbowBoulderPetBounce = 60,
	StormLightning = 61,
	StormlightningWindup = 62,
	PaladinsShieldHit = 63,
	HeroicisSetSpawnSound = 64,
	BlueLightningSmallLong = 65,
	InScreenDungeonSpawn = 66,
	CattivaHit = 67,
	PaladinsHammerShockwave = 68,
	SnappingStone = 69,
	HarpyCharm = 70,
	ArcSurge = 71,
	FormatC = 72,
	SporeCloud = 73,
	SnappingStoneMelee = 74,
	SnappingStoneSummon = 75,
	PhoenixQuiver = 76,
	RedLightningSmall = 77,
	SeraphNecklace = 78,
	SnappingStoneRecharge = 79,
	PyroclasticStoneRecharge = 80,
	ArmletOfRuinRecharge = 81,
	Count = 82,
}
public unsafe struct WindGrid : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Drawing.WindGrid __v;
	internal tml::Terraria.GameContent.Drawing.WindGrid __Tml => __v;
	public WindGrid(tml::Terraria.GameContent.Drawing.WindGrid v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WindGrid(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum SideFlags : global::System.Int32 {
	None = 0,
	Left = 1,
	Right = 2,
	Top = 4,
	Bottom = 8,
}
}
