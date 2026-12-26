namespace Shvlchck.Music.Rendering;

/// <summary>Sound waves that several instruments use.</summary>
internal static class Waves
{
    /// <summary>Gives the height of a triangle wave, from -1 to 1.</summary>
    /// <param name="phase">The place in the wave. Each whole number starts another one.</param>
    public static double GetTriangle(double phase)
    {
        return (4 * Math.Abs(phase - Math.Floor(phase) - 0.5)) - 1;
    }
}
