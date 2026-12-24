using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>A bumper pushes every ball that hits it away with the same strength.</summary>
public sealed class BumperTests
{
    private const float Kick = 12f;

    private static readonly SurfaceMaterial Smooth = Ground.CreateMaterial(friction: 0f, bounciness: 0.5f);

    [Theory]
    [InlineData(0.1f)]
    [InlineData(1f)]
    [InlineData(10f)]
    [InlineData(23f)]
    public void ABallIsPushedAwayWithTheSameSpeedHoweverSlowItComes(float speed)
    {
        Lab lab = CreateLab(new Vector3(-1.2f, 0f, 0f));
        lab.Ball.Velocity = new Vector3(speed, 0f, 0f);

        RunUntilHit(lab);

        Assert.Equal(-Kick, lab.Ball.Velocity.X, 0.0001f);
        Assert.True(lab.Ball.Position.X <= -1f + 0.0001f);
    }

    /// <summary>A ball that comes so fast that its bounce is stronger than the bumper keeps the stronger one.</summary>
    [Fact]
    public void AVeryFastBallBouncesAsUsual()
    {
        Lab lab = CreateLab(new Vector3(-1.2f, 0f, 0f));
        lab.Ball.Velocity = new Vector3(36f, 0f, 0f);

        RunUntilHit(lab);

        Assert.Equal(-18f, lab.Ball.Velocity.X, 0.0001f);
    }

    [Fact]
    public void TheMovementAlongTheBumperGoesOn()
    {
        Lab lab = CreateLab(new Vector3(-1.2f, 0f, 0f));
        lab.Ball.Velocity = new Vector3(3f, 0f, 2f);

        RunUntilHit(lab);

        Assert.Equal(new Vector3(-Kick, 0f, 2f), lab.Ball.Velocity);
    }

    /// <summary>It would be a surprise if a ball that has come to rest beside a bumper were suddenly shot away.</summary>
    [Fact]
    public void ABallThatLiesBesideABumperIsLeftAlone()
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f);
        Lab lab = new(Ground.CreateFlat(20f, 4, material), new Vector3(-1f, Lab.Radius, 0f));
        lab.World.Add(CreateBumper());

        lab.Run(600);

        Assert.Equal(-1f, lab.Ball.Position.X, 0.0001f);

        lab.Ball.Push = new Vector3(4f, 0f, 0f);
        lab.Run(1);
        Assert.True(lab.Ball.Velocity.X < -Kick * 0.9f, $"A push against the bumper gives {lab.Ball.Velocity}.");
    }

    /// <summary>The kick is much faster than the ball was before, so the wall behind it is easily missed.</summary>
    [Fact]
    public void ABumperPushesNoBallThroughAWall()
    {
        for (float gap = 0f; gap < 0.3f; gap += 0.01f)
        {
            SurfaceBuilder builder = new();
            Ground.AddBox(builder, new Vector3(-2f - gap, 0f, 0f), new Vector3(0.001f, 9f, 9f), 2, Smooth);
            Lab lab = new(builder.Build(), new Vector3(-1f - (gap / 2f), 0f, 0f));
            lab.World.Gravity = Vector3.Zero;
            lab.World.Add(CreateBumper());
            lab.Ball.Velocity = new Vector3(1f, 0f, 0.2f);

            lab.Run(120, () => Assert.True(
                Math.Abs(lab.Ball.Position.Z) > 1.5f || lab.Ball.Position.X > -1.5f - gap - 0.002f,
                $"With a gap of {gap}, the ball is at {lab.Ball.Position}."));
        }
    }

    [Theory]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void AKickThatMakesNoSenseIsAMistake(float kick)
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, Vector3.Zero, Vector3.One, 1, Smooth);

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.Build(kick));
    }

    private static void RunUntilHit(Lab lab)
    {
        for (int step = 0; step < 300 && lab.Ball.Contacts.Count == 0; step++)
        {
            lab.Run(1);
        }

        Assert.NotEmpty(lab.Ball.Contacts);
    }

    private static Lab CreateLab(Vector3 place)
    {
        Lab lab = new(CreateBumper(), place);
        lab.World.Gravity = Vector3.Zero;
        return lab;
    }

    /// <summary>Its left side is at -0.5.</summary>
    private static Surface CreateBumper()
    {
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, Vector3.Zero, new Vector3(1f, 3f, 3f), 2, Smooth);
        return builder.Build(Kick);
    }
}
