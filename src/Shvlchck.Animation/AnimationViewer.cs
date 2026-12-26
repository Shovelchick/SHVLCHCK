namespace Shvlchck.Animation;

/// <summary>
/// Shows one animation of a sheet after the other on its own, at any speed or frame by frame, so that a person can judge them. A game
/// can have a screen for it that only a development key opens.
/// </summary>
/// <remarks>
/// It only decides which frame shows. The game reads the keys, calls <see cref="Step"/> once in every step, and draws the cell of
/// <see cref="Player"/>. Draw marks on the ground at <see cref="Distance"/> too, or nobody could see whether the feet slide.
/// </remarks>
public sealed class AnimationViewer
{
    private readonly AnimationSheet animations;
    private readonly IReadOnlyList<int> slownesses;
    private readonly int stepsPerSecond;
    private readonly int stepsAfterEnd;

    private int nameIndex;
    private int slownessIndex;
    private int stepsUntilMove;
    private int stepsSinceEnd;

    /// <summary>Creates a viewer that begins with the first animation of a sheet.</summary>
    /// <param name="animations">The animations.</param>
    /// <param name="slownesses">How many times slower than usual each speed is, in the order in which they come. There must be one.</param>
    /// <param name="stepsPerSecond">How many steps make one second, which is <c>stepsPerSecond</c> in <c>game.json</c>.</param>
    /// <param name="stepsAfterEnd">How long what comes after an animation shows, before the animation begins again.</param>
    public AnimationViewer(AnimationSheet animations, IReadOnlyList<int> slownesses, int stepsPerSecond, int stepsAfterEnd)
    {
        ArgumentNullException.ThrowIfNull(animations);
        ArgumentNullException.ThrowIfNull(slownesses);
        ArgumentOutOfRangeException.ThrowIfZero(slownesses.Count);
        ArgumentOutOfRangeException.ThrowIfNegative(stepsAfterEnd);
        this.animations = animations;
        this.slownesses = slownesses;
        this.stepsPerSecond = stepsPerSecond;
        this.stepsAfterEnd = stepsAfterEnd;
        Player = new AnimationPlayer(animations, animations.Names[0], stepsPerSecond);
        Player.Step();
    }

    /// <summary>Gets the name of the chosen animation. After its end, the player already shows what comes next.</summary>
    public string Name => animations.Names[nameIndex];

    /// <summary>Gets the player, which knows the frame that shows.</summary>
    public AnimationPlayer Player { get; }

    /// <summary>Gets how far the ground moved, in units of the world.</summary>
    public double Distance { get; private set; }

    /// <summary>Gets how many times slower than usual it plays.</summary>
    public int Slowness => slownesses[slownessIndex];

    /// <summary>Gets whether it stands still.</summary>
    public bool IsPaused { get; private set; }

    /// <summary>Chooses another animation.</summary>
    /// <param name="change">1 for the next one and -1 for the one before. After the last one comes the first.</param>
    public void Choose(int change)
    {
        nameIndex = Wrap(nameIndex + change, animations.Names.Count);
        ShowFrame(0);
    }

    /// <summary>Chooses an animation by its name, or none when it is not there.</summary>
    /// <param name="name">The name.</param>
    public void Choose(string name)
    {
        if (animations.Contains(name))
        {
            nameIndex = FindIndex(name);
            ShowFrame(0);
        }
    }

    /// <summary>
    /// Chooses an animation that goes on at the frame that shows, such as the same movement seen from another side. When what comes next
    /// already shows, or when the other animation does not have the frame, it begins at its first one.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <exception cref="ArgumentException">Thrown when there is no animation with this name.</exception>
    public void ChooseAtSameFrame(string name)
    {
        int frame = Player.Animation.Name == Name && Player.Frame < animations[name].FrameCount ? Player.Frame : 0;
        nameIndex = FindIndex(name);
        ShowFrame(frame);
    }

    /// <summary>Changes to the next speed. After the last one comes the first.</summary>
    public void ChangeSpeed()
    {
        slownessIndex = Wrap(slownessIndex + 1, slownesses.Count);
        stepsUntilMove = 0;
    }

    /// <summary>Stops the animation where it is, or lets it go on.</summary>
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

    /// <summary>Goes on by one step.</summary>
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

    private int FindIndex(string name)
    {
        return animations.Names.Index().First(pair => pair.Item == name).Index;
    }

    private bool IsOver()
    {
        return Player.HasEnded || Player.Animation.Name != Name;
    }

    private void ShowFrame(int frame)
    {
        stepsSinceEnd = 0;
        Player.Play(Name, frame);
        Player.Step();
    }

    private static int Wrap(int number, int count)
    {
        return ((number % count) + count) % count;
    }
}
