using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>
/// The contents of <c>settings.json</c>. The one in the game's data holds the settings of a new player. The player's own one
/// has the same format.
/// </summary>
internal sealed record SettingsFile
{
    public const string FileName = "settings.json";

    public static DataFormat<SettingsFile> Format { get; } = new(
        "settings", version: 1, "What a player can change on the settings screen of Breakout.", BreakoutJson.Default.SettingsFile);

    [DataValue("The volume of the music, from 0 for silent to 100.", Minimum = 0, Maximum = 100)]
    public required int MusicVolume { get; init; }

    [DataValue("The volume of all other sounds, from 0 for silent to 100.", Minimum = 0, Maximum = 100)]
    public required int EffectsVolume { get; init; }

    [DataValue("Whether the game covers the whole screen.")]
    public required bool IsFullScreen { get; init; }
}
