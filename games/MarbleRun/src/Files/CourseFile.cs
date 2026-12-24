using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of a file in <c>courses/</c>.</summary>
/// <remarks>A course can leave out the lists of pieces that it does not have.</remarks>
internal sealed record CourseFile
{
    public static DataFormat<CourseFile> Format { get; } = new(
        "course", version: 2, "One course: its ground, its walls, its start, its finish and its pieces.", MarbleRunJson.Default.CourseFile);

    [DataValue("The name of the course, as the screen shows it.")]
    public required string Name { get; init; }

    [DataValue(
        "How many seconds the player has to reach the finish. The clock starts with the first push.",
        Minimum = 1,
        Maximum = 3600)]
    public required float Seconds { get; init; }

    [DataValue("The width and the depth of a tile. The marble's size is in feel.json.", Minimum = 0.5, Maximum = 20)]
    public required float TileSize { get; init; }

    [DataValue("How much higher the ground is when its number in 'ground' is 1 higher.", Minimum = 0.1, Maximum = 10)]
    public required float HeightStep { get; init; }

    [DataValue("How far the sides of the ground go down below its lowest place.", Minimum = 0.1, Maximum = 100)]
    public required float GroundDepth { get; init; }

    [DataValue(
        "The tiles as seen from above, as one text for each row, from the far end to the near end. Spaces separate the tiles, and "
            + "every row needs the same number of them. A number is flat ground of that height, and a dot is a gap. A slope is "
            + "its lower height, an arrow that points uphill, and its upper height: 0^1 goes up toward the far end, 0v1 toward "
            + "the near end, 0<1 to the left and 0>1 to the right.",
        Pattern = @"^ *(\.|-?[0-9]{1,2}([<>^v]-?[0-9]{1,2})?)( +(\.|-?[0-9]{1,2}([<>^v]-?[0-9]{1,2})?))* *$",
        PatternMeaning = "tiles with spaces between them, where a tile is a height such as 2, a slope such as 0^1, or a dot for a gap")]
    public required IReadOnlyList<string> Ground { get; init; }

    [DataValue(
        "Ground with this number in 'ground', or a smaller one, is a pit: a marble that touches it has fallen off. Leave it out "
            + "for a course without a pit.",
        Minimum = -99,
        Maximum = 99)]
    public int? PitHeight { get; init; }

    [DataValue("The tile on which the marble starts. It must be flat.")]
    public required GridPlace Start { get; init; }

    [DataValue("The tiles that the marble must reach to finish the course.")]
    public required ZoneEntry Finish { get; init; }

    [DataValue(
        "Places on the way, in the order in which the player comes to them. A marble that falls off returns to the last one "
            + "that it reached.")]
    public IReadOnlyList<ZoneEntry>? Checkpoints { get; init; }

    [DataValue("How thick all walls are. It must be less than the size of a tile.", Minimum = 0.1, Maximum = 10)]
    public required float WallThickness { get; init; }

    [DataValue("The walls. They stand on the lines between the tiles.")]
    public required IReadOnlyList<WallLine> Walls { get; init; }

    [DataValue("Round posts that push every marble away that hits them.")]
    public IReadOnlyList<BumperEntry>? Bumpers { get; init; }

    [DataValue("Flat pieces of ground that move from point to point and carry what lies on them.")]
    public IReadOnlyList<PlatformEntry>? Platforms { get; init; }

    [DataValue("Marbles that nobody steers. The player's marble can push them around.")]
    public IReadOnlyList<LooseMarbleEntry>? LooseMarbles { get; init; }

    [DataValue("Pictures that stand on the course, such as trees. Marbles roll through them.")]
    public IReadOnlyList<SceneryEntry>? Scenery { get; init; }
}

/// <summary>A tile, or a corner of the tiles.</summary>
internal sealed record GridPlace
{
    [DataValue("Counted from the left, beginning with 0.", Minimum = 0, Maximum = 1000)]
    public required int Column { get; init; }

    [DataValue("Counted from the far end, beginning with 0.", Minimum = 0, Maximum = 1000)]
    public required int Row { get; init; }
}

/// <summary>A straight wall. It follows the ground up and down.</summary>
internal sealed record WallLine
{
    [DataValue("The corner where the wall begins. The far left corner of a tile has the same numbers as the tile.")]
    public required GridPlace From { get; init; }

    [DataValue("The corner where the wall ends. It must be in the same column or in the same row as the other one.")]
    public required GridPlace To { get; init; }

    [DataValue("How far the wall rises above the higher ground beside it.", Minimum = 0.1, Maximum = 100)]
    public required float Height { get; init; }
}
