using Shvlchck.Games.DeepSett.Art.Files;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art;

/// <summary>When the pictures of a movement show, seen from one side.</summary>
/// <param name="motion">The movement.</param>
/// <param name="view">The side.</param>
/// <param name="motions">All movements, by name.</param>
internal sealed class SeenTiming(Motion motion, View view, IReadOnlyDictionary<string, Motion> motions) : IMotionTiming
{
    private readonly MotionFile file = motion.File;

    public int Frames => motion.CountFrames(view);

    public int? FramesPerSecond => file.FramesPerSecond;

    public float? PixelsPerFrame => file.PixelsPerFrame;

    public float? PixelsPerSecond => file.PixelsPerSecond;

    public bool Repeats => file.Repeats;

    /// <summary>
    /// Gets what follows from the same side, or from the nearest one of the four when there are no pictures from this one.
    /// </summary>
    public NextMotion? Next
    {
        get
        {
            if (Frames < file.Frames)
            {
                return new NextMotion { Motion = PersonSheets.GetName(motion.Name, view.NearestSide), Frame = Frames };
            }

            if (file.Next is not NextMotion next)
            {
                return null;
            }

            bool isSeenFromHere = next.Frame < motions[next.Motion].CountFrames(view);
            return next with { Motion = PersonSheets.GetName(next.Motion, isSeenFromHere ? view : view.NearestSide) };
        }
    }

    public IReadOnlyList<Moment> Moments => [.. file.Moments.Where(moment => moment.Frame < Frames)];
}
