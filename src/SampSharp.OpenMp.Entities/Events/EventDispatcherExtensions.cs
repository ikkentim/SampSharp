namespace SampSharp.Entities;

internal static class EventDispatcherExtensions
{
    /// <summary>
    /// Returns <see langword="false" /> if invoking the event would only return the default value. Systems which raise an
    /// event every tick check this to avoid boxing the arguments.
    /// </summary>
    public static bool IsHandled(this IEventDispatcher eventDispatcher, string name)
    {
        return eventDispatcher is not EventDispatcher dispatcher || dispatcher.IsHandled(name);
    }
}
