using Shvlchck.Games.Spadework.Animation;

namespace Shvlchck.Spadework.Tests.Animation;

/// <summary>Small animations that are easy to count along with.</summary>
internal static class TestAnimations
{
    /// <summary>Makes an animation whose cells are the numbers of its frames plus 100.</summary>
    public static AnimationEntry Create(
        int frames,
        float? framesPerSecond = 60f,
        float? framesPerUnit = null,
        bool repeats = false,
        NextEntry? next = null,
        params (string Name, int Frame)[] moments)
    {
        return new AnimationEntry
        {
            FramesPerSecond = framesPerUnit is null ? framesPerSecond : null,
            FramesPerUnit = framesPerUnit,
            UsualUnitsPerSecond = framesPerUnit is null ? null : 6f,
            Repeats = repeats,
            Next = next,
            Moments = [.. moments.Select(moment => new MomentEntry { Name = moment.Name, Frame = moment.Frame })],
            Cells = [.. Enumerable.Range(100, frames)],
        };
    }

    public static AnimationSheetEntry CreateSheet(params (string Name, AnimationEntry Animation)[] animations)
    {
        return new AnimationSheetEntry
        {
            Picture = "art/test.png",
            PixelsPerUnit = 10f,
            Frame = new FrameEntry { Width = 20, Height = 10, OriginX = 8f, OriginY = 9f },
            Animations = animations.ToDictionary(pair => pair.Name, pair => pair.Animation),
        };
    }

    public static AnimationSet CreateSet(params (string Name, AnimationEntry Animation)[] animations)
    {
        return new AnimationSet(CreateSheet(animations));
    }
}
