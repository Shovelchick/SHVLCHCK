namespace Shvlchck.Music.Notes;

/// <summary>Calculates with the notes of a key. A tonic is the first note of a key, from 0 for C to 11 for B.</summary>
internal static class Scales
{
    private const int SemitonesPerOctave = 12;
    private const int NotesPerOctave = 7;

    /// <summary>The steps from the tonic to each note, in the order of <see cref="Mode"/>.</summary>
    private static readonly int[][] Steps =
    [
        [0, 2, 4, 5, 7, 9, 11],
        [0, 2, 4, 5, 7, 9, 10],
        [0, 2, 3, 5, 7, 9, 10],
        [0, 2, 3, 5, 7, 8, 10],
    ];

    /// <summary>Gives the pitch of a note of the scale. Degrees outside 0 to 6 are in the octaves around it.</summary>
    /// <param name="rootPitch">The pitch of degree 0.</param>
    /// <param name="mode">The scale.</param>
    /// <param name="degree">The place in the scale, where 0 is the first note.</param>
    public static int GetPitch(int rootPitch, Mode mode, int degree)
    {
        int octave = (int)Math.Floor((double)degree / NotesPerOctave);
        return rootPitch + (SemitonesPerOctave * octave) + Steps[(int)mode][degree - (NotesPerOctave * octave)];
    }

    /// <summary>Gives the same place of another scale. A pitch that is not in the first scale stays as it is.</summary>
    public static int MoveToMode(int pitch, int tonic, Mode from, Mode to)
    {
        int step = GetStep(pitch, tonic);
        int degree = Array.IndexOf(Steps[(int)from], step);
        return degree < 0 ? pitch : pitch - step + Steps[(int)to][degree];
    }

    /// <summary>Gives the next higher pitch that is in the scale.</summary>
    public static int GetNextPitch(int pitch, int tonic, Mode mode)
    {
        do
        {
            pitch++;
        }
        while (!Steps[(int)mode].Contains(GetStep(pitch, tonic)));

        return pitch;
    }

    private static int GetStep(int pitch, int tonic)
    {
        return (((pitch - tonic) % SemitonesPerOctave) + SemitonesPerOctave) % SemitonesPerOctave;
    }
}
