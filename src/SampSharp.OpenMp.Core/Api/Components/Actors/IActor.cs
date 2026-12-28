namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IActor" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IEntity))]
public readonly partial struct IActor
{
    /// <summary>
    /// Sets the actor's skin.
    /// </summary>
    /// <param name="id">The ID of the skin to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSkin(int id);

    /// <summary>
    /// Gets the actor's skin ID.
    /// </summary>
    /// <returns>The ID of the actor's skin.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetSkin();

    /// <summary>
    /// Applies an animation to the actor.
    /// </summary>
    /// <param name="animation">The animation data to apply to the actor.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ApplyAnimation(AnimationData animation);

    /// <summary>
    /// Gets the animation currently applied to the actor.
    /// </summary>
    /// <returns>The animation data currently applied to the actor, or <c>null</c> if no animation is applied.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial AnimationData? GetAnimation();

    /// <summary>
    /// Clears all animations applied to the actor.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ClearAnimations();

    /// <summary>
    /// Sets the actor's health.
    /// </summary>
    /// <param name="health">The health value to set for the actor.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetHealth(float health);

    /// <summary>
    /// Gets the actor's current health.
    /// </summary>
    /// <returns>The current health of the actor.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetHealth();

    /// <summary>
    /// Sets whether the actor is invulnerable.
    /// </summary>
    /// <param name="invuln"><c>true</c> to make the actor invulnerable; otherwise, <c>false</c>.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetInvulnerable(bool invuln);

    /// <summary>
    /// Checks whether the actor is invulnerable.
    /// </summary>
    /// <returns><c>true</c> if the actor is invulnerable; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsInvulnerable();

    /// <summary>
    /// Checks if the actor is streamed in for a specific player.
    /// </summary>
    /// <param name="player">The player to check streaming status for.</param>
    /// <returns><c>true</c> if the actor is streamed in for the player; otherwise, <c>false</c>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsStreamedInForPlayer(IPlayer player);

    /// <summary>
    /// Streams the actor in for a specific player.
    /// </summary>
    /// <param name="player">The player for whom the actor should be streamed in.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StreamInForPlayer(IPlayer player);

    /// <summary>
    /// Streams the actor out for a specific player.
    /// </summary>
    /// <param name="player">The player for whom the actor should be streamed out.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StreamOutForPlayer(IPlayer player);

    /// <summary>
    /// Gets the spawn data of the actor.
    /// </summary>
    /// <returns>The spawn data of the actor, including position, facing angle, and skin.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref ActorSpawnData GetSpawnData();
}