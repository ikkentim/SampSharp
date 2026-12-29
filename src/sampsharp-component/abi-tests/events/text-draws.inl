// Included at the end of proxies/text-draws.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(TextDrawEventHandler, onPlayerClickTextDraw)
ABI_EVENT(TextDrawEventHandler, onPlayerClickPlayerTextDraw)
ABI_EVENT(TextDrawEventHandler, onPlayerCancelTextDrawSelection)
ABI_EVENT(TextDrawEventHandler, onPlayerCancelPlayerTextDrawSelection)
