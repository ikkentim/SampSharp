using System.Numerics;
using System.Runtime.InteropServices.Marshalling;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayer" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IEntity))]
public readonly partial struct IPlayer
{
    /// <summary>
    /// Kicks the player from the server.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Kick();

    /// <summary>
    /// Bans the player from the server.
    /// </summary>
    /// <param name="reason">The reason for banning the player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Ban(string reason);

    /// <summary>
    /// Checks if the player is a bot (NPC).
    /// </summary>
    /// <returns><see langword="true" /> if the player is a bot; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsBot();

    /// <summary>
    /// Gets the player's network data.
    /// </summary>
    /// <returns>A reference to the player's network data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableStructRef<PeerNetworkData> GetNetworkData();

    /// <summary>
    /// Gets the player's ping.
    /// </summary>
    /// <returns>The player's ping in milliseconds.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetPing();

    /// <summary>
    /// Sends a packet to the player.
    /// </summary>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to send the packet on.</param>
    /// <param name="dispatchEvents">Whether to dispatch events for the packet.</param>
    /// <returns><see langword="true" /> if the packet was sent successfully; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool SendPacket(SpanLite<byte> data, int channel, bool dispatchEvents = true);

    /// <summary>
    /// Sends an RPC to the player.
    /// </summary>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to send the RPC on.</param>
    /// <param name="dispatchEvents">Whether to dispatch events for the RPC.</param>
    /// <returns><see langword="true" /> if the RPC was sent successfully; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool SendRPC(int id, SpanLite<byte> data, int channel, bool dispatchEvents = true);

    /// <summary>
    /// Broadcasts an RPC to the player's streamed peers.
    /// </summary>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to broadcast.</param>
    /// <param name="channel">The channel to broadcast the RPC on.</param>
    /// <param name="skipFrom">Whether to skip broadcasting to the player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void BroadcastRPCToStreamed(int id, SpanLite<byte> data, int channel, bool skipFrom = false);

    /// <summary>
    /// Broadcasts a packet to the player's streamed peers.
    /// </summary>
    /// <param name="data">The data to broadcast.</param>
    /// <param name="channel">The channel to broadcast the packet on.</param>
    /// <param name="skipFrom">Whether to skip broadcasting to the player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void BroadcastPacketToStreamed(SpanLite<byte> data, int channel, bool skipFrom = true);

    /// <summary>
    /// Broadcasts a sync packet to the player's streamed peers.
    /// </summary>
    /// <param name="data">The data to broadcast.</param>
    /// <param name="channel">The channel to broadcast the sync packet on.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void BroadcastSyncPacket(SpanLite<byte> data, int channel);

    /// <summary>
    /// Spawns the player.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Spawn();

    /// <summary>
    /// Gets the player's client version.
    /// </summary>
    /// <returns>The player's client version.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ClientVersion GetClientVersion();

    /// <summary>
    /// Gets the player's client version name.
    /// </summary>
    /// <returns>The player's client version name.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetClientVersionName();

    /// <summary>
    /// Sets the player's position and finds the proper Z coordinate for the map.
    /// </summary>
    /// <param name="pos">The position to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetPositionFindZ(Vector3 pos);

    /// <summary>
    /// Sets the player's camera position.
    /// </summary>
    /// <param name="pos">The position to set the camera to.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetCameraPosition(Vector3 pos);

    /// <summary>
    /// Gets the player's camera position.
    /// </summary>
    /// <returns>The player's camera position.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetCameraPosition();

    /// <summary>
    /// Sets the direction the player's camera looks at.
    /// </summary>
    /// <param name="pos">The position to look at.</param>
    /// <param name="cutType">The type of camera cut.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetCameraLookAt(Vector3 pos, int cutType);

    /// <summary>
    /// Gets the direction the player's camera looks at.
    /// </summary>
    /// <returns>The position the camera is looking at.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetCameraLookAt();

    /// <summary>
    /// Sets the camera to a position behind the player.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetCameraBehind();

    /// <summary>
    /// Interpolates the player's camera position.
    /// </summary>
    /// <param name="from">The starting position.</param>
    /// <param name="to">The ending position.</param>
    /// <param name="time">The duration of the interpolation in milliseconds.</param>
    /// <param name="cutType">The type of camera cut.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void InterpolateCameraPosition(Vector3 from, Vector3 to, int time, PlayerCameraCutType cutType);

    /// <summary>
    /// Interpolates the player's camera look-at position.
    /// </summary>
    /// <param name="from">The starting position.</param>
    /// <param name="to">The ending position.</param>
    /// <param name="time">The duration of the interpolation in milliseconds.</param>
    /// <param name="cutType">The type of camera cut.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void InterpolateCameraLookAt(Vector3 from, Vector3 to, int time, PlayerCameraCutType cutType);

    /// <summary>
    /// Attaches the player's camera to an object.
    /// </summary>
    /// <param name="obj">The object to attach the camera to.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AttachCameraToObject(IObject obj);

    /// <summary>
    /// Attaches the player's camera to a player object.
    /// </summary>
    /// <param name="obj">The player object to attach the camera to.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    [OpenMpApiOverload("_player")]
    public unsafe partial void AttachCameraToObject(IPlayerObject obj);

    /// <summary>
    /// Sets the player's name.
    /// </summary>
    /// <param name="name">The new name for the player.</param>
    /// <returns>The status of the name change.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial EPlayerNameStatus SetName(string name);

    /// <summary>
    /// Gets the player's name.
    /// </summary>
    /// <returns>The player's name.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetName();

    /// <summary>
    /// Gets the player's serial (GPCI).
    /// </summary>
    /// <returns>The player's serial.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetSerial();

    /// <summary>
    /// Gives a weapon to the player.
    /// </summary>
    /// <param name="weapon">The weapon to give.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void GiveWeapon(WeaponSlotData weapon);

    /// <summary>
    /// Removes a weapon from the player.
    /// </summary>
    /// <param name="weapon">The weapon to remove.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void RemoveWeapon(byte weapon);

    /// <summary>
    /// Sets the ammunition for a specific weapon slot.
    /// </summary>
    /// <param name="data">The weapon slot data containing the weapon and ammunition information.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeaponAmmo(WeaponSlotData data);

    /// <summary>
    /// Gets all weapons and their associated data for the player.
    /// </summary>
    /// <returns>A reference to the player's weapon slots.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial BlittableStructRef<WeaponSlots> GetWeapons();

    /// <summary>
    /// Gets the weapon data for a specific weapon slot.
    /// </summary>
    /// <param name="slot">The weapon slot index.</param>
    /// <returns>The weapon slot data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial WeaponSlotData GetWeaponSlot(int slot);

    /// <summary>
    /// Resets all weapons for the player.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResetWeapons();

    /// <summary>
    /// Sets the player's currently armed weapon.
    /// </summary>
    /// <param name="weapon">The weapon ID to set as armed.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetArmedWeapon(int weapon);

    /// <summary>
    /// Gets the player's currently armed weapon.
    /// </summary>
    /// <returns>The weapon ID of the currently armed weapon.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetArmedWeapon();

    /// <summary>
    /// Gets the ammunition count for the player's currently armed weapon.
    /// </summary>
    /// <returns>The ammunition count for the armed weapon.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetArmedWeaponAmmo();

    /// <summary>
    /// Sets the player's shop name.
    /// </summary>
    /// <param name="name">The name of the shop.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetShopName(string name);

    /// <summary>
    /// Gets the player's shop name.
    /// </summary>
    /// <returns>The name of the shop.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetShopName();

    /// <summary>
    /// Sets the player's drunk level.
    /// </summary>
    /// <param name="level">The drunk level to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetDrunkLevel(int level);

    /// <summary>
    /// Gets the player's drunk level.
    /// </summary>
    /// <returns>The player's drunk level.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetDrunkLevel();

    /// <summary>
    /// Sets the player's color.
    /// </summary>
    /// <param name="colour">The color to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetColour(Colour colour);

    /// <summary>
    /// Gets the player's color.
    /// </summary>
    /// <returns>A reference to the player's color.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref Colour GetColour();

    /// <summary>
    /// Sets the color of another player as seen by this player.
    /// </summary>
    /// <param name="other">The other player.</param>
    /// <param name="colour">The color to set for the other player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetOtherColour(IPlayer other, Colour colour);

    /// <summary>
    /// Gets the color of another player as seen by this player.
    /// </summary>
    /// <param name="other">The other player.</param>
    /// <param name="colour">When this method returns, contains the color of the other player.</param>
    /// <returns><see langword="true" /> if the color was successfully retrieved; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool GetOtherColour(IPlayer other, out Colour colour);

    /// <summary>
    /// Sets whether the player is controllable.
    /// </summary>
    /// <param name="controllable"><see langword="true" /> to make the player controllable; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetControllable(bool controllable);

    /// <summary>
    /// Gets whether the player is controllable.
    /// </summary>
    /// <returns><see langword="true" /> if the player is controllable; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool GetControllable();

    /// <summary>
    /// Sets whether the player is spectating.
    /// </summary>
    /// <param name="spectating"><see langword="true" /> to make the player spectate; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSpectating(bool spectating);

    /// <summary>
    /// Sets the player's wanted level.
    /// </summary>
    /// <param name="level">The wanted level to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWantedLevel(uint level);

    /// <summary>
    /// Gets the player's wanted level.
    /// </summary>
    /// <returns>The player's wanted level.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetWantedLevel();

    /// <summary>
    /// Plays a sound for the player at a specific position.
    /// </summary>
    /// <param name="sound">The sound ID to play.</param>
    /// <param name="pos">The position where the sound should be played.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void PlaySound(int sound, Vector3 pos);

    /// <summary>
    /// Gets the ID of the last sound played for the player.
    /// </summary>
    /// <returns>The ID of the last played sound.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int LastPlayedSound();

    /// <summary>
    /// Plays an audio stream for the player.
    /// </summary>
    /// <param name="url">The URL of the audio stream.</param>
    /// <param name="usePos"><see langword="true" /> to play the audio at a specific position; otherwise, <see langword="false" />.</param>
    /// <param name="pos">The position where the audio should be played.</param>
    /// <param name="distance">The maximum distance at which the audio can be heard.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void PlayAudio(string url, bool usePos = false, Vector3 pos = default, float distance = 0);

    /// <summary>
    /// Plays a crime report for the player with the specified <paramref name="suspect" /> and <paramref name="crime"/>.
    /// </summary>
    /// <param name="suspect">The player who committed the crime.</param>
    /// <param name="crime">The crime ID.</param>
    /// <returns><see langword="true" /> if the suspect is in a state for which a crime report could be played; otherwise <see langword="false"/>.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool PlayerCrimeReport(IPlayer suspect, int crime);

    /// <summary>
    /// Stops the currently playing audio for the player.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StopAudio();

    /// <summary>
    /// Gets the URL of the last played audio stream.
    /// </summary>
    /// <returns>The URL of the last played audio stream.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string LastPlayedAudio();

    /// <summary>
    /// Creates an explosion at a specific position for the player.
    /// </summary>
    /// <param name="vec">The position of the explosion.</param>
    /// <param name="type">The type of explosion.</param>
    /// <param name="radius">The radius of the explosion.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void CreateExplosion(Vector3 vec, int type, float radius);

    /// <summary>
    /// Sends a death message to the player.
    /// </summary>
    /// <param name="player">The player who died.</param>
    /// <param name="killer">The player who killed the other player.</param>
    /// <param name="weapon">The weapon ID used to kill the player.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendDeathMessage(IPlayer player, IPlayer killer, int weapon);

    /// <summary>
    /// Sends an empty death message to the player.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendEmptyDeathMessage();

    /// <summary>
    /// Removes default objects near a specific position for the player.
    /// </summary>
    /// <param name="model">The model ID of the objects to remove.</param>
    /// <param name="pos">The position near which to remove objects.</param>
    /// <param name="radius">The radius within which to remove objects.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void RemoveDefaultObjects(uint model, Vector3 pos, float radius);

    /// <summary>
    /// Forces the player to reselect their class.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ForceClassSelection();

    /// <summary>
    /// Sets the player's money.
    /// </summary>
    /// <param name="money">The amount of money to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetMoney(int money);

    /// <summary>
    /// Gives the player additional money.
    /// </summary>
    /// <param name="money">The amount of money to give.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void GiveMoney(int money);

    /// <summary>
    /// Resets the player's money to zero.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResetMoney();

    /// <summary>
    /// Gets the player's current money.
    /// </summary>
    /// <returns>The amount of money the player has.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetMoney();

    /// <summary>
    /// Sets a map icon for the player.
    /// </summary>
    /// <param name="id">The ID of the map icon.</param>
    /// <param name="pos">The position of the map icon.</param>
    /// <param name="type">The type of the map icon.</param>
    /// <param name="colour">The color of the map icon.</param>
    /// <param name="style">The style of the map icon.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetMapIcon(int id, Vector3 pos, int type, Colour colour, MapIconStyle style);

    /// <summary>
    /// Removes a map icon for the player.
    /// </summary>
    /// <param name="id">The ID of the map icon to remove.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UnsetMapIcon(int id);

    /// <summary>
    /// Enables or disables stunt bonuses for the player.
    /// </summary>
    /// <param name="enable"><see langword="true" /> to enable stunt bonuses; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseStuntBonuses(bool enable);

    /// <summary>
    /// Toggles the visibility of another player's name tag for this player.
    /// </summary>
    /// <param name="other">The other player.</param>
    /// <param name="toggle"><see langword="true" /> to show the name tag; <see langword="false" /> to hide it.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ToggleOtherNameTag(IPlayer other, bool toggle);

    /// <summary>
    /// Sets the in-game time for the player.
    /// </summary>
    /// <param name="hr">The hour to set (0-23), truncated to whole hours on the native side.</param>
    /// <param name="min">The minute to set (0-59), truncated to whole minutes on the native side.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetTime(
        [MarshalUsing(typeof(HoursMarshaller))] TimeSpan hr,
        [MarshalUsing(typeof(MinutesMarshaller))] TimeSpan min);

    /// <summary>
    /// Gets the in-game time for the player.
    /// </summary>
    /// <returns>A tuple containing the hour and minute.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe (int hour, int minutes) GetTime()
    {
        unsafe
        {
            var result = GetTimeNative();
            return ((int)((TimeSpan)result.First).TotalHours, (int)((TimeSpan)result.Second).TotalMinutes);
        }
    }

    /// <summary>
    /// Enables or disables the in-game clock for the player.
    /// </summary>
    /// <param name="enable"><see langword="true" /> to enable the clock; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseClock(bool enable);

    /// <summary>
    /// Checks if the in-game clock is enabled for the player.
    /// </summary>
    /// <returns><see langword="true" /> if the clock is enabled; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool HasClock();

    /// <summary>
    /// Enables or disables widescreen mode for the player.
    /// </summary>
    /// <param name="enable"><see langword="true" /> to enable widescreen mode; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseWidescreen(bool enable);

    /// <summary>
    /// Checks if widescreen mode is enabled for the player.
    /// </summary>
    /// <returns><see langword="true" /> if widescreen mode is enabled; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool HasWidescreen();

    /// <summary>
    /// Sets the player's transformation matrix.
    /// </summary>
    /// <param name="tm">The transformation matrix to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetTransform(GTAQuat tm);

    /// <summary>
    /// Sets the player's health.
    /// </summary>
    /// <param name="health">The health value to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetHealth(float health);

    /// <summary>
    /// Gets the player's health.
    /// </summary>
    /// <returns>The player's current health.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetHealth();

    /// <summary>
    /// Sets the player's score.
    /// </summary>
    /// <param name="score">The score value to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetScore(int score);

    /// <summary>
    /// Gets the player's score.
    /// </summary>
    /// <returns>The player's current score.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetScore();

    /// <summary>
    /// Sets the player's armor value.
    /// </summary>
    /// <param name="armour">The armor value to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetArmour(float armour);

    /// <summary>
    /// Gets the player's armor value.
    /// </summary>
    /// <returns>The player's current armor value.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetArmour();

    /// <summary>
    /// Sets the player's gravity.
    /// </summary>
    /// <param name="gravity">The gravity value to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetGravity(float gravity);

    /// <summary>
    /// Gets the player's gravity.
    /// </summary>
    /// <returns>The player's current gravity value.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetGravity();

    /// <summary>
    /// Sets the in-game world time for the player.
    /// </summary>
    /// <param name="time">The world time to set, truncated to whole hours on the native side.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWorldTime([MarshalUsing(typeof(HoursMarshaller))] TimeSpan time);

    /// <summary>
    /// Applies an animation to the player.
    /// </summary>
    /// <param name="animation">The animation data to apply.</param>
    /// <param name="syncType">The synchronization type for the animation.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ApplyAnimation(AnimationData animation, PlayerAnimationSyncType syncType);

    /// <summary>
    /// Clears all animations for the player.
    /// </summary>
    /// <param name="syncType">The synchronization type for clearing animations.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ClearAnimations(PlayerAnimationSyncType syncType);

    /// <summary>
    /// Gets the player's current animation data.
    /// </summary>
    /// <returns>The player's current animation data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerAnimationData GetAnimationData();

    /// <summary>
    /// Gets the player's surfing data.
    /// </summary>
    /// <returns>The player's current surfing data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerSurfingData GetSurfingData();

    /// <summary>
    /// Streams this player in for another player.
    /// </summary>
    /// <param name="other">The player for whom this player will be streamed in.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StreamInForPlayer(IPlayer other);

    /// <summary>
    /// Checks if another player is streamed in for this player.
    /// </summary>
    /// <param name="other">The player to check.</param>
    /// <returns><see langword="true" /> if the other player is streamed in for this player; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsStreamedInForPlayer(IPlayer other);

    /// <summary>
    /// Streams another player out for this player.
    /// </summary>
    /// <param name="other">The player to stream out.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void StreamOutForPlayer(IPlayer other);

    /// <summary>
    /// Gets the set of players for whom this player is currently streamed in.
    /// </summary>
    /// <returns>A set of players for whom this player is streamed in.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial FlatPtrHashSet<IPlayer> StreamedForPlayers();

    /// <summary>
    /// Gets the current state of the player.
    /// </summary>
    /// <returns>The player's current state.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerState GetState();

    /// <summary>
    /// Sets the player's team.
    /// </summary>
    /// <param name="team">The team ID to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetTeam(int team);

    /// <summary>
    /// Gets the player's team.
    /// </summary>
    /// <returns>The team ID of the player.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetTeam();

    /// <summary>
    /// Sets the player's skin.
    /// </summary>
    /// <param name="skin">The skin ID to set.</param>
    /// <param name="send"><see langword="true" /> to send the update to other players; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSkin(int skin, bool send = true);

    /// <summary>
    /// Gets the player's skin.
    /// </summary>
    /// <returns>The skin ID of the player.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetSkin();

    /// <summary>
    /// Sets a chat bubble for the player.
    /// </summary>
    /// <param name="text">The text to display in the chat bubble.</param>
    /// <param name="colour">The color of the chat bubble.</param>
    /// <param name="drawDist">The draw distance for the chat bubble.</param>
    /// <param name="expire">The duration for which the chat bubble will be displayed.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetChatBubble(string text, ref Colour colour, float drawDist, [MarshalUsing(typeof(MillisecondsMarshaller))] TimeSpan expire);

    /// <summary>
    /// Sends a client message to the player.
    /// </summary>
    /// <param name="colour">The color of the message.</param>
    /// <param name="message">The message to send.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendClientMessage(ref Colour colour, string message);

    /// <summary>
    /// Sends a chat message to the player.
    /// </summary>
    /// <param name="sender">The player sending the message.</param>
    /// <param name="message">The message to send.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendChatMessage(IPlayer sender, string message);

    /// <summary>
    /// Sends a command to the player.
    /// </summary>
    /// <param name="message">The command message to send.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendCommand(string message);

    /// <summary>
    /// Sends game text to the player.
    /// </summary>
    /// <param name="message">The game text to display.</param>
    /// <param name="time">The duration for which the text will be displayed.</param>
    /// <param name="style">The style of the game text.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendGameText(string message, [MarshalUsing(typeof(MillisecondsMarshaller))] TimeSpan time, int style);

    /// <summary>
    /// Hides game text for the player.
    /// </summary>
    /// <param name="style">The style of the game text to hide.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>open.mp has 16 game text styles (0 to 15). Other styles are ignored.</remarks>
    public unsafe void HideGameText(int style)
    {
        if (!OpenMpLimits.IsGameTextStyle(style))
        {
            return;
        }

        unsafe
        {
            HideGameTextUnchecked(style);
        }
    }

    [OpenMpApiFunction("hideGameText")]
    private unsafe partial void HideGameTextUnchecked(int style);

    /// <summary>
    /// Checks if game text is currently displayed for the player.
    /// </summary>
    /// <param name="style">The style of the game text to check.</param>
    /// <returns><see langword="true" /> if game text is displayed; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>open.mp has 16 game text styles (0 to 15). Other styles are never displayed.</remarks>
    public unsafe bool HasGameText(int style)
    {
        if (!OpenMpLimits.IsGameTextStyle(style))
        {
            return false;
        }

        unsafe
        {
            return HasGameTextUnchecked(style);
        }
    }

    [OpenMpApiFunction("hasGameText")]
    private unsafe partial bool HasGameTextUnchecked(int style);

    /// <summary>
    /// Gets the currently displayed game text for the player, if any.
    /// </summary>
    /// <param name="style">The style of the game text to retrieve.</param>
    /// <param name="message">The message of the game text.</param>
    /// <param name="time">The duration for which the text is displayed.</param>
    /// <param name="remaining">The remaining time for the text to be displayed.</param>
    /// <returns><see langword="true" /> if game text is currently displayed; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    /// <remarks>open.mp has 16 game text styles (0 to 15). Other styles are never displayed.</remarks>
    public unsafe bool GetGameText(int style, out string? message, out TimeSpan time, out TimeSpan remaining)
    {
        if (!OpenMpLimits.IsGameTextStyle(style))
        {
            message = null;
            time = default;
            remaining = default;
            return false;
        }

        unsafe
        {
            return GetGameTextUnchecked(style, out message, out time, out remaining);
        }
    }

    [OpenMpApiFunction("getGameText")]
    private unsafe partial bool GetGameTextUnchecked(int style, out string? message, [MarshalUsing(typeof(MillisecondsMarshaller))] out TimeSpan time, [MarshalUsing(typeof(MillisecondsMarshaller))] out TimeSpan remaining);

    /// <summary>
    /// Sets the player's weather.
    /// </summary>
    /// <param name="weatherId">The weather ID to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeather(int weatherId);

    /// <summary>
    /// Gets the player's current weather.
    /// </summary>
    /// <returns>The weather ID of the player.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetWeather();

    /// <summary>
    /// Sets the player's world bounds.
    /// </summary>
    /// <param name="coords">The coordinates defining the world bounds.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWorldBounds(Vector4 coords);

    /// <summary>
    /// Gets the player's world bounds.
    /// </summary>
    /// <returns>The coordinates defining the player's world bounds.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector4 GetWorldBounds();

    /// <summary>
    /// Sets the player's fighting style.
    /// </summary>
    /// <param name="style">The fighting style to set.</param>
    /// <remarks>See https://open.mp/docs/scripting/resources/fightingstyles for more details.</remarks>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetFightingStyle(PlayerFightingStyle style);

    /// <summary>
    /// Gets the player's fighting style.
    /// </summary>
    /// <returns>The player's current fighting style.</returns>
    /// <remarks>See https://open.mp/docs/scripting/resources/fightingstyles for more details.</remarks>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerFightingStyle GetFightingStyle();

    /// <summary>
    /// Sets the player's skill level for a specific weapon.
    /// </summary>
    /// <param name="skill">The weapon skill to set.</param>
    /// <param name="level">The skill level to set.</param>
    /// <remarks>See https://open.mp/docs/scripting/resources/weaponskills for more details.</remarks>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetSkillLevel(PlayerWeaponSkill skill, int level);

    /// <summary>
    /// Sets the player's special action.
    /// </summary>
    /// <param name="action">The special action to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetAction(PlayerSpecialAction action);

    /// <summary>
    /// Gets the player's special action.
    /// </summary>
    /// <returns>The player's current special action.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial PlayerSpecialAction GetAction();

    /// <summary>
    /// Sets the player's velocity.
    /// </summary>
    /// <param name="velocity">The velocity to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetVelocity(Vector3 velocity);

    /// <summary>
    /// Gets the player's velocity.
    /// </summary>
    /// <returns>The player's current velocity.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetVelocity();

    /// <summary>
    /// Sets the player's interior.
    /// </summary>
    /// <param name="interior">The interior ID to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetInterior(uint interior);

    /// <summary>
    /// Gets the player's interior.
    /// </summary>
    /// <returns>The player's current interior ID.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetInterior();

    /// <summary>
    /// Gets the player's key data.
    /// </summary>
    /// <returns>A reference to the player's key data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref PlayerKeyData GetKeyData();

    /// <summary>
    /// Gets the player's skill levels for all weapon types.
    /// </summary>
    /// <returns>A reference to the player's skill levels.</returns>
    /// <remarks>See https://open.mp/docs/scripting/resources/weaponskills for more details.</remarks>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref SkillsArray GetSkillLevels();

    /// <summary>
    /// Gets the player's aim data.
    /// </summary>
    /// <returns>A reference to the player's aim data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref PlayerAimData GetAimData();

    /// <summary>
    /// Gets the player's bullet data.
    /// </summary>
    /// <returns>A reference to the player's bullet data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref PlayerBulletData GetBulletData();

    /// <summary>
    /// Enables or disables camera targeting for the player.
    /// </summary>
    /// <param name="enable"><see langword="true" /> to enable camera targeting; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseCameraTargeting(bool enable);

    /// <summary>
    /// Checks if camera targeting is enabled for the player.
    /// </summary>
    /// <returns><see langword="true" /> if camera targeting is enabled; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool HasCameraTargeting();

    /// <summary>
    /// Removes the player from their vehicle.
    /// </summary>
    /// <param name="force"><see langword="true" /> to forcefully remove the player; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void RemoveFromVehicle(bool force);

    /// <summary>
    /// Gets the player the camera is targeting.
    /// </summary>
    /// <returns>The player the camera is targeting, or <c>null</c> if no player is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetCameraTargetPlayer();

    /// <summary>
    /// Gets the vehicle the camera is targeting.
    /// </summary>
    /// <returns>The vehicle the camera is targeting, or <c>null</c> if no vehicle is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IVehicle GetCameraTargetVehicle();

    /// <summary>
    /// Gets the object the camera is targeting.
    /// </summary>
    /// <returns>The object the camera is targeting, or <c>null</c> if no object is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IObject GetCameraTargetObject();

    /// <summary>
    /// Gets the actor the camera is targeting.
    /// </summary>
    /// <returns>The actor the camera is targeting, or <c>null</c> if no actor is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IActor GetCameraTargetActor();

    /// <summary>
    /// Gets the player the player is targeting.
    /// </summary>
    /// <returns>The player being targeted, or <c>null</c> if no player is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayer GetTargetPlayer();

    /// <summary>
    /// Gets the actor the player is targeting.
    /// </summary>
    /// <returns>The actor being targeted, or <c>null</c> if no actor is targeted.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IActor GetTargetActor();

    /// <summary>
    /// Sets whether the player should collide with remote vehicles.
    /// </summary>
    /// <param name="collide"><see langword="true" /> to enable collisions; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetRemoteVehicleCollisions(bool collide);

    /// <summary>
    /// Makes the player spectate another player.
    /// </summary>
    /// <param name="target">The player to spectate.</param>
    /// <param name="mode">The spectate mode.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SpectatePlayer(IPlayer target, PlayerSpectateMode mode);

    /// <summary>
    /// Makes the player spectate a vehicle.
    /// </summary>
    /// <param name="target">The vehicle to spectate.</param>
    /// <param name="mode">The spectate mode.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SpectateVehicle(IVehicle target, PlayerSpectateMode mode);

    /// <summary>
    /// Gets the player's spectate data.
    /// </summary>
    /// <returns>A reference to the player's spectate data.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial ref PlayerSpectateData GetSpectateData();

    /// <summary>
    /// Sends a client check request to the player.
    /// </summary>
    /// <param name="actionType">The type of action to check.</param>
    /// <param name="address">The memory address to check.</param>
    /// <param name="offset">The offset to check.</param>
    /// <param name="count">The number of bytes to check.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SendClientCheck(int actionType, int address, int offset, int count);

    /// <summary>
    /// Toggles ghost mode for the player.
    /// </summary>
    /// <param name="toggle"><see langword="true" /> to enable ghost mode; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ToggleGhostMode(bool toggle);

    /// <summary>
    /// Checks if ghost mode is enabled for the player.
    /// </summary>
    /// <returns><see langword="true" /> if ghost mode is enabled; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsGhostModeEnabled();

    /// <summary>
    /// Gets the number of default objects removed for the player.
    /// </summary>
    /// <returns>The number of default objects removed.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetDefaultObjectsRemoved();

    /// <summary>
    /// Checks if the player is about to be kicked.
    /// </summary>
    /// <returns><see langword="true" /> if the player is about to be kicked; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool GetKickStatus();

    /// <summary>
    /// Clears all tasks for the player.
    /// </summary>
    /// <param name="syncType">The synchronization type for clearing tasks.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ClearTasks(PlayerAnimationSyncType syncType);

    /// <summary>
    /// Allows or disallows the player to use weapons.
    /// </summary>
    /// <param name="allow"><see langword="true" /> to allow weapons; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AllowWeapons(bool allow);

    /// <summary>
    /// Checks if the player is allowed to use weapons.
    /// </summary>
    /// <returns><see langword="true" /> if the player is allowed to use weapons; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool AreWeaponsAllowed();

    /// <summary>
    /// Allows or disallows the player to teleport by clicking the map.
    /// </summary>
    /// <param name="allow"><see langword="true" /> to allow teleporting; otherwise, <see langword="false" />.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void AllowTeleport(bool allow);

    /// <summary>
    /// Checks if the player is allowed to teleport by clicking the map.
    /// </summary>
    /// <returns><see langword="true" /> if teleporting is allowed; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsTeleportAllowed();

    /// <summary>
    /// Checks if the player is using an official client.
    /// </summary>
    /// <returns><see langword="true" /> if the player is using an official client; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsUsingOfficialClient();

    /// <summary>
    /// Checks if the player is leaving spectator mode.
    /// </summary>
    /// <returns><see langword="true" /> if the player is leaving spectator mode; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsLeavingSpectatorMode();

    /// <summary>
    /// Sends a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool SendPacket(ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return SendPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Sends a RPC with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <returns><c>true</c> if the data was sent; otherwise, <c>false</c>.</returns>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe bool SendRPC(int id, ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                return SendRPC(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, dispatchEvents);
            }
        }
    }

    /// <summary>
    /// Broadcasts a RPC with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="skipFrom">The player to exclude.</param>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe void BroadcastRPCToStreamed(int id, ReadOnlySpan<byte> data, int channel, bool skipFrom = false)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastRPCToStreamed(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom);
            }
        }
    }

    /// <summary>
    /// Broadcasts a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <param name="skipFrom">The player to exclude.</param>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe void BroadcastPacketToStreamed(ReadOnlySpan<byte> data, int channel, bool skipFrom = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastPacketToStreamed(new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom);
            }
        }
    }

    /// <summary>
    /// Broadcasts a packet with whole bytes of data.
    /// </summary>
    /// <remarks>
    /// Sends a copy of <paramref name="data" />. Use the overload which takes a <c>SpanLite&lt;byte&gt;</c> to send a number
    /// of bits.
    /// </remarks>
    /// <param name="data">The data to send.</param>
    /// <param name="channel">The channel to use, less than 32.</param>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe void BroadcastSyncPacket(ReadOnlySpan<byte> data, int channel)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastSyncPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel);
            }
        }
    }

    [OpenMpApiFunction("getTime")]
    private unsafe partial Pair<Hours, Minutes> GetTimeNative();
}
