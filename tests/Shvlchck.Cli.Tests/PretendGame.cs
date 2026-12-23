using Shvlchck.Core;

namespace Shvlchck.Cli.Tests;

/// <summary>A small repository in a temporary folder, with one program in samples/Star whose data is good.</summary>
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

    public PretendGame(TemporaryFolder folder)
    {
        this.folder = folder;
        Directory.CreateDirectory(folder.PathTo("schemas"));
        File.WriteAllText(folder.PathTo("Shvlchck.slnx"), "");
        File.WriteAllText(folder.PathTo("schemas", "game.schema.json"), GameFile.Format.CreateSchema());
        WriteData("game.json", GoodGameFile);
        File.WriteAllText(Path.Combine(ProgramFolder, "Star.csproj"), "");
    }

    public string ProgramFolder => folder.PathTo("samples", "Star");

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
