using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Engine;
using Shvlchck.Games.Jukebox;
using Shvlchck.Music;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Presses the buttons of the real jukebox, without a window.</summary>
public sealed class JukeboxButtonTests : IDisposable
{
    /// <summary>The song has 80 beats in a minute, so a beat takes three quarters of a second.</summary>
    private const int StepsPerBeat = 45;

    private const int StepsPerBar = 4 * StepsPerBeat;

    /// <summary>In pixels. The picture is 1280 by 720, and 10 units high.</summary>
    private const float PixelsPerUnit = 72f;

    private readonly HeadlessGame<JukeboxGame> game = HeadlessGame.Start(start => new JukeboxGame(start));

    public void Dispose()
    {
        game.Dispose();
    }

    [Fact]
    public void ThereIsAButtonForEveryStateAndStingerAndForTheSongAndTheMenu()
    {
        Assert.Equal(
            [
                "Exploration", "Combat", "Low health", "Safe", "Stealth", "Chase", "Boss", "Paused",
                "Victory", "Level up", "Item get", "Quest complete", "Danger", "Boss appears", "Reinforcements", "Low time",
                "Discovery", "Puzzle solved", "Area entered", "Checkpoint", "Failure", "Life lost", "Game over",
                "Break", "End", "Start again", "Menu",
            ],
            game.Game.Buttons.Buttons.Select(button => button.Text));
        Assert.Equal(["Exploration", "Start again"], ListPlaying());
    }

    [Fact]
    public void EveryButtonWaitsAndThenPlays()
    {
        // The song starts in the state of the first button, and asking for the same state again would change nothing.
        Click(FindButton("Combat"));
        game.Play($"wait {StepsPerBar} steps");

        foreach (JukeboxButton button in game.Game.Buttons.Buttons.Where(button => button.Timing != ButtonTiming.AtOnce))
        {
            Click(button);
            Assert.True(button.IsWaiting(), $"{button.Text} does not wait.");
            Assert.Contains(button.Text, game.Game.Waiting);

            int longestWait = button.Timing == ButtonTiming.NextBeat ? StepsPerBeat : StepsPerBar;
            game.Play($"wait {longestWait} steps");
            Assert.True(button.IsPlaying(), $"{button.Text} does not play.");
            Assert.False(button.IsWaiting(), $"{button.Text} still waits.");
        }
    }

    [Fact]
    public void TheKeysMoveToTheButtonBesideAndPressIt()
    {
        game.Play("press choose-right\npress press-button");
        Assert.Equal("Combat", game.Game.Buttons.Chosen.Text);
        Assert.Equal("Next bar: Combat", game.Game.Waiting);

        // The next group is to the right, and one row below there is another button.
        game.Play("press choose-right\npress choose-down\npress press-button");
        Assert.Equal("Danger", game.Game.Buttons.Chosen.Text);
        Assert.Equal("Next beat: Danger    Next bar: Combat", game.Game.Waiting);

        game.Play($"wait {StepsPerBar} steps");
        Assert.Equal("", game.Game.Waiting);
        Assert.Contains("Combat", ListPlaying());
    }

    [Fact]
    public void TheKeysReachEveryButton()
    {
        string[] directions = ["choose-up", "choose-down", "choose-left", "choose-right"];
        HashSet<string> reached = [game.Game.Buttons.Chosen.Text];
        Queue<string> waysToTry = new(directions);

        // A way is a list of presses from the first button.
        while (waysToTry.TryDequeue(out string? way))
        {
            using HeadlessGame<JukeboxGame> other = HeadlessGame.Start(start => new JukeboxGame(start));
            other.Play(string.Join('\n', way.Split(' ').Select(action => $"press {action}")));

            if (reached.Add(other.Game.Buttons.Chosen.Text))
            {
                foreach (string direction in directions)
                {
                    waysToTry.Enqueue($"{way} {direction}");
                }
            }
        }

        Assert.Equal(game.Game.Buttons.Buttons.Count, reached.Count);
    }

