using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayerPool" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtensible), typeof(IReadOnlyPool<IPlayer>), Lifetime = OpenMpApiLifetime.Server)]
public readonly partial struct IPlayerPool
{
    /// <summary>
    /// Gets a set of all available players and bots (anything in the pool).
    /// </summary>
    public partial FlatPtrHashSet<IPlayer> Entries();

    /// <summary>
    /// Gets a set of all available players only.
    /// </summary>
    public partial FlatPtrHashSet<IPlayer> Players();

    /// <summary>
    /// Gets a set of all available bots only.
    /// </summary>
    public partial FlatPtrHashSet<IPlayer> Bots();

    /// <summary>
    /// Gets a dispatcher for player spawn events.
    /// </summary>
    public partial IEventDispatcher<IPlayerSpawnEventHandler> GetPlayerSpawnDispatcher();

    /// <summary>
    /// Gets a dispatcher for player connection events.
    /// </summary>
    public partial IEventDispatcher<IPlayerConnectEventHandler> GetPlayerConnectDispatcher();

    /// <summary>
    /// Gets a dispatcher for player streaming events.
    /// </summary>
    public partial IEventDispatcher<IPlayerStreamEventHandler> GetPlayerStreamDispatcher();

    /// <summary>
    /// Gets a dispatcher for player text and command events.
    /// </summary>
    public partial IEventDispatcher<IPlayerTextEventHandler> GetPlayerTextDispatcher();

    /// <summary>
    /// Gets a dispatcher for player shooting events.
    /// </summary>
    public partial IEventDispatcher<IPlayerShotEventHandler> GetPlayerShotDispatcher();

    /// <summary>
    /// Gets a dispatcher for player data change events.
    /// </summary>
    public partial IEventDispatcher<IPlayerChangeEventHandler> GetPlayerChangeDispatcher();

    /// <summary>
    /// Gets a dispatcher for player damage and death events.
    /// </summary>
    public partial IEventDispatcher<IPlayerDamageEventHandler> GetPlayerDamageDispatcher();

    /// <summary>
    /// Gets a dispatcher for player clicking events.
    /// </summary>
    public partial IEventDispatcher<IPlayerClickEventHandler> GetPlayerClickDispatcher();

    /// <summary>
    /// Gets a dispatcher for player client check response events.
    /// </summary>
    public partial IEventDispatcher<IPlayerCheckEventHandler> GetPlayerCheckDispatcher();

    /// <summary>
    /// Gets a dispatcher for player update events.
    /// </summary>
    public partial IEventDispatcher<IPlayerUpdateEventHandler> GetPlayerUpdateDispatcher();

    /// <summary>
    /// Gets a dispatcher for player pool events.
    /// </summary>
    public partial IEventDispatcher<IPoolEventHandler<IPlayer>> GetPoolEventDispatcher();

    /// <summary>
    /// Checks if a name is taken by any player, excluding a specific player.
    /// </summary>
    /// <param name="name">The name to check.</param>
    /// <param name="skip">The player to exclude from the check.</param>
    /// <returns><c>true</c> if the name is taken; otherwise, <c>false</c>.</returns>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe partial bool IsNameTaken(string name, IPlayer skip);

    /// <summary>
    /// Checks if a name is taken by any player.
    /// </summary>
    /// <param name="name">The name to check.</param>
    /// <returns><c>true</c> if the name is taken; otherwise, <c>false</c>.</returns>
    public bool IsNameTaken(string name)
    {
        unsafe
        {
            return IsNameTaken(name, default);
        }
    }

    /// <summary>
    /// Sends a client message to all players.
    /// </summary>
    /// <param name="colour">The colour of the message.</param>
    /// <param name="message">The message to send.</param>
    public partial void SendClientMessageToAll(ref Colour colour, string message);

    /// <summary>
    /// Sends a chat message to all players.
    /// </summary>
    /// <param name="from">The player sending the message.</param>
    /// <param name="message">The message to send.</param>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe partial void SendChatMessageToAll(IPlayer from, string message);

    /// <summary>
    /// Sends a game text message to all players.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="time">The duration to display the message.</param>
    /// <param name="style">The style of the message.</param>
    public partial void SendGameTextToAll(string message, [MarshalUsing(typeof(MillisecondsMarshaller))] TimeSpan time, int style);

    /// <summary>
    /// Hides a game text message for all players.
    /// </summary>
    /// <param name="style">The style of the message to hide.</param>
    /// <remarks>open.mp has 16 game text styles (0 to 15). Other styles are ignored.</remarks>
    public void HideGameTextForAll(int style)
    {
        if (!OpenMpLimits.IsGameTextStyle(style))
        {
            return;
        }

        unsafe
        {
            HideGameTextForAllUnchecked(style);
        }
    }

    [OpenMpApiFunction("hideGameTextForAll")]
    private unsafe partial void HideGameTextForAllUnchecked(int style);

    /// <summary>
    /// Sends a death message to all players.
    /// </summary>
    /// <param name="killer">The player who killed.</param>
    /// <param name="killee">The player who was killed.</param>
    /// <param name="weapon">The weapon used.</param>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe partial void SendDeathMessageToAll(IPlayer killer, IPlayer killee, int weapon);

    /// <summary>
    /// Sends an empty death message to all players.
    /// </summary>
    public partial void SendEmptyDeathMessageToAll();

    /// <summary>
    /// Creates an explosion for all players.
    /// </summary>
    /// <param name="vec">The position of the explosion.</param>
    /// <param name="type">The type of explosion.</param>
    /// <param name="radius">The radius of the explosion.</param>
    public partial void CreateExplosionForAll(Vector3 vec, int type, float radius);

    /// <summary>
    /// Requests a new player with the given network parameters.
    /// </summary>
    /// <param name="netData">The network data for the player.</param>
    /// <param name="parms">The request parameters.</param>
    /// <returns>A tuple containing the result of the connection and the player instance.</returns>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe (NewConnectionResult, IPlayer) RequestPlayer(ref PeerNetworkData netData, ref PeerRequestParams parms)
    {
        unsafe
        {
            var result = RequestPlayerNative(ref netData, ref parms);
            return result;
        }
    }

    /// <summary>
    /// Broadcasts a packet to all players.
    /// </summary>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use.</param>
    /// <param name="skipFrom">The player to exclude from the broadcast.</param>
    /// <param name="dispatchEvents">Whether to dispatch packet-related events.</param>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe partial void BroadcastPacket(SpanLite<byte> data, int channel, IPlayer skipFrom = default, bool dispatchEvents = true);

    /// <summary>
    /// Broadcasts an RPC to all players.
    /// </summary>
    /// <param name="id">The RPC ID.</param>
    /// <param name="data">The data span with the length in bits.</param>
    /// <param name="channel">The channel to use.</param>
    /// <param name="skipFrom">The player to exclude from the broadcast.</param>
    /// <param name="dispatchEvents">Whether to dispatch RPC-related events.</param>
    /// <safety>The handles and pointers which are passed in must refer to objects which open.mp has not destroyed.</safety>
    public unsafe partial void BroadcastRPC(int id, SpanLite<byte> data, int channel, IPlayer skipFrom = default, bool dispatchEvents = true);

    /// <summary>
    /// Checks if a player name is valid.
    /// </summary>
    /// <param name="name">The name to validate.</param>
    /// <returns><c>true</c> if the name is valid; otherwise, <c>false</c>.</returns>
    public partial bool IsNameValid(string name);

    /// <summary>
    /// Allows or disallows the use of a specific character in player names.
    /// </summary>
    /// <param name="character">The character to allow or disallow.</param>
    /// <param name="allow">Whether to allow the character.</param>
    public partial void AllowNickNameCharacter(char character, bool allow);

    /// <summary>
    /// Checks if a specific character is allowed in player names.
    /// </summary>
    /// <param name="character">The character to check.</param>
    /// <returns><c>true</c> if the character is allowed; otherwise, <c>false</c>.</returns>
    public partial bool IsNickNameCharacterAllowed(char character);

    /// <summary>
    /// Gets the default colour assigned to a player ID when they first connect.
    /// </summary>
    /// <param name="pid">The player ID.</param>
    /// <returns>The default colour.</returns>
    public partial Colour GetDefaultColour(int pid);

    /// <summary>
    /// Converts this instance to a read-only player pool.
    /// </summary>
    /// <returns>A read-only player pool.</returns>
    public IReadOnlyPool<IPlayer> AsPool()
    {
        return (IReadOnlyPool<IPlayer>)this;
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
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    public void BroadcastPacket(ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel, default, dispatchEvents);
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
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe void BroadcastPacket(ReadOnlySpan<byte> data, int channel, IPlayer skipFrom, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastPacket(new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom, dispatchEvents);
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
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    public void BroadcastRPC(int id, ReadOnlySpan<byte> data, int channel, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastRPC(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, default, dispatchEvents);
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
    /// <param name="dispatchEvents">Whether to dispatch events.</param>
    /// <safety>The players which are passed in, and the player the method is called on, must not have been destroyed by
    /// open.mp.</safety>
    public unsafe void BroadcastRPC(int id, ReadOnlySpan<byte> data, int channel, IPlayer skipFrom, bool dispatchEvents = true)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)channel, 32u, nameof(channel));

        var buffer = data.ToArray();
        unsafe
        {
            fixed (byte* pointer = buffer)
            {
                BroadcastRPC(id, new SpanLite<byte>(pointer, buffer.Length * 8), channel, skipFrom, dispatchEvents);
            }
        }
    }

    [OpenMpApiFunction("requestPlayer")]
    private unsafe partial Pair<NewConnectionResult, IPlayer> RequestPlayerNative(ref PeerNetworkData netData, ref PeerRequestParams parms);
}
