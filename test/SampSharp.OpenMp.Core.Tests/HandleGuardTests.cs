using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

// changes the static state of HandleGuard, so these tests must not run in parallel
[Collection(nameof(HandleGuard))]
public class HandleGuardTests : IDisposable
{
    public void Dispose()
    {
        HandleGuard.Reset();
    }

    [Fact]
    public void ThrowIfFreed_should_not_throw_while_the_server_runs()
    {
        Should.NotThrow(() => HandleGuard.ThrowIfFreed(1, "Member"));
    }

    [Fact]
    public void ThrowIfFreed_should_throw_for_a_freed_object_only()
    {
        HandleGuard.MarkFreed(1);

        Should.Throw<InvalidOperationException>(() => HandleGuard.ThrowIfFreed(1, "Member"));
        Should.NotThrow(() => HandleGuard.ThrowIfFreed(2, "Member"));
    }

    [Fact]
    public void ThrowIfFreed_should_throw_for_every_object_after_shut_down()
    {
        HandleGuard.MarkShutDown();

        Should.Throw<InvalidOperationException>(() => HandleGuard.ThrowIfFreed(2, "Member"));
    }
}
