using Shvlchck.Engine;
using Shvlchck.Games.Pong;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Pong.Tests;

/// <summary>Plays the real game with its real data, without a window.</summary>
public sealed class PongGameTests
{
    [Fact]
    public void TheGameStartsAtTheTitleAndAButtonStartsAMatch()
    {
        using HeadlessGame<PongGame> game = StartGame();
        game.Play("wait 60 steps");
        Assert.Equal(Screen.Title, game.Game.Screen);

        game.Play("press start");

        Assert.Equal(Screen.Playing, game.Game.Screen);
    }

    [Fact]
    public void NothingMovesDuringAPause()
    {
        using HeadlessGame<PongGame> game = StartGame();
        game.Play("press start\nwait 90 steps\npress pause");
        float ballX = game.Game.Match.Ball.X;

        game.Play("hold move-up for 60 steps");

        Assert.Equal(Screen.Paused, game.Game.Screen);
        Assert.Equal((ballX, 0f), (game.Game.Match.Ball.X, game.Game.Match.PlayerPaddle.Y));
        Assert.Equal(ballX, game.Game.Match.Ball.PreviousX);

        game.Play("press pause\nwait 1 step");
        Assert.Equal(Screen.Playing, game.Game.Screen);
    }

    [Fact]
    public void SwitchingToAnotherWindowPausesUntilThePlayerGoesOn()
    {
        using HeadlessGame<PongGame> game = StartGame();
        game.Play("lose focus\nwait 1 step");
        Assert.Equal(Screen.Title, game.Game.Screen);

        game.Play("press start\nwait 90 steps\nlose focus\nwait 1 step");
        float ballX = game.Game.Match.Ball.X;
        game.Play("wait 60 steps\nlose focus\nwait 60 steps");
        Assert.Equal((Screen.Paused, ballX), (game.Game.Screen, game.Game.Match.Ball.X));

        game.Play("press pause");
        Assert.Equal(Screen.Playing, game.Game.Screen);
    }

    [Fact]
    public void ThePauseCanEndTheMatch()
    {
        using HeadlessGame<PongGame> game = StartGame();

        game.Play("press start\npress pause\npress quit");

        Assert.Equal(Screen.Title, game.Game.Screen);
        Assert.False(game.IsClosed);
    }

    [Fact]
    public void QuittingAtTheTitleClosesTheGame()
    {
        using HeadlessGame<PongGame> game = StartGame();

        game.Play("press quit");

        Assert.True(game.IsClosed);
    }

    [Fact]
    public void ThePaddleMovesWithTheKeys()
    {
        using HeadlessGame<PongGame> game = StartGame();

        game.Play("press start\nhold move-down for 20 steps");

        Assert.True(game.Game.Match.PlayerPaddle.Y < 0f);
    }

    [Fact]
    public void TheWinnerScreenAppearsAndIgnoresButtonsForAMoment()
    {
        using HeadlessGame<PongGame> game = StartGame();
        game.Play("press start\nhold move-up for 120 steps");

        while (game.Game.Screen == Screen.Playing && game.StepCount < 20_000)
        {
            game.Play("wait 1 step");
        }

        Assert.Equal(Screen.Winner, game.Game.Screen);
        Assert.Equal(Side.Computer, game.Game.Match.Winner);

        game.Play("press start");
        Assert.Equal(Screen.Winner, game.Game.Screen);

        game.Play("wait 90 steps\npress start");
        Assert.Equal(Screen.Title, game.Game.Screen);
    }

    [Fact]
    public void TheLicensesCanBeOpenedDuringTheGame()
    {
        using HeadlessGame<PongGame> game = StartGame();

        // Without a window nothing opens, but the action must exist and the game must go on.
        game.Play("press show-licenses\nwait 1 step");

        Assert.Equal(3, game.StepCount);
    }

    [Fact]
    public void AHitIsHeard()
    {
        using HeadlessGame<PongGame> game = StartGame();
        game.Play("press start");

        while (!game.Game.Match.HasHitPaddle && game.StepCount < 20_000)
        {
            game.Play("wait 1 step");
        }

        Assert.Contains(
            game.PlayedSounds, sound => sound is { File: "sounds/paddle.wav", Volume: > 0f } && sound.Step == game.StepCount);
    }

    /// <summary>When a record in DataFiles.cs changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertAreCurrent(
            (RulesFile.Format.CreateSchema(), "games/Pong/src/schemas/rules.schema.json"),
            (LookFile.Format.CreateSchema(), "games/Pong/src/schemas/look.schema.json"),
            (TextsFile.Format.CreateSchema(), "games/Pong/src/schemas/texts.schema.json"),
            (SoundsFile.Format.CreateSchema(), "games/Pong/src/schemas/sounds.schema.json"));
    }

    private static HeadlessGame<PongGame> StartGame()
    {
        return HeadlessGame.Start(start => new PongGame(start), seed: 1);
    }
}
