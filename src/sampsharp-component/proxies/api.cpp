#include <sdk.hpp>
#include <stdbool.h>
#include <Server/Components/Actors/actors.hpp>
#include <Server/Components/Checkpoints/checkpoints.hpp>
#include <Server/Components/Classes/classes.hpp>
#include <Server/Components/Console/console.hpp>
#include <Server/Components/CustomModels/custommodels.hpp>
#include <Server/Components/Dialogs/dialogs.hpp>
#include <Server/Components/Fixes/fixes.hpp>
#include <Server/Components/GangZones/gangzones.hpp>
#include <Server/Components/LegacyConfig/legacyconfig.hpp>
#include <Server/Components/Menus/menus.hpp>
#include <Server/Components/NPCs/npcs.hpp>
#include <Server/Components/Objects/objects.hpp>
#include <Server/Components/Pickups/pickups.hpp>
#include <Server/Components/Recordings/recordings.hpp>
#include <Server/Components/TextDraws/textdraws.hpp>
#include <Server/Components/TextLabels/textlabels.hpp>
#include <Server/Components/Vehicles/vehicles.hpp>

#include "../proxy-api.hpp"
#include <iostream>

#ifdef __clang__
#pragma clang diagnostic push
#pragma clang diagnostic ignored                                                                                       \
    "-Wreturn-type-c-linkage" // <FUNC> has C-linkage specified, but returns user-defined type '<TYPE>' which is
                              // incompatible with C [-Wreturn-type-c-linkage]

#endif

#ifdef _MSC_VER
#pragma warning(push)
#pragma warning(disable : 4190) // <FUNC> has C-linkage specified, but returns UDT '<TYPE>' which is incompatible with C

#endif

// Type aliases to prevent them from breaking proxy macros
using IntPair = Pair<int, int>;
using BoolStringPair = Pair<bool, StringView>;
// std::chrono::hours and minutes are 64-bit in libstdc++ and 32-bit in MSVC; the managed side always uses 32-bit.
using HoursAbi = std::chrono::duration<int32_t, std::ratio<3600>>;
using MinutesAbi = std::chrono::duration<int32_t, std::ratio<60>>;
using HoursMinutesPair = Pair<HoursAbi, MinutesAbi>;
using SizePair = Pair<size_t, size_t>;
using NewConnectionPlayerPair = Pair<NewConnectionResult, IPlayer*>;
using CarriagesArray = StaticArray<IVehicle*, MAX_VEHICLE_CARRIAGES>;
using VehicleModelArray = StaticArray<uint8_t, MAX_VEHICLE_MODELS>;
using SkillsArray = StaticArray<uint16_t, NUM_SKILL_LEVELS>;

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
PROXY_EVENT_HANDLER_BEGIN(ActorEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerGiveDamageActor, IPlayer&, IActor&, float, unsigned, BodyPart)
PROXY_EVENT_HANDLER_EVENT(void, onActorStreamOut, IActor&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onActorStreamIn, IActor&, IPlayer&)
PROXY_EVENT_HANDLER_END(ActorEventHandler, onPlayerGiveDamageActor, onActorStreamOut, onActorStreamIn)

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

PROXY_EVENT_HANDLER_BEGIN(PlayerCheckpointEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerEnterCheckpoint, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerLeaveCheckpoint, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerEnterRaceCheckpoint, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerLeaveRaceCheckpoint, IPlayer&)
PROXY_EVENT_HANDLER_END(PlayerCheckpointEventHandler, onPlayerEnterCheckpoint, onPlayerLeaveCheckpoint,
                        onPlayerEnterRaceCheckpoint, onPlayerLeaveRaceCheckpoint)

// include/Server/Components/Classes
PROXY(IClass, const PlayerClass&, getClass);
PROXY(IClass, void, setClass, PlayerClass&);
PROXY_CAST(IClass, IIDProvider);

PROXY(IPlayerClassData, const PlayerClass&, getClass);
PROXY(IPlayerClassData, void, setSpawnInfo, PlayerClass&);
PROXY(IPlayerClassData, void, spawnPlayer);

PROXY(IClassesComponent, IClass*, create, int, int, Vector3, float, WeaponSlots&);

