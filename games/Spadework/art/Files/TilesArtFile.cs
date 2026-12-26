using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>tiles.json</c>: the shapes in the ground.</summary>
/// <remarks>All sizes are pixels of the finished picture.</remarks>
internal sealed record TilesArtFile
{
    public const string FileName = "tiles.json";

    /// <summary>The widths and heights of cells must fit into this many pixels, so that the pattern repeats without a seam.</summary>
    public const int PatternSize = 128;

    public static DataFormat<TilesArtFile> Format { get; } = new(
        "tiles", version: 1, "The shapes in the tiles, in pixels. The colors are in colors.json.", ArtJson.Default.TilesArtFile);

    [DataValue("Another number gives other stones and other grass.")]
    public required int Seed { get; init; }

    [DataValue("The hard ground with grass on it.")]
    public required GroundArt Ground { get; init; }

    [DataValue("The loose earth that a shovel can dig.")]
    public required LooseEarthArt LooseEarth { get; init; }

    [DataValue("The ledges made of planks.")]
    public required LedgeArt Ledge { get; init; }
}

/// <summary>The hard ground.</summary>
internal sealed record GroundArt
{
    [DataValue("The usual width of a stone: 4, 8, 16, 32 or 64.", Minimum = 4, Maximum = 64)]
    public required int StoneWidth { get; init; }

    [DataValue("The usual height of a stone: 4, 8, 16, 32 or 64.", Minimum = 4, Maximum = 64)]
    public required int StoneHeight { get; init; }

    [DataValue("How many of the stones stand out, from 0 for none to 1 for all.", Minimum = 0, Maximum = 1)]
    public required float VisibleStones { get; init; }

    [DataValue("How deep the grass reaches into the ground where it is shortest.", Minimum = 1, Maximum = 10)]
    public required int GrassDepth { get; init; }

    [DataValue("How much deeper it hangs down in some places.", Minimum = 0, Maximum = 6)]
    public required int GrassFringe { get; init; }

    [DataValue("How far the highest blades stick out of the ground.", Minimum = 0, Maximum = 8)]
    public required int BladeHeight { get; init; }

    [DataValue("How many columns of pixels have a blade that sticks out, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Blades { get; init; }

    [DataValue("How deep the shadow below the grass is.", Minimum = 0, Maximum = 6)]
    public required int ShadowDepth { get; init; }

    [DataValue("How thick the light or dark strip along a wall is where it is thickest.", Minimum = 1, Maximum = 7)]
    public required int EdgeThickness { get; init; }
}

/// <summary>The loose earth.</summary>
internal sealed record LooseEarthArt
{
    [DataValue("The usual width of a clod: 4, 8, 16, 32 or 64.", Minimum = 4, Maximum = 64)]
    public required int ClodWidth { get; init; }

    [DataValue("The usual height of a clod: 4, 8, 16, 32 or 64.", Minimum = 4, Maximum = 64)]
    public required int ClodHeight { get; init; }

    [DataValue("How many of the clods stand out, from 0 for none to 1 for all.", Minimum = 0, Maximum = 1)]
    public required float VisibleClods { get; init; }

    [DataValue("How many of the clods that stand out are small stones, from 0 for none to 1 for all.", Minimum = 0, Maximum = 1)]
    public required float Pebbles { get; init; }

    [DataValue("How far the crumbs at the edges reach inside.", Minimum = 1, Maximum = 7)]
    public required int CrumbDepth { get; init; }
}

/// <summary>The ledges.</summary>
internal sealed record LedgeArt
{
    [DataValue("How thick a plank looks. It holds only at its top.", Minimum = 4, Maximum = 16)]
    public required int Thickness { get; init; }

    [DataValue("The length of a plank: 16, 32, 64 or 128.", Minimum = 16, Maximum = 128)]
    public required int PlankLength { get; init; }

    [DataValue("How wide the iron at both ends is.", Minimum = 0, Maximum = 7)]
    public required int IronWidth { get; init; }
}
