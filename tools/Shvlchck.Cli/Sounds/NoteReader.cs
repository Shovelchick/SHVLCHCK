namespace Shvlchck.Cli.Sounds;

/// <summary>Reads a row of notes, such as "C4 E4 - F#5".</summary>
internal static class NoteReader
{
    /// <summary>Twelve of these steps together make one octave, which doubles the pitch.</summary>
    private const double HalfStep = 1.0594630943592953;

    private const double PitchOfA4 = 440d;
    private const int HalfStepsInOctave = 12;
    private const int LowestOctave = 1;
    private const int HighestOctave = 8;

    /// <summary>How many half steps each note is above the C below it.</summary>
    private static readonly Dictionary<char, int> HalfStepsAboveC = new()
    {
        ['C'] = 0, ['D'] = 2, ['E'] = 4, ['F'] = 5, ['G'] = 7, ['A'] = 9, ['B'] = 11,
    };

    /// <summary>Gives the pitch of each note in vibrations per second, or null for a pause.</summary>
    /// <exception cref="SoundDescriptionException">
    /// Thrown when something in the row is not a note.
    /// </exception>
    public static double?[] Read(string notes)
    {
        string[] words = notes.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.Length == 0
            ? throw new SoundDescriptionException("'notes' is empty. Write notes with spaces between them, such as \"C4 E4 - G4\".")
            : [.. words.Select(ReadNote)];
    }

    private static double? ReadNote(string word)
    {
        if (word == "-")
        {
            return null;
        }

        int octave = word[^1] - '0';
        int change = word.Length == 3 ? ReadChange(word[1]) : 0;
        bool isNote = word.Length is 2 or 3
            && HalfStepsAboveC.ContainsKey(word[0])
            && (word.Length == 2 || change != 0)
            && octave is >= LowestOctave and <= HighestOctave;

        if (!isNote)
        {
            throw new SoundDescriptionException(
                $"'{word}' in 'notes' is not a note. Write a letter from A to G, then # or b if it needs one, then the octave from "
                    + $"{LowestOctave} to {HighestOctave}, such as C4, F#5 or Bb3. A pause is -.");
        }

        int halfStepsAboveA4 =
            ((octave - 4) * HalfStepsInOctave) + HalfStepsAboveC[word[0]] + change - HalfStepsAboveC['A'];
        return GetPitch(halfStepsAboveA4);
    }

    private static int ReadChange(char sign)
    {
        return sign switch
        {
            '#' => 1,
            'b' => -1,
            _ => 0,
        };
    }

    /// <summary>Only multiplies and divides, because the result of Math.Pow is not the same on every computer.</summary>
    private static double GetPitch(int halfStepsAboveA4)
    {
        double pitch = PitchOfA4;

        for (int step = 0; step < Math.Abs(halfStepsAboveA4); step++)
        {
            pitch = halfStepsAboveA4 > 0 ? pitch * HalfStep : pitch / HalfStep;
        }

        return pitch;
    }
}