PROXY_EVENT_DISPATCHER(IClassesComponent, ClassEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(ClassEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerRequestClass, IPlayer&, unsigned int)
PROXY_EVENT_HANDLER_END(ClassEventHandler, onPlayerRequestClass)

// include/Server/Components/Console
PROXY(IConsoleComponent, void, send, StringView, ConsoleCommandSenderData&);
PROXY(IConsoleComponent, void, sendMessage, ConsoleCommandSenderData&, StringView);

PROXY(ConsoleMessageHandler, void, handleConsoleMessage, StringView);

PROXY_EVENT_DISPATCHER(IConsoleComponent, ConsoleEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(ConsoleEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onConsoleText, StringView, StringView, const ConsoleCommandSenderData&)
PROXY_EVENT_HANDLER_EVENT(void, onRconLoginAttempt, IPlayer&, StringView, bool)
PROXY_EVENT_HANDLER_EVENT(void, onConsoleCommandListRequest, FlatHashSet<StringView>&)
PROXY_EVENT_HANDLER_END(ConsoleEventHandler, onConsoleText, onRconLoginAttempt, onConsoleCommandListRequest)

PROXY(IPlayerConsoleData, bool, hasConsoleAccess);
PROXY(IPlayerConsoleData, void, setConsoleAccessibility, bool);

// include/Server/Components/CustomModels
PROXY(IPlayerCustomModelsData, uint32_t, getCustomSkin);
PROXY(IPlayerCustomModelsData, void, setCustomSkin, uint32_t);
PROXY(IPlayerCustomModelsData, bool, sendDownloadUrl, StringView);

PROXY(ICustomModelsComponent, bool, addCustomModel, ModelType, int32_t, int32_t, StringView, StringView, int32_t,
      uint8_t, uint8_t);
PROXY(ICustomModelsComponent, bool, getBaseModel, uint32_t&, uint32_t&);
PROXY(ICustomModelsComponent, StringView, getModelNameFromChecksum, uint32_t);
PROXY(ICustomModelsComponent, bool, isValidCustomModel, int32_t);
PROXY(ICustomModelsComponent, bool, getCustomModelPath, int32_t, StringView&, StringView&);

PROXY_EVENT_DISPATCHER(ICustomModelsComponent, PlayerModelsEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerModelsEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerFinishedDownloading, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerRequestDownload, IPlayer&, ModelDownloadType, uint32_t)
PROXY_EVENT_HANDLER_END(PlayerModelsEventHandler, onPlayerFinishedDownloading, onPlayerRequestDownload)

// include/Server/Components/Databases
// @skip

// include/Server/Components/Dialogs
PROXY(IPlayerDialogData, void, hide, IPlayer&);
PROXY(IPlayerDialogData, void, show, IPlayer&, int, DialogStyle, StringView, StringView, StringView, StringView);
PROXY(IPlayerDialogData, void, get, int&, DialogStyle&, StringView&, StringView&, StringView&, StringView&);
PROXY(IPlayerDialogData, int, getActiveID)

PROXY_EVENT_DISPATCHER(IDialogsComponent, PlayerDialogEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerDialogEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onDialogResponse, IPlayer&, int, DialogResponse, int, StringView)
PROXY_EVENT_HANDLER_END(PlayerDialogEventHandler, onDialogResponse)

// include/Server/Components/Fixes
PROXY(IPlayerFixesData, bool, sendGameText, StringView, Milliseconds, int);
PROXY(IPlayerFixesData, bool, hideGameText, int);
PROXY(IPlayerFixesData, bool, hasGameText, int);
PROXY(IPlayerFixesData, bool, getGameText, int, StringView&, Milliseconds&, Milliseconds&);
PROXY(IPlayerFixesData, void, applyAnimation, IPlayer*, IActor*, AnimationData*);

PROXY(IFixesComponent, bool, sendGameTextToAll, StringView, Milliseconds, int);
PROXY(IFixesComponent, bool, hideGameTextForAll, int);
PROXY(IFixesComponent, void, clearAnimation, IPlayer*, IActor*);

// include/Server/Components/GangZones
PROXY(IBaseGangZone, bool, isShownForPlayer, IPlayer&);
PROXY(IBaseGangZone, bool, isFlashingForPlayer, IPlayer&);
PROXY(IBaseGangZone, void, showForPlayer, IPlayer&, Colour&);
PROXY(IBaseGangZone, void, hideForPlayer, IPlayer&);
PROXY(IBaseGangZone, void, flashForPlayer, IPlayer&, Colour&);
PROXY(IBaseGangZone, void, stopFlashForPlayer, IPlayer&);
PROXY(IBaseGangZone, GangZonePos, getPosition);
PROXY(IBaseGangZone, void, setPosition, GangZonePos&);
PROXY(IBaseGangZone, bool, isPlayerInside, IPlayer&);
PROXY(IBaseGangZone, const FlatHashSet<IPlayer*>&, getShownFor);
PROXY(IBaseGangZone, Colour, getFlashingColourForPlayer, IPlayer&);
PROXY(IBaseGangZone, Colour, getColourForPlayer, IPlayer&);
PROXY(IBaseGangZone, void, setLegacyPlayer, IPlayer*);
PROXY(IBaseGangZone, IPlayer*, getLegacyPlayer);
PROXY_CAST(IBaseGangZone, IIDProvider);

PROXY(IGangZonesComponent, IGangZone*, create, GangZonePos);
PROXY(IGangZonesComponent, const FlatHashSet<IGangZone*>&, getCheckingGangZones);
PROXY(IGangZonesComponent, void, useGangZoneCheck, IGangZone&, bool);
PROXY(IGangZonesComponent, int, toLegacyID, int);
PROXY(IGangZonesComponent, int, fromLegacyID, int);
PROXY(IGangZonesComponent, void, releaseLegacyID, int);
PROXY(IGangZonesComponent, int, reserveLegacyID);
PROXY(IGangZonesComponent, void, setLegacyID, int, int);

PROXY_EVENT_DISPATCHER(IGangZonesComponent, GangZoneEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(GangZoneEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerEnterGangZone, IPlayer&, IGangZone&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerLeaveGangZone, IPlayer&, IGangZone&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClickGangZone, IPlayer&, IGangZone&)
PROXY_EVENT_HANDLER_END(GangZoneEventHandler, onPlayerEnterGangZone, onPlayerLeaveGangZone, onPlayerClickGangZone)

PROXY(IPlayerGangZoneData, int, toLegacyID, int);
PROXY(IPlayerGangZoneData, int, fromLegacyID, int);
PROXY(IPlayerGangZoneData, void, releaseLegacyID, int);
PROXY(IPlayerGangZoneData, int, reserveLegacyID);
PROXY(IPlayerGangZoneData, void, setLegacyID, int, int);
PROXY(IPlayerGangZoneData, int, toClientID, int);
PROXY(IPlayerGangZoneData, int, fromClientID, int);
PROXY(IPlayerGangZoneData, void, releaseClientID, int);
PROXY(IPlayerGangZoneData, int, reserveClientID);
PROXY(IPlayerGangZoneData, void, setClientID, int, int);

// include/Server/Components/LegacyConfig
PROXY(ILegacyConfigComponent, StringView, getConfig, StringView);
PROXY(ILegacyConfigComponent, StringView, getLegacy, StringView);

// include/Server/Components/Menus
PROXY(IMenu, void, setColumnHeader, StringView, MenuColumn);
PROXY(IMenu, int, addCell, StringView, MenuColumn);
PROXY(IMenu, void, disableRow, MenuRow);
PROXY(IMenu, bool, isRowEnabled, MenuRow);
PROXY(IMenu, void, disable);
PROXY(IMenu, bool, isEnabled);
PROXY(IMenu, const Vector2&, getPosition);
PROXY(IMenu, int, getRowCount, MenuColumn);
PROXY(IMenu, int, getColumnCount);
PROXY(IMenu, Vector2, getColumnWidths);
PROXY(IMenu, StringView, getColumnHeader, MenuColumn);
PROXY(IMenu, StringView, getCell, MenuColumn, MenuRow);
PROXY(IMenu, void, initForPlayer, IPlayer&);
PROXY(IMenu, void, showForPlayer, IPlayer&);
PROXY(IMenu, void, hideForPlayer, IPlayer&);
PROXY_CAST(IMenu, IIDProvider);

PROXY(IPlayerMenuData, uint8_t, getMenuID);
PROXY(IPlayerMenuData, void, setMenuID, uint8_t);

PROXY(IMenusComponent, IMenu*, create, StringView, Vector2, uint8_t, float, float);

PROXY_EVENT_DISPATCHER(IMenusComponent, MenuEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(MenuEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerSelectedMenuRow, IPlayer&, MenuRow)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerExitedMenu, IPlayer&)
PROXY_EVENT_HANDLER_END(MenuEventHandler, onPlayerSelectedMenuRow, onPlayerExitedMenu)

// include/Server/Components/NPCs
// The vectors taken by const reference are proxied by value, as declared on the managed side: by value, a Vector3
// is passed by hidden pointer on Windows x64 but in SSE registers on Linux x64 (System V), where a reference
// parameter reads a wrong address (crash in NPC::setPosition).
PROXY(INPC, IPlayer*, getPlayer);
PROXY(INPC, Vector3, getPosition);
PROXY(INPC, void, setPosition, Vector3, bool);
PROXY(INPC, GTAQuat, getRotation);
PROXY(INPC, void, setRotation, GTAQuat, bool);
PROXY(INPC, int, getVirtualWorld);
PROXY(INPC, void, setVirtualWorld, int);
PROXY(INPC, unsigned, getInterior);
PROXY(INPC, void, setInterior, unsigned);
PROXY(INPC, Vector3, getVelocity);
PROXY(INPC, void, setVelocity, Vector3, bool);
PROXY(INPC, void, spawn);
PROXY(INPC, void, respawn);
PROXY(INPC, bool, isDead);
PROXY(INPC, void, setSkin, int);
PROXY(INPC, void, setWeapon, uint8_t);
PROXY(INPC, uint8_t, getWeapon);
PROXY(INPC, void, setAmmo, int);
PROXY(INPC, int, getAmmo);
PROXY(INPC, float, getHealth);
PROXY(INPC, void, setHealth, float);
PROXY(INPC, float, getArmour);
PROXY(INPC, void, setArmour, float);
PROXY(INPC, bool, isInvulnerable);
PROXY(INPC, void, setInvulnerable, bool);
PROXY(INPC, bool, isMoving);
PROXY(INPC, bool, move, Vector3, NPCMoveType, float, float);
PROXY(INPC, bool, moveToPlayer, IPlayer&, NPCMoveType, float, float, Milliseconds, bool);
PROXY(INPC, void, stopMove);
PROXY(INPC, const FlatPtrHashSet<IPlayer>&, streamedForPlayers);
PROXY(INPC, void, clearAnimations);
PROXY(INPC, void, applyAnimation, const AnimationData&);
PROXY(INPC, bool, isStreamedInForPlayer, const IPlayer&);
PROXY(INPC, void, setWeaponSkillLevel, PlayerWeaponSkill, int);
PROXY(INPC, int, getWeaponSkillLevel, PlayerWeaponSkill);
PROXY(INPC, void, setKeys, uint16_t, uint16_t, uint16_t);
PROXY(INPC, void, getKeys, uint16_t&, uint16_t&, uint16_t&);
PROXY(INPC, void, meleeAttack, int, bool);
PROXY(INPC, void, stopMeleeAttack);
PROXY(INPC, bool, isMeleeAttacking);
PROXY(INPC, void, setFightingStyle, PlayerFightingStyle);
PROXY(INPC, PlayerFightingStyle, getFightingStyle);
PROXY(INPC, void, enableReloading, bool);
PROXY(INPC, bool, isReloadEnabled);
PROXY(INPC, bool, isReloading);
PROXY(INPC, void, enableInfiniteAmmo, bool);
PROXY(INPC, bool, isInfiniteAmmoEnabled);
PROXY(INPC, PlayerWeaponState, getWeaponState);
PROXY(INPC, void, setWeaponState, PlayerWeaponState);
PROXY(INPC, void, setAmmoInClip, int);
PROXY(INPC, int, getAmmoInClip);
PROXY(INPC, void, shoot, int, PlayerBulletHitType, uint8_t, Vector3, Vector3, bool, EntityCheckType);
PROXY(INPC, bool, isShooting);
PROXY(INPC, void, aimAt, Vector3, bool, int, bool, Vector3, EntityCheckType);
PROXY(INPC, void, aimAtPlayer, IPlayer&, bool, int, bool, Vector3, Vector3, EntityCheckType);
PROXY(INPC, void, stopAim);
PROXY(INPC, bool, isAiming);
PROXY(INPC, bool, isAimingAtPlayer, IPlayer&);
PROXY(INPC, void, setWeaponAccuracy, uint8_t, float);
PROXY(INPC, float, getWeaponAccuracy, uint8_t);
PROXY(INPC, void, setWeaponReloadTime, uint8_t, int);
PROXY(INPC, int, getWeaponReloadTime, uint8_t);
PROXY(INPC, int, getWeaponActualReloadTime, uint8_t);
PROXY(INPC, void, setWeaponShootTime, uint8_t, int);
PROXY(INPC, int, getWeaponShootTime, uint8_t);
PROXY(INPC, void, setWeaponClipSize, uint8_t, int);
PROXY(INPC, int, getWeaponClipSize, uint8_t);
PROXY(INPC, int, getWeaponActualClipSize, uint8_t);
PROXY(INPC, void, enterVehicle, IVehicle&, uint8_t, NPCMoveType);
PROXY(INPC, void, exitVehicle);
PROXY(INPC, bool, putInVehicle, IVehicle&, uint8_t);
PROXY(INPC, bool, removeFromVehicle);
PROXY(INPC, bool, moveByPath, int, NPCMoveType, float, bool);
PROXY(INPC, void, pausePath);
PROXY(INPC, void, resumePath);
PROXY(INPC, void, stopPath);
PROXY(INPC, bool, isMovingByPath);
PROXY(INPC, bool, isPathPaused);
PROXY(INPC, int, getCurrentPathId);
PROXY(INPC, int, getCurrentPathPointIndex);
PROXY(INPC, IVehicle*, getVehicle);
PROXY(INPC, int, getVehicleSeat);
PROXY(INPC, IVehicle*, getEnteringVehicle);
PROXY(INPC, int, getEnteringVehicleSeat);
PROXY(INPC, void, useVehicleSiren, bool);
PROXY(INPC, bool, isVehicleSirenUsed);
PROXY(INPC, void, setVehicleHealth, float);
PROXY(INPC, float, getVehicleHealth);
PROXY(INPC, void, setVehicleHydraThrusters, int);
PROXY(INPC, int, getVehicleHydraThrusters);
PROXY(INPC, void, setVehicleGearState, int);
PROXY(INPC, int, getVehicleGearState);
PROXY(INPC, void, setVehicleTrainSpeed, float);
PROXY(INPC, float, getVehicleTrainSpeed);
PROXY(INPC, void, resetAnimation);
PROXY(INPC, void, setAnimation, int, float, bool, bool, bool, bool, int);
PROXY(INPC, void, getAnimation, int&, float&, bool&, bool&, bool&, bool&, int&);
PROXY(INPC, void, setSpecialAction, PlayerSpecialAction);
PROXY(INPC, PlayerSpecialAction, getSpecialAction);
PROXY_AS(INPC_startPlaybackByName, INPC, bool, startPlayback, StringView, bool, Vector3, GTAQuat);
PROXY_AS(INPC_startPlaybackById, INPC, bool, startPlayback, int, bool, Vector3, GTAQuat);
PROXY(INPC, void, stopPlayback);
PROXY(INPC, void, pausePlayback, bool);
PROXY(INPC, bool, isPlayingPlayback);
PROXY(INPC, bool, isPlaybackPaused);
PROXY(INPC, bool, playNode, int, NPCMoveType, float, float, bool);
PROXY(INPC, void, stopPlayingNode);
PROXY(INPC, void, pausePlayingNode);
PROXY(INPC, void, resumePlayingNode);
PROXY(INPC, bool, isPlayingNodePaused);
PROXY(INPC, bool, isPlayingNode);
PROXY(INPC, uint16_t, changeNode, int, uint16_t);
PROXY(INPC, bool, updateNodePoint, uint16_t);
PROXY(INPC, void, setSurfingData, PlayerSurfingData);
PROXY(INPC, PlayerSurfingData, getSurfingData);
PROXY(INPC, void, resetSurfingData);
PROXY(INPC, bool, isMovingToPlayer, IPlayer&);
PROXY(INPC, void, kill, IPlayer*, uint8_t);
PROXY(INPC, IPlayer*, getPlayerAimingAt);
PROXY(INPC, IPlayer*, getPlayerMovingTo);
PROXY(INPC, Vector3, getPositionMovingTo);
PROXY(INPC, void, setVehiclePosition, Vector3, bool);
PROXY(INPC, void, setVehicleRotation, GTAQuat, bool);
PROXY(INPC, Vector3, getVehiclePosition);
PROXY(INPC, GTAQuat, getVehicleRotation);
PROXY_CAST(INPC, IIDProvider);
PROXY(INPCComponent, INPC*, create, StringView);
PROXY(INPCComponent, void, destroy, INPC&);
PROXY(INPCComponent, int, createPath);
PROXY(INPCComponent, bool, destroyPath, int);
PROXY(INPCComponent, void, destroyAllPaths);
PROXY(INPCComponent, size_t, getPathCount);
PROXY(INPCComponent, bool, addPointToPath, int, Vector3, float);
PROXY(INPCComponent, bool, removePointFromPath, int, size_t);
PROXY(INPCComponent, bool, clearPath, int);
PROXY(INPCComponent, size_t, getPathPointCount, int);
PROXY(INPCComponent, bool, getPathPoint, int, size_t, Vector3&, float&);
PROXY(INPCComponent, bool, hasPathPointInRange, int, Vector3, float);
PROXY(INPCComponent, bool, isValidPath, int);
PROXY(INPCComponent, int, loadRecord, StringView);
PROXY(INPCComponent, bool, unloadRecord, int);
PROXY(INPCComponent, bool, isValidRecord, int);
PROXY(INPCComponent, size_t, getRecordCount);
PROXY(INPCComponent, void, unloadAllRecords);
PROXY(INPCComponent, bool, openNode, int);
PROXY(INPCComponent, void, closeNode, int);
PROXY(INPCComponent, bool, isNodeOpen, int);
PROXY(INPCComponent, uint8_t, getNodeType, int);
PROXY(INPCComponent, bool, setNodePoint, int, uint16_t);
PROXY(INPCComponent, bool, getNodePointPosition, int, Vector3&);
PROXY(INPCComponent, int, getNodePointCount, int);
PROXY(INPCComponent, bool, getNodeInfo, int, uint32_t&, uint32_t&, uint32_t&);
PROXY_CAST(INPCComponent, INetworkComponent);

PROXY_EVENT_DISPATCHER(INPCComponent, NPCEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(NPCEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onNPCFinishMove, INPC&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCCreate, INPC&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCDestroy, INPC&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCSpawn, INPC&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCRespawn, INPC&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCWeaponStateChange, INPC&, PlayerWeaponState, PlayerWeaponState)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCTakeDamage, INPC&, IPlayer&, float, uint8_t, BodyPart)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCGiveDamage, INPC&, IPlayer&, float, uint8_t, BodyPart)
PROXY_EVENT_HANDLER_EVENT(void, onNPCDeath, INPC&, IPlayer*, int)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotMissed, INPC&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotPlayer, INPC&, IPlayer&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotNPC, INPC&, INPC&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotVehicle, INPC&, IVehicle&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotObject, INPC&, IObject&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCShotPlayerObject, INPC&, IPlayerObject&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(void, onNPCPlaybackStart, INPC&, int)
PROXY_EVENT_HANDLER_EVENT(void, onNPCPlaybackEnd, INPC&, int)
PROXY_EVENT_HANDLER_EVENT(void, onNPCFinishNodePoint, INPC&, int, uint16_t)
PROXY_EVENT_HANDLER_EVENT(void, onNPCFinishNode, INPC&, int)
PROXY_EVENT_HANDLER_EVENT(bool, onNPCChangeNode, INPC&, int, int)
PROXY_EVENT_HANDLER_EVENT(void, onNPCFinishMovePathPoint, INPC&, int, int)
PROXY_EVENT_HANDLER_EVENT(void, onNPCFinishMovePath, INPC&, int)
PROXY_EVENT_HANDLER_END(NPCEventHandler, onNPCFinishMove, onNPCCreate, onNPCDestroy, onNPCSpawn, onNPCRespawn,
                        onNPCWeaponStateChange, onNPCTakeDamage, onNPCGiveDamage, onNPCDeath, onNPCShotMissed,
                        onNPCShotPlayer, onNPCShotNPC, onNPCShotVehicle, onNPCShotObject, onNPCShotPlayerObject,
                        onNPCPlaybackStart, onNPCPlaybackEnd, onNPCFinishNodePoint, onNPCFinishNode, onNPCChangeNode,
                        onNPCFinishMovePathPoint, onNPCFinishMovePath)

// include/Server/Components/Objects
PROXY(IBaseObject, void, setDrawDistance, float);
PROXY(IBaseObject, float, getDrawDistance);
PROXY(IBaseObject, void, setModel, int);
PROXY(IBaseObject, int, getModel);
PROXY(IBaseObject, void, setCameraCollision, bool);
PROXY(IBaseObject, bool, getCameraCollision);
PROXY(IBaseObject, void, move, ObjectMoveData&);
PROXY(IBaseObject, bool, isMoving);
PROXY(IBaseObject, void, stop);
PROXY(IBaseObject, const ObjectMoveData&, getMovingData);
PROXY(IBaseObject, void, attachToVehicle, IVehicle&, Vector3, Vector3);
PROXY(IBaseObject, void, resetAttachment);
PROXY(IBaseObject, const ObjectAttachmentData&, getAttachmentData);
PROXY(IBaseObject, bool, getMaterialData, uint32_t, const ObjectMaterialData*&);
PROXY(IBaseObject, void, setMaterial, uint32_t, int, StringView, StringView, Colour);
PROXY(IBaseObject, void, setMaterialText, uint32_t, StringView, ObjectMaterialSize, StringView, int, bool, Colour,
      Colour, ObjectMaterialTextAlign);
PROXY_CAST(IBaseObject, IEntity);

PROXY(IObject, void, attachToPlayer, IPlayer&, Vector3, Vector3);
PROXY(IObject, void, attachToObject, IObject&, Vector3, Vector3, bool);

PROXY(IPlayerObject, void, attachToObject, IPlayerObject&, Vector3, Vector3);
PROXY(IPlayerObject, void, attachToPlayer, IPlayer&, Vector3, Vector3);
PROXY_AS(IPlayerObject_attachToObject_sync, IPlayerObject, void, attachToObject, IPlayerObject&, Vector3, Vector3, bool);

PROXY(IObjectsComponent, void, setDefaultCameraCollision, bool);
PROXY(IObjectsComponent, bool, getDefaultCameraCollision);
PROXY(IObjectsComponent, IObject*, create, int, Vector3, Vector3, float);
PROXY_EVENT_DISPATCHER(IObjectsComponent, ObjectEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(ObjectEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onMoved, IObject&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerObjectMoved, IPlayer&, IPlayerObject&)
PROXY_EVENT_HANDLER_EVENT(void, onObjectSelected, IPlayer&, IObject&, int, Vector3)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerObjectSelected, IPlayer&, IPlayerObject&, int, Vector3)
PROXY_EVENT_HANDLER_EVENT(void, onObjectEdited, IPlayer&, IObject&, ObjectEditResponse, Vector3, Vector3)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerObjectEdited, IPlayer&, IPlayerObject&, ObjectEditResponse, Vector3, Vector3)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerAttachedObjectEdited, IPlayer&, int, bool, const ObjectAttachmentSlotData&)
PROXY_EVENT_HANDLER_END(ObjectEventHandler, onMoved, onPlayerObjectMoved, onObjectSelected, onPlayerObjectSelected,
                        onObjectEdited, onPlayerObjectEdited, onPlayerAttachedObjectEdited)

