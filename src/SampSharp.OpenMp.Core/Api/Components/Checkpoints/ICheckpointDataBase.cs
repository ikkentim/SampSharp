using System.Numerics;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="ICheckpointDataBase" /> interface.
/// </summary>
[OpenMpApi]
public readonly partial struct ICheckpointDataBase
{
    /// <summary>
    /// Gets the position of this checkpoint.
    /// </summary>
    /// <returns>The checkpoint position.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetPosition();

    /// <summary>
    /// Sets the position of this checkpoint.
    /// </summary>
    /// <param name="position">The checkpoint position to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetPosition(ref Vector3 position);

    /// <summary>
    /// Gets the radius of this checkpoint.
    /// </summary>
    /// <returns>The checkpoint radius.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetRadius();

    /// <summary>
    /// Sets the radius of this checkpoint.
    /// </summary>
    /// <param name="radius">The checkpoint radius to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetRadius(float radius);

    /// <summary>
    /// Checks whether the player is inside this checkpoint.
    /// </summary>
    /// <returns><c>true</c> if the player is inside the checkpoint; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlayerInside();

    /// <summary>
    /// Sets whether the player is inside this checkpoint.
    /// </summary>
    /// <param name="inside"><c>true</c> to set the player as inside; <c>false</c> to set them as outside.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetPlayerInside(bool inside);

    /// <summary>
    /// Enables this checkpoint.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Enable();

    /// <summary>
    /// Disables this checkpoint.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Disable();

    /// <summary>
    /// Checks whether this checkpoint is enabled.
    /// </summary>
    /// <returns><c>true</c> if the checkpoint is enabled; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsEnabled();
}