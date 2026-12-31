using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerConnectSystem : DisposableSystem, IPlayerConnectEventHandler, IPoolEventHandler<IPlayer>
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerConnectSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerConnectDispatcher(), this));
        AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPoolEventDispatcher(), this));
    }

    public void OnIncomingConnection(IPlayer player, string ipAddress, ushort port)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnIncomingConnection", _entityProvider.GetEntity(player), ipAddress, port);
        }
    }

    public void OnPlayerConnect(IPlayer player)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerConnect", _entityProvider.GetEntity(player));
        }
    }

    public void OnPlayerDisconnect(IPlayer player, PeerDisconnectReason reason)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerDisconnect", _entityProvider.GetEntity(player), reason);
        }
    }

    public void OnPoolEntryCreated(IPlayer entry)
    {
    }

    public void OnPoolEntryDestroyed(IPlayer entry)
    {
        // The last moment at which the player can still be used. open.mp frees the extension, which would otherwise
        // destroy the entity, while it is destructing the player.
        unsafe
        {
            entry.TryGetExtension<ComponentExtension>()?.DestroyEntity();
        }
    }

    public void OnPlayerClientInit(IPlayer player)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerClientInit", _entityProvider.GetEntity(player));
        }
    }
}