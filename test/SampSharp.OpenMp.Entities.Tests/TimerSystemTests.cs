using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class TimerSystemTests
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(10);

    private readonly TimerSystem _sut = new(new ServiceCollection().BuildServiceProvider(), NullLogger<TimerSystem>.Instance,
        new Mock<ISystemRegistry>().Object);

    [Fact]
    public void Delay_should_invoke_once_when_tick_is_late()
    {
        var count = 0;
        _sut.Delay(_ => count++, Interval);

        Thread.Sleep(Interval * 3);
        _sut.Tick();

        count.ShouldBe(1);
    }

    [Fact]
    public void Tick_should_not_invoke_timer_again_which_has_stopped_itself()
    {
        var count = 0;
        _sut.Start((_, timer) =>
        {
            count++;
            _sut.Stop(timer);
        }, Interval);

        Thread.Sleep(Interval * 3);
        _sut.Tick();

        count.ShouldBe(1);
    }
}
