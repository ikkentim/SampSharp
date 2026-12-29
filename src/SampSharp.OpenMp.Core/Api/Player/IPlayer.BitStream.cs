using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

public readonly partial struct IPlayer
{
    /// <inheritdoc cref="SendPacket(SpanLite{byte}, int, bool)" />
    public bool SendPacket(NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        return SendPacket(data.AsBitSpan(), channel, dispatchEvents);
    }

    /// <inheritdoc cref="SendRPC(int, SpanLite{byte}, int, bool)" />
    public bool SendRPC(int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        return SendRPC(id, data.AsBitSpan(), channel, dispatchEvents);
    }

    /// <inheritdoc cref="BroadcastRPCToStreamed(int, SpanLite{byte}, int, bool)" />
    public void BroadcastRPCToStreamed(int id, NetworkBitStream data, int channel, bool skipFrom = false)
    {
        BroadcastRPCToStreamed(id, data.AsBitSpan(), channel, skipFrom);
    }

    /// <inheritdoc cref="BroadcastPacketToStreamed(SpanLite{byte}, int, bool)" />
    public void BroadcastPacketToStreamed(NetworkBitStream data, int channel, bool skipFrom = true)
    {
        BroadcastPacketToStreamed(data.AsBitSpan(), channel, skipFrom);
    }
}
