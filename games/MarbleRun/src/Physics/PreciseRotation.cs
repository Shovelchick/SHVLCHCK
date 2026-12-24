using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>How a ball is turned, as a quaternion with double precision numbers.</summary>
internal readonly record struct PreciseRotation(double X, double Y, double Z, double W)
{
    public static PreciseRotation None => new(0.0, 0.0, 0.0, 1.0);

    public Quaternion ToQuaternion()
    {
        return new Quaternion((float)X, (float)Y, (float)Z, (float)W);
    }

    /// <summary>Turns it further.</summary>
    /// <param name="turn">The axis of the turn. Its length is the angle in radians, which must be well below half a turn.</param>
    public PreciseRotation Turn(PreciseVector turn)
    {
        // A turn is a quaternion whose vector part is the tangent of half the angle, once its length is made 1 again. The first
        // two terms of the tangent's series are exact enough for the small angles of one move, and need no system function.
        PreciseVector half = turn * (0.5 + (turn.LengthSquared / 24.0));

        double x = X + (half.X * W) + (half.Y * Z) - (half.Z * Y);
        double y = Y + (half.Y * W) + (half.Z * X) - (half.X * Z);
        double z = Z + (half.Z * W) + (half.X * Y) - (half.Y * X);
        double w = W - (half.X * X) - (half.Y * Y) - (half.Z * Z);
        double length = Math.Sqrt((x * x) + (y * y) + (z * z) + (w * w));
        return new PreciseRotation(x / length, y / length, z / length, w / length);
    }
}
