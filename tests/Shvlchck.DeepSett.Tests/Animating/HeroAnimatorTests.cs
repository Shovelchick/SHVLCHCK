using System.Numerics;
using Shvlchck.Core;
using Shvlchck.DeepSett.Tests.Walking;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.TileMaps;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>Which picture shows while the hero walks around. The walker of these tests runs 6 tiles in a second.</summary>
public sealed class HeroAnimatorTests
{
    private const float PixelsPerTile = 32f;

    private static readonly Vector2 Right = new(1f, 0f);
    private static readonly Vector2 Left = new(-1f, 0f);
    private static readonly Vector2 Up = new(0f, 1f);

    private static readonly HeroFile Rules = new()
    {
        MovingAnimations = "animations/hero.json",
        ActionAnimations = "animations/hero-actions.json",
        RunsFrom = 3.2f,
        WalksBelow = 2.8f,
        SecondsToTurnAround = 0.12f,
        PicturesToResume = 5,
    };

    private static readonly Lazy<HeroAnimations> Animations = new(LoadAnimations);

    private readonly Walker walker;
    private readonly HeroAnimator animator;

    public HeroAnimatorTests()
    {
        TileMap field = TestFeel.CreateField(columns: 60, rows: 60);
        walker = new Walker(field, TestFeel.Usual, new Vector2(30f), TestFeel.StepsPerSecond);
        animator = CreateAnimator(walker);
    }

    [Fact]
    public void SheStandsUntilSheIsSteered()
    {
        Go(Vector2.Zero, 200);

        Assert.Equal("stand-down", animator.Player.Animation.Name);
    }

    /// <summary>The first step shows at once, and the run follows without a jump.</summary>
    [Fact]
    public void SheStartsThenRunsThenStopsThenStands()
    {
        Assert.Equal(
            ["start-right", "run-right"], ListMotionsAfterTurning(Right, 60));
        Assert.Matches("^stop-[1-4]-right stand-right$", string.Join(' ', ListMotionsAfterTurning(Vector2.Zero, 60).Where(name => !name.StartsWith("run", StringComparison.Ordinal))));
    }

    [Fact]
    public void AStickThatIsPushedALittleMakesHerWalk()
    {
        Assert.Equal(["start-walking-right", "walk-right"], ListMotionsAfterTurning(Right * 0.4f, 60));
        Assert.Matches(
            "^stop-walking-[1-4]-right stand-right$",
            string.Join(' ', ListMotionsAfterTurning(Vector2.Zero, 60).Where(name => !name.StartsWith("walk", StringComparison.Ordinal))));
    }

    /// <summary>Between the two speeds, she keeps doing what she did, and a stick there does not make her change all the time.</summary>
    [Fact]
    public void SheChangesBetweenWalkingAndRunningAtTwoDifferentSpeeds()
    {
        float between = 3f / TestFeel.Usual.TilesPerSecond;
        Go(Right * 0.4f, 60);
        Go(Right * between, 30);
        Assert.Equal("walk", animator.Shown.Motion);

        Go(Right, 30);
        Assert.Equal("run", animator.Shown.Motion);
        Go(Right * between, 30);
        Assert.Equal("run", animator.Shown.Motion);
        Go(Right * 0.4f, 30);
        Assert.Equal("walk", animator.Shown.Motion);
    }

    /// <summary>The feet stay in the same place of the step, so the change does not show.</summary>
    [Fact]
    public void AChangeFromWalkingToRunningKeepsTheStep()
    {
        for (int stepsBefore = 60; stepsBefore < 90; stepsBefore++)
        {
            Walker other = new(TestFeel.CreateField(60, 60), TestFeel.Usual, new Vector2(30f), TestFeel.StepsPerSecond);
            HeroAnimator otherAnimator = CreateAnimator(other);

            for (int step = 0; step < stepsBefore; step++)
            {
                other.Step(Right * 0.4f);
                otherAnimator.Step(other, default);
            }

            float placeBefore = (float)otherAnimator.Player.Frame / otherAnimator.Player.Animation.FrameCount;
            other.Step(Right);
            otherAnimator.Step(other, default);
            float placeAfter = (float)otherAnimator.Player.Frame / otherAnimator.Player.Animation.FrameCount;

            Assert.Equal("run", otherAnimator.Shown.Motion);
            float difference = MathF.Abs(placeAfter - placeBefore);
            Assert.InRange(MathF.Min(difference, 1f - difference), 0f, 0.08f);
        }
    }

