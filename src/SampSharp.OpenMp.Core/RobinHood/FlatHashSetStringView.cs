using System.Collections;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.RobinHood;

/// <summary>
/// Represent a pointer to an <c>robin_hood::unordered_flat_set</c> of <see cref="StringView" /> values.  <c>robin_hood::unordered_flat_set</c> is part of the <c>robin_hood</c> C++
/// library.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "Match native type name")]
public readonly struct FlatHashSetStringView : IReadOnlyCollection<string?>
{
    private readonly nint _data;

    /// <summary>
    /// Gets the number of elements in this set.
    /// </summary>
    public int Count
    {
        get
        {
            if (_data == 0)
            {
                return 0;
            }

            unsafe
            {
                return RobinHoodInterop.FlatHashSetStringView_size(_data).Value.ToInt32();
            }
        }
    }

    /// <inheritdoc />
    public IEnumerator<string?> GetEnumerator()
    {
        var iter = Begin();

        while (iter != End())
        {
            yield return iter.Get<StringView>().ToString();
            iter = Next(iter);
        }
    }

    private FlatPtrHashSetIterator Begin()
    {
        if (_data == 0)
        {
            return default;
        }

        unsafe
        {
            return RobinHoodInterop.FlatHashSetStringView_begin(_data);
        }
    }

    private FlatPtrHashSetIterator End()
    {
        if (_data == 0)
        {
            return default;
        }

        unsafe
        {
            return RobinHoodInterop.FlatHashSetStringView_end(_data);
        }
    }

    private static FlatPtrHashSetIterator Next(FlatPtrHashSetIterator iterator)
    {
        unsafe
        {
            return RobinHoodInterop.FlatHashSetStringView_inc(iterator);
        }
    }

    /// <summary>
    /// Adds a value to this set.
    /// </summary>
    /// <param name="value">The value to add.</param>
    public void Emplace(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (_data == 0)
        {
            throw new InvalidOperationException("The set has no native counterpart.");
        }

        scoped StringViewMarshaller.ManagedToNative valueMarshaller = new();

        try
        {
            Span<byte> buffer = stackalloc byte[StringViewMarshaller.ManagedToNative.BufferSize];
            valueMarshaller.FromManaged(value, buffer);
            unsafe
            {
                var valueMarshalled = valueMarshaller.ToUnmanaged();
                RobinHoodInterop.FlatHashSetStringView_emplace(_data, valueMarshalled);
            }
        }
        finally
        {
            valueMarshaller.Free();
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}