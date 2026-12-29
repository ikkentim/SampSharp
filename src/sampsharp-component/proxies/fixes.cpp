#include <sdk.hpp>
#include <Server/Components/Fixes/fixes.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Fixes
PROXY(IPlayerFixesData, bool, sendGameText, StringView, Milliseconds, int);
PROXY(IPlayerFixesData, bool, hideGameText, int);
PROXY(IPlayerFixesData, bool, hasGameText, int);
PROXY(IPlayerFixesData, bool, getGameText, int, StringView&, Milliseconds&, Milliseconds&);
PROXY(IPlayerFixesData, void, applyAnimation, IPlayer*, IActor*, AnimationData*);

PROXY(IFixesComponent, bool, sendGameTextToAll, StringView, Milliseconds, int);
PROXY(IFixesComponent, bool, hideGameTextForAll, int);
PROXY(IFixesComponent, void, clearAnimation, IPlayer*, IActor*);
