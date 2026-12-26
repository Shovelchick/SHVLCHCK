using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>look.json</c>: all colors, sizes and texts of the picture.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The colors, sizes and texts of everything on the screen.", SpadeworkJson.Default.LookFile);

    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static LookFile Read(GameData data)
    {
        LookFile look = data.Read(FileName, Format);
        IReadOnlyList<int> slownesses = look.AnimationScreen.Slownesses;

        return slownesses.Count == 0 || slownesses.Any(slowness => slowness < 1)
            ? throw DataMistake.In(FileName, "'slownesses' needs at least one number, and each one must be 1 or more.")
            : look;
    }

    [DataValue("How much of the room is visible. A larger room is always visible as a whole, so everything gets smaller.")]
    public required ViewLook View { get; init; }

    [DataValue("The tiles.")]
    public required TilesLook Tiles { get; init; }

    [DataValue("The screen that shows each animation on its own, while the game is being made.")]
    public required AnimationScreenLook AnimationScreen { get; init; }

    [DataValue("The texts.")]
    public required TextsLook Texts { get; init; }
}

/// <summary>How much of the room is visible.</summary>
internal sealed record ViewLook
{
    [DataValue("The least number of tiles from the left to the right.", Minimum = 1, Maximum = 1000)]
    public required float TilesWide { get; init; }

    [DataValue("The least number of tiles from the bottom to the top.", Minimum = 1, Maximum = 1000)]
    public required float TilesHigh { get; init; }
}

/// <summary>The look of the tiles.</summary>
internal sealed record TilesLook
{
    [DataValue("How many pixels a tile is wide and high.", Minimum = 4, Maximum = 256)]
    public required int Pixels { get; init; }

    [DataValue("The color of the air, and of everything around the room.")]
    public required Color Air { get; init; }

    [DataValue("The color of solid ground.")]
    public required Color Solid { get; init; }

    [DataValue("The color of slopes.")]
    public required Color Slope { get; init; }

    [DataValue("The color of ledges, which hold only what comes from above.")]
    public required Color Ledge { get; init; }

    [DataValue("How thick a ledge looks, in tiles. It holds only at its top.", Minimum = 0.05, Maximum = 1)]
    public required float LedgeThickness { get; init; }

    [DataValue("The color of the thin lines between the tiles, which help to measure jumps.")]
    public required Color Grid { get; init; }

    [DataValue("How strong the thin lines are. With 0 there are none, and with 1 nothing shines through.", Minimum = 0, Maximum = 1)]
    public required float GridStrength { get; init; }
}

/// <summary>The screen that shows each animation on its own.</summary>
internal sealed record AnimationScreenLook
{
    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("The color of the ground.")]
    public required Color Ground { get; init; }

    [DataValue("The color of the marks in the ground, one for each tile. A foot on the ground must move exactly as they do.")]
    public required Color Mark { get; init; }

    [DataValue("The height of the ground, in tiles from the bottom of the picture.", Minimum = 0, Maximum = 20)]
    public required float GroundHeight { get; init; }

    [DataValue("How many times larger than in the game the large picture is.", Minimum = 1, Maximum = 20)]
    public required float Scale { get; init; }

    [DataValue("Where the same picture stands in the size of the game, facing left, in tiles to the right of the large one.")]
    public required float SmallPictureRight { get; init; }

    [DataValue("The speeds to choose from, as how many times slower than in the game. The first one is there at the start.")]
    public required IReadOnlyList<int> Slownesses { get; init; }

    [DataValue(
        "How long what comes after an animation shows, in seconds, before the animation begins again.", Minimum = 0, Maximum = 60)]
    public required float SecondsAfterEnd { get; init; }

    [DataValue(
        "What the line at the top says. {name} becomes the animation, {frame} the frame, {last} its last frame, {moments} the names of "
            + "the moments at this frame, and {slowness} how many times slower than in the game it plays.")]
    public required string Title { get; init; }

    [DataValue("What a person can press here.")]
    public required string Help { get; init; }
}

/// <summary>The texts and how they look.</summary>
internal sealed record TextsLook
{
    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The height of a line of text, in tiles.", Minimum = 0.1, Maximum = 5)]
    public required float LineHeight { get; init; }

    [DataValue("The distance between a text and the edges of the picture or of its panel, in tiles.", Minimum = 0, Maximum = 5)]
    public required float Margin { get; init; }

    [DataValue("The color of the help.")]
    public required Color HelpColor { get; init; }

    [DataValue("The color of a short notice.")]
    public required Color NoticeColor { get; init; }

    [DataValue("The color of a mistake in a data file.")]
    public required Color MistakeColor { get; init; }

    [DataValue("The color of the panel behind a notice or a mistake.")]
    public required Color Panel { get; init; }

    [DataValue("What the player can press.")]
    public required string Help { get; init; }

    [DataValue("Another line of help, only while the game is being made. An exported game does not have it.")]
    public required string DevelopmentHelp { get; init; }

    [DataValue("The notice after the data files were read again.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("How long a notice stays, in seconds. A mistake stays until it is corrected.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}
