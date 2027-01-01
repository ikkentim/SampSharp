using BenchmarkDotNet.Attributes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Entities.Benchmarks;

/// <summary>
/// Dispatching an event with the arguments of OnPlayerUpdate, which is raised for every player every tick.
/// </summary>
[MemoryDiagnoser]
public class DispatchBenchmarks
{
    private const string EventName = "OnPlayerUpdate";

    private readonly EntityManager _manager = new();
    private EventDispatcher _unhandled = null!;
    private EventDispatcher _entityHandler = null!;
    private EventDispatcher _componentHandler = null!;
    private EntityId _entity;
    private readonly TimePoint _time = default;

    [GlobalSetup]
    public void Setup()
    {
        _entity = EntityId.NewEntityId();
        _manager.AddComponent<ActorComponent>(_entity);

        _unhandled = CreateDispatcher();
        _entityHandler = CreateDispatcher(typeof(EntityHandlerSystem));
        _componentHandler = CreateDispatcher(typeof(ComponentHandlerSystem));
    }

    [Benchmark]
    public bool Unhandled()
    {
        return _unhandled.InvokeAs(EventName, true, _entity, _time);
    }

    [Benchmark]
    public bool HandledWithEntity()
    {
        return _entityHandler.InvokeAs(EventName, true, _entity, _time);
    }

    [Benchmark]
    public bool HandledWithComponent()
    {
        return _componentHandler.InvokeAs(EventName, true, _entity, _time);
    }

    // As the systems which raise an event every tick do it: the arguments are a tuple, so they are not boxed.
    [Benchmark]
    public bool UnboxedUnhandled()
    {
        return _unhandled.InvokeAsUnboxed(EventName, true, (_entity, _time));
    }

    [Benchmark]
    public bool UnboxedHandledWithEntity()
    {
        return _entityHandler.InvokeAsUnboxed(EventName, true, (_entity, _time));
    }

    [Benchmark]
    public bool UnboxedHandledWithComponent()
    {
        return _componentHandler.InvokeAsUnboxed(EventName, true, (_entity, _time));
    }

    private EventDispatcher CreateDispatcher(params Type[] systemTypes)
    {
        var services = new ServiceCollection();

        foreach (var type in systemTypes)
        {
            services.AddSingleton(type);
        }

        var registry = new Registry(systemTypes);
        var dispatcher = new EventDispatcher(services.BuildServiceProvider(), _manager, NullLogger<EventDispatcher>.Instance, registry,
            new ExceptionHandler());
        registry.Load();

        return dispatcher;
    }

    private sealed class EntityHandlerSystem : ISystem
    {
        [Event]
        public bool OnPlayerUpdate(EntityId player, TimePoint now) => true;
    }

    private sealed class ComponentHandlerSystem : ISystem
    {
        [Event]
        public bool OnPlayerUpdate(ActorComponent player, TimePoint now) => true;
    }

    private sealed class Registry(Type[] systemTypes) : ISystemRegistry
    {
        private Action? _load;

        public ReadOnlyMemory<ISystem> Get(Type type) => default;

        public ReadOnlyMemory<ISystem> Get<TSystem>() where TSystem : ISystem => default;

        public ReadOnlyMemory<Type> GetSystemTypes() => systemTypes;

        public void Register(Action handler) => _load = handler;

        public void Load() => _load!();
    }

    private sealed class ExceptionHandler : IUnhandledExceptionHandler
    {
        public void Handle(string context, Exception exception) => throw exception;
    }
}
