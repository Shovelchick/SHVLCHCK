using System.Numerics;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests.Physics;

/// <summary>Compares how a ball rolls, slides, rests and bounces with what is known about solid balls.</summary>
public sealed class RollingTests
{
    /// <summary>A solid ball gets faster by 5/7 of what a sliding block without friction would.</summary>
    [Theory]
    [InlineData(5f)]
    [InlineData(20f)]
    [InlineData(40f)]
    public void ABallRollsDownASlopeAsFastAsTheFormulaSays(float degrees)
    {
        const float Seconds = 1.5f;
        (Lab lab, Vector3 downhill, _) = CreateSlope(degrees, Ground.CreateMaterial(friction: 1f));
        Vector3 start = lab.Ball.Position;
        float expectedGain = 5f / 7f * Lab.Gravity * MathF.Sin(float.DegreesToRadians(degrees));

        lab.Run(90);

        Assert.Equal(expectedGain * Seconds, Vector3.Dot(lab.Ball.Velocity, downhill), 0.001f);
        AssertClose(0.5f * expectedGain * Seconds * Seconds, Vector3.Distance(lab.Ball.Position, start), share: 0.005f);
        Assert.Equal(lab.Ball.Velocity.Length() / Lab.Radius, lab.Ball.Spin.Length(), 0.001f);
    }

    /// <summary>With little friction the ball slides as well, and the friction pushes with its full strength.</summary>
    [Fact]
    public void ABallSlidesDownASlopeThatIsTooSteepForItsFriction()
    {
        const float Friction = 0.1f;
        (Lab lab, Vector3 downhill, _) = CreateSlope(degrees: 40f, Ground.CreateMaterial(Friction));
        (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(40f));

        lab.Run(60);

        Assert.Equal(Lab.Gravity * (sine - (Friction * cosine)), Vector3.Dot(lab.Ball.Velocity, downhill), 0.001f);
        Assert.Equal(5f / 2f * Friction * Lab.Gravity * cosine / Lab.Radius, lab.Ball.Spin.Length(), 0.001f);
    }

    [Fact]
    public void RollingResistanceSlowsABallDownEvenlyUntilItRests()
    {
        const float RollingResistance = 0.1f;
        Lab lab = new(Ground.CreateFlat(50f, 1, Ground.CreateMaterial(rollingResistance: RollingResistance)), new Vector3(0f, Lab.Radius, 0f));
        lab.Roll(new Vector3(3f, 0f, 0f), Vector3.UnitY);

        lab.Run(60);
        Assert.Equal(3f - (5f / 7f * RollingResistance * Lab.Gravity), lab.Ball.Velocity.X, 0.001f);

        lab.Run(120);
        Assert.Equal((Vector3.Zero, Vector3.Zero), (Round(lab.Ball.Velocity), Round(lab.Ball.Spin)));
    }

    /// <summary>A ball that slides at first loses 2/7 of its speed until it rolls, whatever the friction is.</summary>
    [Theory]
    [InlineData(0.2f)]
    [InlineData(1f)]
    public void ASlidingBallBeginsToRoll(float friction)
    {
        Lab lab = new(Ground.CreateFlat(100f, 1, Ground.CreateMaterial(friction)), new Vector3(0f, Lab.Radius, 0f));
        lab.Ball.Velocity = new Vector3(7f, 0f, 0f);

        lab.Run(120);

        Assert.Equal(5f, lab.Ball.Velocity.X, 0.001f);
        Assert.Equal(-5f / Lab.Radius, lab.Ball.Spin.Z, 0.001f);
    }

    [Fact]
    public void WithoutFrictionABallKeepsItsSpeedAndItsSpin()
    {
        Lab lab = new(Ground.CreateFlat(100f, 1, Ground.Frictionless), new Vector3(0f, Lab.Radius, 0f));
        lab.Ball.Velocity = new Vector3(7f, 0f, 0f);
        lab.Ball.Spin = new Vector3(0f, 0f, 3f);

        lab.Run(120);

        Assert.Equal((new Vector3(7f, 0f, 0f), new Vector3(0f, 0f, 3f)), (Round(lab.Ball.Velocity), Round(lab.Ball.Spin)));
    }

    /// <summary>A ball that spins like a top on one place is slowed down by rolling resistance too.</summary>
    [Fact]
    public void ABallThatSpinsOnTheSpotComesToRest()
    {
        Lab lab = new(Ground.CreateFlat(5f, 1, Ground.CreateMaterial(rollingResistance: 0.1f)), new Vector3(0f, Lab.Radius, 0f));
        lab.Ball.Spin = new Vector3(0f, 4f, 0f);

        lab.Run(6);
        Assert.InRange(lab.Ball.Spin.Y, 0.5f, 3.5f);

        lab.Run(60);
        Assert.Equal(Vector3.Zero, Round(lab.Ball.Spin));
        Assert.Equal(new Vector3(0f, Lab.Radius, 0f), Round(lab.Ball.Position));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(4f)]
    public void ABallAtRestStaysExactlyWhereItIs(float degrees)
    {
        // This rolling resistance holds a ball on slopes of up to 5.7 degrees.
        (Lab lab, _, _) = CreateSlope(degrees, Ground.CreateMaterial(rollingResistance: 0.1f));
        lab.Run(60);
        Vector3 place = lab.Ball.Position;
        Quaternion rotation = lab.Ball.Rotation;

        lab.Run(60 * 60);

        Assert.Equal(0f, Vector3.Distance(place, lab.Ball.Position), 0.00001f);
        Assert.Equal(rotation, lab.Ball.Rotation);
        Assert.NotEmpty(lab.Ball.Contacts);
    }

