using System.Numerics;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class CameraPoseTests
{
    private const float AspectRatio = 16f / 9f;

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void NearerThingsHaveALargerDepth(CameraView view)
    {
        CameraPose pose = new(new Camera { View = view }, AspectRatio);

        float farDepth = GetDepth(pose, new Vector3(1f, 1f, -50f));
        float middleDepth = GetDepth(pose, new Vector3(1f, 1f, 0f));
        float nearDepth = GetDepth(pose, new Vector3(1f, 1f, 5f));

        Assert.InRange(farDepth, 0f, middleDepth);
        Assert.InRange(middleDepth, farDepth, nearDepth);
        Assert.InRange(nearDepth, middleDepth, 1f);
        Assert.NotEqual(farDepth, middleDepth);
        Assert.NotEqual(middleDepth, nearDepth);
    }

    [Fact]
    public void AFlatViewReachesAHundredViewHeightsBothWays()
    {
        CameraPose pose = new(new Camera { ViewHeight = 2f, Target = new Vector3(0f, 0f, 5f) }, AspectRatio);

        Assert.Equal(1f, GetDepth(pose, new Vector3(0f, 0f, 205f)), tolerance: 0.0001f);
        Assert.Equal(0f, GetDepth(pose, new Vector3(0f, 0f, -195f)), tolerance: 0.0001f);
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void FartherSpritesHaveALargerDistance(CameraView view)
    {
        CameraPose pose = new(new Camera { View = view, Rotation = Quaternion.CreateFromYawPitchRoll(0.5f, -0.4f, 0f) }, AspectRatio);

        Assert.True(pose.GetSpriteDistance(new Vector3(0f, 0f, -1f), SpriteFacing.Front) > pose.GetSpriteDistance(new Vector3(0f, 0f, 1f), SpriteFacing.Front));
        Assert.True(pose.GetDistance(new Vector3(0f, 0f, -1f)) > pose.GetDistance(new Vector3(0f, 0f, 1f)));
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void SpritesWithTheSameZHaveTheSameDistanceEvenWhenTheCameraIsTilted(CameraView view)
    {
        CameraPose pose = new(new Camera { View = view, Rotation = Quaternion.CreateFromYawPitchRoll(0.5f, -0.4f, 0f) }, AspectRatio);

        Assert.Equal(pose.GetSpriteDistance(new Vector3(-9f, 3f, 0.7f), SpriteFacing.Front), pose.GetSpriteDistance(new Vector3(5f, -4f, 0.7f), SpriteFacing.Front));
    }

    [Fact]
    public void ZeroIsNeverNegativeBecauseThatWouldSortDifferently()
    {
        CameraPose pose = new(new Camera(), AspectRatio);

        Assert.False(float.IsNegative(pose.GetSpriteDistance(new Vector3(0f, 0f, 0f), SpriteFacing.Front)));
        Assert.False(float.IsNegative(pose.GetSpriteDistance(new Vector3(0f, 0f, -0f), SpriteFacing.Front)));
    }

    [Fact]
    public void SpritesSeenEdgeOnUseTheirCenter()
    {
        CameraPose pose = new(new Camera { Rotation = Quaternion.CreateFromAxisAngle(Vector3.UnitY, MathF.PI / 2f) }, AspectRatio);

        // This camera looks along the negative X direction.
        Assert.True(pose.GetSpriteDistance(new Vector3(-5f, 0f, 0f), SpriteFacing.Front) > pose.GetSpriteDistance(new Vector3(5f, 0f, 0f), SpriteFacing.Front));
    }

    private static float GetDepth(in CameraPose pose, Vector3 position)
    {
        Vector4 clip = Vector4.Transform(position, pose.GetWorldToClip(AspectRatio));
        return clip.Z / clip.W;
    }
}
