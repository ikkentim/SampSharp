using System.Numerics;
using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

public class HudComponent : Component
{
    public PlayerTextDraw? TextDraw { get; set; }
    public string? OwnerName { get; set; }
    public string? TextOnDestroying { get; set; }
}

public class ComponentEventSystem : ISystem
{
    public static List<Vehicle> AddedVehicles { get; } = [];
    public static List<(Vehicle Vehicle, VehicleModelType Model)> DestroyingVehicles { get; } = [];

    [Event]
    public void OnComponentAdded(HudComponent hud, Player owner, IWorldService world)
    {
        hud.TextDraw = world.CreatePlayerTextDraw(owner, Vector2.One, "hud");
        hud.TextDraw.Show();
    }

    [Event]
    public void OnComponentDestroying(HudComponent hud, Player owner)
    {
        hud.OwnerName = owner.Name;

        // The text draw is a child entity of the player, which is destroyed first when the player disconnects.
        if (hud.TextDraw)
        {
            hud.TextOnDestroying = hud.TextDraw!.Text;
            hud.TextDraw.DestroyEntity();
        }
    }

    [Event]
    public void OnComponentAdded(Vehicle vehicle) => AddedVehicles.Add(vehicle);

    [Event]
    public void OnComponentDestroying(Vehicle vehicle) => DestroyingVehicles.Add((vehicle, vehicle.Model));
}

public class ComponentEventTests : TestBase
{
    [Fact]
    public void Component_events_should_allow_a_component_to_show_and_hide_a_textdraw()
    {
        var hud = Player.AddComponent<HudComponent>();

        var textDraw = hud.TextDraw.ShouldNotBeNull();
        textDraw.IsComponentAlive.ShouldBeTrue();

        hud.Destroy();

        hud.OwnerName.ShouldBe(Player.Name);
        hud.TextOnDestroying.ShouldBe("hud");
        textDraw.IsComponentAlive.ShouldBeFalse();
    }

    [Fact]
    public async Task OnComponentDestroying_should_be_raised_when_the_owner_disconnects()
    {
        await TaskHelper.SwitchToMainThread();
        var (npc, player) = TestNpcs.Create(Services);
        var name = player.Name;
        var hud = player.AddComponent<HudComponent>();
        var textDraw = hud.TextDraw.ShouldNotBeNull();

        npc.DestroyEntity();
        await EventRecorder.WaitFor("OnPlayerDisconnect", player);

        hud.IsComponentAlive.ShouldBeFalse();
        hud.OwnerName.ShouldBe(name);
        textDraw.IsComponentAlive.ShouldBeFalse();
    }

    [Fact]
    public void Component_events_should_be_raised_for_built_in_components()
    {
        var vehicle = Services.GetRequiredService<IWorldService>()
            .CreateVehicle(VehicleModelType.Landstalker, new Vector3(0, 0, 10), 0, 0, 0);

        ComponentEventSystem.AddedVehicles.ShouldContain(vehicle);

        vehicle.DestroyEntity();

        ComponentEventSystem.DestroyingVehicles.ShouldContain((vehicle, VehicleModelType.Landstalker));
    }

    [Fact]
    public void OnComponentDestroying_should_not_be_raised_when_the_server_destructs_the_object()
    {
        var vehicle = Services.GetRequiredService<IWorldService>()
            .CreateVehicle(VehicleModelType.Landstalker, new Vector3(0, 0, 10), 0, 0, 0);
        var vehicles = Services.GetRequiredService<SampSharpEnvironment>().Components.QueryComponent<IVehiclesComponent>();

        // As another server component would, without SampSharp knowing about it beforehand.
        unsafe
        {
            vehicles.AsPool().Release(vehicle.Id);
        }

        vehicle.IsComponentAlive.ShouldBeFalse();
        ComponentEventSystem.DestroyingVehicles.ShouldNotContain(x => ReferenceEquals(x.Vehicle, vehicle));
    }
}
