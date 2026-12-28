using System.Numerics;
using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.Std;
using SampSharp.OpenMp.Core.Std.Chrono;
using INPC = SampSharp.OpenMp.Core.Api.INPC;
using INPCComponent = SampSharp.OpenMp.Core.Api.INPCComponent;

namespace SampSharp.Entities.SAMP;

/// <summary>
/// ECS-side wrapper around an open.mp <see cref="INPC" /> (a server-controlled bot
/// built on top of an <see cref="IPlayer" />).
/// </summary>
/// <remarks>
/// Unlike <see cref="WorldEntity" />-based components, <see cref="Npc" /> does NOT
/// derive from <see cref="IEntity" /> — open.mp's <see cref="INPC" /> only implements
/// <see cref="IIDProvider" />, and its position/rotation setters take an extra
/// "immediate update" boolean. Position / Rotation / VirtualWorld are exposed
/// directly here.
/// </remarks>
public class Npc : IdProvider
{
    private const int DefaultPositionCheckUpdateDelayMs = 500;

    private readonly INPCComponent _npcs;

    /// <summary>
    /// Initializes a new instance of the <see cref="Npc" /> class.
    /// </summary>
    protected Npc(INPCComponent npcs, INPC npc) : base(npc.HasValue ? (IIDProvider)npc : default)
    {
        _npcs = npcs;
        Resource = npc;
    }

    // Raises OnNPCDestroy when the gamemode destroys this component. The server raises its own event only after the
    // component is gone.
    internal Action<Npc>? Destroying { get; set; }

    private INPC Resource
    {
        get
        {
            ObjectDisposedException.ThrowIf(!IsComponentAlive, typeof(Npc));
            return field;
        }
    }

    /// <summary>
    /// Gets the underlying <see cref="IPlayer" /> handle that this NPC drives.
    /// </summary>
    public virtual IPlayer Player
    {
        get
        {
            unsafe
            {
                return Resource.GetPlayer();
            }
        }
    }

    /// <summary>
    /// Gets or sets the NPC's position in the world as a <see cref="Vector3" />. Use <see cref="SetPosition" /> for the immediate-update overload.
    /// </summary>
    public virtual Vector3 Position
    {
        get
        {
            unsafe
            {
                return Resource.GetPosition();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetPosition(value, false);
            }
        }
    }

    /// <summary>
    /// Gets or sets the NPC's rotation as a quaternion.
    /// </summary>
    public virtual Quaternion Rotation
    {
        get
        {
            unsafe
            {
                return Resource.GetRotation();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetRotation(value, false);
            }
        }
    }

    /// <summary>
    /// Gets or sets the virtual world this NPC is in.
    /// </summary>
    public virtual int VirtualWorld
    {
        get
        {
            unsafe
            {
                return Resource.GetVirtualWorld();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVirtualWorld(value);
            }
        }
    }

