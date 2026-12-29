// Included at the end of proxies/objects.cpp. Every callback needs one ABI_EVENT line.
#include "../arguments.hpp"

ABI_EVENT(ObjectEventHandler, onMoved)
ABI_EVENT(ObjectEventHandler, onPlayerObjectMoved)
ABI_EVENT(ObjectEventHandler, onObjectSelected)
ABI_EVENT(ObjectEventHandler, onPlayerObjectSelected)
ABI_EVENT(ObjectEventHandler, onObjectEdited)
ABI_EVENT(ObjectEventHandler, onPlayerObjectEdited)
ABI_EVENT(ObjectEventHandler, onPlayerAttachedObjectEdited)
