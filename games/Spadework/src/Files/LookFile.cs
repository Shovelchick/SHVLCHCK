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

        if (look.AnimationScreen.Slownesses.Count == 0 || look.AnimationScreen.Slownesses.Any(slowness => slowness < 1))
        {
            throw DataMistake.In(FileName, "'slownesses' needs at least one number, and each one must be 1 or more.");
        }

        return look.Background.Count == 0
            ? throw DataMistake.In(FileName, "'background' needs at least one picture, because it also gives the air its color.")
            : look;
    }

    [DataValue("How much of a level should be visible. Because pixel art is enlarged only by whole numbers, it can be up to a tenth less in some windows, and more in others.")]
    public required ViewLook View { get; init; }

    [DataValue(
        "The pictures behind the level, from the farthest one to the nearest. The color of the farthest one at its upper left corner is "
            + "also the color of the air above it.")]
    public required IReadOnlyList<BackgroundLayerLook> Background { get; init; }

    [DataValue("The pictures of the tiles and decorations.", FileExtension = ".json")]
    public required string Tiles { get; init; }

    [DataValue("The plants and other things that only look nice.")]
    public required DecorationsLook Decorations { get; init; }

    [DataValue(
        "The animations of everything in a level that is neither ground nor alive: seeds, the golden egg, spikes, checkpoints, the exit "
            + "and platforms.",
        FileExtension = ".json")]
    public required string Pieces { get; init; }

    [DataValue("How the picture shows that nothing can hurt the hero for a moment.")]
    public required SafeTimeLook SafeTime { get; init; }

    [DataValue("The screen that shows each animation on its own, while the game is being made.")]
    public required AnimationScreenLook AnimationScreen { get; init; }

    [DataValue("The texts.")]
    public required TextsLook Texts { get; init; }
}

/// <summary>How much of a level should be visible.</summary>
internal sealed record ViewLook
{
    [DataValue("The number of tiles from the left to the right.", Minimum = 1, Maximum = 1000)]
    public required float TilesWide { get; init; }

    [DataValue("The number of tiles from the bottom to the top.", Minimum = 1, Maximum = 1000)]
    public required float TilesHigh { get; init; }
}

/// <summary>One picture behind the level.</summary>
internal sealed record BackgroundLayerLook
{
    [DataValue(
        "How fast the picture moves when the view moves, compared to the level. With 0 it stands still, as if it were very far away, "
            + "and with 1 it moves like the level itself.",
        Minimum = 0,
        Maximum = 1)]
    public required float Speed { get; init; }

    [DataValue("The picture. It is repeated from one side of the level to the other.", FileExtension = ".png")]
    public required string Picture { get; init; }
}

/// <summary>How the plants and other things grow in a level.</summary>
internal sealed record DecorationsLook
{
    [DataValue("How far a decoration can stand away from the middle of its place, in pixels of the art.", Minimum = 0, Maximum = 64)]
    public required int MostShift { get; init; }

    [DataValue(
        "How often each decoration grows. The first one that wants to grow at a place and has room there does, so large ones should "
            + "come first.")]
    public required IReadOnlyList<DecorationChance> Kinds { get; init; }
}

/// <summary>How often a decoration grows.</summary>
internal sealed record DecorationChance
{
    [DataValue("The name of the decoration in the file with the tiles.")]
    public required string Name { get; init; }

    [DataValue("On how many of the tiles it wants to grow, from 0 for none to 1 for all.", Minimum = 0, Maximum = 1)]
    public required float Chance { get; init; }
}

/// <summary>How the hero blinks while nothing can hurt her.</summary>
internal sealed record SafeTimeLook
{
    [DataValue("How long she is faint, and then as usual, in seconds. Below 0.17 it would be more than three flashes in a second.", Minimum = 0.02, Maximum = 5)]
    public required float BlinkSeconds { get; init; }

    [DataValue("What her picture is multiplied with while she is faint. The last two digits are how much of her can be seen.")]
    public required Color Tint { get; init; }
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

    [DataValue("The color of the shadow of the help, so that it can be read in front of everything.")]
    public required Color HelpShadowColor { get; init; }

    [DataValue("How far the shadow of the help is moved to the right and down, in tiles.", Minimum = 0, Maximum = 1)]
    public required float HelpShadowDistance { get; init; }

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

    [DataValue(
        "The line at the bottom. {hits} becomes how many hits she can still take, {seeds} the seeds that she has, {allSeeds} all seeds of "
            + "the level, and {goldenEgg} one of the two texts below. Leave the text empty for no line.")]
    public required string Status { get; init; }

    [DataValue("The line at the bottom after she reached the exit. It can have the same words in braces.")]
    public required string Finished { get; init; }

    [DataValue("The same line in the last level.")]
    public required string FinishedLast { get; init; }

    [DataValue("How long after reaching the exit a jump leads to the next level, in seconds.", Minimum = 0, Maximum = 60)]
    public required float SecondsBeforeGoingOn { get; init; }

    [DataValue("What {goldenEgg} becomes when she has the golden egg.")]
    public required string GoldenEggFound { get; init; }

    [DataValue("What {goldenEgg} becomes before that.")]
    public required string GoldenEggMissing { get; init; }

    [DataValue("The notice after the data files were read again.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("How long a notice stays, in seconds. A mistake stays until it is corrected.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}
