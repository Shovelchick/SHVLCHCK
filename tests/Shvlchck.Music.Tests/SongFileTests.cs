using System.Text;
using System.Text.Json.Nodes;
using Shvlchck.Music.Files;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Tests;

/// <summary>Reads files that lack something or have a mistake.</summary>
public sealed class SongFileTests
{
    [Fact]
    public void WhatAFileLeavesOutIsPutInAsByTheEditor()
    {
        foreach (string line in ReferenceSongs.ReadLines("sparse.samples.txt"))
        {
            (string style, string expected) = (line[..line.IndexOf('\t')], line[(line.IndexOf('\t') + 1)..]);
            byte[] file = ReferenceSongs.Change(ReferenceSongs.Sparse, project => project["style"] = style);

            float[] samples = ReferenceSongs.Render(ReferenceSongs.Read(file));

            SampleSummary.Parse(expected).AssertIsEqual(samples, $"in a file without most settings, in the style {style}");
        }
    }

    [Fact]
    public void ASongWithoutABreakGetsOneFromItsFirstSection()
    {
        Score score = Read(ReferenceSongs.ReadBytes(ReferenceSongs.Sparse)).Score;

        Assert.Equal(score.A.Bars, score.Break.Bars);
        Assert.Empty(score.Break.Tracks.Single(track => track.Role == SongLayer.Drums).Notes);
        Assert.Empty(score.Break.Tracks.Single(track => track.Role == SongLayer.Melody).Notes);
        Assert.NotEmpty(score.Break.Tracks.Single(track => track.Role == SongLayer.Bass).Notes);
    }

    [Fact]
    public void ASongWithoutStatesGetsThoseOfTheEditor()
    {
        SongProject project = Read(ReferenceSongs.ReadBytes(ReferenceSongs.Sparse));

        Assert.Equal(
            ["exploration", "combat", "low health", "safe", "stealth", "chase", "boss", "paused"],
            project.States.Select(state => state.Name));
        Assert.Equal(new LayerThresholds(), project.Layers);
    }

