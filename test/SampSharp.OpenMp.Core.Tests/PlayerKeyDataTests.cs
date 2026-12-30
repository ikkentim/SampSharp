using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class PlayerKeyDataTests
{
    [Theory]
    [InlineData(-128)]
    [InlineData(0)]
    [InlineData(128)]
    public void directions_should_keep_their_sign_from_native_memory(short value)
    {
        // layout of PlayerKeyData in the open.mp SDK: uint32_t keys, int16_t upDown, int16_t leftRight
        Span<byte> native = stackalloc byte[8];
        MemoryMarshal.Write(native[4..], in value);
        MemoryMarshal.Write(native[6..], in value);

        var data = MemoryMarshal.Read<PlayerKeyData>(native);

        ((int)data.upDown).ShouldBe(value);
        ((int)data.leftRight).ShouldBe(value);
    }
}
