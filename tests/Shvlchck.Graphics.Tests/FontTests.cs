using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Graphics.Fonts;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Graphics.Tests;

public sealed class FontTests : IDisposable
{
    private const string FontText = """
        {
          "$schema": "font.schema.json",
          "formatVersion": 1,
          "picture": "fonts/tiny.png",
          "lineHeight": 8,
          "characters": {
            "a": { "x": 0, "y": 0, "width": 4, "height": 4, "left": 0, "top": 1.5, "advance": 5 },
            " ": { "x": 0, "y": 0, "width": 0, "height": 0, "left": 0, "top": 0, "advance": 3 }
          }
        }
        """;

    private readonly TemporaryFolder folder = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void TheSavedSchemaMatchesTheType()
    {
        SavedSchema.AssertAreCurrent((FontFile.Format.CreateSchema(), "schemas/font.schema.json"));
    }

    [Fact]
    public void AFontIsReadFromTheGamesData()
    {
        Font font = Load(FontText);

        Assert.Equal(13f, new Text(font, "a a") { LineHeight = 8f }.Measure().X);
    }

    [Fact]
    public void ACharacterOutsideThePictureIsNamed()
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Load(FontText.Replace("\"width\": 4", "\"width\": 5")));

        Assert.Equal("SHV2005", error.Code);
        Assert.Contains("The font 'fonts/tiny.json' cannot be used.", error.Message);
        Assert.Contains("The character \"a\" is not inside the picture 'fonts/tiny.png', which is 4 by 4 pixels.", error.Message);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("")]
    public void AnEntryMustBeASingleCharacter(string name)
    {
        FontFile file = TestFonts.CreateFile(new() { [name] = TestFonts.CreateCharacter(advance: 1f) });

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Font.Create("test.json", file, 64, 64, sheet: null));

        Assert.Equal("SHV2005", error.Code);
        Assert.Contains($"\"{name}\" is not a single character", error.Message);
    }

    private Font Load(string fontText)
    {
        Directory.CreateDirectory(folder.PathTo("fonts"));
        File.WriteAllText(folder.PathTo("fonts", "tiny.json"), fontText);
        new Image(4, 4).SavePng(folder.PathTo("fonts", "tiny.png"));

        using GameData data = GameData.OpenFolder(folder.FullPath);
        return Font.Load(data, "fonts/tiny.json", graphics: null);
    }
}
