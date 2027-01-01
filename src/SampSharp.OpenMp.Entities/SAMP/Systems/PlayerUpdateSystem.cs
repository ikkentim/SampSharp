using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.Entities.SAMP;

internal sealed class PlayerUpdateSystem : DisposableSystem, IPlayerUpdateEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public PlayerUpdateSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        AddDisposable(environment.AddEventHandler(x => x.GetPlayers().GetPlayerUpdateDispatcher(), this));
    }

    public bool OnPlayerUpdate(IPlayer player, TimePoint now)
    {
        unsafe
        {
            // The entity is obtained either way, as that creates the player component if it does not exist yet.
            var entity = _entityProvider.GetEntity(player);
            return !_eventDispatcher.IsHandled("OnPlayerUpdate") ||
                   _eventDispatcher.InvokeAs("OnPlayerUpdate", true, entity, now);
        }
    }
}