using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Provides methods to work with structs which represent pointers to open.mp interfaces.
/// </summary>
internal static class StructPointer
{
    /// <summary>
    /// Reinterprets the given pointer as an open.mp pointer struct of type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The open.mp pointer struct type.</typeparam>
    /// <param name="pointer">The pointer to reinterpret.</param>
    /// <returns>The open.mp pointer type.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T AsStruct<T>(nint pointer) where T : unmanaged, IUnmanagedInterface
    {
        unsafe
        {
            Debug.Assert(sizeof(T) == sizeof(nint));
            return *(T*)&pointer;
        }
    }

    /// <summary>
    /// Dereference the given pointer and return the value as a struct of type <typeparamref name="T" />.
    /// </summary>
    /// <typeparam name="T">The unmanaged type the pointer points to.</typeparam>
    /// <param name="pointer">The pointer to dereference.</param>
    /// <returns>The dereferenced value.</returns>
    /// <safety>Native objects passed in or returned must not be used after open.mp has destroyed them.</safety>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe T Dereference<T>(nint pointer) where T : unmanaged
    {
        unsafe
        {
            return *(T*)pointer;
        }
    }
}