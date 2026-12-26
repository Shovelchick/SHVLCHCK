using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>The bird. It sits on its tile, flies up in circles when the hero comes near, and lands again when she is gone.</summary>
internal sealed class HoneyguideAnimator
{
    private readonly FigureAnimations animations;
    private readonly HoneyguideLook look;
    private readonly Vector2 home;
    private readonly int stepsPerSecond;
    private readonly SideTurn turn;

    /// <summary>How far it has risen, from 0 on the ground to 1 in its circle.</summary>
    private float risen;

    /// <summary>How much of a round it has flown.</summary>
    private float round;

    /// <param name="home">Where it sits, in tiles.</param>
    /// <param name="animations">Its animations.</param>
    /// <param name="look">How it flies.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public HoneyguideAnimator(Vector2 home, FigureAnimations animations, HoneyguideLook look, int stepsPerSecond)
    {
        this.home = home;
        this.animations = animations;
        this.look = look;
        this.stepsPerSecond = stepsPerSecond;
        turn = new SideTurn(new SeenSide(0), look.SecondsToTurnAround, stepsPerSecond);
        Place = PreviousPlace = new BirdPlace(home, 0f);
        Player = new AnimationPlayer(animations.Sheet, animations.GetName(FigureMotion.Perch, turn.Shown), stepsPerSecond);
    }

    /// <summary>Gets where it is.</summary>
    public BirdPlace Place { get; private set; }

    /// <summary>Gets where it was one step before.</summary>
    public BirdPlace PreviousPlace { get; private set; }

    /// <summary>Gets whether it is in the air.</summary>
    public bool IsFlying => risen > 0f;

    /// <summary>Gets the player, which knows the picture that shows.</summary>
    public AnimationPlayer Player { get; }

    /// <summary>Goes on by one step.</summary>
    /// <param name="hero">Where the hero stands.</param>
    public void Step(Vector2 hero)
    {
        bool wasFlying = IsFlying;
        bool isHeroNear = Vector2.Distance(hero, home) <= look.FliesWithinTiles;
        float share = 1f / (look.SecondsToRise * stepsPerSecond);
        risen = Math.Clamp(risen + (isHeroNear ? share : -share), 0f, 1f);
        round = IsFlying ? (round + (1f / (look.SecondsOfRound * stepsPerSecond))) % 1f : round;
        PreviousPlace = Place;
        Place = FindPlace();

        Vector2 way = Place.Ground - PreviousPlace.Ground;
        turn.StepTo(way == Vector2.Zero ? turn.Wanted : SeenSide.From(way, turn.Wanted));
        string name = animations.GetName(IsFlying ? FigureMotion.Fly : FigureMotion.Perch, turn.Shown);

        if (wasFlying == IsFlying)
        {
            Player.ContinueAs(name);
        }
        else
        {
            Player.Play(name);
        }

        Player.Step();
    }

    private BirdPlace FindPlace()
    {
        // It begins and ends slowly.
        float height = risen * risen * (3f - (2f * risen));
        (float sin, float cos) = MathF.SinCos(round * MathF.Tau);
        return new BirdPlace(home + (new Vector2(cos, sin) * (look.TilesOfCircle * height)), look.TilesUp * height);
    }
}

/// <summary>Where a bird is.</summary>
/// <param name="Ground">The point on the ground below it, in tiles.</param>
/// <param name="Height">How high it is above that, in tiles.</param>
internal readonly record struct BirdPlace(Vector2 Ground, float Height)
{
    public static BirdPlace Lerp(BirdPlace from, BirdPlace to, float share)
    {
        return new BirdPlace(Vector2.Lerp(from.Ground, to.Ground, share), float.Lerp(from.Height, to.Height, share));
    }
}
