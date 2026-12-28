using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace SampSharp.CodeGeneration.Shared.Helpers;

/// <summary>
/// An immutable array with value equality, for use in the models of incremental generator pipelines.
/// </summary>
public readonly struct EquatableArray<T>(T[] array) : IEquatable<EquatableArray<T>>, IReadOnlyList<T>
    where T : IEquatable<T>
{
    private readonly T[]? _array = array;

    private T[] Array => _array ?? [];

    public int Count => Array.Length;

    public T this[int index] => Array[index];

    public bool Equals(EquatableArray<T> other)
    {
        return Array.SequenceEqual(other.Array);
    }

    public override bool Equals(object? obj)
    {
        return obj is EquatableArray<T> other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Array.Aggregate(17, (hash, item) => unchecked(hash * 31 + item.GetHashCode()));
    }

    public static bool operator ==(EquatableArray<T> left, EquatableArray<T> right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(EquatableArray<T> left, EquatableArray<T> right)
    {
        return !left.Equals(right);
    }

    public IEnumerator<T> GetEnumerator()
    {
        return ((IEnumerable<T>)Array).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
