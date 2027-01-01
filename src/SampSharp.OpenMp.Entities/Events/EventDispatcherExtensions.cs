using System.Runtime.CompilerServices;

namespace SampSharp.Entities;

/// <summary>
/// Dispatching for events which are raised often, with the arguments as a value tuple so they are not boxed.
/// </summary>
internal static class EventDispatcherExtensions
{
    public static void InvokeUnboxed<TArgs>(this IEventDispatcher eventDispatcher, string name, TArgs arguments)
        where TArgs : struct, ITuple
    {
        if (eventDispatcher is EventDispatcher dispatcher)
        {
            dispatcher.InvokeUnboxed(name, arguments);
        }
        else
        {
            eventDispatcher.Invoke(name, Box(arguments));
        }
    }

    public static bool InvokeAsUnboxed<TArgs>(this IEventDispatcher eventDispatcher, string name, bool defaultValue, TArgs arguments)
        where TArgs : struct, ITuple
    {
        return eventDispatcher is EventDispatcher dispatcher
            ? dispatcher.InvokeAsUnboxed(name, defaultValue, arguments)
            : eventDispatcher.InvokeAs(name, defaultValue, Box(arguments));
    }

    public static object[] Box<TArgs>(TArgs arguments) where TArgs : struct, ITuple
    {
        var result = new object[arguments.Length];

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = arguments[i]!;
        }

        return result;
    }
}
