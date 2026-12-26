using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Reads <c>camera.json</c>, which has everything that changes how the view follows the hero.</summary>
internal static class CameraFile
{
    public const string FileName = "camera.json";

    public static DataFormat<LevelCameraSettings> Format { get; } = new(
        "camera",
        version: 1,
        "How the view follows the hero. Distances are in tiles, and times in seconds. Seen from above, only the width of 'waitingArea' "
            + "changes anything, and not 'up' and 'down'.",
        DeepSettJson.Default.LevelCameraSettings);
}
