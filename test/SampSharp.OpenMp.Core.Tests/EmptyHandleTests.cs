using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class EmptyHandleTests
{
    public static TheoryData<string, Action> Calls
    {
        get
        {
            unsafe
            {
                return new()
    {
        { "IPlayer.GetName", () => default(IPlayer).GetName() },
        { "IPlayer.GetPosition", () => default(IPlayer).GetPosition() },
        { "ITextDrawBase.SetColour", () => default(ITextDrawBase).SetColour(default) },
        { "ICore.GetConfig", () => default(ICore).GetConfig() },
        { "IPool.Count", () => default(IPool<IPlayer>).Count() },
        { "IReadOnlyPool.Get", () => default(IPool<IPlayer>).Get(0) },
        { "IEventDispatcher.Count", () => default(IEventDispatcher<ICoreEventHandler>).Count() },
        { "IIndexedEventDispatcher.Count", () => default(IIndexedEventDispatcher<ISingleNetworkInEventHandler>).Count(0) }
    };
            }
        }
    }

    [Theory]
    [MemberData(nameof(Calls))]
    public void Calls_on_an_empty_handle_should_throw(string member, Action call)
    {
        var exception = Should.Throw<InvalidOperationException>(call);

        exception.Message.ShouldContain(member);
    }

    [Fact]
    public void Empty_handles_should_still_be_comparable()
    {
        var player = default(IPlayer);

        player.HasValue.ShouldBeFalse();
        player.Handle.ShouldBe(0);
        (player == null).ShouldBeTrue();
        player.Equals(default(IPlayer)).ShouldBeTrue();
        unsafe
        {
            default(IExtensible).TryGetExtension<Extension>().ShouldBeNull();
        }
    }
}
