namespace Shvlchck.Cli.New;

/// <summary>Adds projects to Shvlchck.slnx, and leaves everything else in it as it is.</summary>
internal static class SolutionFile
{
    private const string FolderEnd = "  </Folder>";

    /// <param name="solution">The contents of the file.</param>
    /// <param name="folderName">The folder in the solution, such as "games".</param>
    /// <param name="projectPath">The path from the repository, with / between folders.</param>
    /// <returns>The new contents. The project is the last one of its folder.</returns>
    public static string AddProject(string solution, string folderName, string projectPath)
    {
        int folderStart = solution.IndexOf($"<Folder Name=\"/{folderName}/\">", StringComparison.Ordinal);
        int folderEnd = folderStart < 0 ? -1 : solution.IndexOf(FolderEnd, folderStart, StringComparison.Ordinal);

        if (folderEnd < 0)
        {
            throw new NewGameException($"Shvlchck.slnx has no folder '/{folderName}/'. Add it, then try again.");
        }

        string lineBreak = solution.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        return solution.Insert(folderEnd, $"    <Project Path=\"{projectPath}\" />{lineBreak}");
    }
}
