namespace Shvlchck.Animation.Tests;

public sealed class AnimationPlayerTests
{
    private const int StepsPerSecond = 60;

    [Theory]
    [InlineData(60f, new[] { 0, 1, 2, 3, 4, 5 })]
    [InlineData(30f, new[] { 0, 0, 1, 1, 2, 2 })]
    [InlineData(24f, new[] { 0, 0, 0, 1, 1, 2 })]
    [InlineData(120f, new[] { 0, 2, 4, 6, 8, 10 })]
    public void EachStepShowsTheFrameOfItsTime(float framesPerSecond, int[] expected)
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(20, framesPerSecond));

        Assert.Equal(expected, Enumerable.Range(0, expected.Length).Select(_ => Step(player)));
        Assert.Equal(100 + expected[^1], player.Cell);
    }

    /// <summary>A tenth of a frame has no exact binary number, so adding it up would be a little off after some time.</summary>
    [Fact]
    public void AFrameNeverComesAStepLateBecauseOfRounding()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(50, framesPerSecond: 6f, repeats: true));

        for (int step = 0; step < 100_000; step++)
        {
            Assert.Equal(step / 10 % 50, Step(player));
        }
    }

    [Fact]
    public void FramesOfDistanceFollowTheDistanceAndNotTheTime()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(16, framesPerUnit: 16f, repeats: true));

        Assert.Equal(0, Step(player, 0.5f));
        Assert.Equal(1, Step(player, 0.0625f));
        Assert.Equal(1, Step(player, 0f));
        Assert.Equal(1, Step(player, 0.03125f));
        Assert.Equal(2, Step(player, 0.03125f));

        // Going left is just as far.
        Assert.Equal(6, Step(player, -0.25f));
        Assert.Equal(6, Step(player, 1f));
    }

    [Fact]
    public void AnAnimationThatRepeatsNeverEnds()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(3, repeats: true));

        Assert.Equal([0, 1, 2, 0, 1, 2, 0], Enumerable.Range(0, 7).Select(_ => Step(player)));
        Assert.False(player.HasEnded);
    }

    [Fact]
    public void WithoutANextOneTheLastFrameStays()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(3));

        Assert.Equal([0, 1, 2], Enumerable.Range(0, 3).Select(_ => Step(player)));
        Assert.False(player.HasEnded);
        Assert.Equal([2, 2], Enumerable.Range(0, 2).Select(_ => Step(player)));
        Assert.True(player.HasEnded);

        player.Play("test");
        Assert.False(player.HasEnded);
    }

    [Fact]
    public void TheNextAnimationBeginsRightAfterTheLastFrame()
    {
        AnimationPlayer player = CreatePlayer(
            TestAnimations.Create(2, next: new NextEntry { Animation = "other", Frame = 3 }), TestAnimations.Create(10));

        Assert.Equal(
            [("test", 0), ("test", 1), ("other", 3), ("other", 4)],
            Enumerable.Range(0, 4).Select(_ => (Frame: Step(player), player.Animation.Name)).Select(shown => (shown.Name, shown.Frame)));
    }

    /// <summary>Otherwise the feet would slide a little whenever running begins.</summary>
    [Fact]
    public void TheDistanceBeyondTheEndCountsForTheNextAnimation()
    {
        AnimationPlayer player = CreatePlayer(
            TestAnimations.Create(4, framesPerUnit: 1f, next: new NextEntry { Animation = "other", Frame = 5 }),
            TestAnimations.Create(20, framesPerUnit: 1f, repeats: true));

        Step(player);
        Assert.Equal(3, Step(player, 3f));
        Assert.Equal(7, Step(player, 3f));
        Assert.Equal("other", player.Animation.Name);
    }

    /// <summary>A quick step can go over many frames, and a sound that belongs to one of them must still play.</summary>
    [Fact]
    public void EveryMomentIsReportedOnceInTheStepThatReachesIt()
    {
        AnimationPlayer player = CreatePlayer(
            TestAnimations.Create(8, framesPerUnit: 1f, repeats: true, moments: [("first", 0), ("middle", 4), ("late", 7)]));

        Assert.Equal(["first"], GetMoments(0f));
        Assert.Empty(GetMoments(3f));
        Assert.Equal(["middle"], GetMoments(1f));
        Assert.Empty(GetMoments(0.5f));
        Assert.Equal(["late", "first"], GetMoments(4f));
        Assert.Equal(["middle", "late", "first", "middle"], GetMoments(12f));

        IReadOnlyList<string> GetMoments(float distance)
        {
            player.Step(distance);
            return [.. player.Moments];
        }
    }

    [Fact]
    public void MomentsAroundTheEndBelongToTheirOwnAnimation()
    {
        AnimationPlayer player = CreatePlayer(
            TestAnimations.Create(2, framesPerSecond: 180f, next: new NextEntry { Animation = "other", Frame = 1 }, moments: ("end", 1)),
            TestAnimations.Create(9, framesPerSecond: 180f, moments: [("before", 0), ("start", 1), ("after", 2), ("later", 3)]));

        player.Step(0f);
        player.Step(0f);

        Assert.Equal(("other", 2), (player.Animation.Name, player.Frame));
        Assert.Equal(["end", "start", "after"], player.Moments);
    }

    /// <summary>The character is drawn between two steps then, and its foot has to stay on the ground there too.</summary>
    [Fact]
    public void BetweenTwoStepsFramesOfDistanceFitThePlaceBetween()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(20, framesPerUnit: 1f, repeats: true), TestAnimations.Create(5));
        Step(player);
        Step(player, 17f);
        Step(player, 6f);

        Assert.Equal([117, 118, 101, 103], new[] { 0f, 0.25f, 0.75f, 1f }.Select(player.GetCellBetweenSteps));

        player.Play("other");
        Step(player);
        Step(player);
        Assert.Equal(101, player.GetCellBetweenSteps(0f));
    }

    /// <summary>A character that turns while it walks must not begin a new step, or its feet would slide.</summary>
    [Fact]
    public void AnotherSideGoesOnAtTheSamePlace()
    {
        AnimationSheet sheet = TestAnimations.CreateSheet(
            ("down", TestAnimations.Create(8, framesPerUnit: 10f, repeats: true, moments: ("foot-down", 2))),
            ("right", TestAnimations.Create(8, framesPerUnit: 10f, repeats: true, moments: ("foot-down", 2))));
        AnimationPlayer turning = new(sheet, "down", StepsPerSecond);
        AnimationPlayer straight = new(sheet, "down", StepsPerSecond);

        for (int step = 0; step < 200; step++)
        {
            turning.ContinueAs(step % 3 == 0 ? "right" : "down");
            Assert.Equal(Step(straight, 0.07f), Step(turning, 0.07f));
            Assert.Equal(straight.GetCellBetweenSteps(0.3f), turning.GetCellBetweenSteps(0.3f));
            Assert.Equal(straight.Moments, turning.Moments);
        }

        turning.ContinueAs("right");
        Assert.Equal("right", turning.Animation.Name);
    }

    [Fact]
    public void AnAnimationWithOtherFramesOrTimingCannotGoOnAtTheSamePlace()
    {
        AnimationSheet sheet = TestAnimations.CreateSheet(
            ("long", TestAnimations.Create(6)),
            ("short", TestAnimations.Create(3)),
            ("slow", TestAnimations.Create(6, framesPerSecond: 30f)),
            ("loop", TestAnimations.Create(6, repeats: true)),
            ("short-loop", TestAnimations.Create(5, repeats: true)));
        AnimationPlayer player = new(sheet, "long", StepsPerSecond);
        Step(player);
        Step(player);
        Step(player);
        player.ContinueAs("short");
        player.Play("long", 3);

        Assert.Contains("frame 3", Assert.Throws<ArgumentException>(() => player.ContinueAs("short")).Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => player.ContinueAs("slow"));
        Assert.Throws<ArgumentException>(() => player.ContinueAs("loop"));
        Assert.Throws<ArgumentException>(() => player.ContinueAs("nothing"));
        Assert.Equal(("long", 3), (player.Animation.Name, player.Frame));

        player.Play("loop");
        Assert.Throws<ArgumentException>(() => player.ContinueAs("short-loop"));
    }

    [Fact]
    public void AWrongNameOrFrameIsAnError()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(3));

        Assert.Contains("test", Assert.Throws<ArgumentException>(() => player.Play("nothing")).Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => player.Play("test", 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.Play("test", -1));
    }

    /// <summary>A broken distance would stop the animation for good, far away from the mistake.</summary>
    [Fact]
    public void ADistanceThatIsNoNumberIsRefused()
    {
        AnimationPlayer player = CreatePlayer(TestAnimations.Create(3));

        Assert.Contains("ordinary number", Assert.Throws<ArgumentException>(() => player.Step(float.NaN)).Message);
    }

    [Fact]
    public void PlayingAndAskingForMomentsMakesNoGarbage()
    {
        AnimationPlayer player = CreatePlayer(
            TestAnimations.Create(8, framesPerUnit: 1f, repeats: true, moments: [("first", 0), ("middle", 4), ("late", 7)]));
        PlayAWhile(player);

        long before = GC.GetAllocatedBytesForCurrentThread();
        PlayAWhile(player);

        Assert.Equal(before, GC.GetAllocatedBytesForCurrentThread());
    }

    private static void PlayAWhile(AnimationPlayer player)
    {
        for (int step = 0; step < 1000; step++)
        {
            player.Step(0.3f);
            player.Animation.FindFrame("middle", player.Frame);
            player.Animation.FindLastMoment(player.Frame, "first", "late");
        }
    }

    private static AnimationPlayer CreatePlayer(AnimationEntry animation, AnimationEntry? other = null)
    {
        return new AnimationPlayer(
            TestAnimations.CreateSheet(("test", animation), ("other", other ?? TestAnimations.Create(1))), "test", StepsPerSecond);
    }

    private static int Step(AnimationPlayer player, float distance = 0f)
    {
        player.Step(distance);
        return player.Frame;
    }
}
