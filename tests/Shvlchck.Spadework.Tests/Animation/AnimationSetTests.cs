using Shvlchck.Games.Spadework.Animation;

namespace Shvlchck.Spadework.Tests.Animation;

public sealed class AnimationSetTests
{
    /// <summary>Six cells of 20 x 10 pixels, in two rows.</summary>
    private const int Width = 60;
    private const int Height = 20;

    private static readonly AnimationEntry Good = TestAnimations.Create(1) with { Cells = [0, 5, 5, 1] };

    [Fact]
    public void GoodAnimationsHaveNoMistake()
    {
        AnimationEntry withNext = Good with { Next = new NextEntry { Animation = "test", Frame = 3 } };

        Assert.Null(FindMistake(Good, withNext));
    }

    [Fact]
    public void EachMistakeSaysWhereItIsAndWhatToDo()
    {
        MomentEntry lateMoment = new() { Name = "late", Frame = 4 };

        AssertMistake(Good with { FramesPerSecond = null }, "'framesPerSecond' or 'framesPerUnit'");
        AssertMistake(Good with { FramesPerUnit = 3f }, "not both");
        AssertMistake(Good with { Cells = [] }, "Add at least one number to 'cells'");
        AssertMistake(Good with { Cells = [0, 6] }, "no cell 6. Its cells are 0 to 5");
        AssertMistake(Good with { Cells = [-1] }, "no cell -1");
        AssertMistake(Good with { Moments = [lateMoment] }, "'late' is at frame 4, but the last frame is 3");
        AssertMistake(Good with { Next = new NextEntry { Animation = "nothing", Frame = 0 } }, "no animation 'nothing'");
        AssertMistake(Good with { Next = new NextEntry { Animation = "other", Frame = 4 } }, "the last frame there is 3");
        AssertMistake(Good with { Repeats = true, Next = new NextEntry { Animation = "other", Frame = 0 } }, "Remove 'next'");
    }

    [Theory]
    [InlineData(61, 20)]
    [InlineData(60, 25)]
    public void ThePictureMustHaveWholeFrames(int width, int height)
    {
        string? mistake = AnimationSet.FindMistake(TestAnimations.CreateSheet(("test", Good)), width, height);

        Assert.Contains($"{width} x {height}", mistake);
        Assert.Contains("20 x 10", mistake);
    }

    [Fact]
    public void AMomentIsFoundFromAFrameOn()
    {
        AnimationEntry entry = TestAnimations.Create(10, moments: [("step", 6), ("step", 2), ("other", 4)]);
        SpriteAnimation once = new("test", entry);
        SpriteAnimation repeated = new("test", entry with { Repeats = true });

        Assert.Equal([2, 2, 6, null, null], new[] { 0, 2, 3, 7, 9 }.Select(frame => once.FindFrame("step", frame)));
        Assert.Equal([2, 2, 6, 2, 2], new[] { 0, 2, 3, 7, 9 }.Select(frame => repeated.FindFrame("step", frame)));
        Assert.Null(repeated.FindFrame("nothing"));

        Assert.Equal([null, "step", "other", "step"], new[] { 1, 3, 5, 9 }.Select(frame => once.FindLastMoment(frame, "step", "other")));
        Assert.Equal("step", repeated.FindLastMoment(1, "step", "other"));
        Assert.Equal("other", once.FindLastMoment(9, "other"));
    }

    private static void AssertMistake(AnimationEntry animation, string expected)
    {
        string? mistake = FindMistake(animation, Good);
        Assert.StartsWith("The animation 'test': ", mistake);
        Assert.Contains(expected, mistake);
    }

    private static string? FindMistake(AnimationEntry animation, AnimationEntry other)
    {
        return AnimationSet.FindMistake(TestAnimations.CreateSheet(("test", animation), ("other", other)), Width, Height);
    }
}
