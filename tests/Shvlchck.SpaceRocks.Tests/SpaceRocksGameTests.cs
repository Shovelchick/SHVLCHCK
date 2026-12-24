using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.SpaceRocks;
using Shvlchck.Tests.Shared;

namespace Shvlchck.SpaceRocks.Tests;

/// <summary>Plays the real game with its real data, without a window.</summary>
public sealed class SpaceRocksGameTests
{
    [Fact]
    public void TheBasketCatchesTheStarThatItFollows()
    {
        using HeadlessGame<SpaceRocksGame> game = HeadlessGame.Start(start => new SpaceRocksGame(start), seed: 1);
        game.Play("wait 1 step");

        while (game.Game.Match is { Score: 0, IsOver: false } match)
        {
            game.Play(match.Stars[0].X < match.BasketX ? "hold move-left for 1 step" : "hold move-right for 1 step");
        }

        Assert.Equal((1, false), (game.Game.Match.Score, game.Game.Match.IsOver));
    }

    [Fact]
    public void AGameThatNobodyPlaysEndsAndCanStartAgain()
    {
        using HeadlessGame<SpaceRocksGame> game = HeadlessGame.Start(start => new SpaceRocksGame(start), seed: 1);

        game.Play("wait 3000 steps");
        Assert.True(game.Game.Match.IsOver);
        Assert.All(game.Game.Match.Stars, star => Assert.Equal(star.PreviousY, star.Y));

        game.Play("press start");
        Assert.False(game.Game.Match.IsOver);
    }

    [Fact]
    public void TheBestScoreIsStillThereAfterARestart()
    {
        PlayerFiles playerFiles = PlayerFiles.InMemory();
        new BestScore(playerFiles).Offer(7);

        using HeadlessGame<SpaceRocksGame> game = HeadlessGame.Start(start => new SpaceRocksGame(start), playerFiles: playerFiles);

        Assert.Equal(7, game.Game.BestScore.Points);
    }

    /// <summary>When a record in DataFiles.cs changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheLicensesCanBeOpenedDuringTheGame()
    {
        using HeadlessGame<SpaceRocksGame> game = HeadlessGame.Start(start => new SpaceRocksGame(start), seed: 1);

        // Without a window nothing opens, but the action must exist and the game must go on.
        game.Play("press show-licenses\nwait 1 step");

        Assert.Equal(3, game.StepCount);
    }

    [Fact]
    public void TheSavedSchemasAreCurrent()
    {
        SavedSchema.AssertIsCurrent(RulesFile.Format.CreateSchema(), "games/SpaceRocks/src/schemas/rules.schema.json");
        SavedSchema.AssertIsCurrent(LookFile.Format.CreateSchema(), "games/SpaceRocks/src/schemas/look.schema.json");
    }
}
