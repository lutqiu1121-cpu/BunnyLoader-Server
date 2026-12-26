#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Golf {
public unsafe class GolfHelper {
	public unsafe struct ClubProperties {
		private readonly tml::Terraria.GameContent.Golf.GolfHelper.ClubProperties __v;
		internal tml::Terraria.GameContent.Golf.GolfHelper.ClubProperties __Tml => __v;
		public ClubProperties(tml::Terraria.GameContent.Golf.GolfHelper.ClubProperties v) { this.__v = v; }
		public global::Microsoft.Xna.Framework.Vector2 MinimumStrength;
		public global::Microsoft.Xna.Framework.Vector2 MaximumStrength;
		public global::System.Single RoughLandResistance;
	}
}
}