    [Fact]
    public void ABallAtRestInAValleyOrACornerStaysThere()
    {
        SurfaceMaterial material = Ground.CreateMaterial(rollingResistance: 0.05f, bounciness: 0.5f);
        Surface valley = Ground.CreateFromOutline([new(-5f, 3f), new(0f, 0f), new(5f, 3f)], halfWidth: 5f, tilesAcross: 4, material);
        Lab lab = new(valley, new Vector3(0.2f, 1f, 0.3f));
        lab.Run(60 * 10);
        Vector3 place = lab.Ball.Position;

        lab.Run(60 * 60);

        Assert.Equal(0f, lab.Ball.Position.X, 0.01f);
        Assert.Equal(0f, Vector3.Distance(place, lab.Ball.Position), 0.0001f);
    }

    /// <summary>The height of each bounce follows from how much of its speed the ball keeps.</summary>
    [Fact]
    public void ABallBouncesAsHighAsItsMaterialSays()
    {
        const float Bounciness = 0.7f;
        const float DropHeight = 4f;
        Lab lab = new(Ground.CreateFlat(5f, 1, Ground.CreateMaterial(bounciness: Bounciness)), new Vector3(0f, Lab.Radius + DropHeight, 0f));
        float highestAfterBounce = 0f;
        bool hasBounced = false;

        lab.Run(120, () =>
        {
            hasBounced |= lab.Ball.Velocity.Y > 0f;
            highestAfterBounce = hasBounced ? Math.Max(highestAfterBounce, lab.Ball.Position.Y - Lab.Radius) : 0f;
        });

        AssertClose(DropHeight * Bounciness * Bounciness, highestAfterBounce, share: 0.03f);
    }

    [Fact]
    public void ABallThatFallsGentlyDoesNotBounce()
    {
        Lab lab = new(Ground.CreateFlat(5f, 1, Ground.CreateMaterial(bounciness: 1f)), new Vector3(0f, Lab.Radius + 0.1f, 0f));
        lab.World.SlowestBounce = 3f;

        lab.Run(60);

        Assert.Equal(Lab.Radius, lab.Ball.Position.Y, 0.00001f);
        Assert.Equal(0f, lab.Ball.Velocity.Y, 0.00001f);
    }

    /// <summary>A ball that has rolled around once is turned as at the start, so its picture matches its movement.</summary>
    [Fact]
    public void ARollingBallTurnsAsFarAsItMoves()
    {
        const int Steps = 100;
        float speed = MathF.Tau * Lab.Radius / (Steps * Lab.StepSeconds);
        Lab lab = new(Ground.CreateFlat(50f, 1, Ground.CreateMaterial()), new Vector3(0f, Lab.Radius, 0f));
        lab.Roll(new Vector3(speed, 0f, 0f), Vector3.UnitY);

        lab.Run(Steps / 4);
        Vector3 topAfterQuarter = Vector3.Transform(Vector3.UnitY, lab.Ball.Rotation);
        lab.Run(Steps - (Steps / 4));
        Vector3 topAfterWholeTurn = Vector3.Transform(Vector3.UnitY, lab.Ball.Rotation);

        Assert.Equal(0f, Vector3.Distance(Vector3.UnitX, topAfterQuarter), 0.0001f);
        Assert.Equal(0f, Vector3.Distance(Vector3.UnitY, topAfterWholeTurn), 0.0001f);
    }

    /// <summary>Around a real edge, the ball turns around the edge itself and never comes closer to it than its radius.</summary>
    [Fact]
    public void ABallRollsAroundTheEdgeOfACliff()
    {
        Surface box = Ground.CreateBox(new Vector3(10f, 10f, 10f), 3, Ground.CreateMaterial(friction: 1f));
        Vector3 edge = new(5f, 5f, 0f);
        Lab lab = new(box, new Vector3(4.9f, 5f + Lab.Radius, 0f));
        lab.Roll(new Vector3(0.3f, 0f, 0f), Vector3.UnitY);
        bool hasTouchedEdge = false;

        lab.Run(60, () =>
        {
            Vector3 fromEdge = lab.Ball.Position - edge;
            hasTouchedEdge |= fromEdge.X > 0.1f && lab.Ball.Contacts.Count > 0;
            Assert.True(fromEdge.Length() > Lab.Radius - 0.0001f, $"The edge is inside the ball: {fromEdge}");
        });

        Assert.True(hasTouchedEdge);
        Assert.True(lab.Ball.Position.Y < 5f, "The ball did not fall off.");
    }

    private static (Lab Lab, Vector3 Downhill, Vector3 Normal) CreateSlope(float degrees, SurfaceMaterial material)
    {
        (float sine, float cosine) = MathF.SinCos(float.DegreesToRadians(degrees));
        float slope = sine / cosine;
        Surface surface = Ground.CreateFromOutline([new(-60f, 60f * slope), new(60f, -60f * slope)], halfWidth: 5f, tilesAcross: 1, material);
        Vector3 normal = new(sine, cosine, 0f);
        return (new Lab(surface, normal * Lab.Radius), new Vector3(cosine, -sine, 0f), normal);
    }

    private static void AssertClose(float expected, float actual, float share)
    {
        Assert.InRange(actual, expected * (1f - share), expected * (1f + share));
    }

    private static Vector3 Round(Vector3 value)
    {
        return new Vector3(MathF.Round(value.X, 4), MathF.Round(value.Y, 4), MathF.Round(value.Z, 4)) + Vector3.Zero;
    }
}
