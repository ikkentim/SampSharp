#include <sdk.hpp>
#include <Server/Components/Recordings/recordings.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Recordings
PROXY(IPlayerRecordingData, void, start, PlayerRecordingType, StringView);
PROXY(IPlayerRecordingData, void, stop);
