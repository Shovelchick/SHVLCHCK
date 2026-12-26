using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the tiles of a level that are in view. Dispose it when the look changes, which frees its pictures.</summary>
internal sealed class RoomPainter : IDisposable
{
    private readonly TilePictures pictures;
    private readonly SpriteSheet sheet;

    public RoomPainter(TilesLook look, GraphicsDevice graphics)
    {
        pictures = new TilePictures(look);
        sheet = new SpriteSheet(graphics.CreateTexture(pictures.Paint(), TextureFilter.Pixelated), look.Pixels);
    }

    /// <summary>Finds the tiles that the picture shows. A level can have many thousands, and only a few hundred are in view.</summary>
    /// <param name="camera">The camera of the picture.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <param name="map">The tiles.</param>
    public static TileRange FindVisibleTiles(Camera camera, ScreenSize screen, TileMap map)
    {
        // The camera looks straight at the tiles, so both corners of the picture are somewhere on their plane.
        Vector3 lowerLeft = camera.ScreenToWorld(new Vector2(0f, screen.Height), screen)!.Value;
        Vector3 upperRight = camera.ScreenToWorld(new Vector2(screen.Width, 0f), screen)!.Value;
        return TileRange.Find(map, new Vector2(lowerLeft.X, lowerLeft.Y), new Vector2(upperRight.X, upperRight.Y));
    }

    public void Draw(Frame frame, Camera camera, TileMap map)
    {
        TileRange visible = FindVisibleTiles(camera, frame.ScreenSize, map);

        for (int row = visible.FirstRow; row <= visible.LastRow; row++)
        {
            for (int column = visible.FirstColumn; column <= visible.LastColumn; column++)
            {
                TileShape shape = map.GetShape(column, row);

                if (pictures.IsVisible(shape))
                {
                    frame.Draw(new Sprite(sheet)
                    {
                        Region = pictures.GetRegion(shape),
                        Position = new Vector3(column + 0.5f, row + 0.5f, 0f),
                        Layer = DrawLayer.Tiles,
                    });
                }
            }
        }
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