    /// <summary>
    /// Sets the NPC's skin model ID.
    /// </summary>
    public virtual int Skin
    {
        set
        {
            unsafe
            {
                Resource.SetSkin(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the current weapon ID.
    /// </summary>
    public virtual byte Weapon
    {
        get
        {
            unsafe
            {
                return Resource.GetWeapon();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetWeapon(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the ammunition for the current weapon.
    /// </summary>
    public virtual int Ammo
    {
        get
        {
            unsafe
            {
                return Resource.GetAmmo();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetAmmo(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the health of this NPC.
    /// </summary>
    public virtual float Health
    {
        get
        {
            unsafe
            {
                return Resource.GetHealth();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetHealth(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the armor of this NPC.
    /// </summary>
    public virtual float Armour
    {
        get
        {
            unsafe
            {
                return Resource.GetArmour();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetArmour(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether this NPC is invulnerable.
    /// </summary>
    public virtual bool IsInvulnerable
    {
        get
        {
            unsafe
            {
                return Resource.IsInvulnerable();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetInvulnerable(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the interior ID this NPC is in (server-side only).
    /// </summary>
    public virtual int Interior
    {
        get
        {
            unsafe
            {
                return (int)Resource.GetInterior();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetInterior((uint)value);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC has been killed and not yet respawned.
    /// </summary>
    public virtual bool IsDead
    {
        get
        {
            unsafe
            {
                return Resource.IsDead();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently executing any movement command.
    /// </summary>
    public virtual bool IsMoving
    {
        get
        {
            unsafe
            {
                return Resource.IsMoving();
            }
        }
    }

    /// <summary>
    /// Gets the velocity of this NPC as a <see cref="Vector3" />.
    /// </summary>
    public virtual Vector3 Velocity
    {
        get
        {
            unsafe
            {
                return Resource.GetVelocity();
            }
        }
    }

    /// <summary>
    /// Gets or sets the NPC's current weapon state.
    /// </summary>
    public virtual PlayerWeaponState WeaponState
    {
        get
        {
            unsafe
            {
                return Resource.GetWeaponState();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetWeaponState(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the ammo count in the current weapon's clip.
    /// </summary>
    public virtual int AmmoInClip
    {
        get
        {
            unsafe
            {
                return Resource.GetAmmoInClip();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetAmmoInClip(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the NPC's fighting style.
    /// </summary>
    public virtual PlayerFightingStyle FightingStyle
    {
        get
        {
            unsafe
            {
                return Resource.GetFightingStyle();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetFightingStyle(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the NPC's special action.
    /// </summary>
    public virtual PlayerSpecialAction SpecialAction
    {
        get
        {
            unsafe
            {
                return Resource.GetSpecialAction();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetSpecialAction(value);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently shooting.
    /// </summary>
    public virtual bool IsShooting
    {
        get
        {
            unsafe
            {
                return Resource.IsShooting();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently aiming.
    /// </summary>
    public virtual bool IsAiming
    {
        get
        {
            unsafe
            {
                return Resource.IsAiming();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently performing a melee attack.
    /// </summary>
    public virtual bool IsMeleeAttacking
    {
        get
        {
            unsafe
            {
                return Resource.IsMeleeAttacking();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether weapon reloading is enabled for this NPC.
    /// </summary>
    public virtual bool IsReloadEnabled
    {
        get
        {
            unsafe
            {
                return Resource.IsReloadEnabled();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently reloading.
    /// </summary>
    public virtual bool IsReloading
    {
        get
        {
            unsafe
            {
                return Resource.IsReloading();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether infinite ammo is enabled for this NPC.
    /// </summary>
    public virtual bool IsInfiniteAmmoEnabled
    {
        get
        {
            unsafe
            {
                return Resource.IsInfiniteAmmoEnabled();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently moving along a path.
    /// </summary>
    public virtual bool IsMovingByPath
    {
        get
        {
            unsafe
            {
                return Resource.IsMovingByPath();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether path-based movement is currently paused.
    /// </summary>
    public virtual bool IsPathPaused
    {
        get
        {
            unsafe
            {
                return Resource.IsPathPaused();
            }
        }
    }

    /// <summary>
    /// Gets the ID of the path this NPC is currently following, or -1 if none.
    /// </summary>
    public virtual int CurrentPathId
    {
        get
        {
            unsafe
            {
                return Resource.GetCurrentPathId();
            }
        }
    }

    /// <summary>
    /// Gets the index of the current waypoint within the active path.
    /// </summary>
    public virtual int CurrentPathPointIndex
    {
        get
        {
            unsafe
            {
                return Resource.GetCurrentPathPointIndex();
            }
        }
    }

    /// <summary>
    /// Gets the vehicle this NPC is currently in, or a handle with no value if not in a vehicle.
    /// </summary>
    public virtual IVehicle Vehicle
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicle();
            }
        }
    }

    /// <summary>
    /// Gets the seat index this NPC occupies in the current vehicle.
    /// </summary>
    public virtual int VehicleSeat
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleSeat();
            }
        }
    }

    /// <summary>
    /// Gets the vehicle the NPC is in the process of entering, or a handle with no value if not entering one.
    /// </summary>
    public virtual IVehicle EnteringVehicle
    {
        get
        {
            unsafe
            {
                return Resource.GetEnteringVehicle();
            }
        }
    }

    /// <summary>
    /// Gets the seat index the NPC is targeting while entering a vehicle.
    /// </summary>
    public virtual int EnteringVehicleSeat
    {
        get
        {
            unsafe
            {
                return Resource.GetEnteringVehicleSeat();
            }
        }
    }

    /// <summary>
    /// Gets or sets the position of this NPC's vehicle. Returns a zero vector if the NPC is not in a vehicle. Use
    /// <see cref="SetVehiclePosition" /> for the immediate-update overload.
    /// </summary>
    public virtual Vector3 VehiclePosition
    {
        get
        {
            unsafe
            {
                return Resource.GetVehiclePosition();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehiclePosition(value, false);
            }
        }
    }

    /// <summary>
    /// Gets or sets the rotation of this NPC's vehicle. Returns the identity rotation if the NPC is not in a vehicle. Use
    /// <see cref="SetVehicleRotation" /> for the immediate-update overload.
    /// </summary>
    public virtual Quaternion VehicleRotation
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleRotation();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehicleRotation(value, false);
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the siren on this NPC's vehicle is active.
    /// </summary>
    public virtual bool IsVehicleSirenUsed
    {
        get
        {
            unsafe
            {
                return Resource.IsVehicleSirenUsed();
            }
        }
        set
        {
            unsafe
            {
                Resource.UseVehicleSiren(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the health of this NPC's current vehicle.
    /// </summary>
    public virtual float VehicleHealth
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleHealth();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehicleHealth(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the hydra thruster direction for this NPC's vehicle.
    /// </summary>
    public virtual int VehicleHydraThrusters
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleHydraThrusters();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehicleHydraThrusters(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the gear state for this NPC's vehicle.
    /// </summary>
    public virtual int VehicleGearState
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleGearState();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehicleGearState(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the train speed for this NPC's vehicle.
    /// </summary>
    public virtual float VehicleTrainSpeed
    {
        get
        {
            unsafe
            {
                return Resource.GetVehicleTrainSpeed();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetVehicleTrainSpeed(value);
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently playing a recording.
    /// </summary>
    public virtual bool IsPlayingPlayback
    {
        get
        {
            unsafe
            {
                return Resource.IsPlayingPlayback();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether playback is currently paused.
    /// </summary>
    public virtual bool IsPlaybackPaused
    {
        get
        {
            unsafe
            {
                return Resource.IsPlaybackPaused();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently following a node path.
    /// </summary>
    public virtual bool IsPlayingNode
    {
        get
        {
            unsafe
            {
                return Resource.IsPlayingNode();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether node-based movement is currently paused.
    /// </summary>
    public virtual bool IsPlayingNodePaused
    {
        get
        {
            unsafe
            {
                return Resource.IsPlayingNodePaused();
            }
        }
    }

    /// <summary>
    /// Gets the world position this NPC is currently moving to.
    /// </summary>
    public virtual Vector3 PositionMovingTo
    {
        get
        {
            unsafe
            {
                return Resource.GetPositionMovingTo();
            }
        }
    }

    /// <summary>
    /// Gets the player this NPC is currently aiming at, or a handle with no value if not aiming at any player.
    /// </summary>
    public virtual IPlayer PlayerAimingAt
    {
        get
        {
            unsafe
            {
                return Resource.GetPlayerAimingAt();
            }
        }
    }

    /// <summary>
    /// Gets the player this NPC is currently moving towards, or a handle with no value if not following a player.
    /// </summary>
    public virtual IPlayer PlayerMovingTo
    {
        get
        {
            unsafe
            {
                return Resource.GetPlayerMovingTo();
            }
        }
    }

    /// <summary>
    /// Gets or sets the surfing data for this NPC.
    /// </summary>
    public virtual PlayerSurfingData SurfingData
    {
        get
        {
            unsafe
            {
                return Resource.GetSurfingData();
            }
        }
        set
        {
            unsafe
            {
                Resource.SetSurfingData(value);
            }
        }
    }

    /// <summary>
    /// Sets the position of this NPC.
    /// </summary>
    /// <param name="position">The <see cref="Vector3" /> position to set.</param>
    /// <param name="immediateUpdate">A value indicating whether to broadcast a sync to streamed-in players immediately instead of waiting for the next tick.</param>
    public virtual void SetPosition(Vector3 position, bool immediateUpdate)
    {
        unsafe
        {
            Resource.SetPosition(position, immediateUpdate);
        }
    }

    /// <summary>
    /// Sets the rotation of this NPC. See <see cref="SetPosition" /> for the immediate-update flag.
    /// </summary>
    /// <param name="rotation">The rotation to set.</param>
    /// <param name="immediateUpdate">A value indicating whether to broadcast a sync to streamed-in players immediately instead of waiting for the next tick.</param>
    public virtual void SetRotation(Quaternion rotation, bool immediateUpdate)
    {
        unsafe
        {
            Resource.SetRotation(rotation, immediateUpdate);
        }
    }

    /// <summary>
    /// Sets the position of this NPC's vehicle.
    /// </summary>
    /// <param name="position">The <see cref="Vector3" /> position to set.</param>
    /// <param name="immediateUpdate">A value indicating whether to broadcast a sync to streamed-in players immediately instead of waiting for the next tick.</param>
    public virtual void SetVehiclePosition(Vector3 position, bool immediateUpdate)
    {
        unsafe
        {
            Resource.SetVehiclePosition(position, immediateUpdate);
        }
    }

    /// <summary>
    /// Sets the rotation of this NPC's vehicle.
    /// </summary>
    /// <param name="rotation">The rotation to set.</param>
    /// <param name="immediateUpdate">A value indicating whether to broadcast a sync to streamed-in players immediately instead of waiting for the next tick.</param>
    public virtual void SetVehicleRotation(Quaternion rotation, bool immediateUpdate)
    {
        unsafe
        {
            Resource.SetVehicleRotation(rotation, immediateUpdate);
        }
    }

    /// <summary>
    /// Spawns this NPC at its currently configured position and rotation.
    /// </summary>
    public virtual void Spawn()
    {
        unsafe
        {
            Resource.Spawn();
        }
    }

    /// <summary>
    /// Respawns this NPC, keeping its current state.
    /// </summary>
    public virtual void Respawn()
    {
        unsafe
        {
            Resource.Respawn();
        }
    }

    /// <summary>
    /// Instructs this NPC to move to the specified <paramref name="position" />.
    /// </summary>
    /// <param name="position">The position to move to.</param>
    /// <param name="moveType">The movement type (walk, jog, sprint, or drive).</param>
    /// <param name="moveSpeed">The speed to move at (-1 for default speed).</param>
    /// <param name="stopRange">The distance within which the NPC stops moving.</param>
    /// <returns><see langword="true" /> if the movement command was successful; <see langword="false" /> otherwise.</returns>
    public virtual bool MoveTo(Vector3 position, NPCMoveType moveType, float moveSpeed = -1f, float stopRange = 1.0f)
    {
        unsafe
        {
            return Resource.Move(position, moveType, moveSpeed, stopRange);
        }
    }

    /// <summary>
    /// Instructs this NPC to continuously follow <paramref name="player" />.
    /// </summary>
    /// <param name="player">The player to follow.</param>
    /// <param name="moveType">The movement type.</param>
    /// <param name="moveSpeed">The speed to move at (-1 for default speed).</param>
    /// <param name="stopRange">The distance within which the NPC stops following.</param>
    /// <param name="posCheckUpdateDelay">How often the NPC recalculates the target's position.</param>
    /// <param name="autoRestart">If <see langword="true" />, the NPC restarts following after reaching the player.</param>
    /// <returns><see langword="true" /> if the command was successful; otherwise <see langword="false" />.</returns>
    public virtual bool MoveToPlayer(Player player, NPCMoveType moveType, float moveSpeed = -1f, float stopRange = 0.2f,
        TimeSpan posCheckUpdateDelay = default, bool autoRestart = false)
    {
        ArgumentNullException.ThrowIfNull(player);
        unsafe
        {
            return Resource.MoveToPlayer(player, moveType, moveSpeed, stopRange,
                posCheckUpdateDelay == default ? new Milliseconds(DefaultPositionCheckUpdateDelayMs) : (Milliseconds)posCheckUpdateDelay,
                autoRestart);
        }
    }

    /// <summary>
    /// Stops any active movement command for this NPC.
    /// </summary>
    public virtual void StopMoving()
    {
        unsafe
        {
            Resource.StopMove();
        }
    }

    /// <summary>
    /// Applies an animation to this NPC.
    /// </summary>
    /// <param name="library">The animation library.</param>
    /// <param name="name">The animation name.</param>
    /// <param name="fDelta">The speed to play the animation.</param>
    /// <param name="loop">A value indicating whether the animation should loop.</param>
    /// <param name="lockX">A value indicating whether to lock the NPC's x-coordinate during the animation.</param>
    /// <param name="lockY">A value indicating whether to lock the NPC's y-coordinate during the animation.</param>
    /// <param name="freeze">A value indicating whether to freeze the NPC at the end of the animation.</param>
    /// <param name="time">The duration for which to play the animation.</param>
    public virtual void ApplyAnimation(string library, string name, float fDelta, bool loop, bool lockX, bool lockY,
        bool freeze, TimeSpan time)
    {
        ArgumentNullException.ThrowIfNull(library);
        ArgumentNullException.ThrowIfNull(name);
        unsafe
        {
            Resource.ApplyAnimation(new AnimationData(fDelta, loop, lockX, lockY, freeze,
                (uint)time.TotalMilliseconds, library, name));
        }
    }

    /// <summary>
    /// Clears all animations applied to this NPC.
    /// </summary>
    public virtual void ClearAnimations()
    {
        unsafe
        {
            Resource.ClearAnimations();
        }
    }

    /// <summary>
    /// Resets the foot-sync animation for this NPC.
    /// </summary>
    public virtual void ResetAnimation()
    {
        unsafe
        {
            Resource.ResetAnimation();
        }
    }

    /// <summary>
    /// Sets the foot-sync animation parameters for this NPC.
    /// </summary>
    public virtual void SetAnimation(int animationId, float delta, bool loop, bool lockX, bool lockY, bool freeze, int time)
    {
        unsafe
        {
            Resource.SetAnimation(animationId, delta, loop, lockX, lockY, freeze, time);
        }
    }

    /// <summary>
    /// Gets the current foot-sync animation parameters for this NPC.
    /// </summary>
    public virtual void GetAnimation(out int animationId, out float delta, out bool loop, out bool lockX, out bool lockY, out bool freeze, out int time)
    {
        unsafe
        {
            Resource.GetAnimation(out animationId, out delta, out loop, out lockX, out lockY, out freeze, out time);
        }
    }

    /// <summary>
    /// Sets the velocity of this NPC.
    /// </summary>
    /// <param name="velocity">The velocity to set.</param>
    /// <param name="update">A value indicating whether to update immediately.</param>
    public virtual void SetVelocity(Vector3 velocity, bool update = false)
    {
        unsafe
        {
            Resource.SetVelocity(velocity, update);
        }
    }

    /// <summary>
    /// Determines whether this NPC is streamed in for the specified <paramref name="player" />.
    /// </summary>
    /// <param name="player">The player to check.</param>
    /// <returns><see langword="true" /> if this NPC is streamed in for the player; <see langword="false" /> otherwise.</returns>
    public virtual bool IsStreamedIn(Player player)
    {
        unsafe
        {
            return player != null && Resource.IsStreamedInForPlayer(player);
        }
    }

    /// <summary>
    /// Sets the weapon skill level for the specified weapon skill.
    /// </summary>
    public virtual void SetWeaponSkillLevel(PlayerWeaponSkill weaponSkill, int level)
    {
        unsafe
        {
            Resource.SetWeaponSkillLevel(weaponSkill, level);
        }
    }

    /// <summary>
    /// Gets the weapon skill level for the specified weapon skill.
    /// </summary>
    public virtual int GetWeaponSkillLevel(PlayerWeaponSkill weaponSkill)
    {
        unsafe
        {
            return Resource.GetWeaponSkillLevel(weaponSkill);
        }
    }

    /// <summary>
    /// Sets the NPC's movement keys.
    /// </summary>
    public virtual void SetKeys(ushort upAndDown, ushort leftAndRight, ushort keys)
    {
        unsafe
        {
            Resource.SetKeys(upAndDown, leftAndRight, keys);
        }
    }

    /// <summary>
    /// Gets the NPC's current movement keys.
    /// </summary>
    public virtual void GetKeys(out ushort upAndDown, out ushort leftAndRight, out ushort keys)
    {
        unsafe
        {
            Resource.GetKeys(out upAndDown, out leftAndRight, out keys);
        }
    }

    /// <summary>
    /// Starts a melee attack for the specified duration.
    /// </summary>
    /// <param name="time">Duration of the attack in milliseconds.</param>
    /// <param name="secondaryMeleeAttack">If <see langword="true" />, performs the secondary melee attack.</param>
    public virtual void MeleeAttack(int time, bool secondaryMeleeAttack = false)
    {
        unsafe
        {
            Resource.MeleeAttack(time, secondaryMeleeAttack);
        }
    }

    /// <summary>
    /// Stops the current melee attack.
    /// </summary>
    public virtual void StopMeleeAttack()
    {
        unsafe
        {
            Resource.StopMeleeAttack();
        }
    }

    /// <summary>
    /// Enables or disables weapon reloading for this NPC.
    /// </summary>
    public virtual void EnableReloading(bool toggle)
    {
        unsafe
        {
            Resource.EnableReloading(toggle);
        }
    }

    /// <summary>
    /// Enables or disables infinite ammo for this NPC.
    /// </summary>
    public virtual void EnableInfiniteAmmo(bool enable)
    {
        unsafe
        {
            Resource.EnableInfiniteAmmo(enable);
        }
    }

    /// <summary>
    /// Triggers a weapon shot from this NPC.
    /// </summary>
    public virtual void Shoot(int hitId, PlayerBulletHitType hitType, byte weapon, Vector3 endPoint, Vector3 offset, bool isHit, EntityCheckType betweenCheckFlags)
    {
        unsafe
        {
            Resource.Shoot(hitId, hitType, weapon, endPoint, offset, isHit, betweenCheckFlags);
        }
    }

    /// <summary>
    /// Instructs this NPC to aim at a world position.
    /// </summary>
    public virtual void AimAt(Vector3 point, bool shoot, int shootDelay, bool setAngle, Vector3 offsetFrom, EntityCheckType betweenCheckFlags)
    {
        unsafe
        {
            Resource.AimAt(point, shoot, shootDelay, setAngle, offsetFrom, betweenCheckFlags);
        }
    }

    /// <summary>
    /// Instructs this NPC to aim at a specific player.
    /// </summary>
    public virtual void AimAtPlayer(Player player, bool shoot, int shootDelay, bool setAngle, Vector3 offset, Vector3 offsetFrom, EntityCheckType betweenCheckFlags)
    {
        ArgumentNullException.ThrowIfNull(player);
        unsafe
        {
            Resource.AimAtPlayer(player, shoot, shootDelay, setAngle, offset, offsetFrom, betweenCheckFlags);
        }
    }

    /// <summary>
    /// Stops this NPC from aiming.
    /// </summary>
    public virtual void StopAim()
    {
        unsafe
        {
            Resource.StopAim();
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently aiming at the specified player.
    /// </summary>
    public virtual bool IsAimingAtPlayer(Player player)
    {
        unsafe
        {
            return player != null && Resource.IsAimingAtPlayer(player);
        }
    }

    /// <summary>
    /// Sets the accuracy of this NPC for the specified weapon.
    /// </summary>
    public virtual void SetWeaponAccuracy(byte weapon, float accuracy)
    {
        unsafe
        {
            Resource.SetWeaponAccuracy(weapon, accuracy);
        }
    }

    /// <summary>
    /// Gets the accuracy of this NPC for the specified weapon.
    /// </summary>
    public virtual float GetWeaponAccuracy(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponAccuracy(weapon);
        }
    }

    /// <summary>
    /// Sets the reload time (in milliseconds) for the specified weapon.
    /// </summary>
    public virtual void SetWeaponReloadTime(byte weapon, int time)
    {
        unsafe
        {
            Resource.SetWeaponReloadTime(weapon, time);
        }
    }

    /// <summary>
    /// Gets the reload time (in milliseconds) for the specified weapon.
    /// </summary>
    public virtual int GetWeaponReloadTime(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponReloadTime(weapon);
        }
    }

    /// <summary>
    /// Gets the actual reload time accounting for skill level and dual wield.
    /// </summary>
    public virtual int GetWeaponActualReloadTime(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponActualReloadTime(weapon);
        }
    }

    /// <summary>
    /// Sets the shoot time (in milliseconds) for the specified weapon.
    /// </summary>
    public virtual void SetWeaponShootTime(byte weapon, int time)
    {
        unsafe
        {
            Resource.SetWeaponShootTime(weapon, time);
        }
    }

    /// <summary>
    /// Gets the shoot time (in milliseconds) for the specified weapon.
    /// </summary>
    public virtual int GetWeaponShootTime(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponShootTime(weapon);
        }
    }

    /// <summary>
    /// Sets the clip size for the specified weapon.
    /// </summary>
    public virtual void SetWeaponClipSize(byte weapon, int size)
    {
        unsafe
        {
            Resource.SetWeaponClipSize(weapon, size);
        }
    }

    /// <summary>
    /// Gets the clip size for the specified weapon.
    /// </summary>
    public virtual int GetWeaponClipSize(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponClipSize(weapon);
        }
    }

    /// <summary>
    /// Gets the actual clip size accounting for skill level and infinite ammo.
    /// </summary>
    public virtual int GetWeaponActualClipSize(byte weapon)
    {
        unsafe
        {
            return Resource.GetWeaponActualClipSize(weapon);
        }
    }

    /// <summary>
    /// Instructs this NPC to enter a vehicle.
    /// </summary>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    public virtual unsafe void EnterVehicle(IVehicle vehicle, byte seatId, NPCMoveType moveType)
    {
        unsafe
        {
            Resource.EnterVehicle(vehicle, seatId, moveType);
        }
    }

    /// <summary>
    /// Instructs this NPC to exit the current vehicle.
    /// </summary>
    public virtual void ExitVehicle()
    {
        unsafe
        {
            Resource.ExitVehicle();
        }
    }

    /// <summary>
    /// Teleports this NPC directly into a vehicle seat.
    /// </summary>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    public virtual unsafe bool PutInVehicle(IVehicle vehicle, byte seat)
    {
        unsafe
        {
            return Resource.PutInVehicle(vehicle, seat);
        }
    }

    /// <summary>
    /// Removes this NPC from its current vehicle.
    /// </summary>
    public virtual bool RemoveFromVehicle()
    {
        unsafe
        {
            return Resource.RemoveFromVehicle();
        }
    }

    /// <summary>
    /// Instructs this NPC to move along a previously created path.
    /// </summary>
    public virtual bool MoveByPath(int pathId, NPCMoveType moveType = NPCMoveType.Auto, float moveSpeed = -1f, bool reverse = false)
    {
        unsafe
        {
            return Resource.MoveByPath(pathId, moveType, moveSpeed, reverse);
        }
    }

    /// <summary>
    /// Pauses path-based movement temporarily.
    /// </summary>
    public virtual void PausePath()
    {
        unsafe
        {
            Resource.PausePath();
        }
    }

    /// <summary>
    /// Resumes previously paused path-based movement.
    /// </summary>
    public virtual void ResumePath()
    {
        unsafe
        {
            Resource.ResumePath();
        }
    }

    /// <summary>
    /// Stops path-based movement entirely.
    /// </summary>
    public virtual void StopPath()
    {
        unsafe
        {
            Resource.StopPath();
        }
    }

    /// <summary>
    /// Starts playing a pre-recorded movement by file name.
    /// </summary>
    /// <param name="recordName">The path to the record file (relative to scriptfiles).</param>
    /// <param name="autoUnload">If <see langword="true" />, the record is unloaded when playback ends.</param>
    /// <param name="point">The starting position for playback (zero vector for current position).</param>
    /// <param name="rotation">The starting rotation for playback.</param>
    public virtual bool StartPlayback(string recordName, bool autoUnload = true, Vector3 point = default, Quaternion rotation = default)
    {
        ArgumentNullException.ThrowIfNull(recordName);
        unsafe
        {
            return Resource.StartPlaybackByName(recordName, autoUnload, point, rotation);
        }
    }

    /// <summary>
    /// Starts playing a pre-loaded recording by its record ID.
    /// </summary>
    /// <param name="recordId">The record ID returned by <see cref="INpcService.LoadRecord" />.</param>
    /// <param name="autoUnload">If <see langword="true" />, the record is unloaded when playback ends.</param>
    /// <param name="point">The starting position for playback (zero vector for current position).</param>
    /// <param name="rotation">The starting rotation for playback.</param>
    public virtual bool StartPlayback(int recordId, bool autoUnload = true, Vector3 point = default, Quaternion rotation = default)
    {
        unsafe
        {
            return Resource.StartPlaybackById(recordId, autoUnload, point, rotation);
        }
    }

    /// <summary>
    /// Stops the current playback.
    /// </summary>
    public virtual void StopPlayback()
    {
        unsafe
        {
            Resource.StopPlayback();
        }
    }

    /// <summary>
    /// Pauses or resumes the current playback.
    /// </summary>
    public virtual void PausePlayback(bool paused = true)
    {
        unsafe
        {
            Resource.PausePlayback(paused);
        }
    }

    /// <summary>
    /// Starts node-based movement for this NPC.
    /// </summary>
    public virtual bool PlayNode(int nodeId, NPCMoveType moveType = NPCMoveType.Auto, float moveSpeed = -1f, float radius = 0f, bool setAngle = true)
    {
        unsafe
        {
            return Resource.PlayNode(nodeId, moveType, moveSpeed, radius, setAngle);
        }
    }

    /// <summary>
    /// Stops node-based movement.
    /// </summary>
    public virtual void StopPlayingNode()
    {
        unsafe
        {
            Resource.StopPlayingNode();
        }
    }

    /// <summary>
    /// Pauses node-based movement.
    /// </summary>
    public virtual void PausePlayingNode()
    {
        unsafe
        {
            Resource.PausePlayingNode();
        }
    }

    /// <summary>
    /// Resumes previously paused node-based movement.
    /// </summary>
    public virtual void ResumePlayingNode()
    {
        unsafe
        {
            Resource.ResumePlayingNode();
        }
    }

    /// <summary>
    /// Changes the active node and seeks to a specific target point.
    /// </summary>
    public virtual ushort ChangeNode(int nodeId, ushort targetPointId)
    {
        unsafe
        {
            return Resource.ChangeNode(nodeId, targetPointId);
        }
    }

    /// <summary>
    /// Updates the current node point to the specified point ID.
    /// </summary>
    public virtual bool UpdateNodePoint(ushort pointId)
    {
        unsafe
        {
            return Resource.UpdateNodePoint(pointId);
        }
    }

    /// <summary>
    /// Resets the surfing data for this NPC.
    /// </summary>
    public virtual void ResetSurfingData()
    {
        unsafe
        {
            Resource.ResetSurfingData();
        }
    }

    /// <summary>
    /// Gets a value indicating whether this NPC is currently moving towards the specified player.
    /// </summary>
    public virtual bool IsMovingToPlayer(Player player)
    {
        unsafe
        {
            return player != null && Resource.IsMovingToPlayer(player);
        }
    }

    /// <summary>
    /// Simulates this NPC's death.
    /// </summary>
    /// <param name="killer">The player who killed the NPC, or <see langword="null" /> for no killer.</param>
    /// <param name="weapon">The weapon used to kill the NPC.</param>
    public virtual void Kill(Player? killer, byte weapon)
    {
        unsafe
        {
            Resource.Kill(killer != null ? (IPlayer)killer : default, weapon);
        }
    }

    /// <inheritdoc />
    protected override void OnDestroyComponent()
    {
        unsafe
        {
            if (!Resource.GetExtension<ComponentExtension>().IsOmpEntityDestroyed)
            {
                Destroying?.Invoke(this);
                _npcs.Destroy(Resource);
            }
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        if (!IsComponentAlive)
        {
            return "(Destroyed)";
        }
        return $"(Id: {Id})";
    }

    /// <summary>
    /// Performs an implicit conversion from <see cref="Npc" /> to <see cref="INPC" />.
    /// </summary>
    public static implicit operator INPC(Npc? npc)
    {
        return npc?.Resource ?? default;
    }
}
