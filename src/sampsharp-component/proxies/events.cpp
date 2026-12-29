#include <sdk.hpp>

#include "../proxy-api.hpp"

// include/events
PROXY_GENERIC(IEventDispatcher, bool, addEventHandler, void**, event_order_t);
PROXY_GENERIC(IEventDispatcher, bool, hasEventHandler, void**, event_order_t&);
PROXY_GENERIC(IEventDispatcher, bool, removeEventHandler, void**);
PROXY_GENERIC(IEventDispatcher, size_t, count);

PROXY_GENERIC(IIndexedEventDispatcher, bool, addEventHandler, void**, size_t, event_order_t);
PROXY_GENERIC(IIndexedEventDispatcher, bool, hasEventHandler, void**, size_t, event_order_t&);
PROXY_GENERIC(IIndexedEventDispatcher, bool, removeEventHandler, void**, size_t);
PROXY_GENERIC(IIndexedEventDispatcher, size_t, count);
PROXY_AS(IIndexedEventDispatcher_count_index, IIndexedEventDispatcher<void*>, size_t, count, size_t);
