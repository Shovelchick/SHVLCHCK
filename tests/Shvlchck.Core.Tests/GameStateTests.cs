using System.Numerics;
using System.Text.Json.Nodes;

namespace Shvlchck.Core.Tests;

public sealed class GameStateTests
{
    private enum Screen
    {
        GameOver,
    }

    [Fact]
    public void EveryKindOfValueBecomesReadableJson()
    {
        GameState state = new();
        state.Add("name", "Ann");
        state.Add("nothing", (string?)null);
        state.Add("isAlive", true);
        state.Add("score", 12);
        state.Add("speed", 0.1f);
        state.Add("time", 0.25);
        state.Add("place", new Vector2(1f, -2.5f));
        state.Add("camera", new Vector3(1f, 2f, 3f));
        state.Add("screen", Screen.GameOver);
        state.AddGroup("player").Add("lives", 3);
        state.AddList("enemies", [5, 6], (group, health) => group.Add("health", health));

        AssertSameJson(
            """
            {
              "name": "Ann", "nothing": null, "isAlive": true, "score": 12, "speed": 0.1, "time": 0.25,
              "place": { "x": 1, "y": -2.5 }, "camera": { "x": 1, "y": 2, "z": 3 }, "screen": "gameOver",
              "player": { "lives": 3 }, "enemies": [ { "health": 5 }, { "health": 6 } ]
            }
            """,
            state);
    }

    [Fact]
    public void ABrokenNumberIsShownInsteadOfAnError()
    {
        GameState state = new();
        state.Add("speed", float.NaN);
        state.Add("time", double.PositiveInfinity);
        state.Add("place", new Vector2(float.NegativeInfinity, 0f));

        AssertSameJson("""{ "speed": "NaN", "time": "Infinity", "place": { "x": "-Infinity", "y": 0 } }""", state);
    }

    [Fact]
    public void ANameCanBeUsedOnlyOnceInAGroup()
    {
        GameState state = new();
        state.Add("score", 1);
        state.AddGroup("player").Add("score", 2);

        ArgumentException error = Assert.Throws<ArgumentException>(() => state.Add("score", 3));

        Assert.Contains("already has a value named 'score'", error.Message);
        Assert.Throws<ArgumentException>(() => state.Add(" ", 1));
    }

    [Fact]
    public void AStateKnowsWhetherAnythingWasAdded()
    {
        GameState state = new();
        Assert.True(state.IsEmpty);

        state.AddGroup("player");

        Assert.False(state.IsEmpty);
    }

    private static void AssertSameJson(string expected, GameState state)
    {
        string actual = state.ToJson();
        Assert.True(JsonNode.DeepEquals(JsonNode.Parse(expected), JsonNode.Parse(actual)), actual);
    }
}
