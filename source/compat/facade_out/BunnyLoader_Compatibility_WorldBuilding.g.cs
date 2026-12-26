#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.WorldBuilding {
public abstract unsafe class GenCondition {
	public GenCondition() { }
	protected abstract global::System.Boolean CheckValidity(global::System.Int32 x, global::System.Int32 y);
	public global::BunnyLoader.Compatibility.WorldBuilding.GenCondition Not() { return default!; }
	public global::BunnyLoader.Compatibility.WorldBuilding.GenCondition AreaOr(global::System.Int32 width, global::System.Int32 height) { return default!; }
	internal virtual global::Terraria.WorldBuilding.GenCondition Native() { return default!; }
}
public abstract unsafe class GenShape {
	public GenShape() { }
	public abstract global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action);
	protected global::System.Boolean UnitApply(global::Terraria.WorldBuilding.GenAction action, global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
}
public sealed unsafe class StructureMap : global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public StructureMap() { }
	public static global::BunnyLoader.Compatibility.WorldBuilding.StructureMap op_Implicit(global::Terraria.WorldBuilding.StructureMap @value) { return default!; }
	public static global::Terraria.WorldBuilding.StructureMap op_Implicit(global::BunnyLoader.Compatibility.WorldBuilding.StructureMap @value) { return default!; }
	public global::System.Boolean CanPlace(global::Microsoft.Xna.Framework.Rectangle area) { return default!; }
	public global::System.Boolean CanPlace(global::Microsoft.Xna.Framework.Rectangle area, global::System.Boolean[] validTiles, global::System.Int32 padding) { return default!; }
	public void AddStructure(global::Microsoft.Xna.Framework.Rectangle area) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class GenSearch {
}
public unsafe class Searches {
	public sealed unsafe class Down : global::BunnyLoader.Compatibility.WorldBuilding.GenSearch {
		public Down(global::System.Int32 maxDistance) : base() { }
	}
	public sealed unsafe class Up : global::BunnyLoader.Compatibility.WorldBuilding.GenSearch {
		public Up(global::System.Int32 maxDistance) : base() { }
	}
	public static global::BunnyLoader.Compatibility.WorldBuilding.GenSearch Chain(global::BunnyLoader.Compatibility.WorldBuilding.GenSearch search, global::BunnyLoader.Compatibility.WorldBuilding.GenCondition[] conditions) { return default!; }
}
public unsafe class Conditions {
	public sealed unsafe class IsSolid : global::BunnyLoader.Compatibility.WorldBuilding.NativeCondition {
		public IsSolid() : base() { }
		protected override global::System.Boolean CheckValidity(global::System.Int32 x, global::System.Int32 y) { return default!; }
	}
	public sealed unsafe class IsTile : global::BunnyLoader.Compatibility.WorldBuilding.NativeCondition {
		public IsTile(global::System.UInt16[] types) : base() { }
		protected override global::System.Boolean CheckValidity(global::System.Int32 x, global::System.Int32 y) { return default!; }
	}
}
public unsafe class WorldUtils {
	public static global::System.Boolean Gen(global::Microsoft.Xna.Framework.Point origin, global::BunnyLoader.Compatibility.WorldBuilding.GenShape shape, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	public static global::System.Boolean Find(global::Microsoft.Xna.Framework.Point origin, global::BunnyLoader.Compatibility.WorldBuilding.GenSearch search, out global::Microsoft.Xna.Framework.Point result) { result = default!; return default!; }
	public static void TileFrame(global::System.Int32 x, global::System.Int32 y, global::System.Boolean frameNeighbors) { }
}
public unsafe class Shapes {
	public sealed unsafe class Circle : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
		public Circle(global::System.Int32 radius) : base() { }
		public Circle(global::System.Int32 horizontalRadius, global::System.Int32 verticalRadius) : base() { }
		public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	}
	public sealed unsafe class Rectangle : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
		public Rectangle(global::Microsoft.Xna.Framework.Rectangle area) : base() { }
		public Rectangle(global::System.Int32 width, global::System.Int32 height) : base() { }
		public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	}
}
public unsafe class Actions {
	public sealed unsafe class ClearTile : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public ClearTile(global::System.Boolean frameNeighbors) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class ClearWall : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public ClearWall(global::System.Boolean frameNeighbors) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class RemoveWall : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public RemoveWall() : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class PlaceTile : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public PlaceTile(global::System.UInt16 type, global::System.Int32 style) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class PlaceWall : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public PlaceWall(global::System.UInt16 type, global::System.Boolean neighbors) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class SetTile : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public SetTile(global::System.UInt16 type, global::System.Boolean setSelfFrames, global::System.Boolean setNeighborFrames, global::System.Boolean clearTile) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class SetFrames : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public SetFrames(global::System.Boolean frameNeighbors) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class SetLiquid : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public SetLiquid(global::System.Int32 type, global::System.Byte @value) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class Smooth : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public Smooth(global::System.Boolean applyToNeighbors) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class Scanner : global::Terraria.WorldBuilding.GenAction {
		public Scanner(global::Terraria.Ref<global::System.Int32> count) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public static global::Terraria.WorldBuilding.GenAction Chain(global::Terraria.WorldBuilding.GenAction[] actions) { return default!; }
}
public sealed unsafe class ShapeData : global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public ShapeData() { }
	public ShapeData(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData original) { }
	public void Subtract(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData data, global::Microsoft.Xna.Framework.Point localOrigin, global::Microsoft.Xna.Framework.Point remoteOrigin) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class Modifiers {
	public sealed unsafe class Conditions : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public Conditions(global::BunnyLoader.Compatibility.WorldBuilding.GenCondition[] conditions) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class Blotches : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public Blotches(global::System.Int32 scale, global::System.Double chance) : base() { }
		public Blotches(global::System.Int32 xScale, global::System.Int32 yScale, global::System.Double chance) : base() { }
		public Blotches(global::System.Int32 leftScale, global::System.Int32 upScale, global::System.Int32 rightScale, global::System.Int32 downScale, global::System.Double chance) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class Expand : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public Expand(global::System.Int32 expansion) : base() { }
		public Expand(global::System.Int32 xExpansion, global::System.Int32 yExpansion) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class IsSolid : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public IsSolid() : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class IsTouchingAir : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public IsTouchingAir(global::System.Boolean useDiagonals) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class Offset : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public Offset(global::System.Int32 x, global::System.Int32 y) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class OnlyTiles : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public OnlyTiles(global::System.UInt16[] types) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class OnlyWalls : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public OnlyWalls(global::System.UInt16[] types) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class SkipTiles : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public SkipTiles(global::System.UInt16[] types) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
	public sealed unsafe class SkipWalls : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
		public SkipWalls(global::System.UInt16[] types) : base() { }
		public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
	}
}
public unsafe class ModShapes {
	public sealed unsafe class All : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
		public All(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData data) : base() { }
		public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	}
	public sealed unsafe class InnerOutline : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
		public InnerOutline(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData data, global::System.Boolean useDiagonals) : base() { }
		public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	}
	public sealed unsafe class OuterOutline : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
		public OuterOutline(global::BunnyLoader.Compatibility.WorldBuilding.ShapeData data, global::System.Boolean useDiagonals, global::System.Boolean useInterior) : base() { }
		public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
	}
}
public sealed unsafe class ShapeRoot : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
	public ShapeRoot(global::System.Double angle, global::System.Double distance, global::System.Double startingSize, global::System.Double endingSize) : base() { }
	public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
}
public sealed unsafe class ShapeBranch : global::BunnyLoader.Compatibility.WorldBuilding.NativeShape {
	public ShapeBranch(global::System.Double angle, global::System.Double distance) : base() { }
	public global::BunnyLoader.Compatibility.WorldBuilding.ShapeBranch OutputEndpoints(global::System.Collections.Generic.List<global::Microsoft.Xna.Framework.Point> output) { return default!; }
	public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
}
public sealed unsafe class ActionGrass : global::BunnyLoader.Compatibility.WorldBuilding.NativeAction {
	public ActionGrass() : base() { }
	public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
}
public unsafe class NativeCondition : global::BunnyLoader.Compatibility.WorldBuilding.GenCondition {
	public NativeCondition() : base() { }
	protected override global::System.Boolean CheckValidity(global::System.Int32 x, global::System.Int32 y) { return default!; }
}
public unsafe class NativeShape : global::BunnyLoader.Compatibility.WorldBuilding.GenShape {
	public NativeShape() : base() { }
	public override global::System.Boolean Perform(global::Microsoft.Xna.Framework.Point origin, global::Terraria.WorldBuilding.GenAction action) { return default!; }
}
public unsafe class NativeAction : global::Terraria.WorldBuilding.GenAction {
	public NativeAction() : base() { }
	public override global::System.Boolean Apply(global::Microsoft.Xna.Framework.Point origin, global::System.Int32 x, global::System.Int32 y, global::System.Object[] args) { return default!; }
}
}
