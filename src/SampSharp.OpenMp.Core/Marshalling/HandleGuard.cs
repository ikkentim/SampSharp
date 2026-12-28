using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Guards calls into open.mp against empty handles. Used by generated code.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class HandleGuard
{
    /// <summary>
    /// Throws an <see cref="InvalidOperationException" /> if the specified <paramref name="handle" /> is empty.
    /// </summary>
    /// <param name="handle">The handle the member is called on.</param>
    /// <param name="member">The name of the called member.</param>
    /// <exception cref="InvalidOperationException">Thrown if the handle is empty.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ThrowIfEmpty(nint handle, string member)
    {
        if (handle == 0)
        {
            ThrowEmpty(member);
        }
    }

    // kept out of line so the throw does not end up in the callers
    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowEmpty(string member)
    {
        throw new InvalidOperationException($"Cannot call '{member}' on an empty handle.");
    }
}
