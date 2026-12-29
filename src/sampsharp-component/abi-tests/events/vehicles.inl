// Included at the end of proxies/vehicles.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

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
