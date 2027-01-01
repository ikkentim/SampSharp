using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class SynchronizationContextTests
{
    [Fact]
    public void Send_should_execute_directly_on_main_thread()
    {
        var sut = new SampSharpSynchronizationContext();
        var executed = false;

        sut.Send(_ => executed = true, null);

        executed.ShouldBeTrue();
        sut.GetMessage().ShouldBeNull();
    }

    [Fact]
    public void IsMainThread_should_be_false_on_another_thread()
    {
        var sut = new MainThreadLogQueue();
        var onOtherThread = true;
        var thread = new Thread(() => onOtherThread = sut.IsMainThread);

        thread.Start();
        thread.Join();

        sut.IsMainThread.ShouldBeTrue();
        onOtherThread.ShouldBeFalse();
    }

    [Fact]
    public void Flush_should_write_queued_lines_in_order()
    {
        var sut = new MainThreadLogQueue();
        var written = new List<int>();
        sut.Enqueue(() => written.Add(1));
        sut.Enqueue(() => written.Add(2));

        sut.Flush();

        written.ShouldBe([1, 2]);
    }

    [Fact]
    public void Flush_should_leave_lines_which_are_added_while_flushing_for_the_next_flush()
    {
        var sut = new MainThreadLogQueue();
        var written = new List<int>();
        sut.Enqueue(() => sut.Enqueue(() => written.Add(1)));

        sut.Flush();
        written.ShouldBeEmpty();

        sut.Flush();
        written.ShouldBe([1]);
    }
}
