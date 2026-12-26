using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>Keeps the player's settings, so that they are still there after a restart.</summary>
/// <remarks>Give it to a <see cref="Menu{TAction}"/>, which then changes and saves the settings by itself.</remarks>
public sealed class SettingsKeeper
{
    private readonly SafePlayerFiles files;
    private PlayerSettings saved;

    /// <summary>Reads the player's settings.</summary>
    /// <param name="files">Where the settings are kept. A damaged file counts as none.</param>
    /// <param name="newPlayerSettings">The settings of someone who never changed them, from the game's data.</param>
    public SettingsKeeper(SafePlayerFiles files, PlayerSettings newPlayerSettings)
    {
        ArgumentNullException.ThrowIfNull(files);
        ArgumentNullException.ThrowIfNull(newPlayerSettings);
        this.files = files;
        saved = files.Read(PlayerSettings.FileName, PlayerSettings.Format) ?? newPlayerSettings;
        Current = saved;
    }

    /// <summary>Gets or sets the settings. A change counts at once, and <see cref="Save"/> keeps it.</summary>
    public PlayerSettings Current { get; set; }

    /// <summary>Writes the settings to the player's files if they changed.</summary>
    /// <remarks>
    /// A menu calls this in every step, except while the mouse drags a volume. Call it too when your game leaves a menu.
    /// </remarks>
    public void Save()
    {
        if (Current != saved)
        {
            // Also after a failure, so that the game does not try again in every step.
            saved = Current;
            files.Write(PlayerSettings.FileName, Current, PlayerSettings.Format);
        }
    }
}
