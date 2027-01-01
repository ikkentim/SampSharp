using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

public class ThreadingTests : TestBase
{
    [Fact]
    public async Task LogLine_should_be_written_from_another_thread()
    {
        await TaskHelper.SwitchToMainThread();
        var core = Services.GetRequiredService<SampSharpEnvironment>().Core;

        await Task.Run(() =>
        {
            core.LogLine(LogLevel.Message, "Logged from another thread: LogLine é %s");
            Console.WriteLine("Logged from another thread: Console");
        });
    }

    [Fact]
    public async Task Send_on_main_thread_should_execute_directly()
    {
        await TaskHelper.SwitchToMainThread();
        var executed = false;

        SynchronizationContext.Current.ShouldNotBeNull().Send(_ => executed = true, null);

        executed.ShouldBeTrue();
    }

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
