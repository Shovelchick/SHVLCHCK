using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics.Tests;

public sealed class TextTests
{
    private readonly Font font = TestFonts.Create();
    private readonly Font drawableFont = TestFonts.Create(
        new SpriteSheet(FakeGraphics.CreateTexture(TestFonts.PictureWidth, TestFonts.PictureHeight), pixelsPerUnit: 1f));

    [Theory]
    [InlineData("", 0f, 20f)]
    [InlineData("a", 10f, 20f)]
    [InlineData("ab i", 29f, 20f)]
    [InlineData("a\nabc\ni", 30f, 60f)]
    [InlineData("a\n", 10f, 40f)]
    [InlineData("😀", 20f, 20f)]
    public void ATextIsAsWideAsItsLongestLine(string content, float width, float height)
    {
        Assert.Equal(new Vector2(width, height), CreateText(content).Measure());
    }

    [Fact]
    public void TheSizeGrowsWithTheLineHeight()
    {
        Assert.Equal(new Vector2(50f, 100f), (CreateText("ab\ni") with { LineHeight = 50f }).Measure());
    }

    [Theory]
    [InlineData("aa bb cc", 100f, "aa bb cc")]
    [InlineData("aa bb cc", 45f, "aa bb|cc")]
    [InlineData("aa bb cc", 44f, "aa|bb|cc")]
    [InlineData("aa  bb", 25f, "aa|bb")]
    [InlineData("aa bb\ncc dd", 45f, "aa bb|cc dd")]
    [InlineData("aa\n\nbb", 25f, "aa||bb")]
    [InlineData("abcdefg", 30f, "abc|def|g")]
    [InlineData("a bcdefg a", 30f, "a|bcd|efg|a")]
    [InlineData("abc", 1f, "a|b|c")]
    [InlineData("aa ", 20f, "aa ")]
    [InlineData("", 20f, "")]
    public void LongLinesAreWrappedBetweenWords(string content, float wrapWidth, string expected)
    {
        Assert.Equal(expected.Split('|'), GetLines(CreateText(content) with { WrapWidth = wrapWidth }));
    }

    [Fact]
    public void TheWrapWidthIsMeasuredAtTheSizeOfTheText()
    {
        Text text = CreateText("aa bb") with { LineHeight = 40f, WrapWidth = 60f };

        Assert.Equal(["aa", "bb"], GetLines(text));
        Assert.Equal(new Vector2(40f, 80f), text.Measure());
    }

    [Fact]
    public void ATextFitsInTheWidthThatWasMeasured()
    {
        for (float lineHeight = 7.3f; lineHeight < 60f; lineHeight += 1.7f)
        {
            Text text = CreateText("ab cd ei iii fg") with { LineHeight = lineHeight };

            Assert.Single(GetLines(text with { WrapWidth = text.Measure().X }));
        }
    }

    [Fact]
    public void OnTheScreenLinesGoDownFromThePosition()
    {
        SpriteInstance[] sprites = DrawOnScreen(
            new Text(drawableFont, "a\nb") { LineHeight = 40f, Position = new Vector3(100f, 200f, 0f) });

        // Twice as large as the picture. The list keeps Y pointing up.
        Assert.Equal([new Vector3(110f, -220f, 0f), new Vector3(110f, -260f, 0f)], sprites.Select(sprite => sprite.Center));
        Assert.All(sprites, sprite => Assert.Equal(new Vector2(16f, 32f), sprite.Size));
        Assert.All(sprites, sprite => Assert.Equal(new Vector4(0.5f, 0.25f, 0.625f, 0.5f), sprite.TextureArea));
    }

    [Fact]
    public void InTheWorldLinesAlsoGoDownAlthoughYPointsUp()
    {
        Frame frame = FakeGraphics.CreateFrame();

        frame.Draw(new Text(drawableFont, "a\nb") { LineHeight = 2f, Position = new Vector3(10f, 20f, 3f) });

        Assert.Equal(
            [new Vector3(10.5f, 19f, 3f), new Vector3(10.5f, 17f, 3f)],
            frame.DrawList.Sprites.ToArray().Select(sprite => sprite.Center));
        Assert.Empty(frame.ScreenDrawList.Items.ToArray());
    }

