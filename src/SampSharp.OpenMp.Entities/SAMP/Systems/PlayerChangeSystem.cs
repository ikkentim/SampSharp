using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerChangeSystem : DisposableSystem, IPlayerChangeEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerChangeSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerChangeDispatcher(), this));
    }

    public void OnPlayerScoreChange(IPlayer player, int score)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerScoreChange", _entityProvider.GetEntity(player), score);
        }
    }

    public void OnPlayerNameChange(IPlayer player, string oldName)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerNameChange", _entityProvider.GetEntity(player), oldName);
        }
    }

    public void OnPlayerInteriorChange(IPlayer player, uint newInterior, uint oldInterior)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerInteriorChange", _entityProvider.GetEntity(player), newInterior, oldInterior);
        }
    }

    public void OnPlayerStateChange(IPlayer player, OpenMp.Core.Api.PlayerState newState, OpenMp.Core.Api.PlayerState oldState)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerStateChange", _entityProvider.GetEntity(player), newState, oldState);
        }
    }

    public void OnPlayerKeyStateChange(IPlayer player, uint newKeys, uint oldKeys)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerKeyStateChange", _entityProvider.GetEntity(player), newKeys, oldKeys);
        }
    }
}