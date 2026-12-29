#include <sdk.hpp>

#include "../proxy-api.hpp"

// include/entity
PROXY(IIDProvider, int, getID);

PROXY(IEntity, Vector3, getPosition);
PROXY(IEntity, void, setPosition, Vector3);
PROXY(IEntity, GTAQuat, getRotation);
PROXY(IEntity, void, setRotation, GTAQuat);
PROXY(IEntity, int, getVirtualWorld);
PROXY(IEntity, void, setVirtualWorld, int);
