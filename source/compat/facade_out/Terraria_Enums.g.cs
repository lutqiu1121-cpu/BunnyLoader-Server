#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.Enums {
public enum LiquidPlacement : global::System.Int32 {
	Allowed = 0,
	NotAllowed = 1,
	OnlyInLiquid = 2,
	OnlyInFullLiquid = 3,
}
public enum TileObjectDirection : global::System.Int32 {
	None = 0,
	PlaceLeft = 1,
	PlaceRight = 2,
}
public enum AnchorType : global::System.Int32 {
	None = 0,
	SolidTile = 1,
	SolidWithTop = 2,
	Table = 4,
	SolidSide = 8,
	Tree = 16,
	AlternateTile = 32,
	EmptyTile = 64,
	SolidBottom = 128,
	Platform = 256,
	PlanterBox = 512,
	PlatformNonHammered = 1024,
	AllFlatHeight = 2048,
}
public enum TreeTypes : global::System.Int32 {
	None = 0,
	Forest = 1,
	Corrupt = 2,
	Mushroom = 3,
	Crimson = 4,
	Jungle = 5,
	Snow = 6,
	Hallowed = 7,
	Palm = 8,
	PalmCrimson = 9,
	PalmCorrupt = 10,
	PalmHallowed = 11,
	Ash = 12,
	Custom = 13,
}
public enum TileCuttingContext : global::System.Int32 {
	Unknown = 0,
	AttackMelee = 1,
	AttackProjectile = 2,
	TilePlacement = 3,
}
public enum NPCTargetType : global::System.Int32 {
	None = 0,
	Player = 1,
	NPC = 2,
	PlayerTankPet = 3,
}
public enum MoonPhase : global::System.Int32 {
	Full = 0,
	ThreeQuartersAtLeft = 1,
	HalfAtLeft = 2,
	QuarterAtLeft = 3,
	Empty = 4,
	QuarterAtRight = 5,
	HalfAtRight = 6,
	ThreeQuartersAtRight = 7,
}
public enum ItemRarityColor : global::System.Int32 {
	AmberMinus11 = -11,
	TrashMinus1 = -1,
	White0 = 0,
	Blue1 = 1,
	Green2 = 2,
	Orange3 = 3,
	LightRed4 = 4,
	Pink5 = 5,
	LightPurple6 = 6,
	Lime7 = 7,
	Yellow8 = 8,
	Cyan9 = 9,
	StrongRed10 = 10,
	Purple11 = 11,
}
}
