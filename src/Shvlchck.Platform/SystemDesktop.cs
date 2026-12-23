using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>What the desktop of the system does for a game outside of the game's own window.</summary>
internal static unsafe class SystemDesktop
{
    /// <summary>Shows an error and waits until the player closes it. It needs neither a window nor a graphics card.</summary>
    /// <returns>False when the system cannot show it, for example because nobody is signed in.</returns>
    public static bool ShowError(string title, string message)
    {
        return SdlPlatform.ShowSimpleMessageBox(SdlMessageBoxFlags.Error, title, message, window: null);
    }

    /// <summary>Opens a file with the program that the player uses for this kind of file.</summary>
    /// <returns>False when the system could not do it.</returns>
    public static bool OpenFile(string path)
    {
        return SdlPlatform.OpenUrl(new Uri(Path.GetFullPath(path)).AbsoluteUri);
    }
}
