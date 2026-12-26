using Shvlchck.Core;
using Shvlchck.Core.Data;

namespace Shvlchck.Cli.Data;

/// <summary>Checks a game's data and puts it into one pack file.</summary>
internal static class GamePacker
{
    /// <summary>Makes the pack in artifacts/pack of the work folder, named after the game's id.</summary>
    /// <param name="workFolder">The engine's repository, or the folder of a game that is not in it.</param>
    /// <param name="dataFolder">The game's data.</param>
    /// <returns>The full path of the pack.</returns>
    /// <exception cref="DataProblemsException">
    /// Thrown when the data has a problem. No pack is made then.
    /// </exception>
    public static string Pack(string workFolder, string dataFolder)
    {
        DataFolderReport report = DataFolderChecker.Check(dataFolder);

        if (report.Problems.Count > 0)
        {
            throw new DataProblemsException(report);
        }

        using FolderSource source = new(dataFolder);
        using GameData data = GameData.OpenFolder(dataFolder);
        string packPath = Path.Combine(workFolder, "artifacts", "pack", data.ReadGameFile().Id + ".pack");
        Directory.CreateDirectory(Path.GetDirectoryName(packPath)!);

        using FileStream pack = File.Create(packPath);
        PackWriter.Write(pack, source);
        return packPath;
    }
}