    [Theory]
    [InlineData(TextAlignment.Left, 100f, 100f)]
    [InlineData(TextAlignment.Center, 85f, 95f)]
    [InlineData(TextAlignment.Right, 70f, 90f)]
    public void EachLineIsAlignedOnItsOwn(TextAlignment alignment, float firstLineStart, float secondLineStart)
    {
        SpriteInstance[] sprites = DrawOnScreen(
            new Text(drawableFont, "abc\nd") { LineHeight = 20f, Position = new Vector3(100f, 0f, 0f), Alignment = alignment });

        Assert.Equal(firstLineStart + 5f, sprites[0].Center.X);
        Assert.Equal(secondLineStart + 5f, sprites[3].Center.X);
    }

    [Fact]
    public void ColorAndLayerReachEveryCharacterAndSpacesAreNotDrawn()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Color color = new(0f, 1f, 0f, 0.5f);

        frame.DrawOnScreen(new Text(drawableFont, "a b") { LineHeight = 20f, Color = color, Layer = 7 });

        Assert.Equal(2, frame.ScreenDrawList.Items.Length);
        Assert.All(frame.ScreenDrawList.Items.ToArray(), item => Assert.Equal(7, item.Layer));
        Assert.All(frame.ScreenDrawList.Sprites.ToArray(), sprite => Assert.Equal(PackedColor.From(color), sprite.Tint));
    }

    [Fact]
    public void AMissingCharacterIsNamed()
    {
        Assert.True(font.CanDraw("ab\n😀"));
        Assert.False(font.CanDraw("aß"));

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => CreateText("aß").Measure());

        Assert.Equal("SHV2004", error.Code);
        Assert.Contains("The font 'test.json' has no character 'ß' (U+00DF).", error.Message);
    }

    [Fact]
    public void ImpossibleTextsAreRefused()
    {
        Text text = CreateText("a");

        Assert.Throws<ArgumentException>(() => default(Text).Measure());
        Assert.Throws<ArgumentException>(() => new Text(font, null!) { LineHeight = 1f }.Measure());
        Assert.Throws<ArgumentOutOfRangeException>(() => new Text(font, "a") { LineHeight = 0f }.Measure());
        Assert.Throws<ArgumentOutOfRangeException>(() => (text with { WrapWidth = 0f }).Measure());
        Assert.Throws<ArgumentException>(() => (text with { Position = new Vector3(float.NaN) }).Measure());
    }

    [Fact]
    public void AFontWithoutAGraphicsCardCanOnlyMeasure()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => DrawOnScreen(CreateText("a")));

        Assert.Contains("'test.json' was loaded without a graphics card", error.Message);
    }

    [Fact]
    public void MeasuringAndDrawingMakeNoGarbage()
    {
        Frame frame = FakeGraphics.CreateFrame();
        Text text = new(drawableFont, "aa bb cc\ndd ee") { LineHeight = 20f, WrapWidth = 45f };
        DrawAndMeasure(frame, text);

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        DrawAndMeasure(frame, text);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
    }

    private static void DrawAndMeasure(Frame frame, in Text text)
    {
        frame.Begin(blend: 1f, new ScreenSize(1280, 720));
        text.Measure();
        frame.Draw(text);
        frame.DrawOnScreen(text);
    }

    private static SpriteInstance[] DrawOnScreen(in Text text)
    {
        Frame frame = FakeGraphics.CreateFrame();
        frame.DrawOnScreen(text);
        return frame.ScreenDrawList.Sprites.ToArray();
    }

    private static List<string> GetLines(in Text text)
    {
        List<string> lines = [];

        foreach (Fonts.TextLine line in text.GetLines())
        {
            lines.Add(text.Content.Substring(line.Start, line.Length));
        }

        return lines;
    }

    /// <summary>As large as in the font's picture.</summary>
    private Text CreateText(string content)
    {
        return new Text(font, content) { LineHeight = 20f };
    }
}
