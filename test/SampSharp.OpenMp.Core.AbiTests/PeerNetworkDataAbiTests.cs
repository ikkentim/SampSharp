using System.Net;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

public class PeerNetworkDataAbiTests
{
    [Theory]
    [InlineData(0, "127.0.0.1")]
    [InlineData(1, "102:304:506:708:90a:b0c:d0e:f10")]
    public void ToEndpoint_should_read_the_native_address_and_port(int ipv6, string address)
    {
        // The same way of reading as IPlayer.GetNetworkData.
        PeerNetworkData.NetworkID id;
        unsafe
        {
            id = new BlittableStructRef<PeerNetworkData>(GetNetworkData(ipv6)).Value.PeerNetworkID;
        }

        id.ToEndpoint().ShouldBe(new IPEndPoint(IPAddress.Parse(address), 7777));
    }

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "AbiTest_PeerNetworkData")]
    private static unsafe extern nint GetNetworkData(int ipv6);
}
