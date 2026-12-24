using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class LightTests
{
    [Fact]
    public void ADirectionCanHaveAnyLength()
    {
        Light light = new() { Direction = new Vector3(0f, -20f, 0f) };

        Assert.Equal(-Vector3.UnitY, light.Direction);
    }

    [Fact]
    public void ANewLightShinesDownAndAwayFromTheViewer()
    {
        Light light = new();

        Assert.True(light.Direction.Y < 0f);
        Assert.True(light.Direction.Z < 0f);
        Assert.Equal(1f, light.Direction.Length(), tolerance: 0.0001f);
        Assert.True(light.HasShadows);
    }

    [Theory]
    [InlineData(0f, 0f, 0f)]
    [InlineData(float.NaN, 1f, 0f)]
    [InlineData(float.PositiveInfinity, 1f, 0f)]
    public void ADirectionMustPointSomewhere(float x, float y, float z)
    {
        Assert.Throws<ArgumentException>(() => new Light { Direction = new Vector3(x, y, z) });
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(float.NaN)]
    public void AStrengthIsAnOrdinaryNumberOfAtLeastZero(float strength)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Light { Strength = strength });
        Assert.Throws<ArgumentOutOfRangeException>(() => new Light { AmbientStrength = strength });
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-3f)]
    [InlineData(float.PositiveInfinity)]
    public void AShadowDistanceIsAboveZero(float distance)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Light { ShadowDistance = distance });
    }

    [Fact]
    public void AFrameHasNoLightUntilItGetsOneAndTheNextFrameHasNoneAgain()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Assert.Null(frame.LightPose);

        frame.UseLight(new Light());
        Assert.NotNull(frame.LightPose);

        frame.Begin(blend: 1f, new ScreenSize(1280, 720));
        Assert.Null(frame.LightPose);
    }

    [Fact]
    public void TheLastLightCountsAndLaterChangesDoNot()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Light light = new() { Direction = Vector3.UnitX };

        frame.UseLight(new Light());
        frame.UseLight(light);
        light.Direction = Vector3.UnitZ;

        Assert.Equal(Vector3.UnitX, frame.LightPose!.Value.Direction);
    }

    [Fact]
    public void ColorsAreChangedToALinearScale()
    {
        LightPose pose = new(new Light { Color = new Color(1f, 0.5f, 0f), Strength = 2f });

        // 0.5 on the scale of image files is about 21 percent of the light.
        Assert.Equal(2f, pose.DirectLight.X, tolerance: 0.0001f);
        Assert.Equal(2f * 0.21404f, pose.DirectLight.Y, tolerance: 0.0001f);
        Assert.Equal(0f, pose.DirectLight.Z);
    }
}
