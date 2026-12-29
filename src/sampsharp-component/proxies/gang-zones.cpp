#include <sdk.hpp>
#include <Server/Components/GangZones/gangzones.hpp>

#include "../proxy-api.hpp"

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
PROXY_EVENT_HANDLER(GangZoneEventHandler)
{
    PROXY_EVENT(void, onPlayerEnterGangZone, IPlayer&, IGangZone&)
    PROXY_EVENT(void, onPlayerLeaveGangZone, IPlayer&, IGangZone&)
    PROXY_EVENT(void, onPlayerClickGangZone, IPlayer&, IGangZone&)
};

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

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/gang-zones.inl"
#endif
