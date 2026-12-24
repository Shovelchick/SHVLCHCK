using Shvlchck.Core;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Games.Breakout;

/// <summary>Says what is going on in the game, for the run command and whoever cannot see the picture.</summary>
internal static class StateReport
{
    public static void Write(GameState state, GameFlow flow)
    {
        state.Add("screen", flow.Screen);

        if (flow.Menu is Menu menu)
        {
            state.Add("selectedMenuItem", menu.SelectedAction);
        }

        WriteMatch(state.AddGroup("match"), flow.Match);
        WriteRecords(state, flow.Records);
    }

    private static void WriteMatch(GameState state, Match match)
    {
        state.Add("phase", match.Phase);
        state.Add("level", match.LevelIndex + 1);
        state.Add("score", match.Score);
        state.Add("lives", match.Lives);
        state.Add("bricksLeft", match.Court.BricksLeft);
        state.Add("paddleX", match.Court.Paddle.X);

        GameState ball = state.AddGroup("ball");
        ball.Add("position", match.Court.Ball.Position);
        ball.Add("direction", match.Court.Ball.Direction);
        ball.Add("speed", match.Court.Ball.Speed);
    }

    private static void WriteRecords(GameState state, PlayerRecords records)
    {
        GameState settings = state.AddGroup("settings");
        settings.Add("musicVolume", records.Settings.MusicVolume);
        settings.Add("effectsVolume", records.Settings.EffectsVolume);
        settings.Add("isFullScreen", records.Settings.IsFullScreen);

        state.AddList("highScores", records.HighScores, (group, highScore) =>
        {
            group.Add("score", highScore.Score);
            group.Add("level", highScore.Level);
        });
    }
}
