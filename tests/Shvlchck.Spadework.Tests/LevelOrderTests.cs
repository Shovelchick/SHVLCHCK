using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;

namespace Shvlchck.Spadework.Tests;

/// <summary>After a level come its results, and then the next one. The levels here are the <see cref="ShortLevels"/>.</summary>
public sealed class LevelOrderTests : IDisposable
{
    private readonly TemporaryDataFolder files = new();

    public LevelOrderTests()
    {
        ShortLevels.Use(files);
    }

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void TheResultsLeadToTheNextLevel()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);

        game.Play(ShortLevels.WaitForTheResults);
        Assert.Equal(GameScreen.Results, game.Game.Flow.Screen);
        Assert.Equal("Next level", game.Game.Flow.Menu!.SelectedItem.Text);
        game.Play("hold menu-select for 1 step");

        RoomRun room = game.Game.Room;
        Assert.Equal((ShortLevels.SecondName, false), (room.Level.Name, room.IsFinished));
        Assert.Equal((room.Level.Start, Vector2.Zero), (room.Character.Feet, room.Character.Speed));
    }

    /// <summary>Someone who pressed jump just as she reached the exit must still see her at the door, and then the results.</summary>
    [Fact]
    public void TheResultsWaitAMomentBeforeTheyShowAndCanBeChosenFrom()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);

        game.Play("press menu-select\nwait 30 steps");
        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);

        game.Play("wait 45 steps");
        Assert.Equal(GameScreen.Results, game.Game.Flow.Screen);
        game.Play("press menu-select\npress restart");
        Assert.Equal((GameScreen.Results, true), (game.Game.Flow.Screen, game.Game.Room.IsFinished));
    }

    [Fact]
    public void TheRestartKeyStartsTheLevelAgainFromTheResults()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);

        game.Play($"{ShortLevels.WaitForTheResults}\npress restart");

        Assert.Equal((GameScreen.Playing, false), (game.Game.Flow.Screen, game.Game.Room.IsFinished));
        Assert.Equal(ShortLevels.FirstName, game.Game.Room.Level.Name);
    }

    [Fact]
    public void AfterTheLastLevelThereIsNoNextOne()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        Assert.False(game.Game.Flow.IsLastLevel);
        WalkToTheExit(game);
        game.Play($"{ShortLevels.WaitForTheResults}\npress menu-select");
        Assert.True(game.Game.Flow.IsLastLevel);
        WalkToTheExit(game);

        game.Play(ShortLevels.WaitForTheResults);

        Assert.Equal("You did it!", game.Game.Flow.Menu!.Screen.Heading);
        game.Play("press menu-select");
        Assert.Equal(GameScreen.Levels, game.Game.Flow.Screen);
    }

    [Fact]
    public void ALevelForTryingThingsOutIsTheLastOneAndIsNotKept()
    {
        MakeTheSecondLevelOneForTryingThingsOut();
        using HeadlessGame<SpadeworkGame> game = Start();
        game.Play("press next-level");
        Assert.Equal(ShortLevels.SecondName, game.Game.Room.Level.Name);
        Assert.True(game.Game.Flow.IsLastLevel);
        WalkToTheExit(game);

        game.Play($"{ShortLevels.WaitForTheResults}\npress menu-select");

        Assert.Equal(GameScreen.Levels, game.Game.Flow.Screen);
        Assert.Equal([ShortLevels.FirstName, "Back"], game.Game.Flow.Menu!.Screen.Items.Select(item => item.Text));
        Assert.Null(game.Game.Flow.FindFinished(0));
        Assert.Null(game.Game.Flow.FindFinished(1));
    }

    /// <summary>The file has nothing that a level needs, so reading it at all would stop the game.</summary>
    [Fact]
    public void AnExportedGameDoesNotReadTheLevelsForTryingThingsOut()
    {
        MakeTheSecondLevelOneForTryingThingsOut();
        files.Add(ShortLevels.SecondFile, "{}");

        Assert.Throws<ShvlchckException>(() => Start());

        using HeadlessGame<SpadeworkGame> game = Start(isExported: true);
        WalkToTheExit(game);
        game.Play(ShortLevels.WaitForTheResults);
        Assert.Equal("You did it!", game.Game.Flow.Menu!.Screen.Heading);
    }

    private static void WalkToTheExit(HeadlessGame<SpadeworkGame> game)
    {
        if (game.Game.Flow.Screen == GameScreen.Title)
        {
            game.EnterFirstLevel();
        }

        game.Play("hold move-right for 12 steps");
        Assert.True(game.Game.Room.IsFinished);
    }

    private void MakeTheSecondLevelOneForTryingThingsOut()
    {
        files.Change("levels.json", $", \"{ShortLevels.SecondFile}\"]", $"], \"testLevels\": [\"{ShortLevels.SecondFile}\"]");
    }

    private HeadlessGame<SpadeworkGame> Start(bool isExported = false)
    {
        return HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data, isExported: isExported);
    }
}
