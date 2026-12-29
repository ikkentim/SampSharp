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

    // Null while the server runs, so the check costs a single field read. Replaced instead of changed, as other threads
    // may read it.
    private static volatile nint[]? _freed;
    private static volatile bool _shutDown;

    /// <summary>
    /// Throws an <see cref="InvalidOperationException" /> if open.mp has freed the object of the specified
    /// <paramref name="handle" />, which happens while the server shuts down.
    /// </summary>
    /// <param name="handle">The handle the member is called on.</param>
    /// <param name="member">The name of the called member.</param>
    /// <exception cref="InvalidOperationException">Thrown if the object has been freed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void ThrowIfFreed(nint handle, string member)
    {
        var freed = _freed;
        if (freed != null)
        {
            ThrowIfFreedCore(freed, handle, member);
        }
    }

    internal static void MarkFreed(params ReadOnlySpan<nint> handles)
    {
        _freed = [.. _freed ?? [], .. handles];
    }

    internal static void MarkShutDown()
    {
        _shutDown = true;
        _freed ??= [];
    }

    // for tests
    internal static void Reset()
    {
        _freed = null;
        _shutDown = false;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowIfFreedCore(nint[] freed, nint handle, string member)
    {
        if (_shutDown || Array.IndexOf(freed, handle) >= 0)
        {
            throw new InvalidOperationException($"Cannot call '{member}': open.mp has already freed the object, as the server is shutting down.");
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
