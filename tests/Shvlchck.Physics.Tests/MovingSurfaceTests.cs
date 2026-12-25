using System.Numerics;

namespace Shvlchck.Physics.Tests;

/// <summary>A platform carries the ball that lies on it, and pushes the one that is in its way.</summary>
public sealed class MovingSurfaceTests
{
    private static readonly Vector3 Size = new(4f, 0.5f, 4f);
    private static readonly SurfaceMaterial Material = Ground.CreateMaterial(rollingResistance: 0.05f, bounciness: 0.25f);

    /// <summary>
    /// Each one goes there and back three times, and waits at both ends. It speeds up and slows down as platforms in a game do,
    /// or starts and stops at once. The fastest ones use almost all of the grip that the ball has.
    /// </summary>
    [Theory]
    [InlineData(6f, 0f, 0f, 120, true)]
    [InlineData(6f, 0f, 0f, 85, true)]
    [InlineData(0f, 3f, 0f, 90, true)]
    [InlineData(-4f, 2f, 5f, 90, true)]
    [InlineData(0.4f, 0f, 0.2f, 90, false)]
    [InlineData(0f, 0.4f, 0f, 90, false)]
    public void ABallAtRestKeepsItsPlaceOnAPlatform(float x, float y, float z, int stepsPerWay, bool isSmooth)
    {
        Vector3 way = new(x, y, z);
        MovingSurface platform = CreatePlatform(Material, Vector3.Zero);
        Lab lab = CreateLab(platform, new Vector3(0.7f, 0.25f + Lab.Radius, -1.1f));
        lab.Run(30);
        Vector3 placeOnPlatform = lab.Ball.Position - platform.Position;

        for (int step = 0; step < 6 * (stepsPerWay + 30); step++)
        {
            platform.NextPosition = way * FindShare(step, stepsPerWay, isSmooth);
            lab.Run(1);
            Vector3 place = lab.Ball.Position - platform.Position;
            Assert.True(Vector3.Distance(placeOnPlatform, place) < 0.005f, $"Step {step}: the ball is at {place} on the platform.");
        }

        lab.Run(30);
        Assert.Equal(Vector3.Zero, platform.Position);
        Assert.True(Vector3.Distance(placeOnPlatform, lab.Ball.Position) < 0.005f, $"In the end the ball is at {lab.Ball.Position}.");
        Assert.True(lab.Ball.Velocity.Length() < 0.0001f, $"In the end the ball moves with {lab.Ball.Velocity}.");
        Assert.True(lab.Ball.Spin.Length() < 0.0001f, $"In the end the ball spins with {lab.Ball.Spin}.");
    }

    /// <summary>For a ball that rolls on it, a platform that moves is like one that stands still.</summary>
    [Fact]
    public void ABallRollsOnAPlatformAsOnFixedGround()
    {
        MovingSurface platform = new(Ground.CreateBox(new Vector3(40f, 0.5f, 40f), 7, Material), Vector3.Zero);
        MovingSurface still = new(platform.Shape, Vector3.Zero);
        Vector3 start = new(0f, 0.25f + Lab.Radius, 0f);
        Lab onPlatform = CreateLab(platform, start);
        Lab onStill = CreateLab(still, start);
        onPlatform.Run(10);
        onStill.Run(10);
        onPlatform.Roll(new Vector3(2f, 0f, 3f), Vector3.UnitY);
        onStill.Roll(new Vector3(2f, 0f, 3f), Vector3.UnitY);

        for (int step = 0; step < 240; step++)
        {
            platform.NextPosition = new Vector3(-4f, 0f, 2.5f) * FindShare(step, stepsPerWay: 90, isSmooth: true);
            onPlatform.Run(1);
            onStill.Run(1);
            Assert.True(
                Vector3.Distance(onStill.Ball.Position, onPlatform.Ball.Position - platform.Position) < 0.0005f,
                $"Step {step}: the ball is at {onPlatform.Ball.Position - platform.Position} instead of {onStill.Ball.Position}.");
        }
    }

    /// <summary>Without friction there is nothing that could take the ball along.</summary>
    [Fact]
    public void APlatformOfIceSlidesAwayUnderTheBall()
    {
        MovingSurface platform = CreatePlatform(Ground.Frictionless, Vector3.Zero);
        Lab lab = CreateLab(platform, new Vector3(0f, 0.25f + Lab.Radius, 0f));
        lab.Run(10);

        for (int step = 1; step <= 60; step++)
        {
            platform.NextPosition = new Vector3(step * 0.02f, 0f, 0f);
            lab.Run(1);
        }

        Assert.Equal(0f, lab.Ball.Position.X, 0.0001f);
        Assert.Equal(1.2f, platform.Position.X, 0.0001f);
    }

    /// <summary>The ball rolls off in front of the platform at its speed, and does not get faster than that.</summary>
    [Theory]
    [InlineData(1f)]
    [InlineData(3f)]
    [InlineData(20f)]
    public void APlatformPushesABallThatItHitsFromTheSide(float speed)
    {
        SurfaceMaterial dull = Ground.CreateMaterial();
        MovingSurface platform = CreatePlatform(dull, new Vector3(-3f, 0.5f, 0f));
        Lab lab = new(Ground.CreateFlat(60f, 9, dull), new Vector3(0f, Lab.Radius, 0f));
        lab.World.Add(platform);

        for (int step = 1; step <= 120; step++)
        {
            platform.NextPosition = new Vector3(-3f + (step * speed * Lab.StepSeconds), 0.5f, 0f);
            lab.Run(1);
            float gap = lab.Ball.Position.X - Lab.Radius - (platform.Position.X + 2f);
            Assert.True(gap > -0.001f, $"Step {step}: the ball is {-gap} inside the platform.");
            Assert.Equal(1f, platform.MovedShare);
        }

        // Friction at the side of the platform rubs against the rolling, so the ball may also be a little slower at times.
        Assert.InRange(lab.Ball.Velocity.X, speed * 0.99f, speed * 1.5f);
        Assert.Equal(Lab.Radius, lab.Ball.Position.Y, 0.01f);
    }

