#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ObjectData {
public unsafe struct TileObjectData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.ObjectData.TileObjectData __v;
	internal tml::Terraria.ObjectData.TileObjectData __Tml => __v;
	public TileObjectData(tml::Terraria.ObjectData.TileObjectData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public TileObjectData(global::Terraria.ObjectData.TileObjectData copyFrom) { __v = new tml::Terraria.ObjectData.TileObjectData(copyFrom.__v); }
	public TileObjectData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Int32[] get_CoordinateHeights() { return __v.CoordinateHeights; }
	public global::System.Int32 get_CoordinateFullHeight() { return __v.CoordinateFullHeight; }
	public static void Edit(global::System.Action action) { }
	public void SetCoordinateHeights(global::System.Int32[] values) { __v.CoordinateHeights = values; }
	public void SetAnchorValidTiles(global::System.Int32[] values) { __v.AnchorValidTiles = values; }
	public void SetAnchorInvalidTiles(global::System.Int32[] values) { __v.AnchorInvalidTiles = values; }
	public void SetAnchorAlternateTiles(global::System.Int32[] values) { __v.AnchorAlternateTiles = values; }
	public static global::Terraria.DataStructures.Point16 TopLeft(global::System.Int32 i, global::System.Int32 j) { return default!; }
	public static global::System.Boolean IsTopLeft(global::Terraria.Tile tile) { return default!; }
	public static void GetTileInfo(global::Terraria.Tile tile, ref global::System.Int32 style, ref global::System.Int32 alternate) { }
	public global::System.Boolean get_IsNull() { return __v == null; }
	public static ref global::Terraria.ObjectData.TileObjectData get_newTile() { __r786671464 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.newTile); return ref __r786671464; }
	public static ref global::Terraria.ObjectData.TileObjectData get_newAlternate() { __r1074708077 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.newAlternate); return ref __r1074708077; }
	public static ref global::Terraria.ObjectData.TileObjectData get_StyleTorch() { __r1347365617 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.StyleTorch); return ref __r1347365617; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style4x2() { __r1572174856 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style4x2); return ref __r1572174856; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style2x2() { __r1039622873 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style2x2); return ref __r1039622873; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style1x2() { __r2020737705 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style1x2); return ref __r2020737705; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style1x1() { __r197064227 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style1x1); return ref __r197064227; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style2x1() { __r1398559098 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style2x1); return ref __r1398559098; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style6x3() { __r1274615566 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style6x3); return ref __r1274615566; }
	public static ref global::Terraria.ObjectData.TileObjectData get_StyleOnTable1x1() { __r1107765684 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.StyleOnTable1x1); return ref __r1107765684; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style1x2Top() { __r688399328 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style1x2Top); return ref __r688399328; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style1xX() { __r388323524 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style1xX); return ref __r388323524; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style2xX() { __r1325707208 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style2xX); return ref __r1325707208; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style3x2() { __r434235867 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style3x2); return ref __r434235867; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style3x3() { __r864384459 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style3x3); return ref __r864384459; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style3x4() { __r88078187 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style3x4); return ref __r88078187; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style5x4() { __r1745515539 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style5x4); return ref __r1745515539; }
	public static ref global::Terraria.ObjectData.TileObjectData get_Style3x3Wall() { __r757970526 = new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.Style3x3Wall); return ref __r757970526; }
	public void set_UsesCustomCanPlace(global::System.Boolean @value) { __v.UsesCustomCanPlace = @value; }
	public void set_AnchorTop(global::Terraria.DataStructures.AnchorData @value) { __v.AnchorTop = new tml::Terraria.DataStructures.AnchorData((tml::Terraria.Enums.AnchorType)(int)@value.type, @value.tileCount, @value.checkStart); }
	public void set_AnchorBottom(global::Terraria.DataStructures.AnchorData @value) { __v.AnchorBottom = new tml::Terraria.DataStructures.AnchorData((tml::Terraria.Enums.AnchorType)(int)@value.type, @value.tileCount, @value.checkStart); }
	public void set_AnchorLeft(global::Terraria.DataStructures.AnchorData @value) { __v.AnchorLeft = new tml::Terraria.DataStructures.AnchorData((tml::Terraria.Enums.AnchorType)(int)@value.type, @value.tileCount, @value.checkStart); }
	public void set_AnchorRight(global::Terraria.DataStructures.AnchorData @value) { __v.AnchorRight = new tml::Terraria.DataStructures.AnchorData((tml::Terraria.Enums.AnchorType)(int)@value.type, @value.tileCount, @value.checkStart); }
	public void set_AnchorWall(global::System.Boolean @value) { __v.AnchorWall = @value; }
	public global::BunnyLoader.Interop.GameArray<global::System.Int32> get_AnchorValidTiles() { return new global::BunnyLoader.Interop.GameArray<global::System.Int32>(__v.AnchorValidTiles); }
	public void set_WaterDeath(global::System.Boolean @value) { __v.WaterDeath = @value; }
	public void set_LavaDeath(global::System.Boolean @value) { __v.LavaDeath = @value; }
	public void set_WaterPlacement(global::Terraria.Enums.LiquidPlacement @value) { __v.WaterPlacement = (tml::Terraria.Enums.LiquidPlacement)(int)@value; }
	public void set_LavaPlacement(global::Terraria.Enums.LiquidPlacement @value) { __v.LavaPlacement = (tml::Terraria.Enums.LiquidPlacement)(int)@value; }
	public void set_HookCheckIfCanPlace(global::Terraria.DataStructures.PlacementHook @value) { }
	public void set_HookPostPlaceMyPlayer(global::Terraria.DataStructures.PlacementHook @value) { }
	public global::System.Int32 get_DrawYOffset() { return __v.DrawYOffset; }
	public void set_DrawYOffset(global::System.Int32 @value) { __v.DrawYOffset = @value; }
	public void set_DrawXOffset(global::System.Int32 @value) { __v.DrawXOffset = @value; }
	public void set_DrawFlipHorizontal(global::System.Boolean @value) { __v.DrawFlipHorizontal = @value; }
	public void set_StyleHorizontal(global::System.Boolean @value) { __v.StyleHorizontal = @value; }
	public void set_StyleWrapLimit(global::System.Int32 @value) { __v.StyleWrapLimit = @value; }
	public void set_StyleLineSkip(global::System.Int32 @value) { __v.StyleLineSkip = @value; }
	public global::System.Int32 get_StyleMultiplier() { return __v.StyleMultiplier; }
	public void set_StyleMultiplier(global::System.Int32 @value) { __v.StyleMultiplier = @value; }
	public global::System.Int32 get_Width() { return __v.Width; }
	public void set_Width(global::System.Int32 @value) { __v.Width = @value; }
	public global::System.Int32 get_Height() { return __v.Height; }
	public void set_Height(global::System.Int32 @value) { __v.Height = @value; }
	public void set_Origin(global::Terraria.DataStructures.Point16 @value) { __v.Origin = new tml::Terraria.DataStructures.Point16(@value.X, @value.Y); }
	public global::Terraria.Enums.TileObjectDirection get_Direction() { return (global::Terraria.Enums.TileObjectDirection)(int)__v.Direction; }
	public void set_Direction(global::Terraria.Enums.TileObjectDirection @value) { __v.Direction = (tml::Terraria.Enums.TileObjectDirection)(int)@value; }
	public global::System.Int32 get_RandomStyleRange() { return __v.RandomStyleRange; }
	public void set_RandomStyleRange(global::System.Int32 @value) { __v.RandomStyleRange = @value; }
	public void set_CoordinateWidth(global::System.Int32 @value) { __v.CoordinateWidth = @value; }
	public global::System.Int32 get_CoordinatePadding() { return __v.CoordinatePadding; }
	public void set_CoordinatePadding(global::System.Int32 @value) { __v.CoordinatePadding = @value; }
	public void CopyFrom(global::Terraria.ObjectData.TileObjectData copy) { __v.CopyFrom(copy.__v); }
	public static void addTile(global::System.Int32 tileType) { tml::Terraria.ObjectData.TileObjectData.addTile(tileType); return; }
	public static void addAlternate(global::System.Int32 baseStyle) { tml::Terraria.ObjectData.TileObjectData.addAlternate(baseStyle); return; }
	public static global::Terraria.ObjectData.TileObjectData GetTileData(global::System.Int32 type, global::System.Int32 style, global::System.Int32 alternate) { return new global::Terraria.ObjectData.TileObjectData(tml::Terraria.ObjectData.TileObjectData.GetTileData(type, style, alternate)); }
	public static global::Terraria.ObjectData.TileObjectData GetTileData(global::System.Int32 x, global::System.Int32 y, ref global::Terraria.TileData.TileDataPointers tileData) { return default!; }
	public static global::Terraria.ObjectData.TileObjectData GetTileData(global::Terraria.Tile getTile) { return default!; }
	public static global::System.Boolean CallPostPlacementPlayerHook(global::System.Int32 tileX, global::System.Int32 tileY, global::System.Int32 type, global::System.Int32 style, global::System.Int32 dir, global::System.Int32 alternate, global::Terraria.TileObject data) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Terraria.ObjectData.TileObjectData __r786671464;
	private static global::Terraria.ObjectData.TileObjectData __r1074708077;
	private static global::Terraria.ObjectData.TileObjectData __r1347365617;
	private static global::Terraria.ObjectData.TileObjectData __r1572174856;
	private static global::Terraria.ObjectData.TileObjectData __r1039622873;
	private static global::Terraria.ObjectData.TileObjectData __r2020737705;
	private static global::Terraria.ObjectData.TileObjectData __r197064227;
	private static global::Terraria.ObjectData.TileObjectData __r1398559098;
	private static global::Terraria.ObjectData.TileObjectData __r1274615566;
	private static global::Terraria.ObjectData.TileObjectData __r1107765684;
	private static global::Terraria.ObjectData.TileObjectData __r688399328;
	private static global::Terraria.ObjectData.TileObjectData __r388323524;
	private static global::Terraria.ObjectData.TileObjectData __r1325707208;
	private static global::Terraria.ObjectData.TileObjectData __r434235867;
	private static global::Terraria.ObjectData.TileObjectData __r864384459;
	private static global::Terraria.ObjectData.TileObjectData __r88078187;
	private static global::Terraria.ObjectData.TileObjectData __r1745515539;
	private static global::Terraria.ObjectData.TileObjectData __r757970526;
}
}
