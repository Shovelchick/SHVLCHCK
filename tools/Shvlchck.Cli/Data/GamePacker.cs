using Shvlchck.Core;
using Shvlchck.Core.Data;

namespace Shvlchck.Cli.Data;

/// <summary>Checks a game's data and puts it into one pack file.</summary>
internal static class GamePacker
{
    /// <summary>Makes the pack in artifacts/pack, named after the game's id.</summary>
    /// <returns>The full path of the pack.</returns>
    /// <exception cref="DataProblemsException">
    /// Thrown when the data has a problem. No pack is made then.
    /// </exception>
    public static string Pack(string repositoryFolder, string dataFolder)
    {
        DataFolderReport report = DataFolderChecker.Check(dataFolder);

        if (report.Problems.Count > 0)
        {
            throw new DataProblemsException(report);
        }

        using FolderSource source = new(dataFolder);
        using GameData data = GameData.OpenFolder(dataFolder);
        string packPath = Path.Combine(repositoryFolder, "artifacts", "pack", data.ReadGameFile().Id + ".pack");
        Directory.CreateDirectory(Path.GetDirectoryName(packPath)!);

        using FileStream pack = File.Create(packPath);
        PackWriter.Write(pack, source);
        return packPath;
    }
}
