using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

internal static unsafe partial class NetworkBitStreamInterop
{
    [LibraryImport("SampSharp", EntryPoint = "NetworkBitStream_create")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial nint NetworkBitStream_create();

    [LibraryImport("SampSharp", EntryPoint = "NetworkBitStream_delete")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    public static partial void NetworkBitStream_delete(nint handle);

    [LibraryImport("SampSharp", EntryPoint = "NetworkBitStream_writeCompressedString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool NetworkBitStream_writeCompressedString(nint handle,
        [MarshalUsing(typeof(StringViewMarshaller))] string value);

    [LibraryImport("SampSharp", EntryPoint = "NetworkBitStream_readCompressedString")]
    [UnmanagedCallConv(CallConvs = [typeof(CallConvCdecl)])]
    [return: MarshalAs(UnmanagedType.I1)]
    public static partial bool NetworkBitStream_readCompressedString(nint handle, byte* buffer, int size);
}
