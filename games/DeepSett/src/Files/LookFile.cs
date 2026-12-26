using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>look.json</c>: how everything looks. Everything but the hero is made of plain colored shapes for now.</summary>
internal sealed record LookFile
{
    public const string FileName = "look.json";

    public static DataFormat<LookFile> Format { get; } = new(
        "look", version: 1, "How everything in the game looks. Sizes and distances are in tiles.", DeepSettJson.Default.LookFile);

    [DataValue("How much of an area should be visible. A window of another shape shows more.")]
    public required ViewLook View { get; init; }

    [DataValue("The color outside the area.")]
    public required Color Outside { get; init; }

    [DataValue("The ground of every tile whose mark is not in 'grounds'.")]
    public required GroundLook PlainGround { get; init; }

    [DataValue("Other kinds of flat ground, such as water, by the mark of their tiles.")]
    public required IReadOnlyDictionary<string, GroundLook> Grounds { get; init; }

    [DataValue("The walls. They are the solid tiles without a mark.")]
    public required WallLook Wall { get; init; }

    [DataValue("Things that stand on a tile, such as a tree, by the mark of the tile.")]
    public required IReadOnlyDictionary<string, ShapesLook> Things { get; init; }

    [DataValue("The shadow on the ground below the hero. Her pictures come from the art program.")]
    public required ShapesLook HeroShadow { get; init; }

    [DataValue("The boxes that a development key shows.")]
    public required BoxesLook Boxes { get; init; }

    [DataValue("The screen that shows every movement of the hero, for whoever makes the game.")]
    public required AnimationScreenLook AnimationScreen { get; init; }

    [DataValue("The words that show while playing.")]
    public required TextsLook Texts { get; init; }
}

/// <summary>How much of an area should be visible.</summary>
internal sealed record ViewLook
{
    [DataValue("The number of tiles from the left to the right.", Minimum = 1, Maximum = 1000)]
    public required float TilesWide { get; init; }

    [DataValue("The number of tiles from the bottom to the top.", Minimum = 1, Maximum = 1000)]
    public required float TilesHigh { get; init; }
}

/// <summary>A kind of flat ground.</summary>
internal sealed record GroundLook
{
    [DataValue("The color of every second tile, like the dark fields of a chessboard.")]
    public required Color Color { get; init; }

    [DataValue("The color of the tiles between them.")]
    public required Color OtherColor { get; init; }

    [DataValue("The bank at the upper side of ground that is lower than the ground behind it, such as water. Leave it out for none.")]
    public BankLook? Bank { get; init; }
}

/// <summary>The side of higher ground that shows at the edge of lower ground.</summary>
internal sealed record BankLook
{
    [DataValue("How high it is on the picture.", Minimum = 0.03125, Maximum = 1)]
    public required float TilesHigh { get; init; }

    [DataValue("Its color.")]
    public required Color Color { get; init; }
}

/// <summary>How walls look.</summary>
internal sealed record WallLook
{
    [DataValue("How high they are. They cover what is behind them by as much.", Minimum = 0.03125, Maximum = 10)]
    public required float TilesHigh { get; init; }

    [DataValue("The color of the upper side.")]
    public required Color Top { get; init; }

    [DataValue("The color of the side that faces the viewer.")]
    public required Color Front { get; init; }
}

/// <summary>A picture that is made of plain shapes.</summary>
internal sealed record ShapesLook
{
    [DataValue("The shapes, from the farthest to the nearest. Each one replaces what is behind it, even if it can be seen through.")]
    public required IReadOnlyList<ShapeLook> Shapes { get; init; }
}

/// <summary>One plain shape of a picture.</summary>
internal sealed record ShapeLook
{
    [DataValue("What it is.")]
    public required ShapeKind Kind { get; init; }

    [DataValue("How far its middle is to the right of the feet. To the left it is below 0.", Minimum = -10, Maximum = 10)]
    public required float Right { get; init; }

    [DataValue("How far its lower side is above the feet, or the lower side of the tile. Below them it is below 0.", Minimum = -10, Maximum = 10)]
    public required float Up { get; init; }

