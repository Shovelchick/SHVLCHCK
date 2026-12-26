using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>What a player can change on a settings screen: the two volumes and full screen.</summary>
/// <remarks>
/// These are the contents of <c>settings.json</c>. The one in the game's data has the settings of a new player. The player's own
/// one has the same format, and <see cref="SettingsKeeper"/> keeps it. Its schema is <c>schemas/settings.schema.json</c>.
/// </remarks>
public sealed record PlayerSettings
{
    /// <summary>The name of the file, in the game's data folder and among the player's files.</summary>
    public const string FileName = "settings.json";

    /// <summary>Gets the format of the file.</summary>
    public static DataFormat<PlayerSettings> Format { get; } = new(
        "settings", version: 1, "What a player can change on the settings screen.", MenusJson.Default.PlayerSettings);

    /// <summary>Gets the volume of the music, from 0 for silent to 100.</summary>
    [DataValue("The volume of the music, from 0 for silent to 100.", Minimum = 0, Maximum = 100)]
    public required int MusicVolume { get; init; }

    /// <summary>Gets the volume of all other sounds, from 0 for silent to 100.</summary>
    [DataValue("The volume of all other sounds, from 0 for silent to 100.", Minimum = 0, Maximum = 100)]
    public required int EffectsVolume { get; init; }

    /// <summary>Gets whether the game covers the whole screen.</summary>
    [DataValue("Whether the game covers the whole screen.")]
    public required bool IsFullScreen { get; init; }

    /// <summary>Gets <see cref="MusicVolume"/> in the form that the sound mixer's <c>MusicVolume</c> takes.</summary>
    [JsonIgnore]
    public float MusicLoudness => ToLoudness(MusicVolume);

    /// <summary>Gets <see cref="EffectsVolume"/> in the form that the sound mixer's <c>EffectsVolume</c> takes.</summary>
    [JsonIgnore]
    public float EffectsLoudness => ToLoudness(EffectsVolume);

    /// <summary>Adds the settings to what a game reports about itself.</summary>
    /// <param name="state">The group for them, such as <c>state.AddGroup("settings")</c>.</param>
    public void ReportState(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        state.Add("musicVolume", MusicVolume);
        state.Add("effectsVolume", EffectsVolume);
        state.Add("isFullScreen", IsFullScreen);
    }

    /// <summary>Ears notice changes of quiet sounds more, so half the volume is a quarter of the loudness.</summary>
    private static float ToLoudness(int percent)
    {
        float part = percent / 100f;
        return part * part;
    }
}
