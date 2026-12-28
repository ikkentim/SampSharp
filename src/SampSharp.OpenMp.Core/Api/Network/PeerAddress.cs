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
    private readonly unsafe byte _ipv6;

    // The IPv4 and IPv6 address share their storage, as in the native union.
    [FieldOffset(4)]
    private readonly unsafe uint _v4;

    [FieldOffset(4)]
    private readonly unsafe AddressBytes _bytes;

    /// <summary>
    /// Gets a value indicating whether this is an IPv6 address.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe bool Ipv6
    {
        get
        {
            unsafe
            {
                return _ipv6 != 0;
            }
        }
    }

    /// <summary>
    /// Gets the IPv4 address. Only meaningful if <see cref="Ipv6" /> is <see langword="false" />.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe uint V4
    {
        get
        {
            unsafe
            {
                return _v4;
            }
        }
    }

    /// <summary>
    /// Gets the bytes of the IPv6 address. Only meaningful if <see cref="Ipv6" /> is <see langword="true" />.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe byte[] Bytes
    {
        get
        {
            unsafe
            {
                return ((ReadOnlySpan<byte>)_bytes).ToArray();
            }
        }
    }

    /// <summary>
    /// Converts this value to an <see cref="IPAddress" />.
    /// </summary>
    /// <returns>The IP address.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe IPAddress ToAddress()
    {
        unsafe
        {
            return Ipv6 ? new IPAddress((ReadOnlySpan<byte>)_bytes) : new IPAddress(V4);
        }
    }

    [InlineArray(16)]
    private struct AddressBytes
    {
        private byte _element;
    }
}
