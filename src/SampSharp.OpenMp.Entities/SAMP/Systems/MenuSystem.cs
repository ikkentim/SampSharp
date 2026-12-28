using SampSharp.OpenMp.Core.Api;

namespace SampSharp.Entities.SAMP;

internal sealed class MenuSystem : DisposableSystem, IMenuEventHandler
{
    private readonly IOmpEntityProvider _entityProvider;
    private readonly IEventDispatcher _eventDispatcher;

    public MenuSystem(IEventDispatcher eventDispatcher, IOmpEntityProvider entityProvider, SampSharpEnvironment environment)
    {
        _eventDispatcher = eventDispatcher;
        _entityProvider = entityProvider;
        unsafe
        {
            AddDisposable(environment.AddEventHandler<IMenusComponent, IMenuEventHandler>(x => x.GetEventDispatcher(), this));
        }
    }

    public void OnPlayerSelectedMenuRow(IPlayer player, byte row)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerSelectedMenuRow",
                _entityProvider.GetEntity(player),
                row);
        }
    }

    public void OnPlayerExitedMenu(IPlayer player)
    {
        unsafe
        {
            _eventDispatcher.Invoke("OnPlayerExitedMenu",
                _entityProvider.GetEntity(player));
        }
    }
}