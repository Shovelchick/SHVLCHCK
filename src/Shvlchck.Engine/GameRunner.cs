using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Core.Input;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Starts games.</summary>
public static class GameRunner
{
    /// <summary>Opens a window and runs the game in it until the player closes the window.</summary>
    /// <remarks>Call this from the program's <c>Main</c> method, because macOS allows windows only on that thread.</remarks>
    /// <param name="game">The game to run.</param>
    /// <param name="settings">The window's title and size, the speed of the simulation and the keys for the actions.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when SDL3 is missing, the window cannot be opened or the graphics card cannot be used.
    /// </exception>
    public static void Run(Game game, GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);

        RunInWindow(game, settings, window => new LiveInput(window, settings.Input));
    }

    /// <summary>Runs the game like <see cref="Run"/>, and saves what the player does to a file.</summary>
    /// <remarks>
    /// The file is written when the game ends, also when an error ends it. <see cref="PlayBack"/> shows the same game again.
    /// </remarks>
    /// <param name="game">The game to run.</param>
    /// <param name="settings">The window's title and size, the speed of the simulation and the keys for the actions.</param>
    /// <param name="path">Where to save the recording, such as "recordings/first.json". A file that is there is replaced.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file cannot be written, and for the same reasons as <see cref="Run"/>.
    /// </exception>
    public static void Record(Game game, GameSettings settings, string path)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);

        InputRecorder recorder = new(InputNames.GetActions(settings.Input), settings.StepsPerSecond);

        // A path that does not work must be noticed before someone plays for an hour.
        recorder.Finish().Save(path);

        try
        {
            RunInWindow(game, settings, window => new RecordingInput(new LiveInput(window, settings.Input), recorder));
        }
        finally
        {
            recorder.Finish().Save(path);
        }
    }

    /// <summary>Opens a window and shows a recorded game in it. The window closes when the recording ends.</summary>
    /// <remarks>Call this from the program's <c>Main</c> method, because macOS allows windows only on that thread.</remarks>
    /// <param name="game">A new game, in the same state as the one that was recorded.</param>
    /// <param name="settings">The window's title and size, and the speed of the simulation.</param>
    /// <param name="recording">What the player did.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the recording was made at another speed, and for the same reasons as <see cref="Run"/>.
    /// </exception>
    public static void PlayBack(Game game, GameSettings settings, InputRecording recording)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(recording);
        ThrowIfOtherSpeed(settings, recording);

        RunInWindow(game, settings, _ => new RecordedInput(recording));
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
    /// <param name="recording">What the player does during the steps, or null for nothing at all.</param>
    /// <returns>The picture, which <see cref="Image.SavePng"/> can save.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="steps"/> is below 0, or higher than the number of steps in the recording.
    /// </exception>
    /// <exception cref="ShvlchckException">
    /// Thrown when SDL3 is missing, the graphics card cannot be used or the recording was made at another speed.
    /// </exception>
    public static Image TakeScreenshot(Game game, GameSettings settings, int steps, InputRecording? recording = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentOutOfRangeException.ThrowIfNegative(steps);

        if (recording is not null)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(steps, recording.StepCount);
            ThrowIfOtherSpeed(settings, recording);
        }

        ScreenSize size = new(settings.WindowWidth, settings.WindowHeight);
        IStepInput input = recording is null ? new IdleInput(settings.Input, size) : new RecordedInput(recording);

        using PlatformSession platform = new();
        using GraphicsDevice graphics = new();
        using ImageRenderer renderer = new(graphics, size);

        game.Load(new GameDevices(graphics, new SoundMixer(), new GameWindow(window: null)));

        for (int stepNumber = 0; stepNumber < steps; stepNumber++)
        {
            game.Update(new StepTime(stepNumber, settings.StepsPerSecond), input.Next());
        }

        // A blend of 1 shows the game exactly as the last step left it.
        Frame frame = new(graphics);
        frame.Begin(blend: 1f, size);
        game.Draw(frame);
        return renderer.Draw(frame);
    }

    private static void RunInWindow(Game game, GameSettings settings, Func<PlatformWindow, IStepInput> createInput)
    {
        // These close in the opposite order, which SDL needs: the devices, then the window, then SDL itself.
        using PlatformSession platform = new();
        using PlatformWindow window = new(settings.Title, settings.WindowWidth, settings.WindowHeight);
        using GraphicsDevice graphics = new();
        using WindowRenderer renderer = new(graphics, window);

        SoundMixer mixer = new();
        using SoundDevice? soundDevice = Speakers.TryOpen(mixer, Console.Error);

        GameWindow gameWindow = new(window);
        game.Load(new GameDevices(graphics, mixer, gameWindow));
        WindowedGame windowedGame =
            new(game, window, gameWindow, createInput(window), renderer, new Frame(graphics), soundDevice);
        new GameLoop(windowedGame, TimeProvider.System, settings.StepsPerSecond).Run();
    }

    private static void ThrowIfOtherSpeed(GameSettings settings, InputRecording recording)
    {
        if (settings.StepsPerSecond != recording.StepsPerSecond)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"The recording was made with {recording.StepsPerSecond} steps per second, but the game now runs with "
                    + $"{settings.StepsPerSecond}, so it would not be the same game. Change stepsPerSecond back, or record it again.");
        }
    }
}
