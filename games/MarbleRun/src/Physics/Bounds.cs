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

    public bool Contains(PreciseVector place)
    {
        return place.X >= Lowest.X && place.X <= Highest.X
            && place.Y >= Lowest.Y && place.Y <= Highest.Y
            && place.Z >= Lowest.Z && place.Z <= Highest.Z;
    }

    /// <summary>Tells whether a straight line between two places goes through the box. Touching it from outside does not count.</summary>
    public bool IsCrossedBy(PreciseVector start, PreciseVector end)
    {
        PreciseVector way = end - start;
        double entry = 0.0;
        double exit = 1.0;
        Shorten(start.X, way.X, Lowest.X, Highest.X, ref entry, ref exit);
        Shorten(start.Y, way.Y, Lowest.Y, Highest.Y, ref entry, ref exit);
        Shorten(start.Z, way.Z, Lowest.Z, Highest.Z, ref entry, ref exit);
        return entry < exit;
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

    /// <summary>Keeps only the part of the way that is between two opposite sides of the box.</summary>
    /// <param name="start">Where the way starts, along one axis.</param>
    /// <param name="way">How far it goes along this axis.</param>
    /// <param name="lowest">Where the one side is.</param>
    /// <param name="highest">Where the other side is.</param>
    /// <param name="entry">Where the part begins, from 0 for the start of the way to 1 for its end.</param>
    /// <param name="exit">Where the part ends. It is not after the entry when nothing is left.</param>
    private static void Shorten(double start, double way, double lowest, double highest, ref double entry, ref double exit)
    {
        if (way == 0.0)
        {
            exit = start >= lowest && start <= highest ? exit : entry;
            return;
        }

        double toLowest = (lowest - start) / way;
        double toHighest = (highest - start) / way;
        entry = Math.Max(entry, Math.Min(toLowest, toHighest));
        exit = Math.Min(exit, Math.Max(toLowest, toHighest));
    }
}
