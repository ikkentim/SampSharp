using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.OpenMp.Core;
using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace TestMode.Entities.ApiTests;

public class ExtensionTests : TestBase
{
    private ICore Core => Services.GetRequiredService<SampSharpEnvironment>().Core;

    [Fact]
    public void Dispose_should_remove_extension_from_extensible()
    {
        var sut = new TestExtension();
        Core.AddExtension(sut);

        sut.Dispose();

        Core.TryGetExtension<TestExtension>().ShouldBeNull();
        sut.CleanupCount.ShouldBe(1);
    }

    [Fact]
    public void Dispose_should_not_clean_up_twice_when_called_from_cleanup()
    {
        var sut = new TestExtension { DisposeOnCleanup = true };
        Core.AddExtension(sut);

        Core.RemoveExtension(sut);

        Core.TryGetExtension<TestExtension>().ShouldBeNull();
        sut.CleanupCount.ShouldBe(1);
    }

    [Fact]
    public void AddExtension_should_throw_when_extension_is_already_added()
    {
        using var sut = new TestExtension();
        Core.AddExtension(sut);

        Should.Throw<InvalidOperationException>(() => Core.AddExtension(sut));

        Core.TryGetExtension<TestExtension>().ShouldBeSameAs(sut);
    }

    [Extension(0x4c1f0b6a9d3e2f71)]
    private sealed class TestExtension : Extension
    {
        public bool DisposeOnCleanup { get; init; }

        public int CleanupCount { get; private set; }

        protected override void Cleanup()
        {
            CleanupCount++;

            if (DisposeOnCleanup)
            {
                Dispose();
            }
        }
    }
}
