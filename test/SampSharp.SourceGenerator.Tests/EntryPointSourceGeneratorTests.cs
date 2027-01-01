using SampSharp.SourceGenerator.Generators;
using VerifyXunit;

namespace SampSharp.SourceGenerator.Tests;

public class EntryPointSourceGeneratorTests : VerifyBase
{
    public EntryPointSourceGeneratorTests() : base() { }
    [Fact]
    public Task SimpleStartupClass_GeneratesEntryPoint()
    {
        var source = """
            namespace MyGame;

            public class MyStartup : global::SampSharp.OpenMp.Core.IStartup
            {
                public void Initialize(global::SampSharp.OpenMp.Core.IStartupContext context) { }
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new EntryPointSourceGenerator());

        return Verify(driver);
    }

    [Fact]
    public Task NestedNamespaceStartupClass_GeneratesEntryPoint()
    {
        var source = """
            namespace My.Game.Server;

            public class Startup : global::SampSharp.OpenMp.Core.IStartup
            {
                public void Initialize(global::SampSharp.OpenMp.Core.IStartupContext context) { }
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new EntryPointSourceGenerator());

        return Verify(driver);
    }

    [Theory]
    [InlineData("public class Outer { public class Startup : IStartup { public void Initialize(IStartupContext context) { } } }", "global::MyGame.Outer.Startup")]
    [InlineData("public partial class Startup : IStartup { } public partial class Startup : System.IDisposable { public void Initialize(IStartupContext context) { } public void Dispose() { } }", "global::MyGame.Startup")]
    [InlineData("public abstract class Base : IStartup { public abstract void Initialize(IStartupContext context); } public class Startup : Base { public override void Initialize(IStartupContext context) { } }", "global::MyGame.Startup")]
    public void entry_point_should_be_generated_once_for_the_startup_class(string declarations, string expectedType)
    {
        var source = "namespace MyGame; using SampSharp.OpenMp.Core; " + declarations;

        var result = CompilationHelper.RunGenerator(source, new EntryPointSourceGenerator()).GetRunResult().Results.Single();

        Assert.Null(result.Exception);
        var generated = Assert.Single(result.GeneratedSources).SourceText.ToString();
        Assert.Contains($"private static readonly {expectedType} _startup", generated);
    }

    [Fact]
    public Task NonStartupClass_ProducesNoOutput()
    {
        var source = """
            namespace MyGame;

            public class NotAStartup
            {
                public void Initialize() { }
            }
            """;

        var driver = CompilationHelper.RunGenerator(source, new EntryPointSourceGenerator());

        return Verify(driver);
    }
}