PROXY(IPlayerObjectData, IPlayerObject*, create, int, Vector3, Vector3, float);
PROXY(IPlayerObjectData, void, setAttachedObject, int, ObjectAttachmentSlotData&);
PROXY(IPlayerObjectData, void, removeAttachedObject, int);
PROXY(IPlayerObjectData, bool, hasAttachedObject, int);
PROXY(IPlayerObjectData, const ObjectAttachmentSlotData&, getAttachedObject, int);
PROXY(IPlayerObjectData, void, beginSelecting);
PROXY(IPlayerObjectData, bool, selectingObject);
PROXY(IPlayerObjectData, void, endEditing);
PROXY(IPlayerObjectData, void, beginEditing, IObject&);
PROXY_AS(IPlayerObjectData_beginEditing_player, IPlayerObjectData, void, beginEditing, IPlayerObject&);
PROXY(IPlayerObjectData, bool, editingObject);
PROXY(IPlayerObjectData, void, editAttachedObject, int);
PROXY(IPlayerObjectData, ObjectEditingType, getEditingType);
PROXY_CAST_NAMED(IPlayerObjectData, IPlayerObjectData, IPool<IPlayerObject>, IPool);

// include/Server/Components/Pawn
// @skip

// include/Server/Components/Pickups

PROXY(IBasePickup, void, setType, PickupType, bool);
PROXY(IBasePickup, PickupType, getType);
PROXY(IBasePickup, void, setPositionNoUpdate, Vector3);
PROXY(IBasePickup, void, setModel, int, bool);
PROXY(IBasePickup, int, getModel);
PROXY(IBasePickup, bool, isStreamedInForPlayer, const IPlayer&);
PROXY(IBasePickup, void, streamInForPlayer, IPlayer&);
PROXY(IBasePickup, void, streamOutForPlayer, IPlayer&);
PROXY(IBasePickup, void, setPickupHiddenForPlayer, IPlayer&, bool);
PROXY(IBasePickup, bool, isPickupHiddenForPlayer, IPlayer&);
PROXY(IBasePickup, void, setLegacyPlayer, IPlayer*);
PROXY(IBasePickup, IPlayer*, getLegacyPlayer);
PROXY_CAST(IBasePickup, IEntity);

