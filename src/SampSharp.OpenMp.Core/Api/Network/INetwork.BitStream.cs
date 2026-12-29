using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

public readonly partial struct INetwork
{
    /// <inheritdoc cref="SendPacket(IPlayer, SpanLite{byte}, int, bool)" />
    public bool SendPacket(IPlayer peer, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        return SendPacket(peer, data.AsBitSpan(), channel, dispatchEvents);
    }

    /// <inheritdoc cref="BroadcastPacket(SpanLite{byte}, int, IPlayer, bool)" />
    public bool BroadcastPacket(NetworkBitStream data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true)
    {
        return BroadcastPacket(data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
    }

    /// <inheritdoc cref="SendRPC(IPlayer, int, SpanLite{byte}, int, bool)" />
    public bool SendRPC(IPlayer peer, int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        return SendRPC(peer, id, data.AsBitSpan(), channel, dispatchEvents);
    }

    /// <inheritdoc cref="BroadcastRPC(int, SpanLite{byte}, int, IPlayer, bool)" />
    public bool BroadcastRPC(int id, NetworkBitStream data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true)
    {
        return BroadcastRPC(id, data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
    }
}
