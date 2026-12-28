using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core;

// Delegates default to stdcall on 32-bit Windows, while the component calls its callbacks as cdecl.
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
internal delegate void NativeCallback();
