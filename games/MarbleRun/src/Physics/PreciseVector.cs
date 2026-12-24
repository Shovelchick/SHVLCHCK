using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A place, direction or speed with three double precision numbers. All physics is calculated with it.</summary>
/// <remarks>
/// It has its own calculations for two reasons. Small movements far from the middle of the world do not get lost in rounding.
/// And it uses only plus, minus, times, divided by and the square root, which every processor rounds in the same way.
/// <see cref="Vector3"/> does not promise that: several of its methods, and those of <see cref="Quaternion"/>, use the fastest
/// estimate of the processor they run on.
/// </remarks>
internal readonly record struct PreciseVector(double X, double Y, double Z)
{
    public static PreciseVector Zero => default;

    public double LengthSquared => Dot(this, this);

    public double Length => Math.Sqrt(LengthSquared);

    public static PreciseVector From(Vector3 vector)
    {
        return new PreciseVector(vector.X, vector.Y, vector.Z);
    }

    public Vector3 ToVector3()
    {
        return new Vector3((float)X, (float)Y, (float)Z);
    }

    public static PreciseVector operator +(PreciseVector left, PreciseVector right)
    {
        return new PreciseVector(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
    }

    public static PreciseVector operator -(PreciseVector left, PreciseVector right)
    {
        return new PreciseVector(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
    }

    public static PreciseVector operator -(PreciseVector vector)
    {
        return new PreciseVector(-vector.X, -vector.Y, -vector.Z);
    }

    public static PreciseVector operator *(PreciseVector vector, double factor)
    {
        return new PreciseVector(vector.X * factor, vector.Y * factor, vector.Z * factor);
    }

    public static PreciseVector operator /(PreciseVector vector, double divisor)
    {
        return new PreciseVector(vector.X / divisor, vector.Y / divisor, vector.Z / divisor);
    }

    public static double Dot(PreciseVector left, PreciseVector right)
    {
        return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
    }

    public static PreciseVector Cross(PreciseVector left, PreciseVector right)
    {
        return new PreciseVector(
            (left.Y * right.Z) - (left.Z * right.Y),
            (left.Z * right.X) - (left.X * right.Z),
            (left.X * right.Y) - (left.Y * right.X));
    }

    public static PreciseVector Minimum(PreciseVector left, PreciseVector right)
    {
        return new PreciseVector(Math.Min(left.X, right.X), Math.Min(left.Y, right.Y), Math.Min(left.Z, right.Z));
    }

    public static PreciseVector Maximum(PreciseVector left, PreciseVector right)
    {
        return new PreciseVector(Math.Max(left.X, right.X), Math.Max(left.Y, right.Y), Math.Max(left.Z, right.Z));
    }

    /// <summary>The same direction with a length of 1. The length must not be 0.</summary>
    public PreciseVector Normalize()
    {
        return this / Length;
    }

    /// <summary>The same direction, but not longer than the limit.</summary>
    public PreciseVector LimitLength(double limit)
    {
        double lengthSquared = LengthSquared;
        return lengthSquared <= limit * limit ? this : this * (limit / Math.Sqrt(lengthSquared));
    }

    /// <summary>What is left of this when the part along a direction is taken away.</summary>
    /// <param name="direction">A direction with a length of 1.</param>
    public PreciseVector RemoveAlong(PreciseVector direction)
    {
        return this - (direction * Dot(this, direction));
    }
}
