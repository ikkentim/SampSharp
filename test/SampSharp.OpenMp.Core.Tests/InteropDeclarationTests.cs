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

    [Fact]
    public void Externs_sharing_an_entry_point_should_have_the_same_signature()
    {
        // Two different signatures for one export means one of them calls the native function with the wrong arguments.
        var offenders = Methods
            .Where(m => m.Attributes.HasFlag(MethodAttributes.PinvokeImpl))
            .GroupBy(m => m.GetCustomAttribute<DllImportAttribute>()!.EntryPoint)
            .Where(g => g.Select(Signature).Distinct().Count() > 1)
            .Select(g => $"{g.Key}: {string.Join(" / ", g.Select(Signature).Distinct())}");

        offenders.ShouldBeEmpty();

        static string Signature(MethodInfo method)
        {
            return $"{method.ReturnType.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})";
        }
    }

    [Fact]
    public void Handles_should_not_be_returned_by_ref()
    {
        // A native "return *this" is the handle itself; a ref return would read the handle out of the object.
        var offenders = Methods
            .Where(m => m.ReturnType.IsByRef && typeof(IUnmanagedInterface).IsAssignableFrom(m.ReturnType.GetElementType()))
            .Select(m => $"{m.DeclaringType!.Name}.{m.Name}");

        offenders.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(typeof(IPlayerObjectData), "IPlayerObjectData_beginEditing", typeof(IObject))]
    [InlineData(typeof(IPlayerObjectData), "IPlayerObjectData_beginEditing_player", typeof(IPlayerObject))]
    [InlineData(typeof(IExtensible), "IExtensible_removeExtension", typeof(IExtension))]
    [InlineData(typeof(IExtensible), "IExtensible_removeExtension_uid", typeof(UID))]
    public void Overloads_should_call_their_own_native_export(Type type, string entryPoint, Type argument)
    {
        var arguments = type.GetMethods(AllDeclared)
            .Where(m => m.GetCustomAttribute<DllImportAttribute>()?.EntryPoint == entryPoint)
            .Select(m => m.GetParameters()[1].ParameterType);

        arguments.ShouldBe([argument]);
    }

    [Theory]
    [InlineData(typeof(WeaponSlots), 13 * 8)]
    [InlineData(typeof(SkillsArray), 11 * 2)]
    [InlineData(typeof(VehicleModelsArray), 212)]
    public void Array_structs_should_match_the_native_size(Type type, int size)
    {
        Marshal.SizeOf(type).ShouldBe(size);
    }

    [Fact]
    public void CarriagesArray_should_hold_three_pointers()
    {
        Marshal.SizeOf<CarriagesArray>().ShouldBe(3 * IntPtr.Size);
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
    public void Array_structs_should_read_every_element_from_native_memory()
    {
        unsafe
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
}
