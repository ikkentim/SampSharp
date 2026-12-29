#include <sdk.hpp>

#include "../proxy-api.hpp"
#include "proxy-types.hpp"

// include/core
PROXY(IConfig, StringView, getString, StringView);
PROXY(IConfig, int*, getInt, StringView);
PROXY(IConfig, float*, getFloat, StringView);
PROXY(IConfig, size_t, getStrings, StringView, Span<StringView>);
PROXY(IConfig, size_t, getStringsCount, StringView);
PROXY(IConfig, ConfigOptionType, getType, StringView);
PROXY(IConfig, size_t, getBansCount);
PROXY(IConfig, const BanEntry&, getBan, size_t);
PROXY(IConfig, void, addBan, BanEntry&);
PROXY_OVERLOAD(IConfig, void, removeBan, _index, size_t);
PROXY(IConfig, void, removeBan, BanEntry&);
PROXY(IConfig, void, writeBans);
PROXY(IConfig, void, reloadBans);
PROXY(IConfig, void, clearBans);
PROXY(IConfig, bool, isBanned, BanEntry&);
PROXY(IConfig, BoolStringPair, getNameFromAlias, StringView);
PROXY(IConfig, bool*, getBool, StringView);

PROXY(ICore, SemanticVersion, getVersion);
PROXY(ICore, int, getNetworkBitStreamVersion);
PROXY(ICore, IPlayerPool&, getPlayers);
PROXY(ICore, IConfig&, getConfig);
PROXY(ICore, const FlatPtrHashSet<INetwork>&, getNetworks);
PROXY(ICore, unsigned, getTickCount);
PROXY(ICore, void, setGravity, float);
PROXY(ICore, float, getGravity);
PROXY(ICore, void, setWeather, int);
PROXY(ICore, void, setWorldTime, HoursAbi);
PROXY(ICore, void, useStuntBonuses, bool);
PROXY(ICore, void, setData, SettableCoreDataType, StringView);
PROXY(ICore, void, setThreadSleep, Microseconds);
PROXY(ICore, void, useDynTicks, const bool);
PROXY(ICore, void, resetAll);
PROXY(ICore, void, reloadAll);
PROXY(ICore, StringView, getWeaponName, PlayerWeapon);
PROXY(ICore, void, connectBot, StringView, StringView);
PROXY(ICore, unsigned, tickRate);
PROXY(ICore, StringView, getVersionHash);
PROXY_CAST(ICore, ILogger);

PROXY_EVENT_DISPATCHER(ICore, CoreEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(CoreEventHandler)
{
    PROXY_EVENT(void, onTick, Microseconds, TimePoint)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/core.inl"
#endif
