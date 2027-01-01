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

    private static EventDispatcher CreateDispatcher(params Type[] systemTypes)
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

        var dispatcher = new EventDispatcher(services.BuildServiceProvider(), Mock.Of<IEntityManager>(),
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
    public void Middleware_should_receive_MethodResult_when_handlers_return_default(bool defaultValue, Type system)
    {
        var dispatcher = CreateDispatcher(system);
        object? seen = null;
        dispatcher.UseMiddleware(EventName, next => context => seen = next(context));

        dispatcher.InvokeAs(EventName, defaultValue).ShouldBe(defaultValue);

        seen.ShouldBe(MethodResult.From(defaultValue));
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

    [Fact]
    public void IsHandled_should_be_false_for_event_without_handlers_or_middleware()
    {
        var dispatcher = CreateDispatcher(typeof(TrueSystem));

        dispatcher.IsHandled("OnOther").ShouldBeFalse();
    }

    [Fact]
    public void IsHandled_should_be_true_for_event_with_handler()
    {
        var dispatcher = CreateDispatcher(typeof(TrueSystem));

        dispatcher.IsHandled(EventName).ShouldBeTrue();
    }

    [Fact]
    public void IsHandled_should_be_true_for_event_with_middleware_only()
    {
        var dispatcher = CreateDispatcher();
        dispatcher.UseMiddleware(EventName, next => next);

        dispatcher.IsHandled(EventName).ShouldBeTrue();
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
}
