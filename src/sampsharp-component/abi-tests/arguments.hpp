// Creates the argument values with which the ABI tests invoke callbacks. A value follows from the type and the position
// of the parameter. The same rules are written out in test/SampSharp.OpenMp.Core.AbiTests/ExpectedValues.cs; they are
// deliberately not passed in by C#, as a declaration mistake could then cancel itself out.
#pragma once

#ifdef SAMPSHARP_ABI_TESTS

#include <array>
#include <cstdint>
#include <string>
#include <type_traits>
#include <utility>

#include <sdk.hpp>
#include <Server/Components/Console/console.hpp>
#include <Server/Components/Objects/objects.hpp>
#include <Server/Components/Vehicles/vehicles.hpp>

namespace abi
{
    // High bits are set, so truncation and sign extension mistakes change the value.
    constexpr uint32_t integer_seed = 0xF1E2D3C4u;

    inline uintptr_t address(size_t index)
    {
        return 0x11223340u + index * 0x100u;
    }

    inline Vector3 vector(size_t index)
    {
        const float base = static_cast<float>(index * 10);
        return Vector3(base + 1.25f, base + 2.5f, base + 3.75f);
    }

    inline StringView text(size_t index)
    {
        static std::array<std::string, 16> values;
        values[index] = "abi-\xC3\xA9-" + std::to_string(index);
        return StringView(values[index]);
    }

    template <typename T>
    T make(size_t index, bool flag)
    {
        using V = std::remove_cv_t<std::remove_reference_t<T>>;

        if constexpr (std::is_same_v<V, FlatHashSet<StringView>>)
        {
            static FlatHashSet<StringView> set { "abi-command" };
            return set;
        }
        else if constexpr (std::is_same_v<V, ConsoleCommandSenderData>)
        {
            static ConsoleCommandSenderData data;
            data.sender = ConsoleCommandSender::Player;
            data.player = reinterpret_cast<IPlayer*>(address(index));
            return data;
        }
        else if constexpr (std::is_same_v<V, PlayerBulletData>)
        {
            static PlayerBulletData data;
            data.origin = vector(1);
            data.hitPos = vector(2);
            data.offset = vector(3);
            data.weapon = 0xC1;
            data.hitType = static_cast<PlayerBulletHitType>(2);
            data.hitID = 0xD3C2;
            return data;
        }
        else if constexpr (std::is_same_v<V, ObjectAttachmentSlotData>)
        {
            static ObjectAttachmentSlotData data;
            data.model = static_cast<int>(integer_seed);
            data.bone = static_cast<int>(integer_seed - 1);
            data.offset = vector(1);
            data.rotation = vector(2);
            data.scale = vector(3);
            data.colour1 = Colour(1, 2, 3, 4);
            data.colour2 = Colour(5, 6, 7, 8);
            return data;
        }
        else if constexpr (std::is_same_v<V, UnoccupiedVehicleUpdate>)
        {
            return UnoccupiedVehicleUpdate { 0xC1, vector(1), vector(2) };
        }
        else if constexpr (std::is_reference_v<T>)
        {
            // Handlers only receive the address of an entity, so it does not need to point to an object.
            return *reinterpret_cast<V*>(address(index));
        }
        else if constexpr (std::is_pointer_v<V>)
        {
            return reinterpret_cast<V>(address(index));
        }
        else if constexpr (std::is_same_v<V, bool>)
        {
            return flag;
        }
        else if constexpr (std::is_enum_v<V>)
        {
            return static_cast<V>(index + 2);
        }
        else if constexpr (std::is_integral_v<V>)
        {
            return static_cast<V>(integer_seed - static_cast<uint32_t>(index));
        }
        else if constexpr (std::is_floating_point_v<V>)
        {
            return static_cast<V>(index) + 0.5f;
        }
        else if constexpr (std::is_same_v<V, StringView>)
        {
            return text(index);
        }
        else if constexpr (std::is_same_v<V, Vector3>)
        {
            return vector(index);
        }
        else if constexpr (std::is_same_v<V, Microseconds>)
        {
            return Microseconds(0x0102030405060700LL + index);
        }
        else if constexpr (std::is_same_v<V, TimePoint>)
        {
            return TimePoint(TimePoint::duration(0x0102030405060700LL + index));
        }
        else
        {
            static_assert(sizeof(V) == 0, "No argument value for this type");
        }
    }

    // Returns the answer of the handler, or 0 for callbacks without a return value.
    template <typename C, typename R, typename... A, size_t... I>
    int invoke(C* target, R (C::*method)(A...), bool flag, std::index_sequence<I...>)
    {
        if constexpr (std::is_void_v<R>)
        {
            (target->*method)(make<A>(I, flag)...);
            return 0;
        }
        else
        {
            return (target->*method)(make<A>(I, flag)...) ? 1 : 0;
        }
    }

    template <typename C, typename R, typename... A>
    int invoke(C* target, R (C::*method)(A...), bool flag)
    {
        return invoke(target, method, flag, std::index_sequence_for<A...> {});
    }
} // namespace abi

// Exports a function which invokes one callback of an event handler proxy.
#define ABI_EVENT(handler, method)                                                                                     \
    extern "C" SDK_EXPORT int __CDECL AbiTest_##handler##_##method(handler##Impl* target, int flag)                    \
    {                                                                                                                  \
        return abi::invoke(target, &handler##Impl::method, flag != 0);                                                 \
    }

#endif
