// Test-only exports which return a known value of every type the proxies return through proxy_return. The signature
// tests only compare sizes; test/SampSharp.OpenMp.Core.AbiTests/ReturnValueAbiTests.cs calls these to verify that both
// sides agree on the calling convention.

#ifdef SAMPSHARP_ABI_TESTS

#include <sdk.hpp>
#include <Server/Components/Vehicles/vehicles.hpp>

#include "../proxies/proxy-types.hpp"
#include "../proxy-api.hpp"

#define ABI_RETURN(name, type, ...)                                                                                    \
    SAMPSHARP_CHECK_RETURN(type);                                                                                      \
    extern "C" SDK_EXPORT ::sampsharp::proxy_return_t<type> __CDECL AbiReturn_##name()                                 \
    {                                                                                                                  \
        return ::sampsharp::proxy_invoke<type>([]() -> type { __VA_ARGS__ });                                          \
    }

ABI_RETURN(Colour, Colour, return Colour(1, 2, 3, 4);)
ABI_RETURN(Vector2, Vector2, return Vector2(1.5f, -2.5f);)
ABI_RETURN(IntPair, IntPair, return IntPair(-1, 0x12345678);)
ABI_RETURN(Seconds, Seconds, return Seconds(0x123456789LL);)
ABI_RETURN(WeaponSlot, WeaponSlotData, return WeaponSlotData(24, 0x12345678);)
ABI_RETURN(HoursMinutes, HoursMinutesPair, return HoursMinutesPair(HoursAbi(13), MinutesAbi(37));)
ABI_RETURN(SizePair, SizePair, return SizePair(3, 2000);)
ABI_RETURN(NewConnection, NewConnectionPlayerPair,
           return NewConnectionPlayerPair(NewConnectionResult_BadName, reinterpret_cast<IPlayer*>(0x11223340));)
ABI_RETURN(BoolString, BoolStringPair, return BoolStringPair(true, "abi");)
ABI_RETURN(VehicleParams, VehicleParams, VehicleParams params; params.engine = 1; params.windowBackRight = 0;
           return params;)
ABI_RETURN(VehicleSpawnData, VehicleSpawnData,
           return VehicleSpawnData{Seconds(30), 411, Vector3(1.0f, 2.0f, 3.0f), 90.0f, 4, 5, true, 6};)

#undef ABI_RETURN

#endif
