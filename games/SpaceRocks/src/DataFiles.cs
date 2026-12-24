using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.SpaceRocks;

/// <summary>The contents of <c>rules.json</c>. The unit is the engine's unit, and the picture is 10 units high.</summary>
internal sealed record RulesFile
{
    public const string FileName = "rules.json";

    public static DataFormat<RulesFile> Format { get; } = new(
        "rules", version: 1, "The numbers that change how the game plays.", SpaceRocksJson.Default.RulesFile);

    [DataValue("How many stars the player can miss.", Minimum = 1, Maximum = 99)]
    public required int Lives { get; init; }

    [DataValue("The width of the area where stars fall. Its middle is the middle of the picture.", Minimum = 1, Maximum = 100)]
    public required float FieldWidth { get; init; }

    [DataValue("The height at which stars appear. 5 is the top of the picture.", Minimum = -100, Maximum = 100)]
    public required float StarTop { get; init; }

    [DataValue("The height of the basket, where a star is caught or missed. -5 is the bottom of the picture.", Minimum = -100, Maximum = 100)]
    public required float GroundY { get; init; }

    [DataValue("The width of the basket.", Minimum = 0.1, Maximum = 100)]
    public required float BasketWidth { get; init; }

    [DataValue("How far the basket moves in one second.", Minimum = 0.1, Maximum = 1000)]
    public required float BasketSpeed { get; init; }

    [DataValue("How far a star falls in one second when the game begins.", Minimum = 0.1, Maximum = 1000)]
    public required float StarSpeed { get; init; }

    [DataValue("How much faster the stars fall after each one that is caught.", Minimum = 0, Maximum = 100)]
    public required float StarSpeedGain { get; init; }

    [DataValue("The time between two stars.", Minimum = 0.05, Maximum = 60)]
    public required float SecondsBetweenStars { get; init; }
}

/// <summary>The contents of <c>art/look.json</c>: how everything looks and sounds.</summary>
internal sealed record LookFile
{
    public const string FileName = "art/look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "How everything in the game looks and sounds.", SpaceRocksJson.Default.LookFile);

    [DataValue("The picture that holds all the parts.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("Where the star is in the picture.")]
    public required PicturePart StarPart { get; init; }

    [DataValue("Where the basket is in the picture.")]
    public required PicturePart BasketPart { get; init; }

    [DataValue("The width and height of a star.", Minimum = 0.1, Maximum = 100)]
    public required float StarSize { get; init; }

    [DataValue("The height of the basket. Its width is in rules.json, because it changes how the game plays.", Minimum = 0.1, Maximum = 100)]
    public required float BasketHeight { get; init; }

    [DataValue("The color behind everything.")]
    public required Color Background { get; init; }

    [DataValue("The color of the stars. The picture is gray.")]
    public required Color StarColor { get; init; }

    [DataValue("The color of the basket. The picture is gray.")]
    public required Color BasketColor { get; init; }

    [DataValue("The font of all texts.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The color of all texts.")]
    public required Color TextColor { get; init; }

    [DataValue("The height of the line with the score.", Minimum = 0.1, Maximum = 10)]
    public required float TextLineHeight { get; init; }

    [DataValue("The top of the line with the score. 5 is the top of the picture.", Minimum = -100, Maximum = 100)]
    public required float TextTop { get; init; }

    [DataValue("The height of each line of the message after the game.", Minimum = 0.1, Maximum = 10)]
    public required float MessageLineHeight { get; init; }

    [DataValue("The sound of a star that is caught.", FileExtension = ".wav")]
    public required string CatchSound { get; init; }

    [DataValue("The sound of a star that is missed.", FileExtension = ".wav")]
    public required string MissSound { get; init; }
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

/// <summary>The contents of the player's <c>best-score.json</c>. The game writes it into the player's own folder.</summary>
internal sealed record BestScoreFile
{
    public const string FileName = "best-score.json";

    public static DataFormat<BestScoreFile> Format { get; } = new(
        "best-score", version: 1, "The best score of a player.", SpaceRocksJson.Default.BestScoreFile);

    [DataValue("The points.", Minimum = 0)]
    public required int Points { get; init; }
}

/// <summary>The code that .NET generates for reading and writing these files. Add a line for each new kind of file.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(RulesFile))]
[JsonSerializable(typeof(LookFile))]
[JsonSerializable(typeof(BestScoreFile))]
internal sealed partial class SpaceRocksJson : JsonSerializerContext;