    [DataValue("How wide it is.", Minimum = 0.03125, Maximum = 10)]
    public required float Width { get; init; }

    [DataValue("How high it is on the picture.", Minimum = 0.03125, Maximum = 10)]
    public required float Height { get; init; }

    [DataValue("Its color.")]
    public required Color Color { get; init; }
}

/// <summary>The kinds of plain shapes.</summary>
[JsonConverter(typeof(DataEnumConverter<ShapeKind>))]
internal enum ShapeKind
{
    Box,
    Oval,
}

/// <summary>The screen that shows each movement of the hero on its own.</summary>
internal sealed record AnimationScreenLook
{
    [DataValue("The color of the ground.")]
    public required Color Ground { get; init; }

    [DataValue("The color of the marks on the ground. They move back below her as she goes, so a foot that slides can be seen.")]
    public required Color Mark { get; init; }

    [DataValue("How large a mark is. They are one tile apart, and as much larger as the large picture.", Minimum = 0.03125, Maximum = 1)]
    public required float MarkSize { get; init; }

    [DataValue("How many marks there are to each side of the large picture.", Minimum = 0, Maximum = 20)]
    public required int MarksAround { get; init; }

    [DataValue("How many times larger than in the game the large picture is.", Minimum = 1, Maximum = 10)]
    public required int Scale { get; init; }

    [DataValue("Where she stands in the large picture.")]
    public required PlaceLook Large { get; init; }

    [DataValue("Where she stands in the four pictures that are as large as in the game: down, right, up and left.")]
    public required IReadOnlyList<PlaceLook> SmallPictures { get; init; }

    [DataValue("How many times slower than usual each speed is, in the order in which they come.")]
    public required IReadOnlyList<int> Slownesses { get; init; }

    [DataValue("How long the end of a movement shows before it begins again, in seconds.", Minimum = 0, Maximum = 10)]
    public required float SecondsAfterEnd { get; init; }

    [DataValue("The line that says what shows. {name}, {frame}, {last}, {slowness} and {moments} become what they are now.")]
    public required string Title { get; init; }

    [DataValue("The help below it.")]
    public required string Help { get; init; }
}

/// <summary>A place on the screen, in tiles from its middle.</summary>
internal sealed record PlaceLook
{
    [DataValue("How far it is to the right. To the left it is below 0.", Minimum = -20, Maximum = 20)]
    public required float Right { get; init; }

    [DataValue("How far it is up. Below the middle it is below 0.", Minimum = -20, Maximum = 20)]
    public required float Up { get; init; }
}

/// <summary>The boxes that decide where she can walk.</summary>
internal sealed record BoxesLook
{
    [DataValue("The color over the box around her feet.")]
    public required Color Hero { get; init; }

    [DataValue("The color over every solid tile.")]
    public required Color Solid { get; init; }
}

/// <summary>The words that show while playing.</summary>
internal sealed record TextsLook
{
    [DataValue("The font.", FileExtension = ".json")]
    public required string Font { get; init; }

    [DataValue("The height of a line of text.", Minimum = 0.1, Maximum = 5)]
    public required float LineHeight { get; init; }

    [DataValue("The distance between a text and the edges of its panel, and between the panel and the edge of the picture.", Minimum = 0, Maximum = 5)]
    public required float Margin { get; init; }

    [DataValue("The color of the panel behind a text.")]
    public required Color Panel { get; init; }

    [DataValue("The color of the help and of short notices.")]
    public required Color Color { get; init; }

    [DataValue("The color of a mistake in a data file.")]
    public required Color MistakeColor { get; init; }

    [DataValue("The help. Players see it too.")]
    public required string Help { get; init; }

    [DataValue("More help, about the keys for whoever makes the game. An exported game does not show it.")]
    public required string DevelopmentHelp { get; init; }

    [DataValue("The notice after the data files were read again.")]
    public required string DataWasReadAgain { get; init; }

    [DataValue("How long this notice shows, in seconds.", Minimum = 0.1, Maximum = 60)]
    public required float NoticeSeconds { get; init; }
}
