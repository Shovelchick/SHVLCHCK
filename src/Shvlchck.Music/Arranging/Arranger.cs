using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Arranging;

/// <summary>Turns a mood and a remix into changes to the notes, the tempo and the highest frequency.</summary>
/// <remarks>
/// It must give the same notes in the same order as the editor's arranger, because the order decides which synth voice plays
/// a note.
/// </remarks>
internal static class Arranger
{
    /// <summary>High enough to change nothing that can be heard.</summary>
    private const float OpenCutoff = 16_000;

    private const float SadCutoff = 3500;
    private const float MuffledCutoff = 1200;

    private const int SemitonesPerOctave = 12;

    /// <summary>The remixes that change notes, and not only the tempo or the highest frequency.</summary>
    private const Remix RemixesWithOtherNotes =
        Remix.Simple | Remix.Complex | Remix.HalfTime | Remix.Swing | Remix.Happier;

    public static Arrangement Arrange(Score score, Mood mood, Remix remix)
    {
        remix = RemoveOpposites(remix);
        bool isHappier = remix.HasFlag(Remix.Happier);
        bool hasLowMelody = remix.HasFlag(Remix.Sadder) || (mood.Brightness <= -0.5f && !isHappier);
        Mode mode = ChooseMode(score.Mode, mood, hasLowMelody, isHappier);

        bool keepsNotes = mood.Energy == 0
            && mood.Tension == 0
            && mode == score.Mode
            && !hasLowMelody
            && (remix & RemixesWithOtherNotes) == 0;

        if (!keepsNotes)
        {
            int melodyShift = (isHappier ? SemitonesPerOctave : 0) - (hasLowMelody ? SemitonesPerOctave : 0);
            Score original = score;
            score = original.ChangeSections(section => section with
            {
                Tracks = [.. section.Tracks.Select(track => ChangeTrack(track, original, mood, remix, mode, melodyShift))],
            });
            score = score with { Mode = mode };
        }

        return new Arrangement(score, GetTempoScale(mood, remix), GetCutoff(mood, remix));
    }

    /// <summary>Two remixes that say the opposite cancel each other.</summary>
    private static Remix RemoveOpposites(Remix remix)
    {
        ReadOnlySpan<Remix> oppositePairs =
            [Remix.Simple | Remix.Complex, Remix.Slower | Remix.Faster, Remix.Sadder | Remix.Happier];

        foreach (Remix pair in oppositePairs)
        {
            if (remix.HasFlag(pair))
            {
                remix &= ~pair;
            }
        }

        return remix;
    }

    private static Mode ChooseMode(Mode original, Mood mood, bool hasLowMelody, bool isHappier)
    {
        if (hasLowMelody)
        {
            return Mode.Minor;
        }

        return isHappier || mood.Brightness >= 0.5f ? Mode.Major : original;
    }

    private static double GetTempoScale(Mood mood, Remix remix)
    {
        double scale = (1 + (0.15 * mood.Energy)) * (1 + (0.05 * mood.Tension));

        if (remix.HasFlag(Remix.Slower))
        {
            scale *= 0.75;
        }

        if (remix.HasFlag(Remix.Sadder))
        {
            scale *= 0.85;
        }

        if (remix.HasFlag(Remix.Faster))
        {
            scale *= 1.25;
        }

        if (remix.HasFlag(Remix.Happier))
        {
            scale *= 1.1;
        }

        return scale;
    }

    private static float GetCutoff(Mood mood, Remix remix)
    {
        float cutoff = mood.Brightness < 0 ? OpenCutoff * MathF.Pow(2, 3 * mood.Brightness) : OpenCutoff;

        if (remix.HasFlag(Remix.Sadder))
        {
            cutoff = Math.Min(cutoff, SadCutoff);
        }

        if (remix.HasFlag(Remix.Muffled))
        {
            cutoff = Math.Min(cutoff, MuffledCutoff);
        }

        return cutoff;
    }

    private static Track ChangeTrack(Track track, Score score, Mood mood, Remix remix, Mode mode, int melodyShift)
    {
        SongLayer role = track.Role;
        IEnumerable<Note> changedNotes = ChangeRhythm(track, score, mood, remix).Select(note => note with
        {
            Velocity = Math.Clamp((int)Math.Round(note.Velocity * (1 + (0.2 * mood.Energy))), 1, 127),
            Pitch = role.IsDrums()
                ? note.Pitch
                : Scales.MoveToMode(note.Pitch, score.Tonic, score.Mode, mode) + (role == SongLayer.Melody ? melodyShift : 0),
        });
        return new Track(role, [.. changedNotes.OrderBy(note => note.Start).ThenBy(note => note.Pitch)]);
    }

    /// <summary>Adds, removes and moves notes. Each change works on what the ones before it made.</summary>
    private static IEnumerable<Note> ChangeRhythm(Track track, Score score, Mood mood, Remix remix)
    {
        SongLayer role = track.Role;
        IEnumerable<Note> notes = track.Notes;

        if (remix.HasFlag(Remix.Simple))
        {
            notes = NoteChanges.KeepStrongBeats(role, notes);
        }

        if (remix.HasFlag(Remix.Complex))
        {
            notes = NoteChanges.FillGaps(role, notes, score.Tonic, score.Mode);
        }

        notes = FollowEnergy(role, notes, score, mood.Energy);
        notes = FollowTension(role, notes, score, mood.Tension);

        if (remix.HasFlag(Remix.HalfTime) && role.IsDrums())
        {
            notes = NoteChanges.PlayAtHalfSpeed(notes);
        }

        if (remix.HasFlag(Remix.Swing) && role != SongLayer.Pad)
        {
            notes = NoteChanges.Swing(notes);
        }

        return notes;
    }

    private static IEnumerable<Note> FollowEnergy(SongLayer role, IEnumerable<Note> notes, Score score, float energy)
    {
        if (role == SongLayer.Percussion && energy < -0.66f)
        {
            return [];
        }

        if (role.IsDrums() && energy < -0.33f)
        {
            return NoteChanges.KeepStrongBeats(role, notes);
        }

        return role == SongLayer.Drums && energy > 0.33f
            ? NoteChanges.FillGaps(role, notes, score.Tonic, score.Mode)
            : notes;
    }

    private static IEnumerable<Note> FollowTension(SongLayer role, IEnumerable<Note> notes, Score score, float tension)
    {
        if (role is SongLayer.Bass or SongLayer.Harmony && tension < -0.33f)
        {
            return NoteChanges.KeepStrongBeats(role, notes);
        }

        if (tension <= 0.33f)
        {
            return notes;
        }

        return role switch
        {
            SongLayer.Bass => NoteChanges.RepeatInHalfBeats(notes),
            SongLayer.Harmony or SongLayer.Pad => NoteChanges.AddSevenths(notes, score.Tonic, score.Mode),
            _ => notes,
        };
    }
}
