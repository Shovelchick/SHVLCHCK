using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>The window that shows a game.</summary>
/// <remarks>A game that runs without a window, such as in a test, can use this too. It only remembers what the game asked for.</remarks>
public sealed class GameWindow
{
    private readonly PlatformWindow? window;

    /// <param name="window">The window on the desktop, or null when there is none.</param>
    internal GameWindow(PlatformWindow? window)
    {
        this.window = window;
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

    internal bool IsCloseRequested { get; private set; }

    /// <summary>Ends the game, as if the player had closed the window. The step that calls this is the last one.</summary>
    public void Close()
    {
        IsCloseRequested = true;
    }
}
