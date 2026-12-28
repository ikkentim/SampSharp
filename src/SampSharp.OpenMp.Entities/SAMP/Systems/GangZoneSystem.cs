using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class GangZoneSystem : DisposableSystem, IGangZoneEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public GangZoneSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        unsafe
        {
            AddDisposable(environment.AddEventHandler<IGangZonesComponent, IGangZoneEventHandler>(x => x.GetEventDispatcher(), this));
        }
    }

    public void OnPlayerEnterGangZone(IPlayer player, IGangZone zone) =>
        Dispatch("OnPlayerEnterGangZone", "OnPlayerEnterPlayerGangZone", player, zone);

    public void OnPlayerLeaveGangZone(IPlayer player, IGangZone zone) =>
        Dispatch("OnPlayerLeaveGangZone", "OnPlayerLeavePlayerGangZone", player, zone);

    public void OnPlayerClickGangZone(IPlayer player, IGangZone zone) =>
        Dispatch("OnPlayerClickGangZone", "OnPlayerClickPlayerGangZone", player, zone);

    private void Dispatch(string globalName, string perPlayerName, IPlayer player, IGangZone zone)
    {
        unsafe
        {
            var name = zone.GetLegacyPlayer().HasValue ? perPlayerName : globalName;
            _eventDispatcher.Invoke(name, _entityProvider.GetEntity(player), _entityProvider.GetEntity(zone));
        }
    }
}