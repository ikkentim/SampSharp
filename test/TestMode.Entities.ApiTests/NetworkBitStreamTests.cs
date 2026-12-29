using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

// Broadcasts on the legacy network raise the outgoing events, also without any connected players. The handlers return
// false, so nothing is sent.
public class NetworkBitStreamTests : TestBase
{
    private const int TestRpcId = 250;
    private const byte TestPacketId = 250;

    private INetwork Network
    {
        get
        {
            foreach (var network in Services.GetRequiredService<SampSharpEnvironment>().Core.GetNetworks())
            {
                if (network.GetNetworkType() == ENetworkType.RakNetLegacy)
                {
                    return network;
                }
            }

            throw new InvalidOperationException("The legacy network was not found.");
        }
    }

    [Fact]
    public void RPC_handler_should_read_the_data()
    {
        var handler = new RpcHandler(stream =>
        {
            unsafe
            {
                stream.Read(out int number).ShouldBeTrue();
                stream.ReadString8(out var text).ShouldBeTrue();
                (number, text).ShouldBe((1234, "hello"));
            }
        });

        using var data = NetworkBitStream.Create();
        unsafe
        {
            data.Stream.Write(1234);
            data.Stream.WriteString8("hello");
        }

        Broadcast(handler, data.Stream);

        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public void RPC_handler_should_be_able_to_grow_the_bit_stream()
    {
        // The bit stream is owned by the server, so the server frees the memory which is allocated here.
        var bytes = Enumerable.Range(0, 4096).Select(x => (byte)x).ToArray();

        var handler = new RpcHandler(stream =>
        {
            unsafe
            {
                stream.ResetWritePointer();
                stream.WriteBytes(bytes);
            }

            var result = new byte[bytes.Length];
            unsafe
            {
                stream.ReadBytes(result).ShouldBeTrue();
            }
            result.ShouldBe(bytes);
        });

        using var data = NetworkBitStream.Create();
        unsafe
        {
            data.Stream.Write(1);
        }

        Broadcast(handler, data.Stream);

        handler.Calls.ShouldBe(1);
    }

    [Fact]
    public void Packet_handler_should_start_reading_after_the_packet_id()
    {
        var handler = new PacketHandler(stream =>
        {
            unsafe
            {
                stream.Read(out ushort value).ShouldBeTrue();
                value.ShouldBe((ushort)4321);
            }
        });

        using var data = NetworkBitStream.Create();
        unsafe
        {
            data.Stream.Write(TestPacketId);
            data.Stream.Write((ushort)4321);
        }

        var dispatcher = Network.GetPerPacketOutEventDispatcher();
        dispatcher.AddEventHandler(handler, TestPacketId).ShouldBeTrue();

        try
        {
            unsafe
            {
                Network.BroadcastPacket(data.Stream, 0);
            }
        }
        finally
        {
            dispatcher.RemoveEventHandler(handler, TestPacketId);
        }

        handler.Exception.ShouldBeNull();
        handler.Calls.ShouldBe(1);
    }

    private void Broadcast(RpcHandler handler, NetworkBitStream data)
    {
        var dispatcher = Network.GetPerRPCOutEventDispatcher();
        dispatcher.AddEventHandler(handler, TestRpcId).ShouldBeTrue();

        try
        {
            unsafe
            {
                Network.BroadcastRPC(TestRpcId, data, 0);
            }
        }
        finally
        {
            dispatcher.RemoveEventHandler(handler, TestRpcId);
        }

        handler.Exception.ShouldBeNull();
    }

    private abstract class Handler(Action<NetworkBitStream> action) : ISingleNetworkOutEventHandler
    {
        public int Calls { get; private set; }

        // An exception does not propagate through the server, so keep it for the test.
        public Exception? Exception { get; private set; }

        public bool OnSend(IPlayer peer, NetworkBitStream bs)
        {
            Calls++;

            try
            {
                action(bs);
            }
            catch (Exception e)
            {
                Exception = e;
            }

            return false;
        }
    }

    private sealed class RpcHandler(Action<NetworkBitStream> action) : Handler(action);

    private sealed class PacketHandler(Action<NetworkBitStream> action) : Handler(action);
}
