using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of the menus and of the line above the field.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 2, "The menus of Breakout, and the texts above the field.", BreakoutJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The list of the best games.")]
    public required HighScoreStyle HighScores { get; init; }

    [DataValue("The texts in and above the field while playing. Their places and sizes are in the unit of field.json.")]
    public required StatusStyle Status { get; init; }

    [DataValue("Replaces the text below the heading after one of the best games. {score} is the number of points.")]
    public required string NewHighScore { get; init; }

    [DataValue("What the player reads when the settings or high scores are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    [DataValue("The screens with a menu.")]
    public required MenuScreens Screens { get; init; }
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

/// <summary>The screens with a menu.</summary>
internal sealed record MenuScreens
{
    [DataValue("The first screen.")]
    public required BreakoutScreen Title { get; init; }

    [DataValue("The settings.")]
    public required BreakoutScreen Settings { get; init; }

    [DataValue("The screen while the game is paused.")]
    public required BreakoutScreen Paused { get; init; }

    [DataValue("The screen after losing the last ball.")]
    public required BreakoutScreen GameLost { get; init; }

    [DataValue("The screen after winning the last level.")]
    public required BreakoutScreen GameWon { get; init; }
}

/// <summary>A screen with a menu. In its note, {score} is the number of points.</summary>
internal sealed record BreakoutScreen : MenuScreen<MenuAction>
{
    [DataValue("Where the top of the list of the best games is. Without it the screen has no list.", Minimum = 0, Maximum = 10000)]
    public float? HighScoresTop { get; init; }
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

    /// <summary>Shows the licenses of the software in the game, in the player's text program.</summary>
    Licenses,
}
