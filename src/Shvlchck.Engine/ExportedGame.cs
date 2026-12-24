using System.Reflection;
using Shvlchck.Core;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Plays an exported game. Its players have no console, so every problem is shown in a message.</summary>
/// <param name="showError">Shows a title and a text. It returns false when the system cannot do that.</param>
internal sealed class ExportedGame(Func<string, string, bool> showError)
{
    public ExportedGame()
        : this(SystemDesktop.ShowError)
    {
    }

    /// <summary>Opens the data inside the program and plays.</summary>
    /// <param name="program">The game's program.</param>
    /// <param name="play">Runs the game until the player closes it.</param>
    /// <returns>The exit code.</returns>
    public int Run(Assembly program, Action<GameData> play)
    {
        // Until the data is open, the name of the program is the only one there is.
        string title = Path.GetFileNameWithoutExtension(Environment.ProcessPath) ?? "Game";

        try
        {
            using GameData data = GameData.Open(program);
            title = data.ReadGameFile().Title;
            play(data);
            return GameExitCode.Success;
        }
        catch (Exception exception)
        {
            // This is the outermost code of the program. Without the message, the game would just disappear.
            string message = PlayerMessage.Describe(title, exception, OperatingSystem.IsMacOS());
            Console.Error.WriteLine(message);
            showError(title, message);
            return exception is ShvlchckException ? GameExitCode.Failed : GameExitCode.GameCrashed;
        }
    }
}
