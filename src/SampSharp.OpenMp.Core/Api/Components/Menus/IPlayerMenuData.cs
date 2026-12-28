namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayerMenuData" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtension))]
public readonly partial struct IPlayerMenuData
{
    /// <inheritdoc />
    public static UID ExtensionId => new(0x01d8e934e9791b99);

    /// <summary>
    /// Gets the ID of the menu currently shown to the player.
    /// </summary>
    /// <returns>The menu ID, or 0xFF if no menu is currently shown.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial byte GetMenuID();

    /// <summary>
    /// Sets the menu ID for the player.
    /// </summary>
    /// <param name="id">The menu ID to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetMenuID(byte id);
}