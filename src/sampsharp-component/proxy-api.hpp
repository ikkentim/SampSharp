#pragma once

#include <type_traits>
#include <exception>
#include <cstdio>
#include <cstring>
#include <memory>
#include <vector>
#include <types.hpp>
#include <values.hpp>
#include <player.hpp>
#include <Server/Components/GangZones/gangzones.hpp>
#include <Server/Components/Vehicles/vehicles.hpp>

#include "platform.hpp"

#ifdef SAMPSHARP_ABI_TESTS
#include "abi-tests/signature.hpp"
#include "abi-tests/events.hpp"
#else
#define ABI_SIGNATURE(name)
#define ABI_EVENT_BASE
#define ABI_EVENT(name)
#define ABI_EVENT_HANDLER(handler_type)
#endif

//
// Proxy signatures.
//
// The exports are in proxies/, one file per component of the SDK. Databases, Pawn, Timers, Unicode and Variables are
// not proxied.
//
// The types listed in a PROXY() macro are the ABI contract with the C# declaration, not a copy of the open.mp SDK
// signature. The proxy translates between the two; the compiler handles the call into the SDK.
//
// Do not copy signatures from the SDK headers verbatim. For example, when C# passes a struct by value, take it by value
// here as well, even if the SDK takes a `const T&`. Such a mismatch may appear to work on Windows x64, but fails on
// Linux x64. Neither the compiler nor the linker can detect it.
//

//
// Null-subject guard. Used by PROXY() macros to avoid dereferencing a null
// pointer when gamemode code calls a method on a destroyed/disconnected
// open.mp entity (IPlayer, IVehicle, etc.). Every proxy export goes through
// this helper when `subject == nullptr`.
//
// * void return -> return;
// * reference return -> terminate (cannot manufacture a reference).
// * anything default-constructible -> return T{} (e.g. 0, nullptr, {}).
//
// NOTE: This catches only literal null handles. Stale/freed pointers that
// the managed side cached before a disconnect are still UB; tracking live
// handles in a registry is a separate follow-up.
//
namespace sampsharp
{
    //
    // Return types. An export has C linkage, so it returns what C can: a pointer instead of a reference, and a plain
    // struct instead of a class. The specialization of proxy_return converts to it. It matters for the calls too: MSVC
    // returns a small class with constructors, such as StringView, Colour or Pair, through a hidden pointer, while C#
    // expects it in a register.
    //

    template <typename T>
    struct proxy_return
    {
        using type = T;
    };

    template <typename T>
    using proxy_return_t = typename proxy_return<T>::type;

    // A reference is passed as a pointer anyway.
    template <typename T>
    struct proxy_return<T&>
    {
        using type = T*;
        static type from(T& value) { return std::addressof(value); }
    };

    // For a class of which the plain struct has the same bytes. The fields of the struct must be of the same kind
    // (integer or floating point) as those of the class, as that decides which registers return it on Linux.
    template <typename T, typename Plain>
    struct proxy_return_bytes
    {
        using type = Plain;

        static type from(const T& value)
        {
            static_assert(sizeof(Plain) == sizeof(T) && alignof(Plain) == alignof(T), "The layout differs");

            type result;
            std::memcpy(&result, static_cast<const void*>(&value), sizeof(result));
            return result;
        }
    };

    struct QuatResult
    {
        float values[4];
    };

    template <>
    struct proxy_return<GTAQuat> : proxy_return_bytes<GTAQuat, QuatResult>
    {
    };

    struct GangZonePosResult
    {
        float values[4];
    };

    template <>
    struct proxy_return<GangZonePos> : proxy_return_bytes<GangZonePos, GangZonePosResult>
    {
    };

    struct VehicleParamsResult
    {
        int8_t values[sizeof(VehicleParams)];
    };

    template <>
    struct proxy_return<VehicleParams> : proxy_return_bytes<VehicleParams, VehicleParamsResult>
    {
    };

    struct SemanticVersionResult
    {
        uint8_t numbers[3];
        uint16_t prerel;
    };

    template <>
    struct proxy_return<SemanticVersion> : proxy_return_bytes<SemanticVersion, SemanticVersionResult>
    {
    };

    struct StringViewResult
    {
        const char* data;
        size_t length;
    };

    template <>
    struct proxy_return<StringView>
    {
        using type = StringViewResult;
        static type from(StringView value) { return {value.data(), value.length()}; }
    };

