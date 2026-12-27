using System.Globalization;
using System.Numerics;
using System.Reflection;
using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.RobinHood;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Describes the values which arrive in C#. Mirrors the rules in src/sampsharp-component/abi-tests/arguments.hpp.
/// </summary>
internal static class ExpectedValues
{
    private const uint IntegerSeed = 0xF1E2D3C4;
    private const long TimeSeed = 0x0102030405060700;

    public static string Expected(Type type, int index, bool flag)
    {
        if (type.IsByRef)
        {
            type = type.GetElementType()!;
        }

        if (type == typeof(bool))
        {
            return flag.ToString();
        }

        if (type.IsEnum)
        {
            return (index + 2).ToString(CultureInfo.InvariantCulture);
        }

        if (type == typeof(int))
        {
            return Number(unchecked((int)(IntegerSeed - (uint)index)));
        }

        if (type == typeof(uint))
        {
            return Number(IntegerSeed - (uint)index);
        }

        if (type == typeof(ushort))
        {
            return Number(unchecked((ushort)(IntegerSeed - (uint)index)));
        }

        if (type == typeof(byte))
        {
            return Number(unchecked((byte)(IntegerSeed - (uint)index)));
        }

        if (type == typeof(float))
        {
            return Number(index + 0.5f);
        }

        if (type == typeof(string))
        {
            return $"abi-é-{index}";
        }

        if (type == typeof(Vector3))
        {
            return Vector(index);
        }

        if (type == typeof(Microseconds) || type == typeof(TimePoint))
        {
            return $"{{_value={Number(TimeSeed + index)}}}";
        }

        if (type == typeof(FlatHashSetStringView))
        {
            return "[abi-command]";
        }

        if (type == typeof(ConsoleCommandSenderData))
        {
            return $"{{Sender={(int)ConsoleCommandSender.Player},_handle={Address(index)}}}";
        }

        if (type == typeof(PlayerBulletData))
        {
            return $"{{origin={Vector(1)},hitPos={Vector(2)},offset={Vector(3)},weapon=193,hitType=2,hitID=54210}}";
        }

        if (type == typeof(ObjectAttachmentSlotData))
        {
            return $"{{Model={Number(unchecked((int)IntegerSeed))},Bone={Number(unchecked((int)(IntegerSeed - 1)))}," +
                   $"Offset={Vector(1)},Rotation={Vector(2)},Scale={Vector(3)},Colour1={{R=1,G=2,B=3,A=4}}," +
                   "Colour2={R=5,G=6,B=7,A=8}}";
        }

        if (type == typeof(UnoccupiedVehicleUpdate))
        {
            return $"{{seat=193,position={Vector(1)},velocity={Vector(2)}}}";
        }

        if (IsHandle(type))
        {
            return Address(index);
        }

        throw new NotSupportedException($"No expected value for {type}");
    }

    public static string Describe(object? value)
    {
        switch (value)
        {
            case null:
                return "null";
            case bool b:
                return b.ToString();
            case string s:
                return s;
            case Enum e:
                return Convert.ToInt64(e, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            case nint pointer:
                return $"@{pointer:X}";
            case Vector3 v:
                return $"<{Number(v.X)};{Number(v.Y)};{Number(v.Z)}>";
            case FlatHashSetStringView set:
                return $"[{string.Join(',', set)}]";
            case IFormattable number when value.GetType().IsPrimitive:
                return Number(number);
        }

        var type = value.GetType();

        if (IsHandle(type))
        {
            return Describe(type.GetProperty("Handle")!.GetValue(value));
        }

        var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .OrderBy(f => f.MetadataToken)
            .Select(f => $"{f.Name}={Describe(f.GetValue(value))}");

        return $"{{{string.Join(',', fields)}}}";
    }

    private static bool IsHandle(Type type)
    {
        return type.GetProperty("Handle")?.PropertyType == typeof(nint);
    }

    private static string Number(IFormattable value)
    {
        return value.ToString(null, CultureInfo.InvariantCulture);
    }

    private static string Address(int index)
    {
        return Describe((nint)(0x11223340 + (index * 0x100)));
    }

    private static string Vector(int index)
    {
        var start = index * 10;
        return Describe(new Vector3(start + 1.25f, start + 2.5f, start + 3.75f));
    }
}
