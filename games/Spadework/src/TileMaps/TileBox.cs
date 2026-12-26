using System.Numerics;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>An upright box that moves through a tile map and never into its ground. It knows nothing about speed or gravity.</summary>
/// <remarks>
/// It moves one subpixel at a time and looks before each of them, so it passes through nothing, however far it goes at once.<br/>
/// On flat ground its whole width stands, so it can stand on the edge of a platform. On a slope only the middle of its lower side
/// touches the ground, and its lower corners reach into the slope. That way the middle always follows the line of the ground, and
/// no join between tiles is a step.
/// </remarks>
internal sealed class TileBox
{
    private readonly TileMap map;
    private readonly IReadOnlyList<MovingLedge> movingLedges;
    private readonly int halfWidth;
    private readonly int height;

    /// <summary>The middle of the lower side.</summary>
    private int centerX;
    private int bottomY;

    /// <summary>The parts of earlier moves that were smaller than a subpixel. They count in the next move.</summary>
    private float remainderX;
    private float remainderY;

    /// <summary>A moving ledge that the box drops through. It could go down as fast as the box, and must not catch it again.</summary>
    private MovingLedge? droppedLedge;

    /// <param name="map">The map.</param>
    /// <param name="width">The width in tiles, at most 1.</param>
    /// <param name="height">The height in tiles.</param>
    /// <param name="bottomCenter">Where the middle of its lower side is, in tiles. It must fit there. See <see cref="Fits"/>.</param>
    /// <param name="movingLedges">Ledges that move and can carry the box, or null for none.</param>
    public TileBox(TileMap map, float width, float height, Vector2 bottomCenter, IReadOnlyList<MovingLedge>? movingLedges = null)
    {
        // A wider box could reach over a whole tile beside a slope, and the rule for its corners looks only at the next one.
        if (!(width > 0f && width <= 1f))
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "The box must be wider than 0 and at most one tile wide.");
        }

        if (!(height > 0f && float.IsFinite(height)))
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "The box must be higher than 0.");
        }

        this.map = map;
        this.movingLedges = movingLedges ?? [];
        halfWidth = Math.Max(1, Subpixels.FromTiles(width / 2f));
        this.height = Math.Max(1, Subpixels.FromTiles(height));
        centerX = Subpixels.FromTiles(bottomCenter.X);
        bottomY = Subpixels.FromTiles(bottomCenter.Y);
    }

    /// <summary>Gets the middle of the lower side, in tiles from the lower left corner of the map.</summary>
    public Vector2 BottomCenter => new(Subpixels.ToTiles(centerX), Subpixels.ToTiles(bottomY));

    /// <summary>Gets whether something holds the box, so that it cannot fall.</summary>
    public bool IsOnGround => IsHeldAt(centerX, bottomY);

    /// <summary>Gets whether only a ledge holds the box, so that it can drop down through it.</summary>
    public bool IsOnlyOnLedge => IsOnAnyLedgeAt(centerX, bottomY) && IsFreeAt(centerX, bottomY - 1);

    /// <summary>Gets whether no part of the box is inside the ground. It always is, unless it was put into the ground.</summary>
    public bool IsFree => IsFreeAt(centerX, bottomY);

    /// <summary>Says whether a box has room at a place.</summary>
    /// <param name="map">The map.</param>
    /// <param name="width">The width in tiles, at most 1.</param>
    /// <param name="height">The height in tiles.</param>
    /// <param name="bottomCenter">Where the middle of its lower side would be, in tiles.</param>
    public static bool Fits(TileMap map, float width, float height, Vector2 bottomCenter)
    {
        return new TileBox(map, width, height, bottomCenter).IsFree;
    }

    /// <summary>Puts the box somewhere else, whatever is on the way.</summary>
    /// <param name="bottomCenter">Where the middle of its lower side is then, in tiles. It must fit there. See <see cref="Fits"/>.</param>
    public void Place(Vector2 bottomCenter)
    {
        centerX = Subpixels.FromTiles(bottomCenter.X);
        bottomY = Subpixels.FromTiles(bottomCenter.Y);
        remainderX = 0f;
        remainderY = 0f;
        droppedLedge = null;
    }

    /// <summary>Moves to the left or the right, and up the slopes in the way.</summary>
    /// <param name="distance">How far, in tiles. To the left it is below 0. The way up or down a slope is not counted.</param>
    /// <param name="staysOnGround">Whether the box also follows the ground down. This is for walking, and not for flying.</param>
    /// <returns>False when a wall stopped it.</returns>
    public bool MoveSideways(float distance, bool staysOnGround)
    {
        int subpixels = TakeWholeSubpixels(ref remainderX, distance);
        int direction = Math.Sign(subpixels);

        for (int count = Math.Abs(subpixels); count > 0; count--)
        {
            if (!TryStepSideways(direction, staysOnGround))
            {
                remainderX = 0f;
                return false;
            }
        }

        return true;
    }

    /// <summary>Moves up.</summary>
    /// <param name="distance">How far, in tiles.</param>
    /// <param name="cornerNudge">How far the box may slip to the side to pass a corner that it only just hits, in tiles.</param>
    /// <param name="nudgeDirection">-1 to slip only to the left, 1 to slip only to the right, and 0 for both.</param>
    /// <returns>False when something above stopped it.</returns>
    public bool MoveUp(float distance, float cornerNudge = 0f, int nudgeDirection = 0)
    {
        for (int count = TakeWholeSubpixels(ref remainderY, distance); count > 0; count--)
        {
            if (!IsFreeAt(centerX, bottomY + 1) && !TrySlipPastCorner(Subpixels.FromTiles(cornerNudge), nudgeDirection))
            {
                remainderY = 0f;
                return false;
            }

            bottomY++;
        }

        return true;
    }

    /// <summary>Moves down.</summary>
    /// <param name="distance">How far, in tiles.</param>
    /// <returns>False when the ground or a ledge stopped it.</returns>
    public bool MoveDown(float distance)
    {
        for (int count = -TakeWholeSubpixels(ref remainderY, -distance); count > 0; count--)
        {
            if (IsOnGround)
            {
                remainderY = 0f;
                return false;
            }

            bottomY--;
        }

        return true;
    }

    /// <summary>Lets the box begin to fall through the ledge that it stands on.</summary>
    /// <returns>False when it does not stand on a ledge, or solid ground holds it too.</returns>
    public bool TryDropThroughLedge()
    {
        if (!IsOnlyOnLedge)
        {
            return false;
        }

        // A ledge holds only a box that is not below its top.
        droppedLedge = FindMovingLedgeAt(centerX, bottomY);
        bottomY--;
        remainderY = 0f;
        return true;
    }

    /// <summary>
    /// Goes along with the moving ledge that the box stood on. Call it after the ledges have moved, and only for a box that stands.
    /// Where a wall, a ceiling or the ground is in the way, the box stays there and the ledge goes on without it.
    /// </summary>
    public void RideMovingLedge()
    {
        droppedLedge = null;

        if (FindLedgeThatCarried() is not MovingLedge ledge)
        {
            return;
        }

        int wayX = ledge.Left - ledge.PreviousLeft;

        for (int count = Math.Abs(wayX); count > 0 && TryStepSideways(Math.Sign(wayX), staysOnGround: false); count--)
        {
        }

        int goalY = bottomY + ledge.Top - ledge.PreviousTop;
        RiseTo(goalY);

        while (bottomY > goalY && !IsOnGround)
        {
            bottomY--;
        }
    }

    /// <summary>Lifts the box when a moving ledge came up through its lower side in this step. Do not call it for a box that rises.</summary>
    public void LiftOntoMovingLedge()
    {
        // Going through a list with foreach would make garbage in every step.
        for (int index = 0; index < movingLedges.Count; index++)
        {
            MovingLedge ledge = movingLedges[index];

            if (ledge != droppedLedge
                && ledge.PreviousTop <= bottomY
                && ledge.Top > bottomY
                && ledge.IsBetween(centerX - halfWidth, centerX + halfWidth))
            {
                RiseTo(ledge.Top);
            }
        }
    }

    /// <summary>Says whether the ground goes on at the side, so that something that walks does not have to turn around.</summary>
    /// <param name="direction">-1 for the left and 1 for the right.</param>
    /// <param name="distance">How far from the middle to look, in tiles. A slope can go up or down by as much.</param>
    public bool HasGroundAhead(int direction, float distance)
    {
        int way = Subpixels.FromTiles(distance);
        int x = centerX + (direction * way);
        int column = Subpixels.GetTile(x);

        for (int row = Subpixels.GetTile(bottomY + way); row >= Subpixels.GetTile(bottomY - way - 1); row--)
        {
            TileShape shape = map.GetShape(column, row);

            if (shape != TileShape.Empty)
            {
                int left = column * Subpixels.PerTile;
                return (row * Subpixels.PerTile) + TileSurface.Of(shape).GetHeight(x - left) >= bottomY - way;
            }
        }

        return false;
    }

    private static int TakeWholeSubpixels(ref float remainder, float distance)
    {
        float exact = remainder + (distance * Subpixels.PerTile);
        int whole = (int)exact;
        remainder = exact - whole;
        return whole;
    }

    /// <summary>Moves up to a height, or until something is in the way. When the box is already higher, nothing happens.</summary>
    private void RiseTo(int height)
    {
        while (bottomY < height && IsFreeAt(centerX, bottomY + 1))
        {
            bottomY++;
        }
    }

    /// <summary>Finds the moving ledge on which the box stood before the ledges moved.</summary>
    private MovingLedge? FindLedgeThatCarried()
    {
        bool isHeldByMap = IsHeldByMapAt(centerX, bottomY);

        for (int index = 0; index < movingLedges.Count; index++)
        {
            MovingLedge ledge = movingLedges[index];

            // With one foot on the ground and the other one on a ledge, the middle of the box decides.
            int reach = isHeldByMap ? 0 : halfWidth;

            if (ledge.PreviousTop == bottomY && ledge.WasBetween(centerX - Math.Max(reach, 1), centerX + Math.Max(reach, 1)))
            {
                return ledge;
            }
        }

        return null;
    }

    private MovingLedge? FindMovingLedgeAt(int x, int y)
    {
        for (int index = 0; index < movingLedges.Count; index++)
        {
            MovingLedge ledge = movingLedges[index];

            if (ledge != droppedLedge && ledge.Top == y && ledge.IsBetween(x - halfWidth, x + halfWidth))
            {
                return ledge;
            }
        }

        return null;
    }

    /// <summary>No slope is steeper than one subpixel up for each one to the side, so one is always enough.</summary>
    private bool TryStepSideways(int direction, bool staysOnGround)
    {
        int nextX = centerX + direction;

        if (IsFreeAt(nextX, bottomY))
        {
            centerX = nextX;

            if (staysOnGround && !IsOnGround && IsHeldAt(nextX, bottomY - 1))
            {
                bottomY--;
            }

            return true;
        }

        if (IsFreeAt(nextX, bottomY + 1))
        {
            centerX = nextX;
            bottomY++;
            return true;
        }

        return false;
    }

    private bool TrySlipPastCorner(int farthest, int direction)
    {
        int toLeft = direction <= 0 ? FindSlip(-1, farthest) : 0;
        int toRight = direction >= 0 ? FindSlip(1, farthest) : 0;

        if (toLeft == 0 && toRight == 0)
        {
            return false;
        }

        bool isRightNearer = toLeft == 0 || (toRight != 0 && toRight < toLeft);
        centerX += isRightNearer ? toRight : -toLeft;
        return true;
    }

    /// <returns>How far the box has to move to the side until the way up is free, or 0 when that is too far.</returns>
    private int FindSlip(int direction, int farthest)
    {
        for (int slip = 1; slip <= farthest; slip++)
        {
            int slippedX = centerX + (direction * slip);

            if (!IsFreeAt(slippedX, bottomY))
            {
                return 0;
            }

            if (IsFreeAt(slippedX, bottomY + 1))
            {
                return slip;
            }
        }

        return 0;
    }

    private bool IsHeldAt(int x, int y)
    {
        return IsHeldByMapAt(x, y) || FindMovingLedgeAt(x, y) is not null;
    }

    private bool IsHeldByMapAt(int x, int y)
    {
        return !IsFreeAt(x, y - 1) || IsOnLedgeAt(x, y);
    }

    private bool IsOnAnyLedgeAt(int x, int y)
    {
        return IsOnLedgeAt(x, y) || FindMovingLedgeAt(x, y) is not null;
    }

    private bool IsFreeAt(int x, int y)
    {
        int lastColumn = Subpixels.GetTile(x + halfWidth - 1);
        int lastRow = Subpixels.GetTile(y + height - 1);

        for (int column = Subpixels.GetTile(x - halfWidth); column <= lastColumn; column++)
        {
            for (int row = Subpixels.GetTile(y); row <= lastRow; row++)
            {
                TileShape shape = map.GetShape(column, row);

                if (shape is not (TileShape.Empty or TileShape.Ledge) && y < GetTop(shape, column, row, x))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Says whether the box stands exactly on top of a ledge. One that is higher or lower does not hold it.</summary>
    private bool IsOnLedgeAt(int x, int y)
    {
        int row = Subpixels.GetTile(y - 1);
        int lastColumn = Subpixels.GetTile(x + halfWidth - 1);

        for (int column = Subpixels.GetTile(x - halfWidth); column <= lastColumn; column++)
        {
            if (map.GetShape(column, row) == TileShape.Ledge && y == GetTop(TileShape.Ledge, column, row, x))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Finds how high a tile that the box reaches is for the box.</summary>
    /// <param name="shape">The shape of the tile. It is not empty.</param>
    /// <param name="column">The column of the tile.</param>
    /// <param name="row">The row of the tile.</param>
    /// <param name="x">The middle of the box.</param>
    /// <returns>
    /// The lowest place of the box's lower side that is not inside the tile, counted from the bottom of the map. It is null when
    /// the tile is not in the way at all, because a slope leads onto it.
    /// </returns>
    private int? GetTop(TileShape shape, int column, int row, int x)
    {
        TileSurface surface = TileSurface.Of(shape);
        int left = column * Subpixels.PerTile;
        int bottom = row * Subpixels.PerTile;
        int middleColumn = Subpixels.GetTile(x);

        if (column == middleColumn)
        {
            return bottom + surface.GetHeight(x - left);
        }

        // Only a side of the box reaches the tile, so the side of the tile that faces the middle of the box counts.
        bool isRightOfMiddle = column > middleColumn;
        int top = bottom + (isRightOfMiddle ? surface.LeftHeight : surface.RightHeight);

        // Where a slope below the middle leads onto the tile, this side is no wall but where the ground goes on. Until the middle
        // gets there, the slope alone holds the box, and the corner reaches into the tile.
        return IsEndOfSlope(middleColumn, top, isRightOfMiddle) ? null : top;
    }

    /// <summary>Says whether a slope in a column comes up to a height at one of its sides.</summary>
    private bool IsEndOfSlope(int column, int height, bool isRightSide)
    {
        int row = Subpixels.GetTile(height - 1);
        TileSurface surface = TileSurface.Of(map.GetShape(column, row));
        int end = (row * Subpixels.PerTile) + (isRightSide ? surface.RightHeight : surface.LeftHeight);
        return surface.IsSlope && end == height;
    }
}
