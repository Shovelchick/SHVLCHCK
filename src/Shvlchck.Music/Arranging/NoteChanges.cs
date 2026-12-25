using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Arranging;

/// <summary>The ways in which the notes of one part are changed.</summary>
internal static class NoteChanges
{
    private const int Step = MusicTime.TicksPerStep;
    private const int HalfBeat = MusicTime.TicksPerBeat / 2;
    private const int Beat = MusicTime.TicksPerBeat;
    private const int Bar = MusicTime.TicksPerBar;

    /// <summary>Notes end a little before the next one starts.</summary>
    private const int GapBetweenNotes = Step / 4;

    private const int ClosedHat = 42;
    private const int OpenHat = 46;
    private const int AddedHatVelocity = 40;

    /// <summary>Keeps the notes on strong beats, and holds each until the next one.</summary>
    public static IEnumerable<Note> KeepStrongBeats(SongLayer role, IEnumerable<Note> notes)
    {
        if (role == SongLayer.Percussion)
        {
            return [];
        }

        if (role == SongLayer.Drums)
        {
            return notes.Where(note => note.Start % Beat == 0);
        }

        int distance = role is SongLayer.Melody or SongLayer.CounterMelody ? Beat : Beat * 2;
        List<Note> keptNotes = [.. notes.Where(note => note.Start % distance == 0)];
        List<int> starts = [.. keptNotes.Select(note => note.Start).Distinct().Order()];
        return keptNotes.Select(note => HoldUntilNext(note, starts));
    }

    private static Note HoldUntilNext(Note note, List<int> starts)
    {
        int end = ((note.Start / Bar) + 1) * Bar;
        int next = starts.Find(start => start > note.Start);

        if (next > 0)
        {
            end = Math.Min(next, end);
        }

        return note with { Length = Math.Max(note.Length, end - note.Start - GapBetweenNotes) };
    }

    /// <summary>Adds a hat to every step without one, and plays long notes in two parts. A pad stays as it is.</summary>
    public static IEnumerable<Note> FillGaps(SongLayer role, IEnumerable<Note> notes, int tonic, Mode mode)
    {
        return role switch
        {
            SongLayer.Percussion or SongLayer.Pad => notes,
            SongLayer.Drums => AddHats([.. notes]),
            _ => notes.SelectMany(note => SplitInTwo(note, role, tonic, mode)),
        };
    }

    private static IEnumerable<Note> AddHats(List<Note> notes)
    {
        HashSet<int> hatStarts = [.. notes.Where(note => note.Pitch is ClosedHat or OpenHat).Select(note => note.Start)];
        IEnumerable<Note> addedHats =
            from bar in notes.Select(note => note.Start / Bar).Distinct()
            from step in Enumerable.Range(0, MusicTime.StepsPerBar)
            let start = (bar * Bar) + (step * Step)
            where !hatStarts.Contains(start)
            select new Note(start, Step / 2, ClosedHat, AddedHatVelocity);
        return notes.Concat(addedHats);
    }

    private static IEnumerable<Note> SplitInTwo(Note note, SongLayer role, int tonic, Mode mode)
    {
        int half = (note.Length + GapBetweenNotes) / 2 / Step * Step;
        int shortestHalf = role == SongLayer.Harmony ? Step : HalfBeat;

        if (half < shortestHalf)
        {
            return [note];
        }

        int secondPitch = role switch
        {
            SongLayer.Bass => note.Pitch + 12,
            SongLayer.Melody or SongLayer.CounterMelody => Scales.GetNextPitch(note.Pitch, tonic, mode),
            _ => note.Pitch,
        };
        Note second = new(note.Start + half, note.Length - half, secondPitch, note.Velocity - 8);
        return [note with { Length = half - GapBetweenNotes }, second];
    }

    /// <summary>Plays each note again and again, twice in every beat.</summary>
    public static IEnumerable<Note> RepeatInHalfBeats(IEnumerable<Note> notes)
    {
        return notes.SelectMany(note =>
        {
            int count = Math.Max(1, (note.Length + GapBetweenNotes) / HalfBeat);
            return count == 1
                ? [note]
                : Enumerable.Range(0, count).Select(index =>
                    note with { Start = note.Start + (index * HalfBeat), Length = HalfBeat - GapBetweenNotes });
        });
    }

    /// <summary>Adds a quiet seventh above the lowest note at the start of each bar.</summary>
    public static IEnumerable<Note> AddSevenths(IEnumerable<Note> notes, int tonic, Mode mode)
    {
        List<Note> originalNotes = [.. notes];
        IEnumerable<Note> sevenths = originalNotes
            .Where(note => note.Start % Bar == 0)
            .GroupBy(note => note.Start)
            .Select(chord => MakeSeventh(chord.MinBy(note => note.Pitch), tonic, mode))
            .Where(seventh => !originalNotes.Any(note => note.Start == seventh.Start && note.Pitch == seventh.Pitch));
        return originalNotes.Concat(sevenths);
    }

    private static Note MakeSeventh(Note root, int tonic, Mode mode)
    {
        const int DegreesToTheSeventh = 6;
        int pitch = root.Pitch;

        for (int degree = 0; degree < DegreesToTheSeventh; degree++)
        {
            pitch = Scales.GetNextPitch(pitch, tonic, mode);
        }

        return root with { Pitch = pitch, Velocity = root.Velocity * 2 / 3 };
    }

    /// <summary>Plays the first half of each bar over the whole bar.</summary>
    public static IEnumerable<Note> PlayAtHalfSpeed(IEnumerable<Note> notes)
    {
        return notes
            .Where(note => note.Start % Bar < Bar / 2)
            .Select(note => note with
            {
                Start = (note.Start / Bar * Bar) + (note.Start % Bar * 2),
                Length = note.Length * 2,
            });
    }

    /// <summary>Moves notes in the middle of a beat to two thirds of it.</summary>
    public static IEnumerable<Note> Swing(IEnumerable<Note> notes)
    {
        return notes.Select(note => note.Start % Beat == HalfBeat ? note with { Start = note.Start + (Beat / 6) } : note);
    }
}
