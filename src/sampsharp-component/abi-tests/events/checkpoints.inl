// Included at the end of proxies/checkpoints.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(PlayerCheckpointEventHandler, onPlayerEnterCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerLeaveCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerEnterRaceCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerLeaveRaceCheckpoint)
