using SampSharp.OpenMp.Core;
using Shouldly;
using Xunit;

/// <summary>A startup hook is a class with this name, without a namespace.</summary>
internal static class StartupHook
{
    public static int Invocations { get; private set; }

    public static void Initialize()
    {
        Invocations++;
    }
}

namespace SampSharp.OpenMp.Core.Tests
{
    public class StartupHooksTests
    {
        [Fact]
        public void Run_should_initialize_hook_by_path()
        {
            var before = StartupHook.Invocations;

            StartupHooks.Run(typeof(StartupHooksTests).Assembly.Location);

            StartupHook.Invocations.ShouldBe(before + 1);
        }

        [Fact]
        public void Run_should_continue_after_a_failing_hook()
        {
            var before = StartupHook.Invocations;

            StartupHooks.Run(string.Join(Path.PathSeparator, "DoesNotExist", typeof(StartupHooksTests).Assembly.Location));

            StartupHook.Invocations.ShouldBe(before + 1);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void Run_should_do_nothing_without_hooks(string? hooks)
        {
            Should.NotThrow(() => StartupHooks.Run(hooks));
        }
    }
}
