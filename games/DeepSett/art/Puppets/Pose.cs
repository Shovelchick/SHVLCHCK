namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>How the person stands in one picture.</summary>
internal sealed class Pose
{
    private readonly float[] values = new float[Enum.GetValues<PoseChannel>().Length];

    public float this[PoseChannel channel]
    {
        get => values[(int)channel];
        set => values[(int)channel] = value;
    }

    /// <summary>Gives a pose between two others.</summary>
    /// <param name="from">The pose at 0.</param>
    /// <param name="to">The pose at 1.</param>
    /// <param name="share">How far it is on the way.</param>
    public static Pose Mix(Pose from, Pose to, float share)
    {
        Pose mixed = new();

        for (int index = 0; index < mixed.values.Length; index++)
        {
            mixed.values[index] = float.Lerp(from.values[index], to.values[index], share);
        }

        return mixed;
    }
}
