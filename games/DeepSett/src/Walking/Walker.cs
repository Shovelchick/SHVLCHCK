using System.Numerics;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Walking;

/// <summary>Someone who walks freely in every direction through a tile map that is seen from above.</summary>
/// <remarks>
/// It uses only plain arithmetic and square roots, which have the same result on every computer. The methods of
/// <see cref="Vector2"/> for lengths do not promise that.
/// </remarks>
internal sealed class Walker
{
    private readonly WalkFeel feel;
    private readonly float stepSeconds;
    private readonly TileBox box;

    /// <summary>A second box of the same size, for looking whether there is room somewhere.</summary>
    private readonly TileBox probe;

    /// <param name="map">The map. It must be closed on all sides.</param>
    /// <param name="feel">How the walker moves.</param>
    /// <param name="feet">The middle of the lower side of the box, in tiles from the lower left corner of the map.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public Walker(TileMap map, WalkFeel feel, Vector2 feet, int stepsPerSecond)
    {
        this.feel = feel;
        stepSeconds = 1f / stepsPerSecond;
        box = new TileBox(map, feel.Box.TilesWide, feel.Box.TilesHigh, feet);
        probe = new TileBox(map, feel.Box.TilesWide, feel.Box.TilesHigh, feet);
        PreviousFeet = Feet;
    }

    /// <summary>Gets the middle of the lower side of the box, in tiles from the lower left corner of the map.</summary>
    public Vector2 Feet => box.BottomCenter;

    /// <summary>Gets where the feet were before the last step, for smooth drawing.</summary>
    public Vector2 PreviousFeet { get; private set; }

    /// <summary>
    /// Gets how far the walker would go in one second, in tiles, if nothing was in the way. Y points up. A wall does not change it
    /// while the player steers toward the wall, so that somebody who comes to its end goes on at once.
    /// </summary>
    public Vector2 Velocity { get; private set; }

    /// <summary>Gets how fast and to where the player steered in the last step, in tiles per second. The velocity follows it.</summary>
    public Vector2 WantedVelocity { get; private set; }

    public Facing Facing { get; private set; } = Facing.Down;

    /// <summary>Gets whether there is room at the feet. Without room, no step moves the walker.</summary>
    public bool HasRoom => box.IsFree;

    /// <summary>Walks for one step.</summary>
    /// <param name="steering">Where the player steers. Each part is from -1 to 1, and Y points up. Less than 1 in all is slower.</param>
    /// <param name="isSlow">Whether the player holds the key for walking slowly.</param>
    public void Step(Vector2 steering, bool isSlow = false)
    {
        PreviousFeet = Feet;
        float length = GetLength(steering);

        // Two keys at once would be faster than one.
        Vector2 direction = length > 1f ? steering / length : steering;
        Turn(direction);
        WantedVelocity = direction * (isSlow ? feel.TilesPerSecond * feel.SlowShare : feel.TilesPerSecond);
        Go(ChangeVelocity(WantedVelocity), direction);
    }

    private static float GetLength(Vector2 vector)
    {
        return MathF.Sqrt((vector.X * vector.X) + (vector.Y * vector.Y));
    }

    private static Vector2 GetDirection(Facing facing)
    {
        return facing switch
        {
            Facing.Up => new Vector2(0f, 1f),
            Facing.Left => new Vector2(-1f, 0f),
            Facing.Right => new Vector2(1f, 0f),
            _ => new Vector2(0f, -1f),
        };
    }

    /// <summary>Finds how much of a way goes into a direction along one of the axes.</summary>
    private static float GetPart(Vector2 way, Vector2 axis)
    {
        return (way.X * axis.X) + (way.Y * axis.Y);
    }

    private void Turn(Vector2 direction)
    {
        float toShownSide = MathF.Max(GetPart(direction, GetDirection(Facing)), 0f);
        float sideways = MathF.Abs(direction.X);
        float upOrDown = MathF.Abs(direction.Y);

        if (MathF.Max(sideways, upOrDown) > toShownSide * feel.LeanToTurn)
        {
            Facing = sideways > upOrDown
                ? (direction.X > 0f ? Facing.Right : Facing.Left)
                : (direction.Y > 0f ? Facing.Up : Facing.Down);
        }
    }

