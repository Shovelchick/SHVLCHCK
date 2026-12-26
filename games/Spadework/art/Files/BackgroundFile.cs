using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>background.json</c>: the pictures behind a level.</summary>
/// <remarks>All sizes are pixels of the finished picture, and heights are counted from its bottom.</remarks>
internal sealed record BackgroundFile
{
    public const string FileName = "background.json";

    public static DataFormat<BackgroundFile> Format { get; } = new(
        "background",
        version: 1,
        "The pictures behind a level, in pixels. Each one is repeated to the side. How fast they scroll is in look.json of the game.",
        ArtJson.Default.BackgroundFile);

    [DataValue(
        "The pictures by name. A picture 'far' becomes art/far.png in the data of the game.")]
    public required IReadOnlyDictionary<string, BackgroundArt> Pictures { get; init; }
}

/// <summary>One picture behind the level.</summary>
internal sealed record BackgroundArt
{
    [DataValue(
        "The width. The picture is repeated after it, so a window that is wider shows the same hills twice.", Minimum = 64, Maximum = 4096)]
    public required int Width { get; init; }

    [DataValue("The height.", Minimum = 32, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("Another number gives other trees and clouds.")]
    public required int Seed { get; init; }

    [DataValue("The sky behind everything. Without it, the picture is see-through above the hills.")]
    public SkyArt? Sky { get; init; }

    [DataValue("The clouds.")]
    public required IReadOnlyList<CloudArt> Clouds { get; init; }

    [DataValue("The rows of hills, from the farthest to the nearest.")]
    public required IReadOnlyList<RidgeArt> Ridges { get; init; }
}

/// <summary>A sky that changes its color from the horizon to the top.</summary>
internal sealed record SkyArt
{
    [DataValue("The name of the material in colors.json. 'light' is at the horizon, then come 'middle', 'dark' and at the top 'line'.")]
    public required string Material { get; init; }

    [DataValue("The height up to which the sky has the color of the horizon.", Minimum = 0, Maximum = 4096)]
    public required int Horizon { get; init; }

    [DataValue("The height from which on it has the color of the top. The color of all the air above the picture is the same.", Minimum = 1, Maximum = 4096)]
    public required int Top { get; init; }
}

/// <summary>A cloud with a flat lower side.</summary>
internal sealed record CloudArt
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("Where its middle is, from the left.")]
    public required int X { get; init; }

    [DataValue("Where its lower side is.")]
    public required int Y { get; init; }

    [DataValue("The width.", Minimum = 8, Maximum = 1000)]
    public required int Width { get; init; }

    [DataValue("The height.", Minimum = 4, Maximum = 500)]
    public required int Height { get; init; }
}

/// <summary>A row of hills.</summary>
internal sealed record RidgeArt
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("The usual height.", Minimum = 0, Maximum = 4096)]
    public required int Height { get; init; }

    [DataValue("The waves that make hills of it. They are added up.")]
    public required IReadOnlyList<WaveArt> Waves { get; init; }

    [DataValue("How thick the light at the upper edge is.", Minimum = 0, Maximum = 100)]
    public required int Rim { get; init; }

    [DataValue("How far below its upper edge a hill has become dark.", Minimum = 1, Maximum = 4096)]
    public required int DarkBelow { get; init; }

    [DataValue("The trees on the hills. Left out, there are none.")]
    public TreesArt? Trees { get; init; }
}

/// <summary>Hills and valleys of the same size.</summary>
internal sealed record WaveArt
{
    [DataValue("How many hills there are in the picture. A whole number, so that the edges fit.", Minimum = 1, Maximum = 100)]
    public required int Times { get; init; }

    [DataValue("How far they go up and down.", Minimum = 0, Maximum = 1000)]
    public required float Height { get; init; }

    [DataValue("How far they are moved to the right, where 1 is a whole hill with its valley.", Minimum = 0, Maximum = 1)]
    public required float Shift { get; init; }
}

/// <summary>The trees on a row of hills.</summary>
internal sealed record TreesArt
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("What the trees look like.")]
    public required TreeKind Kind { get; init; }

    [DataValue("How far apart they usually are.", Minimum = 2, Maximum = 1000)]
    public required int Distance { get; init; }

    [DataValue("How many of the places have a tree, from 0 to 1.", Minimum = 0, Maximum = 1)]
    public required float Share { get; init; }

    [DataValue("The height of the smallest tree.", Minimum = 4, Maximum = 500)]
    public required int LeastHeight { get; init; }

    [DataValue("The height of the largest tree.", Minimum = 4, Maximum = 500)]
    public required int MostHeight { get; init; }
}

/// <summary>What the trees of a row look like.</summary>
[JsonConverter(typeof(DataEnumConverter<TreeKind>))]
internal enum TreeKind
{
    /// <summary>Trees with a round crown.</summary>
    Round,

    /// <summary>Trees with a pointed top, such as firs.</summary>
    Pointed,
}
