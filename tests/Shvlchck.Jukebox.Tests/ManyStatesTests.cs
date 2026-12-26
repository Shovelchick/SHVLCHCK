using Shvlchck.Cli.Tests;
using Shvlchck.Engine;
using Shvlchck.Games.Jukebox;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Uses songs with more states than there is room for.</summary>
public sealed class ManyStatesTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly HeadlessGame<JukeboxGame> game = HeadlessGame.Start(start => new JukeboxGame(start));

    private string SongPath => folder.PathTo("castle.txt");

    private ButtonPanel Buttons => game.Game.Buttons;

    public void Dispose()
    {
        game.Dispose();
        folder.Dispose();
    }

    [Fact]
    public void EveryStateOfALongListCanBePlayedWithTheKeys()
    {
        // With the 8 that every song has, these are 20 states, which need three pages.
        DropSongWithStates(Enumerable.Range(1, 12).Select(number => $"place {number}"));
        Assert.Equal("More (1 of 3)", Buttons.Buttons[7].Text);
        HashSet<string> heard = [];

        for (int page = 0; page < 3; page++)
        {
            int statesOnPage = Buttons.Buttons.TakeWhile(button => !button.TurnsPage).Count();

            for (int index = 0; index < statesOnPage; index++)
            {
                ChooseWithKeys(Buttons.Buttons[index]);
                game.Play($"press press-button\nwait {DroppedProject.StepsPerBar} steps");
                heard.Add(game.Game.Deck.Player.State!);
            }

            ChooseWithKeys(Buttons.Buttons.Single(button => button.TurnsPage));
            game.Play("press press-button");
        }

        Assert.Equal(game.Game.Deck.Player.Song.StateNames.Order(), heard.Order());
        Assert.Equal("More (1 of 3)", Buttons.Chosen.Text);
    }

    [Fact]
    public void TheButtonForTheNextPageStaysInItsPlace()
    {
        DropSongWithStates(["place 1", "place 2"]);
        JukeboxButton more = Buttons.Buttons.Single(button => button.TurnsPage);
        ChooseWithKeys(more);

        game.Play("press press-button");
        Assert.Equal("More (2 of 2)", Buttons.Chosen.Text);
        Assert.Equal(more.Center, Buttons.Chosen.Center);

        // The states that are not in the picture are shown by this button.
        Assert.True(Buttons.Chosen.IsPlaying());
        Assert.False(more.IsPlaying());
    }

    [Fact]
    public void AStateOnAnotherPageIsStillNamedWhileItWaits()
    {
        DropSongWithStates(["place 1", "place 2"]);
        ChooseWithKeys(Buttons.Buttons.Single(button => button.TurnsPage));
        game.Play("press press-button");
        game.Play("press choose-up\npress choose-left\npress choose-down\npress press-button");
        Assert.Equal("Place 2", Buttons.Chosen.Text);
        game.Play("press choose-right\npress choose-down\npress press-button");

        Assert.Equal("Next bar: Place 2", game.Game.Waiting);
        Assert.True(Buttons.Chosen.IsWaiting());
    }

    [Fact]
    public void NineStatesNeedTwoPagesAndEightNeedOne()
    {
        DropSongWithStates([]);
        Assert.DoesNotContain(Buttons.Buttons, button => button.TurnsPage);

        DropSongWithStates(["place 1"]);
        Assert.Contains(Buttons.Buttons, button => button.TurnsPage);
    }

    [Fact]
    public void NoButtonIsAboveAnotherOneOnAnyPage()
    {
        DropSongWithStates(["place 1", "place 2"]);

        for (int page = 0; page < 2; page++)
        {
            Assert.Equal(Buttons.Buttons.Count, Buttons.Buttons.Select(button => button.Center).Distinct().Count());
            ChooseWithKeys(Buttons.Buttons.Single(button => button.TurnsPage));
            game.Play("press press-button");
        }
    }

    [Fact]
    public void StatesWithNamesThatTheFontDoesNotHavePlay()
    {
        DropSongWithStates(["Müdigkeit", "危険", "a state with a name that is far too long for a button"]);
        ChooseWithKeys(Buttons.Buttons.Single(button => button.TurnsPage));
        game.Play("press press-button");
        Assert.Equal(
            ["Paused", "Mudigkeit", "State 10", "A state with a name t..."],
            Buttons.Buttons.TakeWhile(button => !button.TurnsPage).Select(button => button.Text));

        ChooseWithKeys(Buttons.Buttons[2]);
        game.Play($"press press-button\nwait {DroppedProject.StepsPerBar} steps");

        Assert.Equal("危険", game.Game.Deck.Player.State);
    }

    private void DropSongWithStates(IEnumerable<string> names)
    {
        DroppedProject.WriteWithStates(SongPath, names);
        game.Play($"drop file {SongPath}\nwait 1 step");
        Assert.Null(game.Game.Deck.Message);
    }

    /// <summary>Goes to a button with the keys: first through the rows, and then through the columns.</summary>
    private void ChooseWithKeys(JukeboxButton button)
    {
        for (int press = 0; press < 40 && Buttons.Chosen != button; press++)
        {
            float up = button.Center.Y - Buttons.Chosen.Center.Y;
            string direction = MathF.Abs(up) > 0.01f
                ? up > 0f ? "choose-up" : "choose-down"
                : button.Center.X > Buttons.Chosen.Center.X ? "choose-right" : "choose-left";
            game.Play($"press {direction}");
        }

        Assert.Equal(button, Buttons.Chosen);
    }
}