    struct ColourResult
    {
        uint8_t r, g, b, a;
    };

    template <>
    struct proxy_return<Colour>
    {
        using type = ColourResult;
        static type from(Colour value) { return {value.r, value.g, value.b, value.a}; }
    };

    struct Vector2Result
    {
        float x, y;
    };

    template <>
    struct proxy_return<Vector2>
    {
        using type = Vector2Result;
        static type from(Vector2 value) { return {value.x, value.y}; }
    };

    struct WeaponSlotResult
    {
        uint8_t id;
        uint32_t ammo;
    };

    template <>
    struct proxy_return<WeaponSlotData>
    {
        using type = WeaponSlotResult;
        static type from(const WeaponSlotData& value) { return {value.id, value.ammo}; }
    };

    template <typename Rep>
    struct DurationResult
    {
        Rep count;
    };

    template <typename Rep, typename Period>
    struct proxy_return<std::chrono::duration<Rep, Period>>
    {
        using type = DurationResult<Rep>;
        static type from(std::chrono::duration<Rep, Period> value) { return {value.count()}; }
    };

    template <typename First, typename Second>
    struct PairResult
    {
        First first;
        Second second;
    };

    // Converts a value to the type in which it is returned.
    template <typename T>
    inline proxy_return_t<T> to_return(T value)
    {
        if constexpr (std::is_same_v<T, proxy_return_t<T>>)
        {
            return value;
        }
        else
        {
            return proxy_return<T>::from(value);
        }
    }

    template <typename First, typename Second>
    struct proxy_return<Pair<First, Second>>
    {
        using type = PairResult<proxy_return_t<First>, proxy_return_t<Second>>;
        static type from(const Pair<First, Second>& value)
        {
            return {to_return<First>(value.first), to_return<Second>(value.second)};
        }
    };

    // True for a type which every compiler returns the way C does.
    template <typename T>
    constexpr bool is_c_return()
    {
        if constexpr (std::is_class_v<T>)
        {
            constexpr bool fits_register = sizeof(T) == 1 || sizeof(T) == 2 || sizeof(T) == 4 || sizeof(T) == 8;
            return !fits_register || (std::is_aggregate_v<T> && std::is_trivially_copyable_v<T>);
        }
        else
        {
            return true;
        }
    }

    template <typename T>
    [[noreturn]] inline T proxy_default_unsupported(const char* name)
    {
        std::fprintf(stderr,
                     "sampsharp: PROXY call with null subject returning an unsupported type for '%s'. Aborting.\n",
                     name);
        std::terminate();
    }

    // The value a proxy returns when its subject is null.
    template <typename T>
    inline proxy_return_t<T> proxy_default(const char* name)
    {
        if constexpr (std::is_void_v<T>)
        {
            (void)name;
            return;
        }
        else if constexpr (std::is_reference_v<T>)
        {
            proxy_default_unsupported<proxy_return_t<T>>(name);
        }
        else if constexpr (std::is_default_constructible_v<T>)
        {
            (void)name;
            return to_return<T>(T{});
        }
        else
        {
            proxy_default_unsupported<proxy_return_t<T>>(name);
        }
    }

    // Calls the SDK and converts the result.
    template <typename T, typename F>
    inline proxy_return_t<T> proxy_invoke(F&& call)
    {
        if constexpr (std::is_same_v<T, proxy_return_t<T>>)
        {
            return call();
        }
        else
        {
            return proxy_return<T>::from(call());
        }
    }

    //
    // Event handlers. PROXY_EVENT registers a slot for its callback while the handler is constructed, so the slots are
    // in the order of the events. C# passes the callbacks in the same order.
    //

    struct event_handler_base ABI_EVENT_BASE
    {
        std::vector<void**> slots;

        bool add_slot(void*& slot)
        {
            slots.push_back(&slot);
            return true;
        }
    };

    // Creates a handler with the given callbacks. Returns nullptr if their number does not match that of the events.
    // The array is only read during this call.
    template <typename T>
    T* create_handler(void** callbacks, int count, const char* name)
    {
        T* handler = new T();
        const int expected = static_cast<int>(handler->slots.size());

        if (count != expected)
        {
            std::fprintf(stderr, "sampsharp: %s expects %d callbacks, but got %d.\n", name, expected, count);
            delete handler;
            return nullptr;
        }

        for (int i = 0; i < count; i++)
        {
            *handler->slots[i] = callbacks[i];
        }

        return handler;
    }