    [Fact]
    public void ASongKeepsItsOwnStates()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project =>
        {
            JsonArray states = project["states"]!.AsArray();
            states.RemoveAt(6);
            states[0]!["intensity"] = 0.25;
            states.Add(new JsonObject { ["name"] = "shop", ["intensity"] = 1, ["cutoff"] = 900, ["muted"] = new JsonArray("Bass") });
        });

        IReadOnlyList<StateSettings> states = Read(file).States;

        Assert.Equal(0.25f, states[0].Intensity);
        Assert.Equal([SongLayer.Bass], states.Single(state => state.Name == "shop").Muted);
        Assert.Contains(states, state => state.Name == "boss");
    }

    [Fact]
    public void EveryStingerIsReadWithItsVersions()
    {
        SongProject project = Read(ReferenceSongs.ReadBytes("chiptune.json"));

        Assert.Equal(Enum.GetValues<StingerKind>(), project.Stingers.Keys.Order());
        Assert.All(project.Stingers.Values, versions => Assert.Equal([1, 2, 3], versions.Select(version => version.Bars)));
    }

    /// <summary>Every mistake has a different place, so none of them can hide another.</summary>
    [Theory]
    [InlineData("tempo", "0", "'project.tempo' is 0. It must be a whole number, 1 or more.")]
    [InlineData("octave", "3", "'project.octave' is 3. It must be a whole number from -2 to 2.")]
    [InlineData("remix", "\"Louder\"", "'project.remix' is \"Louder\". It must be names of remixes")]
    [InlineData("mood.energy", "1.5", "'project.mood.energy' is 1.5. It must be a number from -1 to 1.")]
    [InlineData("weather", "1", "There is no value named \"weather\" in 'project'.")]
    [InlineData("song.tonic", "12", "'project.song.tonic' is 12. It must be a whole number from 0 to 11.")]
    [InlineData("song.mode", "\"Lydian\"", "'project.song.mode' is \"Lydian\". It must be one of these names: \"Major\",")]
    [InlineData("song.b.chords", "[1, 2]", "'project.song.b.chords' has 2 chords, but 'bars' is 1.")]
    [InlineData("song.b.chords.0", "7", "'project.song.b.chords[0]' is 7. It must be a whole number from 0 to 6.")]
    [InlineData("song.b.tracks.0.role", "\"Bass\"", "'project.song.b.tracks' has no part \"Drums\". Add it")]
    [InlineData("song.a.tracks.1.notes.0.start", "3840", "'project.song.a.tracks[1].notes[0].start' is 3840. It must be less than 3840")]
    [InlineData("song.a.tracks.1.notes.0.pitch", "128", "'project.song.a.tracks[1].notes[0].pitch' is 128.")]
    [InlineData("states.3.name", "\"exploration\"", "'project.states[3].name' is \"exploration\", as in a state before it.")]
    [InlineData("states.3.name", "\" \"", "'project.states[3].name' is empty.")]
    [InlineData("states.3.muted", "[\"Pad\", \"Pad\"]", "'project.states[3].muted' names a part more than once.")]
    [InlineData("states.3.cutoff", "0", "'project.states[3].cutoff' is 0. It must be more than 0.")]
    [InlineData("stingerDefinitions.Danger.notes.0.role", "\"Pad\"", "'project.stingerDefinitions.Danger.notes[0].role' is \"Pad\".")]
    [InlineData("stingerDefinitions.Danger.notes.0.step", "16", "Danger.notes[0].step' is 16. It must be less than 16")]
    [InlineData("stingerDefinitions.Danger.notes.0.length", "17", "Danger.notes[0].length' is 17, but the stinger ends 16 steps after")]
    [InlineData("stingerDefinitions.Danger.notes.0.root", "115", "Danger.notes[0]' gets a pitch below 0 or above 127 in some keys")]
    [InlineData("stingerDefinitions.Danger.alternates", "[{ \"bars\": 1, \"notes\": [], \"drums\": [] }]", "alternates' has the wrong number of versions, which is 1.")]
    [InlineData("stingerDefinitions.Danger.drums.0.step", "20", "Danger.drums[0].step' is 20. It must be less than 16")]
    [InlineData("stingerDefinitions.Applause", "{ \"bars\": 1, \"notes\": [], \"drums\": [], \"alternates\": [] }", "has a stinger named \"Applause\", which does not exist.")]
    public void AMistakeIsExplainedWithItsPlace(string path, string value, string expected)
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project => SetValue(project, path, JsonNode.Parse(value)));

        // Two parts with the same role are also one part too many.
        string[] mistakes = SongErrors.ReadLines(file);
        Assert.Contains(mistakes, mistake => mistake.Contains(expected, StringComparison.Ordinal));
        Assert.True(mistakes.Length == 1 || path.EndsWith("role", StringComparison.Ordinal), string.Join('\n', mistakes));
    }

    /// <summary>A song has thousands of lines, so a path alone would not help to find a mistake.</summary>
    [Fact]
    public void TheLineOfAMistakeIsNamed()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project => SetValue(project, "states.3.name", "combat"));
        string[] lines = Encoding.UTF8.GetString(file).Split('\n');
        int expectedLine = Array.FindLastIndex(lines, line => line.Contains("\"combat\"")) + 1;

        SongErrors.AssertIs($"song.json, line {expectedLine}: ", file);
    }

    [Fact]
    public void AllMistakesAreListed()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project =>
        {
            SetValue(project, "states.3.name", "combat");
            SetValue(project, "song.outro.chords", new JsonArray());
            SetValue(project, "stingerDefinitions.Victory.alternates.1.drums.0.step", 99);
        });

        Assert.Equal(3, SongErrors.ReadLines(file).Length);
    }

    [Fact]
    public void AStateThatEverySongNeedsCannotBeMissing()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project => project["states"]!.AsArray().RemoveAt(1));

        SongErrors.AssertIs("'project.states' has no state named \"combat\".", file);
    }

    [Fact]
    public void MissingStingersAreExplained()
    {
        byte[] file = ReferenceSongs.Change("chiptune.json", project =>
        {
            project["stingerDefinitions"]!.AsObject().Remove("Victory");
            project["stingerDefinitions"]!.AsObject().Remove("LowTime");
        });

        SongErrors.AssertIs("has no stinger with these names: Victory, LowTime. Every song needs them. Open the file in", file);
    }

    /// <summary>A song with an unknown style works, as long as nothing has to be taken from the style.</summary>
    [Fact]
    public void AnUnknownStyleIsAMistakeOnlyWhenItIsNeeded()
    {
        byte[] complete = ReferenceSongs.Change("chiptune.json", project => project["style"] = "My own");
        byte[] sparse = ReferenceSongs.Change(ReferenceSongs.Sparse, project => project["style"] = "My own");

        Assert.NotNull(ReferenceSongs.Read(complete));
        SongErrors.AssertIs("'project.style' is \"My own\", and the file has no sound or mixer settings for some parts.", sparse);
    }

    [Theory]
    [InlineData("4", "It must be 5. The file was saved by an older version of the Soundtrack Editor. Open it in the current one")]
    [InlineData("6", "It must be 5. The file was saved by a newer version of the Soundtrack Editor than this engine knows")]
    public void AFileOfAnotherVersionIsExplained(string version, string expected)
    {
        string file = Encoding.UTF8.GetString(ReferenceSongs.ReadBytes("chiptune.json"));

        SongErrors.AssertIs(expected, Encoding.UTF8.GetBytes(file.Replace("\"schemaVersion\":5", $"\"schemaVersion\":{version}")));
    }

    [Fact]
    public void TheOldestFilesWereZipFiles()
    {
        SongErrors.AssertIs("saved by an older version of the Soundtrack Editor", "PK\u0003\u0004 and so on"u8.ToArray());
    }

    [Fact]
    public void AFileWithoutAVersionIsExplained()
    {
        string file = Encoding.UTF8.GetString(ReferenceSongs.ReadBytes("chiptune.json"));

        SongErrors.AssertIs("'schemaVersion' is missing. It must be 5.", Encoding.UTF8.GetBytes(file.Replace("\"schemaVersion\":5,", "")));
    }

    private static SongProject Read(byte[] file)
    {
        return SongFileReader.Read(file, "song.json").Project;
    }

    /// <summary>Changes one value. The path has the names and numbers on the way to it, with dots between them.</summary>
    private static void SetValue(JsonObject project, string path, JsonNode? value)
    {
        string[] steps = path.Split('.');
        JsonNode group = project;

        foreach (string step in steps[..^1])
        {
            group = group is JsonArray list ? list[int.Parse(step)]! : group[step]!;
        }

        if (group is JsonArray lastList)
        {
            lastList[int.Parse(steps[^1])] = value;
        }
        else
        {
            group[steps[^1]] = value;
        }
    }
}
