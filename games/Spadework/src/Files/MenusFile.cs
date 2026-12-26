using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes, colors and waits of the menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of Spadework.", SpadeworkJson.Default.MenusFile);

    /// <summary>Reads the menus and checks what no schema can check.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static MenusFile Read(GameData data)
    {
        MenusFile menus = data.Read(FileName, Format);

        foreach (MenuScreen<MenuAction> screen in menus.Screens.All)
        {
            if (screen.Items.Count == 0 || screen.Items.Any(item => item.Action is null == item.Setting is null))
            {
                throw DataMistake.In(
                    FileName, $"The screen \"{screen.Heading}\" needs lines, and each one needs either an 'action' or a 'setting'.");
            }

            if (screen.Items.Any(item => item.Action == MenuAction.StartLevel))
            {
                throw DataMistake.In(
                    FileName,
                    $"The screen \"{screen.Heading}\" uses 'startLevel', but the game adds those lines by itself. Use 'levels' to open "
                        + "the choice of a level.");
            }
        }

        return menus;
    }

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("What stands beside a level that can be played and was not finished yet.")]
    public required string OpenLevel { get; init; }

    [DataValue(
        "What stands beside a finished level. {seeds} is the most seeds that were collected, {allSeeds} all seeds of the level, and "
            + "{goldenEgg} one of the two texts for the golden egg below.")]
    public required string FinishedLevel { get; init; }

    [DataValue("What stands beside a level that cannot be played yet.")]
    public required string LockedLevel { get; init; }

    [DataValue("Replaces the note of the choice of a level after a locked level was chosen.")]
    public required string LockedNote { get; init; }

    [DataValue("What {goldenEgg} becomes when the golden egg was found.")]
    public required string GoldenEggFound { get; init; }

    [DataValue("What {goldenEgg} becomes before that.")]
    public required string GoldenEggMissing { get; init; }

    [DataValue("What the player reads when the settings or the progress are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }

    [DataValue("How long the hero stands at the exit before the results show, in seconds.", Minimum = 0, Maximum = 60)]
    public required float SecondsBeforeResults { get; init; }

    [DataValue(
        "How long the results ignore the buttons, in seconds, so that a jump that was pressed just before does not skip them.",
        Minimum = 0,
        Maximum = 60)]
    public required float SecondsBeforeChoosing { get; init; }

    [DataValue(
        "The screens with a menu. In their notes, {level} is the name of the level, {seeds} the seeds that were collected, "
            + "{allSeeds} all seeds of the level and {goldenEgg} whether the golden egg was found.")]
    public required MenuScreens Screens { get; init; }
}

/// <summary>The screens with a menu.</summary>
internal sealed record MenuScreens
{
    [DataValue("The first screen.")]
    public required MenuScreen<MenuAction> Title { get; init; }

    [DataValue("The choice of a level. The game adds a line for each level above these lines.")]
    public required MenuScreen<MenuAction> Levels { get; init; }

    [DataValue("The settings.")]
    public required MenuScreen<MenuAction> Settings { get; init; }

    [DataValue("The screen while the game is paused.")]
    public required MenuScreen<MenuAction> Paused { get; init; }

    [DataValue("The screen after the exit, when another level follows.")]
    public required MenuScreen<MenuAction> Results { get; init; }

    [DataValue("The screen after the exit of the last level.")]
    public required MenuScreen<MenuAction> LastResults { get; init; }

    [JsonIgnore]
    public IReadOnlyList<MenuScreen<MenuAction>> All => [Title, Levels, Settings, Paused, Results, LastResults];
}

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Opens the choice of a level. A paused level ends.</summary>
    Levels,

    /// <summary>Starts the level of the line. Only the game adds such lines, to the choice of a level.</summary>
    StartLevel,

    /// <summary>Goes on with the paused level.</summary>
    Continue,

    /// <summary>Starts the same level again.</summary>
    Restart,

    /// <summary>Starts the level after this one.</summary>
    NextLevel,

    /// <summary>Opens the settings.</summary>
    Settings,

    /// <summary>Goes back to the screen before this one.</summary>
    Back,

    /// <summary>Goes to the first screen. A paused level ends.</summary>
    Title,

    /// <summary>Closes the program.</summary>
    Quit,

    /// <summary>Shows the licenses of the software in the game, in the player's text program.</summary>
    Licenses,
}
