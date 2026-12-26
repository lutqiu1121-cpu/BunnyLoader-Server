#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Metadata {
public unsafe class TileMaterials {
	public static readonly global::System.Collections.Generic.Dictionary<global::System.String, global::Terraria.GameContent.Metadata.TileMaterial> _materialsByName = BuildMaterials();
	private static global::System.Collections.Generic.Dictionary<global::System.String, global::Terraria.GameContent.Metadata.TileMaterial> BuildMaterials() { var d = new global::System.Collections.Generic.Dictionary<global::System.String, global::Terraria.GameContent.Metadata.TileMaterial>(); foreach (var kv in tml::Terraria.GameContent.Metadata.TileMaterials._materialsByName) d[kv.Key] = new global::Terraria.GameContent.Metadata.TileMaterial(kv.Key); return d; }
	public static void SetForTileId(global::System.Int32 tileId, global::Terraria.GameContent.Metadata.TileMaterial material) { }
}
public sealed unsafe class TileMaterial : tml::Terraria.GameContent.Metadata.TileMaterial {
	public TileMaterial(global::System.String name) : base() { }
}
}
