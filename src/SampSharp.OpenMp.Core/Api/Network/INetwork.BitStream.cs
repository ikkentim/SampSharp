using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

public readonly partial struct INetwork
{
    /// <inheritdoc cref="SendPacket(IPlayer, SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool SendPacket(IPlayer peer, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendPacket(peer, data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="BroadcastPacket(SpanLite{byte}, int, IPlayer, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool BroadcastPacket(NetworkBitStream data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastPacket(data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
        }
    }

    /// <inheritdoc cref="SendRPC(IPlayer, int, SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool SendRPC(IPlayer peer, int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendRPC(peer, id, data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="BroadcastRPC(int, SpanLite{byte}, int, IPlayer, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool BroadcastRPC(int id, NetworkBitStream data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastRPC(id, data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
        }
    }
}
