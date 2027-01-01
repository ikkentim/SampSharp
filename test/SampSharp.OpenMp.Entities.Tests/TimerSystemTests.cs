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
    public void Tick_should_invoke_next_timer_when_delay_is_removed()
    {
        var count = 0;
        _sut.Delay(_ => { }, Interval);
        _sut.Start(_ => count++, Interval);

        Thread.Sleep(Interval * 3);
        _sut.Tick();

        count.ShouldBeGreaterThan(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Tick_should_invoke_each_remaining_timer_when_a_timer_stops_another(int stopped)
    {
        var invoked = new bool[3];
        var timers = new TimerReference[3];

        for (var i = 0; i < timers.Length; i++)
        {
            var index = i;
            timers[i] = _sut.Start(_ =>
            {
                invoked[index] = true;

                // The middle timer stops one of the timers.
                if (index == 1)
                {
                    _sut.Stop(timers[stopped]);
                }
            }, Interval);
        }

        Thread.Sleep(Interval * 3);
        _sut.Tick();

        // The first and the middle timer have run before the middle one stops them.
        invoked.ShouldBe([true, true, stopped != 2]);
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
