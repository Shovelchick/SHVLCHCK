namespace Shvlchck.Games.Spadework.Animation;

/// <summary>Plays the animations of a set in steps, and always knows which frame shows.</summary>
/// <remarks>
/// The first step after <see cref="Play"/> shows the frame that it begins with. The same steps always give the same frames, because
/// the place in the animation is worked out from whole steps and from the whole distance, and not added up from small parts.
/// </remarks>
internal sealed class AnimationPlayer
{
    /// <summary>Places are rounded to this many digits, so that ten steps of a tenth of a frame are one whole frame.</summary>
    private const int Digits = 6;

    private readonly AnimationSet set;
    private readonly int stepsPerSecond;
    private readonly List<string> moments = [];

    /// <summary>All places in the animation are in frames, and count on when it repeats.</summary>
    private double startPosition;
    private int stepCount;
    private double distance;
    private bool isAtStart;

    private double position;

    /// <summary>Where the step before was, or null when it was in another animation.</summary>
    private double? previousPosition;

    /// <param name="set">The animations.</param>
    /// <param name="name">The first one.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public AnimationPlayer(AnimationSet set, string name, int stepsPerSecond)
    {
        this.set = set;
        this.stepsPerSecond = stepsPerSecond;
        Animation = set[name];
        Play(name);
    }

    public SpriteAnimation Animation { get; private set; }

    /// <summary>Gets the frame of the animation that shows. The first one is 0.</summary>
    public int Frame => FindFrame(position);

    /// <summary>Gets the place of the frame in the picture.</summary>
    public int Cell => Animation.GetCell(Frame);

    /// <summary>Gets whether the last frame was over in a step before, and nothing comes after it.</summary>
    public bool HasEnded { get; private set; }

    /// <summary>Gets the names of the moments that the last step reached, in their order.</summary>
    public IReadOnlyList<string> Moments => moments;

    /// <summary>Begins an animation, also when it is the one that plays.</summary>
    /// <param name="name">The name.</param>
    /// <param name="frame">The frame to begin with.</param>
    public void Play(string name, int frame = 0)
    {
        SpriteAnimation animation = set[name];
        ArgumentOutOfRangeException.ThrowIfNegative(frame);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frame, animation.FrameCount);

        Begin(animation, frame);
        isAtStart = true;
    }

    /// <summary>Goes on by one step.</summary>
    /// <param name="stepDistance">How far the character moved over the ground in this step, in units of the world.</param>
    public void Step(float stepDistance)
    {
        moments.Clear();

        if (isAtStart)
        {
            isAtStart = false;
            AddMoments((int)position, (int)position);
            return;
        }

        stepCount++;
        distance += Math.Abs(stepDistance);
        previousPosition = position;
        MoveTo(FindPosition());
    }

    /// <summary>Gives the place in the picture for the time between the last two steps, for a screen that is faster than the steps.</summary>
    /// <remarks>Frames that follow the distance have to fit the place where the character is drawn, or its feet would tremble.</remarks>
    /// <param name="blend">0 is the step before the last one, and 1 is the last one.</param>
    public int GetCellBetweenSteps(float blend)
    {
        return Animation.FramesPerUnit is null || previousPosition is not double before
            ? Cell
            : Animation.GetCell(FindFrame(double.Lerp(before, position, blend)));
    }

    private void Begin(SpriteAnimation animation, double atPosition)
    {
        Animation = animation;
        startPosition = atPosition;
        position = atPosition;
        previousPosition = null;
        stepCount = 0;
        distance = 0;
        HasEnded = false;
    }

    private double FindPosition()
    {
        double frames = Animation.FramesPerUnit is float framesPerUnit
            ? distance * framesPerUnit
            : stepCount * (double)Animation.FramesPerSecond!.Value / stepsPerSecond;
        return Math.Round(startPosition + frames, Digits);
    }

    private void MoveTo(double newPosition)
    {
        int firstNewFrame = (int)position + 1;
        int endFrame = Animation.FrameCount;

        if (newPosition < endFrame || Animation.Repeats)
        {
            position = newPosition;
            AddMoments(firstNewFrame, (int)newPosition);
            return;
        }

        AddMoments(firstNewFrame, endFrame - 1);

        if (Animation.Next is NextEntry next)
        {
            GoOnWith(next, newPosition - endFrame);
        }
        else
        {
            position = endFrame - 1;
            HasEnded = true;
        }
    }

    /// <param name="next">What to go on with.</param>
    /// <param name="framesOver">How far the last step went beyond the end.</param>
    private void GoOnWith(NextEntry next, double framesOver)
    {
        SpriteAnimation following = set[next.Animation];

        // Frames of time say nothing about frames of distance, so only the same kind is carried over.
        bool isSameKind = following.FramesPerUnit is null == Animation.FramesPerUnit is null;
        double start = next.Frame + (isSameKind ? framesOver : 0);

        Begin(following, start < following.FrameCount || following.Repeats ? start : following.FrameCount - 1);
        AddMoments(next.Frame, (int)position);
    }

    /// <summary>Notes the moments of some frames. In an animation that repeats, the frames count on after the last one.</summary>
    private void AddMoments(int firstFrame, int lastFrame)
    {
        for (int frame = firstFrame; frame <= lastFrame; frame++)
        {
            // Going through the list with foreach would make garbage in nearly every step.
            for (int index = 0; index < Animation.Moments.Count; index++)
            {
                MomentEntry moment = Animation.Moments[index];

                if (moment.Frame == frame % Animation.FrameCount)
                {
                    moments.Add(moment.Name);
                }
            }
        }
    }

    private int FindFrame(double framePosition)
    {
        return (int)(framePosition % Animation.FrameCount);
    }
}
