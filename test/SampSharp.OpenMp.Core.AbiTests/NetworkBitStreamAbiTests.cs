using System.Numerics;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Compares the bit stream of the library with open.mp's own functions, using the exports of
/// src/sampsharp-component/abi-tests/network-bitstream.inl.
/// </summary>
public class NetworkBitStreamAbiTests
{
    private static readonly GTAQuat Rotation = new(0.5f, -0.5f, 0.5f, -0.5f);

    [Fact]
    public void Written_data_should_be_identical_to_that_of_openmp()
    {
        using var expected = NetworkBitStream.Create();
        using var actual = NetworkBitStream.Create();
        unsafe
        {
            AbiTest_NetworkBitStreamWrite(expected.Stream.Handle);
        }
        var sut = actual.Stream;

        sut.Write(true);
        sut.Write((byte)200);
        sut.Write((short)-1234);
        sut.Write(0xDEADBEEF);
        sut.Write(false);
        sut.Write(1.5f);
        sut.Write(new Vector3(1, -2, 3));
        sut.WriteString8("hello");
        sut.WriteString16("open");
        sut.WriteString32("world");
        sut.WriteCompressedString("A compressed string");
        sut.WriteCompressedVector3(new Vector3(3, -4, 12));
        sut.WriteNormalizedQuaternion(Rotation);

        sut.GetNumberOfBitsUsed().ShouldBe(expected.Stream.GetNumberOfBitsUsed());
        unsafe
        {
            sut.GetData().ToArray().ShouldBe(expected.Stream.GetData().ToArray());
        }
    }

    [Fact]
    public void Data_written_by_openmp_should_be_read()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        unsafe
        {
            AbiTest_NetworkBitStreamWrite(sut.Handle);
        }

        sut.Read(out bool first).ShouldBeTrue();
        sut.Read(out byte unsigned8).ShouldBeTrue();
        sut.Read(out short signed16).ShouldBeTrue();
        sut.Read(out uint unsigned32).ShouldBeTrue();
        sut.Read(out bool second).ShouldBeTrue();
        sut.Read(out float number).ShouldBeTrue();
        sut.Read(out Vector3 vector).ShouldBeTrue();
        sut.ReadString8(out var string8).ShouldBeTrue();
        sut.ReadString16(out var string16).ShouldBeTrue();
        sut.ReadString32(out var string32).ShouldBeTrue();
        sut.ReadCompressedString(out var compressed).ShouldBeTrue();
        sut.ReadCompressedVector3(out var compressedVector).ShouldBeTrue();
        sut.ReadNormalizedQuaternion(out var rotation).ShouldBeTrue();

        (first, unsigned8, signed16, unsigned32, second, number).ShouldBe((true, (byte)200, (short)-1234, 0xDEADBEEF, false, 1.5f));
        vector.ShouldBe(new Vector3(1, -2, 3));
        (string8, string16, string32, compressed).ShouldBe(("hello", "open", "world", "A compressed string"));
        Vector3.Distance(compressedVector, new Vector3(3, -4, 12)).ShouldBeLessThan(0.001f);
        rotation.W.ShouldBe(Rotation.W, 0.0001f);
        rotation.X.ShouldBe(Rotation.X, 0.0001f);
        rotation.Y.ShouldBe(Rotation.Y, 0.0001f);
        rotation.Z.ShouldBe(Rotation.Z, 0.0001f);
        sut.GetNumberOfUnreadBits().ShouldBe(0);
    }

    [Fact]
    public void Quaternion_should_have_the_memory_layout_of_openmp()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.Write(new GTAQuat(0.1f, 0.2f, 0.3f, 0.4f));

        unsafe
        {
            var values = stackalloc float[4];

            AbiTest_NetworkBitStreamReadQuat(sut.Handle, values).ShouldBeTrue();
            (values[0], values[1], values[2], values[3]).ShouldBe((0.4f, 0.1f, 0.2f, 0.3f));
        }
    }

    [Fact]
    public void Read_should_fail_without_enough_data()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.Write((byte)1);

        sut.Read(out int value).ShouldBeFalse();
        sut.ReadBytes(new byte[2]).ShouldBeFalse();
        sut.IgnoreBits(9).ShouldBeFalse();

        value.ShouldBe(0);
        sut.GetReadOffset().ShouldBe(0);
    }

    [Fact]
    public void Read_string_should_fail_when_the_length_exceeds_the_data()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.Write(uint.MaxValue);

        sut.ReadString32(out var value).ShouldBeFalse();

        value.ShouldBeEmpty();
    }

    [Fact]
    public void Read_compressed_string_should_truncate_to_the_maximum_length()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.WriteCompressedString("truncated");
        sut.Write((byte)7);

        sut.ReadCompressedString(out var value, 5).ShouldBeTrue();
        sut.Read(out byte next).ShouldBeTrue();

        (value, next).ShouldBe(("trunc", (byte)7));
    }

    [Fact]
    public void Write_compressed_string_should_throw_when_the_string_is_too_long()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;

        Should.Throw<ArgumentException>(() => owner.Stream.WriteCompressedString(new string('~', 20000)));

        sut.GetNumberOfBitsUsed().ShouldBe(0);
    }

    [Fact]
    public void Write_should_grow_beyond_the_initial_capacity()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        var data = Enumerable.Range(0, 1000).Select(x => (byte)x).ToArray();
        var result = new byte[data.Length];

        sut.Write(true);
        sut.WriteBytes(data);

        sut.Read(out bool _).ShouldBeTrue();
        sut.ReadBytes(result).ShouldBeTrue();
        result.ShouldBe(data);
    }

    [Fact]
    public void Set_write_offset_should_allow_data_to_be_rewritten()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.Write((byte)1);
        sut.Write((byte)2);
        sut.Write((byte)3);

        sut.SetWriteOffset(8);
        sut.Write((byte)4);

        unsafe
        {
            sut.GetData().ToArray().ShouldBe(new byte[] { 1, 4 });
        }
    }

    [Fact]
    public void Set_offsets_should_throw_outside_of_the_data()
    {
        using var owner = NetworkBitStream.Create();
        var sut = owner.Stream;
        sut.Write((ushort)1);

        Should.Throw<ArgumentOutOfRangeException>(() => owner.Stream.SetReadOffset(17));
        Should.Throw<ArgumentOutOfRangeException>(() => owner.Stream.SetWriteOffset(24));
        Should.Throw<ArgumentException>(() => owner.Stream.SetWriteOffset(3));
    }

    [Fact]
    public void Default_bit_stream_should_throw()
    {
        Should.Throw<InvalidOperationException>(() => default(NetworkBitStream).Write(1));
        Should.Throw<InvalidOperationException>(() => default(NetworkBitStream).WriteCompressedString("value"));
        Should.Throw<InvalidOperationException>(() => default(NetworkBitStream).ReadCompressedString(out _));
    }

    [Fact]
    public void Stream_should_throw_after_dispose()
    {
        var sut = NetworkBitStream.Create();

        sut.Dispose();
        sut.Dispose();

        Should.Throw<ObjectDisposedException>(() => { _ = sut.Stream; });
    }

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static unsafe extern void AbiTest_NetworkBitStreamWrite(nint stream);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern unsafe bool AbiTest_NetworkBitStreamReadQuat(nint stream, float* wxyz);
}
