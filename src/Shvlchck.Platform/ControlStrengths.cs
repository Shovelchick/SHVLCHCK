using Shvlchck.Core;

namespace Shvlchck.Platform;

/// <summary>How far each control of one device is pressed, from 0 to 1.</summary>
/// <remarks>
/// A quick tap can start and end between two simulation steps. It is remembered until the next step, so that no press is
/// ever lost.
/// </remarks>
internal sealed class ControlStrengths
{
    private readonly float[] current = new float[ControlTable.ControlCount];

    /// <summary>The highest strength that each control rose to since the last step, or 0 when it did not rise.</summary>
    private readonly float[] raised = new float[ControlTable.ControlCount];

    public void Set(InputControl control, float strength)
    {
        int index = (int)control;

        if (strength > current[index])
        {
            raised[index] = Math.Max(raised[index], strength);
        }

        current[index] = strength;
    }

    public float Get(InputControl control)
    {
        return Math.Max(current[(int)control], raised[(int)control]);
    }

    public void ReleaseAll()
    {
        Array.Clear(current);
    }

    /// <summary>Forgets the taps that the step has seen.</summary>
    public void EndStep()
    {
        Array.Clear(raised);
    }
}
