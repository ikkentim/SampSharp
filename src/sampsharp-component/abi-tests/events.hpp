// Lets the ABI tests invoke the callbacks of the event handler proxies the way open.mp would, without a server. The
// proxy macros use the macros below, which expand to nothing without -DSAMPSHARP_ABI_TESTS=ON.
#pragma once

#include <functional>
#include <map>
#include <string>
#include <type_traits>

#include "arguments.hpp"

namespace abi
{
    // The callbacks of a handler by name, which each event adds while the handler is constructed.
    struct event_registry
    {
        std::map<std::string, std::function<int(bool)>> events;

        bool add_event(const char* name, std::function<int(bool)> invoker)
        {
            events.emplace(name, std::move(invoker));
            return true;
        }
    };

    // Invokes a callback. Returns the answer of the handler, or -1 if the proxy has no callback with this name.
    template <typename T>
    int invoke_event(T* handler, const char* name, int flag)
    {
        const auto event = handler->events.find(name);
        return event == handler->events.end() ? -1 : event->second(flag != 0);
    }
} // namespace abi

#define ABI_EVENT_BASE : public ::abi::event_registry

#define ABI_EVENT(name)                                                                                                \
    bool name##_abi_ =                                                                                                 \
        add_event(#name, [this](bool flag)                                                                             \
                  { return ::abi::invoke(this, &std::remove_reference_t<decltype(*this)>::name, flag); });

#define ABI_EVENT_HANDLER(handler_type)                                                                                \
    extern "C" SDK_EXPORT int __CDECL AbiTest_##handler_type##Impl_invoke(handler_type##Impl* handler,                 \
                                                                          const char* name, int flag)                  \
    {                                                                                                                  \
        return ::abi::invoke_event(handler, name, flag);                                                               \
    }
