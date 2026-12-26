using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>How a game starts.</summary>
internal sealed record GameSettings
{
    /// <summary>Gets the text in the window's title bar.</summary>
    /// <exception cref="ArgumentException">
    /// Thrown when the title is empty.
    /// </exception>
    public required string Title
    {
        get;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Title));
            field = value;
        }
    }

    /// <summary>Gets the width of the window's drawing area when it opens. The player can resize it.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the width is less than 1.
    /// </exception>
    public int WindowWidth
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(WindowWidth));
            field = value;
        }
    } = 1280;

    /// <summary>Gets the height of the window's drawing area when it opens. The player can resize it.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the height is less than 1.
    /// </exception>
    public int WindowHeight
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(WindowHeight));
            field = value;
        }
    } = 720;

    /// <summary>Gets how many simulation steps make one second of game time, from 1 to 1000.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the number is less than 1 or more than 1000.
    /// </exception>
    public int StepsPerSecond
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1, nameof(StepsPerSecond));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1000, nameof(StepsPerSecond));
            field = value;
        }
    } = 60;

    /// <summary>Gets whether the edges of 3D shapes are smoothed, if the graphics card can do it.</summary>
    public bool SmoothsEdges { get; init; }

    /// <summary>Gets how many pixels of the art make one unit of the world, or null for a game that is not pixel art.</summary>
    public int? ArtPixelsPerUnit { get; init; }

    /// <summary>Gets the game's actions with their keys and buttons, or null when the player controls nothing.</summary>
    public InputFile? Input { get; init; }

    public ScreenSize WindowSize => new(WindowWidth, WindowHeight) { ArtPixelsPerUnit = ArtPixelsPerUnit };

    /// <summary>The names of the actions. A game without an input file has none.</summary>
    public IReadOnlyList<string> ActionNames => Input is null ? [] : [.. Input.Actions.Keys];

    /// <summary>Takes the settings from a game's <c>game.json</c> and, if it has one, its <c>input.json</c>.</summary>
    /// <param name="data">The game's data.</param>
    /// <returns>The settings. Use <c>with</c> to change some of them.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when <c>game.json</c> is missing, or when one of the files has mistakes. The message lists all of them.
    /// </exception>
    public static GameSettings From(GameData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        GameFile game = data.ReadGameFile();

        return new GameSettings
        {
            Title = game.Title,
            WindowWidth = game.Window.Width,
            WindowHeight = game.Window.Height,
            StepsPerSecond = game.StepsPerSecond,
            SmoothsEdges = game.SmoothEdges ?? false,
            ArtPixelsPerUnit = game.PixelArt?.PixelsPerUnit,
            Input = data.ReadInputFile(),
        };
    }
}
