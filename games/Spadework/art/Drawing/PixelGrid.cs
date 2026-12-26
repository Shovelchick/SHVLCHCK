using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>Turns places of the puppet into pixels of a picture. The puppet's Y goes up, and the picture's goes down.</summary>
internal sealed class PixelGrid(FrameSize size)
{
    public int Width { get; } = size.Width;

    public int Height { get; } = size.Height;

    /// <summary>Gives the place of the middle of a pixel.</summary>
    public Vector2 GetPlace(int x, int y)
    {
        return new Vector2(x + 0.5f - size.FeetX, size.FeetY - y - 0.5f);
    }

    /// <summary>Finds the pixel at a place. It can be outside the picture.</summary>
    public (int X, int Y) FindPixel(Vector2 place)
    {
        return ((int)MathF.Floor(place.X + size.FeetX), (int)MathF.Floor(size.FeetY - place.Y));
    }

    public bool Contains(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }
}
