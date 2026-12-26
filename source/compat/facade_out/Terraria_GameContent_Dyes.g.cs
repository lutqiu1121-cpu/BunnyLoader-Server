#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.GameContent.Dyes {
public unsafe struct LegacyHairShaderData : global::BunnyLoader.Interop.IGameObject {
	private readonly tml::Terraria.GameContent.Dyes.LegacyHairShaderData __v;
	internal tml::Terraria.GameContent.Dyes.LegacyHairShaderData __Tml => __v;
	public LegacyHairShaderData(tml::Terraria.GameContent.Dyes.LegacyHairShaderData v) { this.__v = v; }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct ColorProcessingMethod : global::BunnyLoader.Interop.IGameObject {
		private readonly tml::Terraria.GameContent.Dyes.LegacyHairShaderData.ColorProcessingMethod __v;
		internal tml::Terraria.GameContent.Dyes.LegacyHairShaderData.ColorProcessingMethod __Tml => __v;
		public ColorProcessingMethod(tml::Terraria.GameContent.Dyes.LegacyHairShaderData.ColorProcessingMethod v) { this.__v = v; }
		public readonly global::System.IntPtr Pointer;
		public global::System.IntPtr get_Pointer() { return Pointer; }
		public ColorProcessingMethod(global::System.IntPtr pointer) { this.Pointer = pointer; }
		global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	}
	public LegacyHairShaderData(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Terraria.GameContent.Dyes.LegacyHairShaderData UseLegacyMethod(global::Terraria.GameContent.Dyes.HairColorMethod processor) { return default!; }
	public global::Terraria.GameContent.Dyes.LegacyHairShaderData UseLegacyMethod(global::Terraria.GameContent.Dyes.LegacyHairShaderData.ColorProcessingMethod colorProcessor) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe delegate global::Microsoft.Xna.Framework.Graphics.Color HairColorMethod(global::Terraria.Player player, global::Microsoft.Xna.Framework.Graphics.Color color, ref global::System.Boolean lighting);
}
