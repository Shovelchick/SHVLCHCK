using Shvlchck.Cli.Tests;
using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

/// <summary>The data of a small game with the actions "jump" and "duck", in a folder of the test.</summary>
internal sealed class TestGameData : IDisposable
{
    public TestGameData()
    {
        File.WriteAllText(Folder.PathTo("game.json"), """
            {
              "formatVersion": 1,
              "id": "test-game",
              "title": "Test",
              "publisher": "Shovelchick",
              "version": "0.1.0",
              "window": { "width": 40, "height": 20 },
              "stepsPerSecond": 30
            }
            """);
        File.WriteAllText(
            Folder.PathTo("input.json"),
            """{ "formatVersion": 1, "actions": { "jump": ["keySpace"], "duck": ["keyDown"] } }""");
        Data = GameData.OpenFolder(Folder.FullPath);
    }

    public TemporaryFolder Folder { get; } = new();

    public GameData Data { get; }

    public string WriteFile(string name, string text)
    {
        string path = Folder.PathTo(name);
        File.WriteAllText(path, text);
        return path;
    }

    public void Dispose()
    {
        Data.Dispose();
        Folder.Dispose();
    }
}
