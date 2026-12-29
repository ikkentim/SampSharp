#include <sdk.hpp>

#include "../proxy-api.hpp"

// include/network
PROXY_EVENT_HANDLER(NetworkEventHandler)
{
    PROXY_EVENT(void, onPeerConnect, IPlayer&)
    PROXY_EVENT(void, onPeerDisconnect, IPlayer&, PeerDisconnectReason)
};

PROXY_EVENT_HANDLER(NetworkInEventHandler)
{
    PROXY_EVENT(bool, onReceivePacket, IPlayer&, int, NetworkBitStream&)
    PROXY_EVENT(bool, onReceiveRPC, IPlayer&, int, NetworkBitStream&)
};

PROXY_EVENT_HANDLER(SingleNetworkInEventHandler)
{
    PROXY_EVENT(bool, onReceive, IPlayer&, NetworkBitStream&)
};

PROXY_EVENT_HANDLER(NetworkOutEventHandler)
{
    PROXY_EVENT(bool, onSendPacket, IPlayer*, int, NetworkBitStream&)
    PROXY_EVENT(bool, onSendRPC, IPlayer*, int, NetworkBitStream&)
};

PROXY_EVENT_HANDLER(SingleNetworkOutEventHandler)
{
    PROXY_EVENT(bool, onSend, IPlayer*, NetworkBitStream&)
};

PROXY(INetwork, ENetworkType, getNetworkType);
PROXY(INetwork, IEventDispatcher<NetworkEventHandler>&, getEventDispatcher);
PROXY(INetwork, IEventDispatcher<NetworkInEventHandler>&, getInEventDispatcher);
PROXY_INDEXED_EVENT_DISPATCHER(INetwork, SingleNetworkInEventHandler, getPerRPCInEventDispatcher);
PROXY_INDEXED_EVENT_DISPATCHER(INetwork, SingleNetworkInEventHandler, getPerPacketInEventDispatcher);
PROXY_EVENT_DISPATCHER(INetwork, NetworkOutEventHandler, getOutEventDispatcher);
PROXY_INDEXED_EVENT_DISPATCHER(INetwork, SingleNetworkOutEventHandler, getPerRPCOutEventDispatcher);
PROXY_INDEXED_EVENT_DISPATCHER(INetwork, SingleNetworkOutEventHandler, getPerPacketOutEventDispatcher);
PROXY(INetwork, bool, sendPacket, IPlayer&, Span<uint8_t>, int, bool);
PROXY(INetwork, bool, broadcastPacket, Span<uint8_t>, int, const IPlayer*, bool);
PROXY(INetwork, bool, sendRPC, IPlayer&, int, Span<uint8_t>, int, bool);
PROXY(INetwork, bool, broadcastRPC, int, Span<uint8_t>, int, IPlayer*, bool);
PROXY(INetwork, NetworkStats, getStatistics, IPlayer*);
PROXY(INetwork, unsigned, getPing, IPlayer&);
PROXY(INetwork, void, disconnect, IPlayer&);
PROXY(INetwork, void, ban, BanEntry&, Milliseconds);
PROXY(INetwork, void, unban, BanEntry&);
PROXY(INetwork, void, update);

PROXY(INetworkComponent, INetwork*, getNetwork);

PROXY(INetworkQueryExtension, bool, addRule, StringView, StringView)
PROXY(INetworkQueryExtension, bool, removeRule, StringView)
PROXY(INetworkQueryExtension, bool, isValidRule, StringView)

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/network.inl"
#include "../abi-tests/network-data.inl"
#endif
