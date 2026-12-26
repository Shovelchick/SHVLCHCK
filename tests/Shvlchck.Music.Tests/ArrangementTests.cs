using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Files;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Tests;

public sealed class ArrangementTests
{
    /// <summary>
    /// Each line has a song with a mood and a remix, and what the editor makes of it. The notes are compared by the fingerprint
    /// of a song that consists of them.
    /// </summary>
    [Fact]
    public void EveryMoodAndRemixGivesTheNotesTempoAndFingerprintOfTheEditor()
    {
        StringBuilder differences = new();

        foreach (string line in ReferenceSongs.ReadLines("arrangements.txt"))
        {
            string actual = DescribeArrangement(line.Split('\t'));

            if (actual != line)
            {
                differences.AppendLine($"editor: {line}").AppendLine($"engine: {actual}");
            }
        }

        Assert.Empty(differences.ToString());
    }

    /// <summary>The changed tempo stands for everything in the snapshot. Arranging the song again would not give it.</summary>
    [Fact]
    public void ASavedArrangementIsPlayedWhileItFitsToTheSong()
    {
        byte[] file = ReferenceSongs.Change("electronic.json", project => project["snapshot"]!["tempoScale"] = 0.5);

        (_, Arrangement arrangement) = SongFileReader.Read(file, "song.json");

        Assert.Equal(0.5, arrangement.TempoScale);
    }

    [Fact]
    public void ASongThatWasChangedAfterwardsIsArrangedAnew()
    {
        byte[] file = ReferenceSongs.Change("electronic.json", project =>
        {
            project["snapshot"]!["tempoScale"] = 0.5;
            project["mood"]!["energy"] = -1;
            project["mood"]!["tension"] = 0;
        });

        (SongProject project, Arrangement arrangement) = SongFileReader.Read(file, "song.json");

        Assert.Equal(0.85, arrangement.TempoScale, tolerance: 1e-9);
        Assert.Equal(-1, project.Mood.Energy);
    }

    /// <summary>The editor saves no notes when the mood and the remix only change the tempo or the highest frequency.</summary>
    [Fact]
    public void ASavedArrangementWithoutNotesPlaysThoseOfTheSong()
    {
        byte[] file = ReferenceSongs.Change("retrosynth.json", project => Assert.Null(project["snapshot"]!["song"]));

        (SongProject project, Arrangement arrangement) = SongFileReader.Read(file, "song.json");

        Assert.Same(project.Score, arrangement.Score);
        Assert.Equal(1.25, arrangement.TempoScale);
        Assert.Equal(1200, arrangement.Cutoff);
    }

    /// <summary>The editor cannot play such a song either.</summary>
    [Fact]
    public void AMelodyThatAMoodMovesTooLowIsExplained()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project =>
        {
            JsonNode melody = project["song"]!["a"]!["tracks"]!.AsArray().First(track => (string)track!["role"]! == "Melody")!;
            melody["notes"]![0]!["pitch"] = 5;
            project["remix"] = "Sadder";
        });

        SongErrors.AssertIs("With 'project.mood' and 'project.remix', some notes get a pitch below 0 or above 127.", file);
    }

    /// <summary>Makes the same line as tools/Shvlchck.SongReferences from the values at its start.</summary>
    private static string DescribeArrangement(string[] values)
    {
        const int FingerprintLength = 16;
        SongProject project = SongFileReader.Read(ReferenceSongs.ReadBytes(values[0]), values[0]).Project;
        Mood mood = new(ParseNumber(values[1]), ParseNumber(values[2]), ParseNumber(values[3]));
        Remix remix = Enum.Parse<Remix>(values[4]);
        Arrangement arrangement = Arranger.Arrange(project.Score, mood, remix);
        string fingerprint = Fingerprint.Create(project.Score, mood, remix)[..FingerprintLength];
        string newFingerprint = Fingerprint.Create(arrangement.Score, mood, remix)[..FingerprintLength];
        IEnumerable<object> newValues =
            [.. values[..4], remix, fingerprint, arrangement.TempoScale, arrangement.Cutoff, newFingerprint];
        return string.Join('\t', newValues.Select(value => Convert.ToString(value, CultureInfo.InvariantCulture)));
    }

    private static float ParseNumber(string text)
    {
        return float.Parse(text, CultureInfo.InvariantCulture);
    }
}
