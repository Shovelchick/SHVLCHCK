using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>A villager who stands around, and turns to the hero and talks when she is near.</summary>
internal sealed class VillagerAnimator
{
    private readonly FigureAnimations animations;
    private readonly float talksWithinTiles;
    private SeenSide side;

    /// <param name="mark">Who it is.</param>
    /// <param name="ground">The point on the ground between the feet, in tiles.</param>
    /// <param name="animations">The animations.</param>
    /// <param name="look">When villagers talk.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public VillagerAnimator(string mark, Vector2 ground, FigureAnimations animations, VillagersLook look, int stepsPerSecond)
    {
        Mark = mark;
        Ground = ground;
        this.animations = animations;
        talksWithinTiles = look.TalksWithinTiles;
        Player = new AnimationPlayer(animations.Sheet, animations.GetName(FigureMotion.Stand, side), stepsPerSecond);
    }

    /// <summary>Gets who it is, which is the mark of the tile.</summary>
    public string Mark { get; }

    /// <summary>Gets the point on the ground between the feet, in tiles.</summary>
    public Vector2 Ground { get; }

    /// <summary>Gets the player, which knows the picture that shows.</summary>
    public AnimationPlayer Player { get; }

    /// <summary>Gets whether the hero is near enough.</summary>
    public bool IsTalking { get; private set; }

    /// <summary>Goes on by one step.</summary>
    /// <param name="hero">Where the hero stands.</param>
    public void Step(Vector2 hero)
    {
        Vector2 way = hero - Ground;
        bool isNear = way != Vector2.Zero && way.Length() <= talksWithinTiles;

        if (isNear)
        {
            side = SeenSide.From(way, side).NearestMain;
        }

        string name = animations.GetName(isNear ? FigureMotion.Talk : FigureMotion.Stand, side);

        if (isNear == IsTalking)
        {
            Player.ContinueAs(name);
        }
        else
        {
            Player.Play(name);
        }

        IsTalking = isNear;
        Player.Step();
    }
}
