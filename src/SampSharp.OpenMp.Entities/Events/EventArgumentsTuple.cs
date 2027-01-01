using System.Runtime.CompilerServices;

namespace SampSharp.Entities;

/// <summary>
/// The arguments of an event which are passed as a value tuple.
/// </summary>
internal static class EventArgumentsTuple
{
    /// <summary>
    /// Throws if <typeparamref name="TArgs" /> is not a value tuple of at most seven items. A longer tuple nests its
    /// items, and another type which implements <see cref="ITuple" /> does not have the fields which are read.
    /// </summary>
    public static void ThrowIfUnsupported<TArgs>() where TArgs : struct, ITuple
    {
        if (!Support<TArgs>.IsSupported)
        {
            throw new ArgumentException(
                $"The arguments of an event must be a value tuple of at most seven items, not {typeof(TArgs)}.", "arguments");
        }
    }

    public static object[] Box<TArgs>(TArgs arguments) where TArgs : struct, ITuple
    {
        ThrowIfUnsupported<TArgs>();

        var result = new object[arguments.Length];

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = arguments[i]!;
        }

        return result;
    }

    private static class Support<TArgs>
    {
        public static readonly bool IsSupported = IsValueTuple(typeof(TArgs));

        private static bool IsValueTuple(Type type)
        {
            if (type == typeof(ValueTuple))
            {
                return true;
            }

            if (!type.IsGenericType)
            {
                return false;
            }

            var definition = type.GetGenericTypeDefinition();

            return definition == typeof(ValueTuple<>) || definition == typeof(ValueTuple<,>) ||
                   definition == typeof(ValueTuple<,,>) || definition == typeof(ValueTuple<,,,>) ||
                   definition == typeof(ValueTuple<,,,,>) || definition == typeof(ValueTuple<,,,,,>) ||
                   definition == typeof(ValueTuple<,,,,,,>);
        }
    }
}
