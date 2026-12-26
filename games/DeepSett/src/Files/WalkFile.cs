using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reads <c>walk.json</c>, which has everything that changes how the hero walks.</summary>
internal static class WalkFile
{
    public const string FileName = "walk.json";

    public static DataFormat<WalkFeel> Format { get; } = new(
        "walk", version: 1, "How the hero walks. Distances are in tiles, and times in seconds.", DeepSettJson.Default.WalkFeel);
}
