using System.Net;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

public partial class PeerNetworkDataAbiTests
{
    [Theory]
    [InlineData(0, "127.0.0.1")]
    [InlineData(1, "102:304:506:708:90a:b0c:d0e:f10")]
    public void ToEndpoint_should_read_the_native_address_and_port(int ipv6, string address)
    {
        // The same way of reading as IPlayer.GetNetworkData.
        var id = new BlittableStructRef<PeerNetworkData>(GetNetworkData(ipv6)).Value.PeerNetworkID;

        id.ToEndpoint().ShouldBe(new IPEndPoint(IPAddress.Parse(address), 7777));
    }

    [LibraryImport("SampSharp", EntryPoint = "AbiTest_PeerNetworkData")]
    private static partial nint GetNetworkData(int ipv6);
}
