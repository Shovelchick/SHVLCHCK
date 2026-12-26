using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Core.Input;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Starts games without a window, for tests.</summary>
public static class HeadlessGame
{
    /// <summary>Starts a game without a window, and loads it. No step has run yet.</summary>
    /// <remarks>
    /// Without screenshots it needs no graphics card. With them, call this from the program's <c>Main</c> method on macOS, which
    /// allows drawing only on that thread.
    /// </remarks>
    /// <typeparam name="TGame">The game's class.</typeparam>
    /// <param name="createGame">Creates the game, such as <c>start => new MyGame(start)</c>.</param>
    /// <param name="seed">The seed of the random numbers, 0 or higher. The same seed and input give the same game.</param>
    /// <param name="canTakeScreenshots">Whether to use the graphics card, which <see cref="HeadlessGame{TGame}.TakeScreenshot"/> needs.</param>
    /// <param name="screenSize">The size of the picture, or null for the size of the window in <c>game.json</c>.</param>
    /// <param name="data">The game's data, or null for its own. The caller disposes what it gives here.</param>
    /// <param name="playerFiles">The player's files, or null for a new player whose files are forgotten at the end.</param>
    /// <param name="isExported">What <see cref="GameStart.IsExported"/> says, to test how the game is for players.</param>
    /// <returns>The game. Dispose it at the end.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the data has mistakes, or when screenshots are wanted and the graphics card cannot be used.
    /// </exception>
    public static HeadlessGame<TGame> Start<TGame>(
        Func<GameStart, TGame> createGame,
        int seed = GameRunner.DefaultSeed,
        bool canTakeScreenshots = false,
        ScreenSize? screenSize = null,
        GameData? data = null,
        PlayerFiles? playerFiles = null,
        bool isExported = false)
        where TGame : Game
    {
        ArgumentNullException.ThrowIfNull(createGame);
        ArgumentOutOfRangeException.ThrowIfNegative(seed);
        GameData? ownData = data is null ? GameData.Open(typeof(TGame).Assembly) : null;

        try
        {
            GameStart start = new(data ?? ownData!, playerFiles ?? PlayerFiles.InMemory(), new RandomNumbers(seed), isExported);
            return new HeadlessGame<TGame>(createGame, start, screenSize, canTakeScreenshots, ownData);
        }
        catch
        {
            ownData?.Dispose();
            throw;
        }
    }
}

