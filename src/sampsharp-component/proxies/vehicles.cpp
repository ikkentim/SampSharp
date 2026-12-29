#include <sdk.hpp>
#include <Server/Components/Vehicles/vehicle_components.hpp>
#include <Server/Components/Vehicles/vehicle_models.hpp>
#include <Server/Components/Vehicles/vehicle_colours.hpp>
#include <Server/Components/Vehicles/vehicle_seats.hpp>
#include <Server/Components/Vehicles/vehicles.hpp>

#include "../proxy-api.hpp"
#include "proxy-types.hpp"

using CarriagesArray = StaticArray<IVehicle*, MAX_VEHICLE_CARRIAGES>;
using VehicleModelArray = StaticArray<uint8_t, MAX_VEHICLE_MODELS>;

extern "C" SDK_EXPORT bool __CDECL vehicles_isValidComponentForVehicleModel(int vehicleModel, int componentId)
{
    return Impl::isValidComponentForVehicleModel(vehicleModel, componentId);
}
extern "C" SDK_EXPORT int __CDECL vehicles_getVehicleComponentSlot(int component)
{
    return Impl::getVehicleComponentSlot(component);
}
extern "C" SDK_EXPORT bool vehicles_getVehicleModelInfo(int model, VehicleModelInfoType type, Vector3& out)
{
    return Impl::getVehicleModelInfo(model, type, out);
}
extern "C" SDK_EXPORT void vehicles_getRandomVehicleColour(int modelid, int& colour1, int& colour2, int& colour3,
                                                           int& colour4)
{
    return Impl::getRandomVehicleColour(modelid, colour1, colour2, colour3, colour4);
}
extern "C" SDK_EXPORT ::sampsharp::ColourResult vehicles_carColourIndexToColour(int index, uint32_t alpha = 0xFF)
{
    // The SDK returns 0xRRGGBBAA as an integer, of which the bytes in memory are in the reverse order of Colour. It
    // also ignores its alpha argument.
    if (index < 0 || index > 255)
    {
        return ::sampsharp::ColourResult{0, 0, 0, 0};
    }

    const uint32_t rgba = Impl::carColourIndexToColour(index);

    return ::sampsharp::ColourResult{static_cast<uint8_t>(rgba >> 24), static_cast<uint8_t>(rgba >> 16),
                                     static_cast<uint8_t>(rgba >> 8), static_cast<uint8_t>(alpha)};
}

extern "C" SDK_EXPORT uint8_t vehicles_getVehiclePassengerSeats(int model)
{
    return Impl::getVehiclePassengerSeats(model);
}
ABI_SIGNATURE(vehicles_isValidComponentForVehicleModel)
ABI_SIGNATURE(vehicles_getVehicleComponentSlot)
ABI_SIGNATURE(vehicles_getVehicleModelInfo)
ABI_SIGNATURE(vehicles_getRandomVehicleColour)
ABI_SIGNATURE(vehicles_carColourIndexToColour)
ABI_SIGNATURE(vehicles_getVehiclePassengerSeats)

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
PROXY_EVENT_HANDLER(VehicleEventHandler)
{
    PROXY_EVENT(void, onVehicleStreamIn, IVehicle&, IPlayer&)
    PROXY_EVENT(void, onVehicleStreamOut, IVehicle&, IPlayer&)
    PROXY_EVENT(void, onVehicleDeath, IVehicle&, IPlayer&)
    PROXY_EVENT(void, onPlayerEnterVehicle, IPlayer&, IVehicle&, bool)
    PROXY_EVENT(void, onPlayerExitVehicle, IPlayer&, IVehicle&)
    PROXY_EVENT(void, onVehicleDamageStatusUpdate, IVehicle&, IPlayer&)
    PROXY_EVENT(bool, onVehiclePaintJob, IPlayer&, IVehicle&, int)
    PROXY_EVENT(bool, onVehicleMod, IPlayer&, IVehicle&, int)
    PROXY_EVENT(bool, onVehicleRespray, IPlayer&, IVehicle&, int, int)
    PROXY_EVENT(void, onEnterExitModShop, IPlayer&, bool, int)
    PROXY_EVENT(void, onVehicleSpawn, IVehicle&)
    PROXY_EVENT(bool, onUnoccupiedVehicleUpdate, IVehicle&, IPlayer&, UnoccupiedVehicleUpdate const)
    PROXY_EVENT(bool, onTrailerUpdate, IPlayer&, IVehicle&)
    PROXY_EVENT(bool, onVehicleSirenStateChange, IPlayer&, IVehicle&, uint8_t)
};

PROXY(IPlayerVehicleData, IVehicle*, getVehicle);
PROXY(IPlayerVehicleData, void, resetVehicle);
PROXY(IPlayerVehicleData, int, getSeat);
PROXY(IPlayerVehicleData, bool, isInModShop);
PROXY(IPlayerVehicleData, bool, isInDriveByMode);
PROXY(IPlayerVehicleData, bool, isCuffed);

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/vehicles.inl"
#endif
