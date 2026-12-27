using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class EventHandlerMarshallerTests
{
    [Fact]
    public void Create_should_reuse_the_native_handler_while_it_is_referenced()
    {
        var marshaller = new FakeMarshaller();
        var reference = marshaller.Marshal("handler");

        var first = reference.Create();
        var second = reference.Create();
        reference.Free();

        second.ShouldBe(first);
        reference.Handle.ShouldBe(first);
        marshaller.Freed.ShouldBeEmpty();
    }

    [Fact]
    public void Free_should_forget_the_native_handler_when_the_last_reference_is_released()
    {
        var marshaller = new FakeMarshaller();
        var reference = marshaller.Marshal("handler");
        var handle = reference.Create();

        reference.Free();

        reference.Handle.ShouldBeNull();
        marshaller.Freed.ShouldBe([handle]);
    }

    [Fact]
    public void Create_should_make_a_new_native_handler_after_the_previous_one_was_freed()
    {
        var marshaller = new FakeMarshaller();
        var reference = marshaller.Marshal("handler");
        var first = reference.Create();
        reference.Free();

        var second = reference.Create();

        second.ShouldNotBe(first);
        reference.Handle.ShouldBe(second);
    }

    [Fact]
    public void Register_should_keep_the_reference_when_the_dispatcher_accepts_the_handler()
    {
        var marshaller = new FakeMarshaller();
        var reference = marshaller.Marshal("handler");

        reference.Register(_ => true).ShouldBeTrue();

        reference.Handle.ShouldNotBeNull();
        marshaller.Freed.ShouldBeEmpty();
    }

    [Fact]
    public void Register_should_release_the_reference_when_the_dispatcher_rejects_the_handler()
    {
        var marshaller = new FakeMarshaller();
        var reference = marshaller.Marshal("handler");

        reference.Register(_ => false).ShouldBeFalse();

        reference.Handle.ShouldBeNull();
        marshaller.Freed.Count.ShouldBe(1);
    }

    private sealed class FakeMarshaller : EventHandlerMarshaller<string>
    {
        private nint _next;

        public List<nint> Freed { get; } = [];

        protected override (nint, object) Create(string handler)
        {
            return (++_next, new object());
        }

        protected override void Free(nint handle)
        {
            Freed.Add(handle);
        }
    }
}
