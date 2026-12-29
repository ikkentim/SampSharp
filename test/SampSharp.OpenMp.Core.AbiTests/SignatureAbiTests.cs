using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.AbiTests;

/// <summary>
/// Compares every P/Invoke declaration with the signature of the export it calls. The component describes its exports in
/// the format of src/sampsharp-component/abi-tests/signature.hpp.
/// </summary>
public class SignatureAbiTests
{
    private const BindingFlags AllDeclared = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static |
                                             BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private static readonly Dictionary<string, MethodInfo[]> _imports = typeof(IPlayer).Assembly.GetTypes()
        .SelectMany(t => t.GetMethods(AllDeclared))
        .Where(m => m.Attributes.HasFlag(MethodAttributes.PinvokeImpl))
        .Select(m => (Method: m, Import: m.GetCustomAttribute<DllImportAttribute>()!))
        .Where(x => x.Import.Value == "SampSharp")
        .GroupBy(x => x.Import.EntryPoint!, x => x.Method)
        .ToDictionary(g => g.Key, g => g.ToArray());

    public static TheoryData<string> EntryPoints => [.. _imports.Keys.Order(StringComparer.Ordinal)];

    [Fact]
    public void Declarations_should_be_found()
    {
        // Guards against the theory silently passing because the reflection stopped finding anything.
        _imports.Count.ShouldBeGreaterThan(700);
    }

    [Theory]
    [MemberData(nameof(EntryPoints))]
    public void Declaration_should_match_the_export(string entryPoint)
    {
        var library = NativeLibrary.Load("SampSharp", typeof(SignatureAbiTests).Assembly, null);

        NativeLibrary.TryGetExport(library, entryPoint, out _).ShouldBeTrue($"The component does not export {entryPoint}.");
        NativeLibrary.TryGetExport(library, $"AbiSig_{entryPoint}", out var describe)
            .ShouldBeTrue($"{entryPoint} has no description. Add ABI_SIGNATURE({entryPoint}) next to the export.");

        string[] native;
        unsafe
        {
            native = Marshal.PtrToStringUTF8(((delegate* unmanaged[Cdecl]<nint>)describe)())!.Split(' ');
        }

        foreach (var method in _imports[entryPoint])
        {
            var managed = new[] { Describe(method.ReturnParameter) }
                .Concat(method.GetParameters().Select(Describe))
                .ToArray();

            var matches = managed.Length == native.Length && managed.Zip(native).All(x => IsCompatible(x.First, x.Second));

            matches.ShouldBeTrue(
                $"{method.DeclaringType!.Name}.{method.Name} declares '{string.Join(' ', managed)}', " +
                $"the component exports '{string.Join(' ', native)}'.");
        }
    }

    // "n" is a pointer sized integer in C#, which the component may see as a pointer, a 64-bit integer or a struct
    // wrapping one. An integer may also stand for a struct of the same size; a float never does.
    private static bool IsCompatible(string managed, string native)
    {
        if (managed == native)
        {
            return true;
        }

        // A bool is a single byte which holds 0 or 1.
        if (native == "b1" && managed is "u1" or "i1")
        {
            return true;
        }

        if (managed == "n")
        {
            return native == "p" || native[0] is 'i' or 'u' or 's' && native[1..] == IntPtr.Size.ToString();
        }

        // Signed and unsigned integers of the same width are passed alike.
        return managed[0] is 'i' or 'u' or 'b' && native[0] is 'i' or 'u' or 's' && managed[1..] == native[1..];
    }

    private static string Describe(ParameterInfo parameter)
    {
        var type = parameter.ParameterType;

        if (type == typeof(bool))
        {
            var marshalAs = parameter.GetCustomAttribute<MarshalAsAttribute>()?.Value;

            // Without marshalling directive a bool is passed as a 4 byte Win32 BOOL.
            return marshalAs is UnmanagedType.I1 or UnmanagedType.U1 ? "b1" : "b4";
        }

        // Without marshalling directive a char is passed as a single ANSI byte.
        if (type == typeof(char) && parameter.GetCustomAttribute<MarshalAsAttribute>() is null)
        {
            return "i1";
        }

        return Describe(type);
    }

    private static string Describe(Type type)
    {
        if (type == typeof(void))
        {
            return "v";
        }

        if (type == typeof(nint) || type == typeof(nuint))
        {
            return "n";
        }

        if (type.IsByRef || type.IsPointer || type.IsFunctionPointer || !type.IsValueType)
        {
            return "p";
        }

        if (type.IsEnum)
        {
            return Describe(Enum.GetUnderlyingType(type));
        }

        if (type.IsPrimitive)
        {
            var kind = type == typeof(float) || type == typeof(double) ? "f"
                : type == typeof(bool) ? "b"
                : type == typeof(byte) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) ? "u"
                : "i";

            return $"{kind}{SizeOf(type)}";
        }

        // A struct with a single field is passed like that field.
        var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        return fields.Length == 1 && fields[0].FieldType != type ? Describe(fields[0].FieldType) : $"s{SizeOf(type)}";
    }

    private static int SizeOf(Type type)
    {
        return (int)typeof(Unsafe).GetMethod(nameof(Unsafe.SizeOf))!.MakeGenericMethod(type).Invoke(null, null)!;
    }
}
