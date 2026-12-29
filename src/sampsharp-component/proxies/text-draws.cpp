#include <sdk.hpp>
#include <Server/Components/TextDraws/textdraws.hpp>

#include "../proxy-api.hpp"
#include "proxy-types.hpp"

// include/Server/Components/TextDraws
PROXY(ITextDrawBase, Vector2, getPosition);
PROXY(ITextDrawBase, ITextDrawBase&, setPosition, Vector2);
PROXY(ITextDrawBase, void, setText, StringView);
PROXY(ITextDrawBase, StringView, getText);
PROXY(ITextDrawBase, ITextDrawBase&, setLetterSize, Vector2);
PROXY(ITextDrawBase, Vector2, getLetterSize);
PROXY(ITextDrawBase, ITextDrawBase&, setTextSize, Vector2);
PROXY(ITextDrawBase, Vector2, getTextSize);
PROXY(ITextDrawBase, ITextDrawBase&, setAlignment, TextDrawAlignmentTypes);
PROXY(ITextDrawBase, TextDrawAlignmentTypes, getAlignment);
PROXY(ITextDrawBase, ITextDrawBase&, setColour, Colour);
PROXY(ITextDrawBase, Colour, getLetterColour);
PROXY(ITextDrawBase, ITextDrawBase&, useBox, bool);
PROXY(ITextDrawBase, bool, hasBox);
PROXY(ITextDrawBase, ITextDrawBase&, setBoxColour, Colour);
PROXY(ITextDrawBase, Colour, getBoxColour);
PROXY(ITextDrawBase, ITextDrawBase&, setShadow, int);
PROXY(ITextDrawBase, int, getShadow);
PROXY(ITextDrawBase, ITextDrawBase&, setOutline, int);
PROXY(ITextDrawBase, int, getOutline);
PROXY(ITextDrawBase, ITextDrawBase&, setBackgroundColour, Colour);
PROXY(ITextDrawBase, Colour, getBackgroundColour);
PROXY(ITextDrawBase, ITextDrawBase&, setStyle, TextDrawStyle);
PROXY(ITextDrawBase, TextDrawStyle, getStyle);
PROXY(ITextDrawBase, ITextDrawBase&, setProportional, bool);
PROXY(ITextDrawBase, bool, isProportional);
PROXY(ITextDrawBase, ITextDrawBase&, setSelectable, bool);
PROXY(ITextDrawBase, bool, isSelectable);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewModel, int);
PROXY(ITextDrawBase, int, getPreviewModel);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewRotation, Vector3);
PROXY(ITextDrawBase, Vector3, getPreviewRotation);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewVehicleColour, int, int);
PROXY(ITextDrawBase, IntPair, getPreviewVehicleColour);
PROXY(ITextDrawBase, ITextDrawBase&, setPreviewZoom, float);
PROXY(ITextDrawBase, float, getPreviewZoom);
PROXY(ITextDrawBase, void, restream);
PROXY_CAST(ITextDrawBase, IIDProvider);

PROXY(ITextDraw, void, showForPlayer, IPlayer&);
PROXY(ITextDraw, void, hideForPlayer, IPlayer&);
PROXY(ITextDraw, bool, isShownForPlayer, const IPlayer&);
PROXY(ITextDraw, void, setTextForPlayer, IPlayer&, StringView);

PROXY(IPlayerTextDraw, void, show);
PROXY(IPlayerTextDraw, void, hide);
PROXY(IPlayerTextDraw, bool, isShown);

PROXY(ITextDrawsComponent, ITextDraw*, create, Vector2, StringView);
PROXY_OVERLOAD(ITextDrawsComponent, ITextDraw*, create, _model, Vector2, int);
PROXY_EVENT_DISPATCHER(ITextDrawsComponent, TextDrawEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(TextDrawEventHandler)
{
    PROXY_EVENT(void, onPlayerClickTextDraw, IPlayer&, ITextDraw&)
    PROXY_EVENT(void, onPlayerClickPlayerTextDraw, IPlayer&, IPlayerTextDraw&)
    PROXY_EVENT(bool, onPlayerCancelTextDrawSelection, IPlayer&)
    PROXY_EVENT(bool, onPlayerCancelPlayerTextDrawSelection, IPlayer&)
};

PROXY(IPlayerTextDrawData, void, beginSelection, Colour);
PROXY(IPlayerTextDrawData, bool, isSelecting);
PROXY(IPlayerTextDrawData, void, endSelection);
PROXY(IPlayerTextDrawData, IPlayerTextDraw*, create, Vector2, StringView);
PROXY_OVERLOAD(IPlayerTextDrawData, IPlayerTextDraw*, create, _model, Vector2, int);
PROXY_CAST_NAMED(IPlayerTextDrawData, IPlayerTextDrawData, IPool<IPlayerTextDraw>, IPool);

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/text-draws.inl"
#endif
