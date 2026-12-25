using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>look.json</c>: all colors, sizes and texts of the picture.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The colors, sizes and texts of everything on the screen.", SpadeworkJson.Default.LookFile);

    [DataValue("How much of the room is visible. A larger room is always visible as a whole, so everything gets smaller.")]
    public required ViewLook View { get; init; }

    [DataValue("The tiles.")]
    public required TilesLook Tiles { get; init; }

    [DataValue("The character, which is a plain box with a face.")]
    public required CharacterLook Character { get; init; }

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

/// <summary>The look of the character. Its size is in <c>feel.json</c>.</summary>
internal sealed record CharacterLook
{
    [DataValue("The color of the box.")]
    public required Color Body { get; init; }

    [DataValue("The color of the face, which shows where the character looks.")]
    public required Color Face { get; init; }

    [DataValue("The width of the face, as a part of the width of the box.", Minimum = 0.05, Maximum = 1)]
    public required float FaceWidth { get; init; }

    [DataValue("The height of the face, as a part of the height of the box.", Minimum = 0.05, Maximum = 1)]
    public required float FaceHeight { get; init; }

    [DataValue("How far the face is below the top of the box, as a part of its height.", Minimum = 0, Maximum = 0.95)]
    public required float FaceTop { get; init; }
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
