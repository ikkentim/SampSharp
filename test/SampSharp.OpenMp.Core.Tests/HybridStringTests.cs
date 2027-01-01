using SampSharp.OpenMp.Core.Api;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Core.Tests;

public class HybridStringTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("héé", false)]
    [InlineData("123456789012345", false)]
    [InlineData("1234567890123456", true)]
    [InlineData("12345678901234é", true)]
    [InlineData("a much longer string with 😀 and € in it", true)]
    public void Ctor_should_allocate_only_when_value_does_not_fit(string? input, bool expectDynamic)
    {
        var sut = new HybridString16(input);

        try
        {
            sut.IsDynamic.ShouldBe(expectDynamic);
            sut.ToString().ShouldBe(input ?? string.Empty);
        }
        finally
        {
            unsafe
            {
                sut.Free();
            }
        }
    }

    [Fact]
    public void BanEntryMarshaller_should_round_trip_long_values()
    {
        var entry = new BanEntry("127.0.0.1", DateTimeOffset.UnixEpoch, new string('n', 40), new string('r', 500));
        Span<byte> buffer = stackalloc byte[BanEntryMarshaller.ManagedToNative.BufferSize];

        unsafe
        {
            var native = BanEntryMarshaller.ManagedToNative.ConvertToUnmanaged(entry, buffer);

            try
            {
                BanEntryMarshaller.NativeToManaged.ConvertToManaged(native).ShouldBe(entry);
            }
            finally
            {
                BanEntryMarshaller.ManagedToNative.Free(native);
            }
        }
    }
}
