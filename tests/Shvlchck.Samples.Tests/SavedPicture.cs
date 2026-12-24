using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests;

/// <summary>Compares what the graphics card draws with pictures that a person has checked.</summary>
internal static class SavedPicture
{
    /// <summary>
    /// The collection for every test that draws. SDL is shared by the whole program, so a test that ends would take the graphics card
    /// away from another one that runs at the same time.
    /// </summary>
    public const string CollectionName = "Graphics card";

    /// <summary>Draws a picture, or skips the test where that is not possible.</summary>
    public static Image Draw(Func<Image> draw)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            return draw();
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }

    /// <summary>Fails when the picture differs from the file in the Pictures folder, and saves the new one beside it.</summary>
    public static void AssertLooksLike(string fileName, Image actual)
    {
        string savedPath = Path.Combine(AppContext.BaseDirectory, "Pictures", fileName);
        Image? expected = File.Exists(savedPath) ? Image.FromPng(File.ReadAllBytes(savedPath), fileName) : null;
        string? difference = expected is null
            ? "There is no saved picture yet."
            : PictureComparison.DescribeDifference(expected, actual);

        if (difference is not null)
        {
            string actualPath = Path.Combine(AppContext.BaseDirectory, "actual-" + fileName);
            actual.SavePng(actualPath);
            Assert.Fail($"{difference} The saved picture is {savedPath}, and the new one is {actualPath}.");
        }
    }
}
