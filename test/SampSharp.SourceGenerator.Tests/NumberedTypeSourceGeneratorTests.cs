using SampSharp.SourceGenerator.Generators;
using VerifyXunit;

namespace SampSharp.SourceGenerator.Tests;

public class NumberedTypeSourceGeneratorTests : VerifyBase
{
    public NumberedTypeSourceGeneratorTests() : base() { }
    [Fact]
    public void Numbered_type_should_keep_var_for_array_of_predefined_type()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestNs;

            [NumberedTypeGenerator(nameof(Size), 24)]
            public readonly struct MyString16
            {
                private const int Size = 16;

                public MyString16(int value) { var bytes = new byte[Size]; Value = bytes.Length; }

                public readonly int Value;
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new NumberedTypeSourceGenerator());

        var generated = Assert.Single(driver.GetRunResult().GeneratedTrees).ToString();
        Assert.Contains("var bytes", generated);
    }

    [Fact]
    public Task SingleAttribute_GeneratesNumberedStruct()
    {
        var source = """
            using SampSharp.OpenMp.Core;
            using System.Runtime.InteropServices;

            namespace TestNs;

            [NumberedTypeGenerator(nameof(Size), 32)]
            [StructLayout(LayoutKind.Explicit)]
            public readonly struct MyString16
            {
                private const int Size = 16;

                public MyString16(int value) { Value = value; }

                public readonly int Value;
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new NumberedTypeSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task MultipleAttributes_GeneratesMultipleNumberedStructs()
    {
        var source = """
            using SampSharp.OpenMp.Core;
            using System.Runtime.InteropServices;

            namespace TestNs;

            [NumberedTypeGenerator(nameof(Size), 24)]
            [NumberedTypeGenerator(nameof(Size), 32)]
            [StructLayout(LayoutKind.Explicit)]
            public readonly struct MyString16
            {
                private const int Size = 16;

                public MyString16(int value) { Value = value; }

                public readonly int Value;
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new NumberedTypeSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task Numbered_type_in_global_namespace_should_be_generated_without_namespace()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            [System.AttributeUsage(System.AttributeTargets.All)]
            public sealed class MarkerAttribute : System.Attribute;

            /// <summary>A numbered string.</summary>
            [NumberedTypeGenerator(nameof(Size), 24)]
            public readonly struct MyString16
            {
                private const int Size = 16;

                public MyString16(int value) { Value = value; }

                [Marker]
                public readonly int Value;
            }
            """;

        var driver = CompilationHelper.RunGeneratorAndAssertCompiles(source, new NumberedTypeSourceGenerator());

        return Verify(driver);
    }
}
