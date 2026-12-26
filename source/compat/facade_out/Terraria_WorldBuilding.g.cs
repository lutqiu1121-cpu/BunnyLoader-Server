#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.WorldBuilding {
public unsafe class GenVars {
	public static global::System.Int32 get_dungeonX() { return default!; }
	public static global::System.Int32 get_dungeonSide() { return default!; }
	public static global::System.Boolean TryGetGeneratedDungeonBounds(out global::Microsoft.Xna.Framework.Rectangle bounds, out global::BunnyLoader.Interop.GameArray<global::System.Boolean> roomWalls) { bounds = default!; roomWalls = default!; return default!; }
	public static ref global::Terraria.WorldBuilding.StructureMap get_structures() { return ref __r741469762; }
	public static ref global::System.Int32 get_copper() { return ref tml::Terraria.WorldBuilding.GenVars.copper; }
	public static ref global::System.Int32 get_iron() { return ref tml::Terraria.WorldBuilding.GenVars.iron; }
	public static ref global::System.Int32 get_gold() { return ref tml::Terraria.WorldBuilding.GenVars.gold; }
	public static ref global::System.Int32 get_silverBar() { return ref tml::Terraria.WorldBuilding.GenVars.silverBar; }
	public static ref global::System.Int32 get_goldBar() { return ref tml::Terraria.WorldBuilding.GenVars.goldBar; }
	public static ref global::System.Int32 get_waterLine() { return ref tml::Terraria.WorldBuilding.GenVars.waterLine; }
	public static ref global::System.Double get_worldSurfaceLow() { return ref tml::Terraria.WorldBuilding.GenVars.worldSurfaceLow; }
	public static ref global::System.Double get_worldSurface() { return ref tml::Terraria.WorldBuilding.GenVars.worldSurface; }
	public static ref global::System.Double get_rockLayer() { return ref tml::Terraria.WorldBuilding.GenVars.rockLayer; }
	public static ref global::System.Int32 get_snowOriginLeft() { return ref tml::Terraria.WorldBuilding.GenVars.snowOriginLeft; }
	public static ref global::System.Int32 get_snowOriginRight() { return ref tml::Terraria.WorldBuilding.GenVars.snowOriginRight; }
	public static ref global::Microsoft.Xna.Framework.Rectangle get_UndergroundDesertLocation() { return ref __r1976084712; }
	public static ref global::System.Int32 get_numLarva() { return ref tml::Terraria.WorldBuilding.GenVars.numLarva; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_larvaY() { return ref __r68983415; }
	public static ref global::BunnyLoader.Interop.GameArray<global::System.Int32> get_larvaX() { return ref __r880584931; }
	public static ref global::System.Int32 get_tLeft() { return ref tml::Terraria.WorldBuilding.GenVars.tLeft; }
	public static ref global::System.Int32 get_tRight() { return ref tml::Terraria.WorldBuilding.GenVars.tRight; }
	public static ref global::System.Int32 get_tTop() { return ref tml::Terraria.WorldBuilding.GenVars.tTop; }
	public static ref global::System.Int32 get_tBottom() { return ref tml::Terraria.WorldBuilding.GenVars.tBottom; }
	public static ref global::System.Int32 get_tRooms() { return ref tml::Terraria.WorldBuilding.GenVars.tRooms; }
	public static ref global::ReLogic.Utilities.Vector2D get_shimmerPosition() { return ref __r1087176733; }
	private static global::Terraria.WorldBuilding.StructureMap __r741469762;
	private static global::Microsoft.Xna.Framework.Rectangle __r1976084712;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r68983415;
	private static global::BunnyLoader.Interop.GameArray<global::System.Int32> __r880584931;
	private static global::ReLogic.Utilities.Vector2D __r1087176733;
}
public unsafe struct StructureMap : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldBuilding.StructureMap __v;
	internal tml::Terraria.WorldBuilding.StructureMap __Tml => __v;
	public StructureMap(tml::Terraria.WorldBuilding.StructureMap v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public StructureMap(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public void AddProtectedStructure(global::Microsoft.Xna.Framework.Rectangle area, global::System.Int32 padding) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class GenAction {
	public GenAction() { }
	public abstract global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args);
	protected global::System.Boolean UnitApply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	public global::Terraria.WorldBuilding.GenAction Output(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData data) { return default!; }
	internal virtual global::BunnyLoader.Interop.WorldBuilding.GenAction Native() { return default!; }
}
public unsafe struct WorldGenConfiguration : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldBuilding.WorldGenConfiguration __v;
	internal tml::Terraria.WorldBuilding.WorldGenConfiguration __Tml => __v;
	public WorldGenConfiguration(tml::Terraria.WorldBuilding.WorldGenConfiguration v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public WorldGenConfiguration(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public M0 CreateBiome<M0>() where M0 : global::Terraria.WorldBuilding.MicroBiome, new() { return default!; }
	public static global::Terraria.WorldBuilding.WorldGenConfiguration FromEmbeddedPath(global::System.String path) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class GenStructure {
	public GenStructure() { }
	public abstract global::System.Boolean Place(global::Microsoft.Xna.Framework.Point origin, global::BunnyLoader.Compatibility.WorldBuilding.StructureMap structures);
	public virtual global::System.Boolean Place(global::Microsoft.Xna.Framework.Point origin, global::BunnyLoader.Compatibility.WorldBuilding.StructureMap structures, global::Terraria.WorldBuilding.GenerationProgress progress) { return default!; }
}
public sealed unsafe class VineGrowthAction : global::Terraria.WorldBuilding.GenAction {
	public VineGrowthAction(global::System.Int32 minLength, global::System.Int32 maxLength, global::System.Int32 vineId) : base() { }
	public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
}
public abstract unsafe class MicroBiome : global::Terraria.WorldBuilding.GenStructure {
	public MicroBiome() : base() { }
}
public unsafe struct GenerationProgress : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldBuilding.GenerationProgress __v;
	internal tml::Terraria.WorldBuilding.GenerationProgress __Tml => __v;
	public GenerationProgress(tml::Terraria.WorldBuilding.GenerationProgress v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GenerationProgress(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void set_Message(global::System.String @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class GenPass : global::Terraria.WorldBuilding.GenBase, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public GenPass(global::System.String name, global::System.Double loadWeight) : base() { }
	public global::System.String get_Name() { return default!; }
	public void Disable() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct GenCondition : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.WorldBuilding.GenCondition __v;
	internal tml::Terraria.WorldBuilding.GenCondition __Tml => __v;
	public GenCondition(tml::Terraria.WorldBuilding.GenCondition v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GenCondition(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class GenBase : tml::Terraria.WorldBuilding.GenBase {
	public GenBase() : base() { }
}
}
