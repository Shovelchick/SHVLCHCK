using System.Numerics;

namespace Shvlchck.Physics;

/// <summary>Finds numbers that make no sense where they enter the physics, before they can spread.</summary>
internal static class NumberCheck
{
    public static PreciseVector ToExact(Vector3 value, string name)
    {
        ThrowIfNotFinite(value, name);
        return PreciseVector.From(value);
    }

    public static void ThrowIfNotFinite(Vector3 value, string name)
    {
        if (!(float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z)))
        {
            throw new ArgumentException($"{name} is {value}, but every part must be an ordinary number.", name);
        }
    }

    public static void ThrowIfNotAboveZero(float value, string name)
    {
        if (!(value > 0f && float.IsFinite(value)))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be an ordinary number above 0.");
        }
    }

    public static void ThrowIfBelowZero(float value, string name)
    {
        if (!(value >= 0f && float.IsFinite(value)))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be 0 or an ordinary number above it.");
        }
    }

    public static void ThrowIfNotShare(float value, string name)
    {
        if (!(value >= 0f && value <= 1f))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be a number from 0 to 1.");
        }
    }
}