PROXY(IPickupsComponent, IPickup*, create, int, PickupType, Vector3, uint32_t, bool);
PROXY(IPickupsComponent, int, toLegacyID, int);
PROXY(IPickupsComponent, int, fromLegacyID, int);
PROXY(IPickupsComponent, void, releaseLegacyID, int);
PROXY(IPickupsComponent, int, reserveLegacyID);
PROXY(IPickupsComponent, void, setLegacyID, int, int);

PROXY_EVENT_DISPATCHER(IPickupsComponent, PickupEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PickupEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerPickUpPickup, IPlayer&, IPickup&)
PROXY_EVENT_HANDLER_END(PickupEventHandler, onPlayerPickUpPickup)

PROXY(IPlayerPickupData, int, toLegacyID, int);
PROXY(IPlayerPickupData, int, fromLegacyID, int);
PROXY(IPlayerPickupData, void, releaseLegacyID, int);
PROXY(IPlayerPickupData, int, reserveLegacyID);
PROXY(IPlayerPickupData, void, setLegacyID, int, int);
PROXY(IPlayerPickupData, int, toClientID, int);
PROXY(IPlayerPickupData, int, fromClientID, int);
PROXY(IPlayerPickupData, void, releaseClientID, int);
PROXY(IPlayerPickupData, int, reserveClientID);
PROXY(IPlayerPickupData, void, setClientID, int, int);

// include/Server/Components/Recordings
PROXY(IPlayerRecordingData, void, start, PlayerRecordingType, StringView);
PROXY(IPlayerRecordingData, void, stop);

// include/Server/Components/TextDraws
PROXY(ITextDrawBase, Vector2, getPosition);
PROXY(ITextDrawBase, ITextDrawBase&, setPosition, Vector2);
PROXY(ITextDrawBase, void, setText, StringView);
PROXY(ITextDrawBase, StringView, getText);
PROXY(ITextDrawBase, ITextDrawBase&, setLetterSize, Vector2);
PROXY(ITextDrawBase, Vector2, getLetterSize);
PROXY(ITextDrawBase, ITextDrawBase&, setTextSize, Vector2);
PROXY(ITextDrawBase, Vector2, getTextSize);
PROXY(ITextDrawBase, ITextDrawBase&, setAlignment, TextDrawAlignmentTypes);
PROXY(ITextDrawBase, TextDrawAlignmentTypes, getAlignment);
PROXY(ITextDrawBase, ITextDrawBase&, setColour, Colour);
PROXY(ITextDrawBase, Colour, getLetterColour);
PROXY(ITextDrawBase, ITextDrawBase&, useBox, bool);
PROXY(ITextDrawBase, bool, hasBox);
PROXY(ITextDrawBase, ITextDrawBase&, setBoxColour, Colour);
PROXY(ITextDrawBase, Colour, getBoxColour);
PROXY(ITextDrawBase, ITextDrawBase&, setShadow, int);
PROXY(ITextDrawBase, int, getShadow);
PROXY(ITextDrawBase, ITextDrawBase&, setOutline, int);
PROXY(ITextDrawBase, int, getOutline);
PROXY(ITextDrawBase, ITextDrawBase&, setBackgroundColour, Colour);
PROXY(ITextDrawBase, Colour, getBackgroundColour);
PROXY(ITextDrawBase, ITextDrawBase&, setStyle, TextDrawStyle);
PROXY(ITextDrawBase, TextDrawStyle, getStyle);
PROXY(ITextDrawBase, ITextDrawBase&, setProportional, bool);
PROXY(ITextDrawBase, bool, isProportional);
PROXY(ITextDrawBase, ITextDrawBase&, setSelectable, bool);
PROXY(ITextDrawBase, bool, isSelectable);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewModel, int);
PROXY(ITextDrawBase, int, getPreviewModel);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewRotation, Vector3);
PROXY(ITextDrawBase, Vector3, getPreviewRotation);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewVehicleColour, int, int);
PROXY(ITextDrawBase, IntPair, getPreviewVehicleColour);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewZoom, float);
PROXY(ITextDrawBase, float, getPreviewZoom);
PROXY(ITextDrawBase, void, restream);
PROXY_CAST(ITextDrawBase, IIDProvider);

