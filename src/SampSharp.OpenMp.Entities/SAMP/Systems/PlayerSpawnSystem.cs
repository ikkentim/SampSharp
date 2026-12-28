using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerSpawnSystem : DisposableSystem, IPlayerSpawnEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerSpawnSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        unsafe
        {
            AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerSpawnDispatcher(), this));
        }
    }

    public bool OnPlayerRequestSpawn(IPlayer player)
    {
        unsafe
        {
            return _eventDispatcher.InvokeAs("OnPlayerRequestSpawn", true, _entityProvider.GetEntity(player));
        }
    }

    public void OnPlayerSpawn(IPlayer player)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerSpawn", _entityProvider.GetEntity(player));
        }
    }
}