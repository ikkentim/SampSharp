using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerCheckSystem : DisposableSystem, IPlayerCheckEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerCheckSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        unsafe
        {
            AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerCheckDispatcher(), this));
        }
    }

    public void OnClientCheckResponse(IPlayer player, int actionType, int address, int results)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnClientCheckResponse", _entityProvider.GetEntity(player), actionType, address, results);
        }
    }
}