PROXY(ITextDraw, void, showForPlayer, IPlayer&);
PROXY(ITextDraw, void, hideForPlayer, IPlayer&);
PROXY(ITextDraw, bool, isShownForPlayer, const IPlayer&);
PROXY(ITextDraw, void, setTextForPlayer, IPlayer&, StringView);

PROXY(IPlayerTextDraw, void, show);
PROXY(IPlayerTextDraw, void, hide);
PROXY(IPlayerTextDraw, bool, isShown);

PROXY(ITextDrawsComponent, ITextDraw*, create, Vector2, StringView);
PROXY_AS(ITextDrawsComponent_create_model, ITextDrawsComponent, ITextDraw*, create, Vector2, int);
PROXY_EVENT_DISPATCHER(ITextDrawsComponent, TextDrawEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(TextDrawEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClickTextDraw, IPlayer&, ITextDraw&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClickPlayerTextDraw, IPlayer&, IPlayerTextDraw&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerCancelTextDrawSelection, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerCancelPlayerTextDrawSelection, IPlayer&)
PROXY_EVENT_HANDLER_END(TextDrawEventHandler, onPlayerClickTextDraw, onPlayerClickPlayerTextDraw,
                        onPlayerCancelTextDrawSelection, onPlayerCancelPlayerTextDrawSelection)

PROXY(IPlayerTextDrawData, void, beginSelection, Colour);
PROXY(IPlayerTextDrawData, bool, isSelecting);
PROXY(IPlayerTextDrawData, void, endSelection);
PROXY(IPlayerTextDrawData, IPlayerTextDraw*, create, Vector2, StringView);
PROXY_AS(IPlayerTextDrawData_create_model, IPlayerTextDrawData, IPlayerTextDraw*, create, Vector2, int);
PROXY_CAST_NAMED(IPlayerTextDrawData, IPlayerTextDrawData, IPool<IPlayerTextDraw>, IPool);

// include/Server/Components/TextLabels
PROXY(ITextLabelBase, void, setText, StringView);
PROXY(ITextLabelBase, StringView, getText);
PROXY(ITextLabelBase, void, setColour, Colour);
PROXY(ITextLabelBase, Colour, getColour);
PROXY(ITextLabelBase, void, setDrawDistance, float);
PROXY(ITextLabelBase, float, getDrawDistance);
PROXY(ITextLabelBase, void, attachToPlayer, IPlayer&, Vector3);
PROXY(ITextLabelBase, void, attachToVehicle, IVehicle&, Vector3);
PROXY(ITextLabelBase, const TextLabelAttachmentData&, getAttachmentData);
PROXY(ITextLabelBase, void, detachFromPlayer, Vector3);
PROXY(ITextLabelBase, void, detachFromVehicle, Vector3);
PROXY(ITextLabelBase, void, setTestLOS, bool);
PROXY(ITextLabelBase, bool, getTestLOS);
PROXY(ITextLabelBase, void, setColourAndText, Colour, StringView);
PROXY_CAST(ITextLabelBase, IEntity);

PROXY(ITextLabel, bool, isStreamedInForPlayer, IPlayer&);
PROXY(ITextLabel, void, streamInForPlayer, IPlayer&);
PROXY(ITextLabel, void, streamOutForPlayer, IPlayer&);

PROXY(ITextLabelsComponent, ITextLabel*, create, StringView, Colour, Vector3, float, int, bool);
PROXY_AS(ITextLabelsComponent_create_player, ITextLabelsComponent, ITextLabel*, create, StringView, Colour, Vector3, float, int, bool,
               IPlayer&);
PROXY_AS(ITextLabelsComponent_create_vehicle, ITextLabelsComponent, ITextLabel*, create, StringView, Colour, Vector3, float, int, bool,
               IVehicle&);

PROXY(IPlayerTextLabelData, IPlayerTextLabel*, create, StringView, Colour, Vector3, float, bool);
PROXY_AS(IPlayerTextLabelData_create_player, IPlayerTextLabelData, IPlayerTextLabel*, create, StringView, Colour, Vector3, float, bool,
               IPlayer&);
PROXY_AS(IPlayerTextLabelData_create_vehicle, IPlayerTextLabelData, IPlayerTextLabel*, create, StringView, Colour, Vector3, float, bool,
               IVehicle&);
PROXY_CAST_NAMED(IPlayerTextLabelData, IPlayerTextLabelData, IPool<IPlayerTextLabel>, IPool);

// include/Server/Components/Timers
// @skip

// include/Server/Components/Unicode
// @skip

// include/Server/Components/Variables
// @skip

// include/Server/Components/Vehicles

PROXY(IVehicle, void, setSpawnData, VehicleSpawnData&);
PROXY(IVehicle, VehicleSpawnData, getSpawnData);
PROXY(IVehicle, bool, isStreamedInForPlayer, IPlayer&);
PROXY(IVehicle, void, streamInForPlayer, IPlayer&);
PROXY(IVehicle, void, streamOutForPlayer, IPlayer&);
PROXY(IVehicle, void, setColour, int, int);
PROXY(IVehicle, IntPair, getColour);
PROXY(IVehicle, void, setHealth, float);
PROXY(IVehicle, float, getHealth);
PROXY(IVehicle, bool, updateFromDriverSync, VehicleDriverSyncPacket&, IPlayer&);
PROXY(IVehicle, bool, updateFromPassengerSync, VehiclePassengerSyncPacket&, IPlayer&);
PROXY(IVehicle, bool, updateFromUnoccupied, VehicleUnoccupiedSyncPacket&, IPlayer&);
PROXY(IVehicle, bool, updateFromTrailerSync, VehicleTrailerSyncPacket&, IPlayer&);
PROXY(IVehicle, const FlatPtrHashSet<IPlayer>&, streamedForPlayers);
PROXY(IVehicle, IPlayer*, getDriver);
PROXY(IVehicle, const FlatHashSet<IPlayer*>&, getPassengers);
PROXY(IVehicle, void, setPlate, StringView);
PROXY(IVehicle, StringView, getPlate);
PROXY(IVehicle, void, setDamageStatus, int, int, uint8_t, uint8_t, IPlayer*);
PROXY(IVehicle, void, getDamageStatus, int&, int&, int&, int&);
PROXY(IVehicle, void, setPaintJob, int);
PROXY(IVehicle, int, getPaintJob);
PROXY(IVehicle, void, addComponent, int);
PROXY(IVehicle, int, getComponentInSlot, int);
PROXY(IVehicle, void, removeComponent, int);
PROXY(IVehicle, void, putPlayer, IPlayer&, int);
PROXY(IVehicle, void, setZAngle, float);
PROXY(IVehicle, float, getZAngle);
PROXY(IVehicle, void, setParams, VehicleParams&);
PROXY(IVehicle, void, setParamsForPlayer, IPlayer&, VehicleParams&);
PROXY(IVehicle, VehicleParams, getParams);
PROXY(IVehicle, bool, isDead);
PROXY(IVehicle, void, respawn);
PROXY(IVehicle, Seconds, getRespawnDelay);
PROXY(IVehicle, void, setRespawnDelay, Seconds);
PROXY(IVehicle, bool, isRespawning);
PROXY(IVehicle, void, setInterior, int);
PROXY(IVehicle, int, getInterior);
PROXY(IVehicle, void, attachTrailer, IVehicle&);
PROXY(IVehicle, void, detachTrailer);
PROXY(IVehicle, bool, isTrailer);
PROXY(IVehicle, IVehicle*, getTrailer);
PROXY(IVehicle, IVehicle*, getCab);
PROXY(IVehicle, void, repair);
PROXY(IVehicle, void, addCarriage, IVehicle*, int);
PROXY(IVehicle, void, updateCarriage, Vector3, Vector3);
PROXY(IVehicle, const CarriagesArray&, getCarriages);
PROXY(IVehicle, void, setVelocity, Vector3);
PROXY(IVehicle, Vector3, getVelocity);
PROXY(IVehicle, void, setAngularVelocity, Vector3);
PROXY(IVehicle, Vector3, getAngularVelocity);
PROXY(IVehicle, int, getModel);
PROXY(IVehicle, uint8_t, getLandingGearState);
PROXY(IVehicle, bool, hasBeenOccupied);
PROXY(IVehicle, const TimePoint&, getLastOccupiedTime);
PROXY(IVehicle, const TimePoint&, getLastSpawnTime);
PROXY(IVehicle, bool, isOccupied);
PROXY(IVehicle, void, setSiren, bool);
PROXY(IVehicle, uint8_t, getSirenState);
PROXY(IVehicle, uint32_t, getHydraThrustAngle);
PROXY(IVehicle, float, getTrainSpeed);
PROXY(IVehicle, int, getLastDriverPoolID);
PROXY_CAST(IVehicle, IEntity);

PROXY(IVehiclesComponent, VehicleModelArray&, models);
PROXY(IVehiclesComponent, IVehicle*, create, bool, int, Vector3, float, int, int, Seconds, bool);
PROXY_EVENT_DISPATCHER(IVehiclesComponent, VehicleEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(VehicleEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onVehicleStreamIn, IVehicle&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onVehicleStreamOut, IVehicle&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onVehicleDeath, IVehicle&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerEnterVehicle, IPlayer&, IVehicle&, bool)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerExitVehicle, IPlayer&, IVehicle&)
PROXY_EVENT_HANDLER_EVENT(void, onVehicleDamageStatusUpdate, IVehicle&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(bool, onVehiclePaintJob, IPlayer&, IVehicle&, int)
PROXY_EVENT_HANDLER_EVENT(bool, onVehicleMod, IPlayer&, IVehicle&, int)
PROXY_EVENT_HANDLER_EVENT(bool, onVehicleRespray, IPlayer&, IVehicle&, int, int)
PROXY_EVENT_HANDLER_EVENT(void, onEnterExitModShop, IPlayer&, bool, int)
PROXY_EVENT_HANDLER_EVENT(void, onVehicleSpawn, IVehicle&)
PROXY_EVENT_HANDLER_EVENT(bool, onUnoccupiedVehicleUpdate, IVehicle&, IPlayer&, UnoccupiedVehicleUpdate const)
PROXY_EVENT_HANDLER_EVENT(bool, onTrailerUpdate, IPlayer&, IVehicle&)
PROXY_EVENT_HANDLER_EVENT(bool, onVehicleSirenStateChange, IPlayer&, IVehicle&, uint8_t)
PROXY_EVENT_HANDLER_END(VehicleEventHandler, onVehicleStreamIn, onVehicleStreamOut, onVehicleDeath,
                        onPlayerEnterVehicle, onPlayerExitVehicle, onVehicleDamageStatusUpdate, onVehiclePaintJob,
                        onVehicleMod, onVehicleRespray, onEnterExitModShop, onVehicleSpawn, onUnoccupiedVehicleUpdate,
                        onTrailerUpdate, onVehicleSirenStateChange)

PROXY(IPlayerVehicleData, IVehicle*, getVehicle);
PROXY(IPlayerVehicleData, void, resetVehicle);
PROXY(IPlayerVehicleData, int, getSeat);
PROXY(IPlayerVehicleData, bool, isInModShop);
PROXY(IPlayerVehicleData, bool, isInDriveByMode);
PROXY(IPlayerVehicleData, bool, isCuffed);

// include/component
PROXY(IExtensible, IExtension*, getExtension, UID);
PROXY(IExtensible, bool, addExtension, IExtension*, bool);
PROXY(IExtensible, bool, removeExtension, IExtension*);
PROXY_AS(IExtensible_removeExtension_uid, IExtensible, bool, removeExtension, UID);

PROXY(IComponent, int, supportedVersion);
PROXY(IComponent, StringView, componentName);
PROXY(IComponent, ComponentType, componentType);
PROXY(IComponent, SemanticVersion, componentVersion);
PROXY_CAST(IComponent, IUIDProvider);

PROXY(IComponentList, IComponent*, queryComponent, UID);

// include/core
PROXY(IConfig, StringView, getString, StringView);
PROXY(IConfig, int*, getInt, StringView);
PROXY(IConfig, float*, getFloat, StringView);
PROXY(IConfig, size_t, getStrings, StringView, Span<StringView>);
PROXY(IConfig, size_t, getStringsCount, StringView);
PROXY(IConfig, ConfigOptionType, getType, StringView);
PROXY(IConfig, size_t, getBansCount);
PROXY(IConfig, const BanEntry&, getBan, size_t);
PROXY(IConfig, void, addBan, BanEntry&);
PROXY_AS(IConfig_removeBan_index, IConfig, void, removeBan, size_t);
PROXY(IConfig, void, removeBan, BanEntry&);
PROXY(IConfig, void, writeBans);
PROXY(IConfig, void, reloadBans);
PROXY(IConfig, void, clearBans);
PROXY(IConfig, bool, isBanned, BanEntry&);
PROXY(IConfig, BoolStringPair, getNameFromAlias, StringView);
PROXY(IConfig, bool*, getBool, StringView);

PROXY(ICore, SemanticVersion, getVersion);
PROXY(ICore, int, getNetworkBitStreamVersion);
PROXY(ICore, IPlayerPool&, getPlayers);
PROXY(ICore, IConfig&, getConfig);
PROXY(ICore, const FlatPtrHashSet<INetwork>&, getNetworks);
PROXY(ICore, unsigned, getTickCount);
PROXY(ICore, void, setGravity, float);
PROXY(ICore, float, getGravity);
PROXY(ICore, void, setWeather, int);
PROXY(ICore, void, setWorldTime, HoursAbi);
PROXY(ICore, void, useStuntBonuses, bool);
PROXY(ICore, void, setData, SettableCoreDataType, StringView);
PROXY(ICore, void, setThreadSleep, Microseconds);
PROXY(ICore, void, useDynTicks, const bool);
PROXY(ICore, void, resetAll);
PROXY(ICore, void, reloadAll);
PROXY(ICore, StringView, getWeaponName, PlayerWeapon);
PROXY(ICore, void, connectBot, StringView, StringView);
PROXY(ICore, unsigned, tickRate);
PROXY(ICore, StringView, getVersionHash);
PROXY_CAST(ICore, ILogger);

PROXY_EVENT_DISPATCHER(ICore, CoreEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER_BEGIN(CoreEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onTick, Microseconds, TimePoint)
PROXY_EVENT_HANDLER_END(CoreEventHandler, onTick)

// include/entity
PROXY(IIDProvider, int, getID);

PROXY(IEntity, Vector3, getPosition);
PROXY(IEntity, void, setPosition, Vector3);
PROXY(IEntity, GTAQuat, getRotation);
PROXY(IEntity, void, setRotation, GTAQuat);
PROXY(IEntity, int, getVirtualWorld);
PROXY(IEntity, void, setVirtualWorld, int);

// include/events
PROXY_AS(IEventDispatcher_addEventHandler, IEventDispatcher<void*>, bool, addEventHandler, void**, event_order_t);
PROXY_AS(IEventDispatcher_hasEventHandler, IEventDispatcher<void*>, bool, hasEventHandler, void**, event_order_t&);
PROXY_AS(IEventDispatcher_removeEventHandler, IEventDispatcher<void*>, bool, removeEventHandler, void**);
PROXY_AS(IEventDispatcher_count, IEventDispatcher<void*>, size_t, count);

PROXY_AS(IIndexedEventDispatcher_addEventHandler, IIndexedEventDispatcher<void*>, bool, addEventHandler, void**, size_t,
            event_order_t);
PROXY_AS(IIndexedEventDispatcher_hasEventHandler, IIndexedEventDispatcher<void*>, bool, hasEventHandler, void**, size_t,
            event_order_t&);
PROXY_AS(IIndexedEventDispatcher_removeEventHandler, IIndexedEventDispatcher<void*>, bool, removeEventHandler, void**, size_t);
PROXY_AS(IIndexedEventDispatcher_count, IIndexedEventDispatcher<void*>, size_t, count);
PROXY_AS(IIndexedEventDispatcher_count_index, IIndexedEventDispatcher<void*>, size_t, count, size_t);

// include/network
PROXY_EVENT_HANDLER_BEGIN(NetworkEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPeerConnect, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPeerDisconnect, IPlayer&, PeerDisconnectReason)
PROXY_EVENT_HANDLER_END(NetworkEventHandler, onPeerConnect, onPeerDisconnect)

PROXY_EVENT_HANDLER_BEGIN(NetworkInEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onReceivePacket, IPlayer&, int, NetworkBitStream&)
PROXY_EVENT_HANDLER_EVENT(bool, onReceiveRPC, IPlayer&, int, NetworkBitStream&)
PROXY_EVENT_HANDLER_END(NetworkInEventHandler, onReceivePacket, onReceiveRPC)

PROXY_EVENT_HANDLER_BEGIN(SingleNetworkInEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onReceive, IPlayer&, NetworkBitStream&)
PROXY_EVENT_HANDLER_END(SingleNetworkInEventHandler, onReceive)

PROXY_EVENT_HANDLER_BEGIN(NetworkOutEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onSendPacket, IPlayer*, int, NetworkBitStream&)
PROXY_EVENT_HANDLER_EVENT(bool, onSendRPC, IPlayer*, int, NetworkBitStream&)
PROXY_EVENT_HANDLER_END(NetworkOutEventHandler, onSendPacket, onSendRPC)

PROXY_EVENT_HANDLER_BEGIN(SingleNetworkOutEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onSend, IPlayer*, NetworkBitStream&)
PROXY_EVENT_HANDLER_END(SingleNetworkOutEventHandler, onSend)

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

// include/player
PROXY(IPlayer, void, kick);
PROXY(IPlayer, void, ban, StringView);
PROXY(IPlayer, bool, isBot);
PROXY(IPlayer, const PeerNetworkData&, getNetworkData);
PROXY(IPlayer, unsigned, getPing);
PROXY(IPlayer, bool, sendPacket, Span<uint8_t>, int, bool);
PROXY(IPlayer, bool, sendRPC, int, Span<uint8_t>, int, bool);
PROXY(IPlayer, void, broadcastRPCToStreamed, int, Span<uint8_t>, int, bool);
PROXY(IPlayer, void, broadcastPacketToStreamed, Span<uint8_t>, int, bool);
PROXY(IPlayer, void, broadcastSyncPacket, Span<uint8_t>, int);
PROXY(IPlayer, void, spawn);
PROXY(IPlayer, ClientVersion, getClientVersion);
PROXY(IPlayer, StringView, getClientVersionName);
PROXY(IPlayer, void, setPositionFindZ, Vector3);
PROXY(IPlayer, void, setCameraPosition, Vector3);
PROXY(IPlayer, Vector3, getCameraPosition);
PROXY(IPlayer, void, setCameraLookAt, Vector3, int);
PROXY(IPlayer, Vector3, getCameraLookAt);
PROXY(IPlayer, void, setCameraBehind);
PROXY(IPlayer, void, interpolateCameraPosition, Vector3, Vector3, int, PlayerCameraCutType);
PROXY(IPlayer, void, interpolateCameraLookAt, Vector3, Vector3, int, PlayerCameraCutType);
PROXY(IPlayer, void, attachCameraToObject, IObject&);
PROXY_AS(IPlayer_attachCameraToObject_player, IPlayer, void, attachCameraToObject, IPlayerObject&);
PROXY(IPlayer, EPlayerNameStatus, setName, StringView);
PROXY(IPlayer, StringView, getName);
PROXY(IPlayer, StringView, getSerial);
PROXY(IPlayer, void, giveWeapon, WeaponSlotData);
PROXY(IPlayer, void, removeWeapon, uint8_t);
PROXY(IPlayer, void, setWeaponAmmo, WeaponSlotData);
PROXY(IPlayer, const WeaponSlots&, getWeapons);
PROXY(IPlayer, WeaponSlotData, getWeaponSlot, int);
PROXY(IPlayer, void, resetWeapons);
PROXY(IPlayer, void, setArmedWeapon, uint32_t);
PROXY(IPlayer, uint32_t, getArmedWeapon);
PROXY(IPlayer, uint32_t, getArmedWeaponAmmo);
PROXY(IPlayer, void, setShopName, StringView);
PROXY(IPlayer, StringView, getShopName);
PROXY(IPlayer, void, setDrunkLevel, int);
PROXY(IPlayer, int, getDrunkLevel);
PROXY(IPlayer, void, setColour, Colour);
PROXY(IPlayer, const Colour&, getColour);
PROXY(IPlayer, void, setOtherColour, IPlayer&, Colour);
PROXY(IPlayer, bool, getOtherColour, IPlayer&, Colour&);
PROXY(IPlayer, void, setControllable, bool);
PROXY(IPlayer, bool, getControllable);
PROXY(IPlayer, void, setSpectating, bool);
PROXY(IPlayer, void, setWantedLevel, unsigned);
PROXY(IPlayer, unsigned, getWantedLevel);
PROXY(IPlayer, void, playSound, uint32_t, Vector3);
PROXY(IPlayer, uint32_t, lastPlayedSound);
PROXY(IPlayer, void, playAudio, StringView, bool, Vector3, float);
PROXY(IPlayer, bool, playerCrimeReport, IPlayer&, int);
PROXY(IPlayer, void, stopAudio);
PROXY(IPlayer, StringView, lastPlayedAudio);
PROXY(IPlayer, void, createExplosion, Vector3, int, float);
PROXY(IPlayer, void, sendDeathMessage, IPlayer&, IPlayer*, int);
PROXY(IPlayer, void, sendEmptyDeathMessage);
PROXY(IPlayer, void, removeDefaultObjects, unsigned, Vector3, float);
PROXY(IPlayer, void, forceClassSelection);
PROXY(IPlayer, void, setMoney, int);
PROXY(IPlayer, void, giveMoney, int);
PROXY(IPlayer, void, resetMoney);
PROXY(IPlayer, int, getMoney);
PROXY(IPlayer, void, setMapIcon, int, Vector3, int, Colour, MapIconStyle);
PROXY(IPlayer, void, unsetMapIcon, int);
PROXY(IPlayer, void, useStuntBonuses, bool);
PROXY(IPlayer, void, toggleOtherNameTag, IPlayer&, bool);
PROXY(IPlayer, void, setTime, HoursAbi, MinutesAbi);
PROXY(IPlayer, HoursMinutesPair, getTime);
PROXY(IPlayer, void, useClock, bool);
PROXY(IPlayer, bool, hasClock);
PROXY(IPlayer, void, useWidescreen, bool);
PROXY(IPlayer, bool, hasWidescreen);
PROXY(IPlayer, void, setTransform, GTAQuat);
PROXY(IPlayer, void, setHealth, float);
PROXY(IPlayer, float, getHealth);
PROXY(IPlayer, void, setScore, int);
PROXY(IPlayer, int, getScore);
PROXY(IPlayer, void, setArmour, float);
PROXY(IPlayer, float, getArmour);
PROXY(IPlayer, void, setGravity, float);
PROXY(IPlayer, float, getGravity);
PROXY(IPlayer, void, setWorldTime, HoursAbi);
PROXY(IPlayer, void, applyAnimation, const AnimationData&, PlayerAnimationSyncType);
PROXY(IPlayer, void, clearAnimations, PlayerAnimationSyncType);
PROXY(IPlayer, PlayerAnimationData, getAnimationData);
PROXY(IPlayer, PlayerSurfingData, getSurfingData);
PROXY(IPlayer, void, streamInForPlayer, IPlayer&);
PROXY(IPlayer, bool, isStreamedInForPlayer, const IPlayer&);
PROXY(IPlayer, void, streamOutForPlayer, IPlayer&);
PROXY(IPlayer, const FlatPtrHashSet<IPlayer>&, streamedForPlayers);
PROXY(IPlayer, PlayerState, getState);
PROXY(IPlayer, void, setTeam, int);
PROXY(IPlayer, int, getTeam);
PROXY(IPlayer, void, setSkin, int, bool);
PROXY(IPlayer, int, getSkin);
PROXY(IPlayer, void, setChatBubble, StringView, const Colour&, float, Milliseconds);
PROXY(IPlayer, void, sendClientMessage, const Colour&, StringView);
PROXY(IPlayer, void, sendChatMessage, IPlayer&, StringView);
PROXY(IPlayer, void, sendCommand, StringView);
PROXY(IPlayer, void, sendGameText, StringView, Milliseconds, int);
PROXY(IPlayer, void, hideGameText, int);
PROXY(IPlayer, bool, hasGameText, int);
PROXY(IPlayer, bool, getGameText, int, StringView&, Milliseconds&, Milliseconds&);
PROXY(IPlayer, void, setWeather, int);
PROXY(IPlayer, int, getWeather);
PROXY(IPlayer, void, setWorldBounds, Vector4);
PROXY(IPlayer, Vector4, getWorldBounds);
PROXY(IPlayer, void, setFightingStyle, PlayerFightingStyle);
PROXY(IPlayer, PlayerFightingStyle, getFightingStyle);
PROXY(IPlayer, void, setSkillLevel, PlayerWeaponSkill, int);
PROXY(IPlayer, void, setAction, PlayerSpecialAction);
PROXY(IPlayer, PlayerSpecialAction, getAction);
PROXY(IPlayer, void, setVelocity, Vector3);
PROXY(IPlayer, Vector3, getVelocity);
PROXY(IPlayer, void, setInterior, unsigned);
PROXY(IPlayer, unsigned, getInterior);
PROXY(IPlayer, const PlayerKeyData&, getKeyData);
PROXY(IPlayer, const SkillsArray&, getSkillLevels);
PROXY(IPlayer, const PlayerAimData&, getAimData);
PROXY(IPlayer, const PlayerBulletData&, getBulletData);
PROXY(IPlayer, void, useCameraTargeting, bool);
PROXY(IPlayer, bool, hasCameraTargeting);
PROXY(IPlayer, void, removeFromVehicle, bool);
PROXY(IPlayer, IPlayer*, getCameraTargetPlayer);
PROXY(IPlayer, IVehicle*, getCameraTargetVehicle);
PROXY(IPlayer, IObject*, getCameraTargetObject);
PROXY(IPlayer, IActor*, getCameraTargetActor);
PROXY(IPlayer, IPlayer*, getTargetPlayer);
PROXY(IPlayer, IActor*, getTargetActor);
PROXY(IPlayer, void, setRemoteVehicleCollisions, bool);
PROXY(IPlayer, void, spectatePlayer, IPlayer&, PlayerSpectateMode);
PROXY(IPlayer, void, spectateVehicle, IVehicle&, PlayerSpectateMode);
PROXY(IPlayer, const PlayerSpectateData&, getSpectateData);
PROXY(IPlayer, void, sendClientCheck, int, int, int, int);
PROXY(IPlayer, void, toggleGhostMode, bool);
PROXY(IPlayer, bool, isGhostModeEnabled);
PROXY(IPlayer, int, getDefaultObjectsRemoved);
PROXY(IPlayer, bool, getKickStatus);
PROXY(IPlayer, void, clearTasks, PlayerAnimationSyncType);
PROXY(IPlayer, void, allowWeapons, bool);
PROXY(IPlayer, bool, areWeaponsAllowed);
PROXY(IPlayer, void, allowTeleport, bool);
PROXY(IPlayer, bool, isTeleportAllowed);
PROXY(IPlayer, bool, isUsingOfficialClient);
PROXY(IPlayer, bool, isLeavingSpectatorMode);
PROXY_CAST(IPlayer, IEntity);

PROXY(IPlayerPool, const FlatPtrHashSet<IPlayer>&, entries);
PROXY(IPlayerPool, const FlatPtrHashSet<IPlayer>&, players);
PROXY(IPlayerPool, const FlatPtrHashSet<IPlayer>&, bots);
PROXY(IPlayerPool, bool, isNameTaken, StringView, const IPlayer*);
PROXY(IPlayerPool, void, sendClientMessageToAll, const Colour&, StringView);
PROXY(IPlayerPool, void, sendChatMessageToAll, IPlayer&, StringView);
PROXY(IPlayerPool, void, sendGameTextToAll, StringView, Milliseconds, int);
PROXY(IPlayerPool, void, hideGameTextForAll, int);
PROXY(IPlayerPool, void, sendDeathMessageToAll, IPlayer*, IPlayer&, int);
PROXY(IPlayerPool, void, sendEmptyDeathMessageToAll);
PROXY(IPlayerPool, void, createExplosionForAll, Vector3, int, float);
PROXY(IPlayerPool, NewConnectionPlayerPair, requestPlayer, const PeerNetworkData&, const PeerRequestParams&);
PROXY(IPlayerPool, void, broadcastPacket, Span<uint8_t>, int, const IPlayer*, bool);
PROXY(IPlayerPool, void, broadcastRPC, int, Span<uint8_t>, int, const IPlayer*, bool);
PROXY(IPlayerPool, bool, isNameValid, StringView);
PROXY(IPlayerPool, void, allowNickNameCharacter, char, bool);
PROXY(IPlayerPool, bool, isNickNameCharacterAllowed, char);
PROXY(IPlayerPool, Colour, getDefaultColour, int);
PROXY_CAST_NAMED(IPlayerPool, IPlayerPool, IReadOnlyPool<IPlayer>, IReadOnlyPool);

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerSpawnEventHandler, getPlayerSpawnDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerSpawnEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerRequestSpawn, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerSpawn, IPlayer&)
PROXY_EVENT_HANDLER_END(PlayerSpawnEventHandler, onPlayerRequestSpawn, onPlayerSpawn)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerConnectEventHandler, getPlayerConnectDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerConnectEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onIncomingConnection, IPlayer&, StringView, unsigned short)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerConnect, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerDisconnect, IPlayer&, PeerDisconnectReason)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClientInit, IPlayer&)
PROXY_EVENT_HANDLER_END(PlayerConnectEventHandler, onIncomingConnection, onPlayerConnect, onPlayerDisconnect,
                        onPlayerClientInit)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerStreamEventHandler, getPlayerStreamDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerStreamEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerStreamIn, IPlayer&, IPlayer&)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerStreamOut, IPlayer&, IPlayer&)
