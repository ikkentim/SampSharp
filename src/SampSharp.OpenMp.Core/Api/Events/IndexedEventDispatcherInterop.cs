using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

internal static class IndexedEventDispatcherInterop
{
    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IIndexedEventDispatcher_count", ExactSpelling = true)]
    public static unsafe extern Size Count(nint dispatcherHandle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IIndexedEventDispatcher_count_index", ExactSpelling = true)]
    public static unsafe extern Size Count(nint dispatcherHandle, Size index);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IIndexedEventDispatcher_addEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool AddEventHandler(nint dispatcherHandle, nint handlerHandle, Size index, EventPriority priority);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IIndexedEventDispatcher_removeEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool RemoveEventHandler(nint dispatcherHandle, nint handlerHandle, Size index);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IIndexedEventDispatcher_hasEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool HasEventHandler(nint dispatcherHandle, nint handlerHandle, Size index, out EventPriority priority);
}