using System.Numerics;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>What the hero does.</summary>
internal enum HeroAction
{
    /// <summary>She stands or walks, as the player steers.</summary>
    Walk,
    Swing,
    Roll,

    /// <summary>Something hit her, and the player cannot steer her.</summary>
    Hurt,

    /// <summary>She lies on the ground after the last hit.</summary>
    Beaten,
}

/// <summary>The parts of an action, for whoever shows it.</summary>
internal enum ActionPart
{
    /// <summary>What comes before it does something, such as the wind-up of a swing.</summary>
    Before,

    /// <summary>What it is there for. During this part of a swing the blade hits.</summary>
    Main,

    /// <summary>What comes after it.</summary>
    After,
}

/// <summary>Where the hero is in an action.</summary>
/// <param name="Action">The action.</param>
/// <param name="Number">How many actions there were, so that the next one is another one even when it is of the same kind.</param>
/// <param name="Part">The part of the action.</param>
/// <param name="Progress">How much of this part is over, from 0 up to but not including 1.</param>
internal readonly record struct ActionMoment(HeroAction Action, int Number, ActionPart Part, float Progress);

/// <summary>What the player wants in one step.</summary>
/// <param name="Steering">Where to go. Each part is from -1 to 1, and Y points up.</param>
/// <param name="IsSlow">Whether the key for walking slowly is held down.</param>
/// <param name="IsSwingPressed">Whether the button for swinging went down in this step.</param>
/// <param name="IsRollPressed">Whether the button for rolling went down in this step.</param>
internal readonly record struct HeroInput(Vector2 Steering, bool IsSlow = false, bool IsSwingPressed = false, bool IsRollPressed = false);

/// <summary>What an attack did to the hero.</summary>
internal enum AttackResult
{
    /// <summary>She is safe for a moment after a hit, or already beaten.</summary>
    Nothing,

    /// <summary>She rolled out of its way.</summary>
    Dodged,
    Hurt,
}
