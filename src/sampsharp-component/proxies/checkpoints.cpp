#include <sdk.hpp>
#include <Server/Components/Checkpoints/checkpoints.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Checkpoints
PROXY(ICheckpointDataBase, Vector3, getPosition);
PROXY(ICheckpointDataBase, void, setPosition, Vector3&);
PROXY(ICheckpointDataBase, float, getRadius);
PROXY(ICheckpointDataBase, void, setRadius, float);
PROXY(ICheckpointDataBase, bool, isPlayerInside);
PROXY(ICheckpointDataBase, void, setPlayerInside, bool);
PROXY(ICheckpointDataBase, void, enable);
PROXY(ICheckpointDataBase, void, disable);
PROXY(ICheckpointDataBase, bool, isEnabled);

PROXY(IRaceCheckpointData, RaceCheckpointType, getType);
PROXY(IRaceCheckpointData, void, setType, RaceCheckpointType);
PROXY(IRaceCheckpointData, Vector3, getNextPosition);
PROXY(IRaceCheckpointData, void, setNextPosition, Vector3&);

PROXY(IPlayerCheckpointData, IRaceCheckpointData&, getRaceCheckpoint);
PROXY(IPlayerCheckpointData, ICheckpointData&, getCheckpoint);

PROXY_EVENT_DISPATCHER(ICheckpointsComponent, PlayerCheckpointEventHandler, getEventDispatcher);

PROXY_EVENT_HANDLER(PlayerCheckpointEventHandler)
{
    PROXY_EVENT(void, onPlayerEnterCheckpoint, IPlayer&)
    PROXY_EVENT(void, onPlayerLeaveCheckpoint, IPlayer&)
    PROXY_EVENT(void, onPlayerEnterRaceCheckpoint, IPlayer&)
    PROXY_EVENT(void, onPlayerLeaveRaceCheckpoint, IPlayer&)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/checkpoints.inl"
#endif
