using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.OpenMp.Core;
using Shouldly;

namespace TestMode.Entities.ApiTests;

/// <summary>
/// Records the events which the server raises, together with the arguments as bound to the handler parameters.
/// </summary>
public class EventRecorder : ISystem
{
    private static readonly List<(string Name, object?[] Arguments)> _events = [];

    public static void Clear()
    {
        _events.Clear();
    }

    public static int Count(string name, object subject)
    {
        return _events.Count(x => x.Name == name && Equals(x.Arguments[0], subject));
    }

    /// <summary>
    /// Waits until an event is raised of which the first argument is <paramref name="subject" />. Returns on the main
    /// thread.
    /// </summary>
    public static async Task<object?[]> WaitFor(string name, object subject, Func<object?[], bool>? match = null)
    {
        var timeout = DateTime.UtcNow.AddSeconds(15);

        while (true)
        {
            await TaskHelper.SwitchToMainThread();

            var found = _events.FirstOrDefault(x => x.Name == name && Equals(x.Arguments[0], subject) && (match?.Invoke(x.Arguments) ?? true));
            if (found.Name != null)
            {
                return found.Arguments;
            }

            DateTime.UtcNow.ShouldBeLessThan(timeout,
                $"{name} was not raised. Raised: {string.Join(", ", _events.Select(x => x.Name))}");

            await Task.Delay(20);
        }
    }

    private static void Record(string name, params object?[] arguments)
    {
        _events.Add((name, arguments));
    }

    [Event]
    public void OnIncomingConnection(Player player, string ipAddress, ushort port) => Record(nameof(OnIncomingConnection), player, ipAddress, port);

    [Event]
    public void OnPlayerConnect(Player player) => Record(nameof(OnPlayerConnect), player);

    [Event]
    public void OnPlayerClientInit(Player player) => Record(nameof(OnPlayerClientInit), player);

    [Event]
    public void OnPlayerDisconnect(Player player, DisconnectReason reason) => Record(nameof(OnPlayerDisconnect), player, reason);

    [Event]
    public void OnPlayerSpawn(Player player) => Record(nameof(OnPlayerSpawn), player);

    [Event]
    public void OnPlayerStateChange(Player player, PlayerState newState, PlayerState oldState) => Record(nameof(OnPlayerStateChange), player, newState, oldState);

    [Event]
    public void OnPlayerScoreChange(Player player, int score) => Record(nameof(OnPlayerScoreChange), player, score);

    [Event]
    public void OnPlayerNameChange(Player player, string oldName) => Record(nameof(OnPlayerNameChange), player, oldName);

    [Event]
    public void OnPlayerDeath(Player player, Player killer, int reason) => Record(nameof(OnPlayerDeath), player, killer, reason);

    [Event]
    public void OnPlayerEnterCheckpoint(Player player) => Record(nameof(OnPlayerEnterCheckpoint), player);

    [Event]
    public void OnPlayerLeaveCheckpoint(Player player) => Record(nameof(OnPlayerLeaveCheckpoint), player);

    [Event]
    public void OnPlayerEnterRaceCheckpoint(Player player) => Record(nameof(OnPlayerEnterRaceCheckpoint), player);

    [Event]
    public void OnPlayerLeaveRaceCheckpoint(Player player) => Record(nameof(OnPlayerLeaveRaceCheckpoint), player);

    [Event]
    public void OnPlayerEnterGangZone(Player player, GangZone zone) => Record(nameof(OnPlayerEnterGangZone), player, zone);

    [Event]
    public void OnPlayerLeaveGangZone(Player player, GangZone zone) => Record(nameof(OnPlayerLeaveGangZone), player, zone);

    [Event]
    public void OnPlayerEnterPlayerGangZone(Player player, PlayerGangZone zone) => Record(nameof(OnPlayerEnterPlayerGangZone), player, zone);

    [Event]
    public void OnPlayerLeavePlayerGangZone(Player player, PlayerGangZone zone) => Record(nameof(OnPlayerLeavePlayerGangZone), player, zone);

    [Event]
    public void OnPlayerEnterVehicle(Player player, Vehicle vehicle, bool passenger) => Record(nameof(OnPlayerEnterVehicle), player, vehicle, passenger);

    [Event]
    public void OnPlayerExitVehicle(Player player, Vehicle vehicle) => Record(nameof(OnPlayerExitVehicle), player, vehicle);

    [Event]
    public void OnVehicleStreamIn(Vehicle vehicle, Player player) => Record(nameof(OnVehicleStreamIn), vehicle, player);

    [Event]
    public void OnVehicleSpawn(Vehicle vehicle) => Record(nameof(OnVehicleSpawn), vehicle);

    [Event]
    public void OnActorStreamIn(Actor actor, Player forPlayer) => Record(nameof(OnActorStreamIn), actor, forPlayer);

    [Event]
    public void OnObjectMoved(GlobalObject obj) => Record(nameof(OnObjectMoved), obj);

    [Event]
    public void OnPlayerObjectMoved(Player player, PlayerObject obj) => Record(nameof(OnPlayerObjectMoved), player, obj);

    [Event]
    public void OnNPCCreate(Npc npc) => Record(nameof(OnNPCCreate), npc);

    [Event]
    public void OnNPCDestroy(Npc npc) => Record(nameof(OnNPCDestroy), npc);

    [Event]
    public void OnNPCSpawn(Npc npc) => Record(nameof(OnNPCSpawn), npc);

    [Event]
    public void OnNPCRespawn(Npc npc) => Record(nameof(OnNPCRespawn), npc);

    [Event]
    public void OnNPCDeath(Npc npc, Player killer, int reason) => Record(nameof(OnNPCDeath), npc, killer, reason);

    [Event]
    public void OnNPCFinishMove(Npc npc) => Record(nameof(OnNPCFinishMove), npc);

    [Event]
    public void OnConsoleText(string command, string args, ConsoleCommandSender sender) => Record(nameof(OnConsoleText), command, args, sender);
}
