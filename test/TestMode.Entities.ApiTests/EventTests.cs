using System.Numerics;
using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.OpenMp.Core;
using Shouldly;
using Xunit;
using NPCMoveType = SampSharp.OpenMp.Core.Api.NPCMoveType;

namespace TestMode.Entities.ApiTests;

/// <summary>
/// Tests events which the server raises without input of a game client. Each test uses its own NPC, so changes to it do
/// not affect other tests.
/// </summary>
public class EventTests : TestBase, IAsyncLifetime
{
    private static readonly Vector3 Start = new(0, 0, 10);
    private static readonly Vector3 Away = new(200, 200, 10);

    private readonly List<Component> _created = [];
    private Npc _npc = null!;

    private Player _player = null!;
    private Player _connected = null!;

    private IWorldService World => Services.GetRequiredService<IWorldService>();

    public async ValueTask InitializeAsync()
    {
        await TaskHelper.SwitchToMainThread();
        EventRecorder.Clear();

        (_npc, _player) = TestNpcs.Create(Services);
        _connected = _player;

        _npc.Spawn();
        await WaitForState(PlayerState.OnFoot);
        _npc.Position = Start;
    }

    public async ValueTask DisposeAsync()
    {
        await TaskHelper.SwitchToMainThread();

        foreach (var component in _created.Where(x => x.IsComponentAlive))
        {
            component.DestroyEntity();
        }

        if (_npc.IsComponentAlive)
        {
            _npc.DestroyEntity();
        }

        await EventRecorder.WaitFor("OnPlayerDisconnect", _connected);
    }

    [Fact]
    public async Task OnPlayerConnect_should_be_raised_for_new_npc()
    {
        var incoming = await EventRecorder.WaitFor("OnIncomingConnection", _player);
        await EventRecorder.WaitFor("OnPlayerConnect", _player);
        await EventRecorder.WaitFor("OnPlayerClientInit", _player);
        await EventRecorder.WaitFor("OnNPCCreate", _npc);

        incoming[1].ShouldBe("127.0.0.1");
        incoming[2].ShouldBeOfType<ushort>().ShouldBeGreaterThan((ushort)0);
    }

    [Fact]
    public async Task OnPlayerDisconnect_should_be_raised_when_npc_is_destroyed()
    {
        _npc.DestroyEntity();

        var args = await EventRecorder.WaitFor("OnPlayerDisconnect", _player);
        await EventRecorder.WaitFor("OnNPCDestroy", _npc);

        args[1].ShouldBe(DisconnectReason.Left);

        // The server raises its own destroy event later, which must not be passed on a second time.
        await Task.Delay(100);
        await TaskHelper.SwitchToMainThread();
        EventRecorder.Count("OnNPCDestroy", _npc).ShouldBe(1);
    }

    [Fact]
    public async Task OnPlayerSpawn_should_be_raised_when_npc_spawns()
    {
        await EventRecorder.WaitFor("OnPlayerSpawn", _player);
        await EventRecorder.WaitFor("OnNPCSpawn", _npc);
        var args = await EventRecorder.WaitFor("OnPlayerStateChange", _player, x => (PlayerState)x[1]! == PlayerState.OnFoot);

        args[2].ShouldBe(PlayerState.Spawned);
    }

    [Fact]
    public async Task OnPlayerScoreChange_should_pass_new_score()
    {
        _player.Score = 1234;

        var args = await EventRecorder.WaitFor("OnPlayerScoreChange", _player);

        args[1].ShouldBe(1234);
    }

    [Fact]
    public async Task OnPlayerNameChange_should_pass_old_name()
    {
        var oldName = _player.Name;

        _player.SetName("events_renamed");
        var args = await EventRecorder.WaitFor("OnPlayerNameChange", _player);

        args[1].ShouldBe(oldName);
        _player.Name.ShouldBe("events_renamed");
    }

    [Fact]
    public async Task Checkpoint_events_should_follow_player_position()
    {
        _player.SetCheckpoint(Start, 5);
        await EventRecorder.WaitFor("OnPlayerEnterCheckpoint", _player);
        _player.InCheckpoint.ShouldBeTrue();

        _npc.Position = Away;
        await EventRecorder.WaitFor("OnPlayerLeaveCheckpoint", _player);
        _player.InCheckpoint.ShouldBeFalse();
    }

