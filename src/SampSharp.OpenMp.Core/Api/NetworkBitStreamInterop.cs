using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

internal static class NetworkBitStreamInterop
{
    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_create", ExactSpelling = true)]
    public static unsafe extern nint NetworkBitStream_create();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_delete", ExactSpelling = true)]
    public static unsafe extern void NetworkBitStream_delete(nint handle);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_writeCompressedString", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool NetworkBitStream_writeCompressedString(nint handle, StringView value);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_readCompressedString", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.I1)]
    public static unsafe extern bool NetworkBitStream_readCompressedString(nint handle, byte* buffer, int size);
}
