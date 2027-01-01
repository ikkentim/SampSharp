using System.Text;
using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.Std;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class EncodingScopeTests
{
    [Fact]
    public void BeginScope_should_override_encoding_until_disposed()
    {
        using (StringViewMarshaller.BeginScope(Encoding.Latin1))
        {
            StringViewMarshaller.Encoding.ShouldBe(Encoding.Latin1);
        }

        StringViewMarshaller.Encoding.ShouldBe(Encoding.UTF8);
    }

    [Fact]
    public void BeginScope_should_restore_surrounding_scope()
    {
        using var outer = StringViewMarshaller.BeginScope(Encoding.Latin1);

        using (StringViewMarshaller.BeginScope(Encoding.ASCII))
        {
            StringViewMarshaller.Encoding.ShouldBe(Encoding.ASCII);
        }

        StringViewMarshaller.Encoding.ShouldBe(Encoding.Latin1);
    }

    [Fact]
    public async Task BeginScope_should_not_leak_to_caller_of_async_method()
    {
        var inner = await Scoped();

        inner.ShouldBe(Encoding.Latin1);
        StringViewMarshaller.Encoding.ShouldBe(Encoding.UTF8);

        static async Task<Encoding> Scoped()
        {
            using var scope = StringViewMarshaller.BeginScope(Encoding.Latin1);
            await Task.Yield();
            return StringViewMarshaller.Encoding;
        }
    }

    [Fact]
    public async Task BeginScope_should_not_apply_to_task_which_outlives_scope()
    {
        var disposed = new TaskCompletionSource();
        Task<Encoding> task;

        using (StringViewMarshaller.BeginScope(Encoding.Latin1))
        {
            task = Task.Run(async () =>
            {
                await disposed.Task;
                return StringViewMarshaller.Encoding;
            }, TestContext.Current.CancellationToken);
        }

        disposed.SetResult();

        (await task).ShouldBe(Encoding.UTF8);
    }

    [Fact]
    public void HybridString_should_use_scoped_encoding()
    {
        using var scope = StringViewMarshaller.BeginScope(Encoding.Latin1);

        var sut = new HybridString16("héé");

        sut.Length.ShouldBe(3);
        sut.ToString().ShouldBe("héé");
    }
}
