using System.Numerics;

namespace Shvlchck.Graphics;

/// <summary>Stops numbers that would make things vanish without an explanation.</summary>
internal static class NumberCheck
{
    public static void ThrowIfNotAboveZero(float value, string name)
    {
        if (!float.IsFinite(value) || value <= 0f)
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be an ordinary number above 0.");
        }
    }

    public static void ThrowIfNotFinite(float value, string name)
    {
        if (!float.IsFinite(value))
        {
            throw new ArgumentException($"{name} is {value}, but it must be an ordinary number.", name);
        }
    }

    public static void ThrowIfNotFinite(Vector2 value, string name)
    {
        if (!Vector2.AllWhereAllBitsSet(Vector2.IsFinite(value)))
        {
            throw new ArgumentException($"{name} is {value}, but every part must be an ordinary number.", name);
        }
    }

    public static void ThrowIfNotFinite(Vector3 value, string name)
    {
        if (!Vector3.AllWhereAllBitsSet(Vector3.IsFinite(value)))
        {
            throw new ArgumentException($"{name} is {value}, but every part must be an ordinary number.", name);
        }
    }

    /// <summary>A rotation of all zeros is what an unset value looks like, and it would flatten everything.</summary>
    public static void ThrowIfNotRotation(Quaternion value, string name)
    {
        float length = value.Length();

        if (!float.IsFinite(length) || length < 0.001f)
        {
            throw new ArgumentException(
                $"{name} is {value}, which is not a rotation. Use Quaternion.Identity for no rotation.", name);
        }
    }
}
