using System.Runtime.InteropServices.Marshalling;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="ICore" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(ILogger))]
public readonly partial struct ICore
{
    /// <summary>
    /// Gets the version of the open.mp server.
    /// </summary>
    /// <returns>The version of the open.mp server package.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial SemanticVersion GetVersion();

    /// <summary>
    /// Get the version of the NetworkBitStream class the core was built with.
    /// </summary>
    /// <returns>The version of the NetworkBitStream class.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial int GetNetworkBitStreamVersion();

    /// <summary>
    /// Gets the player pool
    /// </summary>
    /// <returns>The player pool.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IPlayerPool GetPlayers();

    /// <summary>
    /// Gets the core event dispatcher.
    /// </summary>
    /// <returns>The core event dispatcher.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IEventDispatcher<ICoreEventHandler> GetEventDispatcher();

    /// <summary>
    /// Gets the server configuration.
    /// </summary>
    /// <returns>The server configuration.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial IConfig GetConfig();

    /// <summary>
    /// Gets a list of available networks.
    /// </summary>
    /// <returns>A list of available networks.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial FlatPtrHashSet<INetwork> GetNetworks();

    /// <summary>
    /// Gets the tick count.
    /// </summary>
    /// <returns>The tick count.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint GetTickCount();

    /// <summary>
    /// Sets the server gravity.
    /// </summary>
    /// <param name="gravity">The server gravity.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetGravity(float gravity);

    /// <summary>
    /// Gets the server gravity.
    /// </summary>
    /// <returns>The server gravity.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial float GetGravity();

    /// <summary>
    /// Sets the server weather.
    /// </summary>
    /// <param name="weather">The server weather.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWeather(int weather);

    /// <summary>
    /// Sets the server world time.
    /// </summary>
    /// <param name="time">The world time, truncated to whole hours on the native side.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetWorldTime([MarshalUsing(typeof(HoursMarshaller))] TimeSpan time);

    /// <summary>
    /// Toggles server stunt bonuses.
    /// </summary>
    /// <param name="enable"><see langword="true" /> if stunt bonuses should be enabled.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseStuntBonuses(bool enable);

    /// <summary>
    /// Sets string data during runtime.
    /// </summary>
    /// <param name="type">The type of the data.</param>
    /// <param name="data">The data value.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetData(SettableCoreDataType type, string data);

    /// <summary>
    /// Sets the sleep value for each main thread update cycle.
    /// </summary>
    /// <param name="value">The sleep duration.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetThreadSleep(Microseconds value);

    /// <summary>
    /// Toggle dynamic ticks instead of static duration sleep.
    /// </summary>
    /// <param name="enable"><see langword="true" /> if dynamic ticks should be enabled.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void UseDynTicks(bool enable);

    /// <summary>
    /// Clear all entities that vanish on GM exit.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ResetAll();

    /// <summary>
    /// Create all entities that appear on GM start.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ReloadAll();

    /// <summary>
    /// Get the name of a weapon.
    /// </summary>
    /// <param name="weapon">The weapon.</param>
    /// <returns>The name of the weapon.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetWeaponName(PlayerWeapon weapon);

    /// <summary>
    /// Attempt to connect a new bot to the server.
    /// </summary>
    /// <param name="name">The bot name (player name).</param>
    /// <param name="script">The bot script to execute.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void ConnectBot(string name, string script);

    /// <summary>
    /// Gets the ticks per second.
    /// </summary>
    /// <returns>Ticks per second.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial uint TickRate();

    /// <summary>
    /// Gets the version hash of the open.mp server.
    /// </summary>
    /// <returns>The version hash.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial string GetVersionHash();
}