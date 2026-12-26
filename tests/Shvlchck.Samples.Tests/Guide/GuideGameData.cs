using Shvlchck.Core;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>The data that a reader of the guide has: that of a new game, with the files of one example added.</summary>
internal sealed class GuideGameData : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("shvlchck-guide-game-");

    /// <param name="exampleFolder">The folder with the files of the example.</param>
    public GuideGameData(string exampleFolder)
    {
        string repository = SavedSchema.FindRepository();
        CopyFiles(Path.Combine(repository, "games/Starter/src/data"));
        CopyFiles(Path.Combine(repository, "tests/Shvlchck.Samples.Tests/Guide", exampleFolder));
        Data = GameData.OpenFolder(folder.FullName);
    }

    public GameData Data { get; }

    public void Dispose()
    {
        Data.Dispose();
        folder.Delete(recursive: true);
    }

    private void CopyFiles(string source)
    {
        foreach (string file in Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories))
        {
            string target = Path.Combine(folder.FullName, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(file, target, overwrite: true);
        }
    }
}
