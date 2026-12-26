using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>What an assistant can read that does not see the picture.</summary>
public sealed class RoomReportTests
{
    [Fact]
    public void TheSurroundingsShowWhatIsThereNow()
    {
        RoomPlayer player = new(
            "...........",
            ".....V.....",
            "...........",
            "..o........",
            ".S%s.^CF.EB",
            "###########");
        player.Hold(2);

        // Her tile is the middle one of 29, and the seventh row from the top.
        Assert.Equal("~~~~~~~~~~~~~.@%%.^Cf.Eb~~~~~", RoomReport.DrawSurroundings(player.Room)[6]);
        Assert.Equal("~~~~~~~~~~~~~..o........~~~~~", RoomReport.DrawSurroundings(player.Room)[5]);

        player.HoldUntil(() => player.Room.Digger.DugCount == 1, dig: true);
        Assert.Equal("@.%", RoomReport.DrawSurroundings(player.Room)[6][14..17]);
    }

    [Fact]
    public void TheEventsOfAStepAreThereForExactlyThisStep()
    {
        RoomPlayer player = new(
            ".....",
            ".....",
            ".....",
            ".....",
            ".S...",
            "#####");
        player.Hold(2).Hold(1, jump: true);
        RoomEvent jumped = Assert.Single(player.Room.Events.Current);
        Assert.Equal((RoomEventKind.Jumped, 3), (jumped.Kind, jumped.Step));

        player.Hold(1);

        Assert.Empty(player.Room.Events.Current);
        Assert.Equal([jumped], player.Room.Events.Recent);
    }

    /// <summary>Someone who reads the state only now and then still learns what happened before.</summary>
    [Fact]
    public void OnlyTheLatestEventsAreRemembered()
    {
        RoomEvents events = new();

        for (int step = 0; step < 20; step++)
        {
            events.BeginStep();
            events.Add(RoomEventKind.SeedCollected, new(step, 0f));
        }

        Assert.Equal(Enumerable.Range(8, 12).Select(step => (float)step), events.Recent.Select(roomEvent => roomEvent.Place.X));
    }

    /// <summary>This is the real game and its long level, so it also shows that an assistant can read all of it.</summary>
    [Fact]
    public void TheStateOfTheGameHasEverythingInTheLevel()
    {
        using HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(start => new SpadeworkGame(start));
        game.EnterFirstLevel();
        game.Play("wait 5 steps\npress dig");

        JsonNode state = JsonNode.Parse(game.GetState().ToJson())!;

        Assert.Equal(
            ("digInFront", 3, false, 0, false),
            ((string)state["action"]!, (int)state["hitsLeft"]!, (bool)state["isSafe"]!, (int)state["falls"]!, (bool)state["isFinished"]!));
        LevelContents contents = game.Game.Room.Level.Contents;
        Assert.Equal(contents.Seeds.Count, state["seeds"]!["left"]!.AsArray().Count);
        Assert.True((bool)state["goldenEgg"]!["isBuried"]!);
        Assert.Equal(contents.Checkpoints.Count, state["checkpoints"]!.AsArray().Count);
        Assert.Equal(contents.Exit!.Value.X, (float)state["exit"]!["x"]!);
        Assert.Equal(contents.Creatures.Count, state["creatures"]!.AsArray().Count);
        Assert.Equal(contents.Platforms.Count, state["platforms"]!.AsArray().Count);
        Assert.Equal("digStarted", (string)state["recentEvents"]![0]!["kind"]!);
        Assert.Contains("% loose earth", (string)state["surroundings"]!["legend"]!);
        Assert.Contains("@", (string)state["surroundings"]!["rows"]![6]!["tiles"]!);
    }
}
