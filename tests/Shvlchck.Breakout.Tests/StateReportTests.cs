using System.Text.Json.Nodes;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;

namespace Shvlchck.Breakout.Tests;

public sealed class StateReportTests
{
    [Fact]
    public void TheStateTellsWhereThePlayerIs()
    {
        using HeadlessGame<BreakoutGame> game = HeadlessGame.Start(start => new BreakoutGame(start));

        JsonNode title = GetState(game);
        Assert.Equal("title", (string?)title["screen"]);
        Assert.Equal("play", (string?)title["selectedMenuItem"]);
        Assert.Empty(title["highScores"]!.AsArray());

        game.Play(
            """
            press menu-select
            press launch
            wait 30 steps
            """);

        JsonNode playing = GetState(game);
        Assert.Equal("playing", (string?)playing["screen"]);
        Assert.Null(playing["selectedMenuItem"]);
        Assert.Equal("playing", (string?)playing["match"]!["phase"]);
        Assert.Equal(1, (int)playing["match"]!["level"]!);
        Assert.NotEqual(title["match"]!["ball"]!.ToJsonString(), playing["match"]!["ball"]!.ToJsonString());
    }

    private static JsonNode GetState(HeadlessGame<BreakoutGame> game)
    {
        return JsonNode.Parse(game.GetState().ToJson())!;
    }
}
