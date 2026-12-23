using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Starts games.</summary>
public static class GameRunner
{
    /// <summary>Opens a window and runs the game in it until the player closes the window.</summary>
    /// <remarks>Call this from the program's <c>Main</c> method, because macOS allows windows only on that thread.</remarks>
    /// <param name="game">The game to run.</param>
    /// <param name="settings">The window's title and size, and the speed of the simulation.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when SDL3 is missing, the window cannot be opened or the graphics card cannot be used.
    /// </exception>
    public static void Run(Game game, GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);

        // These close in the opposite order, which SDL needs: the graphics card, then the window, then SDL itself.
        using PlatformSession platform = new();
        using PlatformWindow window = new(settings.Title, settings.WindowWidth, settings.WindowHeight);
        using WindowRenderer renderer = new(window);

        WindowedGame windowedGame = new(game, window, renderer);
        new GameLoop(windowedGame, TimeProvider.System, settings.StepsPerSecond).Run();
    }
}
