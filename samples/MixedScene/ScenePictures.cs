using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>Draws the scene without a window, once for each view.</summary>
internal static class ScenePictures
{
    /// <summary>Turns the cube so far that the arrow clearly comes out of the middle of a side.</summary>
    private const string Script = "wait 40 steps";

    /// <summary>Saves a PNG file for each view, and creates the folder if it does not exist.</summary>
    public static void Save(string folder)
    {
        Directory.CreateDirectory(folder);

        foreach (CameraView view in Enum.GetValues<CameraView>())
        {
            string path = Path.Combine(folder, GetFileName(view));
            Draw(view, Script).SavePng(path);
            Console.WriteLine($"Saved {Path.GetFullPath(path)}");
        }
    }

    /// <summary>Draws the scene after a player did what the script says.</summary>
    public static Image Draw(CameraView startingView, string script = Script)
    {
        using HeadlessGame<MixedSceneGame> game = HeadlessGame.Start(
            start => new MixedSceneGame(start.Data, startingView), canTakeScreenshots: true);
        game.Play(script);
        return game.TakeScreenshot();
    }

    public static string GetFileName(CameraView view)
    {
        return $"MixedScene-{view}.png";
    }
}
