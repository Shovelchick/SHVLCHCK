namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A box whose sides are parallel to the axes of the world. It quickly tells what is too far away to matter.</summary>
internal readonly record struct Bounds(PreciseVector Lowest, PreciseVector Highest)
{
    public PreciseVector Center => (Lowest + Highest) * 0.5;

    public PreciseVector Size => Highest - Lowest;

    public static Bounds Around(PreciseVector center, double distance)
    {
        PreciseVector reach = new(distance, distance, distance);
        return new Bounds(center - reach, center + reach);
    }

    public Bounds Include(Bounds other)
    {
        return new Bounds(PreciseVector.Minimum(Lowest, other.Lowest), PreciseVector.Maximum(Highest, other.Highest));
    }

    public bool Overlaps(in Bounds other)
    {
        return Lowest.X <= other.Highest.X && Highest.X >= other.Lowest.X
            && Lowest.Y <= other.Highest.Y && Highest.Y >= other.Lowest.Y
            && Lowest.Z <= other.Highest.Z && Highest.Z >= other.Lowest.Z;
    }
}
