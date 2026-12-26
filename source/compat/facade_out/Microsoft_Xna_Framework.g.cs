#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Microsoft.Xna.Framework {
public unsafe struct Vector2 {
	public global::System.Single X;
	public global::System.Single Y;
	public Vector2(global::System.Single x, global::System.Single y) { this.X = x; this.Y = y; }
	public Vector2(global::System.Single @value) { }
	public static global::System.Single Dot(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2) { return default!; }
	public static global::System.Single Distance(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2) { return default!; }
	public static global::System.Single DistanceSquared(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2) { return default!; }
	public global::System.Single Length() { return default!; }
	public global::System.Single LengthSquared() { return default!; }
	public void Normalize() { }
	public static global::Microsoft.Xna.Framework.Vector2 Normalize(global::Microsoft.Xna.Framework.Vector2 @value) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Lerp(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 SmoothStep(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Clamp(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 min, global::Microsoft.Xna.Framework.Vector2 max) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Max(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Reflect(global::Microsoft.Xna.Framework.Vector2 vector, global::Microsoft.Xna.Framework.Vector2 normal) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Transform(global::Microsoft.Xna.Framework.Vector2 position, global::Microsoft.Xna.Framework.Matrix matrix) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 Transform(global::Microsoft.Xna.Framework.Vector2 @value, global::Microsoft.Xna.Framework.Quaternion rotation) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 CatmullRom(global::Microsoft.Xna.Framework.Vector2 value1, global::Microsoft.Xna.Framework.Vector2 value2, global::Microsoft.Xna.Framework.Vector2 value3, global::Microsoft.Xna.Framework.Vector2 value4, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Division(global::Microsoft.Xna.Framework.Vector2 left, global::Microsoft.Xna.Framework.Vector2 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_Zero() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_One() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_UnitX() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 get_UnitY() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Addition(global::Microsoft.Xna.Framework.Vector2 a, global::Microsoft.Xna.Framework.Vector2 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Subtraction(global::Microsoft.Xna.Framework.Vector2 a, global::Microsoft.Xna.Framework.Vector2 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_UnaryNegation(global::Microsoft.Xna.Framework.Vector2 @value) { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Vector2 a, global::Microsoft.Xna.Framework.Vector2 b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Vector2 a, global::Microsoft.Xna.Framework.Vector2 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Multiply(global::Microsoft.Xna.Framework.Vector2 a, global::System.Single s) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Multiply(global::Microsoft.Xna.Framework.Vector2 a, global::Microsoft.Xna.Framework.Vector2 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Multiply(global::System.Single s, global::Microsoft.Xna.Framework.Vector2 a) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector2 op_Division(global::Microsoft.Xna.Framework.Vector2 a, global::System.Single s) { return default!; }
	public static ref global::Microsoft.Xna.Framework.Vector2 get_zeroVector() { return ref __r2075404535; }
	public static ref global::Microsoft.Xna.Framework.Vector2 get_unitXVector() { return ref __r1675474116; }
	public static ref global::Microsoft.Xna.Framework.Vector2 get_unitYVector() { return ref __r1580900970; }
	private static global::Microsoft.Xna.Framework.Vector2 __r2075404535;
	private static global::Microsoft.Xna.Framework.Vector2 __r1675474116;
	private static global::Microsoft.Xna.Framework.Vector2 __r1580900970;
}
public unsafe struct Rectangle {
	public global::System.Int32 X;
	public global::System.Int32 Y;
	public global::System.Int32 Width;
	public global::System.Int32 Height;
	public Rectangle(global::System.Int32 x, global::System.Int32 y, global::System.Int32 width, global::System.Int32 height) { this.X = x; this.Y = y; this.Width = width; this.Height = height; }
	public global::System.Int32 get_Left() { return default!; }
	public global::System.Int32 get_Right() { return default!; }
	public global::System.Int32 get_Top() { return default!; }
	public global::System.Int32 get_Bottom() { return default!; }
	public global::Microsoft.Xna.Framework.Point get_Center() { return default!; }
	public global::Microsoft.Xna.Framework.Point get_Location() { return default!; }
	public void set_Location(global::Microsoft.Xna.Framework.Point @value) { }
	public global::System.Boolean Contains(global::System.Int32 x, global::System.Int32 y) { return default!; }
	public global::System.Boolean Contains(global::Microsoft.Xna.Framework.Point @value) { return default!; }
	public global::System.Boolean Contains(global::Microsoft.Xna.Framework.Rectangle @value) { return default!; }
	public global::System.Boolean Intersects(global::Microsoft.Xna.Framework.Rectangle rect) { return default!; }
	public void Offset(global::System.Int32 offsetX, global::System.Int32 offsetY) { }
	public void Inflate(global::System.Int32 horizontalValue, global::System.Int32 verticalValue) { }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Rectangle left, global::Microsoft.Xna.Framework.Rectangle right) { return default!; }
	public static global::Microsoft.Xna.Framework.Rectangle get_Empty() { return default!; }
	public void Contains(ref global::Microsoft.Xna.Framework.Rectangle @value, out global::System.Boolean result) { result = default!; }
	public void Contains(ref global::Microsoft.Xna.Framework.Point @value, out global::System.Boolean result) { result = default!; }
}
public unsafe struct Matrix {
	public global::System.Single M11;
	public global::System.Single M12;
	public global::System.Single M13;
	public global::System.Single M14;
	public global::System.Single M21;
	public global::System.Single M22;
	public global::System.Single M23;
	public global::System.Single M24;
	public global::System.Single M31;
	public global::System.Single M32;
	public global::System.Single M33;
	public global::System.Single M34;
	public global::System.Single M41;
	public global::System.Single M42;
	public global::System.Single M43;
	public global::System.Single M44;
	public Matrix(global::System.Single m11, global::System.Single m12, global::System.Single m13, global::System.Single m14, global::System.Single m21, global::System.Single m22, global::System.Single m23, global::System.Single m24, global::System.Single m31, global::System.Single m32, global::System.Single m33, global::System.Single m34, global::System.Single m41, global::System.Single m42, global::System.Single m43, global::System.Single m44) { this.M11 = m11; this.M12 = m12; this.M13 = m13; this.M14 = m14; this.M21 = m21; this.M22 = m22; this.M23 = m23; this.M24 = m24; this.M31 = m31; this.M32 = m32; this.M33 = m33; this.M34 = m34; this.M41 = m41; this.M42 = m42; this.M43 = m43; this.M44 = m44; }
	public global::Microsoft.Xna.Framework.Vector3 get_Translation() { return default!; }
	public void set_Translation(global::Microsoft.Xna.Framework.Vector3 @value) { }
	public static global::Microsoft.Xna.Framework.Matrix Invert(global::Microsoft.Xna.Framework.Matrix matrix) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateTranslation(global::System.Single xPosition, global::System.Single yPosition, global::System.Single zPosition) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateTranslation(global::Microsoft.Xna.Framework.Vector3 position) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateScale(global::System.Single xScale, global::System.Single yScale, global::System.Single zScale) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateScale(global::System.Single scale) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateScale(global::Microsoft.Xna.Framework.Vector3 scales) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateRotationZ(global::System.Single radians) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateFromQuaternion(global::Microsoft.Xna.Framework.Quaternion quaternion) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateOrthographicOffCenter(global::System.Single left, global::System.Single right, global::System.Single bottom, global::System.Single top, global::System.Single zNearPlane, global::System.Single zFarPlane) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix CreateLookAt(global::Microsoft.Xna.Framework.Vector3 cameraPosition, global::Microsoft.Xna.Framework.Vector3 cameraTarget, global::Microsoft.Xna.Framework.Vector3 cameraUpVector) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix get_Identity() { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix op_Multiply(global::Microsoft.Xna.Framework.Matrix a, global::Microsoft.Xna.Framework.Matrix b) { return default!; }
	public static global::Microsoft.Xna.Framework.Matrix op_Multiply(global::Microsoft.Xna.Framework.Matrix m, global::System.Single f) { return default!; }
	public static ref global::Microsoft.Xna.Framework.Matrix get_identity() { return ref __r337003065; }
	private static global::Microsoft.Xna.Framework.Matrix __r337003065;
}
public unsafe struct Vector4 {
	public global::System.Single X;
	public global::System.Single Y;
	public global::System.Single Z;
	public global::System.Single W;
	public Vector4(global::Microsoft.Xna.Framework.Vector2 @value, global::System.Single z, global::System.Single w) { this.Z = z; this.W = w; }
	public Vector4(global::System.Single @value) { }
	public Vector4(global::Microsoft.Xna.Framework.Vector3 @value, global::System.Single w) { this.W = w; }
	public Vector4(global::System.Single x, global::System.Single y, global::System.Single z, global::System.Single w) { this.X = x; this.Y = y; this.Z = z; this.W = w; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Division(global::Microsoft.Xna.Framework.Vector4 left, global::Microsoft.Xna.Framework.Vector4 right) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Vector4 left, global::Microsoft.Xna.Framework.Vector4 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Addition(global::Microsoft.Xna.Framework.Vector4 left, global::Microsoft.Xna.Framework.Vector4 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Multiply(global::Microsoft.Xna.Framework.Vector4 @value, global::System.Single scale) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Multiply(global::System.Single scale, global::Microsoft.Xna.Framework.Vector4 @value) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Division(global::Microsoft.Xna.Framework.Vector4 @value, global::System.Single divisor) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 op_Multiply(global::Microsoft.Xna.Framework.Vector4 left, global::Microsoft.Xna.Framework.Vector4 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 Lerp(global::Microsoft.Xna.Framework.Vector4 left, global::Microsoft.Xna.Framework.Vector4 right, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 get_Zero() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector4 get_One() { return default!; }
}
public unsafe struct Point {
	public global::System.Int32 X;
	public global::System.Int32 Y;
	public Point(global::System.Int32 x, global::System.Int32 y) { this.X = x; this.Y = y; }
	public static global::Microsoft.Xna.Framework.Point op_Addition(global::Microsoft.Xna.Framework.Point a, global::Microsoft.Xna.Framework.Point b) { return default!; }
	public static global::Microsoft.Xna.Framework.Point op_Subtraction(global::Microsoft.Xna.Framework.Point a, global::Microsoft.Xna.Framework.Point b) { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Point a, global::Microsoft.Xna.Framework.Point b) { return default!; }
	public static global::System.Boolean op_Inequality(global::Microsoft.Xna.Framework.Point a, global::Microsoft.Xna.Framework.Point b) { return default!; }
	public static global::Microsoft.Xna.Framework.Point get_Zero() { return default!; }
}
public unsafe struct GameTime : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameTime(global::System.TimeSpan totalGameTime, global::System.TimeSpan elapsedGameTime) { }
	public GameTime(global::System.TimeSpan totalGameTime, global::System.TimeSpan elapsedGameTime, global::System.Boolean isRunningSlowly) { }
	public GameTime(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.TimeSpan get_TotalGameTime() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct Vector3 {
	public global::System.Single X;
	public global::System.Single Y;
	public global::System.Single Z;
	public Vector3(global::System.Single @value) { }
	public Vector3(global::Microsoft.Xna.Framework.Vector2 @value, global::System.Single z) { this.Z = z; }
	public Vector3(global::System.Single x, global::System.Single y, global::System.Single z) { this.X = x; this.Y = y; this.Z = z; }
	public static global::System.Single Dot(global::Microsoft.Xna.Framework.Vector3 vector1, global::Microsoft.Xna.Framework.Vector3 vector2) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 Cross(global::Microsoft.Xna.Framework.Vector3 vector1, global::Microsoft.Xna.Framework.Vector3 vector2) { return default!; }
	public static global::System.Single Distance(global::Microsoft.Xna.Framework.Vector3 value1, global::Microsoft.Xna.Framework.Vector3 value2) { return default!; }
	public static global::System.Single DistanceSquared(global::Microsoft.Xna.Framework.Vector3 value1, global::Microsoft.Xna.Framework.Vector3 value2) { return default!; }
	public global::System.Single Length() { return default!; }
	public global::System.Single LengthSquared() { return default!; }
	public void Normalize() { }
	public static global::Microsoft.Xna.Framework.Vector3 Normalize(global::Microsoft.Xna.Framework.Vector3 @value) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 Lerp(global::Microsoft.Xna.Framework.Vector3 value1, global::Microsoft.Xna.Framework.Vector3 value2, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 Transform(global::Microsoft.Xna.Framework.Vector3 position, global::Microsoft.Xna.Framework.Matrix matrix) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 Transform(global::Microsoft.Xna.Framework.Vector3 @value, global::Microsoft.Xna.Framework.Quaternion rotation) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Division(global::Microsoft.Xna.Framework.Vector3 a, global::Microsoft.Xna.Framework.Vector3 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Addition(global::Microsoft.Xna.Framework.Vector3 a, global::Microsoft.Xna.Framework.Vector3 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Subtraction(global::Microsoft.Xna.Framework.Vector3 a, global::Microsoft.Xna.Framework.Vector3 b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_UnaryNegation(global::Microsoft.Xna.Framework.Vector3 @value) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Division(global::Microsoft.Xna.Framework.Vector3 a, global::System.Single b) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Multiply(global::Microsoft.Xna.Framework.Vector3 left, global::Microsoft.Xna.Framework.Vector3 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 CatmullRom(global::Microsoft.Xna.Framework.Vector3 a, global::Microsoft.Xna.Framework.Vector3 b, global::Microsoft.Xna.Framework.Vector3 c, global::Microsoft.Xna.Framework.Vector3 d, global::System.Single amount) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 Hermite(global::Microsoft.Xna.Framework.Vector3 value1, global::Microsoft.Xna.Framework.Vector3 tangent1, global::Microsoft.Xna.Framework.Vector3 value2, global::Microsoft.Xna.Framework.Vector3 tangent2, global::System.Single amount) { return default!; }
	public static global::System.Boolean op_Equality(global::Microsoft.Xna.Framework.Vector3 left, global::Microsoft.Xna.Framework.Vector3 right) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_Zero() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_One() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_UnitX() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_UnitY() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_UnitZ() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_Up() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_Right() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_Forward() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 get_Backward() { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Multiply(global::Microsoft.Xna.Framework.Vector3 @value, global::System.Single scale) { return default!; }
	public static global::Microsoft.Xna.Framework.Vector3 op_Multiply(global::System.Single scale, global::Microsoft.Xna.Framework.Vector3 @value) { return default!; }
}
public unsafe class MathHelper {
	public static global::System.Single Clamp(global::System.Single @value, global::System.Single min, global::System.Single max) { return default!; }
	public static global::System.Single Distance(global::System.Single value1, global::System.Single value2) { return default!; }
	public static global::System.Single Lerp(global::System.Single value1, global::System.Single value2, global::System.Single amount) { return default!; }
	public static global::System.Single Max(global::System.Single value1, global::System.Single value2) { return default!; }
	public static global::System.Single Min(global::System.Single value1, global::System.Single value2) { return default!; }
	public static global::System.Single SmoothStep(global::System.Single value1, global::System.Single value2, global::System.Single amount) { return default!; }
	public static global::System.Single ToDegrees(global::System.Single radians) { return default!; }
	public static global::System.Single ToRadians(global::System.Single degrees) { return default!; }
	public static global::System.Single WrapAngle(global::System.Single angle) { return default!; }
	public static global::System.Int32 Clamp(global::System.Int32 @value, global::System.Int32 min, global::System.Int32 max) { return default!; }
}
public unsafe struct GraphicsDeviceManager : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GraphicsDeviceManager(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::Microsoft.Xna.Framework.Graphics.GraphicsDevice get_GraphicsDevice() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct Quaternion {
	public global::System.Single X;
	public global::System.Single Y;
	public global::System.Single Z;
	public global::System.Single W;
	public Quaternion(global::System.Single x, global::System.Single y, global::System.Single z, global::System.Single w) { this.X = x; this.Y = y; this.Z = z; this.W = w; }
	public Quaternion(global::Microsoft.Xna.Framework.Vector3 vectorPart, global::System.Single scalarPart) { }
}
}
