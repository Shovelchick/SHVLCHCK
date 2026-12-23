using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Samples.MixedScene;

if (args is ["--save", string folder])
{
    ScenePictures.Save(folder);
    return;
}

GameRunner.Run(new MixedSceneGame(CameraView.Perspective), MixedSceneGame.Settings);
