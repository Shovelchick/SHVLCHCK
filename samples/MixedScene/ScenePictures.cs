using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>Draws the scene without a window, once for each view.</summary>
internal static class ScenePictures
{
    /// <summary>Turns the cube so far that the arrow clearly comes out of the middle of a side.</summary>
    private const int Steps = 40;

    /// <summary>Saves a PNG file for each view, and creates the folder if it does not exist.</summary>
    public static void Save(GameData data, string folder)
    {
        Directory.CreateDirectory(folder);

        foreach (CameraView view in Enum.GetValues<CameraView>())
        {
            string path = Path.Combine(folder, GetFileName(view));
            Draw(data, new MixedSceneGame(data, view)).SavePng(path);
            Console.WriteLine($"Saved {Path.GetFullPath(path)}");
        }
    }

    public static Image Draw(GameData data, MixedSceneGame game)
    {
        return GameRunner.TakeScreenshot(game, GameSettings.From(data), Steps);
    }

    public static string GetFileName(CameraView view)
    {
        return $"MixedScene-{view}.png";
    }
}
