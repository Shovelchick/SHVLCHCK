using Shvlchck.Cli.Tests;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Core.Tests;

/// <summary>Checks the helper that the tests of all games use.</summary>
public sealed class SavedSchemaTests : IDisposable
{
    private readonly TemporaryFolder repository = new();

    public void Dispose()
    {
        repository.Dispose();
    }

    [Fact]
    public void CurrentSchemasAreFineWhateverTheirLineEndings()
    {
        SaveSchema("rules.schema.json", "{\r\n}\r\n");

        Assert.Null(SavedSchema.FindMistake(repository.FullPath, [("{\n}\n", "rules.schema.json")]));
        Assert.False(Directory.Exists(repository.PathTo("artifacts")));
    }

    [Fact]
    public void OneMessageHasACommandForEverySchemaThatChanged()
    {
        SaveSchema("rules.schema.json", "old");
        SaveSchema("look.schema.json", "same");

        string? mistake = SavedSchema.FindMistake(
            repository.FullPath, [("new", "rules.schema.json"), ("same", "look.schema.json"), ("first", "games/Hop/texts.schema.json")]);

        Assert.Equal(
            """
            These schemas do not match their C# types. If the changes are right, run this from the repository folder:
            cp artifacts/schemas/rules.schema.json rules.schema.json
            cp artifacts/schemas/games/Hop/texts.schema.json games/Hop/texts.schema.json
            """.ReplaceLineEndings("\n"),
            mistake);
        Assert.Equal("new", File.ReadAllText(repository.PathTo("artifacts", "schemas", "rules.schema.json")));
        Assert.Equal("first", File.ReadAllText(repository.PathTo("artifacts", "schemas", "games", "Hop", "texts.schema.json")));
    }

    private void SaveSchema(string path, string schema)
    {
        File.WriteAllText(repository.PathTo(path), schema);
    }
}
