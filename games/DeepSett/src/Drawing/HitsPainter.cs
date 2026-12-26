using System.Numerics;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Shows how many hits the hero can still take, in a corner of the screen.</summary>
internal sealed class HitsPainter : IDisposable
{
    private readonly HitsLook look;
    private readonly ViewLook view;
    private readonly ShapePicture left;
    private readonly ShapePicture lost;

    /// <param name="look">The shapes and places.</param>
    /// <param name="view">How much of an area should be visible, which decides how large a tile is.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    public HitsPainter(HitsLook look, ViewLook view, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.look = look;
        this.view = view;
        left = new ShapePicture(look.Left, pixelsPerTile, graphics);
        lost = new ShapePicture(look.Lost, pixelsPerTile, graphics);
    }

    public void Draw(Frame frame, Hero hero, int mostHits)
    {
        float tileSize = view.GetTileSize(frame.ScreenSize);

        for (int hit = 0; hit < mostHits; hit++)
        {
            Vector2 feet = new Vector2(look.Right + (hit * look.Distance), (frame.ScreenSize.Height / tileSize) - look.Up) * tileSize;
            (hit < hero.HitsLeft ? left : lost).DrawOnScreen(frame, feet, tileSize);
        }
    }

    public void Dispose()
    {
        left.Dispose();
        lost.Dispose();
    }
}
