using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Samples.MixedScene;

using GameData data = GameData.Open(typeof(MixedSceneGame).Assembly);

if (args is ["--save", string folder])
{
    ScenePictures.Save(data, folder);
    return;
}

GameRunner.Run(new MixedSceneGame(data, CameraView.Perspective), GameSettings.From(data));
