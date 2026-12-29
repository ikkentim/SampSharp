#include <sdk.hpp>
#include <Server/Components/Classes/classes.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Classes
PROXY(IClass, const PlayerClass&, getClass);
PROXY(IClass, void, setClass, PlayerClass&);
PROXY_CAST(IClass, IIDProvider);

PROXY(IPlayerClassData, const PlayerClass&, getClass);
PROXY(IPlayerClassData, void, setSpawnInfo, PlayerClass&);
PROXY(IPlayerClassData, void, spawnPlayer);

PROXY(IClassesComponent, IClass*, create, int, int, Vector3, float, WeaponSlots&);

PROXY_EVENT_DISPATCHER(IClassesComponent, ClassEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(ClassEventHandler)
{
    PROXY_EVENT(bool, onPlayerRequestClass, IPlayer&, unsigned int)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/classes.inl"
#endif
