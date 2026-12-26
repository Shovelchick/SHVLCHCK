using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the menu that is on the screen, with the points and high scores of Breakout.</summary>
internal sealed class FlowPainter(MenusFile file, MenuPainter painter)
{
    private readonly float middleX = file.Style.DesignWidth / 2f;

    public void Draw(Frame frame, GameFlow flow)
    {
        if (flow.Menu is not Menu<MenuAction> menu)
        {
            return;
        }

        painter.Draw(frame, menu, GetNote(menu.Screen, flow));

        if (menu.Screen is BreakoutScreen { HighScoresTop: float top })
        {
            DrawHighScores(frame, top, flow);
        }

        painter.DrawProblem(frame, flow.Records.Problem, file.PlayerFiles);
    }

    private string? GetNote(MenuScreen<MenuAction> screen, GameFlow flow)
    {
        bool isResult = flow.Screen is GameScreen.GameLost or GameScreen.GameWon;
        string? note = isResult && flow.NewHighScorePlace is not null ? file.NewHighScore : screen.Note;
        return note?.Replace("{score}", flow.Match.Score.ToString());
    }

    private void DrawHighScores(Frame frame, float top, GameFlow flow)
    {
        HighScoreStyle list = file.HighScores;
        painter.Write(frame, list.Heading, list.HeadingStyle, middleX, top);
        float rowTop = top + list.HeadingStyle.LineHeight;

        if (flow.Records.HighScores.Count == 0)
        {
            painter.Write(frame, list.Empty, list.RowStyle, middleX, rowTop);
        }

        foreach ((int index, HighScore score) in flow.Records.HighScores.Index())
        {
            TextStyle rowStyle = index == flow.NewHighScorePlace ? list.RowStyle with { Color = list.NewColor } : list.RowStyle;
            string place = list.Place.Replace("{place}", (index + 1).ToString());
            string level = list.Level.Replace("{level}", score.Level.ToString());

            painter.Write(frame, place, rowStyle, middleX + list.PlaceRight, rowTop, TextAlignment.Right);
            painter.Write(frame, score.Score.ToString(), rowStyle, middleX + list.ScoreRight, rowTop, TextAlignment.Right);
            painter.Write(frame, level, rowStyle, middleX + list.LevelLeft, rowTop, TextAlignment.Left);
            rowTop += list.RowStyle.LineHeight;
        }
    }
}