    template <typename T>
    void delete_handler(T* handler)
    {
        delete handler;
    }
} // namespace sampsharp

//
// internal macros
//

// __VA_OPT__ ends the recursion of the macros below; a macro cannot call itself, so the next step is named without
// arguments and SAMPSHARP_EXPAND rescans the result, up to 256 times.
#define SAMPSHARP_PARENS ()
#define SAMPSHARP_EXPAND(...) SAMPSHARP_EXPAND3(SAMPSHARP_EXPAND3(SAMPSHARP_EXPAND3(SAMPSHARP_EXPAND3(__VA_ARGS__))))
#define SAMPSHARP_EXPAND3(...) SAMPSHARP_EXPAND2(SAMPSHARP_EXPAND2(SAMPSHARP_EXPAND2(SAMPSHARP_EXPAND2(__VA_ARGS__))))
#define SAMPSHARP_EXPAND2(...) SAMPSHARP_EXPAND1(SAMPSHARP_EXPAND1(SAMPSHARP_EXPAND1(SAMPSHARP_EXPAND1(__VA_ARGS__))))
#define SAMPSHARP_EXPAND1(...) __VA_ARGS__

// Parameters for a list of types. The names grow by one character per parameter, which keeps them unique:
// SAMPSHARP_DECL(int, float) -> int p, float p_
#define SAMPSHARP_DECL(...) __VA_OPT__(SAMPSHARP_EXPAND(SAMPSHARP_DECL_STEP(p, __VA_ARGS__)))
#define SAMPSHARP_DECL_STEP(name, type, ...)                                                                           \
    type name __VA_OPT__(, SAMPSHARP_DECL_NEXT SAMPSHARP_PARENS(name##_, __VA_ARGS__))
#define SAMPSHARP_DECL_NEXT() SAMPSHARP_DECL_STEP

// The names of those parameters: SAMPSHARP_ARGS(int, float) -> p, p_
#define SAMPSHARP_ARGS(...) __VA_OPT__(SAMPSHARP_EXPAND(SAMPSHARP_ARGS_STEP(p, __VA_ARGS__)))
#define SAMPSHARP_ARGS_STEP(name, type, ...)                                                                           \
    name __VA_OPT__(, SAMPSHARP_ARGS_NEXT SAMPSHARP_PARENS(name##_, __VA_ARGS__))
#define SAMPSHARP_ARGS_NEXT() SAMPSHARP_ARGS_STEP

//
// macros for definition of exported proxy functions
//

#define SAMPSHARP_CHECK_RETURN(type_return)                                                                            \
    static_assert(::sampsharp::is_c_return<::sampsharp::proxy_return_t<type_return>>(),                                \
                  "Add a proxy_return specialization for this return type")

/// proxy function with the given export name, e.g. PROXY_AS(foo, subj, int, bar, bool) -> int foo(subj * subject,
/// bool p) { return subject->bar(p); }
#define PROXY_AS(proxy_name, type_subject, type_return, method, ...)                                                   \
    SAMPSHARP_CHECK_RETURN(type_return);                                                                               \
    extern "C" SDK_EXPORT ::sampsharp::proxy_return_t<type_return> __CDECL proxy_name(                                 \
        type_subject* subject __VA_OPT__(, SAMPSHARP_DECL(__VA_ARGS__)))                                               \
    {                                                                                                                  \
        if (!subject)                                                                                                  \
        {                                                                                                              \
            return ::sampsharp::proxy_default<type_return>(#proxy_name);                                               \
        }                                                                                                              \
        return ::sampsharp::proxy_invoke<type_return>([&]() -> decltype(auto)                                          \
                                                      { return subject->method(SAMPSHARP_ARGS(__VA_ARGS__)); });       \
    }                                                                                                                  \
    ABI_SIGNATURE(proxy_name)

/// proxy function macro. e.g. PROXY(subj, int, foo, bool) -> int subj_foo(subj * x, bool p) { return x->foo(p); }
#define PROXY(type_subject, type_return, method, ...)                                                                  \
    PROXY_AS(type_subject##_##method, type_subject, type_return, method __VA_OPT__(, __VA_ARGS__))

/// PROXY for an overload of a method: the suffix is appended to the export name, e.g. subj_fooById
#define PROXY_OVERLOAD(type_subject, type_return, method, suffix, ...)                                                 \
    PROXY_AS(type_subject##_##method##suffix, type_subject, type_return, method __VA_OPT__(, __VA_ARGS__))

/// PROXY for a method of a template, called on its void* instantiation, e.g. IPool_count calls IPool<void*>::count
#define PROXY_GENERIC(type_subject, type_return, method, ...)                                                          \
    PROXY_AS(type_subject##_##method, type_subject<void*>, type_return, method __VA_OPT__(, __VA_ARGS__))

#define SAMPSHARP_CAST(type_from, type_from_name, type_to, type_to_name)                                               \
    extern "C" SDK_EXPORT type_to* __CDECL cast_##type_from_name##_to_##type_to_name(type_from* from)                  \
    {                                                                                                                  \
        return static_cast<type_to*>(from);                                                                            \
    }                                                                                                                  \
    ABI_SIGNATURE(cast_##type_from_name##_to_##type_to_name)

/// proxy function for casting from one type to another and vice versa e.g. PROXY_CAST_NAMED(IFoo, foo, IBar, bar) ->
/// IBar * cast_foo_to_bar(IFoo * from) { return static_cast<IBar *>(from); }
#define PROXY_CAST_NAMED(type_from, type_from_name, type_to, type_to_name)                                             \
    SAMPSHARP_CAST(type_from, type_from_name, type_to, type_to_name);                                                  \
    SAMPSHARP_CAST(type_to, type_to_name, type_from, type_from_name)

/// PROXY_CAST_NAMED with the type names as names
#define PROXY_CAST(type_from, type_to) PROXY_CAST_NAMED(type_from, type_from, type_to, type_to)

/// proxy for event dispatcher functions and function to get the event dispatcher
#define PROXY_EVENT_DISPATCHER(type_subject, type_handler, method)                                                     \
    PROXY(type_subject, IEventDispatcher<type_handler>&, method);

/// proxy for event dispatcher functions and function to get the event dispatcher
#define PROXY_INDEXED_EVENT_DISPATCHER(type_subject, type_handler, method)                                             \
    PROXY(type_subject, IIndexedEventDispatcher<type_handler>&, method);

/// PROXY_EVENT_HANDLER with the implemented class as an argument, for a handler which is a template
#define PROXY_EVENT_HANDLER_FOR(handler_type, handler_class)                                                           \
    class handler_type##Impl;                                                                                          \
    extern "C" SDK_EXPORT handler_type##Impl* __CDECL handler_type##Impl_create(void** callbacks, int count)           \
    {                                                                                                                  \
        return ::sampsharp::create_handler<handler_type##Impl>(callbacks, count, #handler_type);                       \
    }                                                                                                                  \
    extern "C" SDK_EXPORT void __CDECL handler_type##Impl_delete(handler_type##Impl* handler)                          \
    {                                                                                                                  \
        ::sampsharp::delete_handler(handler);                                                                          \
    }                                                                                                                  \
    ABI_SIGNATURE(handler_type##Impl_create)                                                                           \
    ABI_SIGNATURE(handler_type##Impl_delete)                                                                           \
    ABI_EVENT_HANDLER(handler_type)                                                                                    \
    class handler_type##Impl final : public ::sampsharp::event_handler_base, handler_class

/// event handler proxy class and the functions for creating and destroying it. Followed by the class body with a
/// PROXY_EVENT for every event, in the order of the C# interface, and a semicolon. The class is incomplete where the
/// functions use it, which is why they go through a template: it is instantiated after the class.
#define PROXY_EVENT_HANDLER(handler_type) PROXY_EVENT_HANDLER_FOR(handler_type, handler_type)

/// event handler function in event handler proxy class
#define PROXY_EVENT(type_return, name, ...)                                                                            \
private:                                                                                                               \
    typedef type_return(API_CALLTYPE* name##_fn)(SAMPSHARP_DECL(__VA_ARGS__));                                         \
    void* name##_ = nullptr;                                                                                           \
    bool name##_added_ = add_slot(name##_);                                                                            \
    ABI_EVENT(name)                                                                                                    \
                                                                                                                       \
public:                                                                                                                \
    type_return name(SAMPSHARP_DECL(__VA_ARGS__)) override                                                             \
    {                                                                                                                  \
        return reinterpret_cast<name##_fn>(name##_)(SAMPSHARP_ARGS(__VA_ARGS__));                                      \
    }
