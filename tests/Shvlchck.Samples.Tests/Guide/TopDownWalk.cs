using System.Numerics;
using Shvlchck.TileMaps;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Someone who walks through a cave that is seen from above. There is no gravity.</summary>
internal sealed class TopDownWalk
{
    public TopDownWalk(TileMap map, Vector2 start)
    {
        // Seen from above, the map needs a wall on all four sides.
        map.IsSolidAboveAndBelow = true;

        // The box is only around the feet, so the head can cover the wall behind.
        Walker = new TileBox(map, width: 0.6f, height: 0.4f, start);
    }

    public TileBox Walker { get; }

    /// <param name="way">How far to go in this step, in tiles.</param>
    public void Walk(Vector2 way)
    {
        // Each direction on its own, so that somebody who walks against a wall at an angle goes on along it.
        Walker.MoveSideways(way.X, staysOnGround: false);

        if (way.Y > 0f)
        {
            Walker.MoveUp(way.Y);
        }
        else
        {
            Walker.MoveDown(-way.Y);
        }
    }
}
