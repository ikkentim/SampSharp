// Describes the signature of an export, so test/SampSharp.OpenMp.Core.AbiTests can compare it with the P/Invoke
// declaration in C#. The description is derived from the exported function itself.
//
// v void, p pointer or reference, bN bool, iN/uN signed/unsigned integer, fN floating point, sN struct or union passed
// by value; N is the size in bytes. Parameters follow the return type, separated by spaces.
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

    template <typename R, typename... A>
    const char* signature(R (*)(A...))
    {
        static const std::string value = (describe<R>() + ... + (" " + describe<A>()));
        return value.c_str();
    }
} // namespace abi

// Exports the description of the export with the given name.
#define ABI_SIGNATURE(name)                                                                                            \
    extern "C" SDK_EXPORT const char* AbiSig_##name()                                                                  \
    {                                                                                                                  \
        return ::abi::signature(&name);                                                                                \
    }
