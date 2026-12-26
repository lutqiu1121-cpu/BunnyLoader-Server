#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Microsoft.Xna.Framework.Graphics {
public unsafe struct Color {
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public global::System.Byte A;
	public global::System.Byte B;
	public global::System.Byte G;
	public global::System.Byte R;
	public Color(global::System.Int32 r, global::System.Int32 g, global::System.Int32 b) { }
	public Color(global::System.Int32 r, global::System.Int32 g, global::System.Int32 b, global::System.Int32 a) { }
	public Color(global::Microsoft.Xna.Framework.Vector3 color) { }
	public Color(global::Microsoft.Xna.Framework.Vector4 color) { }
	public Color(global::System.Single r, global::System.Single g, global::System.Single b) { }
	public Color(global::System.Single r, global::System.Single g, global::System.Single b, global::System.Single a) { }
	public static global::Microsoft.Xna.Framework.Graphics.Color op_Multiply(global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.Color color) { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Graphics.Color left, global::Microsoft.Xna.Framework.Graphics.Color right) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Graphics.Color left, global::Microsoft.Xna.Framework.Graphics.Color right) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color op_Multiply(global::Microsoft.Xna.Framework.Graphics.Color @value, global::System.Single scale) { return default!; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Transparent() { return ref __r1967659130; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_AliceBlue() { return ref __r57465029; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_AntiqueWhite() { return ref __r2142343984; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Aqua() { return ref __r231426719; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Aquamarine() { return ref __r235740100; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Beige() { return ref __r984552516; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Black() { return ref __r512877654; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Blue() { return ref __r1592249155; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_BlueViolet() { return ref __r380950969; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Brown() { return ref __r1850377195; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_CadetBlue() { return ref __r96442931; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Chartreuse() { return ref __r1030855766; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Chocolate() { return ref __r932395483; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Coral() { return ref __r774466139; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_CornflowerBlue() { return ref __r1544107258; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Crimson() { return ref __r1598600157; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Cyan() { return ref __r1602788166; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkBlue() { return ref __r1966453775; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkCyan() { return ref __r1369493970; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkGoldenrod() { return ref __r1770589498; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkGray() { return ref __r348451716; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkGreen() { return ref __r656028081; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkMagenta() { return ref __r1568640316; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkOliveGreen() { return ref __r1404584320; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkOrange() { return ref __r1700987349; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkOrchid() { return ref __r1064643898; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkRed() { return ref __r2043568899; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkSalmon() { return ref __r2057494235; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkSeaGreen() { return ref __r1909698999; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkSlateBlue() { return ref __r2057963330; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkSlateGray() { return ref __r444199808; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkTurquoise() { return ref __r1327539497; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DarkViolet() { return ref __r46986713; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DeepPink() { return ref __r669704295; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DeepSkyBlue() { return ref __r1577007813; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DimGray() { return ref __r216342266; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_DodgerBlue() { return ref __r1610288842; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Firebrick() { return ref __r827172189; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_ForestGreen() { return ref __r2007233105; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Fuchsia() { return ref __r153811138; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_GhostWhite() { return ref __r1205905127; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Gold() { return ref __r462370518; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Goldenrod() { return ref __r1269754212; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Gray() { return ref __r1882056745; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Green() { return ref __r1386378310; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_GreenYellow() { return ref __r571619554; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Honeydew() { return ref __r993043313; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_HotPink() { return ref __r2126023039; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_IndianRed() { return ref __r858297839; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Indigo() { return ref __r2082986114; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Khaki() { return ref __r691774895; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Lavender() { return ref __r1874954741; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LawnGreen() { return ref __r2031881597; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightBlue() { return ref __r698103893; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightCoral() { return ref __r1436479940; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightCyan() { return ref __r684537552; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightGoldenrodYellow() { return ref __r1976629908; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightGreen() { return ref __r2022560879; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightGray() { return ref __r1978313239; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightPink() { return ref __r576874391; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightSalmon() { return ref __r1282392964; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightSeaGreen() { return ref __r1606960656; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightSkyBlue() { return ref __r1070980263; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightSlateGray() { return ref __r2122147270; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightSteelBlue() { return ref __r787168493; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LightYellow() { return ref __r4545959; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Lime() { return ref __r1240449041; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_LimeGreen() { return ref __r1105993118; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Magenta() { return ref __r420352604; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Maroon() { return ref __r1095498991; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumAquamarine() { return ref __r31041267; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumBlue() { return ref __r885603669; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumOrchid() { return ref __r1459931207; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumPurple() { return ref __r395514453; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumSeaGreen() { return ref __r841910304; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumSlateBlue() { return ref __r1942340479; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumSpringGreen() { return ref __r377590856; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumTurquoise() { return ref __r168884748; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MediumVioletRed() { return ref __r264853975; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MidnightBlue() { return ref __r561007974; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MintCream() { return ref __r85867147; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_MistyRose() { return ref __r107331145; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_NavajoWhite() { return ref __r1600508407; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Navy() { return ref __r1275914443; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Olive() { return ref __r1353178593; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_OliveDrab() { return ref __r1001410537; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Orange() { return ref __r1859870269; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_OrangeRed() { return ref __r506792742; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Orchid() { return ref __r2004409644; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PaleGoldenrod() { return ref __r308906956; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PaleGreen() { return ref __r1537715350; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PaleTurquoise() { return ref __r1875338999; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PaleVioletRed() { return ref __r1130596166; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PeachPuff() { return ref __r528444895; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Peru() { return ref __r1844321423; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Pink() { return ref __r834258609; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Plum() { return ref __r2028029822; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_PowderBlue() { return ref __r2003733669; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Purple() { return ref __r2059205608; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Red() { return ref __r1528942272; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_RosyBrown() { return ref __r1211153587; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_RoyalBlue() { return ref __r250142029; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SaddleBrown() { return ref __r1777925184; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Salmon() { return ref __r881017917; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SandyBrown() { return ref __r372747118; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SeaGreen() { return ref __r1277391250; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SeaShell() { return ref __r1358655558; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Sienna() { return ref __r296708331; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Silver() { return ref __r411111972; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SkyBlue() { return ref __r1906243535; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SlateBlue() { return ref __r1934440751; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SlateGray() { return ref __r382454699; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SpringGreen() { return ref __r410752840; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_SteelBlue() { return ref __r1065970969; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Tan() { return ref __r73086196; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Teal() { return ref __r468020213; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Tomato() { return ref __r195574589; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Turquoise() { return ref __r102769986; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Violet() { return ref __r1403743885; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Wheat() { return ref __r1385900501; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_White() { return ref __r217965477; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_WhiteSmoke() { return ref __r242266595; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_Yellow() { return ref __r746093257; }
	public static ref global::Microsoft.Xna.Framework.Graphics.Color get_YellowGreen() { return ref __r1903886751; }
	public global::System.UInt32 get_PackedValue() { return default!; }
	public global::Microsoft.Xna.Framework.Vector4 ToVector4() { return default!; }
	public global::Microsoft.Xna.Framework.Vector3 ToVector3() { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.Color Lerp(global::Microsoft.Xna.Framework.Graphics.Color value1, global::Microsoft.Xna.Framework.Graphics.Color value2, global::System.Single amount) { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1967659130;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r57465029;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2142343984;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r231426719;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r235740100;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r984552516;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r512877654;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1592249155;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r380950969;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1850377195;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r96442931;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1030855766;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r932395483;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r774466139;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1544107258;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1598600157;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1602788166;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1966453775;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1369493970;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1770589498;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r348451716;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r656028081;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1568640316;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1404584320;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1700987349;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1064643898;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2043568899;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2057494235;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1909698999;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2057963330;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r444199808;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1327539497;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r46986713;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r669704295;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1577007813;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r216342266;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1610288842;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r827172189;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2007233105;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r153811138;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1205905127;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r462370518;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1269754212;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1882056745;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1386378310;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r571619554;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r993043313;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2126023039;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r858297839;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2082986114;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r691774895;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1874954741;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2031881597;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r698103893;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1436479940;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r684537552;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1976629908;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2022560879;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1978313239;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r576874391;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1282392964;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1606960656;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1070980263;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2122147270;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r787168493;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r4545959;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1240449041;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1105993118;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r420352604;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1095498991;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r31041267;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r885603669;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1459931207;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r395514453;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r841910304;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1942340479;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r377590856;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r168884748;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r264853975;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r561007974;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r85867147;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r107331145;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1600508407;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1275914443;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1353178593;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1001410537;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1859870269;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r506792742;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2004409644;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r308906956;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1537715350;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1875338999;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1130596166;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r528444895;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1844321423;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r834258609;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2028029822;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2003733669;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r2059205608;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1528942272;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1211153587;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r250142029;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1777925184;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r881017917;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r372747118;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1277391250;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1358655558;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r296708331;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r411111972;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1906243535;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1934440751;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r382454699;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r410752840;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1065970969;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r73086196;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r468020213;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r195574589;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r102769986;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1403743885;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1385900501;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r217965477;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r242266595;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r746093257;
	private static global::Microsoft.Xna.Framework.Graphics.Color __r1903886751;
}
public unsafe struct Texture2D : global::BunnyLoader.Interop.IGameObject, global::System.IEquatable<global::Microsoft.Xna.Framework.Graphics.Texture2D> {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Texture2D(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice graphicsDevice, global::System.Int32 width, global::System.Int32 height) { }
	public Texture2D(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice graphicsDevice, global::System.Int32 width, global::System.Int32 height, global::System.Boolean mipMap, global::Microsoft.Xna.Framework.Graphics.SurfaceFormat format) { }
	public Texture2D(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public bool Equals(global::Microsoft.Xna.Framework.Graphics.Texture2D other) { return Pointer == other.Pointer; }
	public void GetData(global::Microsoft.Xna.Framework.Graphics.Color[] data) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Graphics.Texture2D a, global::Microsoft.Xna.Framework.Graphics.Texture2D b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Graphics.Texture2D a, global::Microsoft.Xna.Framework.Graphics.Texture2D b) { return default!; }
	public ref global::System.Int32 get_Width() { return ref __r1200492978; }
	public ref global::System.Int32 get_Height() { return ref __r2006278057; }
	public ref global::TextureAtlasEntry get_PackedEntry() { return ref __r1987617952; }
	public ref global::BunnyLoader.Interop.GameObject get__unityRenderTexture() { return ref __r1810529335; }
	public ref global::BunnyLoader.Interop.GameObject get__unityTexture() { return ref __r1891191702; }
	public ref global::BunnyLoader.Interop.GameObject get__unityAlphaTexture() { return ref __r331498356; }
	public ref global::BunnyLoader.Interop.GameObject get__unityPalTexture() { return ref __r663533453; }
	public global::BunnyLoader.Interop.GameObject get_UnityBindTexture() { return default!; }
	public global::BunnyLoader.Interop.GameObject get_UnityAlphaTexture() { return default!; }
	public global::BunnyLoader.Interop.GameObject get_UnityPalTexture() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_Bounds() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::System.Int32 __r1200492978;
	private static global::System.Int32 __r2006278057;
	private static global::TextureAtlasEntry __r1987617952;
	private static global::BunnyLoader.Interop.GameObject __r1810529335;
	private static global::BunnyLoader.Interop.GameObject __r1891191702;
	private static global::BunnyLoader.Interop.GameObject __r331498356;
	private static global::BunnyLoader.Interop.GameObject __r663533453;
}
public enum SpriteEffects : global::System.Int32 {
	None = 0,
	FlipHorizontally = 1,
	FlipVertically = 2,
}
public unsafe struct SpriteBatch : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpriteBatch(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::System.Text.StringBuilder text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::System.Text.StringBuilder text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::ReLogic.Graphics.DynamicSpriteFont font, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Begin() { }
	public void Begin(global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::Microsoft.Xna.Framework.Graphics.BlendState blendState, global::Microsoft.Xna.Framework.Graphics.SamplerState samplerState, global::Microsoft.Xna.Framework.Graphics.DepthStencilState depthStencilState, global::Microsoft.Xna.Framework.Graphics.RasterizerState rasterizerState, global::Microsoft.Xna.Framework.Graphics.Effect effect, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Matrix> transformMatrix, global::System.Boolean defferedBatch) { }
	public global::Microsoft.Xna.Framework.Matrix get_transformMatrix() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.SamplerState GetBeginSamplerState() { return default!; }
	public void Begin(global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.BlendState> blendState, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.SamplerState> samplerState, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.DepthStencilState> depthStencilState, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.RasterizerState> rasterizerState, global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Effect> effect, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Matrix> transformMatrix, global::System.Boolean defferedBatch) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public ref global::Microsoft.Xna.Framework.Graphics.SpriteBatcher get__batcher() { return ref __r644243536; }
	public ref global::Microsoft.Xna.Framework.Graphics.SpriteSortMode get__sortMode() { return ref __r1255021954; }
	public ref global::Microsoft.Xna.Framework.Graphics.BlendState get__blendState() { return ref __r52953522; }
	public ref global::Microsoft.Xna.Framework.Graphics.DepthStencilState get__depthStencilState() { return ref __r1452650126; }
	public ref global::Microsoft.Xna.Framework.Graphics.RasterizerState get__rasterizerState() { return ref __r1105509832; }
	public ref global::Microsoft.Xna.Framework.Graphics.Effect get__effect() { return ref __r635481651; }
	public ref global::System.Boolean get__beginCalled() { return ref __r62542579; }
	public global::Microsoft.Xna.Framework.Graphics.GraphicsDevice get_GraphicsDevice() { return default!; }
	public void End() { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, ref global::Terraria.Graphics.VertexColors color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Terraria.Graphics.VertexColors color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Terraria.Graphics.VertexColors color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, ref global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, ref global::Terraria.Graphics.VertexColors color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, ref global::Microsoft.Xna.Framework.Rectangle srcRect, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, ref global::Terraria.Graphics.VertexColors color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Rectangle destinationRectangle, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Rectangle destinationRectangle, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, ref global::Terraria.Graphics.VertexColors color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, ref global::Terraria.Graphics.VertexColors color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Rectangle destinationRectangle, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Rectangle> sourceRectangle, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public void Draw(global::Microsoft.Xna.Framework.Graphics.Texture2D texture, global::Microsoft.Xna.Framework.Rectangle destinationRectangle, global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::BunnyLoader.Interop.GameObject text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::System.Single scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::System.String text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	public void DrawString(global::Microsoft.Xna.Framework.Graphics.SpriteFont spriteFont, global::BunnyLoader.Interop.GameObject text, global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::System.Single rotation, global::Microsoft.Xna.Framework.Vector2 origin, global::Microsoft.Xna.Framework.Vector2 scale, global::Microsoft.Xna.Framework.Graphics.SpriteEffects effects, global::System.Single layerDepth) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.SpriteBatcher __r644243536;
	private static global::Microsoft.Xna.Framework.Graphics.SpriteSortMode __r1255021954;
	private static global::Microsoft.Xna.Framework.Graphics.BlendState __r52953522;
	private static global::Microsoft.Xna.Framework.Graphics.DepthStencilState __r1452650126;
	private static global::Microsoft.Xna.Framework.Graphics.RasterizerState __r1105509832;
	private static global::Microsoft.Xna.Framework.Graphics.Effect __r635481651;
	private static global::System.Boolean __r62542579;
}
public unsafe struct Effect : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Effect(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice graphicsDevice, global::System.Byte[] effectCode) { }
	public Effect(global::Microsoft.Xna.Framework.Graphics.Effect cloneSource) { }
	public Effect(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.Effect Clone() { return default!; }
	public void Dispose() { }
	public void SetVectorArray(global::System.String name, global::System.ReadOnlySpan<global::Microsoft.Xna.Framework.Vector4> values) { }
	public void SetMaterialTexture(global::System.String name, global::Microsoft.Xna.Framework.Graphics.Texture2D @value) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectParameterCollection get_Parameters() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectTechnique get_CurrentTechnique() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct GraphicsDevice : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GraphicsDevice(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void SetVertexBuffer(global::Microsoft.Xna.Framework.Graphics.VertexBuffer buffer) { }
	public void SetVertexBuffer(global::Microsoft.Xna.Framework.Graphics.DynamicVertexBuffer buffer) { }
	public void set_Indices(global::Microsoft.Xna.Framework.Graphics.IndexBuffer @value) { }
	public void set_Indices(global::Microsoft.Xna.Framework.Graphics.DynamicIndexBuffer buffer) { }
	public void DrawIndexedPrimitives(global::Microsoft.Xna.Framework.Graphics.PrimitiveType type, global::System.Int32 baseVertex, global::System.Int32 minVertexIndex, global::System.Int32 numVertices, global::System.Int32 startIndex, global::System.Int32 primitiveCount) { }
	public global::Microsoft.Xna.Framework.Graphics.PresentationParameters get_PresentationParameters() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.BlendState get_BlendState() { return default!; }
	public void set_BlendState(global::Microsoft.Xna.Framework.Graphics.BlendState @value) { }
	public global::Microsoft.Xna.Framework.Graphics.DepthStencilState get_DepthStencilState() { return default!; }
	public void set_DepthStencilState(global::Microsoft.Xna.Framework.Graphics.DepthStencilState @value) { }
	public global::Microsoft.Xna.Framework.Graphics.RasterizerState get_RasterizerState() { return default!; }
	public void set_RasterizerState(global::Microsoft.Xna.Framework.Graphics.RasterizerState @value) { }
	public void DrawUserPrimitives<M0>(global::Microsoft.Xna.Framework.Graphics.PrimitiveType type, M0[] vertices, global::System.Int32 vertexOffset, global::System.Int32 primitiveCount) where M0 : struct, global::Microsoft.Xna.Framework.Graphics.IVertexType { }
	public void DrawUserIndexedPrimitives<M0>(global::Microsoft.Xna.Framework.Graphics.PrimitiveType type, M0[] vertices, global::System.Int32 vertexOffset, global::System.Int32 numVertices, global::System.Int16[] indices, global::System.Int32 indexOffset, global::System.Int32 primitiveCount) where M0 : struct, global::Microsoft.Xna.Framework.Graphics.IVertexType { }
	public void DrawUserIndexedPrimitives<M0>(global::Microsoft.Xna.Framework.Graphics.PrimitiveType type, M0[] vertices, global::System.Int32 vertexOffset, global::System.Int32 numVertices, global::System.Int32[] indices, global::System.Int32 indexOffset, global::System.Int32 primitiveCount) where M0 : struct, global::Microsoft.Xna.Framework.Graphics.IVertexType { }
	public void set_ScissorRectangle(global::Microsoft.Xna.Framework.Rectangle @value) { }
	public global::Microsoft.Xna.Framework.Graphics.Viewport get_Viewport() { return default!; }
	public global::System.Int32 get_RenderTargetCount() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.RenderTargetBinding[] GetRenderTargets() { return default!; }
	public void SetRenderTarget(global::Microsoft.Xna.Framework.Graphics.RenderTarget2D target) { }
	public void SetRenderTarget(global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.RenderTarget2D> target) { }
	public void SetRenderTargets(global::Microsoft.Xna.Framework.Graphics.RenderTargetBinding[] targets) { }
	public void Clear(global::Microsoft.Xna.Framework.Graphics.Color color) { }
	public global::Microsoft.Xna.Framework.Graphics.SamplerSlotCollection get_SamplerStates() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.TextureSlotCollection get_Textures() { return default!; }
	public global::System.Boolean get_IsNull() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class TextureSlotCollection {
	public global::Microsoft.Xna.Framework.Graphics.Texture2D get_Item(global::System.Int32 index) { return default!; }
	public void set_Item(global::System.Int32 index, global::Microsoft.Xna.Framework.Graphics.Texture2D @value) { }
}
public sealed unsafe class SamplerSlotCollection {
	public global::Microsoft.Xna.Framework.Graphics.SamplerState get_Item(global::System.Int32 index) { return default!; }
	public void set_Item(global::System.Int32 index, global::Microsoft.Xna.Framework.Graphics.SamplerState @value) { }
}
public unsafe struct SamplerState : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SamplerState(global::System.String name, global::Microsoft.Xna.Framework.Graphics.TextureFilter filter, global::Microsoft.Xna.Framework.Graphics.TextureAddressMode addressMode) { }
	public SamplerState(global::Microsoft.Xna.Framework.Graphics.SamplerState cloneSource) { }
	public SamplerState(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Graphics.SamplerState a, global::Microsoft.Xna.Framework.Graphics.SamplerState b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Graphics.SamplerState a, global::Microsoft.Xna.Framework.Graphics.SamplerState b) { return default!; }
	public static ref global::Microsoft.Xna.Framework.Graphics.SamplerState get_LinearClamp() { return ref __r1791106169; }
	public static ref global::Microsoft.Xna.Framework.Graphics.SamplerState get_LinearWrap() { return ref __r1569365354; }
	public static ref global::Microsoft.Xna.Framework.Graphics.SamplerState get_PointClamp() { return ref __r1013462261; }
	public static ref global::Microsoft.Xna.Framework.Graphics.SamplerState get_PointWrap() { return ref __r1379313885; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r1791106169;
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r1569365354;
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r1013462261;
	private static global::Microsoft.Xna.Framework.Graphics.SamplerState __r1379313885;
}
public enum SpriteSortMode : global::System.Int32 {
	Deferred = 0,
	Immediate = 1,
	Texture = 2,
	BackToFront = 3,
	FrontToBack = 4,
}
public unsafe struct BlendState : global::BunnyLoader.Interop.IGameObject {
	public static readonly global::BunnyLoader.Interop.GameClass Class;
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public BlendState(global::System.String name, global::Microsoft.Xna.Framework.Graphics.Blend sourceBlend, global::Microsoft.Xna.Framework.Graphics.Blend destinationBlend) { }
	public BlendState(global::Microsoft.Xna.Framework.Graphics.BlendState cloneSource) { }
	public BlendState(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Graphics.BlendState a, global::Microsoft.Xna.Framework.Graphics.BlendState b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Graphics.BlendState a, global::Microsoft.Xna.Framework.Graphics.BlendState b) { return default!; }
	public static ref global::Microsoft.Xna.Framework.Graphics.BlendState get_Additive() { return ref __r1651256628; }
	public static ref global::Microsoft.Xna.Framework.Graphics.BlendState get_AlphaBlend() { return ref __r1438268865; }
	public static ref global::Microsoft.Xna.Framework.Graphics.BlendState get_NonPremultiplied() { return ref __r1556155793; }
	public static ref global::Microsoft.Xna.Framework.Graphics.BlendState get_Opaque() { return ref __r1114129333; }
	public void set_AlphaBlendFunction(global::Microsoft.Xna.Framework.Graphics.BlendFunction @value) { }
	public void set_AlphaDestinationBlend(global::Microsoft.Xna.Framework.Graphics.Blend @value) { }
	public void set_AlphaSourceBlend(global::Microsoft.Xna.Framework.Graphics.Blend @value) { }
	public void set_ColorBlendFunction(global::Microsoft.Xna.Framework.Graphics.BlendFunction @value) { }
	public void set_ColorDestinationBlend(global::Microsoft.Xna.Framework.Graphics.Blend @value) { }
	public void set_ColorSourceBlend(global::Microsoft.Xna.Framework.Graphics.Blend @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.BlendState __r1651256628;
	private static global::Microsoft.Xna.Framework.Graphics.BlendState __r1438268865;
	private static global::Microsoft.Xna.Framework.Graphics.BlendState __r1556155793;
	private static global::Microsoft.Xna.Framework.Graphics.BlendState __r1114129333;
}
public unsafe struct DepthStencilState : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public DepthStencilState(global::System.String name, global::System.Boolean depthBufferEnable, global::System.Boolean depthBufferWriteEnable) { }
	public DepthStencilState(global::Microsoft.Xna.Framework.Graphics.DepthStencilState cloneSource) { }
	public DepthStencilState(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Microsoft.Xna.Framework.Graphics.DepthStencilState get_Default() { return ref __r457559705; }
	public static ref global::Microsoft.Xna.Framework.Graphics.DepthStencilState get_None() { return ref __r127799284; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.DepthStencilState __r457559705;
	private static global::Microsoft.Xna.Framework.Graphics.DepthStencilState __r127799284;
}
public unsafe struct RasterizerState : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public RasterizerState(global::System.String name, global::Microsoft.Xna.Framework.Graphics.CullMode cullMode) { }
	public RasterizerState(global::Microsoft.Xna.Framework.Graphics.RasterizerState cloneSource) { }
	public RasterizerState(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static ref global::Microsoft.Xna.Framework.Graphics.RasterizerState get_CullCounterClockwise() { return ref __r1904455806; }
	public static ref global::Microsoft.Xna.Framework.Graphics.RasterizerState get_CullNone() { return ref __r1767213789; }
	public void set_CullMode(global::Microsoft.Xna.Framework.Graphics.CullMode @value) { }
	public void set_FillMode(global::Microsoft.Xna.Framework.Graphics.FillMode @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.RasterizerState __r1904455806;
	private static global::Microsoft.Xna.Framework.Graphics.RasterizerState __r1767213789;
}
public unsafe struct EffectParameterCollection : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EffectParameterCollection(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.EffectParameter get_Item(global::System.Int32 index) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectParameter get_Item(global::System.String name) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct EffectParameter : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EffectParameter(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public void SetValue(global::System.Int32 @value) { }
	public void SetValue(global::Microsoft.Xna.Framework.Graphics.Texture2D texture) { }
	public void SetValue(global::Microsoft.Xna.Framework.Graphics.Texture texture) { }
	public void SetValue(global::Microsoft.Xna.Framework.Quaternion @value) { }
	public void SetValue(global::System.Single[] values) { }
	public void SetValue(global::System.Int32[] values) { }
	public void SetValue(global::System.Boolean[] values) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector2[] values) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector3[] values) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector4[] values) { }
	public void SetValue(global::Microsoft.Xna.Framework.Quaternion[] values) { }
	public void SetValue(global::Microsoft.Xna.Framework.Matrix[] values) { }
	public void SetValue(global::System.String @value) { }
	public global::System.Boolean get_IsNull() { return default!; }
	public void SetValue(global::Microsoft.Xna.Framework.Matrix @value) { }
	public void SetValue(global::System.Boolean @value) { }
	public void SetValue(global::System.Single @value) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector2 @value) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector3 @value) { }
	public void SetValue(global::Microsoft.Xna.Framework.Vector4 @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct RenderTarget2D : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public RenderTarget2D(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Int32 width, global::System.Int32 height) { }
	public RenderTarget2D(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Int32 width, global::System.Int32 height, global::System.Boolean mipMap, global::Microsoft.Xna.Framework.Graphics.SurfaceFormat format, global::Microsoft.Xna.Framework.Graphics.DepthFormat depth) { }
	public RenderTarget2D(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Int32 width, global::System.Int32 height, global::System.Boolean mipMap, global::Microsoft.Xna.Framework.Graphics.SurfaceFormat format, global::Microsoft.Xna.Framework.Graphics.DepthFormat depth, global::System.Int32 samples, global::Microsoft.Xna.Framework.Graphics.RenderTargetUsage usage) { }
	public RenderTarget2D(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.GraphicsDevice get_GraphicsDevice() { return default!; }
	public global::System.Int32 get_Width() { return default!; }
	public global::System.Int32 get_Height() { return default!; }
	public global::Microsoft.Xna.Framework.Vector2 Size() { return default!; }
	public global::Microsoft.Xna.Framework.Rectangle get_Bounds() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.SurfaceFormat get_Format() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.DepthFormat get_DepthStencilFormat() { return default!; }
	public void set_RenderTargetUsage(global::Microsoft.Xna.Framework.Graphics.RenderTargetUsage @value) { }
	public global::System.Boolean get_IsDisposed() { return default!; }
	public global::System.Boolean get_IsContentLost() { return default!; }
	public global::System.Int32 get_LevelCount() { return default!; }
	public global::System.Int32 get_MultiSampleCount() { return default!; }
	public void Dispose() { }
	public global::System.Boolean get_IsNull() { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Graphics.RenderTarget2D a, global::Microsoft.Xna.Framework.Graphics.RenderTarget2D b) { return default!; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Microsoft.Xna.Framework.Graphics.RenderTarget2D v) { return default!; }
	public static global::System.Boolean Is(global::BunnyLoader.Interop.GameObject o) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.RenderTarget2D op_Explicit(global::Microsoft.Xna.Framework.Graphics.Texture2D v) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.RenderTarget2D op_Explicit(global::Microsoft.Xna.Framework.Graphics.Texture v) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.RenderTarget2D op_Explicit(global::Microsoft.Xna.Framework.Graphics.GraphicsResource v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct Viewport {
	public global::System.Int32 x;
	public global::System.Int32 y;
	public global::System.Int32 width;
	public global::System.Int32 height;
	public global::System.Single minDepth;
	public global::System.Single maxDepth;
	public Viewport(global::System.Int32 x, global::System.Int32 y, global::System.Int32 width, global::System.Int32 height) { this.x = x; this.y = y; this.width = width; this.height = height; }
	public Viewport(global::Microsoft.Xna.Framework.Rectangle bounds) { }
	public global::System.Int32 get_Height() { return default!; }
	public global::System.Int32 get_Width() { return default!; }
	public global::System.Int32 get_Y() { return default!; }
	public global::System.Int32 get_X() { return default!; }
}
public enum BlendFunction : global::System.Int32 {
	Add = 0,
	Subtract = 1,
	ReverseSubtract = 2,
	Min = 3,
	Max = 4,
}
public enum Blend : global::System.Int32 {
	One = 0,
	Zero = 1,
	SourceColor = 2,
	InverseSourceColor = 3,
	SourceAlpha = 4,
	InverseSourceAlpha = 5,
	DestinationColor = 6,
	InverseDestinationColor = 7,
	DestinationAlpha = 8,
	InverseDestinationAlpha = 9,
	BlendFactor = 10,
	InverseBlendFactor = 11,
	SourceAlphaSaturation = 12,
}
public unsafe struct RenderTargetBinding {
	public global::Microsoft.Xna.Framework.Graphics.Texture _renderTarget;
	public global::System.Int32 _arraySlice;
	public global::Microsoft.Xna.Framework.Graphics.DepthFormat _depthFormat;
	public RenderTargetBinding(global::Microsoft.Xna.Framework.Graphics.RenderTarget2D target) { }
	public ref readonly global::Microsoft.Xna.Framework.Graphics.Texture get_RenderTarget() { return ref __r153339031; }
	private static global::Microsoft.Xna.Framework.Graphics.Texture __r153339031;
}
public unsafe struct PresentationParameters : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public PresentationParameters(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Int32 get_BackBufferHeight() { return default!; }
	public global::System.Int32 get_BackBufferWidth() { return default!; }
	public void set_RenderTargetUsage(global::Microsoft.Xna.Framework.Graphics.RenderTargetUsage @value) { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public enum RenderTargetUsage : global::System.Int32 {
	DiscardContents = 0,
	PreserveContents = 1,
	PlatformContents = 2,
}
public unsafe struct EffectTechnique : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EffectTechnique(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.EffectPassCollection get_Passes() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct EffectPassCollection : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public unsafe struct Enumerator {
		public global::BunnyLoader.Interop.GameArray<global::Microsoft.Xna.Framework.Graphics.EffectPass> _array;
		public global::System.Int32 _index;
		public global::Microsoft.Xna.Framework.Graphics.EffectPass _current;
		public ref readonly global::Microsoft.Xna.Framework.Graphics.EffectPass get_Current() { return ref __r1449453944; }
		public global::System.Boolean MoveNext() { return default!; }
		private static global::Microsoft.Xna.Framework.Graphics.EffectPass __r1449453944;
	}
	public EffectPassCollection(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.EffectPass get_Item(global::System.Int32 index) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectPass get_Item(global::System.String name) { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectPassCollection.Enumerator GetEnumerator() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct EffectPass : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public EffectPass(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	public static ref global::Microsoft.Xna.Framework.Graphics.EffectPass get_BoundEffect() { return ref __r1518091019; }
	public void Apply() { }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static global::Microsoft.Xna.Framework.Graphics.EffectPass __r1518091019;
}
public enum SurfaceFormat : global::System.Int32 {
	Color = 0,
	Bgr565 = 1,
	Bgra5551 = 2,
	Bgra4444 = 3,
	Dxt1 = 4,
	Dxt3 = 5,
	Dxt5 = 6,
	NormalizedByte2 = 7,
	NormalizedByte4 = 8,
	Rgba1010102 = 9,
	Rg32 = 10,
	Rgba64 = 11,
	Alpha8 = 12,
	Single = 13,
	Vector2 = 14,
	Vector4 = 15,
	HalfSingle = 16,
	HalfVector2 = 17,
	HalfVector4 = 18,
	HdrBlendable = 19,
	Bgr32 = 20,
	Bgra32 = 21,
	ColorSRgb = 30,
	Bgr32SRgb = 31,
	Bgra32SRgb = 32,
	Dxt1SRgb = 33,
	Dxt3SRgb = 34,
	Dxt5SRgb = 35,
	RgbPvrtc2Bpp = 50,
	RgbPvrtc4Bpp = 51,
	RgbaPvrtc2Bpp = 52,
	RgbaPvrtc4Bpp = 53,
	RgbEtc1 = 60,
	Dxt1a = 70,
	RgbaAtcExplicitAlpha = 80,
	RgbaAtcInterpolatedAlpha = 81,
}
public enum DepthFormat : global::System.Int32 {
	None = 0,
	Depth16 = 1,
	Depth24 = 2,
	Depth24Stencil8 = 3,
}
public unsafe struct Texture : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public Texture(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::BunnyLoader.Interop.GameObject op_Implicit(global::Microsoft.Xna.Framework.Graphics.Texture v) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct SpriteFont : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpriteFont(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class BasicEffect : global::Microsoft.Xna.Framework.Graphics.IEffectMatrices, global::Microsoft.Xna.Framework.Graphics.IEffectLights, global::Microsoft.Xna.Framework.Graphics.IEffectFog {
	public BasicEffect(global::Microsoft.Xna.Framework.Graphics.BasicEffect source) { }
	public BasicEffect(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device) { }
	public virtual void set_LightingEnabled(global::System.Boolean @value) { }
	public virtual void set_FogEnabled(global::System.Boolean @value) { }
	public global::System.Boolean get_IsDisposed() { return default!; }
	public global::Microsoft.Xna.Framework.Graphics.EffectTechnique get_CurrentTechnique() { return default!; }
	public virtual void set_World(global::Microsoft.Xna.Framework.Matrix @value) { }
	public virtual void set_View(global::Microsoft.Xna.Framework.Matrix @value) { }
	public virtual void set_Projection(global::Microsoft.Xna.Framework.Matrix @value) { }
	public void set_VertexColorEnabled(global::System.Boolean @value) { }
	public void set_TextureEnabled(global::System.Boolean @value) { }
	public void set_Texture(global::System.Nullable<global::Microsoft.Xna.Framework.Graphics.Texture2D> @value) { }
	public static global::Microsoft.Xna.Framework.Graphics.Effect op_Implicit(global::Microsoft.Xna.Framework.Graphics.BasicEffect @value) { return default!; }
	public static global::Microsoft.Xna.Framework.Graphics.BasicEffect op_Explicit(global::Microsoft.Xna.Framework.Graphics.Effect @value) { return default!; }
	public virtual void Dispose() { }
	global::Microsoft.Xna.Framework.Matrix global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.get_World() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.set_World(global::Microsoft.Xna.Framework.Matrix @value) { }
	global::Microsoft.Xna.Framework.Matrix global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.get_View() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.set_View(global::Microsoft.Xna.Framework.Matrix @value) { }
	global::Microsoft.Xna.Framework.Matrix global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.get_Projection() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectMatrices.set_Projection(global::Microsoft.Xna.Framework.Matrix @value) { }
	global::Microsoft.Xna.Framework.Vector3 global::Microsoft.Xna.Framework.Graphics.IEffectLights.get_AmbientLightColor() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectLights.set_AmbientLightColor(global::Microsoft.Xna.Framework.Vector3 @value) { }
	global::Microsoft.Xna.Framework.Graphics.DirectionalLight global::Microsoft.Xna.Framework.Graphics.IEffectLights.get_DirectionalLight0() { return default!; }
	global::Microsoft.Xna.Framework.Graphics.DirectionalLight global::Microsoft.Xna.Framework.Graphics.IEffectLights.get_DirectionalLight1() { return default!; }
	global::Microsoft.Xna.Framework.Graphics.DirectionalLight global::Microsoft.Xna.Framework.Graphics.IEffectLights.get_DirectionalLight2() { return default!; }
	global::System.Boolean global::Microsoft.Xna.Framework.Graphics.IEffectLights.get_LightingEnabled() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectLights.set_LightingEnabled(global::System.Boolean @value) { }
	void global::Microsoft.Xna.Framework.Graphics.IEffectLights.EnableDefaultLighting() { }
	global::System.Boolean global::Microsoft.Xna.Framework.Graphics.IEffectFog.get_FogEnabled() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectFog.set_FogEnabled(global::System.Boolean @value) { }
	global::System.Single global::Microsoft.Xna.Framework.Graphics.IEffectFog.get_FogStart() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectFog.set_FogStart(global::System.Single @value) { }
	global::System.Single global::Microsoft.Xna.Framework.Graphics.IEffectFog.get_FogEnd() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectFog.set_FogEnd(global::System.Single @value) { }
	global::Microsoft.Xna.Framework.Vector3 global::Microsoft.Xna.Framework.Graphics.IEffectFog.get_FogColor() { return default!; }
	void global::Microsoft.Xna.Framework.Graphics.IEffectFog.set_FogColor(global::Microsoft.Xna.Framework.Vector3 @value) { }
}
public unsafe struct VertexPositionColorTexture : global::Microsoft.Xna.Framework.Graphics.IVertexType {
	public global::Microsoft.Xna.Framework.Vector3 Position;
	public global::Microsoft.Xna.Framework.Graphics.Color Color;
	public global::Microsoft.Xna.Framework.Vector2 TextureCoordinate;
	public VertexPositionColorTexture(global::Microsoft.Xna.Framework.Vector3 position, global::Microsoft.Xna.Framework.Graphics.Color color, global::Microsoft.Xna.Framework.Vector2 textureCoordinate) { this.Position = position; this.Color = color; this.TextureCoordinate = textureCoordinate; }
	global::Microsoft.Xna.Framework.Graphics.VertexDeclaration global::Microsoft.Xna.Framework.Graphics.IVertexType.get_VertexDeclaration() { return default!; }
}
public enum PrimitiveType : global::System.Int32 {
	TriangleList = 0,
	TriangleStrip = 1,
	LineList = 2,
	LineStrip = 3,
	PointList = 4,
	PointListEXT = 4,
}
public enum CullMode : global::System.Int32 {
	None = 0,
	CullClockwiseFace = 1,
	CullCounterClockwiseFace = 2,
}
public enum FillMode : global::System.Int32 {
	Solid = 0,
	WireFrame = 1,
}
public unsafe struct SpriteBatcher : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public SpriteBatcher(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct VertexPositionColor : global::Microsoft.Xna.Framework.Graphics.IVertexType {
	public global::Microsoft.Xna.Framework.Vector3 Position;
	public global::Microsoft.Xna.Framework.Graphics.Color Color;
	public VertexPositionColor(global::Microsoft.Xna.Framework.Vector3 position, global::Microsoft.Xna.Framework.Graphics.Color color) { this.Position = position; this.Color = color; }
	global::Microsoft.Xna.Framework.Graphics.VertexDeclaration global::Microsoft.Xna.Framework.Graphics.IVertexType.get_VertexDeclaration() { return default!; }
}
public unsafe interface IVertexType {
	public abstract global::Microsoft.Xna.Framework.Graphics.VertexDeclaration get_VertexDeclaration();
}
public unsafe class VertexDeclaration {
	public VertexDeclaration(global::Microsoft.Xna.Framework.Graphics.VertexElement[] elements) { }
	public VertexDeclaration(global::System.Int32 vertexStride, global::Microsoft.Xna.Framework.Graphics.VertexElement[] elements) { }
}
public unsafe struct VertexElement {
	public VertexElement(global::System.Int32 offset, global::Microsoft.Xna.Framework.Graphics.VertexElementFormat elementFormat, global::Microsoft.Xna.Framework.Graphics.VertexElementUsage elementUsage, global::System.Int32 usageIndex) { }
}
public enum VertexElementFormat : global::System.Int32 {
	Single = 0,
	Vector2 = 1,
	Vector3 = 2,
	Vector4 = 3,
	Color = 4,
	Byte4 = 5,
	Short2 = 6,
	Short4 = 7,
	NormalizedShort2 = 8,
	NormalizedShort4 = 9,
	HalfVector2 = 10,
	HalfVector4 = 11,
}
public enum VertexElementUsage : global::System.Int32 {
	Position = 0,
	Color = 1,
	TextureCoordinate = 2,
	Normal = 3,
	Binormal = 4,
	Tangent = 5,
	BlendIndices = 6,
	BlendWeight = 7,
	Depth = 8,
	Fog = 9,
	PointSize = 10,
	Sample = 11,
	TessellateFactor = 12,
}
public unsafe class DynamicVertexBuffer : global::Microsoft.Xna.Framework.Graphics.VertexBuffer {
	public DynamicVertexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::Microsoft.Xna.Framework.Graphics.VertexDeclaration declaration, global::System.Int32 vertexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) : base((global::Microsoft.Xna.Framework.Graphics.GraphicsDevice)device, (global::Microsoft.Xna.Framework.Graphics.VertexDeclaration)declaration, (global::System.Int32)vertexCount, (global::Microsoft.Xna.Framework.Graphics.BufferUsage)usage) { }
	public DynamicVertexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Type vertexType, global::System.Int32 vertexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) : base((global::Microsoft.Xna.Framework.Graphics.GraphicsDevice)device, (global::Microsoft.Xna.Framework.Graphics.VertexDeclaration)default!, (global::System.Int32)vertexCount, (global::Microsoft.Xna.Framework.Graphics.BufferUsage)usage) { }
}
public unsafe class DynamicIndexBuffer : global::Microsoft.Xna.Framework.Graphics.IndexBuffer {
	public DynamicIndexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::Microsoft.Xna.Framework.Graphics.IndexElementSize size, global::System.Int32 indexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) : base((global::Microsoft.Xna.Framework.Graphics.GraphicsDevice)device, (global::Microsoft.Xna.Framework.Graphics.IndexElementSize)size, (global::System.Int32)indexCount, (global::Microsoft.Xna.Framework.Graphics.BufferUsage)usage) { }
	public DynamicIndexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Type indexType, global::System.Int32 indexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) : base((global::Microsoft.Xna.Framework.Graphics.GraphicsDevice)device, (global::Microsoft.Xna.Framework.Graphics.IndexElementSize)default!, (global::System.Int32)indexCount, (global::Microsoft.Xna.Framework.Graphics.BufferUsage)usage) { }
	public void SetData<M0>(M0[] data, global::System.Int32 startIndex, global::System.Int32 elementCount, global::Microsoft.Xna.Framework.Graphics.SetDataOptions options) where M0 : struct { }
}
public enum SetDataOptions : global::System.Int32 {
	None = 0,
	Discard = 1,
	NoOverwrite = 2,
}
public enum BufferUsage : global::System.Int32 {
	None = 0,
	WriteOnly = 1,
	Points = 4,
}
public enum IndexElementSize : global::System.Int32 {
	SixteenBits = 0,
	ThirtyTwoBits = 1,
}
public unsafe class On_SpriteBatch {
	public unsafe delegate void orig_Begin_SpriteSortMode_bool(global::Microsoft.Xna.Framework.Graphics.SpriteBatch self, global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::System.Boolean defferedBatch);
	public unsafe delegate void hook_Begin_SpriteSortMode_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.orig_Begin_SpriteSortMode_bool orig, global::Microsoft.Xna.Framework.Graphics.SpriteBatch self, global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::System.Boolean defferedBatch);
	public unsafe delegate void orig_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool(global::Microsoft.Xna.Framework.Graphics.SpriteBatch self, global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::Microsoft.Xna.Framework.Graphics.BlendState blendState, global::Microsoft.Xna.Framework.Graphics.SamplerState samplerState, global::Microsoft.Xna.Framework.Graphics.DepthStencilState depthStencilState, global::Microsoft.Xna.Framework.Graphics.RasterizerState rasterizerState, global::Microsoft.Xna.Framework.Graphics.Effect effect, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Matrix> transformMatrix, global::System.Boolean defferedBatch);
	public unsafe delegate void hook_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.orig_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool orig, global::Microsoft.Xna.Framework.Graphics.SpriteBatch self, global::Microsoft.Xna.Framework.Graphics.SpriteSortMode sortMode, global::Microsoft.Xna.Framework.Graphics.BlendState blendState, global::Microsoft.Xna.Framework.Graphics.SamplerState samplerState, global::Microsoft.Xna.Framework.Graphics.DepthStencilState depthStencilState, global::Microsoft.Xna.Framework.Graphics.RasterizerState rasterizerState, global::Microsoft.Xna.Framework.Graphics.Effect effect, global::BunnyLoader.Interop.GameNullable<global::Microsoft.Xna.Framework.Matrix> transformMatrix, global::System.Boolean defferedBatch);
	public unsafe delegate void orig_End(global::Microsoft.Xna.Framework.Graphics.SpriteBatch self);
	public unsafe delegate void hook_End(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.orig_End orig, global::Microsoft.Xna.Framework.Graphics.SpriteBatch self);
	public static void add_Begin_SpriteSortMode_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_Begin_SpriteSortMode_bool @value) { }
	public static void remove_Begin_SpriteSortMode_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_Begin_SpriteSortMode_bool @value) { }
	public static void add_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool @value) { }
	public static void remove_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_Begin_SpriteSortMode_BlendState_SamplerState_DepthStencilState_RasterizerState_Effect_Nullable_bool @value) { }
	public static void add_End(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_End @value) { }
	public static void remove_End(global::Microsoft.Xna.Framework.Graphics.On_SpriteBatch.hook_End @value) { }
}
public unsafe class VertexBuffer {
	public VertexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::Microsoft.Xna.Framework.Graphics.VertexDeclaration declaration, global::System.Int32 vertexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) { }
	public VertexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Type vertexType, global::System.Int32 vertexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) { }
}
public unsafe class IndexBuffer {
	public IndexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::Microsoft.Xna.Framework.Graphics.IndexElementSize size, global::System.Int32 indexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) { }
	public IndexBuffer(global::Microsoft.Xna.Framework.Graphics.GraphicsDevice device, global::System.Type indexType, global::System.Int32 indexCount, global::Microsoft.Xna.Framework.Graphics.BufferUsage usage) { }
}
public enum TextureFilter : global::System.Int32 {
	Linear = 0,
	Point = 1,
	Anisotropic = 2,
	LinearMipPoint = 3,
	PointMipLinear = 4,
	MinLinearMagPointMipLinear = 5,
	MinLinearMagPointMipPoint = 6,
	MinPointMagLinearMipLinear = 7,
	MinPointMagLinearMipPoint = 8,
}
public enum TextureAddressMode : global::System.Int32 {
	Wrap = 0,
	Clamp = 1,
	Mirror = 2,
	Border = 3,
}
public unsafe struct GraphicsResource : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GraphicsResource(global::System.IntPtr pointer) { this.Pointer = pointer; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe interface IEffectMatrices {
	public abstract global::Microsoft.Xna.Framework.Matrix get_World();
	public abstract void set_World(global::Microsoft.Xna.Framework.Matrix @value);
	public abstract global::Microsoft.Xna.Framework.Matrix get_View();
	public abstract void set_View(global::Microsoft.Xna.Framework.Matrix @value);
	public abstract global::Microsoft.Xna.Framework.Matrix get_Projection();
	public abstract void set_Projection(global::Microsoft.Xna.Framework.Matrix @value);
}
public unsafe interface IEffectLights {
	public abstract global::Microsoft.Xna.Framework.Vector3 get_AmbientLightColor();
	public abstract void set_AmbientLightColor(global::Microsoft.Xna.Framework.Vector3 @value);
	public abstract global::Microsoft.Xna.Framework.Graphics.DirectionalLight get_DirectionalLight0();
	public abstract global::Microsoft.Xna.Framework.Graphics.DirectionalLight get_DirectionalLight1();
	public abstract global::Microsoft.Xna.Framework.Graphics.DirectionalLight get_DirectionalLight2();
	public abstract global::System.Boolean get_LightingEnabled();
	public abstract void set_LightingEnabled(global::System.Boolean @value);
	public abstract void EnableDefaultLighting();
}
public unsafe interface IEffectFog {
	public abstract global::System.Boolean get_FogEnabled();
	public abstract void set_FogEnabled(global::System.Boolean @value);
	public abstract global::System.Single get_FogStart();
	public abstract void set_FogStart(global::System.Single @value);
	public abstract global::System.Single get_FogEnd();
	public abstract void set_FogEnd(global::System.Single @value);
	public abstract global::Microsoft.Xna.Framework.Vector3 get_FogColor();
	public abstract void set_FogColor(global::Microsoft.Xna.Framework.Vector3 @value);
}
public sealed unsafe class DirectionalLight {
	public DirectionalLight(global::Microsoft.Xna.Framework.Graphics.EffectParameter directionParameter, global::Microsoft.Xna.Framework.Graphics.EffectParameter diffuseColorParameter, global::Microsoft.Xna.Framework.Graphics.EffectParameter specularColorParameter, global::Microsoft.Xna.Framework.Graphics.DirectionalLight cloneSource) { }
}
}
