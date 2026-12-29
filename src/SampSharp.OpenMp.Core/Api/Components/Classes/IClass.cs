namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IClass" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IIDProvider))]
public readonly partial struct IClass
{
    /// <summary>
    /// Gets the player class data.
    /// </summary>
    /// <returns>A reference to the player class information.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref PlayerClass GetClass();

    /// <summary>
    /// Sets the player class data.
    /// </summary>
    /// <param name="data">The player class data to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetClass(ref PlayerClass data);
}