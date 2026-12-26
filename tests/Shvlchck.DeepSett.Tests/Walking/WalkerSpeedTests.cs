using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Walking;

/// <summary>How fast somebody walks, speeds up and stops where nothing is in the way.</summary>
public sealed class WalkerSpeedTests
{
    private const int FieldSize = 40;
    private static readonly Vector2 Middle = new(FieldSize / 2f);

    /// <summary>Whole subpixels are lost only at the start and the end of a way, not in each step.</summary>
    private const float Tolerance = 0.005f;

    [Theory]
    [InlineData(1f)]
    [InlineData(0.5f)]
    [InlineData(0.1f)]
    public void TheSpeedIsTheSameAtEveryAngle(float strength)
    {
        for (int degrees = 0; degrees < 360; degrees += 5)
        {
            Walker walker = Create(TestFeel.AtOnce);
            (float sine, float cosine) = MathF.SinCos(degrees * MathF.PI / 180f);
            Vector2 direction = new(cosine, sine);

            Walk(walker, direction * strength, TestFeel.StepsPerSecond);

            Vector2 expected = Middle + (direction * strength * TestFeel.AtOnce.TilesPerSecond);
            Assert.InRange(Vector2.Distance(expected, walker.Feet), 0f, Tolerance);
        }
    }

    /// <summary>Two keys at once give a full 1 in both directions.</summary>
    [Theory]
    [InlineData(1f, 1f)]
    [InlineData(-1f, 1f)]
    [InlineData(1f, -1f)]
    [InlineData(-1f, -1f)]
    public void TwoKeysAtOnceAreAsFastAsOne(float right, float up)
    {
        Walker straight = Create(TestFeel.Usual);
        Walker diagonal = Create(TestFeel.Usual);

        for (int step = 0; step < TestFeel.StepsPerSecond; step++)
        {
            straight.Step(new Vector2(1f, 0f));
            diagonal.Step(new Vector2(right, up));

            Assert.Equal(straight.Velocity.Length(), diagonal.Velocity.Length(), tolerance: 0.0001f);
            Assert.Equal(
                Vector2.Distance(Middle, straight.Feet), Vector2.Distance(Middle, diagonal.Feet), tolerance: Tolerance);
        }

        Assert.Equal(TestFeel.Usual.TilesPerSecond, diagonal.Velocity.Length(), tolerance: 0.0001f);
    }

    /// <summary>Keys know no half way, so there is one key for walking slowly.</summary>
    [Fact]
    public void WithTheKeyForWalkingSlowlyOnlyAShareOfTheSpeedIsLeft()
    {
        Walker walker = Create(TestFeel.AtOnce);

        walker.Step(new Vector2(1f, 0f), isSlow: true);

        Vector2 expected = new(TestFeel.AtOnce.TilesPerSecond * TestFeel.AtOnce.SlowShare, 0f);
        Assert.Equal((expected, expected), (walker.Velocity, walker.WantedVelocity));
    }

    /// <summary>The pictures of the hero follow what the player wants, before the speed does.</summary>
    [Fact]
    public void TheWantedVelocityIsThereAtOnce()
    {
        Walker walker = Create(TestFeel.Usual);

        walker.Step(new Vector2(0f, -1f));
        Assert.Equal(new Vector2(0f, -TestFeel.Usual.TilesPerSecond), walker.WantedVelocity);
        Assert.True(walker.Velocity.Length() < walker.WantedVelocity.Length());

        Walk(walker, new Vector2(0f, -1f), TestFeel.StepsPerSecond);
        walker.Step(Vector2.Zero);
        Assert.Equal(Vector2.Zero, walker.WantedVelocity);
        Assert.NotEqual(Vector2.Zero, walker.Velocity);
    }

    [Fact]
    public void ItTakesTheGivenTimesToSpeedUpAndToStop()
    {
        Walker walker = Create(TestFeel.Usual);
        int steps = (int)MathF.Round(TestFeel.Usual.SecondsToFullSpeed * TestFeel.StepsPerSecond);

        Walk(walker, Vector2.UnitY, steps - 1);
        Assert.InRange(walker.Velocity.Y, 0.1f, TestFeel.Usual.TilesPerSecond - 0.1f);
        Walk(walker, Vector2.UnitY, 1);
        Assert.Equal(TestFeel.Usual.TilesPerSecond, walker.Velocity.Y, tolerance: 0.0001f);

        Walk(walker, Vector2.Zero, steps - 1);
        Assert.InRange(walker.Velocity.Y, 0.1f, TestFeel.Usual.TilesPerSecond - 0.1f);
        Walk(walker, Vector2.Zero, 1);
        Assert.Equal(0f, walker.Velocity.Length(), tolerance: 0.0001f);
    }

    [Fact]
    public void SomeoneWhoStandsDoesNotDrift()
    {
        Walker walker = Create(TestFeel.Usual);
        Walk(walker, new Vector2(0.7f, -0.3f), 30);
        Walk(walker, Vector2.Zero, 30);
        Vector2 place = walker.Feet;

        Walk(walker, Vector2.Zero, 600);

        Assert.Equal((place, place, Vector2.Zero), (walker.Feet, walker.PreviousFeet, walker.Velocity));
    }

    /// <summary>Turning around takes the time to turn, and then the time to speed up again.</summary>
    [Fact]
    public void TurningAroundIsBrisk()
    {
        Walker walker = Create(TestFeel.Usual);
        Walk(walker, Vector2.UnitX, 30);
        float seconds = TestFeel.Usual.SecondsToTurn + TestFeel.Usual.SecondsToFullSpeed;

        Walk(walker, -Vector2.UnitX, (int)MathF.Ceiling(seconds * TestFeel.StepsPerSecond) + 1);

        Assert.Equal(-TestFeel.Usual.TilesPerSecond, walker.Velocity.X, tolerance: 0.0001f);
    }

    [Fact]
    public void WalkingMakesNoGarbage()
    {
        Walker walker = new(TestFeel.ReadMap("....", ".#..", "...."), TestFeel.Usual, new Vector2(1f, 0.25f), TestFeel.StepsPerSecond);
        WalkAround(walker);

        long before = GC.GetAllocatedBytesForCurrentThread();
        WalkAround(walker);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
    }

    private static void WalkAround(Walker walker)
    {
        foreach (Vector2 steering in (ReadOnlySpan<Vector2>)[Vector2.UnitY, Vector2.UnitX, -Vector2.UnitY, -Vector2.UnitX])
        {
            Walk(walker, steering, 60);
        }
    }

    private static Walker Create(WalkFeel feel)
    {
        return new Walker(TestFeel.CreateField(FieldSize, FieldSize), feel, Middle, TestFeel.StepsPerSecond);
    }

    private static void Walk(Walker walker, Vector2 steering, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            walker.Step(steering);
        }
    }
}
