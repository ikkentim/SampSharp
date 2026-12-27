// Test-only exports which invoke event handler proxies the way open.mp would, without a server.
//
// Included at the end of proxies/api.cpp, where the proxy classes are defined. Only compiled with
// -DSAMPSHARP_ABI_TESTS=ON; these exports are not part of release builds.
//
// The argument values are created here and repeated in test/SampSharp.OpenMp.Core.AbiTests. They are deliberately not
// passed in by C#, as a declaration mistake could then cancel itself out.

namespace
{
    // Handlers only receive the address of an entity, so it does not need to point to an object.
    template <typename T>
    T& fake_entity(uintptr_t address)
    {
        return *reinterpret_cast<T*>(address);
    }
}

extern "C" SDK_EXPORT void __CDECL AbiTest_ActorEventHandler_onPlayerGiveDamageActor(ActorEventHandlerImpl* handler)
{
    handler->onPlayerGiveDamageActor(fake_entity<IPlayer>(0x11223340), fake_entity<IActor>(0x55667780), 12.5f,
                                     0xFEDCBA98u, BodyPart_Head);
}

// Returns the answer of the handler, so the test can verify the return value crosses the boundary as well.
extern "C" SDK_EXPORT int __CDECL AbiTest_ClassEventHandler_onPlayerRequestClass(ClassEventHandlerImpl* handler)
{
    return handler->onPlayerRequestClass(fake_entity<IPlayer>(0x11223340), 0xFEDCBA98u) ? 1 : 0;
}
