using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Samples.MixedScene;

if (args is ["--save", string folder])
{
    ScenePictures.Save(folder);
    return 0;
}

return GameRunner.Run(args, start => new MixedSceneGame(start.Data, CameraView.Perspective));
