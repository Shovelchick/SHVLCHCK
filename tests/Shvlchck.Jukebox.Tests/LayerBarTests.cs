using Shvlchck.Core;
using Shvlchck.Games.Jukebox;
using Shvlchck.Music;

namespace Shvlchck.Jukebox.Tests;

public sealed class LayerBarTests
{
    private static readonly BarsLook Look = new()
    {
        Spacing = 2f,
        Width = 1f,
        Height = 5f,
        Bottom = -3f,
        EmptyColor = Color.Black,
        QuietestDecibels = -40f,
        SecondsToFall = 2f,
        NameDistance = 0.1f,
        NameHeight = 0.5f,
        NameColor = Color.White,
    };

    private readonly LayerBar bar = new(SongLayer.Bass, Look);

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(0.001f, 0f)]
    [InlineData(0.01f, 0f)]
    [InlineData(0.1f, 0.5f)]
    [InlineData(1f, 1f)]
    public void ItShowsTheLoudnessInDecibels(float loudness, float level)
    {
        bar.Step(loudness, seconds: 0.1f);

        Assert.Equal(level, bar.Level, tolerance: 0.0001f);
    }

    [Fact]
    public void ItRisesAtOnceAndFallsSlowly()
    {
        bar.Step(loudness: 1f, seconds: 0.1f);
        bar.Step(loudness: 0f, seconds: 0.5f);
        Assert.Equal((1f, 0.75f), (bar.PreviousLevel, bar.Level));

        bar.Step(loudness: 0f, seconds: 10f);
        Assert.Equal((0.75f, 0f), (bar.PreviousLevel, bar.Level));
    }

    [Fact]
    public void ItStopsFallingAtTheLoudnessOfTheLayer()
    {
        bar.Step(loudness: 1f, seconds: 0.1f);
        bar.Step(loudness: 0.1f, seconds: 1.9f);

        Assert.Equal(0.5f, bar.Level, tolerance: 0.0001f);
    }
}
