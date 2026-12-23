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
        using GraphicsDevice graphics = new();
        using WindowRenderer renderer = new(graphics, window);

        game.Load(graphics);
        WindowedGame windowedGame = new(game, window, renderer, new Frame(graphics));
        new GameLoop(windowedGame, TimeProvider.System, settings.StepsPerSecond).Run();
    }

    /// <summary>Runs the game without a window for a number of steps, and draws one picture at the end.</summary>
    /// <remarks>
    /// The picture is as large as the window would be. The same steps give the same picture, apart from tiny differences
    /// between graphics cards.<br/>
    /// Call this from the program's <c>Main</c> method, because macOS allows it only on that thread.
    /// </remarks>
    /// <param name="game">The game to run. Use a new one for each picture.</param>
    /// <param name="settings">The size of the picture and the speed of the simulation.</param>
    /// <param name="steps">How many simulation steps to run first.</param>
    /// <returns>The picture, which <see cref="Image.SavePng"/> can save.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="steps"/> is below 0.
    /// </exception>
    /// <exception cref="ShvlchckException">
    /// Thrown when SDL3 is missing or the graphics card cannot be used.
    /// </exception>
    public static Image TakeScreenshot(Game game, GameSettings settings, int steps)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);

        ScreenSize size = new(settings.WindowWidth, settings.WindowHeight);

        using PlatformSession platform = new();
        using GraphicsDevice graphics = new();
        using ImageRenderer renderer = new(graphics, size);

        game.Load(graphics);

        for (int stepNumber = 0; stepNumber < steps; stepNumber++)
        {
            game.Update(new StepTime(stepNumber, settings.StepsPerSecond));
        }

        // A blend of 1 shows the game exactly as the last step left it.
        Frame frame = new(graphics);
        frame.Begin(blend: 1f, size);
        game.Draw(frame);
        return renderer.Draw(frame);
    }
}