PROXY_EVENT_HANDLER_END(PlayerStreamEventHandler, onPlayerStreamIn, onPlayerStreamOut)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerTextEventHandler, getPlayerTextDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerTextEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerText, IPlayer&, StringView)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerCommandText, IPlayer&, StringView)
PROXY_EVENT_HANDLER_END(PlayerTextEventHandler, onPlayerText, onPlayerCommandText)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerShotEventHandler, getPlayerShotDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerShotEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerShotMissed, IPlayer&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerShotPlayer, IPlayer&, IPlayer&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerShotVehicle, IPlayer&, IVehicle&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerShotObject, IPlayer&, IObject&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerShotPlayerObject, IPlayer&, IPlayerObject&, const PlayerBulletData&)
PROXY_EVENT_HANDLER_END(PlayerShotEventHandler, onPlayerShotMissed, onPlayerShotPlayer, onPlayerShotVehicle,
                        onPlayerShotObject, onPlayerShotPlayerObject)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerChangeEventHandler, getPlayerChangeDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerChangeEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerScoreChange, IPlayer&, int)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerNameChange, IPlayer&, StringView)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerInteriorChange, IPlayer&, unsigned, unsigned)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerStateChange, IPlayer&, PlayerState, PlayerState)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerKeyStateChange, IPlayer&, uint32_t, uint32_t)
