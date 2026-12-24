namespace Shvlchck.Cli.Setup;

/// <summary>Finds the engine's repository folder.</summary>
internal static class RepositoryFolder
{
    private const string SolutionFileName = "Shvlchck.slnx";

    /// <summary>Looks in the starting folder and then in each folder above it.</summary>
    public static string FindFrom(string startingFolder)
    {
        for (DirectoryInfo? folder = new(startingFolder); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, SolutionFileName)))
            {
                return folder.FullName;
            }
        }

        throw new SetupException(
            $"Could not find {SolutionFileName} in '{startingFolder}' or any folder above it. "
                + "Run this command from a copy of the engine's repository.");
    }
}
