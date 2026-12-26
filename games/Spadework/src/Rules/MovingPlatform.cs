using System.Numerics;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Rules;

/// <summary>Where a platform begins, and how it moves.</summary>
/// <param name="UpperLeft">Its upper left corner at the start, in tiles.</param>
/// <param name="TilesWide">Its width.</param>
/// <param name="Way">The way from the start to the other end, in tiles.</param>
/// <param name="SecondsOneWay">How long the way takes.</param>
/// <param name="SecondsWaiting">How long it rests at each end.</param>
internal sealed record PlatformRoute(Vector2 UpperLeft, int TilesWide, Vector2 Way, float SecondsOneWay, float SecondsWaiting);

/// <summary>A platform that goes to and fro, and carries who stands on it.</summary>
internal sealed class MovingPlatform
{
    private readonly PlatformRoute route;
    private readonly int stepsOneWay;
    private readonly int stepsWaiting;
    private int stepInRound;

    /// <param name="route">Where it goes.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public MovingPlatform(PlatformRoute route, int stepsPerSecond)
    {
        this.route = route;
        stepsOneWay = Math.Max(1, (int)MathF.Round(route.SecondsOneWay * stepsPerSecond));
        stepsWaiting = (int)MathF.Round(route.SecondsWaiting * stepsPerSecond);
        Ledge = new MovingLedge(route.UpperLeft, route.TilesWide);
    }

    /// <summary>Gets what holds the hero.</summary>
    public MovingLedge Ledge { get; }

    /// <summary>Gets how many tiles wide it is.</summary>
    public int TilesWide => route.TilesWide;

    /// <summary>Goes on by one step, before the hero does.</summary>
    public void Step()
    {
        // The place follows from the step alone, so nothing adds up over a long time.
        stepInRound = (stepInRound + 1) % (2 * (stepsWaiting + stepsOneWay));
        Ledge.MoveTo(route.UpperLeft + (route.Way * GetShareOfWay()));
    }

    /// <summary>It waits at the start, goes to the other end, waits there and comes back.</summary>
    private float GetShareOfWay()
    {
        int half = stepsWaiting + stepsOneWay;
        bool isComingBack = stepInRound >= half;
        float share = Math.Clamp((float)((stepInRound % half) - stepsWaiting) / stepsOneWay, 0f, 1f);

        // It starts and stops softly.
        float softShare = share * share * (3f - (2f * share));
        return isComingBack ? 1f - softShare : softShare;
    }
}
