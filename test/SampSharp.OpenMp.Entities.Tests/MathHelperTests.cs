using System.Numerics;
using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class MathHelperTests
{
    private const float Tolerance = 0.0001f;

    [Fact]
    public void Barycentric_AtVertex1_ReturnsValue1()
    {
        var result = MathHelper.Barycentric(1f, 2f, 3f, 0f, 0f);
        result.ShouldBe(1f, Tolerance);
    }

    [Fact]
    public void Barycentric_AtVertex2_ReturnsValue2()
    {
        var result = MathHelper.Barycentric(1f, 2f, 3f, 1f, 0f);
        result.ShouldBe(2f, Tolerance);
    }

    [Fact]
    public void Barycentric_AtVertex3_ReturnsValue3()
    {
        var result = MathHelper.Barycentric(1f, 2f, 3f, 0f, 1f);
        result.ShouldBe(3f, Tolerance);
    }

    [Fact]
    public void CatmullRom_AtZero_ReturnsValue2()
    {
        var result = MathHelper.CatmullRom(0f, 1f, 2f, 3f, 0f);
        result.ShouldBe(1f, Tolerance);
    }

    [Fact]
    public void CatmullRom_AtOne_ReturnsValue3()
    {
        var result = MathHelper.CatmullRom(0f, 1f, 2f, 3f, 1f);
        result.ShouldBe(2f, Tolerance);
    }

    [Fact]
    public void Distance_SameValues_ReturnsZero()
    {
        MathHelper.Distance(5f, 5f).ShouldBe(0f);
    }

    [Fact]
    public void Distance_DifferentValues_ReturnsAbsoluteDifference()
    {
        MathHelper.Distance(3f, 7f).ShouldBe(4f, Tolerance);
    }

    [Fact]
    public void Distance_NegativeOrder_ReturnsPositive()
    {
        MathHelper.Distance(7f, 3f).ShouldBe(4f, Tolerance);
    }

    [Fact]
    public void Hermite_AtZero_ReturnsValue1()
    {
        var result = MathHelper.Hermite(1f, 0f, 2f, 0f, 0f);
        result.ShouldBe(1f, Tolerance);
    }

    [Fact]
    public void Hermite_AtOne_ReturnsValue2()
    {
        var result = MathHelper.Hermite(1f, 0f, 2f, 0f, 1f);
        result.ShouldBe(2f, Tolerance);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(1f, 1f)]
    [InlineData(0.5f, 0.5f)]
    public void SmoothStep_Midpoint_ReturnsExpected(float amount, float expected)
    {
        // With value1=0 and value2=1, result should interpolate
        var result = MathHelper.SmoothStep(0f, 1f, amount);
        result.ShouldBeInRange(0f, 1f);
        if (amount is 0f or 1f)
        {
            result.ShouldBe(expected, Tolerance);
        }
    }

    [Fact]
    public void SmoothStep_BelowZero_ClampsToValue1()
    {
        var result = MathHelper.SmoothStep(1f, 2f, -1f);
        result.ShouldBe(1f, Tolerance);
    }

    [Fact]
    public void SmoothStep_AboveOne_ClampsToValue2()
    {
        var result = MathHelper.SmoothStep(1f, 2f, 2f);
        result.ShouldBe(2f, Tolerance);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(1024)]
    public void IsPowerOfTwo_PowersOfTwo_ReturnsTrue(int value)
    {
        MathHelper.IsPowerOfTwo(value).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(-1)]
    [InlineData(-2)]
    public void IsPowerOfTwo_NonPowersOfTwo_ReturnsFalse(int value)
    {
        MathHelper.IsPowerOfTwo(value).ShouldBeFalse();
    }

    [Fact]
    public void WrapAngle_Zero_ReturnsZero()
    {
        MathHelper.WrapAngle(0f).ShouldBe(0f, Tolerance);
    }

    [Fact]
    public void WrapAngle_PastPi_WrapsToNegative()
    {
        var result = MathHelper.WrapAngle(float.Pi + 0.1f);
        result.ShouldBeInRange(-float.Pi, float.Pi);
    }

    [Fact]
    public void WrapAngle_NegativePastMinusPi_WrapsToPositive()
    {
        var result = MathHelper.WrapAngle(-float.Pi - 0.1f);
        result.ShouldBeInRange(-float.Pi, float.Pi);
    }

    [Fact]
    public void WrapAngle_WithinRange_Unchanged()
    {
        const float angle = 1.0f;
        MathHelper.WrapAngle(angle).ShouldBe(angle, Tolerance);
    }

    [Fact]
    public void GetZAngleFromRotationMatrix_IdentityMatrix_ReturnsZero()
    {
        var result = MathHelper.GetZAngleFromRotationMatrix(Matrix4x4.Identity);
        result.ShouldBe(0f, Tolerance);
    }

    [Fact]
    public void PiOver2_IsCorrectValue()
    {
        MathHelper.PiOver2.ShouldBe((float)(Math.PI / 2.0), Tolerance);
    }

    [Fact]
    public void PiOver4_IsCorrectValue()
    {
        MathHelper.PiOver4.ShouldBe((float)(Math.PI / 4.0), Tolerance);
    }

    [Fact]
    public void TwoPi_IsCorrectValue()
    {
        MathHelper.TwoPi.ShouldBe((float)(Math.PI * 2.0), Tolerance);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(90, 90)]
    [InlineData(180, 180)]
    [InlineData(270, 270)]
    [InlineData(359.5f, 359.5f)]
    [InlineData(360, 0)]
    [InlineData(-90, 270)]
    [InlineData(-0.000001f, 0)]
    public void GetHeading_should_return_an_angle_from_0_up_to_360(float angle, float expected)
    {
        var rotation = Quaternion.CreateFromAxisAngle(GtaVector.Up, float.DegreesToRadians(angle));

        var result = MathHelper.GetHeading(rotation);

        result.ShouldBeInRange(0, 359.9999f);
        MathF.IEEERemainder(result - expected, 360).ShouldBe(0, 0.001f);
    }

    [Fact]
    public void GetHeading_should_match_the_z_angle_of_the_rotation_matrix_for_tilted_rotations()
    {
        var random = new Random(1);

        for (var i = 0; i < 1000; i++)
        {
            var rotation = Quaternion.CreateFromYawPitchRoll(random.NextSingle() * 6, random.NextSingle() * 6, random.NextSingle() * 6);
            var expected = float.RadiansToDegrees(MathHelper.GetZAngleFromRotationMatrix(Matrix4x4.CreateFromQuaternion(rotation)));

            var result = MathHelper.GetHeading(rotation);

            MathF.IEEERemainder(result - expected, 360).ShouldBe(0, 0.001f);
        }
    }

    [Theory]
    [InlineData(20, 0, 40)]
    [InlineData(30, 10, 40)]
    [InlineData(0, 30, 100)]
    [InlineData(-45, -60, -135)]
    [InlineData(20, 30, 40)]
    public void CreateYawPitchRollFromQuaternion_should_return_the_angles_of_the_quaternion(float x, float y, float z)
    {
        var quat = MathHelper.CreateQuaternionFromYawPitchRoll(Vector3.DegreesToRadians(new Vector3(x, y, z)));

        var result = Vector3.RadiansToDegrees(MathHelper.CreateYawPitchRollFromQuaternion(quat));

        result.X.ShouldBe(x, 0.01f);
        result.Y.ShouldBe(y, 0.01f);
        result.Z.ShouldBe(z, 0.01f);
    }
}