    [Fact]
    public async Task Race_checkpoint_events_should_follow_player_position()
    {
        _player.SetRaceCheckpoint(CheckpointType.Normal, Start, Away, 5);
        await EventRecorder.WaitFor("OnPlayerEnterRaceCheckpoint", _player);
        _player.InRaceCheckpoint.ShouldBeTrue();

        _npc.Position = Away;
        await EventRecorder.WaitFor("OnPlayerLeaveRaceCheckpoint", _player);
        _player.InRaceCheckpoint.ShouldBeFalse();
    }

    [Fact]
    public async Task Gang_zone_events_should_follow_player_position()
    {
        _npc.Position = Away;
        var zone = Create(World.CreateGangZone(new Vector2(-50, -50), new Vector2(50, 50)));
        World.UseGangZoneCheck(zone, true);
        zone.Show(_player);

        _npc.Position = Start;
        var entered = await EventRecorder.WaitFor("OnPlayerEnterGangZone", _player);
        entered[1].ShouldBe(zone);

        _npc.Position = Away;
        var left = await EventRecorder.WaitFor("OnPlayerLeaveGangZone", _player);
        left[1].ShouldBe(zone);
    }

    [Fact]
    public async Task Player_gang_zone_events_should_follow_player_position()
    {
        _npc.Position = Away;
        var zone = Create(World.CreatePlayerGangZone(_player, new Vector2(-50, -50), new Vector2(50, 50)));
        World.UseGangZoneCheck(zone, true);
        zone.Show();

        _npc.Position = Start;
        var entered = await EventRecorder.WaitFor("OnPlayerEnterPlayerGangZone", _player);
        entered[1].ShouldBe(zone);

        _npc.Position = Away;
        var left = await EventRecorder.WaitFor("OnPlayerLeavePlayerGangZone", _player);
        left[1].ShouldBe(zone);
    }

    [Fact]
    public async Task OnPlayerStateChange_should_be_raised_when_put_in_vehicle()
    {
        var vehicle = CreateVehicle();

        unsafe
        {
            _npc.PutInVehicle(vehicle, 0);
        }
        await WaitForState(PlayerState.Driving);
        await EventRecorder.WaitFor("OnVehicleStreamIn", vehicle, x => Equals(x[1], _player));

        EventRecorder.Clear();
        _npc.RemoveFromVehicle();
        await WaitForState(PlayerState.OnFoot);
    }

    [Theory]
    [InlineData(0, false, PlayerState.Driving)]
    [InlineData(1, true, PlayerState.Passenger)]
    public async Task Enter_and_exit_vehicle_events_should_be_raised(byte seat, bool passenger, PlayerState state)
    {
        var vehicle = CreateVehicle();

        // The server ignores entering a vehicle which is not streamed in for the NPC.
        await EventRecorder.WaitFor("OnVehicleStreamIn", vehicle, x => Equals(x[1], _player));

        unsafe
        {
            _npc.EnterVehicle(vehicle, seat, NPCMoveType.Sprint);
        }
        var entered = await EventRecorder.WaitFor("OnPlayerEnterVehicle", _player);
        await WaitForState(state);

        entered[1].ShouldBe(vehicle);
        entered[2].ShouldBe(passenger);

        _npc.ExitVehicle();
        var exited = await EventRecorder.WaitFor("OnPlayerExitVehicle", _player);
        await WaitForState(PlayerState.OnFoot);

        exited[1].ShouldBe(vehicle);
    }

    [Fact]
    public async Task OnVehicleSpawn_should_be_raised_on_respawn()
    {
        var vehicle = CreateVehicle();
        EventRecorder.Clear();

        vehicle.Respawn();

        await EventRecorder.WaitFor("OnVehicleSpawn", vehicle);
    }

    [Fact]
    public async Task Death_events_should_pass_killer_and_reason()
    {
        _npc.Kill(Player, 24);

        var player = await EventRecorder.WaitFor("OnPlayerDeath", _player);
        var npc = await EventRecorder.WaitFor("OnNPCDeath", _npc);

        player[1].ShouldBe(Player);
        player[2].ShouldBe(24);
        npc[1].ShouldBe(Player);
        npc[2].ShouldBe(24);

        _npc.Respawn();
        await EventRecorder.WaitFor("OnNPCRespawn", _npc);
    }

