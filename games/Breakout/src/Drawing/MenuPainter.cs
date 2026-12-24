using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the menus on top of the game. What is drawn later covers what was drawn before.</summary>
internal sealed class MenuPainter(MenusFile file, MenuLayout layout, Font font, PartPainter painter, PicturePart plain)
{
    private readonly MenuStyle style = file.Style;

    public void Draw(Frame frame, GameFlow flow)
    {
        if (flow.Menu is not Menu menu)
        {
            return;
        }

        MenuScreen screen = menu.Screen;
        Canvas canvas = new(frame, layout.Fit(frame.ScreenSize));
        painter.DrawOnScreen(
            frame, plain, new Vector2(frame.ScreenSize.Width, frame.ScreenSize.Height) / 2f,
            new Vector2(frame.ScreenSize.Width, frame.ScreenSize.Height), style.Shade);
        Write(canvas, screen.Heading, style.Heading, layout.MiddleX, screen.HeadingTop);

        if (GetNote(screen, flow) is string note)
        {
            Write(canvas, note, style.Note, layout.MiddleX, screen.NoteTop);
        }

        for (int index = 0; index < screen.Items.Count; index++)
        {
            DrawItem(canvas, screen.Items[index], layout.GetRow(screen, index), index == menu.SelectedIndex, flow.Records.Settings);
        }

        if (screen.HighScoresTop is float top)
        {
            DrawHighScores(canvas, top, flow);
        }

        DrawProblem(canvas, flow.Records.Problem);
    }

    private string? GetNote(MenuScreen screen, GameFlow flow)
    {
        bool isResult = flow.Screen is GameScreen.GameLost or GameScreen.GameWon;
        string? note = isResult && flow.NewHighScorePlace is not null ? file.Texts.NewHighScore : screen.Note;
        return note?.Replace("{score}", flow.Match.Score.ToString());
    }

    private void DrawItem(Canvas canvas, MenuItem item, MenuBox row, bool isSelected, SettingsFile settings)
    {
        TextStyle textStyle = isSelected ? style.Item with { Color = style.SelectedColor } : style.Item;

        if (isSelected)
        {
            DrawBox(canvas, row, style.SelectedRowColor);
        }

        float top = row.Center.Y - (style.Item.LineHeight / 2f);

        if (GetValue(item.Action, settings) is not string value)
        {
            Write(canvas, item.Text, textStyle, row.Center.X, top);
            return;
        }

        Write(canvas, item.Text, textStyle, row.Left + style.RowMargin, top, TextAlignment.Left);
        Write(canvas, value, textStyle, row.Right - style.RowMargin, top, TextAlignment.Right);

        if (Menu.IsVolume(item.Action))
        {
            DrawSlider(canvas, layout.GetSlider(row), GetVolume(item.Action, settings) / 100f);
        }
    }

    /// <summary>Gives the text at the right end of a line, or null for a line that is not a setting.</summary>
    private string? GetValue(MenuAction action, SettingsFile settings)
    {
        return action switch
        {
            MenuAction.MusicVolume or MenuAction.EffectsVolume => GetVolume(action, settings).ToString(),
            MenuAction.FullScreen => settings.IsFullScreen ? file.Texts.On : file.Texts.Off,
            _ => null,
        };
    }

    private static int GetVolume(MenuAction action, SettingsFile settings)
    {
        return action == MenuAction.MusicVolume ? settings.MusicVolume : settings.EffectsVolume;
    }

    private void DrawSlider(Canvas canvas, MenuBox slider, float fullPart)
    {
        DrawBox(canvas, slider, style.Slider.EmptyColor);
        DrawBox(canvas, slider with { Width = slider.Width * fullPart }, style.Slider.FullColor);
    }

    private void DrawHighScores(Canvas canvas, float top, GameFlow flow)
    {
        HighScoreStyle list = file.HighScores;
        Write(canvas, list.Heading, list.HeadingStyle, layout.MiddleX, top);
        float rowTop = top + list.HeadingStyle.LineHeight;

        if (flow.Records.HighScores.Count == 0)
        {
            Write(canvas, list.Empty, list.RowStyle, layout.MiddleX, rowTop);
        }

        foreach ((int index, HighScore score) in flow.Records.HighScores.Index())
        {
            TextStyle rowStyle = index == flow.NewHighScorePlace ? list.RowStyle with { Color = list.NewColor } : list.RowStyle;
            string place = list.Place.Replace("{place}", (index + 1).ToString());
            string level = list.Level.Replace("{level}", score.Level.ToString());

            Write(canvas, place, rowStyle, layout.MiddleX + list.PlaceRight, rowTop, TextAlignment.Right);
            Write(canvas, score.Score.ToString(), rowStyle, layout.MiddleX + list.ScoreRight, rowTop, TextAlignment.Right);
            Write(canvas, level, rowStyle, layout.MiddleX + list.LevelLeft, rowTop, TextAlignment.Left);
            rowTop += list.RowStyle.LineHeight;
        }
    }

    private void DrawProblem(Canvas canvas, PlayerFileProblem problem)
    {
        if (problem != PlayerFileProblem.None)
        {
            string text = problem == PlayerFileProblem.Unreadable ? file.Texts.FilesUnreadable : file.Texts.FilesNotSaved;
            Write(canvas, text, file.Texts.ProblemStyle, layout.MiddleX, file.Texts.ProblemTop);
        }
    }

    private void Write(
        Canvas canvas, string content, TextStyle textStyle, float x, float top, TextAlignment alignment = TextAlignment.Center)
    {
        canvas.Frame.DrawOnScreen(new Text(font, content)
        {
            Position = new Vector3(canvas.Fit.ToScreen(new Vector2(x, top)), 0f),
            LineHeight = textStyle.LineHeight * canvas.Fit.Scale,
            Color = textStyle.Color,
            Alignment = alignment,
        });
    }

    private void DrawBox(Canvas canvas, MenuBox box, Color color)
    {
        Vector2 size = new Vector2(box.Width, box.Height) * canvas.Fit.Scale;
        painter.DrawOnScreen(canvas.Frame, plain, canvas.Fit.ToScreen(box.Center), size, color);
    }

    /// <summary>The picture to draw on, and where the menus are on it.</summary>
    private readonly record struct Canvas(Frame Frame, MenuFit Fit);
}
