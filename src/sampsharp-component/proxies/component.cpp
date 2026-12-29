#include <sdk.hpp>

#include "../proxy-api.hpp"

// include/component
PROXY(IExtensible, IExtension*, getExtension, UID);
PROXY(IExtensible, bool, addExtension, IExtension*, bool);
PROXY(IExtensible, bool, removeExtension, IExtension*);
PROXY_OVERLOAD(IExtensible, bool, removeExtension, _uid, UID);

PROXY(IComponent, int, supportedVersion);
PROXY(IComponent, StringView, componentName);
PROXY(IComponent, ComponentType, componentType);
PROXY(IComponent, SemanticVersion, componentVersion);
PROXY_CAST(IComponent, IUIDProvider);

PROXY(IComponentList, IComponent*, queryComponent, UID);
