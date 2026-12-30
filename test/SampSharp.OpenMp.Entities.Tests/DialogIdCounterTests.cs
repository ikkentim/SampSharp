using SampSharp.Entities.SAMP;
using Shouldly;
using Xunit;

namespace SampSharp.Entities.Tests;

public class DialogIdCounterTests
{
    [Fact]
    public void Claim_should_start_over_after_the_highest_id()
    {
        var counter = new DialogIdCounter();

        for (var id = 10000; id <= short.MaxValue; id++)
        {
            counter.Claim(null).ShouldBe(id);
        }

        counter.Claim(null).ShouldBe(10000);
    }

    [Fact]
    public void Claim_should_not_count_a_fixed_id()
    {
        var counter = new DialogIdCounter();

        counter.Claim(5).ShouldBe(5);

        counter.Claim(null).ShouldBe(10000);
    }
}
