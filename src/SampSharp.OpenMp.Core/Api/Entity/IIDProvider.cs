namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IIDProvider" /> interface.
/// </summary>
[OpenMpApi]
public readonly partial struct IIDProvider
{
    /// <summary>
    /// Gets the identifier of this unit.
    /// </summary>
    /// <returns>The identifier of the unit.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetID();
}