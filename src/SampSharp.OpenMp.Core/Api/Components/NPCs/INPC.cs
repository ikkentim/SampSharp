using System.Numerics;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="INPC" /> interface
/// (a server-controlled bot built on top of an <see cref="IPlayer" />).
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IIDProvider))]
public readonly partial struct INPC
{
    /// <summary>Gets the underlying <see cref="IPlayer" /> instance for this NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetPlayer();

    /// <summary>Gets the NPC's world position.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetPosition();

    /// <summary>
    /// Sets the NPC's position. <paramref name="immediateUpdate" />=true broadcasts a sync
    /// to streamed-in players right away instead of waiting for the next tick.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetPosition(Vector3 position, bool immediateUpdate);

    /// <summary>Gets the NPC's rotation as a quaternion.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial GTAQuat GetRotation();

    /// <summary>Sets the NPC's rotation. See <see cref="SetPosition" /> for the immediate-update flag.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetRotation(GTAQuat rotation, bool immediateUpdate);

    /// <summary>Gets the virtual world this NPC is in.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetVirtualWorld();

    /// <summary>Sets the virtual world this NPC is in.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVirtualWorld(int vw);

    /// <summary>Gets the interior id this NPC is recorded in (server-side bookkeeping only).</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetInterior();

    /// <summary>Sets the interior id (server-side bookkeeping only — does not relocate the NPC).</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetInterior(uint interior);

    /// <summary>Gets the current velocity vector.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetVelocity();

    /// <summary>Sets the velocity vector. <paramref name="update" />=true forces a sync this tick.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVelocity(Vector3 velocity, bool update);

    /// <summary>Spawns the NPC at its currently configured position/rotation.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Spawn();

    /// <summary>Respawns the NPC keeping its current state.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Respawn();

    /// <summary>True if the NPC has been killed and not yet respawned.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsDead();

    /// <summary>Sets the NPC's skin model id.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSkin(int model);

    /// <summary>Sets the current weapon id.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeapon(byte weapon);

    /// <summary>Gets the current weapon id.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial byte GetWeapon();

    /// <summary>Sets ammo for the current weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetAmmo(int ammo);

    /// <summary>Gets ammo for the current weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetAmmo();

    /// <summary>Gets the NPC's health.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetHealth();

    /// <summary>Sets the NPC's health.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetHealth(float health);

    /// <summary>Gets the NPC's armour.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetArmour();

    /// <summary>Sets the NPC's armour.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetArmour(float armour);

    /// <summary>True iff the NPC is invulnerable.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsInvulnerable();

    /// <summary>Sets invulnerability.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetInvulnerable(bool toggle);

    /// <summary>True if the NPC is currently moving (path or direct).</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsMoving();

    /// <summary>Tells the NPC to walk/jog/sprint/drive to <paramref name="position" />.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool Move(Vector3 position, NPCMoveType moveType, float moveSpeed, float stopRange);

    /// <summary>Tells the NPC to continuously follow <paramref name="targetPlayer" /> using the specified movement type.</summary>
    /// <param name="targetPlayer">The player to follow.</param>
    /// <param name="moveType">The movement type (walk, jog, sprint, etc.).</param>
    /// <param name="moveSpeed">The movement speed (-1 for automatic).</param>
    /// <param name="stopRange">The radius within which the NPC stops following.</param>
    /// <param name="posCheckUpdateDelay">How often (in milliseconds) the NPC recalculates the target's position.</param>
    /// <param name="autoRestart">If <see langword="true" />, the NPC will restart following after reaching the player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool MoveToPlayer(IPlayer targetPlayer, NPCMoveType moveType, float moveSpeed, float stopRange, Milliseconds posCheckUpdateDelay, bool autoRestart);

    /// <summary>Stops any active movement.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopMove();

    /// <summary>Gets the set of players this NPC is currently streamed in for.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial FlatPtrHashSet<IPlayer> StreamedForPlayers();

    /// <summary>Clears any applied animation.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ClearAnimations();

    /// <summary>Applies an animation. <paramref name="animationData" /> bundles lib + name + flags + duration.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ApplyAnimation(AnimationData animationData);

    /// <summary>Checks whether this NPC is streamed in for the given player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsStreamedInForPlayer(IPlayer other);

    /// <summary>Sets the weapon skill level for the specified weapon skill.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponSkillLevel(PlayerWeaponSkill weaponSkill, int level);

    /// <summary>Gets the weapon skill level for the specified weapon skill.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponSkillLevel(PlayerWeaponSkill weaponSkill);

    /// <summary>Sets the NPC's movement keys.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetKeys(ushort upAndDown, ushort leftAndRight, ushort keys);

    /// <summary>Gets the NPC's current movement keys.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void GetKeys(out ushort upAndDown, out ushort leftAndRight, out ushort keys);

    /// <summary>Starts a melee attack for the specified duration.</summary>
    /// <param name="time">Duration of the attack in milliseconds.</param>
    /// <param name="secondaryMeleeAttack">If <see langword="true" />, performs the secondary melee attack.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void MeleeAttack(int time, bool secondaryMeleeAttack);

    /// <summary>Stops the current melee attack.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopMeleeAttack();

    /// <summary>Gets a value indicating whether the NPC is currently performing a melee attack.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsMeleeAttacking();

    /// <summary>Sets the NPC's fighting style.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetFightingStyle(PlayerFightingStyle style);

    /// <summary>Gets the NPC's current fighting style.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerFightingStyle GetFightingStyle();

    /// <summary>Enables or disables weapon reloading for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void EnableReloading(bool toggle);

    /// <summary>Gets a value indicating whether weapon reloading is enabled for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsReloadEnabled();

    /// <summary>Gets a value indicating whether the NPC is currently reloading its weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsReloading();

    /// <summary>Enables or disables infinite ammo for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void EnableInfiniteAmmo(bool enable);

    /// <summary>Gets a value indicating whether infinite ammo is enabled for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsInfiniteAmmoEnabled();

    /// <summary>Gets the NPC's current weapon state.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerWeaponState GetWeaponState();

    /// <summary>Sets the NPC's weapon state.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponState(PlayerWeaponState state);

    /// <summary>Sets the ammo count in the current weapon's clip.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetAmmoInClip(int ammo);

    /// <summary>Gets the ammo count in the current weapon's clip.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetAmmoInClip();

    /// <summary>Triggers a weapon shot from the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Shoot(int hitId, PlayerBulletHitType hitType, byte weapon, Vector3 endPoint, Vector3 offset, bool isHit, EntityCheckType betweenCheckFlags);

    /// <summary>Gets a value indicating whether the NPC is currently shooting.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsShooting();

    /// <summary>Instructs the NPC to aim at a world position.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AimAt(Vector3 point, bool shoot, int shootDelay, bool setAngle, Vector3 offsetFrom, EntityCheckType betweenCheckFlags);

    /// <summary>Instructs the NPC to aim at a specific player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AimAtPlayer(IPlayer atPlayer, bool shoot, int shootDelay, bool setAngle, Vector3 offset, Vector3 offsetFrom, EntityCheckType betweenCheckFlags);

    /// <summary>Stops the NPC from aiming.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopAim();

    /// <summary>Gets a value indicating whether the NPC is currently aiming.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsAiming();

    /// <summary>Gets a value indicating whether the NPC is currently aiming at the specified player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsAimingAtPlayer(IPlayer player);

    /// <summary>Sets the accuracy of the NPC for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponAccuracy(byte weapon, float accuracy);

    /// <summary>Gets the accuracy of the NPC for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetWeaponAccuracy(byte weapon);

    /// <summary>Sets the reload time (in milliseconds) for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponReloadTime(byte weapon, int time);

    /// <summary>Gets the reload time (in milliseconds) for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponReloadTime(byte weapon);

    /// <summary>Gets the actual reload time accounting for skill level and dual wield.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponActualReloadTime(byte weapon);

    /// <summary>Sets the shoot time (in milliseconds) for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponShootTime(byte weapon, int time);

    /// <summary>Gets the shoot time (in milliseconds) for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponShootTime(byte weapon);

    /// <summary>Sets the clip size for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponClipSize(byte weapon, int size);

    /// <summary>Gets the clip size for the specified weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponClipSize(byte weapon);

    /// <summary>Gets the actual clip size accounting for skill level and infinite ammo.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeaponActualClipSize(byte weapon);

    /// <summary>Instructs the NPC to enter a vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void EnterVehicle(IVehicle vehicle, byte seatId, NPCMoveType moveType);

    /// <summary>Instructs the NPC to exit the current vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ExitVehicle();

    /// <summary>Teleports the NPC directly into a vehicle seat.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool PutInVehicle(IVehicle vehicle, byte seat);

    /// <summary>Removes the NPC from its current vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool RemoveFromVehicle();

    /// <summary>Instructs the NPC to move along a previously created path.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool MoveByPath(int pathId, NPCMoveType moveType, float moveSpeed, bool reverse);

    /// <summary>Pauses path-based movement temporarily.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void PausePath();

    /// <summary>Resumes previously paused path-based movement.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResumePath();

    /// <summary>Stops path-based movement entirely.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopPath();

    /// <summary>Gets a value indicating whether the NPC is currently moving along a path.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsMovingByPath();

    /// <summary>Gets a value indicating whether the NPC's path movement is currently paused.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPathPaused();

    /// <summary>Gets the ID of the path the NPC is currently following, or -1 if none.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetCurrentPathId();

    /// <summary>Gets the index of the current waypoint within the active path.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetCurrentPathPointIndex();

    /// <summary>Gets the vehicle this NPC is currently in, or a handle with no value if not in a vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IVehicle GetVehicle();

    /// <summary>Gets the seat index this NPC occupies in the current vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetVehicleSeat();

    /// <summary>Gets the vehicle the NPC is in the process of entering, or a handle with no value if not entering one.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IVehicle GetEnteringVehicle();

    /// <summary>Gets the seat index the NPC is targeting while entering a vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetEnteringVehicleSeat();

    /// <summary>Enables or disables the siren on the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseVehicleSiren(bool use);

    /// <summary>Gets a value indicating whether the NPC's vehicle siren is currently active.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsVehicleSirenUsed();

    /// <summary>Sets the health of the NPC's current vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehicleHealth(float health);

    /// <summary>Gets the health of the NPC's current vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetVehicleHealth();

    /// <summary>Sets the hydra thruster direction for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehicleHydraThrusters(int direction);

    /// <summary>Gets the hydra thruster direction for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetVehicleHydraThrusters();

    /// <summary>Sets the gear state for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehicleGearState(int gear);

    /// <summary>Gets the gear state for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetVehicleGearState();

    /// <summary>Sets the train speed for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehicleTrainSpeed(float speed);

    /// <summary>Gets the train speed for the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetVehicleTrainSpeed();

    /// <summary>Resets the foot-sync animation for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResetAnimation();

    /// <summary>Sets the foot-sync animation for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetAnimation(int animationId, float delta, bool loop, bool lockX, bool lockY, bool freeze, int time);

    /// <summary>Gets the current foot-sync animation parameters for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void GetAnimation(out int animationId, out float delta, out bool loop, out bool lockX, out bool lockY, out bool freeze, out int time);

    /// <summary>Sets the special action for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSpecialAction(PlayerSpecialAction action);

    /// <summary>Gets the current special action for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerSpecialAction GetSpecialAction();

    /// <summary>Starts playing a pre-recorded movement by file name.</summary>
    /// <param name="recordName">The path to the record file (relative to scriptfiles).</param>
    /// <param name="autoUnload">If <see langword="true" />, the record is unloaded when playback ends.</param>
    /// <param name="point">The starting position for playback (zero vector for current position).</param>
    /// <param name="rotation">The starting rotation for playback.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool StartPlaybackByName(string recordName, bool autoUnload, Vector3 point, GTAQuat rotation);

    /// <summary>Starts playing a pre-loaded recording by its record ID.</summary>
    /// <param name="recordId">The record ID returned by <see cref="INPCComponent.LoadRecord" />.</param>
    /// <param name="autoUnload">If <see langword="true" />, the record is unloaded when playback ends.</param>
    /// <param name="point">The starting position for playback (zero vector for current position).</param>
    /// <param name="rotation">The starting rotation for playback.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool StartPlaybackById(int recordId, bool autoUnload, Vector3 point, GTAQuat rotation);

    /// <summary>Stops the current playback.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopPlayback();

    /// <summary>Pauses or resumes the current playback.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void PausePlayback(bool paused);

    /// <summary>Gets a value indicating whether the NPC is currently playing a recording.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlayingPlayback();

    /// <summary>Gets a value indicating whether playback is currently paused.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlaybackPaused();

    /// <summary>Starts node-based movement for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool PlayNode(int nodeId, NPCMoveType moveType, float moveSpeed, float radius, bool setAngle);

    /// <summary>Stops node-based movement.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopPlayingNode();

    /// <summary>Pauses node-based movement.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void PausePlayingNode();

    /// <summary>Resumes previously paused node-based movement.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResumePlayingNode();

    /// <summary>Gets a value indicating whether node-based movement is currently paused.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlayingNodePaused();

    /// <summary>Gets a value indicating whether the NPC is currently following a node path.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsPlayingNode();

    /// <summary>Changes the active node and seeks to a specific target point.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ushort ChangeNode(int nodeId, ushort targetPointId);

    /// <summary>Updates the current node point to the specified point ID.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool UpdateNodePoint(ushort pointId);

    /// <summary>Sets the surfing data for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSurfingData(PlayerSurfingData data);

    /// <summary>Gets the current surfing data for the NPC.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerSurfingData GetSurfingData();

    /// <summary>Resets the NPC's surfing data.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResetSurfingData();

    /// <summary>Gets a value indicating whether the NPC is currently moving towards the specified player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsMovingToPlayer(IPlayer player);

    /// <summary>Simulates NPC death, optionally with a killer and weapon.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Kill(IPlayer killer, byte weapon);

    /// <summary>Gets the player the NPC is currently aiming at, or a handle with no value if not aiming at any player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetPlayerAimingAt();

    /// <summary>Gets the player the NPC is currently moving towards, or a handle with no value if not following a player.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetPlayerMovingTo();

    /// <summary>Gets the world position the NPC is currently moving to.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetPositionMovingTo();

    /// <summary>Sets the position of the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehiclePosition(Vector3 position, bool immediateUpdate);

    /// <summary>Sets the rotation of the NPC's vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVehicleRotation(GTAQuat rotation, bool immediateUpdate);

    /// <summary>Gets the position of the NPC's vehicle, or a zero vector if the NPC is not in a vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetVehiclePosition();

    /// <summary>Gets the rotation of the NPC's vehicle, or the identity rotation if the NPC is not in a vehicle.</summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial GTAQuat GetVehicleRotation();
}