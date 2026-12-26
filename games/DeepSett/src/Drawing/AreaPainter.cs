using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws an area in a slanted view: the ground from above, and everything that stands on it from the front.</summary>
internal sealed class AreaPainter : IDisposable
{
    private readonly LookFile look;
    private readonly SpriteSheet plainSquare;
    private readonly Dictionary<string, ShapePicture> things;
    private readonly HeroPicture hero;
    private readonly BoxSize box;
    private readonly DrawOrder<StandingThing> standing = new();
    private readonly int mostTilesAround;

    /// <param name="look">The colors and shapes.</param>
    /// <param name="hero">The pictures of the hero.</param>
    /// <param name="box">The box around her feet.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="plainSquare">One white pixel, one unit large.</param>
    /// <param name="graphics">The graphics card.</param>
    public AreaPainter(LookFile look, HeroPicture hero, BoxSize box, int pixelsPerTile, SpriteSheet plainSquare, GraphicsDevice graphics)
    {
        this.look = look;
        this.hero = hero;
        this.box = box;
        this.plainSquare = plainSquare;
        things = look.Things.ToDictionary(thing => thing.Key, thing => new ShapePicture(thing.Value, pixelsPerTile, graphics));
        mostTilesAround = things.Values.Select(picture => picture.TilesAround)
            .Append((int)MathF.Ceiling(look.Wall.TilesHigh))
            .Max();
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="camera">The camera.</param>
    /// <param name="area">The area.</param>
    /// <param name="walker">Where the hero walks.</param>
    /// <param name="animator">What she does.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void Draw(Frame frame, Camera camera, Area area, Walker walker, HeroAnimator animator, float blend)
    {
        TileRange visible = FindVisibleTiles(frame, camera);
        DrawGround(frame, area, visible);

        // Something below the picture can reach up into it.
        ListStandingThings(area, visible.Grow(mostTilesAround));
        Vector2 feet = Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend);
        standing.Add(new StandingThing(ThingKind.Hero, Picture: null, feet), feet.Y);
        standing.Sort();

        for (int index = 0; index < standing.Count; index++)
        {
            if (standing[index].Kind == ThingKind.Hero)
            {
                // The box is where her feet are, so the point between them is in its middle.
                Vector2 ground = standing[index].Feet + new Vector2(0f, box.TilesHigh / 2f);
                hero.Draw(frame, animator.Shown.Motion, animator.Player.GetCellBetweenSteps(blend), ground);
                continue;
            }

            DrawStandingThing(frame, standing[index]);
        }
    }

    /// <summary>Shows what stops the hero, for whoever makes the game.</summary>
    public void DrawBoxes(Frame frame, Camera camera, Area area, Walker walker, float blend)
    {
        TileRange visible = FindVisibleTiles(frame, camera);

        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                if (area.Map.Contains(column, row) && area.Map.GetShape(column, row) == TileShape.Solid)
                {
                    FillRectangle(frame, new Vector2(column, row), Vector2.One, look.Boxes.Solid, DrawLayer.Boxes);
                }
            }
        }

        Vector2 lowerLeft = Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend) - new Vector2(box.TilesWide / 2f, 0f);
        FillRectangle(frame, lowerLeft, new Vector2(box.TilesWide, box.TilesHigh), look.Boxes.Hero, DrawLayer.Boxes);
    }

    public void Dispose()
    {
        foreach (ShapePicture picture in things.Values)
        {
            picture.Dispose();
        }
    }

    private static TileRange FindVisibleTiles(Frame frame, Camera camera)
    {
        Vector2 middle = new(camera.Target.X, camera.Target.Y);
        Vector2 halfView = camera.GetViewSize(frame.ScreenSize) / 2f;

        // One more on each side, because the engine moves the view to whole pixels.
        return TileRange.Find(middle - halfView, middle + halfView).Grow(1);
    }

    private void DrawGround(Frame frame, Area area, TileRange visible)
    {
        for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
        {
            for (int row = visible.FirstRow; row <= visible.LastRow; row++)
            {
                if (area.Map.Contains(column, row))
                {
                    DrawGroundTile(frame, area, column, row);
                }
            }
        }
    }

    private void DrawGroundTile(Frame frame, Area area, int column, int row)
    {
        GroundLook ground = FindGround(area, column, row);
        Color color = (column + row) % 2 == 0 ? ground.Color : ground.OtherColor;
        FillRectangle(frame, new Vector2(column, row), Vector2.One, color, DrawLayer.Ground);

        if (ground.Bank is BankLook bank && FindGround(area, column, row + 1) != ground)
        {
            Vector2 lowerLeft = new(column, row + 1f - bank.TilesHigh);
            FillRectangle(frame, lowerLeft, new Vector2(1f, bank.TilesHigh), bank.Color, DrawLayer.Ground);
        }
    }

    private GroundLook FindGround(Area area, int column, int row)
    {
        return area.GetMark(column, row) is string mark && look.Grounds.TryGetValue(mark, out GroundLook? ground)
            ? ground
            : look.PlainGround;
    }

    private void ListStandingThings(Area area, TileRange range)
    {
        standing.Clear();

        for (int column = range.FirstColumn; column <= range.LastColumn; column++)
        {
            for (int row = range.FirstRow; row <= range.LastRow; row++)
            {
                if (area.IsWall(column, row))
                {
                    standing.Add(new StandingThing(ThingKind.Wall, Picture: null, new Vector2(column + 0.5f, row)), row);
                }
                else if (area.GetMark(column, row) is string mark && things.TryGetValue(mark, out ShapePicture? picture))
                {
                    standing.Add(new StandingThing(ThingKind.Thing, picture, new Vector2(column + 0.5f, row)), row);
                }
            }
        }
    }

    private void DrawStandingThing(Frame frame, in StandingThing thing)
    {
        if (thing.Picture is not null)
        {
            thing.Picture.Draw(frame, thing.Feet);
            return;
        }

        Vector2 lowerLeft = thing.Feet - new Vector2(0.5f, 0f);
        Vector2 up = new(0f, look.Wall.TilesHigh);
        FillRectangle(frame, lowerLeft, new Vector2(1f, look.Wall.TilesHigh), look.Wall.Front, DrawLayer.Standing);
        FillRectangle(frame, lowerLeft + up, Vector2.One, look.Wall.Top, DrawLayer.Standing);
    }

    private void FillRectangle(Frame frame, Vector2 lowerLeft, Vector2 size, Color color, int layer)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(lowerLeft + (size / 2f), 0f),
            Size = size,
            Tint = color,
            Layer = layer,
        });
    }

    /// <summary>Something that stands on the ground.</summary>
    /// <param name="Kind">What it is.</param>
    /// <param name="Picture">The picture of a thing. A wall is drawn from its height, and the hero has many pictures.</param>
    /// <param name="Feet">The middle of its lower edge on the ground, in tiles.</param>
    private readonly record struct StandingThing(ThingKind Kind, ShapePicture? Picture, Vector2 Feet);

    private enum ThingKind
    {
        Wall,
        Thing,
        Hero,
    }
}
