using Shvlchck.Engine;
using Shvlchck.Games.Spadework;

namespace Shvlchck.Spadework.Tests;

/// <summary>What many tests do before they can test something.</summary>
internal static class GameSteps
{
    /// <summary>
    /// Goes from the title screen into the level that the list of levels stands on, which for a new player is the first one.
    /// The level has not moved yet. It takes three steps.
    /// </summary>
    public static void EnterFirstLevel(this HeadlessGame<SpadeworkGame> game)
    {
        game.Play("hold menu-select for 1 step\nwait 1 step\nhold menu-select for 1 step");
        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
    }
}
