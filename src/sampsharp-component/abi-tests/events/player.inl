// Included at the end of proxies/player.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(PlayerSpawnEventHandler, onPlayerRequestSpawn)
ABI_EVENT(PlayerSpawnEventHandler, onPlayerSpawn)

ABI_EVENT(PlayerConnectEventHandler, onIncomingConnection)
ABI_EVENT(PlayerConnectEventHandler, onPlayerConnect)
ABI_EVENT(PlayerConnectEventHandler, onPlayerDisconnect)
ABI_EVENT(PlayerConnectEventHandler, onPlayerClientInit)

ABI_EVENT(PlayerStreamEventHandler, onPlayerStreamIn)
ABI_EVENT(PlayerStreamEventHandler, onPlayerStreamOut)

ABI_EVENT(PlayerTextEventHandler, onPlayerText)
ABI_EVENT(PlayerTextEventHandler, onPlayerCommandText)

ABI_EVENT(PlayerShotEventHandler, onPlayerShotMissed)
ABI_EVENT(PlayerShotEventHandler, onPlayerShotPlayer)
ABI_EVENT(PlayerShotEventHandler, onPlayerShotVehicle)
ABI_EVENT(PlayerShotEventHandler, onPlayerShotObject)
ABI_EVENT(PlayerShotEventHandler, onPlayerShotPlayerObject)

ABI_EVENT(PlayerChangeEventHandler, onPlayerScoreChange)
ABI_EVENT(PlayerChangeEventHandler, onPlayerNameChange)
ABI_EVENT(PlayerChangeEventHandler, onPlayerInteriorChange)
ABI_EVENT(PlayerChangeEventHandler, onPlayerStateChange)
ABI_EVENT(PlayerChangeEventHandler, onPlayerKeyStateChange)

ABI_EVENT(PlayerDamageEventHandler, onPlayerDeath)
ABI_EVENT(PlayerDamageEventHandler, onPlayerTakeDamage)
ABI_EVENT(PlayerDamageEventHandler, onPlayerGiveDamage)

ABI_EVENT(PlayerClickEventHandler, onPlayerClickMap)
ABI_EVENT(PlayerClickEventHandler, onPlayerClickPlayer)

ABI_EVENT(PlayerCheckEventHandler, onClientCheckResponse)

ABI_EVENT(PlayerUpdateEventHandler, onPlayerUpdate)
