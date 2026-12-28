using Microsoft.CodeAnalysis;
using SampSharp.Analyzer;
using SampSharp.Analyzer.Analyzers;
using Shouldly;
using Xunit;

namespace SampSharp.Analyzer.Tests;

public class Sash0009ConflictingNativeSignaturesAnalyzerTests
{
    [Theory]
    [InlineData("public partial void Set(int value);", "public partial void Set(float value);")]
    [InlineData("public partial void Set(int value);", "public partial void Set(int value, int other);")]
    [InlineData("public partial void Set(int value);", "public partial void Set(ref int value);")]
    [InlineData("public partial int Get();", "[OpenMpApiFunction(\"get\")] public partial float Other();")]
    public async Task Sash0009_should_report_each_method_with_a_conflicting_native_signature(string first, string second)
    {
        var diags = await GetDiagnosticsAsync(Api(first, second));

        diags.Count.ShouldBe(2);
        diags.ShouldAllBe(x => x.Severity == DiagnosticSeverity.Error);
    }

    [Theory]
    [InlineData("public partial void Set(int value);", "[OpenMpApiOverload(\"_float\")] public partial void Set(float value);")]
    [InlineData("public partial void Set(int value);", "[OpenMpApiFunction(\"set\")] public partial void Other(int value);")]
    [InlineData("public partial void Set(ref int value);", "[OpenMpApiFunction(\"set\")] public partial void Other(out int value);")]
    [InlineData("public partial void Set(string value);", "[OpenMpApiFunction(\"set\")] public partial void Other(string? value);")]
    public async Task Sash0009_should_not_report_compatible_native_signatures(string first, string second)
    {
        var diags = await GetDiagnosticsAsync(Api(first, second));

        diags.ShouldBeEmpty();
    }

    [Fact]
    public async Task Sash0009_should_report_conflicts_across_types()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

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

        var diags = await GetDiagnosticsAsync(source);

        diags.Count.ShouldBe(2);
        diags.ShouldAllBe(x => x.GetMessage().Contains("'IShared_set'"));
    }

    private static string Api(string first, string second)
    {
        return $$"""
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct ITestApi
            {
                {{first}}
                {{second}}
            }
            """;
    }

    private static async Task<List<Diagnostic>> GetDiagnosticsAsync(string source)
    {
        var diags = await AnalyzerTestHelper.GetDiagnosticsAsync(new Sash0009ConflictingNativeSignaturesAnalyzer(), source);

        // an analyzer which threw reports AD0001 instead of its own diagnostic
        diags.ShouldNotContain(x => x.Id == "AD0001");

        return diags.Where(x => x.Id == AnalyzerIds.Sash0009ConflictingNativeSignatures.Id).ToList();
    }
}
