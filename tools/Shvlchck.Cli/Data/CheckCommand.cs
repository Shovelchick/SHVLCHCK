using Shvlchck.Cli.Export;
using Shvlchck.Core;

namespace Shvlchck.Cli.Data;

/// <summary>Reads all of a game's data without starting the game, and lists every problem.</summary>
internal sealed class CheckCommand(TextWriter output, TextWriter errors)
{
    /// <param name="programPath">The program's project file, or the folder it is in.</param>
    public int Run(string programPath)
    {
        try
        {
            string dataFolder = GameDataFolder.Find(programPath);
            DataFolderReport report = DataFolderChecker.Check(dataFolder);

            if (report.Problems.Count > 0)
            {
                throw new DataProblemsException(report);
            }

            output.WriteLine($"No problems found in {dataFolder}. Files checked: {report.FileCount}");
            return ExitCode.Success;
        }
        catch (Exception exception) when (exception
            is DataProblemsException or ExportException or ShvlchckException or IOException or UnauthorizedAccessException)
        {
            errors.WriteLine($"Check failed. {exception.Message}");
            return ExitCode.Failed;
        }
    }
}