/// <summary>A game that runs without a window, as fast as it can. Create it with <see cref="HeadlessGame.Start"/>.</summary>
/// <typeparam name="TGame">The game's class.</typeparam>
public sealed class HeadlessGame<TGame> : IDisposable
    where TGame : Game
{
    private readonly GameSettings settings;
    private readonly GameData? ownData;
    private readonly int seed;
    private readonly GameWindow window = new(window: null, licenses: null);
    private readonly ScreenSize screenSize;
    private readonly InputState input;
    private readonly PlatformSession? platform;
    private readonly GraphicsDevice graphics;
    private readonly ImageRenderer? renderer;
    private readonly Frame frame;
    private readonly SilentSpeakers speakers;
    private readonly List<PlayedSound> playedSounds = [];

    /// <summary>Where the loops and the music that still play are in the list, by the number that the mixer gave them.</summary>
    private readonly Dictionary<long, int> soundsThatGoOn = [];

    /// <summary>The step that runs now, or the last one that did. 0 while the game loads.</summary>
    private long currentStep;

    private bool isDisposed;

    internal HeadlessGame(
        Func<GameStart, TGame> createGame, GameStart start, ScreenSize? screenSize, bool canTakeScreenshots, GameData? ownData)
    {
        this.ownData = ownData;
        seed = start.Random.Seed;
        settings = GameSettings.From(start.Data);
        this.screenSize = (screenSize ?? settings.WindowSize) with { ArtPixelsPerUnit = settings.ArtPixelsPerUnit };
        input = new InputState(settings.ActionNames, this.screenSize);
        Game = createGame(start) ?? throw new ArgumentException("createGame gave null instead of a game.", nameof(createGame));

        try
        {
            if (canTakeScreenshots)
            {
                platform = new PlatformSession();
                graphics = new GraphicsDevice(debugMode: false);
                renderer = new ImageRenderer(
                    graphics, this.screenSize, new EdgeSmoothing(settings.SmoothsEdges, Console.Error));
            }
            else
            {
                graphics = GraphicsDevice.CreateWithoutCard();
            }

            frame = new Frame(graphics);
            SoundMixer mixer = CreateMixer();
            speakers = new SilentSpeakers(mixer, settings.StepsPerSecond);
            Game.Load(new GameDevices(graphics, mixer, window));
        }
        catch
        {
            CloseDevices();
            throw;
        }
    }

    /// <summary>Gets the game, so that a test can look at it.</summary>
    public TGame Game { get; }

    /// <summary>Gets how many steps have run.</summary>
    public long StepCount { get; private set; }

    /// <summary>Gets whether the game closed its window. No more steps run after that.</summary>
    public bool IsClosed => window.IsCloseRequested;

    /// <summary>Gets every effect and all music that the game has started so far, in order.</summary>
    /// <remarks>
    /// Nothing is heard, but a test can check that the right sound plays at the right moment. Music that the game asks for in
    /// every step is here only once, until other music starts or it is stopped and starts again.<br/>
    /// When music or a loop is stopped, its entry gets a <see cref="PlayedSound.StoppedStep"/>.
    /// </remarks>
    public IReadOnlyList<PlayedSound> PlayedSounds => playedSounds;

    internal int StepsPerSecond => settings.StepsPerSecond;

    /// <summary>Runs steps with written input.</summary>
    /// <remarks>
    /// Each line is one instruction: <c>wait 30 steps</c>, <c>press launch</c>, <c>hold move-left and launch for 30 steps</c>,
    /// <c>hold move-left at 0.5 for 30 steps</c>, <c>move mouse to 640 360</c>, <c>lose focus</c> or
    /// <c>drop file songs/castle.txt</c>. A press takes two steps: one with the key down and one with it up. A mouse move, losing the
    /// focus and dropping a file take none. The path of a file can be a whole one, or begin at the current folder.
    /// </remarks>
    /// <param name="script">The instructions.</param>
    /// <param name="afterStep">Called after every step, for example to check something that must always be true.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the script has mistakes. The message lists all of them.
    /// </exception>
    public void Play(string script, Action? afterStep = null)
    {
        ArgumentNullException.ThrowIfNull(script);
        Play(InputScript.Read(script, "script", settings.ActionNames, settings.StepsPerSecond, seed), afterStep);
    }

    /// <summary>Runs steps with recorded input.</summary>
    /// <param name="recording">What the player does. The game must have started with its seed.</param>
    /// <param name="afterStep">Called after every step, for example to check something that must always be true.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the recording was made with another seed or speed, or has an action that the game does not have.
    /// </exception>
    public void Play(InputRecording recording, Action? afterStep = null)
    {
        ArgumentNullException.ThrowIfNull(recording);
        InputPath.ThrowIfOtherSpeed(settings, recording);

        if (recording.Seed != seed)
        {
            throw new ShvlchckException(
                InputErrorCodes.RecordingFailed,
                $"The recording was made with the seed {recording.Seed}, but the game started with {seed}, so it would not be the "
                    + "same game. Give HeadlessGame.Start the seed of the recording.");
        }

        foreach (InputState stepInput in recording.Play(input))
        {
            if (IsClosed)
            {
                return;
            }

            currentStep = StepCount + 1;
            speakers.PlayStep();
            Game.Update(new StepTime(StepCount, settings.StepsPerSecond), stepInput);
            StepCount++;
            afterStep?.Invoke();
        }
    }

    /// <summary>Asks the game for its state, which is what it adds in <see cref="Engine.Game.ReportState"/>.</summary>
    /// <returns>The state. <see cref="GameState.ToJson"/> makes it readable, and easy to compare.</returns>
    public GameState GetState()
    {
        GameState state = new();
        Game.ReportState(state);
        return state;
    }

    /// <summary>Draws the game the way the last step left it.</summary>
    /// <returns>The picture. <see cref="Image.SavePng"/> saves it.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the game was started without <c>canTakeScreenshots: true</c>.
    /// </exception>
    /// <exception cref="ShvlchckException">
    /// Thrown when the graphics card fails.
    /// </exception>
    public Image TakeScreenshot()
    {
        if (renderer is null)
        {
            throw new InvalidOperationException(
                "This game cannot draw, because it was started without the graphics card. Use HeadlessGame.Start(..., "
                    + "canTakeScreenshots: true).");
        }

        DrawFrame();
        return renderer.Draw(frame);
    }

    /// <summary>Ends the game. Calling it again does nothing.</summary>
    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        CloseDevices();
        ownData?.Dispose();
    }

    /// <summary>Lets the game draw, so that its mistakes are noticed also when nobody wants a picture.</summary>
    internal void DrawFrame()
    {
        // A blend of 1 shows the game exactly as the last step left it.
        frame.Begin(blend: 1f, screenSize);
        Game.Draw(frame);
        frame.ThrowIfSomethingWasFreed();
    }

    private SoundMixer CreateMixer()
    {
        return new SoundMixer { SoundStarted = RememberSound, SoundStopped = RememberStop };
    }

    private void RememberSound(StartedSound sound)
    {
        if (sound.Number != 0)
        {
            soundsThatGoOn.Add(sound.Number, playedSounds.Count);
        }

        playedSounds.Add(new PlayedSound(currentStep, sound.File, sound.IsMusic, sound.Volume, sound.Pan, sound.Pitch)
        {
            IsLoop = sound.IsLoop,
        });
    }

    private void RememberStop(long soundNumber)
    {
        if (soundsThatGoOn.Remove(soundNumber, out int index))
        {
            playedSounds[index] = playedSounds[index] with { StoppedStep = currentStep };
        }
    }

    /// <summary>Some can still be missing when the start failed.</summary>
    private void CloseDevices()
    {
        renderer?.Dispose();
        ((IDisposable?)graphics)?.Dispose();
        platform?.Dispose();
    }
}
