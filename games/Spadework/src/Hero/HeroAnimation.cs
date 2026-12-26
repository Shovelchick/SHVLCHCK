using Shvlchck.Games.Spadework.Animation;

namespace Shvlchck.Games.Spadework.Hero;

/// <summary>The names of the hero's animations that the game chooses from.</summary>
internal static class HeroAnimation
{
    public const string Stand = "stand";
    public const string StartWalking = "start-walking";
    public const string Walk = "walk";
    public const string Start = "start";
    public const string Run = "run";
    public const string StopWithNearFoot = "stop-near";
    public const string StopWithFarFoot = "stop-far";
    public const string Turn = "turn";
    public const string TurnToRun = "turn-starting";
    public const string TurnWhileRunning = "turn-running";
    public const string TurnInAir = "turn-in-air";
    public const string TakeOffFromNearFoot = "take-off";
    public const string TakeOffFromFarFoot = "take-off-far";
    public const string Rise = "rise";
    public const string Top = "top";
    public const string StepOff = "step-off";
    public const string Fall = "fall";
    public const string Land = "land";
    public const string LandRunning = "land-running";
    public const string DigInFront = "dig-front";
    public const string DigBelow = "dig-below";
    public const string Hurt = "hurt";

    private static readonly string[] Names =
    [
        Stand, StartWalking, Walk, Start, Run, StopWithNearFoot, StopWithFarFoot, Turn, TurnToRun, TurnWhileRunning, TurnInAir,
        TakeOffFromNearFoot, TakeOffFromFarFoot, Rise, Top, StepOff, Fall, Land, LandRunning,
        DigInFront, DigBelow, Hurt,
    ];

    /// <summary>Finds an animation that the game needs and that is not there.</summary>
    /// <returns>What is wrong and how to correct it, or null.</returns>
    public static string? FindMistake(AnimationSet animations)
    {
        return Names.FirstOrDefault(name => !animations.Contains(name)) is string missing
            ? $"The hero needs an animation '{missing}'. She needs all of these: {string.Join(", ", Names)}."
            : null;
    }
}

/// <summary>The names of moments in the hero's animations that decide what fits together.</summary>
internal static class HeroMoment
{
    /// <summary>A foot touches the ground.</summary>
    public const string FootDown = "foot-down";

    /// <summary>The foot closer to the viewer is in front from here on.</summary>
    public const string NearFootLeads = "near-foot-leads";

    /// <summary>The foot farther from the viewer is in front from here on.</summary>
    public const string FarFootLeads = "far-foot-leads";

    /// <summary>She faces the viewer, in the middle of turning around.</summary>
    public const string Front = "front";

    /// <summary>The blade hits the earth. The rules for digging must have the same time.</summary>
    public const string Dig = "dig";

    /// <summary>The hardest part of stopping or landing is over.</summary>
    public const string Settling = "settling";
}
