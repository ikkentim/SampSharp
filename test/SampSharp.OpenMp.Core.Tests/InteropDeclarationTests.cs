using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class InteropDeclarationTests
{
    private const BindingFlags AllDeclared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static |
                                             BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private static IEnumerable<MethodInfo> Methods => typeof(IPlayer).Assembly.GetTypes().SelectMany(t => t.GetMethods(AllDeclared));

    [Fact]
    public void Ref_returns_should_not_contain_managed_references()
    {
        // A ref return points into unmanaged memory; a reference field in it would be read as a garbage object reference.
        var isReferenceOrContainsReferences = typeof(RuntimeHelpers).GetMethod(nameof(RuntimeHelpers.IsReferenceOrContainsReferences))!;

        var offenders = Methods
            .Where(m => m.ReturnType.IsByRef && m.ReturnType.GetElementType() is { IsValueType: true, ContainsGenericParameters: false })
            .Where(m => (bool)isReferenceOrContainsReferences.MakeGenericMethod(m.ReturnType.GetElementType()!).Invoke(null, null)!)
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}");

        offenders.ShouldBeEmpty();
    }

    [Fact]
    public void Native_bool_returns_should_be_marshalled_as_a_single_byte()
    {
        // C++ bool is one byte; the default marshalling of bool reads a 4 byte Win32 BOOL.
        var offenders = Methods
            .Where(m => m.Attributes.HasFlag(MethodAttributes.PinvokeImpl) && m.ReturnType == typeof(bool))
            .Where(m => m.ReturnParameter.GetCustomAttribute<MarshalAsAttribute>()?.Value is not (UnmanagedType.I1 or UnmanagedType.U1))
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}");

        offenders.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(WeaponSlots), 13 * 8)]
    [InlineData(typeof(SkillsArray), 11 * 2)]
    [InlineData(typeof(VehicleModelsArray), 212)]
    [InlineData(typeof(CarriagesArray), 3 * 8)]
    public void Array_structs_should_match_the_native_size(Type type, int size)
    {
        Marshal.SizeOf(type).ShouldBe(size);
    }

    [Fact]
    public void WeaponSlots_should_round_trip_slot_data()
    {
        var data = new WeaponSlotData[WeaponSlots.MAX_WEAPON_SLOTS];
        data[2] = new WeaponSlotData(24, 500);
        data[12] = new WeaponSlotData(46, 1);

        var result = new WeaponSlots(data).Data.ToArray();

        result.ShouldBe(data);
    }

    [Fact]
    public unsafe void Array_structs_should_read_every_element_from_native_memory()
    {
        // both ways a native pointer is read: mapped directly (ref return) and copied by the marshaller
        var memory = stackalloc byte[212];
        for (var i = 0; i < 212; i++)
        {
            memory[i] = (byte)i;
        }

        var models = new ReadOnlySpan<byte>(memory, 212).ToArray();
        Unsafe.AsRef<VehicleModelsArray>(memory).Values.ToArray().ShouldBe(models);
        Marshal.PtrToStructure<VehicleModelsArray>((nint)memory).Values.ToArray().ShouldBe(models);

        var skills = new ReadOnlySpan<ushort>(memory, 11).ToArray();
        Unsafe.AsRef<SkillsArray>(memory).Values.ToArray().ShouldBe(skills);
        Marshal.PtrToStructure<SkillsArray>((nint)memory).Values.ToArray().ShouldBe(skills);

        var carriages = new ReadOnlySpan<IVehicle>(memory, 3).ToArray();
        Unsafe.AsRef<CarriagesArray>(memory).Values.ToArray().ShouldBe(carriages);
        Marshal.PtrToStructure<CarriagesArray>((nint)memory).Values.ToArray().ShouldBe(carriages);

        var slots = new ReadOnlySpan<WeaponSlotData>(memory, 13).ToArray();
        Unsafe.AsRef<WeaponSlots>(memory).Data.ToArray().ShouldBe(slots);
        Marshal.PtrToStructure<WeaponSlots>((nint)memory).Data.ToArray().ShouldBe(slots);
    }
}
