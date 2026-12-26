#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Interop {
public unsafe struct GameArray<T0> : global::BunnyLoader.Interop.IGameObject, global::System.Collections.Generic.IEnumerable<T0>, global::System.Collections.IEnumerable where T0 : struct {
	private T0[] __a;
	public T0[] Array { get { return __a; } set { __a = value; } }
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameArray(global::System.IntPtr pointer) { this.Pointer = pointer; __a = global::BunnyLoader.Interop.GameArrayRegistry.Resolve(pointer) as T0[]; }
	public GameArray(T0[] values) { this.__a = values; this.Pointer = global::BunnyLoader.Interop.GameArrayRegistry.Register(values); }
	public GameArray(global::System.Array values) { __a = global::System.Runtime.CompilerServices.Unsafe.As<global::System.Array, T0[]>(ref values); this.Pointer = global::BunnyLoader.Interop.GameArrayRegistry.Register(__a); }
	public static global::BunnyLoader.Interop.GameArray<T0> New(global::BunnyLoader.Interop.GameClass element, global::System.Int32 length) { return new GameArray<T0>(new T0[length]); }
	public global::BunnyLoader.Interop.GameArray<T0> Resized(global::System.Int32 length) { var r = new T0[length]; if (__a != null) global::System.Array.Copy(__a, r, global::System.Math.Min(__a.Length, length)); return new GameArray<T0>(r); }
	public global::System.Boolean get_IsNull() { return __a == null; }
	public global::System.Int32 get_Length() { return __a == null ? 0 : __a.Length; }
	public ref T0 get_Item(global::System.Int32 index) { if (__a == null) throw new global::System.InvalidOperationException("game array not initialized"); return ref __a[index]; }
	public global::System.Span<T0> AsSpan() { return new global::System.Span<T0>(__a); }
	public static T0[] op_Implicit(global::BunnyLoader.Interop.GameArray<T0> array) { return array.__a; }
	public static global::BunnyLoader.Interop.GameArray<T0> op_Implicit(T0[] values) { return new GameArray<T0>(values); }
	public void SetReference(global::System.Int32 index, T0 @value) { __a[index] = @value; }
	public global::System.Span<T0>.Enumerator GetEnumerator() { return new global::System.Span<T0>(__a).GetEnumerator(); }
	global::System.Collections.Generic.IEnumerator<T0> global::System.Collections.Generic.IEnumerable<T0>.GetEnumerator() { return ((global::System.Collections.Generic.IEnumerable<T0>)(__a ?? global::System.Array.Empty<T0>())).GetEnumerator(); }
	global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { return ((global::System.Collections.IEnumerable)(__a ?? global::System.Array.Empty<T0>())).GetEnumerator(); }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return Pointer; }
	private static T0 __r382843742;
}
public sealed unsafe class GameClass {
	public GameClass(global::System.String ns, global::System.String name, global::System.String nested) { }
}
public unsafe class GameInterop {
	public static global::System.Int32 Offset(ref global::System.Int32 slot, global::BunnyLoader.Interop.GameClass cls, global::System.String field) { return default!; }
	public static ref readonly global::BunnyLoader.Interop.MethodRef Method(ref global::BunnyLoader.Interop.MethodRef slot, global::BunnyLoader.Interop.GameClass cls, global::System.String signature, global::System.Int32[] layout) { return ref __r1902356275; }
	public static ref readonly global::BunnyLoader.Interop.MethodRef Method(ref global::BunnyLoader.Interop.MethodRef slot, global::BunnyLoader.Interop.GameClass cls, global::System.String signature, global::System.String layout) { return ref __r774178428; }
	public static void Call(global::System.IntPtr fn, global::BunnyLoader.Interop.CallFrame* frame) { }
	public static M0 ReadStatic<M0>(ref global::BunnyLoader.Interop.StaticRef slot, global::BunnyLoader.Interop.GameClass cls, global::System.String field) where M0 : struct { return default!; }
	public static global::System.IntPtr NewObject(global::BunnyLoader.Interop.GameClass cls) { return global::System.Runtime.InteropServices.Marshal.AllocHGlobal(8); }
	private static global::BunnyLoader.Interop.MethodRef __r1902356275;
	private static global::BunnyLoader.Interop.MethodRef __r774178428;
}
public unsafe struct GameNullable<T0> where T0 : struct {
	private bool __has;
	private T0 __value;
	public GameNullable(T0 @value) { __has = true; __value = @value; }
	public global::System.Boolean get_HasValue() { return __has; }
	public T0 get_Value() { if (!__has) throw new global::System.InvalidOperationException("game nullable has no value"); return __value; }
	public T0 GetValueOrDefault(T0 fallback = default(T0)) { return __has ? __value : fallback; }
	public static global::System.Nullable<T0> op_Implicit(global::BunnyLoader.Interop.GameNullable<T0> v) { return v.__has ? (global::System.Nullable<T0>)v.__value : null; }
	public static global::BunnyLoader.Interop.GameNullable<T0> op_Implicit(global::System.Nullable<T0> v) { return v.HasValue ? new global::BunnyLoader.Interop.GameNullable<T0>(v.Value) : default(global::BunnyLoader.Interop.GameNullable<T0>); }
	public static global::BunnyLoader.Interop.GameNullable<T0> op_Implicit(T0 v) { return new global::BunnyLoader.Interop.GameNullable<T0>(v); }
}
public unsafe class GameThread {
	public static global::System.Boolean get_IsCurrent() { return global::System.Threading.Thread.CurrentThread == tml::Terraria.Program.MainThread; }
	public static global::System.Boolean QueueWorldWork(global::System.Threading.WaitCallback work) { if (work == null) return false; if (get_IsCurrent()) { work(null); return true; } tml::Terraria.Main.QueueMainThreadAction(delegate { work(null); }); return true; }
}
public unsafe struct GameObject : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameObject(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public global::System.Boolean get_IsNull() { return Pointer == global::System.IntPtr.Zero; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return Pointer; }
}
public sealed unsafe class NativeWeakTable<T0, T1> where T0 : struct, global::BunnyLoader.Interop.IGameObject where T1 : class {
	public NativeWeakTable() { }
	public global::System.Boolean TryGetValue(T0 key, out T1 @value) { @value = default!; return default!; }
	public void Add(T0 key, T1 @value) { }
	public void Clear() { }
}
public sealed unsafe class GameHandle : global::System.IDisposable {
	private nint __target;
	public GameHandle(global::System.IntPtr obj) { __target = obj; }
	public global::System.IntPtr get_Target() { return (global::System.IntPtr)__target; }
	public void Dispose() { __target = default; }
}
public unsafe struct GameDictionary {
	private readonly global::System.IntPtr __dictionary;
	public GameDictionary(global::System.IntPtr dictionary) { __dictionary = dictionary; }
	public GameDictionary(global::BunnyLoader.Interop.GameObject dictionary) { __dictionary = dictionary.Pointer; }
	public global::System.Boolean get_IsNull() { return __dictionary == global::System.IntPtr.Zero; }
	public global::System.Boolean TryGetValue<M0, M1>(M0 key, out M1 @value) where M0 : struct where M1 : struct {
		@value = default!;
		if (typeof(M0) == typeof(int) && typeof(M1) == typeof(global::System.IntPtr)) {
			var __dict = global::BunnyLoader.Interop.BridgeRuntime.GetDictionary(__dictionary);
			if (__dict != null && __dict.TryGetValue((int)(object)key, out var __s)) {
				@value = (M1)(object)global::BunnyLoader.Interop.BridgeRuntime.StringHandle(__s);
				return true;
			}
		}
		return false;
	}
	public void Set<M0, M1>(M0 key, M1 @value) where M0 : struct where M1 : struct {
		if (typeof(M0) == typeof(int) && typeof(M1) == typeof(global::System.IntPtr)) {
			var __dict = global::BunnyLoader.Interop.BridgeRuntime.GetDictionary(__dictionary);
			if (__dict != null) __dict[(int)(object)key] = global::BunnyLoader.Interop.BridgeRuntime.ResolveString((global::System.IntPtr)(object)value);
		}
	}
}
public unsafe struct GameString : global::BunnyLoader.Interop.IGameObject {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameString(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public static global::System.String Read(global::System.IntPtr str) { return default!; }
	public static global::System.IntPtr New(global::System.String @value) { return default!; }
	public static global::System.String op_Implicit(global::BunnyLoader.Interop.GameString s) { return default!; }
	public static global::BunnyLoader.Interop.GameString op_Implicit(global::System.String @value) { return default!; }
	public static global::BunnyLoader.Interop.GameString From(global::System.String @value) { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe struct GameArray2D<T0> : global::BunnyLoader.Interop.IGameObject where T0 : struct {
	public readonly global::System.IntPtr Pointer;
	public global::System.IntPtr get_Pointer() { return Pointer; }
	public GameArray2D(global::System.IntPtr pointer) { this.Pointer = pointer; }
	public ref T0 get_Item(global::System.Int32 i, global::System.Int32 j) { return ref __r762783907; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
	private static T0 __r762783907;
}
public unsafe struct MethodRef {
	public global::System.IntPtr Info;
	public global::System.IntPtr Fn;
}
public unsafe struct CallFrame {
	public global::BunnyLoader.Interop.CallFrame._X_e__FixedBuffer X;
	public global::BunnyLoader.Interop.CallFrame._D_e__FixedBuffer D;
	public global::System.IntPtr Indirect;
	public global::BunnyLoader.Interop.RetKind Ret;
	public global::System.Int32 RetSize;
	public global::BunnyLoader.Interop.CallFrame._Out_e__FixedBuffer Out;
	[global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Sequential, Size = 64)]
	public unsafe struct _D_e__FixedBuffer {
		public global::System.UInt64 FixedElementField;
	}
	[global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Sequential, Size = 32)]
	public unsafe struct _Out_e__FixedBuffer {
		public global::System.UInt64 FixedElementField;
	}
	[global::System.Runtime.InteropServices.StructLayout(global::System.Runtime.InteropServices.LayoutKind.Sequential, Size = 128)]
	public unsafe struct _X_e__FixedBuffer {
		public global::System.Int64 FixedElementField;
	}
}
public enum RetKind : global::System.Int32 {
	Int = 0,
	F32 = 1,
	F64 = 2,
	S16 = 3,
	H1F = 4,
	H2F = 5,
	H3F = 6,
	H4F = 7,
	H1D = 8,
	H2D = 9,
	H3D = 10,
	H4D = 11,
	Indirect = 12,
}
public unsafe struct GameList<T0> where T0 : struct {
	public GameList(global::System.IntPtr pointer) { }
	public global::System.Int32 get_Count() { return default!; }
	public T0 get_Item(global::System.Int32 index) { return default!; }
	public global::System.Boolean Contains(T0 @value) { return default!; }
	public void Add(T0 @value) { }
}
public unsafe struct GameList {
	public GameList(global::System.IntPtr list) { }
	public GameList(global::BunnyLoader.Interop.GameObject list) { }
	public static global::BunnyLoader.Interop.GameHandle AllocateForParameter(global::BunnyLoader.Interop.MethodRef method, global::System.Int32 parameter) { return default!; }
	public void Add(global::System.IntPtr item) { }
	public void Add<M0>(M0 item) where M0 : struct { }
}
public unsafe struct StaticRef {
	public global::System.IntPtr Address;
	public global::System.IntPtr Field;
}
public unsafe interface IGameObject {
	public abstract global::System.IntPtr get_Pointer();
}
}
