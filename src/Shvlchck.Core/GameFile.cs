namespace Shvlchck.Core;

/// <summary>The contents of <c>game.json</c>, the file that every game's data folder starts with.</summary>
/// <remarks><see cref="GameData.ReadGameFile"/> reads it.</remarks>
public sealed record GameFile
{
    /// <summary>The name of the file in the data folder.</summary>
    public const string FileName = "game.json";

    /// <summary>Gets the format of the file.</summary>
    public static DataFormat<GameFile> Format { get; } = new(
        "game", version: 1, "The main facts about a game, and how it starts.", EngineJson.Default.GameFile);

    /// <summary>Gets the short name that tells this game apart from the publisher's other games.</summary>
    [DataValue(
        "A short name that tells this game apart from the publisher's other games. The player's saves are kept under it, "
            + "so never change it after players have the game.",
        Pattern = "^[a-z0-9]+(-[a-z0-9]+)*$",
        PatternMeaning = "lowercase letters, digits and single hyphens, such as my-game")]
    public required string Id { get; init; }

    /// <summary>Gets the name that players see.</summary>
    [DataValue("The name that players see, such as in the window's title bar.", Pattern = @"\S", PatternMeaning = "text that is not blank")]
    public required string Title { get; init; }

    /// <summary>Gets the name of the person or company that makes the game.</summary>
    [DataValue(
        "The person or company that makes the game. The player's saves are kept in a folder with this name, so never "
            + "change it after players have the game.",
        Pattern = @"^[\p{L}\p{N}]([\p{L}\p{N} .,&'\-]{0,58}[\p{L}\p{N}])?$",
        PatternMeaning = "at most 60 letters, digits, spaces and . , & ' - characters, with a letter or digit at each end")]
    public required string Publisher { get; init; }

    /// <summary>Gets the game's own version, such as 0.1.0.</summary>
    [DataValue(
        "The game's own version.",
        Pattern = @"^[0-9]+\.[0-9]+\.[0-9]+$",
        PatternMeaning = "three numbers with dots between them, such as 0.1.0")]
    public required string Version { get; init; }

    /// <summary>Gets the name of the picture that players see on the exported game, or null when it has none.</summary>
    [DataValue(
        "The picture that players see on the exported game. It is 1024 by 1024 pixels. Without it, the system shows its own.",
        FileExtension = ".png")]
    public string? Icon { get; init; }

    /// <summary>Gets the size of the window when the game starts.</summary>
    [DataValue("The size of the window's drawing area when the game starts. The player can resize it.")]
    public required WindowSize Window { get; init; }

    /// <summary>Gets how many simulation steps make one second of game time.</summary>
    [DataValue("How many simulation steps make one second of game time. 60 suits most games.", Minimum = 1, Maximum = 1000)]
    public required int StepsPerSecond { get; init; }

    /// <summary>Gets whether the edges of 3D shapes are smooth, or null when the file does not say so. They are not smooth then.</summary>
    [DataValue(
        "Whether the edges of 3D shapes are smooth instead of having small steps. The graphics card then works harder. "
            + "Pictures, texts and menus look the same. false if it is left out.")]
    public bool? SmoothEdges { get; init; }

    /// <summary>Gets how the game is drawn as pixel art, or null when the file does not say so. It is drawn as usual then.</summary>
    [DataValue(
        "Draws a flat view of the world as pixel art: each pixel of the pictures becomes a square of whole pixels in a window of "
            + "any size. Texts and menus stay sharp. Leave it out to draw everything as usual.")]
    public PixelArtSettings? PixelArt { get; init; }
}
