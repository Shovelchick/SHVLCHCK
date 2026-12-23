using System.Diagnostics.CodeAnalysis;

namespace Shvlchck.Engine;

/// <summary>Tells a game that is being made from one that was exported for players.</summary>
internal static class DevelopmentOptions
{
    /// <summary>build/Shvlchck.Game.targets turns this off in an exported game.</summary>
    private const string SwitchName = "Shvlchck.DevelopmentOptions";

    /// <summary>
    /// False in an exported game. The compiler knows that already, so everything that only development needs is not even in the
    /// program.
    /// </summary>
    [FeatureSwitchDefinition(SwitchName)]
    public static bool AreIncluded => !AppContext.TryGetSwitch(SwitchName, out bool isIncluded) || isIncluded;
}
