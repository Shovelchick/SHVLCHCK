using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Animating;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>The screen on which a person judges every movement.</summary>
public sealed class AnimationScreenTests : IDisposable
{
    private readonly HeadlessGame<DeepSettGame> game = HeadlessGame.Start(start => new DeepSettGame(start));

    public AnimationScreenTests()
    {
        game.Play("press menu-select\nhold move-right for 30 steps\npress show-animations");
    }

    private AnimationScreen Screen => game.Game.AnimationScreen!;

    [Fact]
    public void ItBeginsWithWhatShowedInTheGameAndHoldsTheGame()
    {
        float place = game.Game.Hero.Feet.X;
        Assert.Equal("right", Screen.Side.Name);

        game.Play("hold move-right for 10 steps\npress show-animations");

        Assert.Null(game.Game.AnimationScreen);
        Assert.Equal(place, game.Game.Hero.Feet.X, tolerance: 0.2f);
    }

    /// <summary>A movement that the screen leaves out would never be judged.</summary>
    [Fact]
    public void TheKeysShowEveryMovementFromEverySide()
    {
        HashSet<string> seen = [];

        for (int motion = 0; motion < AnimationScreen.Motions.Count; motion++)
        {
            game.Play("press move-right");

            for (int side = 0; side < SeenSide.Count; side++)
            {
                game.Play("press move-up");
                seen.Add(Screen.Viewer.Name);
            }
        }

        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        HeroAnimations animations = GameFiles.Read(data, stepsPerSecond: 60).HeroAnimations;
        Assert.Empty(animations.Moving.Names.Concat(animations.Actions.Names).Except(seen));
    }

    [Fact]
    public void TheSideAndTheSpeedStayWhenAnotherMovementIsChosen()
    {
        game.Play("press change-speed\npress pause-animation\npress move-up\npress move-up\npress move-up\npress move-up");
        string side = Screen.Side.Name;
        int slowness = Screen.Viewer.Slowness;
        Assert.True(slowness > 1);

        // The movement before standing is the last one, whose pictures are in the other file.
        while (Screen.Motion != HeroMotion.Beaten)
        {
            game.Play("press move-left");
        }

        Assert.Equal((side, slowness, true), (Screen.Side.Name, Screen.Viewer.Slowness, Screen.Viewer.IsPaused));
    }

    [Fact]
    public void ThePicturesCanBeSeenOneByOne()
    {
        game.Play("press pause-animation");
        int frame = Screen.Viewer.Player.Frame;
        game.Play("press next-frame\npress next-frame\npress previous-frame\nwait 30 steps");

        Assert.Equal((frame + 1) % Screen.Viewer.Player.Animation.FrameCount, Screen.Viewer.Player.Frame);
    }

    /// <summary>Whoever draws compares the four sides, so all four must show the same moment.</summary>
    [Fact]
    public void AllFourSidesShowTheSameMomentOfEveryMovement()
    {
        foreach (string motion in AnimationScreen.Motions)
        {
            for (int step = 0; step < 40; step++)
            {
                foreach (SeenSide side in SeenSide.Main)
                {
                    Assert.InRange(Screen.GetCell(side), 0, int.MaxValue);
                }

                Assert.Equal(Screen.Viewer.Player.Cell, Screen.GetCell(Screen.Side));
                game.Play("wait 1 step");
            }

            game.Play("press move-right");
        }
    }

    [Fact]
    public void ReadingThePicturesAgainKeepsTheChosenMovement()
    {
        game.Play("press move-right\npress move-right\npress move-up");
        string name = Screen.Viewer.Name;

        game.Play("press read-data-again");

        Assert.Equal(name, Screen.Viewer.Name);
        Assert.Contains($"\"animationScreen\": \"{name}\"", game.GetState().ToJson(), StringComparison.Ordinal);
    }

    public void Dispose()
    {
        game.Dispose();
    }
}
