using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>How thick a round shape is at one place along it, from its middle to its edge.</summary>
internal readonly record struct Thickness(float Front, float Behind, float Side);

/// <summary>How thick a round shape is along its whole length. It is read from its file only once, because every pixel needs it many times.</summary>
internal sealed class ThicknessProfile
{
    private readonly float[] places;
    private readonly Vector3[] thicknesses;

    private ThicknessProfile(float[] places, Vector3[] thicknesses)
    {
        this.places = places;
        this.thicknesses = thicknesses;
        Most = thicknesses.Max(thickness => MathF.Max(thickness.X, MathF.Max(thickness.Y, thickness.Z)));
    }

    /// <summary>Gets the thickness that no place is above.</summary>
    public float Most { get; }

    /// <summary>Reads rows of a place, and how thick the shape is there in front, behind and at the sides.</summary>
    public static ThicknessProfile FromTable(IReadOnlyList<IReadOnlyList<float>> table)
    {
        return new ThicknessProfile([.. table.Select(row => row[0])], [.. table.Select(row => new Vector3(row[1], row[2], row[3]))]);
    }

    /// <summary>Makes the profile of a shape that is as thick in every direction.</summary>
    /// <param name="atJoints">The thickness at each joint.</param>
    public static ThicknessProfile FromJoints(IReadOnlyList<float> atJoints)
    {
        return new ThicknessProfile([.. atJoints.Select((_, joint) => (float)joint)], [.. atJoints.Select(thickness => new Vector3(thickness))]);
    }

    /// <summary>Gives the thickness at a place, between the rows before and after it.</summary>
    public Thickness Get(float along)
    {
        int after = 1;

        while (after < places.Length && along >= places[after])
        {
            after++;
        }

        if (after >= places.Length)
        {
            return ToThickness(thicknesses[^1]);
        }

        float share = Math.Clamp((along - places[after - 1]) / (places[after] - places[after - 1]), 0f, 1f);
        return ToThickness(Vector3.Lerp(thicknesses[after - 1], thicknesses[after], share));
    }

    private static Thickness ToThickness(Vector3 thickness)
    {
        return new Thickness(thickness.X, thickness.Y, thickness.Z);
    }
}
