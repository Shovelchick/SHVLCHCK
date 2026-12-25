using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>Makes the buttons for a song, and connects them with its player.</summary>
internal sealed class JukeboxButtons
{
    private readonly ButtonsFile file;
    private readonly SongPlayer player;
    private readonly RandomNumbers random;

    private JukeboxButtons(ButtonsFile file, SongPlayer player, RandomNumbers random)
    {
        this.file = file;
        this.player = player;
        this.random = random;
    }

    /// <summary>Makes a button for each state of the song, and for each stinger and section in the file.</summary>
    /// <param name="file">The places and texts of the buttons.</param>
    /// <param name="player">What the buttons change.</param>
    /// <param name="random">Chooses the versions of the stingers.</param>
    public static IReadOnlyList<JukeboxButton> Create(ButtonsFile file, SongPlayer player, RandomNumbers random)
    {
        JukeboxButtons buttons = new(file, player, random);
        return
        [
            .. player.Song.StateNames.Select(buttons.CreateForState),
            .. file.Stingers.Select(buttons.CreateForStinger),
            .. file.Sections.Select(buttons.CreateForSection),
        ];
    }

    private JukeboxButton CreateForState(string state, int index)
    {
        return new JukeboxButton
        {
            Text = StartWithCapitalLetter(state),
            Center = FindCenter(file.StateGroup, index),
            Timing = ButtonTiming.NextBar,
            Press = () => player.SetState(state),
            IsWaiting = () => player.NextState == state,
            IsPlaying = () => player.State == state,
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

    /// <summary>The names of states are written in lowercase. The editor shows them in the same way as this.</summary>
    private static string StartWithCapitalLetter(string name)
    {
        return char.ToUpperInvariant(name[0]) + name[1..];
    }
}
