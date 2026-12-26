using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BunnyLoader.Interop;

/// <summary>
/// Emulates the launcher's native array handles: a GameArray built from a managed
/// array gets a stable non-zero handle as Pointer, and constructing GameArray from
/// that Pointer resolves back to the same array (mods do new GameArray&lt;T&gt;(handle.Target)).
/// </summary>
internal static class GameArrayRegistry
{
    private sealed class HandleBox
    {
        public nint Value;
        public HandleBox(nint value) { Value = value; }
    }

    private static readonly ConcurrentDictionary<nint, WeakReference> ByHandle = new();
    private static readonly ConditionalWeakTable<System.Array, HandleBox> ByArray = new();
    private static long _next = 0x10000;

    public static nint Register(System.Array array)
    {
        if (array == null) return default;
        HandleBox box = ByArray.GetValue(array, static _ => new HandleBox((nint)Interlocked.Increment(ref _next)));
        ByHandle[box.Value] = new WeakReference(array);
        return box.Value;
    }

    public static System.Array Resolve(nint handle)
    {
        if (handle == default) return null;
        if (ByHandle.TryGetValue(handle, out WeakReference wr))
            return wr.Target as System.Array;
        return null;
    }
}
