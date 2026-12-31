using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class ComponentEventTests
{
    private sealed class Hud : Component;

    private sealed class Other : Component;

    private sealed class SelfDestroying : Component
    {
        protected override void OnInitializeComponent() => Destroy();
    }

    private sealed class Log
    {
        public List<string> Entries { get; } = [];
    }

    private sealed class RecordingSystem(Log log) : ISystem
    {
        [Event]
        public void OnComponentAdded(Hud hud) => log.Entries.Add($"added hud {hud.IsComponentAlive}");

        [Event]
        public void OnComponentDestroying(Hud hud) => log.Entries.Add($"destroyed hud {hud.IsComponentAlive}");

        [Event]
        public void OnComponentAdded(Component component) => log.Entries.Add($"added {component.GetType().Name}");

        [Event]
        public void OnComponentDestroying(Component component) => log.Entries.Add($"destroyed {component.GetType().Name}");
    }

    private sealed class AddingSystem : ISystem
    {
        [Event]
        public void OnComponentAdded(Hud hud) => hud.AddComponent<Other>();
    }

    private sealed class DestroyingSystem : ISystem
    {
        [Event]
        public void OnComponentDestroying(Hud hud) => hud.Destroy();
    }

    private sealed class OwnerSystem(Log log) : ISystem
    {
        [Event]
        public void OnComponentDestroying(Hud hud, EntityId owner) =>
            log.Entries.Add($"entity {owner == hud.Entity} {hud.Manager.Exists(owner)}");

        [Event]
        public void OnComponentDestroying(Hud hud, Other owner) => log.Entries.Add($"component {owner.IsComponentAlive}");
    }

    [Fact]
    public void OnComponentDestroying_should_provide_the_owner_of_the_last_component()
    {
        var (manager, log) = Create(typeof(OwnerSystem));
        var entity = EntityId.NewEntityId();
        manager.AddComponent<Hud>(entity);

        manager.Destroy(entity);

        log.Entries.ShouldBe(["entity True True"]);
    }

    [Fact]
    public void OnComponentDestroying_should_provide_an_older_component_of_the_owner_when_the_entity_is_destroyed()
    {
        var (manager, log) = Create(typeof(OwnerSystem));
        var entity = EntityId.NewEntityId();
        manager.AddComponent<Other>(entity);
        manager.AddComponent<Hud>(entity);

        manager.Destroy(entity);

        log.Entries.ShouldBe(["entity True True", "component True"], ignoreOrder: true);
    }

    private static (EntityManager Manager, Log Log) Create(params Type[] systemTypes)
    {
        var services = new ServiceCollection().AddSingleton<Log>();
        foreach (var type in systemTypes)
        {
            services.AddSingleton(type);
        }

        Action? load = null;
        var registry = new Mock<ISystemRegistry>();
        registry.Setup(r => r.GetSystemTypes()).Returns(systemTypes);
        registry.Setup(r => r.Register(It.IsAny<Action>())).Callback<Action>(a => load = a);

        var provider = services.BuildServiceProvider();
        var manager = new EntityManager();
        _ = new EventDispatcher(provider, manager, NullLogger<EventDispatcher>.Instance, registry.Object,
            Mock.Of<IUnhandledExceptionHandler>());
        load!();

        return (manager, provider.GetRequiredService<Log>());
    }

    [Fact]
    public void OnComponentAdded_should_only_invoke_handlers_of_a_matching_type()
    {
        var (manager, log) = Create(typeof(RecordingSystem));

        manager.AddComponent<Other>(EntityId.NewEntityId());

        log.Entries.ShouldBe(["added Other"]);
    }

    [Fact]
    public void OnComponentDestroying_should_receive_a_living_component()
    {
        var (manager, log) = Create(typeof(RecordingSystem));
        var entity = EntityId.NewEntityId();
        manager.AddComponent<Hud>(entity);
        log.Entries.Clear();

        manager.Destroy(entity);

        log.Entries.ShouldBe(["destroyed hud True", "destroyed Hud"], ignoreOrder: true);
    }

    [Fact]
    public void OnComponentAdded_should_not_be_raised_when_component_destroys_itself_while_initializing()
    {
        var (manager, log) = Create(typeof(RecordingSystem));

        manager.AddComponent<SelfDestroying>(EntityId.NewEntityId());

        log.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void OnComponentAdded_should_keep_its_arguments_when_a_handler_adds_a_component()
    {
        var (manager, log) = Create(typeof(AddingSystem), typeof(RecordingSystem));

        manager.AddComponent<Hud>(EntityId.NewEntityId());

        log.Entries.ShouldBe(["added Other", "added hud True", "added Hud"], ignoreOrder: true);
    }

    [Fact]
    public void OnComponentDestroying_should_be_raised_once_when_a_handler_destroys_the_component()
    {
        var (manager, log) = Create(typeof(DestroyingSystem), typeof(RecordingSystem));
        var entity = EntityId.NewEntityId();
        manager.AddComponent<Hud>(entity);
        log.Entries.Clear();

        manager.Destroy(entity);

        log.Entries.Count.ShouldBe(2);
        manager.Exists(entity).ShouldBeFalse();
    }
}
