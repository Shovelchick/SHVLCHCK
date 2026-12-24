using System.Text;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

public sealed class JsonSyntaxTests
{
    [Theory]
    [InlineData("{}")]
    [InlineData(" [1, -2.5e3, \"a\\n\", true, null, { \"b\": [] }] \n")]
    public void GoodJsonHasNoMistake(string json)
    {
        Assert.Null(JsonSyntax.FindMistake(Encoding.UTF8.GetBytes(json)));
    }

    [Theory]
    [InlineData("", 1, "The file is empty.")]
    [InlineData(" \n ", 1, "The file is empty.")]
    [InlineData("{\n \"a\": 1,\n}", 2, "There is a comma before the closing }.")]
    [InlineData("{\n \"a\": [1,]\n}", 2, "There is a comma before the closing ].")]
    [InlineData("{\n \"a\": 1\n \"b\": 2\n}", 2, "There is no comma after this value")]
    [InlineData("{\n \"a\": \"x\"\n \"b\": 2\n}", 2, "There is no comma after this value")]
    [InlineData("{\n \"a\": [1 2]}", 2, "There is no comma after this value")]
    [InlineData("{\"a\": 1,,\"b\": 2}", 1, "There are two commas in a row.")]
    [InlineData("{\n a: 1}", 2, "Expected a name in double quotes, but found 'a'.")]
    [InlineData("{\n 'a': 1}", 2, "Single quotes are not allowed.")]
    [InlineData("{\n \"a\": 'x'}", 2, "Single quotes are not allowed.")]
    [InlineData("{\n \"a\": wide}", 2, "Found wide without quotes.")]
    [InlineData("{\n \"a\": True}", 2, "Found True. Write true, in lowercase.")]
    [InlineData("{ \"a\": tru }", 1, "Found tru without quotes.")]
    [InlineData("{ \"a\": NaN }", 1, "Found NaN without quotes.")]
    [InlineData("{ \"a\": 1 // c\n}", 1, "Comments are not allowed")]
    [InlineData("{ /* c */ }", 1, "Comments are not allowed")]
    [InlineData("{\n \"a\": 1,\n", 3, "The file ends too early.")]
    [InlineData("{ \"a\": \"b", 1, "The file ends too early.")]
    [InlineData("{\n \"a\": \"x\n}", 2, "has no closing double quote.")]
    [InlineData("{ \"a\": \"C:\\games\" }", 1, "For a plain backslash, write \\\\.")]
    [InlineData("{ \"a\": \"x\ty\" }", 1, "There is a tab inside the text.")]
    [InlineData("{ \"a\": 01 }", 1, "01 is not written as a number should be.")]
    [InlineData("{ \"a\": .5 }", 1, ".5 is not written as a number should be.")]
    [InlineData("{ \"a\": 5. }", 1, "5. is not written as a number should be.")]
    [InlineData("{ \"a\": 5.}", 1, "5. is not written as a number should be.")]
    [InlineData("{ \"a\": +5 }", 1, "+5 is not written as a number should be.")]
    [InlineData("{ \"a\": 5px }", 1, "5px is not written as a number should be.")]
    [InlineData("{ \"a\": 1 }\n x", 2, "There is 'x' after the end of the data.")]
    [InlineData("{ \"a\" 1 }", 1, "There is no colon after the name.")]
    [InlineData("{ \"a\": }", 1, "There is no value after the colon.")]
    [InlineData("{ \"a\": [1 }", 1, "Found '}', but the open group must be closed with ] first.")]
    [InlineData("{ \"a\": 1 ]", 1, "Found ']', but the open group must be closed with } first.")]
    [InlineData("hello", 1, "Found hello without quotes.")]
    [InlineData("=", 1, "Found =")]
    public void AMistakeIsExplainedInPlainWords(string json, int expectedLine, string expectedMessage)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        SyntaxMistake? mistake = JsonSyntax.FindMistake(bytes);

        Assert.NotNull(mistake);
        Assert.Contains(expectedMessage, mistake.Message);
        Assert.Equal(expectedLine, LineFinder.Find(bytes, mistake.Offset));
    }

    [Fact]
    public void TooManyLevelsAreExplained()
    {
        Assert.Contains("nested too deeply", JsonSyntax.FindMistake(Encoding.UTF8.GetBytes(new string('[', 100)))?.Message);
    }

    /// <summary>Changes a good file in thousands of ways. Each must give an explanation or be good, and never crash.</summary>
    [Fact]
    public void NoDamageMakesItCrash()
    {
        byte[] good = Encoding.UTF8.GetBytes(LevelFile.Good);

        foreach (byte replacement in " {}[]\",:'/\\x1.-\n\0\u007f"u8)
        {
            for (int position = 0; position < good.Length; position++)
            {
                byte[] damaged = [.. good];
                damaged[position] = replacement;

                SyntaxMistake? mistake = JsonSyntax.FindMistake(damaged);

                Assert.True(mistake is null || mistake.Offset <= damaged.Length);
                JsonSyntax.FindMistake(damaged.AsSpan(0, position));
            }
        }
    }
}
