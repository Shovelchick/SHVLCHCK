using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

/// <summary>Uses the camera as a game does. <see cref="ScrollingCenterTests"/> has the tests for how the view moves.</summary>
public sealed class LevelCameraTests
{
    private const int StepsPerSecond = 60;

    private static readonly ScreenSize Screen = new(1600, 900);
    private static readonly Vector2 LevelSize = new(100f, 50f);
    private static readonly Vector2 Start = new(50f, 20f);

    private static readonly LevelCameraSettings Settings = new()
    {
        WaitingArea = new CameraWaitingArea { Width = 1f, Up = 3f, Down = 0.5f },
        LookAhead = new CameraLookAhead { Distance = 0f, SecondsBehind = 0f },
        HeightAboveFeet = 1f,
        SecondsBehind = 0f,
        SecondsBehindInHeight = 0f,
        EdgeSpace = 1f,
    };

    [Fact]
    public void TheCharacterIsVisibleFromTheFirstPictureOn()
    {
        Camera camera = CreateCamera().GetCamera(1f, Screen);

        Vector2 middle = camera.WorldToScreen(new Vector3(Start.X, Start.Y + 1f, 0f), Screen)!.Value;

        Assert.Equal((800f, 450f), (MathF.Round(middle.X), MathF.Round(middle.Y)));
        Assert.Equal(new Vector2(16f, 9f), camera.GetViewSize(Screen));
    }

    [Fact]
    public void APictureIsBetweenTwoSteps()
    {
        LevelCamera camera = CreateCamera();

        camera.Follow(Start + new Vector2(2.5f, 0f), Screen);

        Assert.Equal(new Vector2(52f, 21f), camera.Center);
        Assert.Equal(new Vector3(50f, 21f, 0f), camera.GetCamera(0f, Screen).Target);
        Assert.Equal(new Vector3(51f, 21f, 0f), camera.GetCamera(0.5f, Screen).Target);
        Assert.Equal(new Vector3(52f, 21f, 0f), camera.GetCamera(1f, Screen).Target);
    }

    /// <summary>In a game that is seen from above nothing jumps, so the view follows upward right away.</summary>
    [Fact]
    public void OnlyInTheAirTheHeightWaits()
    {
        LevelCamera fromAbove = CreateCamera();
        LevelCamera fromTheSide = CreateCamera();

        fromAbove.Follow(Start + new Vector2(0f, 2f), Screen);
        fromTheSide.Follow(Start + new Vector2(0f, 2f), Screen, isOnGround: false);

        Assert.Equal(23f, fromAbove.Center.Y);
        Assert.Equal(21f, fromTheSide.Center.Y);
    }

    [Fact]
    public void NothingBesideTheLevelIsShown()
    {
        LevelCamera camera = CreateCamera();

        camera.JumpTo(Vector2.Zero);
        camera.Follow(Vector2.Zero, Screen);

        Assert.Equal(new Vector2(8f, 4.5f), camera.Center);
    }

    [Fact]
    public void WhatCannotWorkIsRefusedWithAdvice()
    {
        Camera deep = new() { View = CameraView.Perspective };
        Camera turned = new() { Rotation = Quaternion.CreateFromYawPitchRoll(0.5f, 0f, 0f) };

        Assert.Contains("FollowCamera", Assert.Throws<ArgumentException>(() => Create(deep, LevelSize, Settings)).Message);
        Assert.Contains("not turned", Assert.Throws<ArgumentException>(() => Create(turned, LevelSize, Settings)).Message);
        Assert.Contains("above 0", Assert.Throws<ArgumentException>(() => Create(new Camera(), new Vector2(0f, 5f), Settings)).Message);
        Assert.Contains(
            "SecondsBehind",
            Assert.Throws<ArgumentOutOfRangeException>(() => Create(new Camera(), LevelSize, Settings with { SecondsBehind = -1f })).Message);
        Assert.Throws<ArgumentException>(() => CreateCamera().Follow(new Vector2(float.NaN, 0f), Screen));
        Assert.Throws<ArgumentException>(() => CreateCamera().JumpTo(new Vector2(0f, float.PositiveInfinity)));
    }

    private static LevelCamera CreateCamera()
    {
        return Create(new Camera { ViewHeight = 9f }, LevelSize, Settings);
    }

    private static LevelCamera Create(Camera view, Vector2 levelSize, LevelCameraSettings settings)
    {
        return new LevelCamera(settings, view, levelSize, Start, StepsPerSecond);
    }
}
