namespace Shvlchck.Core.Input;

/// <summary>Finds the files that a recording or a script drags onto the window. Both hold only the path, and not the contents.</summary>
internal static class DroppedPaths
{
    /// <summary>Finds the whole path of a file or folder, so that a missing one is noticed before the game starts.</summary>
    /// <param name="path">The path as it is written. It can begin at the folder of the recording or script.</param>
    /// <param name="folder">The whole path of that folder.</param>
    /// <returns>The whole path, or what is wrong with it.</returns>
    public static (string WholePath, string? Mistake) Find(string path, string folder)
    {
        string wholePath = Path.GetFullPath(path, folder);

        // A folder is allowed, because players can drag one too.
        return Path.Exists(wholePath)
            ? (wholePath, null)
            : (wholePath, $"There is no file '{wholePath}'. Correct its path, which can begin at the folder of this file.");
    }

    /// <summary>Gives the folder that a file is in.</summary>
    public static string FindFolder(string filePath)
    {
        return Path.GetDirectoryName(Path.GetFullPath(filePath))!;
    }
}
