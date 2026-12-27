#include <sdk.hpp>
#include <Server/Components/Vehicles/vehicle_components.hpp>
#include <Server/Components/Vehicles/vehicle_models.hpp>
#include <Server/Components/Vehicles/vehicle_colours.hpp>
#include <Server/Components/Vehicles/vehicle_seats.hpp>
#include "../proxy-api.hpp"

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
// Colour has constructors, so MSVC would not return it in a register, which C# expects.
struct ColourValue
{
    uint8_t r, g, b, a;
};

extern "C" SDK_EXPORT ColourValue vehicles_carColourIndexToColour(int index, uint32_t alpha = 0xFF)
{
    // The SDK returns 0xRRGGBBAA as an integer, of which the bytes in memory are in the reverse order of Colour. It also
    // ignores its alpha argument.
    if (index < 0 || index > 255)
    {
        return ColourValue { 0, 0, 0, 0 };
    }

    const uint32_t rgba = Impl::carColourIndexToColour(index);

    return ColourValue { static_cast<uint8_t>(rgba >> 24), static_cast<uint8_t>(rgba >> 16), static_cast<uint8_t>(rgba >> 8),
                         static_cast<uint8_t>(alpha) };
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
