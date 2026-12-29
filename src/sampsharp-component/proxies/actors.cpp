#include <sdk.hpp>
#include <Server/Components/Actors/actors.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Actors
PROXY(IActor, void, setSkin, int);
PROXY(IActor, int, getSkin);
PROXY(IActor, void, applyAnimation, AnimationData&);
PROXY(IActor, const AnimationData&, getAnimation);
PROXY(IActor, void, clearAnimations);
PROXY(IActor, void, setHealth, float);
PROXY(IActor, float, getHealth);
PROXY(IActor, void, setInvulnerable, bool);
PROXY(IActor, bool, isInvulnerable);
PROXY(IActor, bool, isStreamedInForPlayer, IPlayer&);
PROXY(IActor, void, streamInForPlayer, IPlayer&);
PROXY(IActor, void, streamOutForPlayer, IPlayer&);
PROXY(IActor, const ActorSpawnData&, getSpawnData);
PROXY_CAST(IActor, IEntity);

PROXY(IActorsComponent, IActor*, create, int, Vector3, float);

PROXY_EVENT_DISPATCHER(IActorsComponent, ActorEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(ActorEventHandler)
{
    PROXY_EVENT(void, onPlayerGiveDamageActor, IPlayer&, IActor&, float, unsigned, BodyPart)
    PROXY_EVENT(void, onActorStreamOut, IActor&, IPlayer&)
    PROXY_EVENT(void, onActorStreamIn, IActor&, IPlayer&)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/actors.inl"
#endif
