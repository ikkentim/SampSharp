// Type aliases for types with a comma, which would break up the arguments of the proxy macros.
#pragma once

#include <sdk.hpp>

using IntPair = Pair<int, int>;
using BoolStringPair = Pair<bool, StringView>;
// std::chrono::hours and minutes are 64-bit in libstdc++ and 32-bit in MSVC; the managed side always uses 32-bit.
using HoursAbi = std::chrono::duration<int32_t, std::ratio<3600>>;
using MinutesAbi = std::chrono::duration<int32_t, std::ratio<60>>;
using HoursMinutesPair = Pair<HoursAbi, MinutesAbi>;
using SizePair = Pair<size_t, size_t>;
using NewConnectionPlayerPair = Pair<NewConnectionResult, IPlayer*>;
