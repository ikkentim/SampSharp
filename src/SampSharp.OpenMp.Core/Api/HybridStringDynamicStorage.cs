using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

internal readonly struct HybridStringDynamicStorage
{
    public readonly unsafe byte* Data;
    public readonly unsafe delegate* unmanaged[Cdecl]<nint, void> FreePointer;

    private unsafe HybridStringDynamicStorage(byte* data, delegate* unmanaged[Cdecl]<nint, void> freePointer)
    {
        unsafe
        {
            Data = data;
            FreePointer = freePointer;
        }
    }

    public static HybridStringDynamicStorage Allocate(int length)
    {
        unsafe
        {
            var data = (byte*)Marshal.AllocHGlobal(length);
            return new HybridStringDynamicStorage(data, &Free);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static void Free(nint data)
    {
        unsafe
        {
            Marshal.FreeHGlobal(data);
        }
    }
}