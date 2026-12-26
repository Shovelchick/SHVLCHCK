using System.Text.Json.Nodes;
using Shvlchck.Core;

namespace Shvlchck.Menus.Tests;

/// <summary>The types for data files work in a file of a game, with the game's own actions.</summary>
public sealed class MenuDataTests
{
    [Fact]
    public void AFileOfAGameKeepsEverything()
    {
        TestMenusFile written = new()
        {
            Style = TestMenus.Style,
            Screen = TestMenus.Screen with { Note = "A note", ListTop = 5f },
            PlayerFiles = new PlayerFileTexts
            {
                Unreadable = "Damaged", NotSaved = "Not saved", Top = 1f, Style = TestMenus.Style.Note,
            },
        };
        PlayerFiles files = PlayerFiles.InMemory();
        files.Write("menus.json", written, TestMenusFile.Format);

        TestMenusFile read = files.Read("menus.json", TestMenusFile.Format)!;

        Assert.Equal(written.Style, read.Style);
        Assert.Equal(written.PlayerFiles, read.PlayerFiles);
        Assert.Equal(written.Screen.Items, read.Screen.Items);
        Assert.Equal(("A note", 5f), (read.Screen.Note, read.Screen.ListTop));
    }

    [Fact]
    public void TheSchemaListsTheActionsOfTheGame()
    {
        string schema = TestMenusFile.Format.CreateSchema();

        Assert.NotNull(JsonNode.Parse(schema));
        Assert.Contains("\"play\"", schema);
        Assert.Contains("\"effectsVolume\"", schema);
    }
}
