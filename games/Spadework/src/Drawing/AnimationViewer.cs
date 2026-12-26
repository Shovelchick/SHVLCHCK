using Shvlchck.Animation;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Shows one animation after the other on its own, at any speed or frame by frame, so that a person can judge them.</summary>
internal sealed class AnimationViewer
{
    private readonly AnimationSheet animations;
    private readonly IReadOnlyList<int> slownesses;
    private readonly int stepsPerSecond;
    private readonly int stepsAfterEnd;

    private int nameIndex;
    private int slownessIndex;
    private int stepsUntilMove;
    private int stepsSinceEnd;

    /// <param name="animations">The animations.</param>
    /// <param name="slownesses">How many times slower than usual each speed is, in the order in which they come. There must be one.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="stepsAfterEnd">How long what comes after an animation shows, before the animation begins again.</param>
    public AnimationViewer(AnimationSheet animations, IReadOnlyList<int> slownesses, int stepsPerSecond, int stepsAfterEnd)
    {
        this.animations = animations;
        this.slownesses = slownesses;
        this.stepsPerSecond = stepsPerSecond;
        this.stepsAfterEnd = stepsAfterEnd;
        Player = new AnimationPlayer(animations, animations.Names[0], stepsPerSecond);
        Player.Step(0f);
    }

    /// <summary>Gets the name of the chosen animation. After its end, the player already shows what comes next.</summary>
    public string Name => animations.Names[nameIndex];

    public AnimationPlayer Player { get; }

    /// <summary>Gets how far the ground moved, in units of the world.</summary>
    public double Distance { get; private set; }

    /// <summary>Gets how many times slower than usual it plays.</summary>
    public int Slowness => slownesses[slownessIndex];

    public bool IsPaused { get; private set; }

    /// <summary>Chooses another animation.</summary>
    /// <param name="change">1 for the next one and -1 for the one before. After the last one comes the first.</param>
    public void Choose(int change)
    {
        nameIndex = Wrap(nameIndex + change, animations.Names.Count);
        ShowFrame(0);
    }

    /// <summary>Chooses an animation by its name, or none when it is not there.</summary>
    public void Choose(string name)
    {
        if (animations.Contains(name))
        {
            int newIndex = animations.Names.Index().First(pair => pair.Item == name).Index;
            Choose(newIndex - nameIndex);
        }
    }

    /// <summary>Changes to the next speed. After the last one comes the first.</summary>
    public void ChangeSpeed()
    {
        slownessIndex = Wrap(slownessIndex + 1, slownesses.Count);
        stepsUntilMove = 0;
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
    }

    /// <summary>Stops the animation and goes to another frame of it.</summary>
    /// <param name="change">1 for the next frame and -1 for the one before.</param>
    public void MoveByFrame(int change)
    {
        IsPaused = true;

        // What comes after the end is not a part of the chosen animation.
        int frame = Player.Animation.Name == Name ? Player.Frame + change : 0;
        ShowFrame(Wrap(frame, animations[Name].FrameCount));

        if (Player.Animation.FramesPerUnit is float framesPerUnit)
        {
            Distance += change / (double)framesPerUnit;
        }
    }

    public void Step()
    {
        if (IsPaused || --stepsUntilMove > 0)
        {
            return;
        }

        stepsUntilMove = Slowness;

        if (IsOver() && ++stepsSinceEnd > stepsAfterEnd)
        {
            ShowFrame(0);
            return;
        }

        float distance = Player.Animation.UsualUnitsPerSecond / stepsPerSecond;
        Player.Step(distance);
        Distance += distance;
    }

    private bool IsOver()
    {
        return Player.HasEnded || Player.Animation.Name != Name;
    }

    private void ShowFrame(int frame)
    {
        stepsSinceEnd = 0;
        Player.Play(Name, frame);
        Player.Step(0f);
    }

    private static int Wrap(int number, int count)
    {
        return ((number % count) + count) % count;
    }
}
