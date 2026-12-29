using SampSharp.Analyzer.Analyzers;
using Shouldly;
using Xunit;

namespace SampSharp.CodeFixes.Tests;

public class Sash0010MakeMethodUnsafeCodeFixProviderTests
{
    [Fact]
    public async Task Sash0010_fix_should_add_unsafe_before_partial()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                /// <summary>Gets the value.</summary>
                public partial int GetValue();
            }
            """;

        var fixedSource = await CodeFixTestHelper.ApplyFixAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(),
            new Sash0010MakeMethodUnsafeCodeFixProvider(),
            source);

        fixedSource.ShouldBe(source.Replace("public partial int GetValue();", "public unsafe partial int GetValue();"));
    }

    [Fact]
    public async Task Sash0010_fix_should_keep_trivia_without_other_modifiers()
    {
        const string source = """
            using SampSharp.OpenMp.Core;

            [OpenMpApi]
            public readonly partial struct MyApi
            {
                /// <summary>Gets the value.</summary>
                partial void Reset();
            }
            """;

        var fixedSource = await CodeFixTestHelper.ApplyFixAsync(
            new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(),
            new Sash0010MakeMethodUnsafeCodeFixProvider(),
            source);

        fixedSource.ShouldBe(source.Replace("partial void Reset();", "unsafe partial void Reset();"));
    }
}
