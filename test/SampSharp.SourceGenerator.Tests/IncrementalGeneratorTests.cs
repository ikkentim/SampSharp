using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SampSharp.SourceGenerator.Generators;

namespace SampSharp.SourceGenerator.Tests;

public class IncrementalGeneratorTests
{
    // Covers the parts of the models: forwarding and cast members, generics, documentation, marshalled parameters and
    // interface members.
    private const string ApiSource = """
        using SampSharp.OpenMp.Core;

        namespace TestApi;

        [OpenMpApi]
        public readonly partial struct IBase
        {
            /// <summary>Gets the ID.</summary>
            public partial int GetId();

            public T Echo<T>(T value) where T : unmanaged => value;
        }

        [OpenMpApi(typeof(IBase))]
        public readonly partial struct IMiddle
        {
            public partial void SetName(string name);
            public partial ref int GetCounter();
        }

        [OpenMpApi(typeof(IMiddle))]
        public readonly partial struct IDerived
        {
            /// <summary>Gets the name.</summary>
            [OpenMpApiOverload("_ex")]
            public partial string GetName(out bool isDefault);
        }

        [OpenMpApi]
        public readonly partial struct IGeneric<T> where T : unmanaged
        {
            public partial int Count();
        }
        """;

    private const string EventSource = """
        using SampSharp.OpenMp.Core;

        namespace TestEvents;

        public interface IBaseEvents<T>
        {
            void OnBaseEvent(T value);
        }

        [OpenMpEventHandler]
        public partial interface IMyEventHandler : IBaseEvents<int>
        {
            bool OnSomeEvent(int id, string name);
        }
        """;

    private const string NumberedSource = """
        using SampSharp.OpenMp.Core;

        namespace TestNumbered;

        /// <summary>A numbered string.</summary>
        [NumberedTypeGenerator(nameof(Size), 24)]
        [NumberedTypeGenerator(nameof(Size), 32)]
        public readonly struct MyString16
        {
            private const int Size = 16;

            public MyString16(int value) { Value = value; }

            public readonly int Value;
        }
        """;

    private const string EntryPointSource = """
        namespace MyGame;

        public class MyStartup : global::SampSharp.OpenMp.Core.IStartup
        {
            public void Initialize(global::SampSharp.OpenMp.Core.IStartupContext context) { }
        }
        """;

    public static TheoryData<string> Generators => new() { "api", "events", "numbered", "entrypoint" };

    [Theory]
    [MemberData(nameof(Generators))]
    public void Generator_should_reuse_cached_output_after_unrelated_edit(string kind)
    {
        var (generator, source, trackingName) = Create(kind);
        var compilation = CompilationHelper.CreateCompilation(source);
        var driver = CreateDriver(generator).RunGenerators(compilation, TestContext.Current.CancellationToken);

        var edited = compilation.AddSyntaxTrees(
            CSharpSyntaxTree.ParseText("public class Unrelated { }", cancellationToken: TestContext.Current.CancellationToken));
        var result = driver.RunGenerators(edited, TestContext.Current.CancellationToken).GetRunResult().Results.Single();

        Assert.NotEmpty(result.GeneratedSources);
        Assert.All(GetModelReasons(result, trackingName), AssertReused);
        Assert.All(GetOutputReasons(result), x => Assert.Equal(IncrementalStepRunReason.Cached, x));
    }

    [Theory]
    [MemberData(nameof(Generators))]
    public void Generator_should_reuse_cached_output_after_edit_in_the_same_file(string kind)
    {
        var (generator, source, trackingName) = Create(kind);
        var compilation = CompilationHelper.CreateCompilation(source);
        var driver = CreateDriver(generator).RunGenerators(compilation, TestContext.Current.CancellationToken);

        var edited = Replace(compilation, source, source + "\npublic class Unrelated { }");
        var result = driver.RunGenerators(edited, TestContext.Current.CancellationToken).GetRunResult().Results.Single();

        Assert.All(GetModelReasons(result, trackingName), AssertReused);
        Assert.All(GetOutputReasons(result), x => Assert.Equal(IncrementalStepRunReason.Cached, x));
    }

    [Theory]
    [InlineData("api", "SetName(string name)", "SetName(string newName)")]
    [InlineData("events", "OnSomeEvent(int id,", "OnSomeEvent(int playerId,")]
    [InlineData("numbered", "Value = value;", "Value = value + 1;")]
    [InlineData("entrypoint", "class MyStartup", "class OtherStartup")]
    public void Generator_should_regenerate_output_after_related_edit(string kind, string oldText, string newText)
    {
        var (generator, source, trackingName) = Create(kind);
        var compilation = CompilationHelper.CreateCompilation(source);
        var driver = CreateDriver(generator).RunGenerators(compilation, TestContext.Current.CancellationToken);

        var edited = Replace(compilation, source, source.Replace(oldText, newText));
        var result = driver.RunGenerators(edited, TestContext.Current.CancellationToken).GetRunResult().Results.Single();

        Assert.Contains(IncrementalStepRunReason.Modified, GetModelReasons(result, trackingName));
        Assert.Contains(IncrementalStepRunReason.Modified, GetOutputReasons(result));
    }

    private static (IIncrementalGenerator generator, string source, string trackingName) Create(string kind)
    {
        return kind switch
        {
            "api" => (new OpenMpApiSourceGenerator(), ApiSource, OpenMpApiSourceGenerator.TrackingName),
            "events" => (new OpenMpEventHandlerSourceGenerator(), EventSource, OpenMpEventHandlerSourceGenerator.TrackingName),
            "numbered" => (new NumberedTypeSourceGenerator(), NumberedSource, NumberedTypeSourceGenerator.TrackingName),
            "entrypoint" => (new EntryPointSourceGenerator(), EntryPointSource, EntryPointSourceGenerator.TrackingName),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
    }

    private static GeneratorDriver CreateDriver(IIncrementalGenerator generator)
    {
        return CSharpGeneratorDriver.Create(
            [generator.AsSourceGenerator()],
            driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true));
    }

    private static CSharpCompilation Replace(CSharpCompilation compilation, string oldSource, string newSource)
    {
        Assert.NotEqual(oldSource, newSource);

        var tree = compilation.SyntaxTrees.Single();
        return compilation.ReplaceSyntaxTree(tree, CSharpSyntaxTree.ParseText(newSource));
    }

    private static IEnumerable<IncrementalStepRunReason> GetModelReasons(GeneratorRunResult result, string trackingName)
    {
        return result.TrackedSteps[trackingName].SelectMany(x => x.Outputs).Select(x => x.Reason);
    }

    private static IEnumerable<IncrementalStepRunReason> GetOutputReasons(GeneratorRunResult result)
    {
        return result.TrackedOutputSteps.SelectMany(x => x.Value).SelectMany(x => x.Outputs).Select(x => x.Reason);
    }

    private static void AssertReused(IncrementalStepRunReason reason)
    {
        Assert.True(reason is IncrementalStepRunReason.Cached or IncrementalStepRunReason.Unchanged, $"Model was {reason}");
    }
}
