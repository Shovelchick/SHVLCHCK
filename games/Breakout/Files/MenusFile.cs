using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of the menus and of the line above the field.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of Breakout, and the texts above the field.", BreakoutJson.Default.MenusFile);

    [DataValue("The font of all texts.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue(
        "The width of the picture that all places and sizes in the menus are for. On other screens the menus grow or shrink.",
        Minimum = 100,
        Maximum = 10000)]
    public required float DesignWidth { get; init; }

    [DataValue("The height of that picture. Places are counted from its top.", Minimum = 100, Maximum = 10000)]
    public required float DesignHeight { get; init; }

    [DataValue("How much a key changes a volume, which goes from 0 to 100.", Minimum = 1, Maximum = 100)]
    public required int VolumeStep { get; init; }

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The list of the best games.")]
    public required HighScoreStyle HighScores { get; init; }

    [DataValue("The texts in and above the field while playing. Their places and sizes are in the unit of field.json.")]
    public required StatusStyle Status { get; init; }

    [DataValue("Texts that appear only sometimes.")]
    public required MenuTexts Texts { get; init; }

    [DataValue("The screens with a menu.")]
    public required MenuScreens Screens { get; init; }
}

/// <summary>The size and color of a text.</summary>
internal sealed record TextStyle
{
    [DataValue("The distance from one line to the next. The letters are a bit smaller.", Minimum = 0.1, Maximum = 1000)]
    public required float LineHeight { get; init; }

    [DataValue("The color.")]
    public required Color Color { get; init; }
}

/// <summary>The sizes and colors that all menus share.</summary>
internal sealed record MenuStyle
{
    [DataValue("What covers the game behind a menu.")]
    public required Color Shade { get; init; }

    [DataValue("The heading of a menu.")]
    public required TextStyle Heading { get; init; }

    [DataValue("The text below a heading.")]
    public required TextStyle Note { get; init; }

    [DataValue("The lines that can be chosen.")]
    public required TextStyle Item { get; init; }

    [DataValue("The color of the text of the selected line.")]
    public required Color SelectedColor { get; init; }

    [DataValue("The color behind the selected line.")]
    public required Color SelectedRowColor { get; init; }

    [DataValue("The width of a line. The mouse can click anywhere in it.", Minimum = 10, Maximum = 10000)]
    public required float RowWidth { get; init; }

    [DataValue("The height of a line.", Minimum = 1, Maximum = 1000)]
    public required float RowHeight { get; init; }

    [DataValue("The space between the ends of a line and its texts, when it shows a setting.", Minimum = 0, Maximum = 1000)]
    public required float RowMargin { get; init; }

    [DataValue("The bar that shows a volume. The mouse can drag it.")]
    public required SliderStyle Slider { get; init; }
}

/// <summary>The bar that shows a volume.</summary>
internal sealed record SliderStyle
{
    [DataValue("The width at full volume.", Minimum = 1, Maximum = 10000)]
    public required float Width { get; init; }

    [DataValue("The height.", Minimum = 1, Maximum = 1000)]
    public required float Height { get; init; }

    [DataValue("The space between the bar and the right end of the line, where the number is.", Minimum = 0, Maximum = 10000)]
    public required float RightSpace { get; init; }

    [DataValue("The color of the part that is still free.")]
    public required Color EmptyColor { get; init; }

    [DataValue("The color of the part that shows the volume.")]
    public required Color FullColor { get; init; }
}

/// <summary>The list of the best games.</summary>
internal sealed record HighScoreStyle
{
    [DataValue("How many games are kept.", Minimum = 1, Maximum = 100)]
    public required int Count { get; init; }

    [DataValue("The heading of the list.")]
    public required string Heading { get; init; }

    [DataValue("What the list says as long as it is empty.")]
    public required string Empty { get; init; }

    [DataValue("The place of a game, where {place} is the number.")]
    public required string Place { get; init; }

    [DataValue("The level that was reached, where {level} is the number.")]
    public required string Level { get; init; }

    [DataValue("The size and color of the heading.")]
    public required TextStyle HeadingStyle { get; init; }

    [DataValue("The size and color of the games.")]
    public required TextStyle RowStyle { get; init; }

    [DataValue("The color of the game that was just played.")]
    public required Color NewColor { get; init; }

    [DataValue("Where the place ends, to the right of the middle. Below 0 is to the left.", Minimum = -5000, Maximum = 5000)]
    public required float PlaceRight { get; init; }

    [DataValue("Where the points end, to the right of the middle.", Minimum = -5000, Maximum = 5000)]
    public required float ScoreRight { get; init; }

    [DataValue("Where the level starts, to the right of the middle.", Minimum = -5000, Maximum = 5000)]
    public required float LevelLeft { get; init; }
}

