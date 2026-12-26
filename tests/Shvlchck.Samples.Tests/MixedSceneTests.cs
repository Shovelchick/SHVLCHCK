using Shvlchck.Graphics;
using Shvlchck.Games.MixedScene;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

/// <summary>Draws the MixedScene sample without a window and compares it with pictures that a person has checked.</summary>
[Collection(SavedPicture.CollectionName)]
public sealed class MixedSceneTests
{
    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheSceneLooksLikeTheSavedPicture(CameraView view)
    {
        AssertLooksLike(view, SavedPicture.Draw(() => ScenePictures.Draw(view)));
    }

    [Fact]
    public void SwitchingTheViewShowsTheOtherPicture()
    {
        const string SwitchOnce = "press switch-view\nwait 38 steps";
        const string SwitchTwice = "press switch-view\npress switch-view\nwait 36 steps";

        AssertLooksLike(CameraView.Perspective, SavedPicture.Draw(() => ScenePictures.Draw(CameraView.Flat, SwitchOnce)));
        AssertLooksLike(CameraView.Flat, SavedPicture.Draw(() => ScenePictures.Draw(CameraView.Flat, SwitchTwice)));
    }

    private static void AssertLooksLike(CameraView view, Image actual)
    {
        SavedPicture.AssertLooksLike(ScenePictures.GetFileName(view), actual);
    }
}
