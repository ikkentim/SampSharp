using System.Reflection.Metadata;
using SampSharp.Entities;

[assembly: MetadataUpdateHandler(typeof(HotReload))]

namespace SampSharp.Entities;

/// <summary>
/// Notifies the services which scan the systems that hot reload has changed the code.
/// </summary>
internal static class HotReload
{
    private static event Action? Updated;

    /// <summary>
    /// Invokes <paramref name="handler" /> on the main thread after each hot reload update.
    /// </summary>
    public static void Register(Action handler)
    {
        var mainThread = SynchronizationContext.Current;

        if (!MetadataUpdater.IsSupported || mainThread == null)
        {
            return;
        }

        // The update handler is called on the thread of the hot reload agent
        Updated += () => mainThread.Post(_ => handler(), null);
    }

    public static void UpdateApplication(Type[]? updatedTypes)
    {
        Updated?.Invoke();
    }
}
