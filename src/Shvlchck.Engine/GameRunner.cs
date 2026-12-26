using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Core.Input;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Starts games.</summary>
public static class GameRunner
{
    /// <summary>The seed when nobody chose one and the game must repeat.</summary>
    internal const int DefaultSeed = 0;

    /// <summary>Runs a game. This is all that a game's <c>Program.cs</c> needs.</summary>
    /// <remarks>
    /// It reads <c>game.json</c> and <c>input.json</c>, opens the window and runs until the player closes it. The arguments can
    /// ask for something else instead: <c>--record</c> and <c>--play</c> save and show what a player does, and the run command
    /// uses <c>--headless</c> to play without a window. An exported game ignores all arguments.<br/>
    /// Call this from the program's <c>Main</c> method, because macOS allows windows only on that thread.
    /// </remarks>
    /// <typeparam name="TGame">The game's class. Its data is looked for next to the project that has this class.</typeparam>
    /// <param name="args">The arguments of the program.</param>
    /// <param name="createGame">Creates the game, such as <c>start => new MyGame(start)</c>.</param>
    /// <returns>The number that the program must return. It is 0 when everything went well.</returns>
    public static int Run<TGame>(string[] args, Func<GameStart, TGame> createGame)
        where TGame : Game
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(createGame);

        return DevelopmentOptions.AreIncluded
            ? RunForDevelopment(args, createGame)
            : new ExportedGame().Run(typeof(TGame).Assembly, data => Play(data, GameSettings.From(data), createGame));
    }

    private static int RunForDevelopment<TGame>(string[] args, Func<GameStart, TGame> createGame)
        where TGame : Game
    {
        try
        {
            GameArguments arguments = GameArguments.Parse(args);
            using GameData data = GameData.Open(typeof(TGame).Assembly);

            if (arguments is HeadlessArguments headless)
            {
                return new HeadlessRun(headless, data, Console.Out, Console.Error).Run(createGame);
            }

            RunInWindow(arguments, data, createGame);
            return GameExitCode.Success;
        }
        catch (WrongArgumentsException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return GameExitCode.WrongUsage;
        }
        catch (ShvlchckException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return GameExitCode.Failed;
        }
    }

    private static void RunInWindow<TGame>(GameArguments arguments, GameData data, Func<GameStart, TGame> createGame)
        where TGame : Game
    {
        GameSettings settings = GameSettings.From(data);

        switch (arguments)
        {
            case RecordArguments record:
                Record(data, settings, createGame, record.RecordingPath);
                break;

            case PlayBackArguments playBack:
                InputRecording recording = InputPath.Load(playBack.InputPath, settings, seed: null);
                InputState input = new(settings.ActionNames, settings.WindowSize);
                RunInWindow(
                    createGame(CreateRepeatableStart(data, recording.Seed)),
                    data,
                    settings,
                    _ => new RecordedInput(recording, input));
                break;

            default:
                Play(data, settings, createGame);
                break;
        }
    }

    /// <summary>Runs the game for someone who wants to play, with the player's own files.</summary>
    private static void Play(GameData data, GameSettings settings, Func<GameStart, Game> createGame)
    {
        GameStart start = new(
            data,
            PlayerFiles.ForGame(data.ReadGameFile()),
            new RandomNumbers(ChooseSeed()),
            isExported: !DevelopmentOptions.AreIncluded);
        RunInWindow(createGame(start), data, settings, window => new LiveInput(window, settings.Input, settings.ArtPixelsPerUnit));
    }

    /// <summary>Runs the game and writes down what the player does. The file is also written when an error ends the game.</summary>
    internal static void Record(GameData data, GameSettings settings, Func<GameStart, Game> createGame, string path)
    {
        int seed = ChooseSeed();
        InputRecorder recorder = new(settings.ActionNames, settings.StepsPerSecond, seed);

        // A path that does not work must be noticed before someone plays for an hour.
        recorder.Finish().Save(path);

        try
        {
            RunInWindow(
                createGame(CreateRepeatableStart(data, seed)),
                data,
                settings,
                window => new RecordingInput(new LiveInput(window, settings.Input, settings.ArtPixelsPerUnit), recorder));
        }
        finally
        {
            recorder.Finish().Save(path);
        }
    }

    private static void RunInWindow(
        Game game, GameData data, GameSettings settings, Func<PlatformWindow, IStepInput> createInput)
    {
        // These close in the opposite order, which SDL needs: the devices, then the window, then SDL itself.
        using PlatformSession platform = new();
        using PlatformWindow window = new(settings.Title, settings.WindowWidth, settings.WindowHeight);
        using GraphicsDevice graphics = new(debugMode: false);
        using WindowRenderer renderer = new(graphics, window, new EdgeSmoothing(settings.SmoothsEdges, Console.Error));

        SoundMixer mixer = new();
        using SoundDevice? soundDevice = Speakers.TryOpen(mixer, Console.Error);
        SilentSpeakers? silentSpeakers = soundDevice is null ? new SilentSpeakers(mixer, settings.StepsPerSecond) : null;

        GameWindow gameWindow = new(window, LicenseNotices.For(game.GetType().Assembly, data.ReadGameFile().Id));
        game.Load(new GameDevices(graphics, mixer, gameWindow));
        WindowedGame windowedGame = new(
            game,
            window,
            gameWindow,
            createInput(window),
            renderer,
            new Frame(graphics),
            soundDevice,
            silentSpeakers,
            settings.ArtPixelsPerUnit);
        new GameLoop(windowedGame, TimeProvider.System, settings.StepsPerSecond).Run();
    }

    /// <summary>The player's own files could be different each time, so a game that must repeat never sees them. Only development repeats games.</summary>
    private static GameStart CreateRepeatableStart(GameData data, int seed)
    {
        return new GameStart(data, PlayerFiles.InMemory(), new RandomNumbers(seed), isExported: false);
    }

    /// <summary>The one place where chance enters the engine. Everything else follows from this number.</summary>
    private static int ChooseSeed()
    {
        return Random.Shared.Next();
    }
}
