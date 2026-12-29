#include <sdk.hpp>
#include <Server/Components/Objects/objects.hpp>

#include "../proxy-api.hpp"

// include/Server/Components/Objects
PROXY(IBaseObject, void, setDrawDistance, float);
PROXY(IBaseObject, float, getDrawDistance);
PROXY(IBaseObject, void, setModel, int);
PROXY(IBaseObject, int, getModel);
PROXY(IBaseObject, void, setCameraCollision, bool);
PROXY(IBaseObject, bool, getCameraCollision);
PROXY(IBaseObject, void, move, ObjectMoveData&);
PROXY(IBaseObject, bool, isMoving);
PROXY(IBaseObject, void, stop);
PROXY(IBaseObject, const ObjectMoveData&, getMovingData);
PROXY(IBaseObject, void, attachToVehicle, IVehicle&, Vector3, Vector3);
PROXY(IBaseObject, void, resetAttachment);
PROXY(IBaseObject, const ObjectAttachmentData&, getAttachmentData);
PROXY(IBaseObject, bool, getMaterialData, uint32_t, const ObjectMaterialData*&);
PROXY(IBaseObject, void, setMaterial, uint32_t, int, StringView, StringView, Colour);
PROXY(IBaseObject, void, setMaterialText, uint32_t, StringView, ObjectMaterialSize, StringView, int, bool, Colour,
      Colour, ObjectMaterialTextAlign);
PROXY_CAST(IBaseObject, IEntity);

PROXY(IObject, void, attachToPlayer, IPlayer&, Vector3, Vector3);
PROXY(IObject, void, attachToObject, IObject&, Vector3, Vector3, bool);

PROXY(IPlayerObject, void, attachToObject, IPlayerObject&, Vector3, Vector3);
PROXY(IPlayerObject, void, attachToPlayer, IPlayer&, Vector3, Vector3);
PROXY_OVERLOAD(IPlayerObject, void, attachToObject, _sync, IPlayerObject&, Vector3, Vector3, bool);

PROXY(IObjectsComponent, void, setDefaultCameraCollision, bool);
PROXY(IObjectsComponent, bool, getDefaultCameraCollision);
PROXY(IObjectsComponent, IObject*, create, int, Vector3, Vector3, float);
PROXY_EVENT_DISPATCHER(IObjectsComponent, ObjectEventHandler, getEventDispatcher);
PROXY_EVENT_HANDLER(ObjectEventHandler)
{
    PROXY_EVENT(void, onMoved, IObject&)
    PROXY_EVENT(void, onPlayerObjectMoved, IPlayer&, IPlayerObject&)
    PROXY_EVENT(void, onObjectSelected, IPlayer&, IObject&, int, Vector3)
    PROXY_EVENT(void, onPlayerObjectSelected, IPlayer&, IPlayerObject&, int, Vector3)
    PROXY_EVENT(void, onObjectEdited, IPlayer&, IObject&, ObjectEditResponse, Vector3, Vector3)
    PROXY_EVENT(void, onPlayerObjectEdited, IPlayer&, IPlayerObject&, ObjectEditResponse, Vector3, Vector3)
    PROXY_EVENT(void, onPlayerAttachedObjectEdited, IPlayer&, int, bool, const ObjectAttachmentSlotData&)
};

PROXY(IPlayerObjectData, IPlayerObject*, create, int, Vector3, Vector3, float);
PROXY(IPlayerObjectData, void, setAttachedObject, int, ObjectAttachmentSlotData&);
PROXY(IPlayerObjectData, void, removeAttachedObject, int);
PROXY(IPlayerObjectData, bool, hasAttachedObject, int);
PROXY(IPlayerObjectData, const ObjectAttachmentSlotData&, getAttachedObject, int);
PROXY(IPlayerObjectData, void, beginSelecting);
PROXY(IPlayerObjectData, bool, selectingObject);
PROXY(IPlayerObjectData, void, endEditing);
PROXY(IPlayerObjectData, void, beginEditing, IObject&);
PROXY_OVERLOAD(IPlayerObjectData, void, beginEditing, _player, IPlayerObject&);
PROXY(IPlayerObjectData, bool, editingObject);
PROXY(IPlayerObjectData, void, editAttachedObject, int);
PROXY(IPlayerObjectData, ObjectEditingType, getEditingType);
PROXY_CAST_NAMED(IPlayerObjectData, IPlayerObjectData, IPool<IPlayerObject>, IPool);

#ifdef SAMPSHARP_ABI_TESTS
#include "../abi-tests/events/objects.inl"
#endif
