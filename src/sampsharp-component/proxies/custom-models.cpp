#include <sdk.hpp>
#include <Server/Components/CustomModels/custommodels.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/CustomModels
PROXY(IPlayerCustomModelsData, uint32_t, getCustomSkin);
PROXY(IPlayerCustomModelsData, void, setCustomSkin, uint32_t);
PROXY(IPlayerCustomModelsData, bool, sendDownloadUrl, StringView);

PROXY(ICustomModelsComponent, bool, addCustomModel, ModelType, int32_t, int32_t, StringView, StringView, int32_t,
      uint8_t, uint8_t);
PROXY(ICustomModelsComponent, bool, getBaseModel, uint32_t&, uint32_t&);
PROXY(ICustomModelsComponent, StringView, getModelNameFromChecksum, uint32_t);
PROXY(ICustomModelsComponent, bool, isValidCustomModel, int32_t);
PROXY(ICustomModelsComponent, bool, getCustomModelPath, int32_t, StringView&, StringView&);

PROXY_EVENT_DISPATCHER(ICustomModelsComponent, PlayerModelsEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(PlayerModelsEventHandler)
{
    PROXY_EVENT(void, onPlayerFinishedDownloading, IPlayer&)
    PROXY_EVENT(bool, onPlayerRequestDownload, IPlayer&, ModelDownloadType, uint32_t)
};

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/custom-models.inl"
#endif
