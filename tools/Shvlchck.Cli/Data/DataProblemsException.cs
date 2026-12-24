namespace Shvlchck.Cli.Data;

/// <summary>Stops a command because the game's data has problems. The message lists all of them.</summary>
internal sealed class DataProblemsException(DataFolderReport report) : Exception(Describe(report))
{
    private static string Describe(DataFolderReport report)
    {
        int fileCount = report.Problems.Select(problem => problem.FileName).Distinct().Count();
        string problems = report.Problems.Count == 1 ? "1 problem" : $"{report.Problems.Count} problems";
        string files = fileCount == 1 ? "1 file" : $"{fileCount} files";
        return string.Join(Environment.NewLine, [$"Found {problems} in {files}:", .. report.Problems]);
    }
}
