using System.Numerics;
using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using SampSharp.OpenMp.Core;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

/// <summary>
/// Reads back values which the server stores itself. Values which only change once a client reports them are not tested
/// here: health, armour, angle, position, velocity, interior, special action, camera position and weapon data. An NPC never reports
/// these back reliably. Each test uses its own NPC.
/// </summary>
public class PlayerValueTests : TestBase, IAsyncLifetime
{
    private Npc _npc = null!;
    private Player _sut = null!;

    public async ValueTask InitializeAsync()
    {
        await TaskHelper.SwitchToMainThread();

        (_npc, _sut) = TestNpcs.Create(Services);
    }

    public async ValueTask DisposeAsync()
    {
        await TaskHelper.SwitchToMainThread();
        _npc.DestroyEntity();

        // The server frees the NPC and its name on its next tick.
        await Task.Delay(20);
        await TaskHelper.SwitchToMainThread();
    }

    [Fact] public void VirtualWorld_should_roundtrip() { _sut.VirtualWorld = 7; _sut.VirtualWorld.ShouldBe(7); }
    [Fact] public void Team_should_roundtrip() { _sut.Team = 4; _sut.Team.ShouldBe(4); }
    [Fact] public void Score_should_roundtrip() { _sut.Score = 99; _sut.Score.ShouldBe(99); }
    [Fact] public void Skin_should_roundtrip() { _sut.Skin = 23; _sut.Skin.ShouldBe(23); }
    [Fact] public void Color_should_roundtrip() { _sut.Color = new Color(12, 34, 56, 78); _sut.Color.ShouldBe(new Color(12, 34, 56, 78)); }
    [Fact] public void DrunkLevel_should_roundtrip() { _sut.DrunkLevel = 3000; _sut.DrunkLevel.ShouldBe(3000); }
    [Fact] public void WantedLevel_should_roundtrip() { _sut.WantedLevel = 5; _sut.WantedLevel.ShouldBe(5); }
    [Fact] public void FightStyle_should_roundtrip() { _sut.FightStyle = FightStyle.Boxing; _sut.FightStyle.ShouldBe(FightStyle.Boxing); }
    [Fact] public void Gravity_should_roundtrip() { _sut.Gravity = 0.004f; _sut.Gravity.ShouldBe(0.004f); }
    [Fact] public void Weather_should_roundtrip() { _sut.Weather = 8; _sut.Weather.ShouldBe(8); }
    [Fact] public void IsGhostModeEnabled_should_roundtrip() { _sut.IsGhostModeEnabled = true; _sut.IsGhostModeEnabled.ShouldBeTrue(); }
    [Fact] public void AreWeaponsAllowed_should_roundtrip() { _sut.AreWeaponsAllowed = false; _sut.AreWeaponsAllowed.ShouldBeFalse(); }
    [Fact] public void IsTeleportAllowed_should_roundtrip() { _sut.IsTeleportAllowed = true; _sut.IsTeleportAllowed.ShouldBeTrue(); }
    [Fact] public void HasWidescreen_should_roundtrip() { _sut.HasWidescreen = true; _sut.HasWidescreen.ShouldBeTrue(); }
    [Fact] public void WorldBounds_should_roundtrip() { _sut.WorldBounds = new Vector4(100, -100, 50, -50); _sut.WorldBounds.ShouldBe(new Vector4(100, -100, 50, -50)); }

    [Fact]
    public void Money_should_add_up()
    {
        _sut.Money = 100;
        _sut.GiveMoney(25);
        _sut.Money.ShouldBe(125);

        _sut.ResetMoney();
        _sut.Money.ShouldBe(0);
    }

    [Fact]
    public void Time_should_roundtrip()
    {
        _sut.SetTime(13, 37);

        _sut.GetTime(out var hour, out var minutes);

        hour.ShouldBe(13);
        minutes.ShouldBe(37);
    }
}
