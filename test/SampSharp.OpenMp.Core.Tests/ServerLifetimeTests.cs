using System.Reflection;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

// changes the static state of HandleGuard, so these tests must not run in parallel
[Collection(nameof(HandleGuard))]
public class ServerLifetimeTests : IDisposable
{
    public void Dispose()
    {
        HandleGuard.Reset();
    }

    [Fact]
    public void ComponentOwnedHandles_should_list_every_component_with_a_dispatcher()
    {
        var components = typeof(IComponent).Assembly.GetExportedTypes()
            .Where(x => x.IsValueType && typeof(IComponent.IManagedInterface).IsAssignableFrom(x))
            // the dispatchers of a network are found through the type of the component
            .Where(x => x != typeof(INetworkComponent))
            .Where(x => x
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Any(method => method.ReturnType.IsGenericType &&
                               method.ReturnType.GetGenericTypeDefinition() == typeof(IEventDispatcher<>)))
            .Where(x => !x.IsGenericTypeDefinition);

        ComponentOwnedHandles.ComponentTypes.ShouldBe(components, ignoreOrder: true);
    }

    [Fact]
    public void Dispatcher_of_a_freed_component_should_throw()
    {
        HandleGuard.MarkFreed(1, 2);

        Should.Throw<InvalidOperationException>(() =>
        {
            IEventDispatcher<ICoreEventHandler> dispatcher;
            unsafe
            {
                dispatcher = new IEventDispatcher<ICoreEventHandler>(2);
            }

            dispatcher.Count();
        }).Message.ShouldContain("IEventDispatcher.Count");
    }

    [Fact]
    public void Broadcast_should_reject_a_channel_which_does_not_exist()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => default(INetwork).BroadcastPacket(ReadOnlySpan<byte>.Empty, 32));
        Should.Throw<ArgumentOutOfRangeException>(() => default(IPlayerPool).BroadcastRPC(1, ReadOnlySpan<byte>.Empty, -1));
    }
}
