using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Cameras;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The file <c>camera.json</c>.</summary>
internal static class CameraFile
{
    public const string FileName = "camera.json";

    public static DataFormat<FollowCameraSettings> Format { get; } = new(
        "camera", version: 1, "How the camera looks at the marble and follows it.", MarbleRunJson.Default.FollowCameraSettings);
}
