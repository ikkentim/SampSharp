#include <sdk.hpp>
#include <Server/Components/Console/console.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Console
PROXY(IConsoleComponent, void, send, StringView, ConsoleCommandSenderData&);
PROXY(IConsoleComponent, void, sendMessage, ConsoleCommandSenderData&, StringView);

PROXY(ConsoleMessageHandler, void, handleConsoleMessage, StringView);

PROXY_EVENT_DISPATCHER(IConsoleComponent, ConsoleEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(ConsoleEventHandler)
{
    PROXY_EVENT(bool, onConsoleText, StringView, StringView, const ConsoleCommandSenderData&)
    PROXY_EVENT(void, onRconLoginAttempt, IPlayer&, StringView, bool)
    PROXY_EVENT(void, onConsoleCommandListRequest, FlatHashSet<StringView>&)
};

PROXY(IPlayerConsoleData, bool, hasConsoleAccess);
PROXY(IPlayerConsoleData, void, setConsoleAccessibility, bool);

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/console.inl"
#endif