PROXY_EVENT_HANDLER_END(PlayerChangeEventHandler, onPlayerScoreChange, onPlayerNameChange, onPlayerInteriorChange,
                        onPlayerStateChange, onPlayerKeyStateChange)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerDamageEventHandler, getPlayerDamageDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerDamageEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerDeath, IPlayer&, IPlayer*, int)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerTakeDamage, IPlayer&, IPlayer*, float, unsigned, BodyPart)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerGiveDamage, IPlayer&, IPlayer&, float, unsigned, BodyPart)
PROXY_EVENT_HANDLER_END(PlayerDamageEventHandler, onPlayerDeath, onPlayerTakeDamage, onPlayerGiveDamage)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerClickEventHandler, getPlayerClickDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerClickEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClickMap, IPlayer&, Vector3)
PROXY_EVENT_HANDLER_EVENT(void, onPlayerClickPlayer, IPlayer&, IPlayer&, PlayerClickSource)
PROXY_EVENT_HANDLER_END(PlayerClickEventHandler, onPlayerClickMap, onPlayerClickPlayer)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerCheckEventHandler, getPlayerCheckDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerCheckEventHandler)
PROXY_EVENT_HANDLER_EVENT(void, onClientCheckResponse, IPlayer&, int, int, int)
PROXY_EVENT_HANDLER_END(PlayerCheckEventHandler, onClientCheckResponse)

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerUpdateEventHandler, getPlayerUpdateDispatcher);
PROXY_EVENT_HANDLER_BEGIN(PlayerUpdateEventHandler)
PROXY_EVENT_HANDLER_EVENT(bool, onPlayerUpdate, IPlayer&, TimePoint)
PROXY_EVENT_HANDLER_END(PlayerUpdateEventHandler, onPlayerUpdate)

PROXY_EVENT_DISPATCHER(IPlayerPool, PoolEventHandler<IPlayer>, getPoolEventDispatcher);

// include/pool
PROXY_CAST_NAMED(IPoolComponent<void*>, IPoolComponent, IPool<void*>, IPool);
PROXY_AS(IReadOnlyPool_get, IReadOnlyPool<void*>, void*, get, int);
PROXY_AS(IReadOnlyPool_bounds, IReadOnlyPool<void*>, SizePair, bounds);

PROXY_AS(IPool_release, IPool<void*>, void, release, int);
PROXY_AS(IPool_lock, IPool<void*>, void, lock, int);
PROXY_AS(IPool_unlock, IPool<void*>, bool, unlock, int);
PROXY_AS(IPool_getPoolEventDispatcher, IPool<void*>, IEventDispatcher<PoolEventHandler<void*>>&, getPoolEventDispatcher);
PROXY_AS(IPool_count, IPool<void*>, size_t, count);

#ifdef __clang__
#pragma clang diagnostic pop
#endif

#ifdef _MSC_VER
#pragma warning(pop)
#endif

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/event-handlers.inl"
#include "../abi-tests/network-data.inl"
#include "../abi-tests/returns.inl"
#endif
