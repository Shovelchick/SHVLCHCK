using System.Numerics;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the tiles of a room. Dispose it when the look changes, which frees its pictures.</summary>
internal sealed class RoomPainter : IDisposable
{
    private readonly TilePictures pictures;
    private readonly SpriteSheet sheet;

    public RoomPainter(TilesLook look, GraphicsDevice graphics)
    {
        pictures = new TilePictures(look);
        sheet = new SpriteSheet(graphics.CreateTexture(pictures.Paint(), TextureFilter.Pixelated), look.Pixels);
    }

    public void Draw(Frame frame, TileMap map)
    {
        for (int row = 0; row < map.Rows; row++)
        {
            for (int column = 0; column < map.Columns; column++)
            {
                frame.Draw(new Sprite(sheet)
                {
                    Region = pictures.GetRegion(map.GetShape(column, row)),
                    Position = new Vector3(column + 0.5f, row + 0.5f, 0f),
                    Layer = DrawLayer.Tiles,
                });
            }
        }
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