    [Fact]
    public void AtTheEdgeTheChosenButtonStays()
    {
        game.Play("press choose-up\npress choose-left");

        Assert.Equal("Exploration", game.Game.Buttons.Chosen.Text);
    }

    [Fact]
    public void TheMouseChoosesWithoutPressing()
    {
        JukeboxButton danger = FindButton("Danger");

        // Where the mouse appears first is not a move.
        game.Play($"{MoveMouseTo(Vector2.Zero)}\nwait 1 step\n{MoveMouseTo(danger.Center)}\nwait 1 step");
        Assert.Equal(danger, game.Game.Buttons.Chosen);
        Assert.Equal("", game.Game.Waiting);

        // A mouse that lies still does not hold the keys back.
        game.Play("press choose-right");
        Assert.Equal("Boss appears", game.Game.Buttons.Chosen.Text);
    }

    [Fact]
    public void AClickBesideTheButtonsDoesNothing()
    {
        game.Play($"{MoveMouseTo(new Vector2(0f, 4f))}\npress click");

        Assert.Equal("", game.Game.Waiting);
        Assert.Equal("Exploration", game.Game.Buttons.Chosen.Text);
    }

    [Fact]
    public void ALayerThatTheStateLeavesOutHasAnEmptyBar()
    {
        // The bars take a moment to fall.
        Click(FindButton("Safe"));
        game.Play($"wait {StepsPerBar + 120} steps");
        LayerBar drums = game.Game.Bars.Single(bar => bar.Layer == SongLayer.Drums);
        game.Play($"wait {StepsPerBar} steps", () => Assert.Equal(0f, drums.Level));

        Click(FindButton("Combat"));
        float highest = 0f;
        game.Play($"wait {4 * StepsPerBar} steps", () => highest = MathF.Max(highest, drums.Level));
        Assert.True(highest > 0.2f);
    }

    [Fact]
    public void TheSongEndsAndStartsAgain()
    {
        Click(FindButton("End"));

        // At most one bar until the outro, which has two bars.
        game.Play($"wait {3 * StepsPerBar} steps");
        Assert.Contains("\"hasEnded\": true", game.GetState().ToJson());
        Assert.DoesNotContain("End", ListPlaying());

        Click(FindButton("Start again"));
        game.Play("wait 2 steps");
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), game.Game.Position);
        Assert.Contains("\"hasEnded\": false", game.GetState().ToJson());
    }

    [Fact]
    public void KeyboardAndGamepadHaveEveryAction()
    {
        string path = Path.Combine(SavedSchema.FindRepository(), "games/Jukebox/src/data/input.json");
        JsonObject actions = JsonNode.Parse(File.ReadAllText(path))!["actions"]!.AsObject();

        foreach ((string action, JsonNode? controls) in actions.Where(pair => pair.Key is not ("click" or "menu-click")))
        {
            string[] names = [.. controls!.AsArray().Select(control => (string)control!)];
            Assert.True(names.Any(name => name.StartsWith("key", StringComparison.Ordinal)), $"{action} has no key.");
            Assert.True(names.Any(name => name.StartsWith("gamepad", StringComparison.Ordinal)), $"{action} has nothing on a gamepad.");
        }
    }

    private static string MoveMouseTo(Vector2 place)
    {
        return string.Create(
            CultureInfo.InvariantCulture,
            $"move mouse to {640f + (place.X * PixelsPerUnit):0} {360f - (place.Y * PixelsPerUnit):0}");
    }

    private void Click(JukeboxButton button)
    {
        game.Play($"{MoveMouseTo(button.Center)}\npress click");
        Assert.Equal(button, game.Game.Buttons.Chosen);
    }

    private JukeboxButton FindButton(string text)
    {
        return game.Game.Buttons.Buttons.Single(button => button.Text == text);
    }

    private IEnumerable<string> ListPlaying()
    {
        return game.Game.Buttons.Buttons.Where(button => button.IsPlaying()).Select(button => button.Text);
    }
}
