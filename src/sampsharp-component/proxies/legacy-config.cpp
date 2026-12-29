#include <sdk.hpp>
#include <Server/Components/LegacyConfig/legacyconfig.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/LegacyConfig
PROXY(ILegacyConfigComponent, StringView, getConfig, StringView);
PROXY(ILegacyConfigComponent, StringView, getLegacy, StringView);
