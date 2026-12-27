// Describes the signature of an export, so test/SampSharp.OpenMp.Core.AbiTests can compare it with the P/Invoke
// declaration in C#. The description is derived from the exported function itself.
//
// v void, p pointer or reference, bN bool, iN/uN signed/unsigned integer, fN floating point, sN struct or union passed
// by value; N is the size in bytes. Parameters follow the return type, separated by spaces. xN is a small struct which
// MSVC returns through a hidden pointer, as it has constructors or the like; C# expects it in a register.
#pragma once

#include <string>
#include <type_traits>

namespace abi
{
    template <typename T>
    std::string describe()
    {
        if constexpr (std::is_void_v<T>)
        {
            return "v";
        }
        else if constexpr (std::is_pointer_v<T> || std::is_reference_v<T>)
        {
            return "p";
        }
        else if constexpr (std::is_enum_v<T>)
        {
            return describe<std::underlying_type_t<T>>();
        }
        else
        {
            const char* kind = std::is_same_v<std::remove_cv_t<T>, bool> ? "b"
                : std::is_floating_point_v<T>                             ? "f"
                : !std::is_integral_v<T>                                  ? "s"
                : std::is_signed_v<T>                                     ? "i"
                                                                          : "u";
            return kind + std::to_string(sizeof(T));
        }
    }

    template <typename T>
    std::string describe_return()
    {
#ifdef _MSC_VER
        if constexpr (std::is_class_v<T>)
        {
            // Only 1, 2, 4 and 8 byte values fit a register; other sizes use a hidden pointer on both sides.
            constexpr bool fits = sizeof(T) == 1 || sizeof(T) == 2 || sizeof(T) == 4 || sizeof(T) == 8;

            if constexpr (fits && !(std::is_aggregate_v<T> && std::is_trivially_copyable_v<T>))
            {
                return "x" + std::to_string(sizeof(T));
            }
        }
#endif
        return describe<T>();
    }

    template <typename R, typename... A>
    const char* signature(R (*)(A...))
    {
        static const std::string value = (describe_return<R>() + ... + (" " + describe<A>()));
        return value.c_str();
    }
} // namespace abi

// Exports the description of the export with the given name.
#define ABI_SIGNATURE(name)                                                                                            \
    extern "C" SDK_EXPORT const char* AbiSig_##name()                                                                  \
    {                                                                                                                  \
        return ::abi::signature(&name);                                                                                \
    }
