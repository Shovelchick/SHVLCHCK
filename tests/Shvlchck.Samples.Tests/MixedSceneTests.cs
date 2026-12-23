using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Samples.MixedScene;

namespace Shvlchck.Samples.Tests;

/// <summary>Draws the MixedScene sample without a window and compares it with pictures that a person has checked.</summary>
public sealed class MixedSceneTests : IDisposable
{
    private readonly GameData data = GameData.Open(typeof(MixedSceneGame).Assembly);

    public void Dispose()
    {
        data.Dispose();
    }

    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheSceneLooksLikeTheSavedPicture(CameraView view)
    {
        Image actual = Draw(new MixedSceneGame(data, view));

        AssertLooksLike(view, actual);
    }

    [Fact]
    public void SwitchingTheViewShowsTheOtherPicture()
    {
        MixedSceneGame game = new(data, CameraView.Flat);
        game.SwitchView();
        AssertLooksLike(CameraView.Perspective, Draw(game));

        game.SwitchView();
        AssertLooksLike(CameraView.Flat, Draw(new MixedSceneGame(data, game.View)));
    }

    private Image Draw(MixedSceneGame game)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            return ScenePictures.Draw(data, game);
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
