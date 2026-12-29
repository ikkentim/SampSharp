// Included at the end of proxies/network.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(NetworkEventHandler, onPeerConnect)
ABI_EVENT(NetworkEventHandler, onPeerDisconnect)

ABI_EVENT(NetworkInEventHandler, onReceivePacket)
ABI_EVENT(NetworkInEventHandler, onReceiveRPC)

ABI_EVENT(SingleNetworkInEventHandler, onReceive)

ABI_EVENT(NetworkOutEventHandler, onSendPacket)
ABI_EVENT(NetworkOutEventHandler, onSendRPC)

ABI_EVENT(SingleNetworkOutEventHandler, onSend)
