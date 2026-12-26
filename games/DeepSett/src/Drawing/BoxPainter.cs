using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Shows what decides where everybody can walk and who hits whom, for whoever makes the game.</summary>
/// <param name="look">The colors.</param>
/// <param name="rules">The numbers of the fight, which say how large everything is.</param>
/// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
/// <param name="rectangles">What draws the boxes.</param>
internal sealed class BoxPainter(BoxesLook look, RunRules rules, int pixelsPerTile, PlainRectangles rectangles)
{
    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="visible">The tiles that the picture shows.</param>
    /// <param name="run">Who is where.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void Draw(Frame frame, TileRange visible, AreaRun run, float blend)
    {
        DrawSolidTiles(frame, visible, run.Area);
        DrawSwing(frame, run.Hero, GetPlace(run.Hero.Walker, blend) - run.Hero.Walker.Feet);
        Fill(frame, GroundBox.At(GetPlace(run.Hero.Walker, blend), rules.Walk.Box), run.Hero.CanBeHurt ? look.Hero : look.SafeHero);

        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            DrawEnemy(frame, run.Enemies.All[index], blend);
        }

        for (int index = 0; index < run.Spits.All.Count; index++)
        {
            Fill(frame, run.Spits.GetBox(run.Spits.All[index]), look.Attack);
        }
    }

    private static Vector2 GetPlace(Walker walker, float blend)
    {
        return Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend);
    }

    private void DrawSolidTiles(Frame frame, TileRange visible, Area area)
    {
        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                if (area.Map.Contains(column, row) && area.Map.GetShape(column, row) == TileShape.Solid)
                {
                    rectangles.Fill(frame, new Vector2(column, row), Vector2.One, look.Solid, DrawLayer.Boxes);
                }
            }
        }
    }

    private void DrawEnemy(Frame frame, Enemy enemy, float blend)
    {
        CommonEnemyRules common = rules.Enemies.GetCommon(enemy.Kind);
        GroundBox box = GroundBox.At(GetPlace(enemy.Walker, blend), common.Walk.Box);
        bool isHurting = enemy.State == EnemyState.Attacking;
        Fill(frame, isHurting ? box.Grow(common.Attack.TilesOfReach) : box, isHurting ? look.Attack : look.Enemy);
    }

    /// <summary>Draws the round area as rows that are one pixel high.</summary>
    private void DrawSwing(Frame frame, Hero hero, Vector2 shift)
    {
        SwingArea swing = hero.SwingArea;
        Color color = hero.IsBladeHitting ? look.HittingSwing : look.Swing;
        float rowHeight = 1f / pixelsPerTile;
        int rows = (int)MathF.Ceiling(swing.Reach * pixelsPerTile);

        for (int row = -rows; row < rows; row++)
        {
            float up = (row + 0.5f) * rowHeight;

            if (MathF.Abs(up) >= swing.Reach || (swing.Ahead.Y != 0f && up * swing.Ahead.Y < -swing.Behind))
            {
                continue;
            }

            float halfWidth = MathF.Sqrt((swing.Reach * swing.Reach) - (up * up));
            float left = swing.Ahead.X > 0f ? -MathF.Min(swing.Behind, halfWidth) : -halfWidth;
            float right = swing.Ahead.X < 0f ? MathF.Min(swing.Behind, halfWidth) : halfWidth;
            Vector2 lowerLeft = swing.Middle + shift + new Vector2(left, row * rowHeight);
            rectangles.Fill(frame, lowerLeft, new Vector2(right - left, rowHeight), color, DrawLayer.Boxes);
        }
    }

    private void Fill(Frame frame, in GroundBox box, Color color)
    {
        rectangles.Fill(frame, box.LowerLeft, box.Size, color, DrawLayer.Boxes);
    }
}
