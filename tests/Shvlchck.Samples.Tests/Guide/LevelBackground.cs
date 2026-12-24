using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Keeps only the picture of the level that is being played on the graphics card.</summary>
internal sealed class LevelBackground(GameData data, GraphicsDevice graphics)
{
    public Texture? Picture { get; private set; }

    /// <summary>Call it from Update when a level starts, and not from Draw.</summary>
    public void Show(string pictureName)
    {
        Picture?.Dispose();
        Picture = graphics.CreateTexture(Image.Load(data, pictureName));
    }
}
