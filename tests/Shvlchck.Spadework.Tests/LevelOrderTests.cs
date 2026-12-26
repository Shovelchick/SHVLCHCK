using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;

namespace Shvlchck.Spadework.Tests;

/// <summary>After a level comes the next one. The levels here are two small rooms with the exit next to the start.</summary>
public sealed class LevelOrderTests : IDisposable
{
    private const string FirstName = "Test room";
    private const string SecondName = "Second room";
    private const string FirstFile = "levels/test-room.json";
    private const string SecondFile = "levels/second-room.json";

    /// <summary>Longer than the wait that look.json asks for before a jump leads on.</summary>
    private const string WaitForTheScreen = "wait 70 steps";

    private readonly TemporaryDataFolder files = new();

    public LevelOrderTests()
    {
        files.Change(FirstFile, "E...................", "....................");
        files.Change(FirstFile, ".S.rR#Ll.d#b..d##...", ".SErR#Ll.d#b..d##...");
        files.Add(SecondFile, File.ReadAllText(files.GetPath(FirstFile)).Replace(FirstName, SecondName, StringComparison.Ordinal));
        files.Change("levels.json", $"[\"{FirstFile}\"]", $"[\"{FirstFile}\", \"{SecondFile}\"]");
    }

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void AJumpAfterTheExitLeadsToTheNextLevel()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);

        game.Play($"{WaitForTheScreen}\npress jump");

        RoomRun room = game.Game.Room;
        Assert.Equal((SecondName, false), (room.Level.Name, room.IsFinished));

        // The press that led on is not a jump in the new level.
        Assert.Equal((room.Level.Start, Vector2.Zero), (room.Character.Feet, room.Character.Speed));
    }

    /// <summary>Someone who pressed jump just as she reached the exit must still see what the screen says.</summary>
    [Fact]
    public void AJumpRightAfterTheExitDoesNotLeadOnYet()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);

        game.Play("press jump\nwait 30 steps");

        Assert.Equal((FirstName, true), (game.Game.Room.Level.Name, game.Game.Room.IsFinished));
    }

    [Fact]
    public void AfterTheLastLevelTheFirstOneComesAgain()
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        Assert.False(game.Game.IsLastLevel);
        WalkToTheExit(game);
        game.Play($"{WaitForTheScreen}\npress jump");
        Assert.True(game.Game.IsLastLevel);
        WalkToTheExit(game);

        game.Play($"{WaitForTheScreen}\npress jump");

        Assert.Equal(FirstName, game.Game.Room.Level.Name);
    }

    [Theory]
    [InlineData(false, "Level finished!")]
    [InlineData(true, "That was the last level!")]
    public void TheScreenSaysWhetherAnotherLevelComes(bool isLastLevel, string expected)
    {
        using HeadlessGame<SpadeworkGame> game = Start();
        WalkToTheExit(game);
        StatusLine status = new(LookFile.Read(files.Data).Texts);

        Assert.StartsWith(expected, status.GetContent(game.Game.Room, isLastLevel));
    }

    [Fact]
    public void ALevelForTryingThingsOutLeadsBackToTheFirstLevel()
    {
        MakeTheSecondLevelOneForTryingThingsOut();
        using HeadlessGame<SpadeworkGame> game = Start();
        Assert.True(game.Game.IsLastLevel);
        game.Play("press next-level");
        Assert.Equal(SecondName, game.Game.Room.Level.Name);
        WalkToTheExit(game);

        game.Play($"{WaitForTheScreen}\npress jump");

        Assert.Equal(FirstName, game.Game.Room.Level.Name);
    }

    /// <summary>The file has nothing that a level needs, so reading it at all would stop the game.</summary>
    [Fact]
    public void AnExportedGameDoesNotReadTheLevelsForTryingThingsOut()
    {
        MakeTheSecondLevelOneForTryingThingsOut();
        files.Add(SecondFile, "{}");

        Assert.Throws<ShvlchckException>(() => Start());

        using HeadlessGame<SpadeworkGame> game = Start(isExported: true);
        WalkToTheExit(game);
        game.Play($"{WaitForTheScreen}\npress jump");
        Assert.Equal(FirstName, game.Game.Room.Level.Name);
    }

    private static void WalkToTheExit(HeadlessGame<SpadeworkGame> game)
    {
        game.Play("hold move-right for 12 steps");
        Assert.True(game.Game.Room.IsFinished);
    }

    private void MakeTheSecondLevelOneForTryingThingsOut()
    {
        files.Change("levels.json", $", \"{SecondFile}\"]", $"], \"testLevels\": [\"{SecondFile}\"]");
    }

    private HeadlessGame<SpadeworkGame> Start(bool isExported = false)
    {
        return HeadlessGame.Start(start => new SpadeworkGame(start), data: files.Data, isExported: isExported);
    }
}
