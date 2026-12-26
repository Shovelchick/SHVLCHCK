using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>A picture with many parts of the world on the graphics card.</summary>
internal sealed class WorldPicture : IDisposable
{
    private readonly SpriteSheet sheet;
    private readonly string fileName;
    private readonly ScreenSize size;

    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file that names the picture, for the message when something is wrong.</param>
    /// <param name="picture">The picture.</param>
    /// <param name="pixelsInFile">How many pixels of the picture a tile has.</param>
    /// <param name="pixelsPerTile">How many pixels a tile has in the game.</param>
    /// <param name="graphics">The graphics card.</param>
    /// <exception cref="ShvlchckException">Thrown when the picture is missing or does not fit the game.</exception>
    public WorldPicture(GameData data, string fileName, string picture, int pixelsInFile, int pixelsPerTile, GraphicsDevice graphics)
    {
        if (pixelsInFile != pixelsPerTile)
        {
            throw DataMistake.In(
                fileName, $"'pixelsPerTile' is {pixelsInFile}, but 'pixelsPerUnit' in game.json is {pixelsPerTile}. They must be the same.");
        }

        this.fileName = fileName;
        Image image = Image.Load(data, picture);
        size = new ScreenSize(image.Width, image.Height);
        sheet = new SpriteSheet(graphics.CreateTexture(image, TextureFilter.Pixelated), pixelsPerTile);
    }

    /// <summary>Checks that a part is inside the picture, and gives it back.</summary>
    /// <param name="name">What it is, for the message.</param>
    /// <param name="region">Where it is, in pixels from the upper left corner.</param>
    /// <exception cref="ShvlchckException">Thrown when it is not.</exception>
    public PixelRegion Check(string name, PixelRegion region)
    {
        return region.X + region.Width <= size.Width && region.Y + region.Height <= size.Height
            ? region
            : throw DataMistake.In(fileName, $"A part of '{name}' is outside the picture. Run the art program again, which makes both.");
    }

    /// <param name="frame">The frame. It already uses the camera.</param>
    /// <param name="region">The part of the picture.</param>
    /// <param name="lowerLeft">Where its lower left corner is, in tiles.</param>
    /// <param name="layer">What it covers. See <see cref="DrawLayer"/>.</param>
    public void Draw(Frame frame, PixelRegion region, Vector2 lowerLeft, int layer)
    {
        Vector2 tiles = new Vector2(region.Width, region.Height) / sheet.PixelsPerUnit;
        frame.Draw(new Sprite(sheet)
        {
            Region = region,
            Position = new Vector3(lowerLeft + (tiles / 2f), 0f),
            Size = tiles,
            Layer = layer,
        });
    }

    public void Dispose()
    {
        sheet.Texture.Dispose();
    }
}
