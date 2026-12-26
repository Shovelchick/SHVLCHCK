using System.Numerics;

namespace Shvlchck.TileMaps;

/// <summary>Finds numbers that make no sense where they come in, before a box moves by them.</summary>
internal static class NumberCheck
{
    public static void ThrowIfNotFinite(float value, string name)
    {
        if (!float.IsFinite(value))
        {
            throw new ArgumentException($"{name} is {value}, but it must be an ordinary number.", name);
        }
    }

    public static void ThrowIfNotFinite(Vector2 value, string name)
    {
        if (!(float.IsFinite(value.X) && float.IsFinite(value.Y)))
        {
            throw new ArgumentException($"{name} is {value}, but both parts must be ordinary numbers.", name);
        }
    }

    /// <param name="value">The number.</param>
    /// <param name="name">Its name.</param>
    /// <param name="advice">What to do for the opposite way.</param>
    public static void ThrowIfNotDistance(float value, string name, string advice)
    {
        if (!(value >= 0f && float.IsFinite(value)))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be an ordinary number of at least 0. {advice}");
        }
    }
}
