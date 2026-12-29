using SampSharp.Analyzer.Analyzers;
using Shouldly;
using Xunit;

namespace SampSharp.Analyzer.Tests;

public class Sash0010ApiStructMethodMustBeUnsafeAnalyzerTests
{
    [Fact]
    public async Task Sash0010_should_report_when_partial_method_is_not_unsafe()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                public partial int GetValue();
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(1);
    }

    [Fact]
    public async Task Sash0010_should_report_when_attribute_is_on_another_part()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                
            }

            public readonly partial struct MyApi
            {
                public partial void Reset();
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(1);
    }

    [Fact]
    public async Task Sash0010_should_not_report_when_method_is_unsafe()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                public unsafe partial int GetValue();
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(0);
    }

    [Fact]
    public async Task Sash0010_should_not_report_a_size_parameter_of_a_server_lifetime_struct()
    {
        const string source = """
            using SampSharp.OpenMp.Core;
            using SampSharp.OpenMp.Core.Std;

            [OpenMpApi(Lifetime = OpenMpApiLifetime.Server)]
            public readonly partial struct MyApi
            {
                public partial bool Remove(Size index);
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(0);
    }

    [Fact]
    public async Task Sash0010_should_not_report_when_method_is_static()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                public static partial int GetValue();
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(0);
    }

    [Fact]
    public async Task Sash0010_should_not_report_when_method_is_not_partial()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                public int GetValue() => 0;
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(0);
    }

    [Fact]
    public async Task Sash0010_should_not_report_when_struct_is_not_an_api_struct()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            public readonly partial struct MyApi
            {
                public partial int GetValue();
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(0);
    }

    [Theory]
    [InlineData("public partial int GetValue(int index);", 0)]
    [InlineData("public partial MyHandle Create();", 0)]
    [InlineData("public partial void Destroy(MyHandle handle);", 1)]
    [InlineData("public partial void Destroy(MyArguments arguments);", 1)]
    [InlineData("public partial void Destroy(nint handle);", 1)]
    public async Task Sash0010_should_only_report_handles_and_pointers_on_server_lifetime_structs(string member, int expected)
    {
        var source = $$"""
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyHandle;

            public readonly struct MyArguments
            {
                public readonly MyHandle Handle;
            }

            [OpenMpApi(Lifetime = OpenMpApiLifetime.Server)]
            public readonly partial struct MyApi
            {
                {{member}}
            }
            """;

        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), source);

        diags.Count(d => d.Id == AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id).ShouldBe(expected);
    }
}
