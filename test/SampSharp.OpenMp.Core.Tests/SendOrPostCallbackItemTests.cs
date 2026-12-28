using Microsoft.Extensions.ObjectPool;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class SendOrPostCallbackItemTests
{
    [Fact]
    public void Execute_should_not_return_sent_item_which_has_been_reused()
    {
        // Once the sender has been signalled it may return the item to the pool, after which a Post may take it and set
        // a pool on it. That happens on other threads, so the reuse is simulated from within the callback instead: the
        // item must not be returned based on what has been set on it since its execution started.
        var pool = new RecordingPool();
        using var item = new SendOrPostCallbackItem();

        item.Set(ExecutionType.Send, _ => item.Set(ExecutionType.Post, _ => { }, null, pool), null, null);

        item.Execute();

        pool.Returned.ShouldBeEmpty();
    }

    [Fact]
    public void Execute_should_return_posted_item_to_pool()
    {
        var pool = new RecordingPool();
        using var item = new SendOrPostCallbackItem();

        item.Set(ExecutionType.Post, _ => { }, null, pool);

        item.Execute();

        pool.Returned.ShouldBe([item]);
    }

    [Fact]
    public void Execute_should_return_posted_item_to_pool_when_callback_throws()
    {
        var pool = new RecordingPool();
        using var item = new SendOrPostCallbackItem();

        item.Set(ExecutionType.Post, _ => throw new InvalidOperationException(), null, pool);

        Should.Throw<InvalidOperationException>(item.Execute);
        pool.Returned.ShouldBe([item]);
    }

    [Fact]
    public void Execute_should_capture_exception_and_signal_sender()
    {
        var exception = new InvalidOperationException();
        using var item = new SendOrPostCallbackItem();

        item.Set(ExecutionType.Send, _ => throw exception, null, null);

        item.Execute();

        item.Exception.ShouldBeSameAs(exception);
        item.ExecutionCompleteWaitHandle.WaitOne(0).ShouldBeTrue();
    }

    private sealed class RecordingPool : ObjectPool<SendOrPostCallbackItem>
    {
        public List<SendOrPostCallbackItem> Returned { get; } = [];

        public override SendOrPostCallbackItem Get()
        {
            throw new NotSupportedException();
        }

        public override void Return(SendOrPostCallbackItem obj)
        {
            Returned.Add(obj);
        }
    }
}
