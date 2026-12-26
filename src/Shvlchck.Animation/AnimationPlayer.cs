using Shvlchck.Graphics;

namespace Shvlchck.Animation;

/// <summary>Plays the animations of an <see cref="AnimationSheet"/> in steps, and always knows which frame shows.</summary>
/// <remarks>
/// Call <see cref="Play"/> when something else should show, and <see cref="Step"/> once in every step of the game.<br/>
/// The first step after <see cref="Play"/> shows the frame that it begins with. The same steps always give the same frames, because
/// the place in the animation is worked out from whole steps and from the whole distance, and not added up from small parts.
/// </remarks>
public sealed class AnimationPlayer
{
    /// <summary>Places are rounded to this many digits, so that ten steps of a tenth of a frame are one whole frame.</summary>
    private const int Digits = 6;

    private readonly AnimationSheet sheet;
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

    /// <summary>Creates a player that begins with an animation.</summary>
    /// <param name="sheet">The animations.</param>
    /// <param name="name">The first one.</param>
    /// <param name="stepsPerSecond">How many steps make one second, which is <c>stepsPerSecond</c> in <c>game.json</c>.</param>
    /// <exception cref="ArgumentException">Thrown when there is no animation with this name.</exception>
    public AnimationPlayer(AnimationSheet sheet, string name, int stepsPerSecond)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stepsPerSecond);
        this.sheet = sheet;
        this.stepsPerSecond = stepsPerSecond;
        Animation = sheet[name];
        Play(name);
    }

    /// <summary>Gets the animation that plays.</summary>
    public SpriteAnimation Animation { get; private set; }

    /// <summary>Gets the frame of the animation that shows. The first one is 0.</summary>
    public int Frame => FindFrame(position);

    /// <summary>Gets the place of the frame in the picture, for <see cref="AnimationPicture.CreateSprite"/>.</summary>
    public int Cell => Animation.GetCell(Frame);

    /// <summary>Gets whether the last frame was over in a step before, and nothing comes after it.</summary>
    public bool HasEnded { get; private set; }

    /// <summary>
    /// Gets the names of the moments that the last step reached, in their order. Play a sound or hit something when its moment is
    /// here. The next step changes the list.
    /// </summary>
    public IReadOnlyList<string> Moments => moments;

    /// <summary>Begins an animation, also when it is the one that plays. So call it only when something changes.</summary>
    /// <param name="name">The name.</param>
    /// <param name="frame">The frame to begin with.</param>
    /// <exception cref="ArgumentException">Thrown when there is no such animation or frame.</exception>
    public void Play(string name, int frame = 0)
    {
        SpriteAnimation animation = sheet[name];
        ArgumentOutOfRangeException.ThrowIfNegative(frame);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frame, animation.FrameCount);

        Begin(animation, frame);
        isAtStart = true;
    }

    /// <summary>
    /// Goes on in another animation at the place where this one is, such as in the same movement seen from another side. A character
    /// that turns while it walks then keeps its step.
    /// </summary>
    /// <remarks>Unlike with <see cref="Play"/>, the next <see cref="Step"/> already goes on, and no moment is reported again.</remarks>
    /// <param name="name">The name. The animation must have the frame that shows, and the same timing.</param>
    /// <exception cref="ArgumentException">Thrown when there is no such animation, or when it cannot go on there.</exception>
    public void ContinueAs(string name)
    {
        SpriteAnimation other = sheet[name];

        if (other == Animation)
        {
            return;
        }

        bool hasSameTiming = other.FramesPerSecond == Animation.FramesPerSecond
            && other.FramesPerUnit == Animation.FramesPerUnit
            && other.Repeats == Animation.Repeats;

        if (!hasSameTiming || (other.Repeats && other.FrameCount != Animation.FrameCount))
        {
            throw new ArgumentException(
                $"'{name}' does not have the same timing as '{Animation.Name}', so it cannot go on at the same place. Use {nameof(Play)}.",
                nameof(name));
        }

        if (Frame >= other.FrameCount)
        {
            throw new ArgumentException(
                $"'{name}' has only {other.FrameCount} frames, and '{Animation.Name}' is at frame {Frame}. Use {nameof(Play)}.", nameof(name));
        }

        Animation = other;
    }

    /// <summary>Goes on by one step.</summary>
    /// <param name="stepDistance">
    /// How far the character moved over the ground in this step, in units of the world. Only animations with <c>framesPerUnit</c>
    /// use it.
    /// </param>
    public void Step(float stepDistance = 0f)
    {
        if (!float.IsFinite(stepDistance))
        {
            throw new ArgumentException($"{nameof(stepDistance)} is {stepDistance}, but it must be an ordinary number.", nameof(stepDistance));
        }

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
    /// <param name="blend">0 is the step before the last one, and 1 is the last one. <see cref="Frame.Blend"/> has it.</param>
    /// <returns>The place, for <see cref="AnimationPicture.CreateSprite"/>.</returns>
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
        SpriteAnimation following = sheet[next.Animation];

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
