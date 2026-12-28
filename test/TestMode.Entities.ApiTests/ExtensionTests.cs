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
        unsafe
        {
            Core.AddExtension(sut);
        }

        sut.Dispose();

        unsafe
        {
            Core.TryGetExtension<TestExtension>().ShouldBeNull();
        }
        sut.CleanupCount.ShouldBe(1);
        sut.DisposeCount.ShouldBe(1);
    }

    [Fact]
    public void RemoveExtension_should_clean_up_and_dispose_extension()
    {
        var sut = new TestExtension();
        unsafe
        {
            Core.AddExtension(sut);
        }

        unsafe
        {
            Core.RemoveExtension(sut);
        }
        sut.Dispose();

        unsafe
        {
            Core.TryGetExtension<TestExtension>().ShouldBeNull();
        }
        sut.CleanupCount.ShouldBe(1);
        sut.DisposeCount.ShouldBe(1);
    }

    [Fact]
    public void RemoveExtension_should_throw_for_another_instance_of_the_same_type()
    {
        using var sut = new TestExtension();
        using var other = new TestExtension();
        unsafe
        {
            Core.AddExtension(sut);
        }

        unsafe
        {
            Should.Throw<ArgumentException>(() => Core.RemoveExtension(other));

            Core.TryGetExtension<TestExtension>().ShouldBeSameAs(sut);
        }
        sut.CleanupCount.ShouldBe(0);
    }

    [Fact]
    public void Dispose_should_not_clean_up_twice_when_called_from_cleanup()
    {
        var sut = new TestExtension();
        sut.OnCleanup = sut.Dispose;
        unsafe
        {
            Core.AddExtension(sut);
        }

        unsafe
        {
            Core.RemoveExtension(sut);

            Core.TryGetExtension<TestExtension>().ShouldBeNull();
        }
        sut.CleanupCount.ShouldBe(1);
        sut.DisposeCount.ShouldBe(1);
    }

    [Fact]
    public void RemoveExtension_should_throw_when_called_from_cleanup()
    {
        Exception? exception = null;
        var sut = new TestExtension();
        unsafe
        {
            sut.OnCleanup = () => exception = Record.Exception(() => Core.RemoveExtension(sut));
        }
        unsafe
        {
            Core.AddExtension(sut);
        }

        unsafe
        {
            Core.RemoveExtension(sut);
        }

        exception.ShouldBeOfType<InvalidOperationException>();
        sut.CleanupCount.ShouldBe(1);
    }

    [Fact]
    public void AddExtension_should_throw_when_extension_is_already_added()
    {
        using var sut = new TestExtension();
        unsafe
        {
            Core.AddExtension(sut);

            Should.Throw<InvalidOperationException>(() => Core.AddExtension(sut));
        }

        unsafe
        {
            Core.TryGetExtension<TestExtension>().ShouldBeSameAs(sut);
        }
    }

    [Extension(0x4c1f0b6a9d3e2f71)]
    private sealed class TestExtension : Extension
    {
        public Action? OnCleanup { get; set; }

        public int CleanupCount { get; private set; }

        public int DisposeCount { get; private set; }

        protected override void Cleanup()
        {
            CleanupCount++;
            OnCleanup?.Invoke();
        }

        protected override void Dispose(bool disposing)
        {
            DisposeCount++;
        }
    }
}
