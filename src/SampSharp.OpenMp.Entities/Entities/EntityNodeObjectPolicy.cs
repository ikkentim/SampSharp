using Microsoft.Extensions.ObjectPool;

namespace SampSharp.Entities;

internal sealed class EntityNodeObjectPolicy : PooledObjectPolicy<EntityNode>
{
    public override EntityNode Create()
    {
        return new EntityNode();
    }

    public override bool Return(EntityNode obj)
    {
        obj.Reset();
        return true;
    }
}