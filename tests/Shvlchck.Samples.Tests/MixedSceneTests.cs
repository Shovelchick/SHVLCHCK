using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Samples.MixedScene;

namespace Shvlchck.Samples.Tests;

/// <summary>Draws the MixedScene sample without a window and compares it with pictures that a person has checked.</summary>
public sealed class MixedSceneTests
{
    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheSceneLooksLikeTheSavedPicture(CameraView view)
    {
        AssertLooksLike(view, Draw(() => ScenePictures.Draw(view)));
    }

    [Fact]
    public void SwitchingTheViewShowsTheOtherPicture()
    {
        const string SwitchOnce = "press switch-view\nwait 38 steps";
        const string SwitchTwice = "press switch-view\npress switch-view\nwait 36 steps";

        AssertLooksLike(CameraView.Perspective, Draw(() => ScenePictures.Draw(CameraView.Flat, SwitchOnce)));
        AssertLooksLike(CameraView.Flat, Draw(() => ScenePictures.Draw(CameraView.Flat, SwitchTwice)));
    }

    private static Image Draw(Func<Image> draw)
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

    private static void AssertLooksLike(CameraView view, Image actual)
    {
        string fileName = ScenePictures.GetFileName(view);
        string savedPath = Path.Combine(AppContext.BaseDirectory, "Pictures", fileName);
        Image expected = Image.FromPng(File.ReadAllBytes(savedPath), fileName);
        string? difference = PictureComparison.DescribeDifference(expected, actual);

        if (difference is not null)
        {
            string actualPath = Path.Combine(AppContext.BaseDirectory, "actual-" + fileName);
            actual.SavePng(actualPath);
            Assert.Fail($"{difference} The saved picture is {savedPath}, and the new one is {actualPath}.");
        }
    }
}
