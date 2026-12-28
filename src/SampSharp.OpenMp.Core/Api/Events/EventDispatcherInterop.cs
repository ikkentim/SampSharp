using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

internal static class EventDispatcherInterop
{
    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IEventDispatcher_addEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool AddEventHandler(nint dispatcherHandle, nint handlerHandle, EventPriority priority);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IEventDispatcher_removeEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool RemoveEventHandler(nint dispatcherHandle, nint handlerHandle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IEventDispatcher_hasEventHandler", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool HasEventHandler(nint dispatcherHandle, nint handlerHandle, out EventPriority priority);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "IEventDispatcher_count", ExactSpelling = true)]
    public static unsafe extern Size Count(nint dispatcherHandle);
}