using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents the IPv4 or IPv6 address of a peer.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 20)]
public readonly struct PeerAddress
{
    // A C++ bool is a single byte, followed by padding which must not be read.
    [FieldOffset(0)]
    private readonly byte _ipv6;

    // The IPv4 and IPv6 address share their storage, as in the native union.
    [FieldOffset(4)]
    private readonly uint _v4;

    [FieldOffset(4)]
    private readonly AddressBytes _bytes;

    /// <summary>
    /// Gets a value indicating whether this is an IPv6 address.
    /// </summary>
    public bool Ipv6 => _ipv6 != 0;

    /// <summary>
    /// Gets the IPv4 address. Only meaningful if <see cref="Ipv6" /> is <see langword="false" />.
    /// </summary>
    public uint V4 => _v4;

    /// <summary>
    /// Gets the bytes of the IPv6 address. Only meaningful if <see cref="Ipv6" /> is <see langword="true" />.
    /// </summary>
    public byte[] Bytes => ((ReadOnlySpan<byte>)_bytes).ToArray();

    /// <summary>
    /// Converts this value to an <see cref="IPAddress" />.
    /// </summary>
    /// <returns>The IP address.</returns>
    public IPAddress ToAddress()
    {
        return Ipv6 ? new IPAddress((ReadOnlySpan<byte>)_bytes) : new IPAddress(V4);
    }

    [InlineArray(16)]
    private struct AddressBytes
    {
        private byte _element;
    }
}
