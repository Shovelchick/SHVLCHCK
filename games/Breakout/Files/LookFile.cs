using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>art/look.json</c>: the pictures, colors and sizes of what is drawn. The colors of bricks are in <c>bricks.json</c>.</summary>
internal sealed record LookFile
{
    public const string FileName = "art/look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "The pictures, colors and sizes of what Breakout draws.", BreakoutJson.Default.LookFile);

    [DataValue("The picture that holds all the parts.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("Where each part is in the picture. The parts are gray, and get their color when they are drawn.")]
    public required LookParts Parts { get; init; }

    [DataValue("The colors.")]
    public required LookColors Colors { get; init; }

    [DataValue("The sizes of what is only drawn, in the unit of field.json.")]
    public required LookSizes Sizes { get; init; }
}

/// <summary>Where each part is in the picture.</summary>
internal sealed record LookParts
{
    [DataValue("A brick.")]
    public required PicturePart Brick { get; init; }

    [DataValue("The frame on top of a brick that takes more than one hit.")]
    public required PicturePart ToughFrame { get; init; }

    [DataValue("The cracks on a brick that was hit.")]
    public required PicturePart SmallCracks { get; init; }

    [DataValue("The cracks on a brick that breaks with the next hit.")]
    public required PicturePart LargeCracks { get; init; }

    [DataValue("The paddle.")]
    public required PicturePart Paddle { get; init; }

    [DataValue("The ball. Smaller ones show the lives.")]
    public required PicturePart Ball { get; init; }

    [DataValue("The arrow that shows that the ball is ready to start.")]
    public required PicturePart Arrow { get; init; }

    [DataValue("The star for winning.")]
    public required PicturePart Star { get; init; }

    [DataValue("The cross for losing.")]
    public required PicturePart Cross { get; init; }

    [DataValue("A plain white area, for walls, digits and shadows.")]
    public required PicturePart Plain { get; init; }
}

/// <summary>The color of each part.</summary>
internal sealed record LookColors
{
    [DataValue("The paddle.")]
    public required Color Paddle { get; init; }

    [DataValue("The ball and the lives.")]
    public required Color Ball { get; init; }

    [DataValue("The walls.")]
    public required Color Walls { get; init; }

    [DataValue("The area between the walls, on top of the background of the level.")]
    public required Color Field { get; init; }

    [DataValue("The score, and the squares of the levels that were reached.")]
    public required Color Score { get; init; }

    [DataValue("The squares of the levels that are still to come.")]
    public required Color LevelsLeft { get; init; }

    [DataValue("The cracks and frames on bricks.")]
    public required Color BrickDetails { get; init; }

    [DataValue("What covers the field after winning or losing.")]
    public required Color Shade { get; init; }

    [DataValue("The stars for winning.")]
    public required Color Star { get; init; }

    [DataValue("The cross for losing.")]
    public required Color Cross { get; init; }
}

/// <summary>A rectangle in the picture.</summary>
internal sealed record PicturePart
{
    [DataValue("How many pixels it is from the left side of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the top of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int Y { get; init; }

    [DataValue("The width in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Width { get; init; }

    [DataValue("The height in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Height { get; init; }

    [JsonIgnore]
    public PixelRegion Pixels => new(X, Y, Width, Height);
}
