using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws houses, trees and everything else that stands or lies on the ground.</summary>
internal sealed class ThingPainter : IDisposable
{
    private readonly WorldPicture picture;
    private readonly Dictionary<string, ReadyThing> things = [];

    /// <param name="data">The game's data.</param>
    /// <param name="file">Where everything is in the picture.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture has a mistake.</exception>
    public ThingPainter(GameData data, ThingsFile file, int pixelsPerTile, GraphicsDevice graphics)
    {
        picture = new WorldPicture(data, ThingsFile.FileName, file.Picture, file.PixelsPerTile, pixelsPerTile, graphics);

        foreach ((string mark, ThingEntry thing) in file.Things)
        {
            PixelRegion region = picture.Check(mark, new PixelRegion(thing.X, thing.Y, thing.Width, thing.Height));
            float tilesWide = (float)thing.Width / pixelsPerTile;
            Vector2 toLowerLeft = new((thing.TilesWide - tilesWide) / 2f, -(float)thing.Below / pixelsPerTile);
            things.Add(mark, new ReadyThing(region, toLowerLeft, thing.IsFlat));
        }

        MostTilesAround = (int)MathF.Ceiling((float)file.Things.Values.Max(thing => Math.Max(thing.Width, thing.Height)) / pixelsPerTile);
    }

    /// <summary>Gets how many tiles around its mark the picture of a thing can reach.</summary>
    public int MostTilesAround { get; }

    /// <summary>Says whether a mark is a thing that stands there, and so hides what is behind it.</summary>
    public bool IsStanding(string mark)
    {
        return things.TryGetValue(mark, out ReadyThing thing) && !thing.IsFlat;
    }

    /// <summary>Draws what lies flat on a tile. It does nothing when there is no such thing.</summary>
    public void DrawFlat(Frame frame, string mark, int column, int row)
    {
        if (things.TryGetValue(mark, out ReadyThing thing) && thing.IsFlat)
        {
            picture.Draw(frame, thing.Region, new Vector2(column, row) + thing.ToLowerLeft, DrawLayer.Ground);
        }
    }

    /// <summary>Draws a thing that stands there.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="mark">What it is.</param>
    /// <param name="column">Its lower left tile.</param>
    /// <param name="row">The row of that tile.</param>
    public void DrawStanding(Frame frame, string mark, int column, int row)
    {
        ReadyThing thing = things[mark];
        picture.Draw(frame, thing.Region, new Vector2(column, row) + thing.ToLowerLeft, DrawLayer.Standing);
    }

    public void Dispose()
    {
        picture.Dispose();
    }

    /// <param name="Region">Where it is in the picture.</param>
    /// <param name="ToLowerLeft">The way from the lower left corner of its ground to that of its picture, in tiles.</param>
    /// <param name="IsFlat">Whether it lies on the ground.</param>
    private readonly record struct ReadyThing(PixelRegion Region, Vector2 ToLowerLeft, bool IsFlat);
}
