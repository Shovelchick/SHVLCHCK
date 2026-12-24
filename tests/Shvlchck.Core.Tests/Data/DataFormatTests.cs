using System.Numerics;
using System.Text;
using System.Text.Json.Serialization;
using Shvlchck.Core.Data;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Core.Tests.Data;

public sealed partial class DataFormatTests
{
    private static readonly DataFileIndex OtherFiles = new(["art/wall.png"]);

    [Fact]
    public void EveryKindOfValueIsRead()
    {
        LevelFile level = Read(LevelFile.Good);

        Assert.Equal("First", level.Name);
        Assert.False(level.IsSecret);
        Assert.Equal(7.5f, level.BallSpeed);
        Assert.Equal(3, level.Lives);
        Assert.Equal(Mood.VeryCalm, level.Mood);
        Assert.Equal("art/wall.png", level.Picture);
        Assert.Equal(new Color(43 / 255f, 43 / 255f, 43 / 255f, 128 / 255f), level.Background);
        Assert.Equal([new Brick { Color = "red", Hits = 1 }, new Brick { Color = "blue", Hits = 2 }], level.Bricks);
        Assert.Equal(300, level.Scores["gold"]);
        Assert.Null(level.Hint);
        Assert.Null(level.TimeLimit);
    }

    [Fact]
    public void WhatIsWrittenCanBeReadAgain()
    {
        LevelFile level = Read(LevelFile.Good) with { Hint = "Größe \"3\"", TimeLimit = 60 };

        string json = Encoding.UTF8.GetString(LevelFile.Format.Write(level));
        LevelFile again = Read(json);

        Assert.Contains("\"formatVersion\": 2", json);
        Assert.Contains("Größe", json);
        Assert.Contains("\"#2b2b2b80\"", json);
        Assert.Equal(level.Hint, again.Hint);
        Assert.Equal(level.TimeLimit, again.TimeLimit);
        Assert.Equal(level.Bricks, again.Bricks);
    }

    [Fact]
    public void ValuesThatAreNullAreLeftOut()
    {
        Assert.DoesNotContain("hint", Encoding.UTF8.GetString(LevelFile.Format.Write(Read(LevelFile.Good))));
    }

    [Fact]
    public void AnErrorListsEveryMistakeAfterTheCode()
    {
        string bad = LevelFile.Good.Replace("\"lives\": 3", "\"lives\": 30").Replace("7.5", "true");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read(bad));

        Assert.Equal("SHV3001", error.Code);
        Assert.Contains("level.json, line 6: 'ballSpeed' is true.", error.Message);
        Assert.Contains("level.json, line 7: 'lives' is 30.", error.Message);
    }

    [Fact]
    public void TheSavedSchemaOfGameFilesIsCurrent()
    {
        SavedSchema.AssertAreCurrent((GameFile.Format.CreateSchema(), "schemas/game.schema.json"));
    }

    [Fact]
    public void TheSavedSchemaOfInputFilesIsCurrent()
    {
        SavedSchema.AssertAreCurrent((InputFile.Format.CreateSchema(), "schemas/input.schema.json"));
    }

    [Fact]
    public void ASchemaKeepsEveryRule()
    {
        AssertSurvivesSchema(LevelFile.Format);
        AssertSurvivesSchema(GameFile.Format);
        AssertSurvivesSchema(InputFile.Format);
    }

    [Theory]
    [InlineData("\"type\": \"boolean\"", "\"type\": \"boolean\", \"oneOf\": []")]
    [InlineData("\"additionalProperties\": false", "\"additionalProperties\": true")]
    [InlineData("\"type\": \"boolean\"", "\"type\": \"null\"")]
    [InlineData("\"const\": 2", "\"type\": \"integer\"")]
    [InlineData("\"title\"", "title")]
    public void ASchemaThatWasChangedByHandIsRefused(string original, string changed)
    {
        string schema = LevelFile.Format.CreateSchema();
        Assert.Contains(original, schema);

        Assert.Throws<FormatException>(() => SchemaReader.Read(Encoding.UTF8.GetBytes(schema.Replace(original, changed))));
    }

    [Fact]
    public void TypesThatCannotWorkAreExplainedToTheProgrammer()
    {
        AssertRefused("needs a [DataValue", new DataFormat<Undescribed>("a", 1, "A.", BadJson.Default.Undescribed));
        AssertRefused("data files do not support", new DataFormat<Dated>("a", 1, "A.", BadJson.Default.Dated));
        AssertRefused("Placed.place is a System.Numerics.Vector2", new DataFormat<Placed>("a", 1, "A.", BadJson.Default.Placed));
        AssertRefused("contains itself", new DataFormat<Endless>("a", 1, "A.", BadJson.Default.Endless));
        AssertRefused("cannot be set", new DataFormat<Calculated>("a", 1, "A.", BadJson.Default.Calculated));
        AssertRefused("needs both Pattern and PatternMeaning", new DataFormat<Unexplained>("a", 1, "A.", BadJson.Default.Unexplained));
        AssertRefused("DataEnumConverter<DayOfWeek>", new DataFormat<Weekly>("a", 1, "A.", BadJson.Default.Weekly));
        AssertRefused("must start with a lowercase letter", new DataFormat<Weekly>("a", 1, "A.", CapitalJson.Default.Weekly));
    }

    private static void AssertSurvivesSchema<T>(DataFormat<T> format)
        where T : class
    {
        string schema = format.CreateSchema();
        DataFileShape shape = SchemaReader.Read(Encoding.UTF8.GetBytes(schema));

        Assert.Equal(schema, SchemaWriter.Write(shape));
    }

    private static void AssertRefused<T>(string expectedMessage, DataFormat<T> format)
        where T : class
    {
        Assert.Contains(expectedMessage, Assert.Throws<NotSupportedException>(format.CreateSchema).Message);
    }

    private static LevelFile Read(string json)
    {
        return LevelFile.Format.Read(Encoding.UTF8.GetBytes(json), "level.json", OtherFiles, "SHV3001");
    }

    internal sealed record Undescribed(string Name);

    internal sealed record Placed([property: DataValue("A place.")] Vector2 Place);

    internal sealed record Dated([property: DataValue("A day.")] DateTime Day);

    internal sealed record Endless([property: DataValue("The next one.")] Endless Next, [property: DataValue("A number.")] int Number);

    internal sealed record Calculated
    {
        [DataValue("The total.")]
        public int Total => 3;
    }

    internal sealed record Unexplained([property: DataValue("A name.", Pattern = "a")] string Name);

    internal sealed record Weekly([property: DataValue("A day.")] DayOfWeek Day);

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(Undescribed))]
    [JsonSerializable(typeof(Dated))]
    [JsonSerializable(typeof(Placed))]
    [JsonSerializable(typeof(Endless))]
    [JsonSerializable(typeof(Calculated))]
    [JsonSerializable(typeof(Unexplained))]
    [JsonSerializable(typeof(Weekly))]
    private sealed partial class BadJson : JsonSerializerContext;

    [JsonSerializable(typeof(Weekly))]
    private sealed partial class CapitalJson : JsonSerializerContext;
}
