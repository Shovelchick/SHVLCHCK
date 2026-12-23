using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Files;

/// <summary>The contents of <c>field.json</c>: the sizes that every level shares. A size of 1 has no unit of its own.</summary>
internal sealed record FieldFile
{
    public const string FileName = "field.json";

    public static DataFormat<FieldFile> Format { get; } = new(
        "field", version: 1, "The size of the field in Breakout, and where its bricks are.", BreakoutJson.Default.FieldFile);

    [DataValue("The width between the side walls. All other sizes and speeds are measured in the same unit.", Minimum = 4, Maximum = 100)]
    public required float Width { get; init; }

    [DataValue("The height from the bottom of the picture to the top wall.", Minimum = 4, Maximum = 100)]
    public required float Height { get; init; }

    [DataValue("The thickness of the walls.", Minimum = 0, Maximum = 10)]
    public required float WallThickness { get; init; }

    [DataValue("The height of the area for the score, above the top wall.", Minimum = 0, Maximum = 20)]
    public required float StatusHeight { get; init; }

    [DataValue("The least space to show beside the side walls.", Minimum = 0, Maximum = 20)]
    public required float SideMargin { get; init; }

    [DataValue("How many bricks fit next to each other. Each row in a level needs this many characters.", Minimum = 1, Maximum = 50)]
    public required int BrickColumns { get; init; }

    [DataValue("The height of a brick. Its width follows from the width of the field and the number of columns.", Minimum = 0.1, Maximum = 10)]
    public required float BrickHeight { get; init; }

    [DataValue("The space between the top wall and the first row of bricks.", Minimum = 0, Maximum = 50)]
    public required float SpaceAboveBricks { get; init; }

    [DataValue("The least space between the lowest row of bricks and the paddle. It decides how many rows fit.", Minimum = 0, Maximum = 50)]
    public required float SpaceBelowBricks { get; init; }
}
