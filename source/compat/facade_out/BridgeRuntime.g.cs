using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace BunnyLoader.Interop {
	public static class BridgeRuntime {
		private static readonly object Sync = new object();
		private static readonly Dictionary<string, IntPtr> StringHandles = new Dictionary<string, IntPtr>();
		public static IntPtr Wrap(object obj) {
			if (obj == null) return IntPtr.Zero;
			return GCHandle.ToIntPtr(GCHandle.Alloc(obj, GCHandleType.Normal));
		}
		public static Dictionary<int, string> GetDictionary(IntPtr ptr) {
			if (ptr == IntPtr.Zero) return null;
			try { return GCHandle.FromIntPtr(ptr).Target as Dictionary<int, string>; } catch { return null; }
		}
		public static IntPtr StringHandle(string s) {
			if (s == null) return IntPtr.Zero;
			lock (Sync) {
				if (StringHandles.TryGetValue(s, out var p)) return p;
				p = GCHandle.ToIntPtr(GCHandle.Alloc(s));
				StringHandles[s] = p;
				return p;
			}
		}
		public static string ResolveString(IntPtr ptr) {
			if (ptr == IntPtr.Zero) return null;
			try { return GCHandle.FromIntPtr(ptr).Target as string; } catch { return null; }
		}
	}
}
