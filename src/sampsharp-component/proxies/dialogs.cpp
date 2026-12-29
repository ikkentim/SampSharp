#include <sdk.hpp>
#include <Server/Components/Dialogs/dialogs.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Dialogs
PROXY(IPlayerDialogData, void, hide, IPlayer&);
PROXY(IPlayerDialogData, void, show, IPlayer&, int, DialogStyle, StringView, StringView, StringView, StringView);
PROXY(IPlayerDialogData, void, get, int&, DialogStyle&, StringView&, StringView&, StringView&, StringView&);
PROXY(IPlayerDialogData, int, getActiveID)

PROXY_EVENT_DISPATCHER(IDialogsComponent, PlayerDialogEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(PlayerDialogEventHandler)
{
    PROXY_EVENT(void, onDialogResponse, IPlayer&, int, DialogResponse, int, StringView)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/dialogs.inl"
#endif
