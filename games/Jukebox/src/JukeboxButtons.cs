using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>Makes the buttons for a song, and connects them with its player.</summary>
/// <remarks>
/// A project can have any number of states. When there is no room for all of their buttons, they are divided into pages, and the
/// last place of each page has a button for the next one.
/// </remarks>
internal sealed class JukeboxButtons
{
    private readonly ButtonsFile file;
    private readonly SongPlayer player;
    private readonly RandomNumbers random;
    private readonly DrawableText drawable;
    private readonly IReadOnlyList<JukeboxButton>[] pages;
    private readonly IReadOnlyList<JukeboxButton> otherChanges;
    private readonly JukeboxButton menuButton;
    private int page;

    /// <summary>Makes a button for each state of the song, for each stinger and section in the file, and for the menu.</summary>
    /// <param name="file">The places and texts of the buttons.</param>
    /// <param name="player">What the buttons change.</param>
    /// <param name="random">Chooses the versions of the stingers.</param>
    /// <param name="drawable">Makes the names of the states fit to the font.</param>
    /// <param name="openMenu">What the button for the menu does.</param>
    public JukeboxButtons(ButtonsFile file, SongPlayer player, RandomNumbers random, DrawableText drawable, Action openMenu)
    {
        this.file = file;
        this.player = player;
        this.random = random;
        this.drawable = drawable;
        pages = CreatePages(player.Song.StateNames);
        otherChanges = [.. file.Stingers.Select(CreateForStinger), .. file.Sections.Select(CreateForSection)];
        menuButton = CreateForMenu(openMenu);

        // The first page of some songs does not have the state that they start in.
        page = Math.Max(0, Array.FindIndex(pages, buttons => buttons.Any(button => button.IsPlaying())));
        Visible = ListVisible();
    }

    /// <summary>The buttons in the picture. Another page has another list.</summary>
    public IReadOnlyList<JukeboxButton> Visible { get; private set; }

    /// <summary>Every button that changes the music, also those on other pages.</summary>
    public IEnumerable<JukeboxButton> Changes => pages.SelectMany(buttons => buttons).Where(button => !button.TurnsPage).Concat(otherChanges);

    private IReadOnlyList<JukeboxButton> ListVisible()
    {
        return [.. pages[page], .. otherChanges, menuButton];
    }

    private void TurnPage()
    {
        page = (page + 1) % pages.Length;
        Visible = ListVisible();
    }

    private IReadOnlyList<JukeboxButton>[] CreatePages(IReadOnlyList<string> states)
    {
        int places = file.StateGroup.Columns * file.StateGroup.Rows;

        if (states.Count <= places)
        {
            return [[.. states.Select((state, index) => CreateForState(state, index, place: index))]];
        }

        int statesOnPage = places - 1;
        JukeboxButton[][] statePages =
        [
            .. states
                .Select((state, index) => CreateForState(state, index, place: index % statesOnPage))
                .Chunk(statesOnPage),
        ];
        return [.. statePages.Select((buttons, index) => (IReadOnlyList<JukeboxButton>)[.. buttons, CreateForNextPage(statePages, index)])];
    }

    private JukeboxButton CreateForState(string state, int index, int place)
    {
        string fallback = Fill(file.StateGroup.UnnamedText, "{number}", index + 1);
        return new JukeboxButton
        {
            Text = StartWithCapitalLetter(drawable.Convert(state, fallback, file.Look.LongestText)),
            Center = FindCenter(file.StateGroup, place),
            Timing = ButtonTiming.NextBar,
            Press = () => player.SetState(state),
            IsWaiting = () => player.NextState == state,
            IsPlaying = () => player.State == state,
        };
    }

    /// <summary>Its color shows what the states on the other pages do, because the player cannot see them.</summary>
    private JukeboxButton CreateForNextPage(JukeboxButton[][] statePages, int index)
    {
        JukeboxButton[] hidden = [.. statePages.Where((_, other) => other != index).SelectMany(buttons => buttons)];
        string text = Fill(Fill(file.StateGroup.NextPageText, "{page}", index + 1), "{pages}", statePages.Length);
        return new JukeboxButton
        {
            Text = text,
            Center = FindCenter(file.StateGroup, (file.StateGroup.Columns * file.StateGroup.Rows) - 1),
            Timing = ButtonTiming.AtOnce,
            Press = TurnPage,
            IsWaiting = () => hidden.Any(button => button.IsWaiting()),
            IsPlaying = () => hidden.Any(button => button.IsPlaying()),
            TurnsPage = true,
        };
    }

    private JukeboxButton CreateForStinger(StingerButton button, int index)
    {
        return new JukeboxButton
        {
            Text = button.Text,
            Center = FindCenter(file.StingerGroup, index),
            Timing = ButtonTiming.NextBeat,
            Press = () => player.PlayStinger(button.Stinger, random),
            IsWaiting = () => player.NextStinger == button.Stinger,
            IsPlaying = () => player.Stinger == button.Stinger,
        };
    }

    private JukeboxButton CreateForSection(SectionButton button, int index)
    {
        return new JukeboxButton
        {
            Text = button.Text,
            Center = FindCenter(file.SectionGroup, index),
            Timing = ButtonTiming.NextBar,
            Press = () => GoTo(button.Section),
            IsWaiting = () => player.NextSection == button.Section,
            IsPlaying = () => !player.HasEnded && player.Position.Section == button.Section,
        };
    }

    private JukeboxButton CreateForMenu(Action openMenu)
    {
        return new JukeboxButton
        {
            Text = file.MenuText,
            Center = FindCenter(file.SectionGroup, file.Sections.Count),
            Timing = ButtonTiming.AtOnce,
            Press = openMenu,
            IsWaiting = () => false,
            IsPlaying = () => false,
        };
    }

    private void GoTo(SongSection section)
    {
        if (section == SongSection.Outro)
        {
            // A song that has ended stays so, instead of playing its outro again.
            player.End();
        }
        else
        {
            player.GoTo(section);
        }
    }

    private Vector2 FindCenter(ButtonGroup group, int index)
    {
        ButtonLook look = file.Look;
        (int row, int column) = Math.DivRem(index, group.Columns);
        return new Vector2(
            group.Left + (look.Width / 2f) + (column * look.HorizontalSpacing),
            group.Top - (look.Height / 2f) - (row * look.VerticalSpacing));
    }

    private static string Fill(string text, string place, int number)
    {
        return text.Replace(place, number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    /// <summary>The names of states are written in lowercase. The editor shows them in the same way as this.</summary>
    private static string StartWithCapitalLetter(string name)
    {
        return char.ToUpperInvariant(name[0]) + name[1..];
    }
}
