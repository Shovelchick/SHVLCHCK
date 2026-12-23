namespace Shvlchck.Cli.Export;

/// <summary>Prepares the folders that the export command fills.</summary>
internal static class OutputFolder
{
    /// <summary>Deletes everything in the folder, so that files from an earlier run are never mixed in.</summary>
    public static void Recreate(string folder)
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }

        Directory.CreateDirectory(folder);
    }
}
