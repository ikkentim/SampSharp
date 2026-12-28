using System;
using System.Collections.Generic;
using System.Linq;

namespace SampSharp.CodeGeneration.Shared.Helpers;

public static class EnumerableExtensions
{
    public static IEnumerable<T> WhereNotNull<T>(this IEnumerable<T?> source) where T : class
    {
        foreach (var item in source)
        {
            if (item != null)
            {
                yield return item;
            }
        }
    }

    public static EquatableArray<T> ToEquatableArray<T>(this IEnumerable<T> source) where T : IEquatable<T>
    {
        return new EquatableArray<T>(source.ToArray());
    }
}