    /// <summary>
    /// The picture must follow the way over the ground at every speed. Otherwise a foot that stands on the ground slides over it.
    /// </summary>
    [Theory]
    [InlineData(1f)]
    [InlineData(0.8f)]
    [InlineData(0.4f)]
    [InlineData(0.2f)]
    [InlineData(0.07f)]
    public void ThePicturesFollowTheWayAndNotTheTime(float strength)
    {
        Go(Right * strength, 60);
        float pixels = 0f;
        float framesShown = 0f;

        for (int step = 0; step < 600; step++)
        {
            int frameBefore = animator.Player.Frame;
            string nameBefore = animator.Player.Animation.Name;
            float direction = step / 150 % 2 == 0 ? strength : -strength;
            Go(new Vector2(direction, 0f), 1);

            if (animator.Player.Animation.Name == nameBefore)
            {
                int frames = animator.Player.Frame - frameBefore;
                framesShown += frames < 0 ? frames + animator.Player.Animation.FrameCount : frames;
                pixels += Vector2.Distance(walker.Feet, walker.PreviousFeet) * PixelsPerTile;
            }
        }

        float pixelsPerFrame = PixelsPerTile / animator.Player.Animation.FramesPerUnit!.Value;
        Assert.InRange(framesShown * pixelsPerFrame / pixels, 0.93f, 1.07f);
    }

    /// <summary>While she turns to the other side she still steps on, and she looks at the viewer in the middle of it.</summary>
    [Theory]
    [InlineData("right", "left")]
    [InlineData("left", "right")]
    public void SheTurnsAroundThroughTheSideThatShowsHerFace(string from, string to)
    {
        Vector2 way = from == "right" ? Right : Left;
        Go(way, 60);
        List<string> sides = [];

        for (int step = 0; step < 20; step++)
        {
            Go(-way, 1);
            Assert.Equal("run", animator.Shown.Motion);
            sides.Add(animator.Shown.Side.Name);
        }

        Assert.Contains("down", sides);
        Assert.DoesNotContain("up", sides);
        Assert.Equal(to, sides[^1]);
    }

    [Fact]
    public void EachPictureTurnsHerOnlyALittle()
    {
        Random random = new(Seed: 36);
        int sideBefore = animator.Shown.Side.Index;

        for (int way = 0; way < 300; way++)
        {
            Vector2 steering = ChooseSteering(random);
            int steps = random.Next(1, 40);

            for (int step = 0; step < steps; step++)
            {
                bool isGoing = IsGoing();
                Go(steering, 1);
                int side = animator.Shown.Side.Index;
                int turned = Math.Abs(side - sideBefore);
                turned = Math.Min(turned, SeenSide.Count - turned);

                // Standing and the ends of the stops are drawn only from four sides, which are up to two away from any other.
                Assert.InRange(turned, 0, isGoing && IsGoing() ? 2 : 4);
                sideBefore = side;
            }
        }

        bool IsGoing()
        {
            return animator.Shown.Motion is "run" or "walk";
        }
    }

    /// <summary>Whatever a player does, there is a picture for it, and as soon as she moves she is not standing in it.</summary>
    [Fact]
    public void AnyInputHasAPictureAndNoneIsLate()
    {
        const int MostStepsLate = 1;
        Random random = new(Seed: 7);
        int stepsLate = 0;
        HashSet<string> seen = [];

        for (int way = 0; way < 3000; way++)
        {
            Vector2 steering = ChooseSteering(random);
            int steps = random.Next(1, 30);

            for (int step = 0; step < steps; step++)
            {
                Go(steering, 1);
                bool isMoving = Vector2.Distance(walker.Feet, walker.PreviousFeet) > 0.01f && walker.WantedVelocity != Vector2.Zero;
                bool isStanding = animator.Shown.Motion is "stand" or "turn" || animator.Shown.Motion.StartsWith("stop", StringComparison.Ordinal);
                stepsLate = isMoving && isStanding ? stepsLate + 1 : 0;
                Assert.InRange(stepsLate, 0, MostStepsLate);
                seen.Add(animator.Shown.Motion);
            }
        }

        Assert.Empty(HeroMotion.SeenFromAllSides.Append(HeroMotion.Stand).Except(seen));
    }

    /// <summary>Against a wall there is no way, so running on the spot would look wrong.</summary>
    [Fact]
    public void SheStandsInFrontOfAWallThatStopsHer()
    {
        Walker blocked = new(TestFeel.ReadMap("...#", "...#", "...#"), TestFeel.Usual, new Vector2(1.5f, 1.5f), TestFeel.StepsPerSecond);
        HeroAnimator blockedAnimator = CreateAnimator(blocked);

        for (int step = 0; step < 120; step++)
        {
            blocked.Step(Right);
            blockedAnimator.Step(blocked, default);
        }

        Assert.Equal("stand-right", blockedAnimator.Player.Animation.Name);
    }

    /// <summary>Two keys at once press her against the wall, but she goes along it, and looks to where she goes.</summary>
    [Fact]
    public void AlongAWallSheLooksToWhereSheGoes()
    {
        Walker sliding = new(
            TestFeel.ReadMap([.. Enumerable.Repeat("...#", 40)]), TestFeel.Usual, new Vector2(1.5f, 1.5f), TestFeel.StepsPerSecond);
        HeroAnimator slidingAnimator = CreateAnimator(sliding);

        for (int step = 0; step < 90; step++)
        {
            sliding.Step(Right + Up);
            slidingAnimator.Step(sliding, default);
        }

        Assert.Equal("up", slidingAnimator.Shown.Side.Name);
    }

