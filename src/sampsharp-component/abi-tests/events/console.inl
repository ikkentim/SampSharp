// Included at the end of proxies/console.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(ConsoleEventHandler, onConsoleText)
ABI_EVENT(ConsoleEventHandler, onRconLoginAttempt)
ABI_EVENT(ConsoleEventHandler, onConsoleCommandListRequest)
