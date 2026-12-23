using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the score, the levels and the lives above the field, with simple shapes.</summary>
internal sealed class StatusPainter(LookFile look, Field playingField, PartPainter painter)
{
    private readonly LookSizes sizes = look.Sizes;

    public void Draw(Frame frame, Match match)
    {
        DrawScore(frame, match.Score);
        DrawLevels(frame, match);

        for (int life = 0; life < match.Lives; life++)
        {
            Vector2 place = new(playingField.Right - (sizes.Life / 2f) - (life * sizes.LifeSpacing), playingField.StatusY);
            painter.Draw(frame, look.Parts.Ball, place, new Vector2(sizes.Life), look.Colors.Ball, DrawLayer.Status);
        }
    }

    private void DrawScore(Frame frame, int score)
    {
        for (int index = 0; index < sizes.DigitCount; index++)
        {
            Vector2 center = new(playingField.Left + (sizes.DigitWidth / 2f) + (index * sizes.DigitSpacing), playingField.StatusY);
            DrawDigit(frame, DigitShape.GetBars(score, sizes.DigitCount - 1 - index), center);
        }
    }

    private void DrawDigit(Frame frame, DigitBars bars, Vector2 center)
    {
        float sideX = (sizes.DigitWidth - sizes.DigitThickness) / 2f;
        float endY = (sizes.DigitHeight - sizes.DigitThickness) / 2f;
        Vector2 level = new(sizes.DigitWidth, sizes.DigitThickness);
        Vector2 upright = new(sizes.DigitThickness, (sizes.DigitHeight + sizes.DigitThickness) / 2f);

        DrawBar(frame, bars, DigitBars.Top, center + new Vector2(0f, endY), level);
        DrawBar(frame, bars, DigitBars.Middle, center, level);
        DrawBar(frame, bars, DigitBars.Bottom, center - new Vector2(0f, endY), level);
        DrawBar(frame, bars, DigitBars.TopLeft, center + new Vector2(-sideX, endY / 2f), upright);
        DrawBar(frame, bars, DigitBars.TopRight, center + new Vector2(sideX, endY / 2f), upright);
        DrawBar(frame, bars, DigitBars.BottomLeft, center + new Vector2(-sideX, -endY / 2f), upright);
        DrawBar(frame, bars, DigitBars.BottomRight, center + new Vector2(sideX, -endY / 2f), upright);
    }

    private void DrawBar(Frame frame, DigitBars bars, DigitBars bar, Vector2 center, Vector2 size)
    {
        if ((bars & bar) != 0)
        {
            painter.Draw(frame, look.Parts.Plain, center, size, look.Colors.Score, DrawLayer.Status);
        }
    }

    /// <summary>One square for each level. It is bright from the moment the level starts.</summary>
    private void DrawLevels(Frame frame, Match match)
    {
        float firstX = -(match.LevelCount - 1) * sizes.LevelSpacing / 2f;

        for (int index = 0; index < match.LevelCount; index++)
        {
            Color color = index <= match.LevelIndex ? look.Colors.Score : look.Colors.LevelsLeft;
            Vector2 place = new(firstX + (index * sizes.LevelSpacing), playingField.StatusY);
            painter.Draw(frame, look.Parts.Plain, place, new Vector2(sizes.Level), color, DrawLayer.Status);
        }
    }
}
