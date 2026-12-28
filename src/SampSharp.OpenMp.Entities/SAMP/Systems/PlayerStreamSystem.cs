using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerStreamSystem : DisposableSystem, IPlayerStreamEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerStreamSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        unsafe
        {
            AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerStreamDispatcher(), this));
        }
    }

    public void OnPlayerStreamIn(IPlayer player, IPlayer forPlayer)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerStreamIn", _entityProvider.GetEntity(player), _entityProvider.GetEntity(forPlayer));
        }
    }

    public void OnPlayerStreamOut(IPlayer player, IPlayer forPlayer)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerStreamOut", _entityProvider.GetEntity(player), _entityProvider.GetEntity(forPlayer));
        }
    }
}