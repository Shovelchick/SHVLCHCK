using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>The contents of <c>grounds.json</c>: what the ground, the water and the walls of each place look like.</summary>
internal sealed record GroundsFile
{
    public const string FileName = "grounds.json";

    /// <summary>After how many pixels every pattern begins again, to the side and upward.</summary>
    public const int PatternSize = 128;

    /// <summary>
    /// The same for the usual ground of a place. It shows more often than anything else, so it is larger, and the eye does not find where it
    /// begins again.
    /// </summary>
    public const int GroundSize = 2 * PatternSize;

    public static DataFormat<GroundsFile> Format { get; } = new(
        "grounds", version: 1, "The ground, the water and the walls of each place. All sizes are in pixels.", ArtJson.Default.GroundsFile);

    [DataValue("Another number gives other stones, spots and edges.", Minimum = 0, Maximum = 100000)]
    public required int Seed { get; init; }

    [DataValue("The patterns, by a name that the places use.")]
    public required IReadOnlyDictionary<string, GroundArt> Patterns { get; init; }

    [DataValue("The places. The name is what an area writes as its 'place'.")]
    public required IReadOnlyDictionary<string, PlaceArt> Places { get; init; }
}

/// <summary>What one place, such as the forest, is made of.</summary>
internal sealed record PlaceArt
{
    [DataValue("The pattern of the usual ground.")]
    public required string Ground { get; init; }

    [DataValue(
        "The patterns that lie on the usual ground, by the mark of their tiles, such as 'path'. Every place needs the same marks. "
            + "Where two of them meet, each keeps its own edge.")]
    public required IReadOnlyDictionary<string, string> Marks { get; init; }

    [DataValue("The walls.")]
    public required WallArt Wall { get; init; }
}

/// <summary>A kind of flat ground.</summary>
internal sealed record GroundArt
{
    [DataValue("The material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How much of it is a little darker, in soft spots.", Minimum = 0, Maximum = 1)]
    public required float DarkSpots { get; init; }

    [DataValue("How much of it is a little lighter, in soft spots.", Minimum = 0, Maximum = 1)]
    public required float LightSpots { get; init; }

    [DataValue("How large these spots are. Use 8, 16 or 32.", Minimum = 8, Maximum = 32)]
    public required int SpotSize { get; init; }

    [DataValue("Stones or clods in it. Left out, there are none.")]
    public CellsArt? Cells { get; init; }

    [DataValue("Small pictures that are spread over it, such as tufts of grass. Leave some calm ground between them.")]
    public required IReadOnlyList<StampArt> Stamps { get; init; }

    [DataValue("The edge toward the usual ground. Only patterns in 'marks' need it.")]
    public GroundEdgeArt? Edge { get; init; }

    [DataValue("The lights that move on water. Left out, nothing moves.")]
    public ShimmerArt? Shimmer { get; init; }
}

/// <summary>Uneven cells that fill an area, such as stones.</summary>
internal sealed record CellsArt
{
    [DataValue("The material of the cells in colors.json.")]
    public required string Material { get; init; }

    [DataValue("The usual width of a cell. Use 4, 8, 16 or 32.", Minimum = 4, Maximum = 64)]
    public required int Width { get; init; }

    [DataValue("The usual height of a cell. Use 4, 8, 16 or 32.", Minimum = 4, Maximum = 64)]
    public required int Height { get; init; }

    [DataValue("How many of the cells can be seen.", Minimum = 0, Maximum = 1)]
    public required float Visible { get; init; }

    [DataValue("How wide the gaps between them are.", Minimum = 0, Maximum = 8)]
    public required float Gap { get; init; }

    [DataValue("How dark the gaps are.")]
    public required Tone GapTone { get; init; }

    [DataValue("How round they look. At 0 they are flat.", Minimum = 0, Maximum = 1)]
    public required float Roundness { get; init; }
}

/// <summary>A small picture that is drawn with letters.</summary>
internal sealed record StampArt
{
    [DataValue("The material of the letters l, d, m and L: line, dark, middle and light.")]
    public required string Material { get; init; }

    [DataValue("The material of the digits 1, 2, 3 and 4: line, dark, middle and light. Left out, there are no digits.")]
    public string? OtherMaterial { get; init; }

    [DataValue("How many there are in an area of 4 by 4 tiles.", Minimum = 1, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("The rows from the top. A dot is nothing.")]
    public required IReadOnlyList<string> Rows { get; init; }
}

/// <summary>Where a ground ends and the usual ground begins.</summary>
internal sealed record GroundEdgeArt
{
    [DataValue("How far the edge is inside the tile.", Minimum = 0, Maximum = 8)]
    public required float Inset { get; init; }

    [DataValue("How far it goes in and out.", Minimum = 0, Maximum = 6)]
    public required float Unevenness { get; init; }

    [DataValue("How round the corners are.", Minimum = 0, Maximum = 15)]
    public required float Roundness { get; init; }

    [DataValue("How wide the light and the dark rim are.", Minimum = 0, Maximum = 8)]
    public required float Rim { get; init; }

    [DataValue("Whether it lies higher than the usual ground, such as loose earth, or lower, such as a path.")]
    public required bool IsRaised { get; init; }

    [DataValue("The steep side that shows where the ground behind it is higher, such as at water. Left out, there is none.")]
    public BankArt? Bank { get; init; }
}

/// <summary>The steep side of higher ground.</summary>
internal sealed record BankArt
{
    [DataValue("The material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How high it is.", Minimum = 1, Maximum = 12)]
    public required float Height { get; init; }
}

/// <summary>Short lights on water that grow and shrink.</summary>
internal sealed record ShimmerArt
{
    [DataValue("How many pictures there are until it begins again.", Minimum = 2, Maximum = 12)]
    public required int Pictures { get; init; }

    [DataValue("How many lights there are in an area of 4 by 4 tiles.", Minimum = 0, Maximum = 200)]
    public required int Count { get; init; }

    [DataValue("How long the longest one gets.", Minimum = 1, Maximum = 24)]
    public required int Length { get; init; }
}

/// <summary>A wall that is one tile high: its upper side, and the front that faces the viewer.</summary>
internal sealed record WallArt
{
    [DataValue("The pattern of the upper side.")]
    public required string Top { get; init; }

    [DataValue("The pattern of the front.")]
    public required string Front { get; init; }

    [DataValue("What hangs from the upper side over the front, such as grass. Left out, there is nothing.")]
    public FringeArt? Fringe { get; init; }

    [DataValue("How far the outer corners are rounded.", Minimum = 0, Maximum = 15)]
    public required float Roundness { get; init; }

    [DataValue("How far the sides go in and out.", Minimum = 0, Maximum = 4)]
    public required float Unevenness { get; init; }
}

/// <summary>What hangs over the front of a wall.</summary>
internal sealed record FringeArt
{
    [DataValue("The material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How far it hangs down everywhere.", Minimum = 0, Maximum = 16)]
    public required int Depth { get; init; }

    [DataValue("How much farther single strands hang.", Minimum = 0, Maximum = 16)]
    public required int Strands { get; init; }
}
