using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using SampSharp.SourceGenerator.Generators;
using VerifyXunit;

namespace SampSharp.SourceGenerator.Tests;

public class OpenMpApiSourceGeneratorTests : VerifyBase
{
    public OpenMpApiSourceGeneratorTests() : base() { }
    [Fact]
    public Task SimpleApi_WithPrimitiveReturnTypes_GeneratesStub()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct ITestApi
            {
                public partial int GetId();
                public partial void SetName(string name);
                public partial bool IsActive();
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiWithBaseType_GeneratesForwardingAndCastMembers()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IBase
            {
                public partial int GetId();
            }

            [OpenMpApi(typeof(IBase))]
            public readonly partial struct IDerived
            {
                public partial string GetName();
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiMarkedAsPartial_GeneratesPartialStub()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            [OpenMpApiPartial]
            public readonly partial struct IPartialApi
            {
                public partial int GetComponentType();
                public partial string GetName();
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiWithCustomLibraryAndNativeTypeName_UsesProvidedValues()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi(Library = "MyLib", NativeTypeName = "MyNativeType")]
            public readonly partial struct ICustomLib
            {
                public partial int GetValue();
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiWithRefAndOutParameters_GeneratesCorrectPInvoke()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IRefOutApi
            {
                public partial void GetValues(out int x, out int y);
                public partial void Transform(ref int value);
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiWithOverloadAttribute_AppendsSuffixToNativeName()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IOverloadApi
            {
                [OpenMpApiOverload("2")]
                public partial int GetValue(int x, int y);
                public partial int GetValue(int x);
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task ApiWithFunctionAttribute_UsesCustomFunctionName()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IFunctionApi
            {
                [OpenMpApiFunction("customFunctionName")]
                public partial int DoSomething();
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public void Function_name_and_overload_attributes_should_be_combined_in_the_native_name()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct ICombinedApi
            {
                [OpenMpApiOverload("_uid")]
                [OpenMpApiFunction("remove")]
                public partial int RemoveById(int id);
            }
            """;

        var result = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator()).GetRunResult();

        var generated = result.GeneratedTrees.Single().ToString();
        Assert.Contains("EntryPoint = \"ICombinedApi_remove_uid\"", generated);
    }

    [Fact]
    public void Types_with_the_same_name_in_different_namespaces_should_each_be_generated()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace First
            {
                [OpenMpApi]
                public readonly partial struct IThing;
            }

            namespace Second
            {
                [OpenMpApi]
                public readonly partial struct IThing;
            }
            """;

        var result = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator()).GetRunResult();

        Assert.Null(result.Results.Single().Exception);
        Assert.Equal(2, result.GeneratedTrees.Length);
    }

    [Fact]
    public void Forwarded_members_should_only_be_guarded_when_they_call_into_native_code()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IBase
            {
                public partial int Native();

                public int HandWritten()
                {
                    return 0;
                }
            }

            [OpenMpApi(typeof(IBase))]
            public readonly partial struct IDerived;
            """;

        var result = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator()).GetRunResult();

        var generated = string.Concat(result.GeneratedTrees);
        Assert.Contains("\"IDerived.Native\"", generated);
        Assert.DoesNotContain("\"IDerived.HandWritten\"", generated);
    }

    [Theory]
    [InlineData("public partial void Set(int value);", "public partial void Set(float value);")]
    [InlineData("public partial void Set(int value);", "public partial void Set(int value, int other);")]
    [InlineData("public partial void Set(int value);", "public partial void Set(ref int value);")]
    [InlineData("public partial int Get();", "[OpenMpApiFunction(\"get\")] public partial float Other();")]
    public void Conflicting_native_signatures_should_report_an_error(string first, string second)
    {
        var diagnostics = GetDiagnostics(first, second);

        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, x =>
        {
            Assert.Equal("SASH0009", x.Id);
            Assert.Equal(DiagnosticSeverity.Error, x.Severity);
        });
    }

    [Theory]
    [InlineData("public partial void Set(int value);", "[OpenMpApiOverload(\"_float\")] public partial void Set(float value);")]
    [InlineData("public partial void Set(int value);", "[OpenMpApiFunction(\"set\")] public partial void Other(int value);")]
    [InlineData("public partial void Set(ref int value);", "[OpenMpApiFunction(\"set\")] public partial void Other(out int value);")]
    public void Compatible_native_signatures_should_not_report_an_error(string first, string second)
    {
        Assert.Empty(GetDiagnostics(first, second));
    }

    [Fact]
    public void Conflicting_native_signatures_should_be_reported_across_types()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi(NativeTypeName = "IShared")]
            public readonly partial struct IFirst
            {
                public partial void Set(int value);
            }

            [OpenMpApi(NativeTypeName = "IShared")]
            public readonly partial struct ISecond
            {
                public partial void Set(float value);
            }
            """;

        var result = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator()).GetRunResult();

        Assert.Equal(2, result.Diagnostics.Length);
        Assert.All(result.Diagnostics, x => Assert.Contains("'IShared_set'", x.GetMessage()));
    }

    private static ImmutableArray<Diagnostic> GetDiagnostics(string first, string second)
    {
        var source = $$"""
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct ITestApi
            {
                {{first}}
                {{second}}
            }
            """;

        return CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator()).GetRunResult().Diagnostics;
    }
}
