namespace Shvlchck.Animation.Tests;

public sealed class AnimationViewerTests
{
    private readonly AnimationViewer viewer = new(CreateAnimations(), slownesses: [1, 4], stepsPerSecond: 60, stepsAfterEnd: 2);

    /// <summary>What comes next shows for a moment, so that a person can judge how the two fit together.</summary>
    [Fact]
    public void AnAnimationWithAnEndPlaysAgainAndAgain()
    {
        Assert.Equal(("a", 0), GetShown());
        Assert.Equal([("a", 1), ("a", 2), ("a", 3), ("b", 0), ("b", 1), ("b", 2), ("a", 0), ("a", 1)], Play(8));
        Assert.Equal("a", viewer.Name);
    }

    [Fact]
    public void SlowMotionShowsEachFrameLonger()
    {
        viewer.ChangeSpeed();
        Assert.Equal(4, viewer.Slowness);
        Assert.Equal([1, 1, 1, 1, 2, 2, 2, 2, 3], Play(9).Select(shown => shown.Frame));

        viewer.ChangeSpeed();
        Assert.Equal(1, viewer.Slowness);
    }

    [Fact]
    public void ChoosingGoesAroundInBothDirections()
    {
        viewer.Choose(-1);
        Assert.Equal("c", viewer.Name);
        viewer.Choose(1);
        Assert.Equal("a", viewer.Name);
        viewer.Choose("b");
        Assert.Equal("b", viewer.Name);
        viewer.Choose("nothing");
        Assert.Equal("b", viewer.Name);
    }

    [Fact]
    public void FrameByFrameStopsAndGoesInBothDirections()
    {
        viewer.MoveByFrame(1);
        Assert.Equal(("a", 1), GetShown());
        Assert.True(viewer.IsPaused);
        Assert.Equal([("a", 1), ("a", 1)], Play(2));

        viewer.MoveByFrame(-1);
        viewer.MoveByFrame(-1);
        Assert.Equal(("a", 3), GetShown());

        viewer.TogglePause();
        Assert.Equal([("b", 0)], Play(1));

        // The next animation is not a part of this one.
        viewer.MoveByFrame(1);
        Assert.Equal(("a", 0), GetShown());
    }

    /// <summary>A person who turns the character around wants to compare the same moment from every side.</summary>
    [Fact]
    public void AnotherSideShowsTheSameFrameIfItHasIt()
    {
        Play(2);
        viewer.ChooseAtSameFrame("b");
        Assert.Equal(("b", 2), GetShown());

        viewer.Choose("c");
        Play(5);
        viewer.ChooseAtSameFrame("a");
        Assert.Equal(("a", 0), GetShown());

        // What comes after the end is not a frame of the chosen animation.
        Play(6);
        Assert.Equal(("b", 2), GetShown());
        viewer.ChooseAtSameFrame("c");
        Assert.Equal(("c", 0), GetShown());
        Assert.Throws<ArgumentException>(() => viewer.ChooseAtSameFrame("nothing"));
    }

    /// <summary>The marks in the ground have to move as the feet do, or nobody could see whether the feet slide.</summary>
    [Fact]
    public void TheGroundMovesWithTheFrames()
    {
        viewer.Choose("c");
        Play(30);
        Assert.Equal(3d, viewer.Distance, 5);
        Assert.Equal(30 % 8, GetShown().Frame);

        viewer.MoveByFrame(1);
        Assert.Equal(3.1d, viewer.Distance, 5);
        viewer.MoveByFrame(-1);
        Assert.Equal(3d, viewer.Distance, 5);
    }

    private static AnimationSheet CreateAnimations()
    {
        return TestAnimations.CreateSheet(
            ("a", TestAnimations.Create(4, next: new NextEntry { Animation = "b", Frame = 0 })),
            ("b", TestAnimations.Create(3, repeats: true)),
            ("c", TestAnimations.Create(8, framesPerUnit: 10f, repeats: true)));
    }

    private List<(string Name, int Frame)> Play(int steps)
    {
        List<(string, int)> shown = [];

        for (int step = 0; step < steps; step++)
        {
            viewer.Step();
            shown.Add(GetShown());
        }

        return shown;
    }

    private (string Name, int Frame) GetShown()
    {
        return (viewer.Player.Animation.Name, viewer.Player.Frame);
    }
}
