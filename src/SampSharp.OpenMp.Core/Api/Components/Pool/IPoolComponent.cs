namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPoolComponent{T}" /> interface.
/// </summary>
[OpenMpApi(typeof(IComponent), Lifetime = OpenMpApiLifetime.Server)]
[OpenMpApiPartial]
public readonly partial struct IPoolComponent<T> where T : unmanaged, IIDProvider.IManagedInterface
{
    /// <summary>
    /// Converts this component to a pool.
    /// </summary>
    /// <returns>A pool.</returns>
    public IPool<T> AsPool()
    {
        unsafe
        {
            return new IPool<T>(IPoolComponentInterop.cast_IPoolComponent_to_IPool(_handle));
        }
    }

    /// <summary>
    /// Gets the event dispatcher for the pool of this component.
    /// </summary>
    /// <returns>An <see cref="IEventDispatcher{T}" /> for handling pool events.</returns>
    public IEventDispatcher<IPoolEventHandler<T>> GetPoolEventDispatcher()
    {
        HandleGuard.ThrowIfEmpty(_handle, "IPoolComponent.GetPoolEventDispatcher");
        HandleGuard.ThrowIfFreed(_handle, "IPoolComponent.GetPoolEventDispatcher");

        unsafe
        {
            // the pool is part of the component, so it lives as long as the component does
            return AsPool().GetPoolEventDispatcher();
        }
    }
}