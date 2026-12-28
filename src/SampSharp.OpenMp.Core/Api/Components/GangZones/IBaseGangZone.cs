using SampSharp.OpenMp.Core.RobinHood;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IBaseGangZone" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IIDProvider))]
public readonly partial struct IBaseGangZone
{
    /// <summary>
    /// Checks if the gangzone is shown for the specified player.
    /// </summary>
    /// <param name="player">The player to check for.</param>
    /// <returns><c>true</c> if the gangzone is shown for the player; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsShownForPlayer(IPlayer player);

    /// <summary>
    /// Checks if the gangzone is flashing for the specified player.
    /// </summary>
    /// <param name="player">The player to check for.</param>
    /// <returns><c>true</c> if the gangzone is flashing for the player; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsFlashingForPlayer(IPlayer player);

    /// <summary>
    /// Shows the gangzone to the specified player with the given colour.
    /// </summary>
    /// <param name="player">The player to show the gangzone to.</param>
    /// <param name="colour">The colour to display the gangzone with.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ShowForPlayer(IPlayer player, ref Colour colour);

    /// <summary>
    /// Hides the gangzone for the specified player.
    /// </summary>
    /// <param name="player">The player to hide the gangzone for.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void HideForPlayer(IPlayer player);

    /// <summary>
    /// Starts flashing the gangzone for the specified player with the given colour.
    /// </summary>
    /// <param name="player">The player to flash the gangzone for.</param>
    /// <param name="colour">The colour to flash the gangzone with.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void FlashForPlayer(IPlayer player, ref Colour colour);

    /// <summary>
    /// Stops flashing the gangzone for the specified player.
    /// </summary>
    /// <param name="player">The player to stop flashing the gangzone for.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopFlashForPlayer(IPlayer player);

    /// <summary>
    /// Gets the position of the gangzone.
    /// </summary>
    /// <returns>A <see cref="GangZonePos" /> structure containing the minimum and maximum coordinates.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial GangZonePos GetPosition();

    /// <summary>
    /// Sets the position of the gangzone.
    /// </summary>
    /// <param name="position">A <see cref="GangZonePos" /> structure containing the minimum and maximum coordinates.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetPosition(ref GangZonePos position);

    /// <summary>
    /// Checks if the specified player is within the gangzone bounds.
    /// </summary>
    /// <remarks>This only works if the gangzone has been added to the checking list via <c>IGangZonesComponent.UseGangZoneCheck</c>.</remarks>
    /// <param name="player">The player to check.</param>
    /// <returns><c>true</c> if the player is inside the gangzone; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlayerInside(IPlayer player);

    /// <summary>
    /// Gets a list of players the gangzone is shown for.
    /// </summary>
    /// <returns>A collection of players the gangzone is visible to.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial FlatPtrHashSet<IPlayer> GetShownFor();

    private unsafe partial void GetFlashingColourForPlayer(IPlayer player, out Colour colour);

    /// <summary>
    /// Gets the flashing colour of the gangzone for the specified player.
    /// </summary>
    /// <param name="player">The player to get the flashing colour for.</param>
    /// <returns>The flashing colour of the gangzone for the player.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe Colour GetFlashingColourForPlayer(IPlayer player)
    {
        unsafe
        {
            GetFlashingColourForPlayer(player, out var result);
            return result;
        }
    }

    private unsafe partial void GetColourForPlayer(IPlayer player, out Colour colour);

    /// <summary>
    /// Gets the colour of the gangzone for the specified player.
    /// </summary>
    /// <param name="player">The player to get the colour for.</param>
    /// <returns>The colour of the gangzone for the player.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe Colour GetColourForPlayer(IPlayer player)
    {
        unsafe
        {
            GetColourForPlayer(player, out var result);
            return result;
        }
    }

    /// <summary>
    /// Sets the legacy player for this gangzone, used for ID mapping in per-player gangzones.
    /// </summary>
    /// <param name="player">The player to associate with this gangzone, or <c>null</c>.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetLegacyPlayer(IPlayer player);

    /// <summary>
    /// Gets the legacy player associated with this gangzone, used for ID mapping in per-player gangzones.
    /// </summary>
    /// <returns>The associated legacy player, or <c>null</c> if not set.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetLegacyPlayer();
}
