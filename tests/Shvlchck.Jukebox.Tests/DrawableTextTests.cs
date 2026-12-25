using Shvlchck.Core;
using Shvlchck.Games.Jukebox;
using Shvlchck.Graphics;

namespace Shvlchck.Jukebox.Tests;

public sealed class DrawableTextTests : IDisposable
{
    private readonly GameData data = GameData.Open(typeof(JukeboxGame).Assembly);

    public void Dispose()
    {
        data.Dispose();
    }

    [Theory]
    [InlineData("low health", "low health")]
    [InlineData("Müde Élan", "Mude Elan")]
    [InlineData("危険 zone", "?? zone")]
    [InlineData("boss 🐉", "boss ?")]
    [InlineData("two\r\nlines\tand more", "two  lines and more")]
    [InlineData(" spaces ", "spaces")]
    [InlineData("危険", "State 3")]
    [InlineData("\t", "State 3")]
    [InlineData("exactly 20 letters..", "exactly 20 letters..")]
    [InlineData("a name with more letters", "a name with more...")]
    public void EveryNameCanBeDrawn(string name, string expected)
    {
        AssertIsDrawnAs(expected, name);
    }

    /// <summary>The names of files on Windows can have these.</summary>
    [Fact]
    public void HalfACharacterCanBeDrawn()
    {
        AssertIsDrawnAs("a?b?c", "a\uFFFFb\uD800c");
    }

    private void AssertIsDrawnAs(string expected, string name)
    {
        Font font = Font.Load(data, "fonts/plain.json", graphics: null);

        string text = new DrawableText(font).Convert(name, "State 3", longest: 20);

        Assert.Equal(expected, text);
        Assert.True(font.CanDraw(text));
    }
}