    /// <summary>Brings the velocity closer to the wanted one.</summary>
    /// <returns>The way of this step, in tiles.</returns>
    private Vector2 ChangeVelocity(Vector2 wanted)
    {
        Vector2 before = Velocity;
        Vector2 change = wanted - before;
        float changeLength = GetLength(change);

        // Without any time, this is infinite, and the wanted velocity is reached at once.
        float mostChange = feel.TilesPerSecond / GetSecondsForFullSpeed(wanted) * stepSeconds;

        if (changeLength > mostChange)
        {
            Velocity = before + (change * (mostChange / changeLength));
            return (before + Velocity) / 2f * stepSeconds;
        }

        // The rest of the step goes on at the wanted velocity, so the way does not depend on how long a step is.
        float partOfStep = changeLength / mostChange;
        Velocity = wanted;
        return (wanted - (change * (partOfStep / 2f))) * stepSeconds;
    }

    /// <summary>Finds how long it takes to change the speed by the full speed.</summary>
    private float GetSecondsForFullSpeed(Vector2 wanted)
    {
        if (GetPart(wanted, Velocity) < 0f)
        {
            return feel.SecondsToTurn;
        }

        return GetLength(wanted) < GetLength(Velocity) ? feel.SecondsToStop : feel.SecondsToFullSpeed;
    }

    /// <summary>Goes along each axis on its own, so that somebody who walks against a wall at an angle slides along it.</summary>
    private void Go(Vector2 way, Vector2 direction)
    {
        Vector2 sideways = new(way.X > 0f ? 1f : -1f, 0f);
        Vector2 upOrDown = new(0f, way.Y > 0f ? 1f : -1f);

        // Someone who turns away from a wall must not lose time with slowing down first.
        if (!GoAlong(sideways, MathF.Abs(way.X), direction) && GetPart(direction, sideways) <= 0f)
        {
            Velocity = new Vector2(0f, Velocity.Y);
        }

        if (!GoAlong(upOrDown, MathF.Abs(way.Y), direction) && GetPart(direction, upOrDown) <= 0f)
        {
            Velocity = new Vector2(Velocity.X, 0f);
        }
    }

    /// <param name="ahead">The direction along one of the axes.</param>
    /// <param name="distance">How far to go, in tiles.</param>
    /// <param name="direction">Where the player steers.</param>
    /// <returns>False when something is in the way, and there is no way around it.</returns>
    private bool GoAlong(Vector2 ahead, float distance, Vector2 direction)
    {
        Vector2 start = Feet;

        if (MoveBox(ahead, distance))
        {
            return true;
        }

        float distanceLeft = MathF.Max(distance - GetPart(Feet - start, ahead), 0f);
        return WalksStraight(ahead, direction) && TryGoAroundCorner(ahead, distanceLeft);
    }

    private bool MoveBox(Vector2 ahead, float distance)
    {
        if (ahead.X != 0f)
        {
            return box.MoveSideways(ahead.X * distance, staysOnGround: false);
        }

        return ahead.Y > 0f ? box.MoveUp(distance) : box.MoveDown(distance);
    }

    /// <summary>Says whether the player steers this way, and hardly to a side. Someone who steers to a side goes there anyway.</summary>
    private bool WalksStraight(Vector2 ahead, Vector2 direction)
    {
        float wayAhead = GetPart(direction, ahead);
        float lean = MathF.Abs(GetPart(direction, GetAside(ahead)));
        return wayAhead > 0f && lean <= wayAhead * feel.CornerHelp.MostLean;
    }

    private static Vector2 GetAside(Vector2 ahead)
    {
        return new Vector2(ahead.Y, ahead.X);
    }

    /// <summary>Goes aside at the usual speed, so that the way around a corner is a walk and not a jump.</summary>
    private bool TryGoAroundCorner(Vector2 ahead, float distance)
    {
        Vector2 aside = GetAside(ahead);
        float oneSide = FindWayAside(ahead, aside);
        float otherSide = FindWayAside(ahead, -aside);
        float nearest = MathF.Min(oneSide, otherSide);

        if (float.IsPositiveInfinity(nearest))
        {
            return false;
        }

        float wayAside = MathF.Min(nearest, distance);
        MoveBox(oneSide <= otherSide ? aside : -aside, wayAside);
        MoveBox(ahead, distance - wayAside);
        return true;
    }

    /// <summary>Finds how far aside the way ahead is free. It is infinite when that is too far or something else is in the way.</summary>
    private float FindWayAside(Vector2 ahead, Vector2 aside)
    {
        for (float way = TileBox.SmallestMove; way <= feel.CornerHelp.TilesAside; way += TileBox.SmallestMove)
        {
            Vector2 place = Feet + (aside * way);

            if (!HasRoomAt(place))
            {
                break;
            }

            if (HasRoomAt(place + (ahead * TileBox.SmallestMove)))
            {
                return way;
            }
        }

        return float.PositiveInfinity;
    }

    private bool HasRoomAt(Vector2 feet)
    {
        probe.PlaceAt(feet);
        return probe.IsFree;
    }
}