    /// <summary>A stick passes through walking on its way to running, and her first step must not begin twice.</summary>
    [Fact]
    public void AStickThatIsPushedSlowlyBeginsOnlyOneStep()
    {
        Go(Vector2.Zero, 1);
        float furthest = 0f;
        HashSet<string> seen = [];

        for (float strength = 0.1f; animator.Shown.Motion != "run"; strength = MathF.Min(strength + 0.12f, 1f))
        {
            Go(Right * strength, 1);
            seen.Add(animator.Shown.Motion);

            if (animator.Shown.Motion.StartsWith("start", StringComparison.Ordinal))
            {
                float way = animator.Player.Frame / animator.Player.Animation.FramesPerUnit!.Value;
                Assert.True(way >= furthest - (1f / PixelsPerTile), $"She went back from {furthest} to {way} tiles of her first step.");
                furthest = way;
            }
        }

        Assert.Equal(["run", "start", "start-walking"], seen.Order(StringComparer.Ordinal));
    }

    /// <summary>A key that is let go for a moment must not begin the step anew.</summary>
    [Fact]
    public void AShortStopGoesOnWithTheSameStep()
    {
        Go(Right, 60);

        while (animator.Shown.Motion == "run")
        {
            Go(Vector2.Zero, 1);
        }

        Assert.StartsWith("stop-", animator.Shown.Motion, StringComparison.Ordinal);
        Go(Right, 1);
        Assert.Equal("run", animator.Shown.Motion);
    }

    [Fact]
    public void AtAWallSheTurnsWhileSheStands()
    {
        Walker standing = new(TestFeel.ReadMap("#.#"), TestFeel.Usual, new Vector2(1.6875f, 0.5f), TestFeel.StepsPerSecond);
        standing.Step(Vector2.Zero);
        HeroAnimator standingAnimator = CreateAnimator(standing);
        List<string> names = [];

        for (int step = 0; step < 200; step++)
        {
            standing.Step(step < 60 ? Right : Vector2.Zero);
            standingAnimator.Step(standing, default);
            names.Add(standingAnimator.Shown.Motion);
        }

        Assert.Contains(HeroMotion.Turn, names);
        Assert.Equal("stand-right", standingAnimator.Player.Animation.Name);
    }

    /// <summary>Garbage in every step would make the game stutter when it is collected.</summary>
    [Fact]
    public void ChoosingPicturesMakesNoGarbage()
    {
        PlayRound();
        long before = GC.GetAllocatedBytesForCurrentThread();

        PlayRound();

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);

        void PlayRound()
        {
            Go(Right, 60);
            Go(Left * 0.4f, 60);
            Go(Up, 60);
            Go(Vector2.Zero, 60);
        }
    }

    /// <summary>A file that lacks a side would only fail once she turns there, so it is found while loading.</summary>
    [Fact]
    public void AMissingAnimationIsFoundWhileLoading()
    {
        using TemporaryDataFolder folder = new();
        folder.Change("animations/hero.json", "\"run-up-3\":", "\"run-upward\":");

        ShvlchckException exception = Assert.Throws<ShvlchckException>(() => GameFiles.Read(folder.Data, TestFeel.StepsPerSecond));

        Assert.Contains("run-up-3", exception.Message, StringComparison.Ordinal);
    }

    private static HeroAnimations LoadAnimations()
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        return HeroAnimations.Load(data, Rules);
    }

    private static HeroAnimator CreateAnimator(Walker walker)
    {
        return new HeroAnimator(Animations.Value, Rules, walker.Facing, TestFeel.StepsPerSecond);
    }

    private static Vector2 ChooseSteering(Random random)
    {
        float strength = random.Next(3) switch
        {
            0 => 0f,
            1 => 1f,
            _ => random.NextSingle(),
        };
        (float sin, float cos) = MathF.SinCos(random.Next(2) == 0 ? random.Next(8) * MathF.PI / 4f : random.NextSingle() * MathF.Tau);
        return new Vector2(cos, sin) * strength;
    }

    /// <summary>Lists what shows, without the first steps in which she still turns.</summary>
    private List<string> ListMotionsAfterTurning(Vector2 steering, int steps)
    {
        List<string> names = [];

        for (int step = 0; step < steps; step++)
        {
            Go(steering, 1);
            string name = animator.Player.Animation.Name;

            if (animator.Shown.Side.Name == "right" && names.LastOrDefault() != name)
            {
                names.Add(name);
            }
        }

        return names;
    }

    private void Go(Vector2 steering, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            walker.Step(steering);
            animator.Step(walker, default);
        }
    }
}
