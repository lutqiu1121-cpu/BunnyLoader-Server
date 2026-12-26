#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ID {
public unsafe struct TileID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.TileID __v;
	internal tml::Terraria.ID.TileID __Tml => __v;
	public TileID(tml::Terraria.ID.TileID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class Sets {
		public static readonly global::Terraria.ID.ContentTable<global::Terraria.ID.TileID.Sets.FallingBlockProjectileInfo> FallingBlockProjectile = new global::Terraria.ID.ContentTable<global::Terraria.ID.TileID.Sets.FallingBlockProjectileInfo>((int i, global::Terraria.ID.TileID.Sets.FallingBlockProjectileInfo v) => tml::Terraria.ID.TileID.Sets.FallingBlockProjectile[i] = v);
		public static readonly global::Terraria.ID.ContentIntTable PressurePlate = new global::Terraria.ID.ContentIntTable((int i, int v) => tml::Terraria.ID.TileID.Sets.PressurePlate[i] = v);
		public static global::System.Int32[] CountsAsPylon = tml::Terraria.ID.TileID.Sets.CountsAsPylon;
		public sealed unsafe class FallingBlockProjectileInfo : tml::Terraria.ID.TileID.Sets.FallingBlockProjectileInfo {
			public FallingBlockProjectileInfo(global::System.Int32 FallingProjectileType, global::System.Int32 FallingProjectileDamage) : base((global::System.Int32)FallingProjectileType, (global::System.Int32)FallingProjectileDamage) { }
		}
		public unsafe class Conversion {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Grass() { return ref __r1147738104; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Dirt() { return ref __r1947147752; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Snow() { return ref __r1966707467; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Stone() { return ref __r145507297; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Ice() { return ref __r1719154579; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Sand() { return ref __r1551370902; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_HardenedSand() { return ref __r649281515; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Sandstone() { return ref __r148209772; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Moss() { return ref __r1574148858; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1147738104;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1947147752;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1966707467;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r145507297;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1719154579;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1551370902;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r649281515;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r148209772;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1574148858;
		}
		public unsafe class ForAdvancedCollision {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ForSandshark() { return ref __r1234932001; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1234932001;
		}
		public unsafe class RoomNeeds {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsChair() {
				if (__r1670967178.get_IsNull()) __r1670967178 = __wrap(tml::Terraria.ID.TileID.Sets.RoomNeeds.CountsAsChair);
				return ref __r1670967178;
			}
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsTable() {
				if (__r1587731418.get_IsNull()) __r1587731418 = __wrap(tml::Terraria.ID.TileID.Sets.RoomNeeds.CountsAsTable);
				return ref __r1587731418;
			}
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsTorch() {
				if (__r183595850.get_IsNull()) __r183595850 = __wrap(tml::Terraria.ID.TileID.Sets.RoomNeeds.CountsAsTorch);
				return ref __r183595850;
			}
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsDoor() {
				if (__r1246947906.get_IsNull()) __r1246947906 = __wrap(tml::Terraria.ID.TileID.Sets.RoomNeeds.CountsAsDoor);
				return ref __r1246947906;
			}
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __wrap(tml::Terraria.ID.BoolListSet s) {
				var f = typeof(tml::Terraria.ID.BoolListSet).GetField("set", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.NonPublic);
				return new global::BunnyLoader.Interop.GameArray<global::System.Boolean>((bool[])f.GetValue(s));
			}
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1670967178;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1587731418;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r183595850;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1246947906;
		}
		public unsafe class TileCutIgnore {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IgnoreDontHurtNature() { return ref __r396539925; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r396539925;
		}
		public unsafe class Wiring {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAMechanism() { return ref __r2077155779; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2077155779;
		}
		public static global::System.Boolean[] get_MultiTileSway() { return default!; }
		public static global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsWaterSource() {
			if (__waterSrc.get_IsNull()) __waterSrc = new global::BunnyLoader.Interop.GameArray<global::System.Boolean>(new bool[tml::Terraria.ModLoader.TileLoader.TileCount]);
			return __waterSrc;
		}
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __waterSrc;
		public static global::System.Boolean[] get_CountsAsHoneySource() { return __honeySrc ??= new bool[tml::Terraria.ModLoader.TileLoader.TileCount]; }
		private static global::System.Boolean[] __honeySrc;
		public static global::System.Boolean[] get_CountsAsLavaSource() { return __lavaSrc ??= new bool[tml::Terraria.ModLoader.TileLoader.TileCount]; }
		private static global::System.Boolean[] __lavaSrc;
		public static global::System.Boolean[] get_Clock() { return default!; }
		private static global::Terraria.ID.TileID.TileMutationSet __mut0;
		private static global::Terraria.ID.TileID.TileMutationSet __mut1;
		private static global::Terraria.ID.TileID.TileMutationSet __mut2;
		private static global::Terraria.ID.TileID.TileMutationSet __mut3;
		private static global::Terraria.ID.TileID.TileMutationSet __mut4;
		private static global::Terraria.ID.TileID.TileMutationSet __mut5;
		public static global::Terraria.ID.TileID.TileMutationSet get_PreventsSandfall() { return __mut0 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.PreventsSandfall); }
		public static global::Terraria.ID.TileID.TileMutationSet get_PreventsTileHammeringIfOnTopOfIt() { return __mut1 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.PreventsTileHammeringIfOnTopOfIt); }
		public static global::Terraria.ID.TileID.TileMutationSet get_CanPlaceNextToNonSolidTile() { return __mut2 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.CanPlaceNextToNonSolidTile); }
		public static global::Terraria.ID.TileID.TileMutationSet get_CanBeClearedDuringOreRunner() { return __mut3 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.CanBeClearedDuringOreRunner); }
		public static global::Terraria.ID.TileID.TileMutationSet get_AvoidedByMeteorLanding() { return __mut4 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.AvoidedByMeteorLanding); }
		public static global::Terraria.ID.TileID.TileMutationSet get_IgnoredByGrowingSaplings() { return __mut5 ??= new global::Terraria.ID.TileID.TileMutationSet(tml::Terraria.ID.TileID.Sets.IgnoredByGrowingSaplings); }
		public static global::System.Boolean[] get_TreeSapling() { return default!; }
		public static global::System.Int32[] get_OpenDoorID() { return default!; }
		public static global::System.Int32[] get_CloseDoorID() { return default!; }
		public static global::System.Boolean[] get_IsValidSpawnPoint() { return default!; }
		public static ref global::Terraria.ID.SetFactory get_Factory() { __r1468646075 = new global::Terraria.ID.SetFactory(tml::Terraria.ID.TileID.Sets.Factory); return ref __r1468646075; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DontDrawTileSliced() { return ref __r412066779; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsATreeTrunk() { return ref __r1303143542; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_PreventsTileRemovalIfOnTopOfIt() { return ref __r449972625; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_PreventsTileReplaceIfOnTopOfIt() { return ref __r1298099338; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CommonSapling() { return ref __r13389461; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanBeDugByShovel() { return ref __r1110851770; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Paintings() { return ref __r1708848250; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DisableSmartCursor() { return ref __r967009169; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DisableSmartInteract() { return ref __r940515897; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanBeSatOnForNPCs() { return ref __r1128455096; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanBeSatOnForPlayers() { return ref __r2033762296; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanBeSleptIn() { return ref __r1828598331; }
		public static ref global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameNullable<global::System.Boolean>> get_DrawTileInSolidLayer() { return ref __r2042410451; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DoesntGetReplacedWithTileReplacement() { return ref __r107731671; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsVine() { return ref __r283829899; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Platforms() { return ref __r399733799; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ReplaceTileBreakUp() { return ref __r719761929; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ReplaceTileBreakDown() { return ref __r2106951594; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DrawsWalls() { return ref __r416560401; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_VineThreads() { return ref __r1892097850; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_HasSlopeFrames() { return ref __r170675950; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_SwaysInWindBasic() { return ref __r497566903; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_DrawFlipMode() { return ref __r1515944855; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_HasOutlines() { return ref __r1849623272; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Snow() { return ref __r2143462944; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Ices() { return ref __r398520924; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IcesSlush() { return ref __r1477173017; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IcesSnow() { return ref __r2081547121; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_GrassSpecial() { return ref __r804293488; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_GeneralPlacementTiles() { return ref __r1110775853; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BasicChest() { return ref __r1988407766; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BasicDresser() { return ref __r1875363013; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Corrupt() { return ref __r1871554160; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Crimson() { return ref __r824992223; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NotReallySolid() { return ref __r1740135108; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BlocksWaterDrawingBehindSelf() { return ref __r1239690678; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_TruncatesWalls() { return ref __r952441247; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NeedsGrassFraming() { return ref __r1590716256; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_NeedsGrassFramingDirt() { return ref __r894185382; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ChecksForMerge() { return ref __r1023900437; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_FramesOnKillWall() { return ref __r1200096281; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_AvoidedByNPCs() { return ref __r738782792; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_InteractableByNPCs() { return ref __r252444729; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_HousingWalls() { return ref __r14628906; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BreakableWhenPlacing() { return ref __r1210178534; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Suffocate() { return ref __r804139779; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Falling() { return ref __r2096489621; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BlockMergesWithMergeAllBlock() { return ref __r1679331470; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_OreMergesWithMud() { return ref __r555627406; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Ore() { return ref __r2061365685; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Torches() { return ref __r776901120; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAContainer() { return ref __r766170803; }
		private static global::Terraria.ID.SetFactory __r1468646075;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r412066779;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1303143542;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r449972625;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1298099338;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r13389461;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1110851770;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1708848250;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r967009169;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r940515897;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1128455096;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2033762296;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1828598331;
		private static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameNullable<global::System.Boolean>> __r2042410451;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r107731671;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r283829899;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r399733799;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r719761929;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2106951594;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r416560401;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1892097850;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r170675950;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r497566903;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1515944855;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1849623272;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2143462944;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r398520924;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1477173017;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2081547121;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r804293488;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1110775853;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1988407766;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1875363013;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1871554160;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r824992223;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1740135108;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1239690678;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r952441247;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1590716256;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r894185382;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1023900437;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1200096281;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r738782792;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r252444729;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r14628906;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1210178534;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r804139779;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2096489621;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1679331470;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r555627406;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2061365685;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r776901120;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r766170803;
	}
	public sealed unsafe class TileMutationSet {
		private readonly bool[] __a;
		public TileMutationSet(bool[] a) { __a = a; }
		public void set_Item(global::System.Int32 type, global::System.Boolean @value) { __a[type] = @value; }
	}
	public TileID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class ContentSamples {
	public sealed unsafe class ItemSamples {
		public ItemSamples() { }
		public global::Terraria.Item get_Item(global::System.Int32 type) {
			if (tml::Terraria.ID.ContentSamples.ItemsByType.TryGetValue(type, out var v)) return new global::Terraria.Item(v);
			return default!;
		}
		public global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Item sample) {
			if (tml::Terraria.ID.ContentSamples.ItemsByType.TryGetValue(type, out var v)) { sample = new global::Terraria.Item(v); return true; }
			sample = default!; return false;
		}
	}
	public sealed unsafe class ProjectileSamples {
		public ProjectileSamples() { }
		public global::System.Boolean TryGetValue(global::System.Int32 type, out global::Terraria.Projectile sample) {
			if (tml::Terraria.ID.ContentSamples.ProjectilesByType.TryGetValue(type, out var v)) { sample = new global::Terraria.Projectile(v); return true; }
			sample = default!; return false;
		}
	}
	public sealed unsafe class BestiaryRarityStars {
		public BestiaryRarityStars() { }
		public void set_Item(global::System.Int32 npcNetId, global::System.Int32 @value) { tml::Terraria.ID.ContentSamples.NpcBestiaryRarityStars[npcNetId] = @value; }
	}
	public unsafe class CreativeHelper {
		public enum ItemGroup : global::System.Int32 {
			Coin = 10,
			CraftingObjects = 11,
			Torches = 20,
			Glowsticks = 25,
			Wood = 30,
			Bombs = 40,
			LifePotions = 50,
			ManaPotions = 51,
			BuffPotion = 52,
			Flask = 53,
			Food = 54,
			Crates = 60,
			BossBags = 70,
			GoodieBags = 80,
			AlchemyPlants = 83,
			AlchemySeeds = 84,
			DyeMaterial = 87,
			BossItem = 90,
			EventItem = 91,
			ConsumableThatDoesNotDamage = 94,
			Solutions = 95,
			Ammo = 96,
			ConsumableThatDamages = 97,
			PlaceableObjects = 100,
			Blocks = 120,
			Wands = 130,
			Rope = 140,
			Walls = 150,
			Wiring = 200,
			Pickaxe = 500,
			Axe = 510,
			Hammer = 520,
			MeleeWeapon = 530,
			RangedWeapon = 540,
			MagicWeapon = 550,
			SummonWeapon = 560,
			Headgear = 600,
			Torso = 610,
			Pants = 620,
			Accessories = 630,
			Hook = 700,
			Mount = 710,
			Minecart = 720,
			VanityPet = 800,
			LightPet = 810,
			Golf = 900,
			BossSpawners = 901,
			Dye = 910,
			HairDye = 920,
			Paint = 930,
			FishingRods = 1000,
			FishingQuestFish = 1010,
			Fish = 1015,
			FishingBait = 1020,
			Critters = 1030,
			Keys = 2000,
			RemainingUseItems = 5000,
			Material = 10000,
			EverythingElse = 11000,
		}
	}
	public static global::Terraria.ID.ContentSamples.BestiaryRarityStars get_NpcBestiaryRarityStars() { return new global::Terraria.ID.ContentSamples.BestiaryRarityStars(); }
	private static global::Terraria.ID.ContentSamples.ItemSamples __itemsByType;
	private static global::Terraria.ID.ContentSamples.ProjectileSamples __projectilesByType;
	public static global::Terraria.ID.ContentSamples.ProjectileSamples get_ProjectilesByType() { return __projectilesByType ??= new global::Terraria.ID.ContentSamples.ProjectileSamples(); }
	public static global::Terraria.ID.ContentSamples.ItemSamples get_ItemsByType() { return __itemsByType ??= new global::Terraria.ID.ContentSamples.ItemSamples(); }
	public static ref global::BunnyLoader.Interop.GameObject get_NpcsByNetId() { return ref __r1504828905; }
	public static ref global::BunnyLoader.Interop.GameObject get_ItemsByType_() { if (__r1992786123.Pointer == global::System.IntPtr.Zero) __r1992786123 = new global::BunnyLoader.Interop.GameObject((global::System.IntPtr)1); return ref __r1992786123; }
	public static ref global::BunnyLoader.Interop.GameObject get_NpcBestiaryCreditIdsByNpcNetIds() {
		if (__r388553959.Pointer == global::System.IntPtr.Zero) __r388553959 = new global::BunnyLoader.Interop.GameObject(global::BunnyLoader.Interop.BridgeRuntime.Wrap(tml::Terraria.ID.ContentSamples.NpcBestiaryCreditIdsByNpcNetIds));
		return ref __r388553959;
	}
	private static global::BunnyLoader.Interop.GameObject __r1504828905;
	private static global::BunnyLoader.Interop.GameObject __r1992786123;
	private static global::BunnyLoader.Interop.GameObject __r388553959;
}
public unsafe struct NPCID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.NPCID __v;
	internal tml::Terraria.ID.NPCID __Tml => __v;
	public NPCID(tml::Terraria.ID.NPCID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class Sets {
		public unsafe struct NPCBestiaryDrawModifiers {
			private readonly tml::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers __v;
			internal tml::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers __Tml => __v;
			public NPCBestiaryDrawModifiers(tml::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers v) { this.__v = v; }
			public global::Microsoft.Xna.Framework.Vector2 Position;
			public global::BunnyLoader.Interop.GameNullable<global::System.Single> PortraitPositionXOverride;
			public global::BunnyLoader.Interop.GameNullable<global::System.Single> PortraitPositionYOverride;
			public global::System.Single Rotation;
			public global::System.Single Scale;
			public global::BunnyLoader.Interop.GameNullable<global::System.Single> PortraitScale;
			public global::System.Boolean Hide;
			public global::System.Boolean IsWet;
			public global::BunnyLoader.Interop.GameNullable<global::System.Int32> Frame;
			public global::BunnyLoader.Interop.GameNullable<global::System.Int32> Direction;
			public global::BunnyLoader.Interop.GameNullable<global::System.Int32> SpriteDirection;
			public global::System.Single Velocity;
			public global::BunnyLoader.Interop.GameString CustomTexturePath;
		}
		private static global::Terraria.ID.NPCID.BestiaryDrawOffsets __bestiaryDrawOffsets;
		public static global::Terraria.ID.NPCID.BestiaryDrawOffsets get_NPCBestiaryDrawOffset() { if (__bestiaryDrawOffsets == null) __bestiaryDrawOffsets = new global::Terraria.ID.NPCID.BestiaryDrawOffsets(); return __bestiaryDrawOffsets; }
		public static global::System.Boolean[] get_ActsLikeTownNPC() { return default!; }
		public static global::System.Boolean[] get_NoTownNPCHappiness() { return default!; }
		public static global::System.Boolean[] get_CannotSitOnFurniture() { return default!; }
		public static global::System.Boolean[] get_IsPetSmallForPetting() { return default!; }
		public static global::System.Int32[] get_PlayerDistanceWhilePetting() { return default!; }
		public static ref global::System.Boolean[] get_ImmuneToAllBuffs() { return ref __r1675638227; }
		public static ref global::System.Boolean[] get_ImmuneToRegularBuffs() { return ref tml::Terraria.ID.NPCID.Sets.ImmuneToRegularBuffs; }
		public static ref global::System.Nullable<global::System.Boolean>[][] get_SpecificDebuffImmunity() { return ref tml::Terraria.ID.NPCID.Sets.SpecificDebuffImmunity; }
		public static ref global::Terraria.ID.SetFactory get_Factory() { __r1139870521 = new global::Terraria.ID.SetFactory(tml::Terraria.ID.NPCID.Sets.Factory); return ref __r1139870521; }
		public static ref global::BunnyLoader.Interop.GameObject get_NormalGoldCritterBestiaryPriority() { return ref __r1367428502; }
		public static ref global::BunnyLoader.Interop.GameObject get_BossBestiaryPriority() { return ref __r172465431; }
		public static ref global::BunnyLoader.Interop.GameObject get_TownNPCBestiaryPriority() { return ref __r1162622027; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DontDoHardmodeScaling() { return ref __r109608953; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsTownPet() { return ref __r1321004061; }
		public static ref global::BunnyLoader.Interop.GameObject get_GoldCrittersCollection() { return ref __r2025713246; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CantTakeLunchMoney() { return ref __r1975577782; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_TrailingMode() { return ref __r729680658; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_UsesNewTargeting() { return ref __r2122958814; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_TakesDamageFromHostilesWithoutBeingFriendly() { return ref __r793675763; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NeedsExpertScaling() { return ref __r1292451181; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ProjectileNPC() { return ref __r148023327; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_TrailCacheLength() { return ref __r2070346772; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_MPAllowedEnemies() { return ref __r1058147762; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CountsAsCritter() { return ref __r854848780; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_HatOffsetY() { return ref __r1682507572; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_ExtraFramesCount() { return ref __r824089217; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_AttackFrameCount() { return ref __r1809227528; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_DangerDetectRange() { return ref __r1012187001; }
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __shimmerImmunity;
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ShimmerImmunity() { if (__shimmerImmunity.get_IsNull()) __shimmerImmunity = new global::BunnyLoader.Interop.GameArray<global::System.Boolean>(new bool[tml::Terraria.ModLoader.NPCLoader.NPCCount]); return ref __shimmerImmunity; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ShimmerTownTransform() { return ref __r768274606; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_AttackTime() { return ref __r125034350; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_AttackAverageChance() { return ref __r1356357243; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_AttackType() { return ref __r254300328; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Zombies() { return ref __r1446527831; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_BossHeadTextures() { return ref __r635806415; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_PositiveNPCTypesExcludedFromDeathTally() { return ref __r277227968; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ShouldBeCountedAsBossForBestiary() { return ref __r1900198509; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_MustAlwaysDraw() { return ref __r155275879; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_NPCFramingGroup() { return ref __r2019855270; }
		private static global::System.Boolean[] __r1675638227;
		private static global::Terraria.ID.SetFactory __r1139870521;
		private static global::BunnyLoader.Interop.GameObject __r1367428502;
		private static global::BunnyLoader.Interop.GameObject __r172465431;
		private static global::BunnyLoader.Interop.GameObject __r1162622027;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r109608953;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1321004061;
		private static global::BunnyLoader.Interop.GameObject __r2025713246;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1975577782;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r729680658;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2122958814;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r793675763;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1292451181;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r148023327;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r2070346772;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1058147762;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r854848780;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1682507572;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r824089217;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1809227528;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1012187001;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1642201729;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r768274606;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r125034350;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1356357243;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r254300328;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1446527831;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r635806415;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r277227968;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1900198509;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r155275879;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r2019855270;
	}
	public sealed unsafe class BestiaryDrawOffsets {
		public BestiaryDrawOffsets() { }
		public global::System.Boolean TryGetValue(global::System.Int32 npcNetId, out global::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers @value) { @value = default!; return default!; }
		public void set_Item(global::System.Int32 npcNetId, global::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers @value) { }
		public void Add(global::System.Int32 npcNetId, global::Terraria.ID.NPCID.Sets.NPCBestiaryDrawModifiers @value) { }
	}
	public NPCID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::ReLogic.Reflection.IdDictionary get_Search() { return ref __r515320153; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::ReLogic.Reflection.IdDictionary __r515320153;
}
public unsafe struct ProjectileID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.ProjectileID __v;
	internal tml::Terraria.ID.ProjectileID __Tml => __v;
	public ProjectileID(tml::Terraria.ID.ProjectileID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class Sets {
		public static global::System.Boolean[] get_DontAttachHideToAlpha() { return new bool[tml::Terraria.ModLoader.ProjectileLoader.ProjectileCount]; }
		public static ref global::Terraria.ID.SetFactory get_Factory() { __r302762045 = new global::Terraria.ID.SetFactory(tml::Terraria.ID.ProjectileID.Sets.Factory); return ref __r302762045; }
		public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.SettingsForCharacterPreview> get_CharacterPreviewAnimations() {
			if (__cpa.get_IsNull()) {
				var src = tml::Terraria.ID.ProjectileID.Sets.CharacterPreviewAnimations;
				var arr = new global::Terraria.DataStructures.SettingsForCharacterPreview[src.Length];
				for (int i = 0; i < src.Length; i++) arr[i] = new global::Terraria.DataStructures.SettingsForCharacterPreview(src[i]);
				__cpa = new global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.SettingsForCharacterPreview>(arr);
			}
			return ref __cpa;
		}
		private static global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.SettingsForCharacterPreview> __cpa;
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAWhip() { return ref __r261314864; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAComplexCollision() { return ref __r1915333001; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_SummonTagDamageMultiplier() { return ref __r1216182558; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_AllowsContactDamageFromJellyfish() { return ref __r166717867; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_RocketsSkipDamageForPlayers() { return ref __r629689811; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_YoyosLifeTimeMultiplier() { return ref __r86623599; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_YoyosMaximumRange() { return ref __r336308788; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_YoyosTopSpeed() { return ref __r1750977559; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAGolfBall() { return ref __r1295377085; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanDistortWater() { return ref __r1016153787; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_MinionShot() { return ref __r922720983; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_SentryShot() { return ref __r189776011; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_TrailingMode() { return ref __r348701496; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_TrailCacheLength() { return ref __r1580493794; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_LightPet() { return ref __r474311713; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CultistIsResistantTo() { return ref __r1114345940; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_MinionTargetingFeature() { return ref __r1687357810; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_MinionSacrificable() { return ref __r1800660947; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NoLiquidDistortion() { return ref __r300741466; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NoMeleeSpeedVelocityScaling() { return ref __r1335988391; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_DrawScreenCheckFluff() { return ref __r644529051; }
		public static global::Terraria.DataStructures.SettingsForCharacterPreview SimpleLoop(global::System.Int32 startFrame, global::System.Int32 frameCount, global::System.Int32 delayPerFrame, global::System.Boolean bounceLoop) { return new global::Terraria.DataStructures.SettingsForCharacterPreview(tml::Terraria.ID.ProjectileID.Sets.SimpleLoop(startFrame, frameCount, delayPerFrame, bounceLoop)); }
		private static global::Terraria.ID.SetFactory __r302762045;
		private static global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.SettingsForCharacterPreview> __r906671488;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r261314864;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1915333001;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1216182558;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r166717867;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r629689811;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r86623599;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r336308788;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1750977559;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1295377085;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1016153787;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r922720983;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r189776011;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r348701496;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1580493794;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r474311713;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1114345940;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1687357810;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1800660947;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r300741466;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1335988391;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r644529051;
	}
	public ProjectileID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class AmmoID {
	public static ref global::System.Int32 get_None() { return ref tml::Terraria.ID.AmmoID.None; }
	public static ref global::System.Int32 get_Gel() { return ref tml::Terraria.ID.AmmoID.Gel; }
	public static ref global::System.Int32 get_Arrow() { return ref tml::Terraria.ID.AmmoID.Arrow; }
	public static ref global::System.Int32 get_Coin() { return ref tml::Terraria.ID.AmmoID.Coin; }
	public static ref global::System.Int32 get_FallenStar() { return ref tml::Terraria.ID.AmmoID.FallenStar; }
	public static ref global::System.Int32 get_Bullet() { return ref tml::Terraria.ID.AmmoID.Bullet; }
	public static ref global::System.Int32 get_Sand() { return ref tml::Terraria.ID.AmmoID.Sand; }
	public static ref global::System.Int32 get_Dart() { return ref tml::Terraria.ID.AmmoID.Dart; }
	public static ref global::System.Int32 get_Rocket() { return ref tml::Terraria.ID.AmmoID.Rocket; }
	public static ref global::System.Int32 get_Solution() { return ref tml::Terraria.ID.AmmoID.Solution; }
	public static ref global::System.Int32 get_Flare() { return ref tml::Terraria.ID.AmmoID.Flare; }
	public static ref global::System.Int32 get_Snowball() { return ref tml::Terraria.ID.AmmoID.Snowball; }
	public static ref global::System.Int32 get_Stake() { return ref tml::Terraria.ID.AmmoID.Stake; }
}
public unsafe struct ItemID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.ItemID __v;
	internal tml::Terraria.ID.ItemID __Tml => __v;
	public ItemID(tml::Terraria.ID.ItemID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ItemID.Sets __v;
		internal tml::Terraria.ID.ItemID.Sets __Tml => __v;
		public Sets(tml::Terraria.ID.ItemID.Sets v) { this.__v = v; }
		public static readonly global::Terraria.ID.ContentTable<global::Terraria.ID.ItemID.Sets.SandgunAmmoInfo> SandgunAmmoProjectileData = new global::Terraria.ID.ContentTable<global::Terraria.ID.ItemID.Sets.SandgunAmmoInfo>((int i, global::Terraria.ID.ItemID.Sets.SandgunAmmoInfo v) => tml::Terraria.ID.ItemID.Sets.SandgunAmmoProjectileData[i] = v);
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public sealed unsafe class SandgunAmmoInfo : tml::Terraria.ID.ItemID.Sets.SandgunAmmoInfo {
			public SandgunAmmoInfo(global::System.Int32 ProjectileType, global::System.Int32 BonusDamage) : base((global::System.Int32)ProjectileType, (global::System.Int32)BonusDamage) { }
		}
		public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public static global::System.Boolean[] get_PreHardmodeLikeBossBag() { return default!; }
		public static global::System.Int32[] get_SortingPriorityBossSpawns() { return default!; }
		public static global::System.Boolean[] get_Spears() { return default!; }
		public static ref global::Terraria.ID.SetFactory get_Factory() { __r498465776 = new global::Terraria.ID.SetFactory(tml::Terraria.ID.ItemID.Sets.Factory); return ref __r498465776; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemsThatAllowRepeatedRightClick() { return ref __r740986740; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemsThatCountAsBombsForDemolitionistToSpawn() { return ref __r670297996; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemsThatShouldNotBeInInventory() { return ref __r392697761; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DrawUnsafeIndicator() { return ref __r1052988296; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_ShimmerTransformToItem() { return ref __r1599193319; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_ItemsForStuffCannon() { return ref __r1566237153; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanGetPrefixes() { return ref __r117356216; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_ToolTipDamageMultiplier() { return ref __r1410536714; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsFood() { return ref __r868142113; }
		public static ref global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>> get_FoodParticleColors() { if (__r585915168.get_Length() == 0) __r585915168 = new global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>>(new global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>[tml::Terraria.ModLoader.ItemLoader.ItemCount]); return ref __r585915168; }
		public static ref global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>> get_DrinkParticleColors() { if (__r1857332568.get_Length() == 0) __r1857332568 = new global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>>(new global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>[tml::Terraria.ModLoader.ItemLoader.ItemCount]); return ref __r1857332568; }
		public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.ID.ItemID.BannerEffect> get_BannerStrength() { return ref __r1527282997; }
		public static ref global::System.Int32 get_DefaultKillsForBannerNeeded() { return ref tml::Terraria.ID.ItemID.Sets.DefaultKillsForBannerNeeded; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_KillsToBanner() { return ref __r1454158961; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanFishInLava() { return ref __r1084358798; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsLavaBait() { return ref __r75923841; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsFishingCrate() { return ref __r1342938874; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsFishingCrateHardmode() { return ref __r365481702; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CanBePlacedOnWeaponRacks() { return ref __r954425634; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_CommonCoin() { return ref __r1390708399; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemIconPulse() { return ref __r1379556534; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_ItemNoGravity() { return ref __r1804846958; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_ExtractinatorMode() { return ref __r1253010346; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_StaffMinionSlotsRequired() { return ref __r674503610; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NebulaPickup() { return ref __r2021417409; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_AnimatesAsSoul() { return ref __r861582176; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_SortingPriorityMaterials() { return ref __r91171188; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_SortingPriorityExtractibles() { return ref __r1921363062; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_SortingPriorityTerraforming() { return ref __r2023707399; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_GamepadExtraRange() { return ref __r1122995708; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_GamepadWholeScreenUseRange() { return ref __r1065667083; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Single> get_BonusMeleeSpeedMultiplier() { return ref __r1110991006; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_GamepadSmartQuickReach() { return ref __r601834483; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Yoyo() { return ref __r211359288; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_LockOnIgnoresCollision() { return ref __r1955442652; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_SingleUseInGamepad() { return ref __r1145394373; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Torches() { return ref __r265435498; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_WaterTorches() { return ref __r1306589692; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_BossBag() { return ref __r1843312022; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsRangedSpecialistWeapon() { return ref __r1286172580; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::Terraria.ID.SetFactory __r498465776;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r740986740;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r670297996;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r392697761;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1052988296;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1599193319;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1566237153;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r117356216;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1410536714;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r868142113;
		private static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>> __r585915168;
		private static global::BunnyLoader.Interop.GameArray<global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.Color>> __r1857332568;
		private static global::BunnyLoader.Interop.GameArray<global::Terraria.ID.ItemID.BannerEffect> __r1527282997;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1454158961;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1084358798;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r75923841;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1342938874;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r365481702;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r954425634;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1390708399;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1379556534;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1804846958;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1253010346;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r674503610;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2021417409;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r861582176;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r91171188;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1921363062;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r2023707399;
		private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r1122995708;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1065667083;
		private static global::BunnyLoader.Interop.GameArray<global::System.Single> __r1110991006;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r601834483;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r211359288;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1955442652;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1145394373;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r265435498;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1306589692;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1843312022;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1286172580;
	}
	public unsafe struct BannerEffect {
		private readonly tml::Terraria.ID.ItemID.BannerEffect __v;
		internal tml::Terraria.ID.ItemID.BannerEffect __Tml => __v;
		public BannerEffect(tml::Terraria.ID.ItemID.BannerEffect v) { this.__v = v; }
		public global::Terraria.DataStructures.GameDifficultyData.LinearCurve DamageDealt;
		public global::Terraria.DataStructures.GameDifficultyData.LinearCurve DamageReceived;
		public global::System.Boolean Enabled;
	}
	public ItemID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::ReLogic.Reflection.IdDictionary get_Search() { return ref __r314526130; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::ReLogic.Reflection.IdDictionary __r314526130;
}
public unsafe struct SoundID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.SoundID __v;
	internal tml::Terraria.ID.SoundID __Tml => __v;
	public SoundID(tml::Terraria.ID.SoundID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SoundID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::Terraria.Audio.SoundStyle get_ShimmerWeak1() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_ForceRoarPitched() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_WormDig() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_ScaryScream() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie6() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie7() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie8() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie9() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie13() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie15() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie16() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie20() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie24() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie32() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie34() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie35() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie38() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie39() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie40() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie41() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie53() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie58() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie66() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie67() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie88() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie89() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie90() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie91() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie92() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie93() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie94() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie95() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie96() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie97() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie98() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie99() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie100() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie101() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie102() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie103() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie104() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie105() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie124() { return default!; }
	public static global::Terraria.Audio.SoundStyle get_Zombie125() { return default!; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit1() { return ref __r1274269359; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit2() { return ref __r2110804719; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit3() { return ref __r1539036451; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit4() { return ref __r1155910536; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit5() { return ref __r30155342; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit7() { return ref __r1704292796; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit8() { return ref __r932117796; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit9() { return ref __r176380338; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit11() { return ref __r1585145672; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit12() { return ref __r771357790; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit13() { return ref __r1788277607; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit14() { return ref __r1073969148; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit15() { return ref __r399428207; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit16() { return ref __r2143384051; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit17() { return ref __r2141637449; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit18() { return ref __r1024391844; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit19() { return ref __r164119667; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit20() { return ref __r1572059515; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit22() { return ref __r1167114485; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit23() { return ref __r2054576057; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit24() { return ref __r1373195789; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit25() { return ref __r245764292; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit30() { return ref __r902734555; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit33() { return ref __r1924073748; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit34() { return ref __r62208814; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit35() { return ref __r205741528; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit36() { return ref __r1623044345; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit38() { return ref __r1349384329; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit41() { return ref __r1073216624; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit42() { return ref __r1549955003; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit43() { return ref __r342694276; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit45() { return ref __r855160228; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit47() { return ref __r1088513230; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit49() { return ref __r409870634; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit50() { return ref __r1619399245; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit51() { return ref __r2079404917; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit52() { return ref __r336463871; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit53() { return ref __r131303953; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit54() { return ref __r827003192; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCHit56() { return ref __r563135065; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath1() { return ref __r1900940177; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath2() { return ref __r1765553599; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath5() { return ref __r1923052760; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath6() { return ref __r2133790299; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath7() { return ref __r447542321; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath9() { return ref __r966913123; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath10() { return ref __r1965060128; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath11() { return ref __r290808606; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath12() { return ref __r84240486; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath13() { return ref __r1177785743; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath14() { return ref __r371049814; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath15() { return ref __r567242665; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath17() { return ref __r2108157822; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath18() { return ref __r627314800; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath19() { return ref __r1003373904; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath20() { return ref __r1899188778; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath21() { return ref __r439913935; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath22() { return ref __r1833427593; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath23() { return ref __r1823387382; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath26() { return ref __r1106514757; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath27() { return ref __r2125639211; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath28() { return ref __r1999383982; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath35() { return ref __r569263402; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath36() { return ref __r2121022136; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath37() { return ref __r229911134; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath39() { return ref __r924351591; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath40() { return ref __r1697928275; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath43() { return ref __r127183175; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath44() { return ref __r525199125; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath46() { return ref __r685393939; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath50() { return ref __r1648898565; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath51() { return ref __r1249084947; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath52() { return ref __r1910279830; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath53() { return ref __r1609631967; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath54() { return ref __r1115543660; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath55() { return ref __r1266768748; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath60() { return ref __r1186537902; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath61() { return ref __r414653492; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_NPCDeath64() { return ref __r914444287; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item1() { return ref __r1879635393; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item2() { return ref __r271614480; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item3() { return ref __r1252049665; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item4() { return ref __r1394852517; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item5() { return ref __r639397057; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item6() { return ref __r693697581; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item7() { return ref __r1027779102; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item8() { return ref __r179337109; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item9() { return ref __r1180022383; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item10() { return ref __r755276754; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item11() { return ref __r383373123; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item12() { return ref __r830815952; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item13() { return ref __r780970331; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item14() { return ref __r1357560379; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item15() { return ref __r438560410; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item16() { return ref __r1545067698; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item17() { return ref __r2022658999; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item18() { return ref __r979219578; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item20() { return ref __r838055579; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item21() { return ref __r796430569; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item22() { return ref __r1213361359; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item23() { return ref __r1713624114; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item25() { return ref __r117178061; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item26() { return ref __r1083798280; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item27() { return ref __r1178472953; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item28() { return ref __r484800913; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item29() { return ref __r220544300; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item30() { return ref __r1874159667; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item31() { return ref __r1844588913; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item32() { return ref __r975330001; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item33() { return ref __r1470084625; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item34() { return ref __r1367040171; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item35() { return ref __r1384137860; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item36() { return ref __r352026548; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item38() { return ref __r746822051; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item39() { return ref __r1010070093; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item40() { return ref __r676762209; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item41() { return ref __r365793679; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item42() { return ref __r736053683; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item43() { return ref __r1910527949; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item44() { return ref __r2035156835; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item45() { return ref __r1405768566; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item46() { return ref __r782655066; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item47() { return ref __r157221597; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item48() { return ref __r1970204428; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item50() { return ref __r1567504091; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item52() { return ref __r1209932761; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item53() { return ref __r746878330; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item54() { return ref __r583108438; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item56() { return ref __r1684091561; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item57() { return ref __r781600693; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item58() { return ref __r840784927; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item60() { return ref __r2642930; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item61() { return ref __r79584682; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item62() { return ref __r2037990139; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item63() { return ref __r461985263; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item64() { return ref __r912890984; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item65() { return ref __r2012468270; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item66() { return ref __r1821574043; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item67() { return ref __r1625964581; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item68() { return ref __r965627305; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item69() { return ref __r2093293497; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item70() { return ref __r1984986576; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item71() { return ref __r1578955296; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item72() { return ref __r2109383454; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item73() { return ref __r1784598440; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item74() { return ref __r1821593471; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item75() { return ref __r290769512; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item76() { return ref __r397301149; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item77() { return ref __r950426950; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item78() { return ref __r1163429394; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item79() { return ref __r1242860841; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item80() { return ref __r1635805892; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item82() { return ref __r703297507; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item83() { return ref __r254667883; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item84() { return ref __r203708766; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item85() { return ref __r55690731; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item86() { return ref __r995807790; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item87() { return ref __r21781126; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item88() { return ref __r1947270409; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item89() { return ref __r415839251; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item90() { return ref __r764648909; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item91() { return ref __r1141134400; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item92() { return ref __r213569562; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item93() { return ref __r1631739985; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item94() { return ref __r2014547008; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item95() { return ref __r1539138465; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item96() { return ref __r661965378; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item97() { return ref __r275987899; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item100() { return ref __r220235467; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item101() { return ref __r459973649; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item102() { return ref __r660448233; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item103() { return ref __r871000047; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item104() { return ref __r379436841; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item105() { return ref __r836857544; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item106() { return ref __r1777703427; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item107() { return ref __r713313627; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item108() { return ref __r1036190583; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item109() { return ref __r1129169867; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item110() { return ref __r1624414498; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item111() { return ref __r982627978; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item113() { return ref __r288222967; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item114() { return ref __r1678138493; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item116() { return ref __r1883276327; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item117() { return ref __r1460210618; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item118() { return ref __r1154140361; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item120() { return ref __r1364537791; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item121() { return ref __r1327868204; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item122() { return ref __r552319700; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item124() { return ref __r1741581882; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item125() { return ref __r301829248; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item149() { return ref __r16598401; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item153() { return ref __r1632299596; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item154() { return ref __r510284029; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item155() { return ref __r482877196; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item156() { return ref __r447790987; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item158() { return ref __r152420926; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item160() { return ref __r1090201498; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item161() { return ref __r890742837; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item162() { return ref __r860659731; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item163() { return ref __r614423721; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item164() { return ref __r1839668665; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item165() { return ref __r1870166254; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item167() { return ref __r855149987; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item170() { return ref __r103208138; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item171() { return ref __r504358880; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item172() { return ref __r602389737; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_Item178() { return ref __r1609170120; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_LiquidsHoneyWater() { return ref __r1069199461; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BallistaTowerShot() { return ref __r854107321; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_ExplosiveTrapExplode() { return ref __r1443478601; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_FlameburstTowerShot() { return ref __r2081793607; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsyFireballShot() { return ref __r1746251209; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsyFireballImpact() { return ref __r1383415705; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsyFlameBreath() { return ref __r1571843118; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsyFlyingCircleAttack() { return ref __r1150238766; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsyScream() { return ref __r1600964785; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsySummon() { return ref __r1078229118; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_DarkMageCastHeal() { return ref __r1861783699; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_DarkMageHealImpact() { return ref __r1450880129; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_DarkMageSummonSkeleton() { return ref __r42578226; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_DrakinShot() { return ref __r2123437635; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_GoblinBomberThrow() { return ref __r1716203056; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_JavelinThrowersAttack() { return ref __r1446824162; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_KoboldExplosion() { return ref __r608046279; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_KoboldIgnite() { return ref __r943459058; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_KoboldFlyerChargeScream() { return ref __r555322721; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_KoboldFlyerHurt() { return ref __r157642839; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_LightningBugZap() { return ref __r1883807362; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_OgreSpit() { return ref __r443611081; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_SkeletonDeath() { return ref __r876687062; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_SkeletonHurt() { return ref __r1623087590; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_WitherBeastAuraPulse() { return ref __r1754296991; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_WitherBeastCrystalImpact() { return ref __r864112872; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_WitherBeastDeath() { return ref __r615811807; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_WyvernScream() { return ref __r1832145427; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_WyvernDiveDown() { return ref __r1120224416; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_EtherianPortalDryadTouch() { return ref __r812426821; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_EtherianPortalIdleLoop() { return ref __r475635064; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_EtherianPortalOpen() { return ref __r314548789; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_EtherianPortalSpawnEnemy() { return ref __r827465750; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_CrystalCartImpact() { return ref __r1417534780; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsysWrathShot() { return ref __r546282521; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_BetsysWrathImpact() { return ref __r265674387; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_GhastlyGlaivePierce() { return ref __r300050620; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_MonkStaffGroundImpact() { return ref __r784039203; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_MonkStaffSwing() { return ref __r2146435473; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_PhantomPhoenixShot() { return ref __r2067147450; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_SonicBoomBladeSlash() { return ref __r1597241397; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_SkyDragonsFuryShot() { return ref __r709599588; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DD2_SkyDragonsFurySwing() { return ref __r1817771352; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DeerclopsScream() { return ref __r241080607; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DeerclopsIceAttack() { return ref __r133414932; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DeerclopsRubbleAttack() { return ref __r834032473; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DeerclopsStep() { return ref __r1856950360; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_GlommerBounce() { return ref __r889398579; }
	public static ref global::Terraria.Audio.LegacySoundStyle get_DSTMaleHurt() { return ref __r279450852; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.Audio.LegacySoundStyle __r1274269359;
	private static global::Terraria.Audio.LegacySoundStyle __r2110804719;
	private static global::Terraria.Audio.LegacySoundStyle __r1539036451;
	private static global::Terraria.Audio.LegacySoundStyle __r1155910536;
	private static global::Terraria.Audio.LegacySoundStyle __r30155342;
	private static global::Terraria.Audio.LegacySoundStyle __r1704292796;
	private static global::Terraria.Audio.LegacySoundStyle __r932117796;
	private static global::Terraria.Audio.LegacySoundStyle __r176380338;
	private static global::Terraria.Audio.LegacySoundStyle __r1585145672;
	private static global::Terraria.Audio.LegacySoundStyle __r771357790;
	private static global::Terraria.Audio.LegacySoundStyle __r1788277607;
	private static global::Terraria.Audio.LegacySoundStyle __r1073969148;
	private static global::Terraria.Audio.LegacySoundStyle __r399428207;
	private static global::Terraria.Audio.LegacySoundStyle __r2143384051;
	private static global::Terraria.Audio.LegacySoundStyle __r2141637449;
	private static global::Terraria.Audio.LegacySoundStyle __r1024391844;
	private static global::Terraria.Audio.LegacySoundStyle __r164119667;
	private static global::Terraria.Audio.LegacySoundStyle __r1572059515;
	private static global::Terraria.Audio.LegacySoundStyle __r1167114485;
	private static global::Terraria.Audio.LegacySoundStyle __r2054576057;
	private static global::Terraria.Audio.LegacySoundStyle __r1373195789;
	private static global::Terraria.Audio.LegacySoundStyle __r245764292;
	private static global::Terraria.Audio.LegacySoundStyle __r902734555;
	private static global::Terraria.Audio.LegacySoundStyle __r1924073748;
	private static global::Terraria.Audio.LegacySoundStyle __r62208814;
	private static global::Terraria.Audio.LegacySoundStyle __r205741528;
	private static global::Terraria.Audio.LegacySoundStyle __r1623044345;
	private static global::Terraria.Audio.LegacySoundStyle __r1349384329;
	private static global::Terraria.Audio.LegacySoundStyle __r1073216624;
	private static global::Terraria.Audio.LegacySoundStyle __r1549955003;
	private static global::Terraria.Audio.LegacySoundStyle __r342694276;
	private static global::Terraria.Audio.LegacySoundStyle __r855160228;
	private static global::Terraria.Audio.LegacySoundStyle __r1088513230;
	private static global::Terraria.Audio.LegacySoundStyle __r409870634;
	private static global::Terraria.Audio.LegacySoundStyle __r1619399245;
	private static global::Terraria.Audio.LegacySoundStyle __r2079404917;
	private static global::Terraria.Audio.LegacySoundStyle __r336463871;
	private static global::Terraria.Audio.LegacySoundStyle __r131303953;
	private static global::Terraria.Audio.LegacySoundStyle __r827003192;
	private static global::Terraria.Audio.LegacySoundStyle __r563135065;
	private static global::Terraria.Audio.LegacySoundStyle __r1900940177;
	private static global::Terraria.Audio.LegacySoundStyle __r1765553599;
	private static global::Terraria.Audio.LegacySoundStyle __r1923052760;
	private static global::Terraria.Audio.LegacySoundStyle __r2133790299;
	private static global::Terraria.Audio.LegacySoundStyle __r447542321;
	private static global::Terraria.Audio.LegacySoundStyle __r966913123;
	private static global::Terraria.Audio.LegacySoundStyle __r1965060128;
	private static global::Terraria.Audio.LegacySoundStyle __r290808606;
	private static global::Terraria.Audio.LegacySoundStyle __r84240486;
	private static global::Terraria.Audio.LegacySoundStyle __r1177785743;
	private static global::Terraria.Audio.LegacySoundStyle __r371049814;
	private static global::Terraria.Audio.LegacySoundStyle __r567242665;
	private static global::Terraria.Audio.LegacySoundStyle __r2108157822;
	private static global::Terraria.Audio.LegacySoundStyle __r627314800;
	private static global::Terraria.Audio.LegacySoundStyle __r1003373904;
	private static global::Terraria.Audio.LegacySoundStyle __r1899188778;
	private static global::Terraria.Audio.LegacySoundStyle __r439913935;
	private static global::Terraria.Audio.LegacySoundStyle __r1833427593;
	private static global::Terraria.Audio.LegacySoundStyle __r1823387382;
	private static global::Terraria.Audio.LegacySoundStyle __r1106514757;
	private static global::Terraria.Audio.LegacySoundStyle __r2125639211;
	private static global::Terraria.Audio.LegacySoundStyle __r1999383982;
	private static global::Terraria.Audio.LegacySoundStyle __r569263402;
	private static global::Terraria.Audio.LegacySoundStyle __r2121022136;
	private static global::Terraria.Audio.LegacySoundStyle __r229911134;
	private static global::Terraria.Audio.LegacySoundStyle __r924351591;
	private static global::Terraria.Audio.LegacySoundStyle __r1697928275;
	private static global::Terraria.Audio.LegacySoundStyle __r127183175;
	private static global::Terraria.Audio.LegacySoundStyle __r525199125;
	private static global::Terraria.Audio.LegacySoundStyle __r685393939;
	private static global::Terraria.Audio.LegacySoundStyle __r1648898565;
	private static global::Terraria.Audio.LegacySoundStyle __r1249084947;
	private static global::Terraria.Audio.LegacySoundStyle __r1910279830;
	private static global::Terraria.Audio.LegacySoundStyle __r1609631967;
	private static global::Terraria.Audio.LegacySoundStyle __r1115543660;
	private static global::Terraria.Audio.LegacySoundStyle __r1266768748;
	private static global::Terraria.Audio.LegacySoundStyle __r1186537902;
	private static global::Terraria.Audio.LegacySoundStyle __r414653492;
	private static global::Terraria.Audio.LegacySoundStyle __r914444287;
	private static global::Terraria.Audio.LegacySoundStyle __r1879635393;
	private static global::Terraria.Audio.LegacySoundStyle __r271614480;
	private static global::Terraria.Audio.LegacySoundStyle __r1252049665;
	private static global::Terraria.Audio.LegacySoundStyle __r1394852517;
	private static global::Terraria.Audio.LegacySoundStyle __r639397057;
	private static global::Terraria.Audio.LegacySoundStyle __r693697581;
	private static global::Terraria.Audio.LegacySoundStyle __r1027779102;
	private static global::Terraria.Audio.LegacySoundStyle __r179337109;
	private static global::Terraria.Audio.LegacySoundStyle __r1180022383;
	private static global::Terraria.Audio.LegacySoundStyle __r755276754;
	private static global::Terraria.Audio.LegacySoundStyle __r383373123;
	private static global::Terraria.Audio.LegacySoundStyle __r830815952;
	private static global::Terraria.Audio.LegacySoundStyle __r780970331;
	private static global::Terraria.Audio.LegacySoundStyle __r1357560379;
	private static global::Terraria.Audio.LegacySoundStyle __r438560410;
	private static global::Terraria.Audio.LegacySoundStyle __r1545067698;
	private static global::Terraria.Audio.LegacySoundStyle __r2022658999;
	private static global::Terraria.Audio.LegacySoundStyle __r979219578;
	private static global::Terraria.Audio.LegacySoundStyle __r838055579;
	private static global::Terraria.Audio.LegacySoundStyle __r796430569;
	private static global::Terraria.Audio.LegacySoundStyle __r1213361359;
	private static global::Terraria.Audio.LegacySoundStyle __r1713624114;
	private static global::Terraria.Audio.LegacySoundStyle __r117178061;
	private static global::Terraria.Audio.LegacySoundStyle __r1083798280;
	private static global::Terraria.Audio.LegacySoundStyle __r1178472953;
	private static global::Terraria.Audio.LegacySoundStyle __r484800913;
	private static global::Terraria.Audio.LegacySoundStyle __r220544300;
	private static global::Terraria.Audio.LegacySoundStyle __r1874159667;
	private static global::Terraria.Audio.LegacySoundStyle __r1844588913;
	private static global::Terraria.Audio.LegacySoundStyle __r975330001;
	private static global::Terraria.Audio.LegacySoundStyle __r1470084625;
	private static global::Terraria.Audio.LegacySoundStyle __r1367040171;
	private static global::Terraria.Audio.LegacySoundStyle __r1384137860;
	private static global::Terraria.Audio.LegacySoundStyle __r352026548;
	private static global::Terraria.Audio.LegacySoundStyle __r746822051;
	private static global::Terraria.Audio.LegacySoundStyle __r1010070093;
	private static global::Terraria.Audio.LegacySoundStyle __r676762209;
	private static global::Terraria.Audio.LegacySoundStyle __r365793679;
	private static global::Terraria.Audio.LegacySoundStyle __r736053683;
	private static global::Terraria.Audio.LegacySoundStyle __r1910527949;
	private static global::Terraria.Audio.LegacySoundStyle __r2035156835;
	private static global::Terraria.Audio.LegacySoundStyle __r1405768566;
	private static global::Terraria.Audio.LegacySoundStyle __r782655066;
	private static global::Terraria.Audio.LegacySoundStyle __r157221597;
	private static global::Terraria.Audio.LegacySoundStyle __r1970204428;
	private static global::Terraria.Audio.LegacySoundStyle __r1567504091;
	private static global::Terraria.Audio.LegacySoundStyle __r1209932761;
	private static global::Terraria.Audio.LegacySoundStyle __r746878330;
	private static global::Terraria.Audio.LegacySoundStyle __r583108438;
	private static global::Terraria.Audio.LegacySoundStyle __r1684091561;
	private static global::Terraria.Audio.LegacySoundStyle __r781600693;
	private static global::Terraria.Audio.LegacySoundStyle __r840784927;
	private static global::Terraria.Audio.LegacySoundStyle __r2642930;
	private static global::Terraria.Audio.LegacySoundStyle __r79584682;
	private static global::Terraria.Audio.LegacySoundStyle __r2037990139;
	private static global::Terraria.Audio.LegacySoundStyle __r461985263;
	private static global::Terraria.Audio.LegacySoundStyle __r912890984;
	private static global::Terraria.Audio.LegacySoundStyle __r2012468270;
	private static global::Terraria.Audio.LegacySoundStyle __r1821574043;
	private static global::Terraria.Audio.LegacySoundStyle __r1625964581;
	private static global::Terraria.Audio.LegacySoundStyle __r965627305;
	private static global::Terraria.Audio.LegacySoundStyle __r2093293497;
	private static global::Terraria.Audio.LegacySoundStyle __r1984986576;
	private static global::Terraria.Audio.LegacySoundStyle __r1578955296;
	private static global::Terraria.Audio.LegacySoundStyle __r2109383454;
	private static global::Terraria.Audio.LegacySoundStyle __r1784598440;
	private static global::Terraria.Audio.LegacySoundStyle __r1821593471;
	private static global::Terraria.Audio.LegacySoundStyle __r290769512;
	private static global::Terraria.Audio.LegacySoundStyle __r397301149;
	private static global::Terraria.Audio.LegacySoundStyle __r950426950;
	private static global::Terraria.Audio.LegacySoundStyle __r1163429394;
	private static global::Terraria.Audio.LegacySoundStyle __r1242860841;
	private static global::Terraria.Audio.LegacySoundStyle __r1635805892;
	private static global::Terraria.Audio.LegacySoundStyle __r703297507;
	private static global::Terraria.Audio.LegacySoundStyle __r254667883;
	private static global::Terraria.Audio.LegacySoundStyle __r203708766;
	private static global::Terraria.Audio.LegacySoundStyle __r55690731;
	private static global::Terraria.Audio.LegacySoundStyle __r995807790;
	private static global::Terraria.Audio.LegacySoundStyle __r21781126;
	private static global::Terraria.Audio.LegacySoundStyle __r1947270409;
	private static global::Terraria.Audio.LegacySoundStyle __r415839251;
	private static global::Terraria.Audio.LegacySoundStyle __r764648909;
	private static global::Terraria.Audio.LegacySoundStyle __r1141134400;
	private static global::Terraria.Audio.LegacySoundStyle __r213569562;
	private static global::Terraria.Audio.LegacySoundStyle __r1631739985;
	private static global::Terraria.Audio.LegacySoundStyle __r2014547008;
	private static global::Terraria.Audio.LegacySoundStyle __r1539138465;
	private static global::Terraria.Audio.LegacySoundStyle __r661965378;
	private static global::Terraria.Audio.LegacySoundStyle __r275987899;
	private static global::Terraria.Audio.LegacySoundStyle __r220235467;
	private static global::Terraria.Audio.LegacySoundStyle __r459973649;
	private static global::Terraria.Audio.LegacySoundStyle __r660448233;
	private static global::Terraria.Audio.LegacySoundStyle __r871000047;
	private static global::Terraria.Audio.LegacySoundStyle __r379436841;
	private static global::Terraria.Audio.LegacySoundStyle __r836857544;
	private static global::Terraria.Audio.LegacySoundStyle __r1777703427;
	private static global::Terraria.Audio.LegacySoundStyle __r713313627;
	private static global::Terraria.Audio.LegacySoundStyle __r1036190583;
	private static global::Terraria.Audio.LegacySoundStyle __r1129169867;
	private static global::Terraria.Audio.LegacySoundStyle __r1624414498;
	private static global::Terraria.Audio.LegacySoundStyle __r982627978;
	private static global::Terraria.Audio.LegacySoundStyle __r288222967;
	private static global::Terraria.Audio.LegacySoundStyle __r1678138493;
	private static global::Terraria.Audio.LegacySoundStyle __r1883276327;
	private static global::Terraria.Audio.LegacySoundStyle __r1460210618;
	private static global::Terraria.Audio.LegacySoundStyle __r1154140361;
	private static global::Terraria.Audio.LegacySoundStyle __r1364537791;
	private static global::Terraria.Audio.LegacySoundStyle __r1327868204;
	private static global::Terraria.Audio.LegacySoundStyle __r552319700;
	private static global::Terraria.Audio.LegacySoundStyle __r1741581882;
	private static global::Terraria.Audio.LegacySoundStyle __r301829248;
	private static global::Terraria.Audio.LegacySoundStyle __r16598401;
	private static global::Terraria.Audio.LegacySoundStyle __r1632299596;
	private static global::Terraria.Audio.LegacySoundStyle __r510284029;
	private static global::Terraria.Audio.LegacySoundStyle __r482877196;
	private static global::Terraria.Audio.LegacySoundStyle __r447790987;
	private static global::Terraria.Audio.LegacySoundStyle __r152420926;
	private static global::Terraria.Audio.LegacySoundStyle __r1090201498;
	private static global::Terraria.Audio.LegacySoundStyle __r890742837;
	private static global::Terraria.Audio.LegacySoundStyle __r860659731;
	private static global::Terraria.Audio.LegacySoundStyle __r614423721;
	private static global::Terraria.Audio.LegacySoundStyle __r1839668665;
	private static global::Terraria.Audio.LegacySoundStyle __r1870166254;
	private static global::Terraria.Audio.LegacySoundStyle __r855149987;
	private static global::Terraria.Audio.LegacySoundStyle __r103208138;
	private static global::Terraria.Audio.LegacySoundStyle __r504358880;
	private static global::Terraria.Audio.LegacySoundStyle __r602389737;
	private static global::Terraria.Audio.LegacySoundStyle __r1609170120;
	private static global::Terraria.Audio.LegacySoundStyle __r1069199461;
	private static global::Terraria.Audio.LegacySoundStyle __r854107321;
	private static global::Terraria.Audio.LegacySoundStyle __r1443478601;
	private static global::Terraria.Audio.LegacySoundStyle __r2081793607;
	private static global::Terraria.Audio.LegacySoundStyle __r1746251209;
	private static global::Terraria.Audio.LegacySoundStyle __r1383415705;
	private static global::Terraria.Audio.LegacySoundStyle __r1571843118;
	private static global::Terraria.Audio.LegacySoundStyle __r1150238766;
	private static global::Terraria.Audio.LegacySoundStyle __r1600964785;
	private static global::Terraria.Audio.LegacySoundStyle __r1078229118;
	private static global::Terraria.Audio.LegacySoundStyle __r1861783699;
	private static global::Terraria.Audio.LegacySoundStyle __r1450880129;
	private static global::Terraria.Audio.LegacySoundStyle __r42578226;
	private static global::Terraria.Audio.LegacySoundStyle __r2123437635;
	private static global::Terraria.Audio.LegacySoundStyle __r1716203056;
	private static global::Terraria.Audio.LegacySoundStyle __r1446824162;
	private static global::Terraria.Audio.LegacySoundStyle __r608046279;
	private static global::Terraria.Audio.LegacySoundStyle __r943459058;
	private static global::Terraria.Audio.LegacySoundStyle __r555322721;
	private static global::Terraria.Audio.LegacySoundStyle __r157642839;
	private static global::Terraria.Audio.LegacySoundStyle __r1883807362;
	private static global::Terraria.Audio.LegacySoundStyle __r443611081;
	private static global::Terraria.Audio.LegacySoundStyle __r876687062;
	private static global::Terraria.Audio.LegacySoundStyle __r1623087590;
	private static global::Terraria.Audio.LegacySoundStyle __r1754296991;
	private static global::Terraria.Audio.LegacySoundStyle __r864112872;
	private static global::Terraria.Audio.LegacySoundStyle __r615811807;
	private static global::Terraria.Audio.LegacySoundStyle __r1832145427;
	private static global::Terraria.Audio.LegacySoundStyle __r1120224416;
	private static global::Terraria.Audio.LegacySoundStyle __r812426821;
	private static global::Terraria.Audio.LegacySoundStyle __r475635064;
	private static global::Terraria.Audio.LegacySoundStyle __r314548789;
	private static global::Terraria.Audio.LegacySoundStyle __r827465750;
	private static global::Terraria.Audio.LegacySoundStyle __r1417534780;
	private static global::Terraria.Audio.LegacySoundStyle __r546282521;
	private static global::Terraria.Audio.LegacySoundStyle __r265674387;
	private static global::Terraria.Audio.LegacySoundStyle __r300050620;
	private static global::Terraria.Audio.LegacySoundStyle __r784039203;
	private static global::Terraria.Audio.LegacySoundStyle __r2146435473;
	private static global::Terraria.Audio.LegacySoundStyle __r2067147450;
	private static global::Terraria.Audio.LegacySoundStyle __r1597241397;
	private static global::Terraria.Audio.LegacySoundStyle __r709599588;
	private static global::Terraria.Audio.LegacySoundStyle __r1817771352;
	private static global::Terraria.Audio.LegacySoundStyle __r241080607;
	private static global::Terraria.Audio.LegacySoundStyle __r133414932;
	private static global::Terraria.Audio.LegacySoundStyle __r834032473;
	private static global::Terraria.Audio.LegacySoundStyle __r1856950360;
	private static global::Terraria.Audio.LegacySoundStyle __r889398579;
	private static global::Terraria.Audio.LegacySoundStyle __r279450852;
}
public unsafe struct WallID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.WallID __v;
	internal tml::Terraria.ID.WallID __Tml => __v;
	public WallID(tml::Terraria.ID.WallID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe class Sets {
		public unsafe class Conversion {
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Grass() { return ref __r1957298111; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Stone() { return ref __r1773703162; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Dirt() { return ref __r1280658617; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Snow() { return ref __r2060087252; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Ice() { return ref __r777923197; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Sandstone() { return ref __r491928902; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_HardenedSand() { return ref __r892383680; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1957298111;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1773703162;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1280658617;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2060087252;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r777923197;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r491928902;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r892383680;
		}
	}
	public WallID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::System.UInt16 get_Count() { return ref __r1844200767; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.UInt16 __r1844200767;
}
public enum TileChangeType : global::System.Byte {
	None = 0,
	LavaWater = 1,
	HoneyWater = 2,
	HoneyLava = 3,
	ShimmerWater = 4,
	ShimmerLava = 5,
	ShimmerHoney = 6,
}
public unsafe class Colors {
	public static global::Microsoft.Xna.Framework.Graphics.Color AlphaDarken(global::Microsoft.Xna.Framework.Graphics.Color input) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color GetSelectionGlowColor(global::System.Boolean isTileSelected, global::System.Int32 averageTileLighting) { return default!; }
}
public sealed unsafe class ContentTable<T0> where T0 : class {
	private readonly global::System.Collections.Generic.Dictionary<int, T0> values = new global::System.Collections.Generic.Dictionary<int, T0>();
	private readonly global::System.Action<int, T0> onWrite;
	public ContentTable() { }
	public ContentTable(global::System.Action<int, T0> onWrite) { this.onWrite = onWrite; }
	public T0 get_Item(global::System.Int32 type) { T0 v; return values.TryGetValue(type, out v) ? v : null; }
	public void set_Item(global::System.Int32 type, T0 @value) { if (@value == null) values.Remove(type); else values[type] = @value; onWrite?.Invoke(type, @value); }
}
public sealed unsafe class ContentIntTable {
	private readonly global::System.Collections.Generic.Dictionary<int, int> values = new global::System.Collections.Generic.Dictionary<int, int>();
	private readonly global::System.Action<int, int> onWrite;
	public ContentIntTable() { }
	public ContentIntTable(global::System.Action<int, int> onWrite) { this.onWrite = onWrite; }
	public int get_Item(global::System.Int32 type) { int v; return values.TryGetValue(type, out v) ? v : 0; }
	public void set_Item(global::System.Int32 type, global::System.Int32 @value) { values[type] = @value; onWrite?.Invoke(type, @value); }
}
public unsafe struct BuffID : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.BuffID __v;
	internal tml::Terraria.ID.BuffID __Tml => __v;
	public BuffID(tml::Terraria.ID.BuffID v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.BuffID.Sets __v;
		internal tml::Terraria.ID.BuffID.Sets __Tml => __v;
		public Sets(tml::Terraria.ID.BuffID.Sets v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_LongerExpertDebuff() { return ref __r103583386; }
		public static ref global::System.Boolean[] get_IsATagBuff() { return ref tml::Terraria.ID.BuffID.Sets.IsATagBuff; }
		public static ref global::System.Collections.Generic.List<global::System.Int32>[] get_GrantImmunityWith() { return ref tml::Terraria.ID.BuffID.Sets.GrantImmunityWith; }
		public static ref global::Terraria.ID.SetFactory get_Factory() { __r939382431 = new global::Terraria.ID.SetFactory(tml::Terraria.ID.BuffID.Sets.Factory); return ref __r939382431; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsWellFed() { return ref __r462224372; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_TimeLeftDoesNotDecrease() { return ref __r342972181; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_IsAFlaskBuff() { return ref __r359444432; }
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_NurseCannotRemoveDebuff() { return ref __r1763530007; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r103583386;
		private static global::Terraria.ID.SetFactory __r939382431;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r462224372;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r342972181;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r359444432;
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1763530007;
	}
	public BuffID(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::ReLogic.Reflection.IdDictionary get_Search() { return ref __r826112357; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::ReLogic.Reflection.IdDictionary __r826112357;
}
public unsafe struct RecipeGroups : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.RecipeGroups __v;
	internal tml::Terraria.ID.RecipeGroups __Tml => __v;
	public RecipeGroups(tml::Terraria.ID.RecipeGroups v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public RecipeGroups(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Terraria.RecipeGroup get_Fireflies() { return ref __r1056345783; }
	public static ref global::Terraria.RecipeGroup get_Fruit() { return ref __r1909682362; }
	public static ref global::Terraria.RecipeGroup get_Wood() { return ref __r645748942; }
	public static ref global::Terraria.RecipeGroup get_Sand() { return ref __r1040635530; }
	public static ref global::Terraria.RecipeGroup get_IronBar() { return ref __r798579957; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.RecipeGroup __r1056345783;
	private static global::Terraria.RecipeGroup __r1909682362;
	private static global::Terraria.RecipeGroup __r645748942;
	private static global::Terraria.RecipeGroup __r1040635530;
	private static global::Terraria.RecipeGroup __r798579957;
}
public unsafe struct SetFactory : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.SetFactory __v;
	internal tml::Terraria.ID.SetFactory __Tml => __v;
	public SetFactory(tml::Terraria.ID.SetFactory v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public sealed unsafe class NamedSetKey {
		private readonly tml::Terraria.ID.SetFactory.NamedSetKey __v;
		public NamedSetKey(tml::Terraria.ID.SetFactory.NamedSetKey v) { this.__v = v; }
		public global::Terraria.ID.SetFactory.NamedSetKey Description(global::System.String description) { return new global::Terraria.ID.SetFactory.NamedSetKey(__v.Description(description)); }
		public M0[] RegisterCustomSet<M0>(M0 defaultState, global::System.Object[] inputs) { return __v.RegisterCustomSet<M0>(defaultState, inputs); }
		public global::System.Int32[] RegisterIntSet(global::System.Int32 defaultState, global::System.Int32[] inputs) { return __v.RegisterIntSet(defaultState, inputs); }
		public global::System.Boolean[] RegisterBoolSet(global::System.Int32[] types) { return __v.RegisterBoolSet(types); }
	}
	public SetFactory(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.ID.SetFactory.NamedSetKey CreateNamedSet(global::System.String fullKey) { return new global::Terraria.ID.SetFactory.NamedSetKey(__v.CreateNamedSet(fullKey)); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}

public enum SlopeType : global::System.Int32 {
	Solid = 0,
	SlopeDownLeft = 1,
	SlopeDownRight = 2,
	SlopeUpLeft = 3,
	SlopeUpRight = 4,
}
public unsafe struct ArmorIDs : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ID.ArmorIDs __v;
	internal tml::Terraria.ID.ArmorIDs __Tml => __v;
	public ArmorIDs(tml::Terraria.ID.ArmorIDs v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct Head : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ArmorIDs.Head __v;
		internal tml::Terraria.ID.ArmorIDs.Head __Tml => __v;
		public Head(tml::Terraria.ID.ArmorIDs.Head v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
			private readonly tml::Terraria.ID.ArmorIDs.Head.Sets __v;
			internal tml::Terraria.ID.ArmorIDs.Head.Sets __Tml => __v;
			public Sets(tml::Terraria.ID.ArmorIDs.Head.Sets v) { this.__v = v; }
			public readonly global::System.IntPtr Pointer;
			public global::System.IntPtr get_Pointer() { return Pointer; }
			public sealed unsafe class DrawHeadSet {
				public DrawHeadSet() { }
				public void set_Item(global::System.Int32 head, global::System.Boolean @value) { }
			}
			public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
			public static global::System.Boolean[] get_DrawFullHair() { return default!; }
			public static global::System.Boolean[] get_DrawHatHair() { return default!; }
			public static global::Terraria.ID.ArmorIDs.Head.Sets.DrawHeadSet get_DrawHead() { return default!; }
			global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		}
		public Head(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct Body : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ArmorIDs.Body __v;
		internal tml::Terraria.ID.ArmorIDs.Body __Tml => __v;
		public Body(tml::Terraria.ID.ArmorIDs.Body v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
			private readonly tml::Terraria.ID.ArmorIDs.Body.Sets __v;
			internal tml::Terraria.ID.ArmorIDs.Body.Sets __Tml => __v;
			public Sets(tml::Terraria.ID.ArmorIDs.Body.Sets v) { this.__v = v; }
			public readonly global::System.IntPtr Pointer;
			public global::System.IntPtr get_Pointer() { return Pointer; }
			public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
			public static global::System.Boolean[] get_HidesTopSkin() { return default!; }
			public static global::System.Boolean[] get_HidesArms() { return default!; }
			global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		}
		public Body(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct Legs : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ArmorIDs.Legs __v;
		internal tml::Terraria.ID.ArmorIDs.Legs __Tml => __v;
		public Legs(tml::Terraria.ID.ArmorIDs.Legs v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
			private readonly tml::Terraria.ID.ArmorIDs.Legs.Sets __v;
			internal tml::Terraria.ID.ArmorIDs.Legs.Sets __Tml => __v;
			public Sets(tml::Terraria.ID.ArmorIDs.Legs.Sets v) { this.__v = v; }
			public readonly global::System.IntPtr Pointer;
			public global::System.IntPtr get_Pointer() { return Pointer; }
			public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
			public static global::System.Boolean[] get_HidesBottomSkin() { return default!; }
			public static global::System.Boolean[] get_OverridesLegs() { return default!; }
			global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
		}
		public Legs(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct Face : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ArmorIDs.Face __v;
		internal tml::Terraria.ID.ArmorIDs.Face __Tml => __v;
		public Face(tml::Terraria.ID.ArmorIDs.Face v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
			private readonly tml::Terraria.ID.ArmorIDs.Face.Sets __v;
			internal tml::Terraria.ID.ArmorIDs.Face.Sets __Tml => __v;
			public Sets(tml::Terraria.ID.ArmorIDs.Face.Sets v) { this.__v = v; }
			public readonly global::System.IntPtr Pointer;
			public global::System.IntPtr get_Pointer() { return Pointer; }
			public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_PreventHairDraw() { return ref __r1704960338; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_OverrideHelmet() { return ref __r1466888375; }
			public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_DrawInFaceUnderHairLayer() { return ref __r2024087782; }
			global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1704960338;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1466888375;
			private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r2024087782;
		}
		public Face(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public unsafe struct Wing : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.ID.ArmorIDs.Wing __v;
		internal tml::Terraria.ID.ArmorIDs.Wing __Tml => __v;
		public Wing(tml::Terraria.ID.ArmorIDs.Wing v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public unsafe struct Sets : global::BunnyLoader.Interop.IGameObject {
			private readonly tml::Terraria.ID.ArmorIDs.Wing.Sets __v;
			internal tml::Terraria.ID.ArmorIDs.Wing.Sets __Tml => __v;
			public Sets(tml::Terraria.ID.ArmorIDs.Wing.Sets v) { this.__v = v; }
			public readonly global::System.IntPtr Pointer;
			public global::System.IntPtr get_Pointer() { return Pointer; }
			public Sets(global::System.IntPtr pointer) { this.Pointer = pointer; }
			public static ref global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.WingStats> get_Stats() { return ref __r1727597320; }
			global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
			private static global::BunnyLoader.Interop.GameArray<global::Terraria.DataStructures.WingStats> __r1727597320;
		}
		public Wing(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public ArmorIDs(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class MountID {
	public unsafe class Sets {
		public static ref global::BunnyLoader.Interop.GameArray<global::System.Boolean> get_Cart() { return ref __r1386450674; }
		private static global::BunnyLoader.Interop.GameArray<global::System.Boolean> __r1386450674;
	}
}
}
