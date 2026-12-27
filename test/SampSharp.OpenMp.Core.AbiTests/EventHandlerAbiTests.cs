using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Invokes the native event handler proxies and verifies what arrives in C#. The expected values are defined in
/// src/sampsharp-component/abi-tests/event-handlers.inl.
/// </summary>
public partial class EventHandlerAbiTests
{
    private const nint Player = 0x11223340;
    private const nint Actor = 0x55667780;

    [Fact]
    public void OnPlayerGiveDamageActor_should_receive_all_arguments()
    {
        var handler = new ActorHandler();
        var reference = Marshaller<IActorEventHandler>().Marshal(handler);
        var native = reference.Create();

        try
        {
            InvokeOnPlayerGiveDamageActor(native);
        }
        finally
        {
            reference.Free();
        }

        handler.Received.ShouldBe((Player, Actor, 12.5f, 0xFEDCBA98u, BodyPart.Head));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnPlayerRequestClass_should_receive_arguments_and_return_answer(bool answer)
    {
        var handler = new ClassHandler(answer);
        var reference = Marshaller<IClassEventHandler>().Marshal(handler);
        var native = reference.Create();

        int returned;
        try
        {
            returned = InvokeOnPlayerRequestClass(native);
        }
        finally
        {
            reference.Free();
        }

        handler.Received.ShouldBe((Player, 0xFEDCBA98u));
        returned.ShouldBe(answer ? 1 : 0);
    }

    private static IEventHandlerMarshaller<T> Marshaller<T>() where T : class, IEventHandler<T>
    {
        return T.Marshaller;
    }

    [LibraryImport("SampSharp", EntryPoint = "AbiTest_ActorEventHandler_onPlayerGiveDamageActor")]
    private static partial void InvokeOnPlayerGiveDamageActor(nint handler);

    [LibraryImport("SampSharp", EntryPoint = "AbiTest_ClassEventHandler_onPlayerRequestClass")]
    private static partial int InvokeOnPlayerRequestClass(nint handler);

    private sealed class ActorHandler : IActorEventHandler
    {
        public (nint Player, nint Actor, float Amount, uint Weapon, BodyPart Part) Received { get; private set; }

        public void OnPlayerGiveDamageActor(IPlayer player, IActor actor, float amount, uint weapon, BodyPart part)
        {
            Received = (player.Handle, actor.Handle, amount, weapon, part);
        }

        public void OnActorStreamOut(IActor actor, IPlayer forPlayer)
        {
        }

        public void OnActorStreamIn(IActor actor, IPlayer forPlayer)
        {
        }
    }

    private sealed class ClassHandler(bool answer) : IClassEventHandler
    {
        public (nint Player, uint ClassId) Received { get; private set; }

        public bool OnPlayerRequestClass(IPlayer player, uint classId)
        {
            Received = (player.Handle, classId);
            return answer;
        }
    }
}
