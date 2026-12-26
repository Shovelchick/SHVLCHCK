using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>What the screen shows on which every movement of the hero can be judged: one movement, from the side that somebody chooses.</summary>
internal sealed class AnimationScreen
{
    private readonly HeroAnimations animations;
    private readonly AnimationScreenLook look;
    private readonly int stepsPerSecond;

    private int motionIndex;

    /// <summary>The side that was chosen. A movement that is not drawn from there shows its nearest one.</summary>
    private SeenSide chosenSide;

    /// <param name="animations">The hero's animations.</param>
    /// <param name="look">The speeds.</param>
    /// <param name="shown">What it shows at first.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public AnimationScreen(HeroAnimations animations, AnimationScreenLook look, SeenMotion shown, int stepsPerSecond)
    {
        this.animations = animations;
        this.look = look;
        this.stepsPerSecond = stepsPerSecond;
        motionIndex = Motions.Index().First(pair => pair.Item == shown.Motion).Index;
        chosenSide = shown.Side;
        Viewer = CreateViewer(animations.GetSheet(shown.Motion));
        Viewer.Choose(animations.GetName(Motion, chosenSide));
    }

    /// <summary>Gets all movements, in the order in which they come.</summary>
    public static IReadOnlyList<string> Motions { get; } =
    [
        HeroMotion.Stand,
        HeroMotion.Walk.Start, HeroMotion.Walk.Name, .. HeroMotion.Walk.Stops,
        HeroMotion.Run.Start, HeroMotion.Run.Name, .. HeroMotion.Run.Stops,
        HeroMotion.Turn, .. HeroMotion.Actions,
    ];

    public AnimationViewer Viewer { get; private set; }

    /// <summary>Gets the chosen movement.</summary>
    public string Motion => Motions[motionIndex];

    /// <summary>Gets the movement whose picture shows. After the end, that is for a moment the one that comes next.</summary>
    public string ShownMotion => animations.Find(Viewer.Player.Animation.Name).Motion;

    /// <summary>Gets the side that she looks to.</summary>
    public SeenSide Side => animations.Find(Viewer.Name).Side;

    /// <summary>Chooses another movement, seen from the same side.</summary>
    /// <param name="change">1 for the next one and -1 for the one before. After the last one comes the first.</param>
    public void ChooseMotion(int change)
    {
        AnimationSheet before = animations.GetSheet(Motion);
        motionIndex = (motionIndex + change + Motions.Count) % Motions.Count;
        AnimationSheet sheet = animations.GetSheet(Motion);

        if (sheet != before)
        {
            Viewer = CreateViewerLike(Viewer, sheet);
        }

        Viewer.Choose(animations.GetName(Motion, chosenSide));
    }

    /// <summary>Turns her to the next side from which the movement is drawn. The same frame goes on showing.</summary>
    /// <param name="change">1 to turn to her left, and -1 to her right.</param>
    public void Turn(int change)
    {
        IReadOnlyList<SeenSide> sides = HeroMotion.SeenFromAllSides.Contains(Motion) ? SeenSide.All : SeenSide.Main;
        int index = sides.Index().First(pair => pair.Item == Side).Index;
        chosenSide = sides[(index + change + sides.Count) % sides.Count];
        Viewer.ChooseAtSameFrame(animations.GetName(Motion, chosenSide));
    }

    /// <summary>Gives the picture of what shows now, as it is seen from another side.</summary>
    /// <param name="side">The side.</param>
    /// <returns>The place of the picture in the sheet of the movement.</returns>
    public int GetCell(SeenSide side)
    {
        int frame = Viewer.Player.Frame;
        return animations.GetSheet(ShownMotion)[animations.GetName(ShownMotion, side, frame)].GetCell(frame);
    }

    private AnimationViewer CreateViewer(AnimationSheet sheet)
    {
        return new AnimationViewer(sheet, look.Slownesses, stepsPerSecond, (int)MathF.Round(look.SecondsAfterEnd * stepsPerSecond));
    }

    private AnimationViewer CreateViewerLike(AnimationViewer other, AnimationSheet sheet)
    {
        AnimationViewer viewer = CreateViewer(sheet);

        for (int speed = 0; speed < look.Slownesses.Count && viewer.Slowness != other.Slowness; speed++)
        {
            viewer.ChangeSpeed();
        }

        if (other.IsPaused)
        {
            viewer.TogglePause();
        }

        return viewer;
    }
}