/// <summary>The texts while playing.</summary>
internal sealed record StatusStyle
{
    [DataValue("The size and color of the line above the field.")]
    public required TextStyle Line { get; init; }

    [DataValue("The text on the left, where {score} is the number of points.")]
    public required string Score { get; init; }

    [DataValue("The text in the middle, where {level} is the number of the level and {levels} is how many there are.")]
    public required string Level { get; init; }

    [DataValue("The text on the right, where {lives} is how many balls are left.")]
    public required string Lives { get; init; }

    [DataValue("The size and color of the messages in the field.")]
    public required TextStyle Message { get; init; }

    [DataValue("The message while the ball rests on the paddle.")]
    public required string Ready { get; init; }

    [DataValue("How high the top of that message is above the bottom of the field.", Minimum = 0, Maximum = 100)]
    public required float ReadyTop { get; init; }

    [DataValue("The message after winning a level, where {level} is its number.")]
    public required string LevelWon { get; init; }

    [DataValue("How far the top of that message is below the middle of the star.", Minimum = 0, Maximum = 100)]
    public required float LevelWonDistance { get; init; }
}

/// <summary>Texts that appear only sometimes.</summary>
internal sealed record MenuTexts
{
    [DataValue("A setting that is on.")]
    public required string On { get; init; }

    [DataValue("A setting that is off.")]
    public required string Off { get; init; }

    [DataValue("Replaces the text below the heading after one of the best games. {score} is the number of points.")]
    public required string NewHighScore { get; init; }

    [DataValue("Appears when the player's settings or high scores are damaged.")]
    public required string FilesUnreadable { get; init; }

    [DataValue("Appears when the settings or high scores could not be saved.")]
    public required string FilesNotSaved { get; init; }

    [DataValue("Where the top of the last two texts is.", Minimum = 0, Maximum = 10000)]
    public required float ProblemTop { get; init; }

    [DataValue("The size and color of the last two texts.")]
    public required TextStyle ProblemStyle { get; init; }
}

/// <summary>The screens with a menu.</summary>
internal sealed record MenuScreens
{
    [DataValue("The first screen.")]
    public required MenuScreen Title { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen Settings { get; init; }

    [DataValue("The screen while the game is paused.")]
    public required MenuScreen Paused { get; init; }

    [DataValue("The screen after losing the last ball.")]
    public required MenuScreen GameLost { get; init; }

    [DataValue("The screen after winning the last level.")]
    public required MenuScreen GameWon { get; init; }

    [JsonIgnore]
    public IReadOnlyList<MenuScreen> All => [Title, Settings, Paused, GameLost, GameWon];
}

/// <summary>One screen with a menu.</summary>
internal sealed record MenuScreen
{
    [DataValue("The large text.")]
    public required string Heading { get; init; }

    [DataValue("Where the top of the heading is.", Minimum = 0, Maximum = 10000)]
    public required float HeadingTop { get; init; }

    [DataValue("The text below the heading, where {score} is the number of points. Without it there is none.")]
    public string? Note { get; init; }

    [DataValue("Where the top of the text below the heading is.", Minimum = 0, Maximum = 10000)]
    public required float NoteTop { get; init; }

    [DataValue("The lines that can be chosen, from top to bottom.")]
    public required IReadOnlyList<MenuItem> Items { get; init; }

    [DataValue("Where the top of the first line is.", Minimum = 0, Maximum = 10000)]
    public required float ItemsTop { get; init; }

    [DataValue("Where the top of the list of the best games is. Without it the screen has no list.", Minimum = 0, Maximum = 10000)]
    public float? HighScoresTop { get; init; }
}

/// <summary>A line that can be chosen.</summary>
internal sealed record MenuItem
{
    [DataValue("The text.")]
    public required string Text { get; init; }

    [DataValue("What it does.")]
    public required MenuAction Action { get; init; }
}

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Starts a new game.</summary>
    Play,

    /// <summary>Goes on with the paused game.</summary>
    Continue,

    /// <summary>Opens the settings.</summary>
    Settings,

    /// <summary>Goes back to the screen before this one.</summary>
    Back,

    /// <summary>Goes to the first screen. A paused game ends.</summary>
    Title,

    /// <summary>Closes the program.</summary>
    Quit,

    /// <summary>Shows and changes the volume of the music.</summary>
    MusicVolume,

    /// <summary>Shows and changes the volume of all other sounds.</summary>
    EffectsVolume,

    /// <summary>Shows and changes whether the game covers the whole screen.</summary>
    FullScreen,

    /// <summary>Shows the licenses of the software in the game, in the player's text program.</summary>
    Licenses,
}
