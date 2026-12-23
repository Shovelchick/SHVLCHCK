using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Breakout.Drawing;

/// <summary>Draws the score, the levels and the lives above the field, with simple shapes.</summary>
internal sealed class StatusPainter(LookFile look, PartPainter painter)
{
    private const float MiddleY = 8.25f;
    private const int DigitCount = 6;
    private const float DigitWidth = 0.55f;
    private const float DigitHeight = 1f;
    private const float DigitSpacing = 0.85f;
    private const float BarThickness = 0.13f;
    private const float LifeSize = 0.55f;
    private const float LifeSpacing = 0.75f;
    private const float LevelSize = 0.45f;
    private const float LevelSpacing = 0.75f;

    public void Draw(Frame frame, Match match)
    {
        DrawScore(frame, match.Score);
        DrawLevels(frame, match);

        for (int life = 0; life < match.Lives; life++)
        {
            Vector2 place = new(Field.Right - (LifeSize / 2f) - (life * LifeSpacing), MiddleY);
            painter.Draw(frame, look.Parts.Ball, place, new Vector2(LifeSize), look.Colors.Ball, DrawLayer.Status);
        }
    }

    private void DrawScore(Frame frame, int score)
    {
        for (int index = 0; index < DigitCount; index++)
        {
            Vector2 center = new(Field.Left + (DigitWidth / 2f) + (index * DigitSpacing), MiddleY);
            DrawDigit(frame, DigitShape.GetBars(score, DigitCount - 1 - index), center);
        }
    }

    private void DrawDigit(Frame frame, DigitBars bars, Vector2 center)
    {
        const float SideX = (DigitWidth - BarThickness) / 2f;
        const float EndY = (DigitHeight - BarThickness) / 2f;
        Vector2 level = new(DigitWidth, BarThickness);
        Vector2 upright = new(BarThickness, (DigitHeight + BarThickness) / 2f);

        DrawBar(frame, bars, DigitBars.Top, center + new Vector2(0f, EndY), level);
        DrawBar(frame, bars, DigitBars.Middle, center, level);
        DrawBar(frame, bars, DigitBars.Bottom, center - new Vector2(0f, EndY), level);
        DrawBar(frame, bars, DigitBars.TopLeft, center + new Vector2(-SideX, EndY / 2f), upright);
        DrawBar(frame, bars, DigitBars.TopRight, center + new Vector2(SideX, EndY / 2f), upright);
        DrawBar(frame, bars, DigitBars.BottomLeft, center + new Vector2(-SideX, -EndY / 2f), upright);
        DrawBar(frame, bars, DigitBars.BottomRight, center + new Vector2(SideX, -EndY / 2f), upright);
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
        float firstX = -(match.LevelCount - 1) * LevelSpacing / 2f;

        for (int index = 0; index < match.LevelCount; index++)
        {
            Color color = index <= match.LevelIndex ? look.Colors.Score : look.Colors.LevelsLeft;
            Vector2 place = new(firstX + (index * LevelSpacing), MiddleY);
            painter.Draw(frame, look.Parts.Plain, place, new Vector2(LevelSize), color, DrawLayer.Status);
        }
    }
}