    /// <summary>A platform at the height of the ground is a part of the way. Its edges must not be felt.</summary>
    [Theory]
    [InlineData(1f)]
    [InlineData(6f)]
    [InlineData(14f)]
    [InlineData(29f)]
    public void ABallRollsFromTheGroundOverAPlatformWithoutABump(float speed)
    {
        SurfaceMaterial even = Ground.CreateMaterial(bounciness: 0.5f);
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(-6f, -1f, 0f), new Vector3(8f, 2f, 8f), 4, even);
        Ground.AddBox(builder, new Vector3(6f, -1f, 0f), new Vector3(8f, 2f, 8f), 4, even);
        Lab lab = new(builder.Build(), new Vector3(-4f, Lab.Radius, 0.3f));
        lab.World.Add(CreatePlatform(even, new Vector3(0f, -0.25f, 0f)));
        lab.Roll(new Vector3(speed, 0f, speed * 0.1f), Vector3.UnitY);
        Vector3 velocity = lab.Ball.Velocity;

        while (lab.Ball.Position.X < 4f)
        {
            lab.Run(1);
            Assert.Equal(Lab.Radius, lab.Ball.Position.Y, 0.00001f);
            Assert.True(Vector3.Distance(velocity, lab.Ball.Velocity) < 0.0001f, $"The ball moves with {lab.Ball.Velocity}.");
        }
    }

    [Fact]
    public void APlatformThatIsHigherThanTheGroundIsAStep()
    {
        SurfaceMaterial dull = Ground.CreateMaterial();
        Lab lab = new(Ground.CreateFlat(20f, 5, dull), new Vector3(-4f, Lab.Radius, 0f));
        lab.World.Add(CreatePlatform(dull, new Vector3(0f, 0f, 0f)));
        lab.Roll(new Vector3(2f, 0f, 0f), Vector3.UnitY);

        lab.Run(120, () => Assert.True(lab.Ball.Position.X < -2f, $"The ball is at {lab.Ball.Position}."));
    }

    [Fact]
    public void APlatformRemembersWhereItWasAndStaysWithoutAGoal()
    {
        MovingSurface platform = CreatePlatform(Material, new Vector3(1f, 2f, 3f));
        PhysicsWorld world = new() { Gravity = Vector3.Zero };
        world.Add(platform);

        platform.NextPosition = new Vector3(1.5f, 2f, 3f);
        world.Step(Lab.StepSeconds);
        Assert.Equal((new Vector3(1f, 2f, 3f), new Vector3(1.5f, 2f, 3f)), (platform.PreviousPosition, platform.Position));
        Assert.Equal(30f, platform.Velocity.X, 0.001f);

        world.Step(Lab.StepSeconds);
        Assert.Equal((platform.Position, Vector3.Zero), (platform.PreviousPosition, platform.Velocity));

        Assert.Equal(platform.Position, platform.NextPosition);

        platform.PlaceAt(Vector3.Zero);
        Assert.Equal((Vector3.Zero, Vector3.Zero), (platform.PreviousPosition, platform.Position));
        world.Step(Lab.StepSeconds);
        Assert.Equal(Vector3.Zero, platform.Position);
        Assert.Equal(1f, platform.MovedShare);
    }

    [Fact]
    public void AContactSaysWhichSurfacePushed()
    {
        MovingSurface platform = CreatePlatform(Material, Vector3.Zero);
        Lab lab = CreateLab(platform, new Vector3(0f, 0.25f + Lab.Radius, 0f));

        lab.Run(2);

        Assert.NotEmpty(lab.Ball.Contacts);
        Assert.All(lab.Ball.Contacts, contact => Assert.Equal((platform.Shape, platform, null), (contact.Surface, contact.MovingSurface, contact.OtherBall)));
    }

    [Fact]
    public void NumbersThatMakeNoSenseAreMistakes()
    {
        MovingSurface platform = CreatePlatform(Material, Vector3.Zero);
        Vector3 lost = new(float.NaN, 0f, 0f);

        Assert.Throws<ArgumentException>(() => platform.NextPosition = lost);
        Assert.Throws<ArgumentException>(() => platform.PlaceAt(lost));
        Assert.Throws<ArgumentException>(() => new MovingSurface(platform.Shape, lost));
    }

    /// <summary>From 0 to 1 and back again and again, with 30 steps of waiting at each end.</summary>
    private static float FindShare(int step, int stepsPerWay, bool isSmooth)
    {
        int period = stepsPerWay + 30;
        float share = Math.Min((float)(step % period) / stepsPerWay, 1f);
        float eased = isSmooth ? share * share * (3f - (2f * share)) : share;
        return step / period % 2 == 0 ? eased : 1f - eased;
    }

    private static MovingSurface CreatePlatform(SurfaceMaterial material, Vector3 position)
    {
        return new MovingSurface(Ground.CreateBox(Size, 3, material), position);
    }

    private static Lab CreateLab(MovingSurface platform, Vector3 ballPosition)
    {
        // The other surface is far away, and shows that it does not matter.
        SurfaceBuilder builder = new();
        Ground.AddBox(builder, new Vector3(0f, -90f, 0f), Vector3.One, 1, Material);
        Lab lab = new(builder.Build(), ballPosition);
        lab.World.Add(platform);
        return lab;
    }
}
