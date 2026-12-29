// Included at the end of proxies/actors.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(ActorEventHandler, onPlayerGiveDamageActor)
ABI_EVENT(ActorEventHandler, onActorStreamOut)
ABI_EVENT(ActorEventHandler, onActorStreamIn)
