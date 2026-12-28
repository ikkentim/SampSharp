// Test-only exports which invoke event handler proxies the way open.mp would, without a server.
//
// Included at the end of proxies/api.cpp, where the proxy classes are defined. Only compiled with
// -DSAMPSHARP_ABI_TESTS=ON; these exports are not part of release builds.
//
// Every callback needs one ABI_EVENT line below; the tests fail for a callback without one.

#include "arguments.hpp"


ABI_EVENT(ActorEventHandler, onPlayerGiveDamageActor)
ABI_EVENT(ActorEventHandler, onActorStreamOut)
ABI_EVENT(ActorEventHandler, onActorStreamIn)

ABI_EVENT(PlayerCheckpointEventHandler, onPlayerEnterCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerLeaveCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerEnterRaceCheckpoint)
ABI_EVENT(PlayerCheckpointEventHandler, onPlayerLeaveRaceCheckpoint)

ABI_EVENT(ClassEventHandler, onPlayerRequestClass)

ABI_EVENT(ConsoleEventHandler, onConsoleText)
ABI_EVENT(ConsoleEventHandler, onRconLoginAttempt)
ABI_EVENT(ConsoleEventHandler, onConsoleCommandListRequest)

ABI_EVENT(PlayerModelsEventHandler, onPlayerFinishedDownloading)
ABI_EVENT(PlayerModelsEventHandler, onPlayerRequestDownload)

ABI_EVENT(PlayerDialogEventHandler, onDialogResponse)

ABI_EVENT(GangZoneEventHandler, onPlayerEnterGangZone)
ABI_EVENT(GangZoneEventHandler, onPlayerLeaveGangZone)
ABI_EVENT(GangZoneEventHandler, onPlayerClickGangZone)

ABI_EVENT(MenuEventHandler, onPlayerSelectedMenuRow)
ABI_EVENT(MenuEventHandler, onPlayerExitedMenu)

ABI_EVENT(NPCEventHandler, onNPCFinishMove)
ABI_EVENT(NPCEventHandler, onNPCCreate)
ABI_EVENT(NPCEventHandler, onNPCDestroy)
ABI_EVENT(NPCEventHandler, onNPCSpawn)
ABI_EVENT(NPCEventHandler, onNPCRespawn)
ABI_EVENT(NPCEventHandler, onNPCWeaponStateChange)
ABI_EVENT(NPCEventHandler, onNPCTakeDamage)
ABI_EVENT(NPCEventHandler, onNPCGiveDamage)
ABI_EVENT(NPCEventHandler, onNPCDeath)
ABI_EVENT(NPCEventHandler, onNPCShotMissed)
ABI_EVENT(NPCEventHandler, onNPCShotPlayer)
ABI_EVENT(NPCEventHandler, onNPCShotNPC)
ABI_EVENT(NPCEventHandler, onNPCShotVehicle)
ABI_EVENT(NPCEventHandler, onNPCShotObject)
ABI_EVENT(NPCEventHandler, onNPCShotPlayerObject)
ABI_EVENT(NPCEventHandler, onNPCPlaybackStart)
ABI_EVENT(NPCEventHandler, onNPCPlaybackEnd)
ABI_EVENT(NPCEventHandler, onNPCFinishNodePoint)
ABI_EVENT(NPCEventHandler, onNPCFinishNode)
ABI_EVENT(NPCEventHandler, onNPCChangeNode)
ABI_EVENT(NPCEventHandler, onNPCFinishMovePathPoint)
ABI_EVENT(NPCEventHandler, onNPCFinishMovePath)

ABI_EVENT(ObjectEventHandler, onMoved)
ABI_EVENT(ObjectEventHandler, onPlayerObjectMoved)
ABI_EVENT(ObjectEventHandler, onObjectSelected)
ABI_EVENT(ObjectEventHandler, onPlayerObjectSelected)
ABI_EVENT(ObjectEventHandler, onObjectEdited)
ABI_EVENT(ObjectEventHandler, onPlayerObjectEdited)
ABI_EVENT(ObjectEventHandler, onPlayerAttachedObjectEdited)

ABI_EVENT(PickupEventHandler, onPlayerPickUpPickup)

ABI_EVENT(TextDrawEventHandler, onPlayerClickTextDraw)
ABI_EVENT(TextDrawEventHandler, onPlayerClickPlayerTextDraw)
ABI_EVENT(TextDrawEventHandler, onPlayerCancelTextDrawSelection)
ABI_EVENT(TextDrawEventHandler, onPlayerCancelPlayerTextDrawSelection)

ABI_EVENT(VehicleEventHandler, onVehicleStreamIn)
ABI_EVENT(VehicleEventHandler, onVehicleStreamOut)
ABI_EVENT(VehicleEventHandler, onVehicleDeath)
ABI_EVENT(VehicleEventHandler, onPlayerEnterVehicle)
ABI_EVENT(VehicleEventHandler, onPlayerExitVehicle)
ABI_EVENT(VehicleEventHandler, onVehicleDamageStatusUpdate)
ABI_EVENT(VehicleEventHandler, onVehiclePaintJob)
ABI_EVENT(VehicleEventHandler, onVehicleMod)
ABI_EVENT(VehicleEventHandler, onVehicleRespray)
ABI_EVENT(VehicleEventHandler, onEnterExitModShop)
ABI_EVENT(VehicleEventHandler, onVehicleSpawn)
ABI_EVENT(VehicleEventHandler, onUnoccupiedVehicleUpdate)
ABI_EVENT(VehicleEventHandler, onTrailerUpdate)
ABI_EVENT(VehicleEventHandler, onVehicleSirenStateChange)

ABI_EVENT(CoreEventHandler, onTick)

ABI_EVENT(NetworkEventHandler, onPeerConnect)
ABI_EVENT(NetworkEventHandler, onPeerDisconnect)

ABI_EVENT(NetworkInEventHandler, onReceivePacket)
ABI_EVENT(NetworkInEventHandler, onReceiveRPC)

ABI_EVENT(SingleNetworkInEventHandler, onReceive)

ABI_EVENT(NetworkOutEventHandler, onSendPacket)
ABI_EVENT(NetworkOutEventHandler, onSendRPC)

ABI_EVENT(SingleNetworkOutEventHandler, onSend)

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
