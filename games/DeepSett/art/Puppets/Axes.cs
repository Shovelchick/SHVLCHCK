using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>
/// A place and what is forward, up and to the right there. X of a vector is always forward, Y up, and Z to the right. In a picture
/// they are to the right, up and toward the viewer, as if she looked to the right.
/// </summary>
/// <param name="Place">The place.</param>
/// <param name="Forward">One pixel forward.</param>
/// <param name="Up">One pixel up.</param>
/// <param name="Right">One pixel to the right.</param>
internal readonly record struct Axes(Vector3 Place, Vector3 Forward, Vector3 Up, Vector3 Right)
{
    /// <summary>Gets the axes of the person herself. The place is the ground in the middle between her feet.</summary>
    public static Axes Person { get; } = new(Vector3.Zero, Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ);

    /// <summary>Gets the way that a vector shows here.</summary>
    public Vector3 GetWay(Vector3 way)
    {
        return (Forward * way.X) + (Up * way.Y) + (Right * way.Z);
    }

    public Vector3 GetPlace(Vector3 place)
    {
        return Place + GetWay(place);
    }

    /// <summary>Says where a place is, seen from here.</summary>
    public Vector3 Find(Vector3 place)
    {
        Vector3 way = place - Place;
        return new Vector3(Vector3.Dot(way, Forward), Vector3.Dot(way, Up), Vector3.Dot(way, Right));
    }

    /// <summary>Puts these axes, which were counted from other ones, where they belong.</summary>
    public Axes MoveInto(Axes outer)
    {
        return new Axes(outer.GetPlace(Place), outer.GetWay(Forward), outer.GetWay(Up), outer.GetWay(Right));
    }

    public Axes TurnLeft(float degrees)
    {
        (float sin, float cos) = (Angle.Sin(degrees), Angle.Cos(degrees));
        return this with { Forward = (Forward * cos) - (Right * sin), Right = (Right * cos) + (Forward * sin) };
    }

    /// <summary>Turns the front up.</summary>
    public Axes TiltUp(float degrees)
    {
        (float sin, float cos) = (Angle.Sin(degrees), Angle.Cos(degrees));
        return this with { Forward = (Forward * cos) + (Up * sin), Up = (Up * cos) - (Forward * sin) };
    }

    /// <summary>Turns the upper side to the right.</summary>
    public Axes LeanRight(float degrees)
    {
        (float sin, float cos) = (Angle.Sin(degrees), Angle.Cos(degrees));
        return this with { Up = (Up * cos) + (Right * sin), Right = (Right * cos) - (Up * sin) };
    }
}
