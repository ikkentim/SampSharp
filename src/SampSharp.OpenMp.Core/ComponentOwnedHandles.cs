using SampSharp.OpenMp.Core.Api;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Lists the objects which open.mp frees along with a component, but which have an address of their own: its event
/// dispatchers and its network. Their members have to know about it as well, see <see cref="HandleGuard" />.
/// </summary>
internal static class ComponentOwnedHandles
{
    private static readonly Entry[] _entries =
    [
        For<IActorsComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<ICheckpointsComponent>(x => [x.GetEventDispatcher().Handle]),
        For<IClassesComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<IConsoleComponent>(x => [x.GetEventDispatcher().Handle]),
        For<ICustomModelsComponent>(x => [x.GetEventDispatcher().Handle]),
        For<IDialogsComponent>(x => [x.GetEventDispatcher().Handle]),
        For<IGangZonesComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<IMenusComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<INPCComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<IObjectsComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<IPickupsComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<ITextDrawsComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle]),
        For<ITextLabelsComponent>(x => [x.GetPoolEventDispatcher().Handle]),
        For<IVehiclesComponent>(x => [x.GetEventDispatcher().Handle, x.GetPoolEventDispatcher().Handle])
    ];

    /// <summary>
    /// Gets the component types of which the dispatchers are listed.
    /// </summary>
    public static IEnumerable<Type> ComponentTypes => _entries.Select(x => x.ComponentType);

    /// <summary>
    /// Gets the handles of the objects which are part of the specified <paramref name="component" />. Must be called
    /// before open.mp frees the component.
    /// </summary>
    public static IEnumerable<nint> Get(IComponentList components, IComponent component)
    {
        var result = new List<nint>();

        foreach (var entry in _entries)
        {
            result.AddRange(entry.GetHandles(components, component));
        }

        ComponentType type;
        unsafe
        {
            type = component.GetComponentType();
        }

        // Network components are not all known by their ID; the NPC component is one of them too.
        if (type == ComponentType.Network)
        {
            result.AddRange(GetNetworkHandles(component));
        }

        return result;
    }

    private static nint[] GetNetworkHandles(IComponent component)
    {
        nint handle;
        unsafe
        {
            handle = INetworkComponent.FromComponentHandle(component.Handle);
        }

        INetworkComponent networkComponent;
        unsafe
        {
            networkComponent = *(INetworkComponent*)&handle;
        }

        var network = networkComponent.GetNetwork();

        if (!network.HasValue)
        {
            return [handle];
        }

        return
        [
            handle,
            network.Handle,
            network.GetEventDispatcher().Handle,
            network.GetInEventDispatcher().Handle,
            network.GetOutEventDispatcher().Handle,
            network.GetPerRPCInEventDispatcher().Handle,
            network.GetPerPacketInEventDispatcher().Handle,
            network.GetPerRPCOutEventDispatcher().Handle,
            network.GetPerPacketOutEventDispatcher().Handle
        ];
    }

    private static Entry For<T>(Func<T, nint[]> dispatchers) where T : unmanaged, IComponent.IManagedInterface
    {
        return new Entry(typeof(T), (components, component) =>
        {
            if (components.QueryComponent(T.ComponentId) != component)
            {
                return [];
            }

            // IComponent is not the first base of every component, so the typed handle may differ
            var typed = components.QueryComponent<T>();

            nint handle;
            unsafe
            {
                handle = *(nint*)&typed;
            }

            return [handle, .. dispatchers(typed)];
        });
    }

    private sealed record Entry(Type ComponentType, Func<IComponentList, IComponent, nint[]> GetHandles);
}
