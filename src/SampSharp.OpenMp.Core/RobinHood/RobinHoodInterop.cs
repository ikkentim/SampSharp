using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.RobinHood;

internal static class RobinHoodInterop
{
    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatPtrHashSet_begin(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatPtrHashSet_end(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatPtrHashSet_inc(FlatPtrHashSetIterator value);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern Size FlatPtrHashSet_size(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatHashSetStringView_begin(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatHashSetStringView_end(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern FlatPtrHashSetIterator FlatHashSetStringView_inc(FlatPtrHashSetIterator value);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern Size FlatHashSetStringView_size(nint data);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    public static unsafe extern void FlatHashSetStringView_emplace(nint data, StringView value);
}