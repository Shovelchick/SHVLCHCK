using System.Numerics;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The part of the world that the picture always shows: the whole room, or more when the room is small.</summary>
internal sealed class RoomView
{
    public RoomView(ViewLook look, TileMap map)
    {
        Vector2 size = new(Math.Max(look.TilesWide, map.Columns), Math.Max(look.TilesHigh, map.Rows));

        // A room that is lower than the view stands at the bottom, where nothing is below the ground.
        Vector2 center = new(map.Columns / 2f, size.Y / 2f);

        Width = size.X;
        TopCenter = new Vector2(center.X, size.Y);
        Camera = new Camera
        {
            Target = new Vector3(center, 0f),
            ViewHeight = size.Y,
            MinimumViewWidth = size.X,
        };
    }

    public Camera Camera { get; }

    public float Width { get; }

    /// <summary>Gets the middle of the upper edge of the picture.</summary>
    public Vector2 TopCenter { get; }
}
