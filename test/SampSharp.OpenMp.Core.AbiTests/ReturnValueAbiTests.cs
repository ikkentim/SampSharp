using System.Numerics;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std;
using SampSharp.OpenMp.Core.Std.Chrono;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Calls the exports of src/sampsharp-component/abi-tests/returns.cpp, with the same return types as the P/Invoke
/// declarations of the library.
/// </summary>
public class ReturnValueAbiTests
{
    [Fact]
    public void Colour_should_be_returned()
    {
        var colour = AbiReturn_Colour();

        (colour.R, colour.G, colour.B, colour.A).ShouldBe(((byte)1, (byte)2, (byte)3, (byte)4));
    }

    [Fact]
    public void Vector2_should_be_returned()
    {
        AbiReturn_Vector2().ShouldBe(new Vector2(1.5f, -2.5f));
    }

    [Fact]
    public void Int_pair_should_be_returned()
    {
        var pair = AbiReturn_IntPair();

        (pair.First, pair.Second).ShouldBe((-1, 0x12345678));
    }

    [Fact]
    public void Seconds_should_be_returned()
    {
        SecondsMarshaller.NativeToManaged.ConvertToManaged(AbiReturn_Seconds()).TotalSeconds.ShouldBe(0x123456789L);
    }

    [Fact]
    public void Weapon_slot_should_be_returned()
    {
        var slot = AbiReturn_WeaponSlot();

        ((int)slot.Id, slot.Ammo).ShouldBe((24, 0x12345678));
    }

    [Fact]
    public void Hours_and_minutes_should_be_returned()
    {
        var pair = AbiReturn_HoursMinutes();

        ((TimeSpan)pair.First).TotalHours.ShouldBe(13);
        ((TimeSpan)pair.Second).TotalMinutes.ShouldBe(37);
    }

    [Fact]
    public void Size_pair_should_be_returned()
    {
        var pair = AbiReturn_SizePair();

        (pair.First.ToInt32(), pair.Second.ToInt32()).ShouldBe((3, 2000));
    }

    [Fact]
    public unsafe void New_connection_should_be_returned()
    {
        var pair = AbiReturn_NewConnection();
        var player = pair.Second;

        pair.First.ShouldBe(NewConnectionResult.BadName);
        (*(nint*)&player).ShouldBe(0x11223340);
    }

    [Fact]
    public void Bool_and_string_should_be_returned()
    {
        var pair = AbiReturn_BoolString();

        ((bool)pair.First).ShouldBeTrue();
        pair.Second.ToString().ShouldBe("abi");
    }

    [Fact]
    public void Vehicle_params_should_be_returned()
    {
        var parameters = AbiReturn_VehicleParams();

        (parameters.engine, parameters.lights, parameters.windowBackRight).ShouldBe(((sbyte)1, (sbyte)-1, (sbyte)0));
    }

    [Fact]
    public void Vehicle_spawn_data_should_be_returned()
    {
        var data = AbiReturn_VehicleSpawnData();

        (data.modelID, data.position, data.interior).ShouldBe((411, new Vector3(1, 2, 3), 6));
    }

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Colour AbiReturn_Colour();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Vector2 AbiReturn_Vector2();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Pair<int, int> AbiReturn_IntPair();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Seconds AbiReturn_Seconds();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern WeaponSlotData AbiReturn_WeaponSlot();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Pair<Hours, Minutes> AbiReturn_HoursMinutes();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Pair<Size, Size> AbiReturn_SizePair();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Pair<NewConnectionResult, IPlayer> AbiReturn_NewConnection();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern Pair<BlittableBoolean, StringView> AbiReturn_BoolString();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern VehicleParams AbiReturn_VehicleParams();

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl)]
    private static extern VehicleSpawnData AbiReturn_VehicleSpawnData();
}
