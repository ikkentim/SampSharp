using SampSharp.OpenMp.Core;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

public class ThreadingTests : TestBase
{
    [Fact]
    public async Task SwitchToMainThread_should_not_block_the_calling_thread()
    {
        await TaskHelper.SwitchToMainThread();

        var resumedOnMainThread = new TaskCompletionSource<bool>();

        // The main thread waits here, so the switch can only return if it does not wait for the main thread
        var queued = Task.Run(() => TaskHelper.SwitchToMainThread()
                .GetAwaiter()
                .OnCompleted(() => resumedOnMainThread.SetResult(TaskHelper.IsMainThread())))
            .Wait(TimeSpan.FromSeconds(5));

        queued.ShouldBeTrue();
        (await resumedOnMainThread.Task).ShouldBeTrue();
    }
}
