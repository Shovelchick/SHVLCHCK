using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>
/// One of the 16 sides that the hero is drawn from. She walks to four of them and to the diagonals between them, and the others make
/// turning smooth. The art program in <c>art</c> has the same sides with the same names.
/// </summary>
/// <param name="Index">Which one it is, from 0 to 15. 0 is down, 4 right, 8 up and 12 left.</param>
internal readonly record struct SeenSide(int Index)
{
    /// <summary>How many there are.</summary>
    public const int Count = 16;

    private const int StepsPerMainSide = 4;

    private static readonly string[] MainNames = ["down", "right", "up", "left"];

    /// <summary>Gets down, right, up and left.</summary>
    public static IReadOnlyList<SeenSide> Main { get; } = [.. MainNames.Select((_, main) => new SeenSide(main * StepsPerMainSide))];

    /// <summary>Gets all of them.</summary>
    public static IReadOnlyList<SeenSide> All { get; } = [.. Enumerable.Range(0, Count).Select(index => new SeenSide(index))];

    /// <summary>Gets the end of the name of an animation, such as <c>down</c>, or <c>down-1</c> for one step from there to the right.</summary>
    public string Name
    {
        get
        {
            int steps = Index % StepsPerMainSide;
            string main = MainNames[Index / StepsPerMainSide];
            return steps == 0 ? main : $"{main}-{steps}";
        }
    }

    /// <summary>Gets the nearest one of the four main sides. Exactly between two of them it is down or up.</summary>
    public SeenSide NearestMain
    {
        get
        {
            int main = Index / StepsPerMainSide;
            int steps = Index % StepsPerMainSide;
            bool isUpOrDown = main % 2 == 0;
            bool isNearerToNext = steps > StepsPerMainSide / 2 || (steps == StepsPerMainSide / 2 && !isUpOrDown);
            return new SeenSide((isNearerToNext ? main + 1 : main) * StepsPerMainSide % Count);
        }
    }

    /// <summary>Gets the way over the ground that she goes, one tile long. Y points up.</summary>
    public Vector2 Way
    {
        get
        {
            (float sin, float cos) = MathF.SinCos(Index * MathF.Tau / Count);
            return new Vector2(sin, -cos);
        }
    }

    /// <summary>Gives the side that shows somebody who looks to one of the four sides.</summary>
    public static SeenSide From(Facing facing)
    {
        return facing switch
        {
            Facing.Right => new SeenSide(StepsPerMainSide),
            Facing.Up => new SeenSide(2 * StepsPerMainSide),
            Facing.Left => new SeenSide(3 * StepsPerMainSide),
            _ => new SeenSide(0),
        };
    }

    /// <summary>Gives the side for a way over the ground.</summary>
    /// <param name="way">The way. Y points up. It must not be zero.</param>
    /// <param name="current">The side until now. It stays when the way is hardly nearer to another one, so a stick cannot make it flicker.</param>
    public static SeenSide From(Vector2 way, SeenSide current)
    {
        const float SidesToLeave = 0.65f;
        float place = MathF.Atan2(way.X, -way.Y) / MathF.Tau * Count;
        float fromCurrent = place - current.Index;
        fromCurrent -= MathF.Round(fromCurrent / Count) * Count;
        return MathF.Abs(fromCurrent) < SidesToLeave ? current : At(place);
    }

    /// <summary>Gives the side that is nearest to a place on the way around, where every side is 1 long.</summary>
    public static SeenSide At(float place)
    {
        int index = (int)MathF.Round(place) % Count;
        return new SeenSide(index < 0 ? index + Count : index);
    }
}
