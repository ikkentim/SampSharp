using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class EventDispatcherTests
{
    private const string EventName = "OnTest";

    private sealed class TrueSystem : ISystem
    {
        [Event]
        public bool OnTest() => true;
    }

    private sealed class FalseSystem : ISystem
    {
        [Event]
        public bool OnTest() => false;
    }

    private sealed class PendingTaskSystem : ISystem
    {
        [Event]
        public Task OnTest() => new TaskCompletionSource().Task;
    }

    private sealed class CompletedTaskSystem : ISystem
    {
        [Event]
        public Task OnTest() => Task.CompletedTask;
    }

    private sealed class TrueTaskSystem : ISystem
    {
        [Event]
        public Task<bool> OnTest() => Task.FromResult(true);
    }

    private sealed class FalseTaskSystem : ISystem
    {
        [Event]
        public Task<bool> OnTest() => Task.FromResult(false);
    }

    private sealed class ValuesSystem : ISystem
    {
        public List<object> Received { get; } = [];

        [Event]
        public void OnValues(int number, long widened, DayOfWeek day, IServiceProvider services)
        {
            Received.AddRange([number, widened, day]);
        }

        [Event]
        public bool OnEntity(TestComponent component, int number)
        {
            Received.AddRange([component, number]);
            return true;
        }
    }

    private sealed class ThrowingSystem : ISystem
    {
        [Event]
        public bool OnTest() => throw new InvalidOperationException();
    }

    private sealed class TestComponent : Component;

    private sealed class NumberSystem : ISystem
    {
        [Event]
        public int OnNumber(int number) => number * 2;

        [Event]
        public void OnComponentAdded(TestComponent component)
        {
        }
    }

    private struct CustomTuple : ITuple
    {
        public readonly int Length => 0;
        public readonly object this[int index] => throw new IndexOutOfRangeException();
    }

    private static EventDispatcher CreateDispatcher(params Type[] systemTypes)
    {
        return CreateDispatcher(new EntityManager(), out _, systemTypes);
    }

    private static EventDispatcher CreateDispatcher(IEntityManager entityManager, out IServiceProvider serviceProvider,
        params Type[] systemTypes)
    {
        var services = new ServiceCollection();
        foreach (var type in systemTypes)
        {
            services.AddSingleton(type);
        }

        Action? load = null;
        var registry = new Mock<ISystemRegistry>();
        registry.Setup(r => r.GetSystemTypes()).Returns(systemTypes);
        registry.Setup(r => r.Register(It.IsAny<Action>())).Callback<Action>(a => load = a);

        serviceProvider = services.BuildServiceProvider();
        var dispatcher = new EventDispatcher(serviceProvider, entityManager,
            NullLogger<EventDispatcher>.Instance, registry.Object, Mock.Of<IUnhandledExceptionHandler>());
        load!();

        return dispatcher;
    }

    [Theory]
    [InlineData(true, typeof(FalseSystem), typeof(TrueSystem), false)]
    [InlineData(true, typeof(TrueSystem), typeof(FalseSystem), false)]
    [InlineData(false, typeof(TrueSystem), typeof(FalseSystem), true)]
    [InlineData(false, typeof(FalseSystem), typeof(TrueSystem), true)]
    public void InvokeAs_should_keep_non_default_result_when_another_handler_returns_default(bool defaultValue,
        Type first, Type second, bool expected)
    {
        var dispatcher = CreateDispatcher(first, second);

        dispatcher.InvokeAs(EventName, defaultValue).ShouldBe(expected);
    }

    [Theory]
    [InlineData(true, typeof(TrueSystem))]
    [InlineData(false, typeof(FalseSystem))]
    public void Middleware_should_receive_bool_when_handlers_return_default(bool defaultValue, Type system)
    {
        var dispatcher = CreateDispatcher(system);
        object? seen = null;
        dispatcher.UseMiddleware(EventName, next => context => seen = next(context));

        dispatcher.InvokeAs(EventName, defaultValue).ShouldBe(defaultValue);

        seen.ShouldBe(defaultValue);
    }

    [Theory]
    [InlineData(true, typeof(FalseSystem), typeof(PendingTaskSystem), false)]
    [InlineData(true, typeof(FalseSystem), typeof(CompletedTaskSystem), false)]
    [InlineData(false, typeof(TrueSystem), typeof(PendingTaskSystem), true)]
    [InlineData(false, typeof(PendingTaskSystem), typeof(TrueSystem), true)]
    [InlineData(true, typeof(FalseSystem), typeof(TrueTaskSystem), false)]
    [InlineData(true, typeof(FalseTaskSystem), typeof(TrueSystem), false)]
    [InlineData(false, typeof(TrueTaskSystem), typeof(FalseSystem), true)]
    public void InvokeAs_should_keep_non_default_result_when_another_handler_returns_task(bool defaultValue,
        Type first, Type second, bool expected)
    {
        var dispatcher = CreateDispatcher(first, second);

        dispatcher.InvokeAs(EventName, defaultValue).ShouldBe(expected);
    }

    [Theory]
    [InlineData(true, typeof(TrueSystem))]
    [InlineData(true, typeof(FalseSystem))]
    [InlineData(false, typeof(TrueSystem))]
    [InlineData(false, typeof(FalseSystem))]
    public void InvokeAs_should_not_allocate_for_bool_result(bool defaultValue, Type system)
    {
        var dispatcher = CreateDispatcher(system);
        dispatcher.InvokeAs(EventName, defaultValue);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
        {
            dispatcher.InvokeAs(EventName, defaultValue);
        }

        (GC.GetAllocatedBytesForCurrentThread() - before).ShouldBe(0);
    }

    [Fact]
    public void Middleware_should_receive_task_when_no_handler_returns_bool()
    {
        var dispatcher = CreateDispatcher(typeof(PendingTaskSystem));
        object? seen = null;
        dispatcher.UseMiddleware(EventName, next => context => seen = next(context));

        dispatcher.InvokeAs(EventName, false).ShouldBeFalse();

        seen.ShouldBeAssignableTo<Task>();
    }

    [Theory]
    [InlineData(true, typeof(FalseSystem), typeof(TrueSystem), false)]
    [InlineData(false, typeof(TrueSystem), typeof(FalseSystem), true)]
    [InlineData(true, typeof(FalseSystem), typeof(TrueTaskSystem), false)]
    [InlineData(false, typeof(TrueSystem), typeof(PendingTaskSystem), true)]
    [InlineData(true, typeof(ThrowingSystem), typeof(ThrowingSystem), true)]
    public void InvokeAsUnboxed_should_return_the_same_as_InvokeAs(bool defaultValue, Type first, Type second, bool expected)
    {
        var dispatcher = CreateDispatcher(first, second);

        dispatcher.InvokeAsUnboxed(EventName, defaultValue, default(ValueTuple)).ShouldBe(expected);
        dispatcher.InvokeAs(EventName, defaultValue).ShouldBe(expected);
    }

    [Fact]
    public void InvokeUnboxed_should_pass_and_convert_arguments()
    {
        var dispatcher = CreateDispatcher(new EntityManager(), out var services, typeof(ValuesSystem));

        dispatcher.InvokeUnboxed("OnValues", (1, 2, DayOfWeek.Friday));

        services.GetRequiredService<ValuesSystem>().Received.ShouldBe([1, 2L, DayOfWeek.Friday]);
    }

    [Fact]
    public void InvokeAsUnboxed_should_pass_component_of_entity()
    {
        var manager = new EntityManager();
        var entity = EntityId.NewEntityId();
        var component = manager.AddComponent<TestComponent>(entity);
        var dispatcher = CreateDispatcher(manager, out var services, typeof(ValuesSystem));

        dispatcher.InvokeAsUnboxed("OnEntity", false, (entity, 3)).ShouldBeTrue();
        dispatcher.InvokeAsUnboxed("OnEntity", false, (component, 4)).ShouldBeTrue();

        services.GetRequiredService<ValuesSystem>().Received.ShouldBe([component, 3, component, 4]);
    }

    [Fact]
    public void InvokeAsUnboxed_should_skip_handler_when_entity_lacks_component()
    {
        var dispatcher = CreateDispatcher(new EntityManager(), out var services, typeof(ValuesSystem));

        dispatcher.InvokeAsUnboxed("OnEntity", false, (EntityId.NewEntityId(), 3)).ShouldBeFalse();

        services.GetRequiredService<ValuesSystem>().Received.ShouldBeEmpty();
    }

    [Fact]
    public void InvokeAsUnboxed_should_pass_boxed_arguments_to_middleware()
    {
        var dispatcher = CreateDispatcher(new EntityManager(), out var services, typeof(ValuesSystem));
        object[]? seen = null;
        dispatcher.UseMiddleware("OnValues", next => context =>
        {
            seen = context.Arguments;
            return next(context);
        });

        dispatcher.InvokeUnboxed("OnValues", (1, 2, DayOfWeek.Friday));

        seen.ShouldBe([1, 2, DayOfWeek.Friday]);
        services.GetRequiredService<ValuesSystem>().Received.Count.ShouldBe(3);
    }

    [Fact]
    public void InvokeAsUnboxed_should_not_allocate()
    {
        var manager = new EntityManager();
        var entity = EntityId.NewEntityId();
        manager.AddComponent<TestComponent>(entity);
        var dispatcher = CreateDispatcher(manager, out _, typeof(AllocationFreeSystem));
        dispatcher.InvokeAsUnboxed(EventName, true, (entity, 1.5f));

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 100; i++)
        {
            dispatcher.InvokeAsUnboxed(EventName, true, (entity, 1.5f));
            dispatcher.InvokeAsUnboxed("OnOther", true, (entity, 1.5f));
        }

        (GC.GetAllocatedBytesForCurrentThread() - before).ShouldBe(0);
    }

    [Fact]
    public void InvokeAsUnboxed_should_return_result_of_any_type()
    {
        var dispatcher = CreateDispatcher(typeof(NumberSystem));

        dispatcher.InvokeAsUnboxed("OnNumber", 0, ValueTuple.Create(21)).ShouldBe(42);
        dispatcher.InvokeAsUnboxed("OnOther", "none", ValueTuple.Create(21)).ShouldBe("none");
    }

    [Fact]
    public void InvokeUnboxed_should_reject_tuple_of_more_than_seven_items()
    {
        var dispatcher = CreateDispatcher();

        Should.Throw<ArgumentException>(() => dispatcher.InvokeUnboxed(EventName, (1, 2, 3, 4, 5, 6, 7, 8)));
    }

    [Fact]
    public void InvokeAsUnboxed_should_reject_other_type_of_tuple()
    {
        var dispatcher = CreateDispatcher();

        Should.Throw<ArgumentException>(() => dispatcher.InvokeAsUnboxed(EventName, true, new CustomTuple()));
    }

    private sealed class AllocationFreeSystem : ISystem
    {
        [Event]
        public bool OnTest(TestComponent component, float amount) => true;
    }
}
