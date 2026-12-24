using System.Numerics;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Physics;

namespace Shvlchck.MarbleRun.Tests;

public sealed class MarblePushTests
{
    private static readonly FeelFile Feel = new()
    {
        Gravity = 20f,
        MarbleRadius = 0.5f,
        Push = 12f,
        PushInAir = 0.25f,
        FastestPushedSpeed = 10f,
        HighestSpeed = 30f,
        SlowestBounce = 1f,
        FallDepth = 5f,
        Ground = Ground.CreateMaterial(),
        Walls = Ground.CreateMaterial(),
    };

    [Theory]
    [InlineData(0f, 12f)]
    [InlineData(5f, 6f)]
    [InlineData(10f, 0f)]
    [InlineData(25f, 0f)]
    [InlineData(-5f, 18f)]
    [InlineData(-10f, 24f)]
    [InlineData(-30f, 24f)]
    public void ThePushFadesWithTheSpeedAndIsStrongerAgainstIt(float speedAlongPush, float expected)
    {
        // The speed to the side plays no role.
        Vector3 push = MarblePush.Create(Vector3.UnitX, new Vector3(speedAlongPush, -1f, 7f), touchesGround: true, Feel);

        Assert.Equal(new Vector3(expected, 0f, 0f), push);
    }

    [Fact]
    public void HalfAStickPushesHalfAsHard()
    {
        Assert.Equal(new Vector3(0f, 0f, 6f), MarblePush.Create(Vector3.UnitZ * 0.5f, Vector3.Zero, touchesGround: true, Feel));
        Assert.Equal(Vector3.Zero, MarblePush.Create(Vector3.Zero, Vector3.One, touchesGround: true, Feel));
    }

    [Fact]
    public void InTheAirOnlyAPartOfThePushIsLeft()
    {
        Assert.Equal(new Vector3(3f, 0f, 0f), MarblePush.Create(Vector3.UnitX, Vector3.Zero, touchesGround: false, Feel));
    }
}
