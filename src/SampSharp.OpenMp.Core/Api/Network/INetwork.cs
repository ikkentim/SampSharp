using System.Runtime.InteropServices.Marshalling;
using SampSharp.OpenMp.Core.Std;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="INetwork" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), Lifetime = OpenMpApiLifetime.Server)]
public readonly partial struct INetwork
{
    /// <summary>
    /// Gets the network type of the network.
    /// </summary>
    /// <returns>The network type of the network.</returns>
    public partial ENetworkType GetNetworkType();

    /// <summary>
    /// Gets the dispatcher which dispatches network events.
    /// </summary>
    /// <returns>An event dispatcher for network events.</returns>
    public partial IEventDispatcher<INetworkEventHandler> GetEventDispatcher();

    /// <summary>
    /// Gets the dispatcher which dispatches incoming network events.
    /// </summary>
    /// <returns>An event dispatcher for incoming network events.</returns>
    public partial IEventDispatcher<INetworkInEventHandler> GetInEventDispatcher();

    /// <summary>
    /// Gets the dispatcher which dispatches outgoing network events.
    /// </summary>
    /// <returns>An event dispatcher for outgoing network events.</returns>
    public partial IEventDispatcher<INetworkOutEventHandler> GetOutEventDispatcher();

    /// <summary>
    /// Sends a packet to a network peer.
    /// </summary>
    /// <param name="peer">The network peer to send the packet to.</param>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use for sending the packet.</param>
    /// <param name="dispatchEvents">Whether to dispatch packet-related events.</param>
    /// <returns><c>true</c> if the packet was sent successfully; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool SendPacket(IPlayer peer, SpanLite<byte> data, int channel, bool dispatchEvents = true);

    /// <summary>
    /// Broadcasts a packet to all peers on this network.
    /// </summary>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use for broadcasting the packet.</param>
    /// <param name="exceptPeer">The peer to exclude from the broadcast.</param>
    /// <param name="dispatchEvents">Whether to dispatch packet-related events.</param>
    /// <returns><c>true</c> if the packet was broadcast successfully; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool BroadcastPacket(SpanLite<byte> data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true);

    /// <summary>
    /// Sends an RPC to a network peer.
    /// </summary>
    /// <param name="peer">The network peer to send the RPC to.</param>
    /// <param name="id">The RPC ID for the current network.</param>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use for sending the RPC.</param>
    /// <param name="dispatchEvents">Whether to dispatch RPC-related events.</param>
    /// <returns><c>true</c> if the RPC was sent successfully; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool SendRPC(IPlayer peer, int id, SpanLite<byte> data, int channel, bool dispatchEvents = true);

    /// <summary>
    /// Broadcasts an RPC to all peers on this network.
    /// </summary>
    /// <param name="id">The RPC ID for the current network.</param>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use for broadcasting the RPC.</param>
    /// <param name="exceptPeer">The peer to exclude from the broadcast.</param>
    /// <param name="dispatchEvents">Whether to dispatch RPC-related events.</param>
    /// <returns><c>true</c> if the RPC was broadcast successfully; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool BroadcastRPC(int id, SpanLite<byte> data, int channel, IPlayer exceptPeer = default, bool dispatchEvents = true);

    /// <summary>
    /// Gets network statistics for a specific player.
    /// </summary>
    /// <param name="player">The player to get statistics for, or <c>default</c> for the entire network.</param>
    /// <returns>The network statistics.</returns>
    /// <safety>The player must not have been destroyed by open.mp.</safety>
    public unsafe partial NetworkStats GetStatistics(IPlayer player);

    /// <summary>
    /// Gets statistics for the entire network.
    /// </summary>
    /// <returns>The network statistics.</returns>
    public NetworkStats GetStatistics()
    {
        unsafe
        {
            return GetStatistics(default);
        }
    }

    /// <summary>
    /// Gets the last ping for a peer on this network.
    /// </summary>
    /// <param name="peer">The network peer to get the ping for.</param>
    /// <returns>The last ping value, or 0 if the peer is not on this network.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetPing(IPlayer peer);

    /// <summary>
    /// Disconnects a peer from the network.
    /// </summary>
    /// <param name="peer">The network peer to disconnect.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Disconnect(IPlayer peer);

    /// <summary>
    /// Bans a peer from the network.
    /// </summary>
    /// <param name="entry">The ban entry containing details about the ban.</param>
    /// <param name="expire">The duration of the ban before it expires.</param>
    public partial void Ban(BanEntry entry, [MarshalUsing(typeof(MillisecondsMarshaller))] TimeSpan expire);

    /// <summary>
    /// Unbans a peer from the network.
    /// </summary>
    /// <param name="entry">The ban entry to remove.</param>
    public partial void Unban(BanEntry entry);

    /// <summary>
    /// Updates server parameters.
    /// </summary>
    public partial void Update();

    /// <summary>
    /// Gets the dispatcher which dispatches incoming network events bound to a specific RPC ID.
    /// </summary>
    /// <returns>An indexed event dispatcher for incoming RPC events.</returns>
    public partial IIndexedEventDispatcher<ISingleNetworkInEventHandler> GetPerRPCInEventDispatcher();

    /// <summary>
    /// Gets the dispatcher which dispatches incoming network events bound to a specific packet ID.
    /// </summary>
    /// <returns>An indexed event dispatcher for incoming packet events.</returns>
    public partial IIndexedEventDispatcher<ISingleNetworkInEventHandler> GetPerPacketInEventDispatcher();

    /// <summary>
    /// Gets the dispatcher which dispatches outgoing network events bound to a specific RPC ID.
    /// </summary>
    /// <returns>An indexed event dispatcher for outgoing RPC events.</returns>
    public partial IIndexedEventDispatcher<ISingleNetworkOutEventHandler> GetPerRPCOutEventDispatcher();

    /// <summary>
    /// Gets the dispatcher which dispatches outgoing network events bound to a specific packet ID.
    /// </summary>
    /// <returns>An indexed event dispatcher for outgoing packet events.</returns>
    public partial IIndexedEventDispatcher<ISingleNetworkOutEventHandler> GetPerPacketOutEventDispatcher();

    /// <summary>
    /// Sends a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="peer">The network peer to send to.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool SendPacket(IPlayer peer, ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return SendPacket(peer, new SpanLite<byte>(pointer, buffer.Length * 8), channel, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Broadcasts a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    public bool BroadcastPacket(ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return BroadcastPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel, default, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Broadcasts a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="skipFrom">The player to exclude.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool BroadcastPacket(ReadOnlySpan<byte> data, int channel, IPlayer skipFrom, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return BroadcastPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Sends a RPC with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="peer">The network peer to send to.</param>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool SendRPC(IPlayer peer, int id, ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return SendRPC(peer, id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Broadcasts a RPC with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    public bool BroadcastRPC(int id, ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return BroadcastRPC(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, default, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Broadcasts a RPC with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="skipFrom">The player to exclude.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool BroadcastRPC(int id, ReadOnlySpan<byte> data, int channel, IPlayer skipFrom, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return BroadcastRPC(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom, dispatchEvents);
            }
        }
    }
}