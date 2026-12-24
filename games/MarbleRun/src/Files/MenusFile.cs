using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of the menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of Marble Run.", MarbleRunJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("What stands beside a course that was finished before. {best} is the best time.")]
    public required string BestTime { get; init; }

    [DataValue("What stands beside a course that was never finished.")]
    public required string NoBestTime { get; init; }

    [DataValue("Replaces the note after a finish with a new best time. {course} is the name of the course and {time} is the time.")]
    public required string NewBestTime { get; init; }

    [DataValue("What the player reads when the settings or best times are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    [DataValue(
        "The screens with a menu. In their notes, {course} is the name of the course, {left} is the time that is left, {time} is "
            + "the time that was needed and {best} is the best time.")]
    public required MenuScreens Screens { get; init; }
}

/// <summary>The screens with a menu.</summary>
internal sealed record MenuScreens
{
    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The choice of a course. The game adds a line for each course above these lines.")]
    public required MenuScreen<MenuAction> Courses { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen<MenuAction> Settings { get; init; }

    [DataValue("The screen while the game is paused.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The screen after a finish, when another course follows.")]
    public required MenuScreen<MenuAction> Finished { get; init; }

    [DataValue("The screen after the finish of the last course.")]
    public required MenuScreen<MenuAction> LastFinished { get; init; }

    [DataValue("The screen after the time ran out.")]
    public required MenuScreen<MenuAction> Lost { get; init; }

    [JsonIgnore]
    public IReadOnlyList<MenuScreen<MenuAction>> All => [Title, Courses, Settings, Paused, Finished, LastFinished, Lost];
}

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Opens the choice of a course. A paused attempt ends.</summary>
    Courses,

    /// <summary>Starts the course of the line. Only the game adds such lines, to the choice of a course.</summary>
    StartCourse,

    /// <summary>Goes on with the paused attempt.</summary>
    Continue,

    /// <summary>Begins the same course again.</summary>
    Restart,

    /// <summary>Starts the course after this one.</summary>
    NextCourse,

    /// <summary>Opens the settings.</summary>
    Settings,

    /// <summary>Goes back to the screen before this one.</summary>
    Back,

    /// <summary>Goes to the first screen. A paused attempt ends.</summary>
    Title,

    /// <summary>Closes the program.</summary>
    Quit,

    /// <summary>Shows the licenses of the software in the game, in the player's text program.</summary>
    Licenses,
}
