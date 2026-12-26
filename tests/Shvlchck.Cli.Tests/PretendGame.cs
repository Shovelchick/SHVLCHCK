using Shvlchck.Cli.Setup;
using Shvlchck.Core;

namespace Shvlchck.Cli.Tests;

/// <summary>A small repository in a temporary folder, with one program named Star whose data is good.</summary>
internal sealed class PretendGame
{
    public const string GoodGameFile = """
        {
          "$schema": "../../../schemas/game.schema.json",
          "formatVersion": 1,
          "id": "star",
          "title": "Star",
          "publisher": "Shovelchick",
          "version": "0.1.0",
          "window": { "width": 1280, "height": 720 },
          "stepsPerSecond": 60
        }
        """;

    private readonly TemporaryFolder folder;

    /// <param name="folder">Where to make it.</param>
    /// <param name="programFolder">The folder of the project, as a path from the repository.</param>
    /// <param name="engineFolder">Where the engine is, for a game with a folder of its own.</param>
    public PretendGame(TemporaryFolder folder, string programFolder = "programs/Star", string? engineFolder = null)
    {
        this.folder = folder;
        ProgramFolder = folder.PathTo(programFolder.Split('/'));
        Directory.CreateDirectory(folder.PathTo("schemas"));

        if (engineFolder is null)
        {
            File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        }
        else
        {
            File.WriteAllText(folder.PathTo(Workplace.EngineFolderFileName), engineFolder);
        }

        File.WriteAllText(folder.PathTo("schemas", "game.schema.json"), GameFile.Format.CreateSchema());
        string schemaPath = Path.GetRelativePath(Path.Combine(ProgramFolder, "data"), folder.PathTo("schemas", "game.schema.json"));
        WriteData("game.json", GoodGameFile.Replace("../../../schemas/game.schema.json", schemaPath.Replace('\\', '/')));
        File.WriteAllText(Path.Combine(ProgramFolder, "Star.csproj"), "");
    }

    public string ProgramFolder { get; }

    public string PackPath => folder.PathTo("artifacts", "pack", "star.pack");

    public void WriteData(string name, string contents)
    {
        string path = Path.Combine(ProgramFolder, "data", name);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, contents);
    }

    public void DeleteData(string name)
    {
        File.Delete(Path.Combine(ProgramFolder, "data", name));
    }
}
