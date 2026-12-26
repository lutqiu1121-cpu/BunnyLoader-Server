#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.ObjectInteractions {
public unsafe struct SmartInteractScanSettings {
	private readonly tml::Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings __v;
	internal tml::Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings __Tml => __v;
	public SmartInteractScanSettings(tml::Terraria.GameContent.ObjectInteractions.SmartInteractScanSettings v) { this.__v = v; }
	public global::Terraria.Player player;
	public global::System.Boolean DemandOnlyZeroDistanceTargets;
	public global::System.Boolean FullInteraction;
	public global::Microsoft.Xna.Framework.Vector2 mousevec;
	public global::System.Int32 LX;
	public global::System.Int32 HX;
	public global::System.Int32 LY;
	public global::System.Int32 HY;
}
}
