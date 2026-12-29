namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayerClassData" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtension))]
public readonly partial struct IPlayerClassData
{
    /// <inheritdoc />
    public static UID ExtensionId => new(0x185655ded843788b);

    /// <summary>
    /// Gets the player's current class information.
    /// </summary>
    /// <returns>A reference to the player's class data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableStructRef<PlayerClass> GetClass();

    /// <summary>
    /// Sets the spawn information for the player's class.
    /// </summary>
    /// <param name="info">The class spawn information to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSpawnInfo(ref PlayerClass info);

    /// <summary>
    /// Spawns the player with their current class information.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SpawnPlayer();
}