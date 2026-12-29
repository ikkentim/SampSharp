#include <sdk.hpp>
#include "../proxy-api.hpp"
#include "proxy-types.hpp"

template <typename T>
struct IPoolHack : public IPool<T>
{
    const FlatPtrHashSet<T>& exposeEntries()
    {
        return this->entries(); // Accessing protected method
    }
};

extern "C" SDK_EXPORT const void* __CDECL IPool_entries(IPool<IIDProvider>* pool)
{
    if (!pool)
    {
        return nullptr;
    }

    IPoolHack<IIDProvider>* hack = static_cast<IPoolHack<IIDProvider>*>(pool);
    const FlatPtrHashSet<IIDProvider>& entriesRef = hack->exposeEntries();

    return static_cast<const void*>(&entriesRef);
}
ABI_SIGNATURE(IPool_entries)

// include/pool
PROXY_CAST_NAMED(IPoolComponent<void*>, IPoolComponent, IPool<void*>, IPool);
PROXY_GENERIC(IReadOnlyPool, void*, get, int);
PROXY_GENERIC(IReadOnlyPool, SizePair, bounds);

PROXY_GENERIC(IPool, void, release, int);
PROXY_GENERIC(IPool, void, lock, int);
PROXY_GENERIC(IPool, bool, unlock, int);
PROXY_GENERIC(IPool, IEventDispatcher<PoolEventHandler<void*>>&, getPoolEventDispatcher);
PROXY_GENERIC(IPool, size_t, count);
