using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws an area in a slanted view: the ground from above, and everything that stands on it from the front.</summary>
internal sealed class AreaPainter : IDisposable
{
    private readonly LookFile look;
    private readonly PlainRectangles rectangles;
    private readonly Dictionary<string, ShapePicture> things;
    private readonly FighterPainter fighters;
    private readonly DrawOrder<StandingThing> standing = new();
    private readonly int mostTilesAround;

    /// <param name="look">The colors and shapes.</param>
    /// <param name="fighters">What draws the hero and the enemies. It belongs to somebody else.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="rectangles">What draws the plain tiles.</param>
    /// <param name="graphics">The graphics card.</param>
    public AreaPainter(LookFile look, FighterPainter fighters, int pixelsPerTile, PlainRectangles rectangles, GraphicsDevice graphics)
    {
        this.look = look;
        this.fighters = fighters;
        this.rectangles = rectangles;
        things = look.Things.ToDictionary(thing => thing.Key, thing => new ShapePicture(thing.Value, pixelsPerTile, graphics));
        mostTilesAround = things.Values.Select(picture => picture.TilesAround)
            .Append((int)MathF.Ceiling(look.Wall.TilesHigh))
            .Max();
    }

    /// <summary>Finds the tiles that a picture shows.</summary>
    public static TileRange FindVisibleTiles(Frame frame, Camera camera)
    {
        Vector2 middle = new(camera.Target.X, camera.Target.Y);
        Vector2 halfView = camera.GetViewSize(frame.ScreenSize) / 2f;

        // One more on each side, because the engine moves the view to whole pixels.
        return TileRange.Find(middle - halfView, middle + halfView).Grow(1);
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="visible">The tiles that the picture shows.</param>
    /// <param name="run">Who is where.</param>
    /// <param name="animator">What the hero does.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void Draw(Frame frame, TileRange visible, AreaRun run, HeroAnimator animator, float blend)
    {
        DrawGround(frame, run.Area, visible);
        standing.Clear();

        // Something below the picture can reach up into it.
        ListTiles(run.Area, visible.Grow(mostTilesAround));
        ListFighters(run, blend);
        standing.Sort();

        for (int index = 0; index < standing.Count; index++)
        {
            StandingThing thing = standing[index];

            switch (thing.Kind)
            {
                case ThingKind.Wall:
                    DrawWall(frame, thing.Feet);
                    break;

                case ThingKind.Thing:
                    thing.Picture!.Draw(frame, thing.Feet);
                    break;

                case ThingKind.Hero:
                    fighters.DrawHero(frame, run.Hero, animator, thing.Feet, blend);
                    break;

                case ThingKind.Enemy:
                    fighters.DrawEnemy(frame, run.Enemies.All[thing.Index], thing.Feet);
                    break;

                case ThingKind.Spit:
                    fighters.DrawSpit(frame, thing.Feet);
                    break;
            }
        }
    }

    public void Dispose()
    {
        foreach (ShapePicture picture in things.Values)
        {
            picture.Dispose();
        }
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
        rectangles.Fill(frame, new Vector2(column, row), Vector2.One, color, DrawLayer.Ground);

        if (ground.Bank is BankLook bank && FindGround(area, column, row + 1) != ground)
        {
            Vector2 lowerLeft = new(column, row + 1f - bank.TilesHigh);
            rectangles.Fill(frame, lowerLeft, new Vector2(1f, bank.TilesHigh), bank.Color, DrawLayer.Ground);
        }
    }

    private GroundLook FindGround(Area area, int column, int row)
    {
        return area.GetMark(column, row) is string mark && look.Grounds.TryGetValue(mark, out GroundLook? ground)
            ? ground
            : look.PlainGround;
    }

    private void ListTiles(Area area, TileRange range)
    {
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

    private void ListFighters(AreaRun run, float blend)
    {
        AddFighter(ThingKind.Hero, run.Hero.Walker, index: 0, blend);

        for (int index = 0; index < run.Enemies.All.Count; index++)
        {
            AddFighter(ThingKind.Enemy, run.Enemies.All[index].Walker, index, blend);
        }

        for (int index = 0; index < run.Spits.All.Count; index++)
        {
            Spit spit = run.Spits.All[index];
            Vector2 place = Vector2.Lerp(spit.PreviousPlace, spit.Place, blend);
            standing.Add(new StandingThing(ThingKind.Spit, Picture: null, place), place.Y);
        }
    }

    private void AddFighter(ThingKind kind, Walker walker, int index, float blend)
    {
        Vector2 feet = Vector2.Lerp(walker.PreviousFeet, walker.Feet, blend);
        standing.Add(new StandingThing(kind, Picture: null, feet, index), feet.Y);
    }

    private void DrawWall(Frame frame, Vector2 feet)
    {
        Vector2 lowerLeft = feet - new Vector2(0.5f, 0f);
        Vector2 up = new(0f, look.Wall.TilesHigh);
        rectangles.Fill(frame, lowerLeft, new Vector2(1f, look.Wall.TilesHigh), look.Wall.Front, DrawLayer.Standing);
        rectangles.Fill(frame, lowerLeft + up, Vector2.One, look.Wall.Top, DrawLayer.Standing);
    }

    /// <summary>Something that stands on the ground.</summary>
    /// <param name="Kind">What it is.</param>
    /// <param name="Picture">The picture of a thing. The others are drawn in their own way.</param>
    /// <param name="Feet">The middle of its lower edge on the ground, in tiles.</param>
    /// <param name="Index">Which enemy it is.</param>
    private readonly record struct StandingThing(ThingKind Kind, ShapePicture? Picture, Vector2 Feet, int Index = 0);

    private enum ThingKind
    {
        Wall,
        Thing,
        Hero,
        Enemy,
        Spit,
    }
}
