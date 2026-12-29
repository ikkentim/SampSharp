#include <sdk.hpp>

#include "../proxy-api.hpp"

PROXY_EVENT_HANDLER_FOR(PoolEventHandler, PoolEventHandler<void*>)
{
    PROXY_EVENT(void, onPoolEntryCreated, void*&)
    PROXY_EVENT(void, onPoolEntryDestroyed, void*&)
};
