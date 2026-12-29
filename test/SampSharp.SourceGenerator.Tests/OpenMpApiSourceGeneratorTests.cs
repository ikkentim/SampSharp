using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
    public void forwarding_members_should_not_document_an_obligation_when_they_are_safe()
    {
        var source = """
            using SampSharp.OpenMp.Core;

            namespace TestApi;

            [OpenMpApi]
            public readonly partial struct IBase
            {
                /// <summary>Gets the identifier.</summary>
                /// <safety>The object must not have been destroyed.</safety>
                public unsafe partial int GetId();
            }

            [OpenMpApi(typeof(IBase), Lifetime = OpenMpApiLifetime.Server)]
            public readonly partial struct IDerived;
            """;

        var driver = CompilationHelper.RunGenerator(source, new OpenMpApiSourceGenerator());

        var derived = driver.GetRunResult().GeneratedTrees.Single(x => x.FilePath.Contains("IDerived")).ToString();
        Assert.Contains("Gets the identifier.", derived);
        Assert.DoesNotContain("The object must not have been destroyed.", derived);
    }

    [Fact]
    public void forwarding_members_should_compile_when_the_signature_has_pointers()
    {
        // The generated struct is not 'unsafe', so a forwarded pointer signature needs the modifier on the member.
        var source = """
            using SampSharp.OpenMp.Core;
            using SampSharp.OpenMp.Core.Api;

            namespace TestApi;

            [OpenMpApi(typeof(ILogger))]
            public readonly partial struct IDerived;
            """;

        var compilation = CompilationHelper.CreateCompilation(source);
        CSharpGeneratorDriver.Create(new OpenMpApiSourceGenerator())
            .RunGeneratorsAndUpdateCompilation(compilation, out var output, out _, TestContext.Current.CancellationToken);

        Assert.Empty(output.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(x => x.Severity == DiagnosticSeverity.Error));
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
    public Task Api_in_global_namespace_should_be_generated_without_namespace()
    {
        var source = """
            using SampSharp.OpenMp.Core;
            using SampSharp.OpenMp.Core.Api;

            [System.AttributeUsage(System.AttributeTargets.All)]
            public sealed class MarkerAttribute : System.Attribute;

            [OpenMpApi(typeof(IComponent), Library = "MyProxy")]
            public readonly partial struct IMyComponent
            {
                public static UID ComponentId => new(0x1234567890abcdef);

                [Marker]
                public int Marked() => 0;

                public partial int GetValue(int x);
            }

            [OpenMpApi(typeof(IMyComponent))]
            public readonly partial struct IDerivedComponent
            {
                public static UID ComponentId => new(0x234567890abcdef1);
            }
            """;

        var driver = CompilationHelper.RunGeneratorAndAssertCompiles(source, new OpenMpApiSourceGenerator());

        return Verify(driver);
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
}
