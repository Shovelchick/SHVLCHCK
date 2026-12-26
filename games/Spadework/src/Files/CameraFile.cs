using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>Reads <c>camera.json</c>, which has everything that changes how the view follows the character.</summary>
internal static class CameraFile
{
    public const string FileName = "camera.json";

    public static DataFormat<LevelCameraSettings> Format { get; } = new(
        "camera",
        version: 1,
        "How the view follows the character through a level. Distances are in tiles, and times in seconds.",
        SpadeworkJson.Default.LevelCameraSettings);

    public static LevelCameraSettings Read(GameData data)
    {
        return data.Read(FileName, Format);
    }
}
