using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class HybridStringTests
{
    [Theory]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("hello", "hello")]
    [InlineData("héé", "héé")]
    [InlineData("123456789012345", "123456789012345")]
    [InlineData("1234567890123456", "123456789012345")]
    [InlineData("12345678901234é", "12345678901234")]
    [InlineData("1234567890123€", "1234567890123")]
    [InlineData("123456789012😀", "123456789012")]
    public void Ctor_should_truncate_at_a_character_boundary(string? input, string expected)
    {
        var sut = new HybridString16(input);

        sut.ToString().ShouldBe(expected);
        sut.IsDynamic.ShouldBeFalse();
    }
}
