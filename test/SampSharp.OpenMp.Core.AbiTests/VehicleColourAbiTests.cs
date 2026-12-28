using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// The colour table is part of the component, so these values can be verified without a server.
/// </summary>
public class VehicleColourAbiTests
{
    [Theory]
    [InlineData(1, 0xF5, 0xF5, 0xF5)]
    [InlineData(3, 0x84, 0x04, 0x10)]
    public void CarColourIndexToColour_should_return_the_channels_in_order(int index, byte r, byte g, byte b)
    {
        var colour = VehicleData.CarColourIndexToColour(index, 0x80);

        (colour.R, colour.G, colour.B, colour.A).ShouldBe((r, g, b, (byte)0x80));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    public void CarColourIndexToColour_should_return_nothing_for_an_unknown_index(int index)
    {
        var colour = VehicleData.CarColourIndexToColour(index);

        (colour.R, colour.G, colour.B, colour.A).ShouldBe(((byte)0, (byte)0, (byte)0, (byte)0));
    }
}
