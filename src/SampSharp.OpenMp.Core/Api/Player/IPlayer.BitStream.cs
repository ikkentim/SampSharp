using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

public readonly partial struct IPlayer
{
    /// <inheritdoc cref="SendPacket(SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool SendPacket(NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendPacket(data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="SendRPC(int, SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe bool SendRPC(int id, NetworkBitStream data, int channel, bool dispatchEvents = true)
    {
        unsafe
        {
            return SendRPC(id, data.AsBitSpan(), channel, dispatchEvents);
        }
    }

    /// <inheritdoc cref="BroadcastRPCToStreamed(int, SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe void BroadcastRPCToStreamed(int id, NetworkBitStream data, int channel, bool skipFrom = false)
    {
        unsafe
        {
            BroadcastRPCToStreamed(id, data.AsBitSpan(), channel, skipFrom);
        }
    }

    /// <inheritdoc cref="BroadcastPacketToStreamed(SpanLite{byte}, int, bool)" />
    /// <safety>The bit stream, and the players which are passed in or which the method is called on, must still
    /// exist.</safety>
    public unsafe void BroadcastPacketToStreamed(NetworkBitStream data, int channel, bool skipFrom = true)
    {
        unsafe
        {
            BroadcastPacketToStreamed(data.AsBitSpan(), channel, skipFrom);
        }
    }
}
