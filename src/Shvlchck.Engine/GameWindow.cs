using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>The window that shows a game.</summary>
/// <remarks>A game that runs without a window, such as in a test, can use this too. It only remembers what the game asked for.</remarks>
public sealed class GameWindow
{
    private readonly PlatformWindow? window;
    private readonly LicenseNotices? licenses;

    /// <param name="window">The window on the desktop, or null when there is none.</param>
    /// <param name="licenses">What <see cref="ShowLicenses"/> shows, or null when nobody is there to read it.</param>
    internal GameWindow(PlatformWindow? window, LicenseNotices? licenses)
    {
        this.window = window;
        this.licenses = licenses;
    }

    /// <summary>Gets or sets whether the game covers the whole screen.</summary>
    /// <remarks>The system can refuse a change. Read this again to find out, but the game does not have to care.</remarks>
    public bool IsFullScreen
    {
        get => window?.IsFullScreen ?? field;

        set
        {
            field = value;
            window?.IsFullScreen = value;
        }
    }

    /// <summary>Shows the licenses of the software inside the exported game, in the player's text program.</summary>
    /// <remarks>
    /// Players must be able to read them, so every game needs a key or a line in a menu that calls this. A game that runs without
    /// a window shows nothing. Before a game is exported, the text only says so.
    /// </remarks>
    public void ShowLicenses()
    {
        licenses?.Show();
    }

    internal bool IsCloseRequested { get; private set; }

    /// <summary>Ends the game, as if the player had closed the window. The step that calls this is the last one.</summary>
    public void Close()
    {
        IsCloseRequested = true;
    }
}
