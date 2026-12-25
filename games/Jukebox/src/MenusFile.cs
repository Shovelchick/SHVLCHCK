using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Menus;

namespace Shvlchck.Games.Jukebox;

/// <summary>The contents of <c>menus.json</c>: the texts, places, sizes and colors of the menus.</summary>
internal sealed record MenusFile
{
    public const string FileName = "menus.json";

    public static DataFormat<MenusFile> Format { get; } = new(
        "menus", version: 1, "The menus of the jukebox.", JukeboxJson.Default.MenusFile);

    [DataValue("The sizes and colors that all menus share.")]
    public required MenuStyle Style { get; init; }

    [DataValue("The first menu, with the settings.")]
    public required MenuScreen<MenuAction> Main { get; init; }

    [DataValue("The choice of a song. The game adds a line for each song in music.json above these lines.")]
    public required MenuScreen<MenuAction> Songs { get; init; }

    [DataValue("What the player reads when the settings are damaged or cannot be saved.")]
    public required PlayerFileTexts PlayerFiles { get; init; }
}

/// <summary>What a line of a menu does.</summary>
[JsonConverter(typeof(DataEnumConverter<MenuAction>))]
internal enum MenuAction
{
    /// <summary>Opens the choice of a song.</summary>
    Songs,

    /// <summary>Plays the song of the line. Only the game adds such lines, to the choice of a song.</summary>
    PlaySong,

    /// <summary>Goes back to the menu before this one, or to the music.</summary>
    Back,

    /// <summary>Shows the licenses of the software in the jukebox, in the player's text program.</summary>
    Licenses,

    /// <summary>Closes the program.</summary>
    Quit,
}
