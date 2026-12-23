using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class FrameTests
{
    [Fact]
    public void ClearSetsTheBackground()
    {
        Frame frame = new();
        frame.Begin(blend: 0.25f);

        frame.Clear(Color.White);

        Assert.Equal(Color.White, frame.BackgroundColor);
        Assert.Equal(0.25f, frame.Blend);
    }

    [Fact]
    public void EachFrameStartsBlack()
    {
        Frame frame = new();
        frame.Begin(blend: 0f);
        frame.Clear(Color.White);

        frame.Begin(blend: 0.5f);

        Assert.Equal(Color.Black, frame.BackgroundColor);
    }
}