    [Fact]
    public async Task OnNPCFinishMove_should_be_raised_when_destination_is_reached()
    {
        var destination = Start + new Vector3(3, 0, 0);

        _npc.MoveTo(destination, NPCMoveType.Sprint).ShouldBeTrue();
        await EventRecorder.WaitFor("OnNPCFinishMove", _npc);

        Vector3.Distance(_npc.Position, destination).ShouldBeLessThan(1.5f);
    }

    [Fact]
    public async Task OnActorStreamIn_should_be_raised_for_nearby_actor()
    {
        var actor = Create(World.CreateActor(1, Start, 0));

        await EventRecorder.WaitFor("OnActorStreamIn", actor, x => Equals(x[1], _player));
    }

    [Fact]
    public async Task OnObjectMoved_should_be_raised_when_object_arrives()
    {
        var obj = Create(World.CreateObject(400, Start, Vector3.Zero));
        var destination = Start + new Vector3(0, 0, 1);

        obj.Move(destination, 10);
        await EventRecorder.WaitFor("OnObjectMoved", obj);

        obj.Position.ShouldBe(destination);
    }

    [Fact]
    public async Task OnPlayerObjectMoved_should_be_raised_when_object_arrives()
    {
        var obj = Create(World.CreatePlayerObject(_player, 400, Start, Vector3.Zero));

        obj.Move(Start + new Vector3(0, 0, 1), 10);
        var args = await EventRecorder.WaitFor("OnPlayerObjectMoved", _player);

        args[1].ShouldBe(obj);
    }

    [Fact]
    public async Task OnConsoleText_should_split_command_and_arguments()
    {
        Services.GetRequiredService<IServerService>().SendRconCommand("apitest first second");

        var args = await EventRecorder.WaitFor("OnConsoleText", "apitest");

        args[1].ShouldBe("first second");
        args[2].ShouldBeOfType<ConsoleCommandSender>().IsConsole.ShouldBeTrue();
    }

    [Fact]
    public void CreateNpc_should_add_the_component_which_events_receive()
    {
        var components = Services.GetRequiredService<IEntityManager>().GetComponents<Npc>();

        components.Count(x => x.Id == _npc.Id).ShouldBe(1);
        EventRecorder.Count("OnNPCCreate", _npc).ShouldBe(1);
    }

    [Fact]
    public async Task CreateNpc_should_set_parent_before_OnNPCCreate_is_raised()
    {
        var entities = Services.GetRequiredService<IEntityManager>();
        var parent = EntityId.NewEntityId();

        var npc = Create(World.CreateNpc("child", parent));

        var created = await EventRecorder.WaitFor("OnNPCCreate", npc);
        created[1].ShouldBe(parent);
        entities.GetParent(npc.Entity).ShouldBe(parent);
        entities.GetComponents<Component>(npc.Entity).ShouldHaveSingleItem().ShouldBe(npc);
    }

    [Fact]
    public async Task Ban_should_disconnect_player()
    {
        _player.Ban("Test reason");

        var npc = _npc;

        var args = await EventRecorder.WaitFor("OnPlayerDisconnect", _player);
        await EventRecorder.WaitFor("OnNPCDestroy", npc);

        // The server reports a banned NPC as having left.
        args[1].ShouldBe(DisconnectReason.Left);
        npc.IsComponentAlive.ShouldBeFalse();
        EventRecorder.Count("OnNPCDestroy", npc).ShouldBe(1);
    }

    private Vehicle CreateVehicle()
    {
        return Create(World.CreateVehicle(VehicleModelType.Landstalker, Start + new Vector3(4, 0, 0), 0, 1, 1));
    }

    private T Create<T>(T component) where T : Component
    {
        _created.Add(component);
        return component;
    }

    private Task WaitForState(PlayerState state)
    {
        return EventRecorder.WaitFor("OnPlayerStateChange", _player ?? throw new InvalidOperationException(), x => (PlayerState)x[1]! == state);
    }
}
