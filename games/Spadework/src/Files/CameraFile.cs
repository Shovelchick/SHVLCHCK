using Shvlchck.Core;
using Shvlchck.Games.Spadework.Scrolling;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>Reads <c>camera.json</c>, which has everything that changes how the view follows the character.</summary>
internal static class CameraFile
{
    public const string FileName = "camera.json";

    public static DataFormat<ScrollingCameraSettings> Format { get; } = new(
        "camera",
        version: 1,
        "How the view follows the character through a level. Distances are in tiles, and times in seconds.",
        SpadeworkJson.Default.ScrollingCameraSettings);

    public static ScrollingCameraSettings Read(GameData data)
    {
        return data.Read(FileName, Format);
    }
}
