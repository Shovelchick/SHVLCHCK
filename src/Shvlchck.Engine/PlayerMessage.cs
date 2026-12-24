using Shvlchck.Core;
using Shvlchck.Core.Data;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>Explains to a player why a game cannot go on. The messages of errors are for the people who make games.</summary>
internal static class PlayerMessage
{
    /// <param name="title">The name of the game.</param>
    /// <param name="problem">What ended the game.</param>
    /// <param name="isMac">Whether the game runs on macOS.</param>
    /// <returns>What happened, what the player can do, and the error for the people who made the game.</returns>
    public static string Describe(string title, Exception problem, bool isMac)
    {
        string advice = (problem as ShvlchckException)?.Code switch
        {
            GraphicsErrorCodes.NoSuitableGraphicsCard => isMac
                ? $"{title} cannot start, because it needs graphics that support Metal. Update macOS, then start {title} again."
                : $"{title} cannot start, because it needs a graphics card that supports Direct3D 12. Install the newest driver "
                    + $"for your graphics card, then start {title} again.",
            DataErrorCodes.DamagedPack =>
                $"{title} cannot start, because its file is damaged. Download {title} again.",
            _ => $"{title} had to stop because of a problem. Start it again. If this keeps happening, tell the people who made "
                + $"{title}, and send them the text below.",
        };

        string details = problem is ShvlchckException ? problem.Message : $"{problem.GetType().Name}: {problem.Message}";
        return $"{advice}\n\n{details}";
    }
}
