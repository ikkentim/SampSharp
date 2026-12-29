using System.Numerics;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.Std;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class NetworkBitStreamTests
{
    public static TheoryData<string, Action> ReadsOfAddresses => new()
    {
        { "nint", () => default(NetworkBitStream).Read(out nint _) },
        { "SpanLite", () => default(NetworkBitStream).Read(out SpanLite<byte> _) },
        { "StringView", () => default(NetworkBitStream).Read(out StringView _) },
        { "handle", () => default(NetworkBitStream).Read(out IPlayer _) },
        { "nested", () => default(NetworkBitStream).Read(out Nested _) }
    };

    [Theory]
    [MemberData(nameof(ReadsOfAddresses))]
    public void Read_should_reject_a_type_which_contains_an_address(string type, Action read)
    {
        Should.Throw<NotSupportedException>(read, type);
    }

    [Fact]
    public void Read_should_accept_a_type_without_addresses()
    {
        // the type is accepted, so the call gets as far as the check of the handle
        Should.Throw<InvalidOperationException>(() => default(NetworkBitStream).Read(out Vector3 _))
            .Message.ShouldContain("NetworkBitStream.Read");
    }

    [Fact]
    public void Calls_on_an_empty_bit_stream_should_throw()
    {
        Should.Throw<InvalidOperationException>(() => default(NetworkBitStream).Reset())
            .Message.ShouldContain("NetworkBitStream.Reset");
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct Nested
    {
        public readonly int Number;
        public readonly SpanLite<byte> Span;
    }
}
