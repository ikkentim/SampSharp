using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void PoolDelegate(nint entry);