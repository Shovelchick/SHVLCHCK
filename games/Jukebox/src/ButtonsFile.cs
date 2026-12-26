using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>The contents of <c>buttons.json</c>: the buttons that change the music. The unit is the engine's unit.</summary>
internal sealed record ButtonsFile
{
    public const string FileName = "buttons.json";

    public static DataFormat<ButtonsFile> Format { get; } = new(
        "buttons", version: 1, "The buttons that change the music, with their places, sizes, colors and texts.",
        JukeboxJson.Default.ButtonsFile);

    [DataValue("What all buttons have in common.")]
    public required ButtonLook Look { get; init; }

    [DataValue("Where the buttons for the states are. There is one for each state of the song, with the name that it has there.")]
    public required StateButtonGroup StateGroup { get; init; }

    [DataValue("Where the buttons for the stingers are.")]
    public required ButtonGroup StingerGroup { get; init; }

    [DataValue("The stingers, in the order of their buttons.")]
    public required IReadOnlyList<StingerButton> Stingers { get; init; }

    [DataValue("Where the buttons for the sections are.")]
    public required ButtonGroup SectionGroup { get; init; }

    [DataValue("The sections, in the order of their buttons.")]
    public required IReadOnlyList<SectionButton> Sections { get; init; }

    [DataValue("The text on the button that opens the menu. It has the place after the sections.")]
    public required string MenuText { get; init; }
}

/// <summary>What all buttons have in common.</summary>
internal sealed record ButtonLook
{
    [DataValue("The width of a button.", Minimum = 0.1, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The height of a button.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("The distance from the middle of a button to the middle of the one beside it.", Minimum = 0.1, Maximum = 100)]
    public required float HorizontalSpacing { get; init; }

    [DataValue("The distance from the middle of a button to the middle of the one below it.", Minimum = 0.1, Maximum = 100)]
    public required float VerticalSpacing { get; init; }

    [DataValue("The height of the texts. A text that is too long for its button gets smaller.", Minimum = 0.1, Maximum = 10)]
    public required float TextHeight { get; init; }

    [DataValue("The most characters of a state's name that are shown. A longer one ends in three dots.", Minimum = 4, Maximum = 100)]
    public required int LongestText { get; init; }

    [DataValue("The least space on the left and right of a text in its button.", Minimum = 0, Maximum = 10)]
    public required float TextMargin { get; init; }

    [DataValue("The color of the texts.")]
    public required Color TextColor { get; init; }

    [DataValue("The height of the line above each group.", Minimum = 0.1, Maximum = 10)]
    public required float TitleHeight { get; init; }

    [DataValue("The color of the line above each group.")]
    public required Color TitleColor { get; init; }

    [DataValue("The color of a button that does nothing at the moment.")]
    public required Color Color { get; init; }

    [DataValue("The color of a button whose change waits for the next beat or bar.")]
    public required Color WaitingColor { get; init; }

    [DataValue("The color of a button whose state, stinger or section is heard now.")]
    public required Color PlayingColor { get; init; }

    [DataValue("The color of the frame around the chosen button.")]
    public required Color FrameColor { get; init; }

    [DataValue("The width of the frame around the chosen button.", Minimum = 0.01, Maximum = 10)]
    public required float FrameWidth { get; init; }
}

/// <summary>Buttons that belong together. They fill one row after the other.</summary>
internal record ButtonGroup
{
    [DataValue("The line above the buttons.")]
    public required string Title { get; init; }

    [DataValue("The top of the line above the buttons. 5 is the top of the picture, and -5 is the bottom.", Minimum = -100, Maximum = 100)]
    public required float TitleTop { get; init; }

    [DataValue("The left side of the first button. 0 is the middle of the picture.", Minimum = -100, Maximum = 100)]
    public required float Left { get; init; }

    [DataValue("The top of the first button.", Minimum = -100, Maximum = 100)]
    public required float Top { get; init; }

    [DataValue("How many buttons are beside each other.", Minimum = 1, Maximum = 20)]
    public required int Columns { get; init; }
}

/// <summary>The buttons for the states. A song can have more of them than there is room for.</summary>
internal sealed record StateButtonGroup : ButtonGroup
{
    [DataValue(
        "How many buttons are below each other. When a song has more states, the last place has a button that shows the next ones.",
        Minimum = 2, Maximum = 20)]
    public required int Rows { get; init; }

    [DataValue("The text on the button that shows the next states. {page} is the number of the page, and {pages} is how many there are.")]
    public required string NextPageText { get; init; }

    [DataValue("The text for a state whose name has no character that the font can draw. {number} is its number in the song.")]
    public required string UnnamedText { get; init; }
}

/// <summary>A button that plays a stinger.</summary>
internal sealed record StingerButton
{
    [DataValue("The stinger.")]
    public required SongStinger Stinger { get; init; }

    [DataValue("The text on the button.")]
    public required string Text { get; init; }
}

/// <summary>A button that goes to a section.</summary>
internal sealed record SectionButton
{
    [DataValue("The section. The outro ends the song, and the intro starts it again.")]
    public required SongSection Section { get; init; }

    [DataValue("The text on the button.")]
    public required string Text { get; init; }
}
