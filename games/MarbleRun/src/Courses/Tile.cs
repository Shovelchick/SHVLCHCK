namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>One tile of the ground, with the height of each corner. It is flat or a slope, so it never bends.</summary>
internal readonly record struct Tile(float FarLeft, float FarRight, float NearLeft, float NearRight)
{
    public bool IsLevel => FarLeft == FarRight && FarLeft == NearLeft && FarLeft == NearRight;

    public float HighestCorner => Math.Max(Math.Max(FarLeft, FarRight), Math.Max(NearLeft, NearRight));

    public float LowestCorner => Math.Min(Math.Min(FarLeft, FarRight), Math.Min(NearLeft, NearRight));

    /// <summary>Finds the height of a place on the tile.</summary>
    /// <param name="across">Where it is between the left side, which is 0, and the right side, which is 1.</param>
    /// <param name="along">Where it is between the far side, which is 0, and the near side, which is 1.</param>
    public float GetHeight(float across, float along)
    {
        return Between(Between(FarLeft, FarRight, across), Between(NearLeft, NearRight, across), along);
    }

    /// <summary>At both ends the result is exactly the given value, so that neighboring tiles meet without a gap.</summary>
    public static float Between(float start, float end, float share)
    {
        return share switch
        {
            0f => start,
            1f => end,
            _ => start + ((end - start) * share),
        };
    }
}
