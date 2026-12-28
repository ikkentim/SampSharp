using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

internal static class IPoolInterop
{
    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_release", ExactSpelling = true)]
    public static unsafe extern void IPool_release(nint handle, int index);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_lock", ExactSpelling = true)]
    public static unsafe extern void IPool_lock(nint handle, int index);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_unlock", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool IPool_unlock(nint handle, int index);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_getPoolEventDispatcher", ExactSpelling = true)]
    public static unsafe extern nint IPool_getPoolEventDispatcher(nint handle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_entries", ExactSpelling = true)]
    public static unsafe extern nint IPool_entries(nint handle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IPool_count", ExactSpelling = true)]
    public static unsafe extern Size IPool_count(nint handle);
}