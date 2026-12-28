// Test-only export with known network data, included at the end of proxies/api.cpp. See event-handlers.inl.

#include <cstring>

// The padding is filled with garbage first, as C# must not read it.
extern "C" SDK_EXPORT const PeerNetworkData* __CDECL AbiTest_PeerNetworkData(int ipv6)
{
    static PeerNetworkData data;
    std::memset(static_cast<void*>(&data), 0xCD, sizeof(data));

    data.network = nullptr;
    data.networkID.port = 7777;
    data.networkID.address.ipv6 = ipv6 != 0;

    if (ipv6)
    {
        for (uint8_t i = 0; i < 16; ++i)
        {
            data.networkID.address.v6.bytes[i] = i + 1;
        }
    }
    else
    {
        data.networkID.address.v4 = 0x0100007F; // 127.0.0.1
    }

    return &data;
}
