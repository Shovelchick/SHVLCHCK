using Shvlchck.Games.DeepSett.Fighting;

namespace Shvlchck.Games.DeepSett.Animating;

/// <summary>The names of the hero's movements. In the animation files, the side comes after them, such as <c>run-down</c>.</summary>
internal static class HeroMotion
{
    public const string Stand = "stand";
    public const string Turn = "turn";
    public const string Swing = "swing";
    public const string Roll = "roll";
    public const string Dig = "dig";
    public const string Hurt = "hurt";
    public const string Beaten = "beaten";

    /// <summary>The moment of a swing at which the streak of the blade begins.</summary>
    public const string SwingMoment = "swing";

    /// <summary>The first picture of a swing without the streak of the blade.</summary>
    public const string SwingOverMoment = "swing-over";

    /// <summary>The moment of a roll at which she stands on her feet again.</summary>
    public const string FootDownMoment = "foot-down";

    public static Gait Walk { get; } = new(
        "walk", "start-walking", ["stop-walking-1", "stop-walking-2", "stop-walking-3", "stop-walking-4"]);

    public static Gait Run { get; } = new("run", "start", ["stop-1", "stop-2", "stop-3", "stop-4"]);

    /// <summary>Gets the movements that are drawn only from the four main sides.</summary>
    public static IReadOnlyList<string> SeenFromFourSides { get; } = [Stand, Swing, Roll, Dig, Hurt, Beaten];

    /// <summary>Gets the movements that are drawn from all 16 sides, because she turns during them.</summary>
    public static IReadOnlyList<string> SeenFromAllSides { get; } =
        [Turn, Walk.Name, Walk.Start, .. Walk.Stops, Run.Name, Run.Start, .. Run.Stops];

    /// <summary>Gets the movements that she can do without being on her way anywhere. They have pictures of their own size.</summary>
    public static IReadOnlyList<string> Actions { get; } = [Swing, Roll, Dig, Hurt, Beaten];

    /// <summary>Gives the movement that shows an action. Walking has many, so it is not one of them.</summary>
    public static string Of(HeroAction action)
    {
        return action switch
        {
            HeroAction.Swing => Swing,
            HeroAction.Roll => Roll,
            HeroAction.Hurt => Hurt,
            HeroAction.Beaten => Beaten,
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Only an action has a movement of its own."),
        };
    }
}

/// <summary>A way of going, such as running.</summary>
/// <param name="Name">The movement that repeats. The right foot touches the ground at its start, and the left one in its middle.</param>
/// <param name="Start">The movement from standing. It leads into the middle of the one that repeats.</param>
/// <param name="Stops">
/// The movements that end in standing. The first one goes on from the start of the one that repeats, and the others from places that
/// are evenly spread over it, so that she can stop with any foot in front.
/// </param>
internal sealed record Gait(string Name, string Start, IReadOnlyList<string> Stops)
{
    /// <summary>Says which of the stops a movement is, or gives -1 when it is none.</summary>
    public int FindStop(string motion)
    {
        for (int stop = 0; stop < Stops.Count; stop++)
        {
            if (Stops[stop] == motion)
            {
                return stop;
            }
        }

        return -1;
    }
}
