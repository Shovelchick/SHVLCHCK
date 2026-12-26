using Shvlchck.Core;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Tells a game how large the picture in its window is.</summary>
internal static class WindowScreenSize
{
    /// <summary>Gives the size of the picture. A window without an area is not drawn, but the game may still calculate with it.</summary>
    /// <param name="window">The window.</param>
    /// <param name="artPixelsPerUnit">How the game is drawn as pixel art, or null when it is not.</param>
    public static ScreenSize Read(PlatformWindow window, int? artPixelsPerUnit)
    {
        (int width, int height) = window.GetSizeInPixels();
        return new ScreenSize(Math.Max(1, width), Math.Max(1, height)) { ArtPixelsPerUnit = artPixelsPerUnit };
    }
}
