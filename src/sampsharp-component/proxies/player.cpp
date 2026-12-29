#include <sdk.hpp>

#include "../proxy-api.hpp"
#include "proxy-types.hpp"

using SkillsArray = StaticArray<uint16_t, NUM_SKILL_LEVELS>;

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
PROXY_OVERLOAD(IPlayer, void, attachCameraToObject, _player, IPlayerObject&);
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
PROXY_EVENT_HANDLER(PlayerSpawnEventHandler)
{
    PROXY_EVENT(bool, onPlayerRequestSpawn, IPlayer&)
    PROXY_EVENT(void, onPlayerSpawn, IPlayer&)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerConnectEventHandler, getPlayerConnectDispatcher);
PROXY_EVENT_HANDLER(PlayerConnectEventHandler)
{
    PROXY_EVENT(void, onIncomingConnection, IPlayer&, StringView, unsigned short)
    PROXY_EVENT(void, onPlayerConnect, IPlayer&)
    PROXY_EVENT(void, onPlayerDisconnect, IPlayer&, PeerDisconnectReason)
    PROXY_EVENT(void, onPlayerClientInit, IPlayer&)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerStreamEventHandler, getPlayerStreamDispatcher);
PROXY_EVENT_HANDLER(PlayerStreamEventHandler)
{
    PROXY_EVENT(void, onPlayerStreamIn, IPlayer&, IPlayer&)
    PROXY_EVENT(void, onPlayerStreamOut, IPlayer&, IPlayer&)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerTextEventHandler, getPlayerTextDispatcher);
PROXY_EVENT_HANDLER(PlayerTextEventHandler)
{
    PROXY_EVENT(bool, onPlayerText, IPlayer&, StringView)
    PROXY_EVENT(bool, onPlayerCommandText, IPlayer&, StringView)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerShotEventHandler, getPlayerShotDispatcher);
PROXY_EVENT_HANDLER(PlayerShotEventHandler)
{
    PROXY_EVENT(bool, onPlayerShotMissed, IPlayer&, const PlayerBulletData&)
    PROXY_EVENT(bool, onPlayerShotPlayer, IPlayer&, IPlayer&, const PlayerBulletData&)
    PROXY_EVENT(bool, onPlayerShotVehicle, IPlayer&, IVehicle&, const PlayerBulletData&)
    PROXY_EVENT(bool, onPlayerShotObject, IPlayer&, IObject&, const PlayerBulletData&)
    PROXY_EVENT(bool, onPlayerShotPlayerObject, IPlayer&, IPlayerObject&, const PlayerBulletData&)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerChangeEventHandler, getPlayerChangeDispatcher);
PROXY_EVENT_HANDLER(PlayerChangeEventHandler)
{
    PROXY_EVENT(void, onPlayerScoreChange, IPlayer&, int)
    PROXY_EVENT(void, onPlayerNameChange, IPlayer&, StringView)
    PROXY_EVENT(void, onPlayerInteriorChange, IPlayer&, unsigned, unsigned)
    PROXY_EVENT(void, onPlayerStateChange, IPlayer&, PlayerState, PlayerState)
    PROXY_EVENT(void, onPlayerKeyStateChange, IPlayer&, uint32_t, uint32_t)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerDamageEventHandler, getPlayerDamageDispatcher);
PROXY_EVENT_HANDLER(PlayerDamageEventHandler)
{
    PROXY_EVENT(void, onPlayerDeath, IPlayer&, IPlayer*, int)
    PROXY_EVENT(void, onPlayerTakeDamage, IPlayer&, IPlayer*, float, unsigned, BodyPart)
    PROXY_EVENT(void, onPlayerGiveDamage, IPlayer&, IPlayer&, float, unsigned, BodyPart)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerClickEventHandler, getPlayerClickDispatcher);
PROXY_EVENT_HANDLER(PlayerClickEventHandler)
{
    PROXY_EVENT(void, onPlayerClickMap, IPlayer&, Vector3)
    PROXY_EVENT(void, onPlayerClickPlayer, IPlayer&, IPlayer&, PlayerClickSource)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerCheckEventHandler, getPlayerCheckDispatcher);
PROXY_EVENT_HANDLER(PlayerCheckEventHandler)
{
    PROXY_EVENT(void, onClientCheckResponse, IPlayer&, int, int, int)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PlayerUpdateEventHandler, getPlayerUpdateDispatcher);
PROXY_EVENT_HANDLER(PlayerUpdateEventHandler)
{
    PROXY_EVENT(bool, onPlayerUpdate, IPlayer&, TimePoint)
};

PROXY_EVENT_DISPATCHER(IPlayerPool, PoolEventHandler<IPlayer>, getPoolEventDispatcher);

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/player.inl"
#endif
