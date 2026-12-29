using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

public readonly partial struct INetwork
{
    /// <inheritdoc cref="SendPacket(IPlayer, SpanLite{byte}, int, bool)" />
    /// <safety>The players which are passed in must not have been destroyed by open.mp.</safety>
    public unsafe bool SendPacket(IPlayer peer, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendPacket(peer, data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="BroadcastPacket(SpanLite{byte}, int, IPlayer, bool)" />
    /// <safety>The players which are passed in must not have been destroyed by open.mp.</safety>
    public unsafe bool BroadcastPacket(NetworkBitStream data, int channel, IPlayer exceptPeer, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastPacket(data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
        }
    }

    /// <inheritdoc cref="SendRPC(IPlayer, int, SpanLite{byte}, int, bool)" />
    /// <safety>The players which are passed in must not have been destroyed by open.mp.</safety>
    public unsafe bool SendRPC(IPlayer peer, int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendRPC(peer, id, data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="BroadcastRPC(int, SpanLite{byte}, int, IPlayer, bool)" />
    /// <safety>The players which are passed in must not have been destroyed by open.mp.</safety>
    public unsafe bool BroadcastRPC(int id, NetworkBitStream data, int channel, IPlayer exceptPeer, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastRPC(id, data.AsBitSpan(), channel, exceptPeer, dispatchEvents);
        }
    }

    /// <summary>
    /// Broadcasts a packet to all peers on this network.
    /// </summary>
    /// <param name="data">The data of the packet.</param>
    /// <param name="channel">The channel to use.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the packet was broadcast; otherwise, <c>false</c>.</returns>
    public bool BroadcastPacket(NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastPacket(data, channel, default, dispatchEvents);
        }
    }

    /// <summary>
    /// Broadcasts an RPC to all peers on this network.
    /// </summary>
    /// <param name="id">The RPC ID for the current network.</param>
    /// <param name="data">The data of the RPC.</param>
    /// <param name="channel">The channel to use.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the RPC was broadcast; otherwise, <c>false</c>.</returns>
    public bool BroadcastRPC(int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return BroadcastRPC(id, data, channel, default, dispatchEvents);
        }
    }
}
