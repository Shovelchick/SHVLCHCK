using System.Globalization;
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws the screen that shows each movement on its own: enlarged from one side, and in the size of the game from all four.</summary>
/// <param name="look">The colors, sizes and words.</param>
/// <param name="view">How much of the world should be visible.</param>
/// <param name="hero">Her pictures.</param>
/// <param name="plainSquare">One white pixel, which becomes the marks.</param>
internal sealed class AnimationScreenPainter(AnimationScreenLook look, ViewLook view, HeroPicture hero, SpriteSheet plainSquare)
{
    private readonly Camera camera = new() { ViewHeight = view.TilesHigh, MinimumViewWidth = view.TilesWide };

    public void Draw(Frame frame, AnimationScreen screen)
    {
        string motion = screen.ShownMotion;
        frame.UseCamera(camera);
        frame.Clear(look.Ground);
        DrawMarks(frame, screen);
        hero.Draw(frame, motion, screen.Viewer.Player.Cell, new Vector2(look.Large.Right, look.Large.Up), look.Scale);

        for (int index = 0; index < SeenSide.Main.Count; index++)
        {
            Vector2 ground = new(look.SmallPictures[index].Right, look.SmallPictures[index].Up);
            hero.Draw(frame, motion, screen.GetCell(SeenSide.Main[index]), ground);
        }
    }

    /// <summary>Says what shows.</summary>
    public string GetTitle(AnimationScreen screen)
    {
        AnimationPlayer player = screen.Viewer.Player;

        return look.Title
            .Replace("{name}", player.Animation.Name, StringComparison.Ordinal)
            .Replace("{frame}", player.Frame.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{last}", (player.Animation.FrameCount - 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{slowness}", screen.Viewer.Slowness.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{moments}", string.Join(", ", player.Animation.GetMoments(player.Frame)), StringComparison.Ordinal);
    }

    /// <summary>The marks go back under the large picture as fast as the ground does, so everybody sees whether a foot slides.</summary>
    private void DrawMarks(Frame frame, AnimationScreen screen)
    {
        Vector2 large = new(look.Large.Right, look.Large.Up);
        Vector2 way = screen.Viewer.Player.Animation.FramesPerUnit is null ? Vector2.Zero : screen.Side.Way * (float)(screen.Viewer.Distance % 1000d);
        Vector2 shift = new(way.X - MathF.Floor(way.X), way.Y - MathF.Floor(way.Y));

        for (int column = -look.MarksAround; column <= look.MarksAround; column++)
        {
            for (int row = -look.MarksAround; row <= look.MarksAround; row++)
            {
                frame.Draw(new Sprite(plainSquare)
                {
                    Position = new Vector3(large + ((new Vector2(column, row) - shift + new Vector2(0.5f)) * look.Scale), 0f),
                    Size = new Vector2(look.MarkSize * look.Scale),
                    Tint = look.Mark,
                    Layer = DrawLayer.Ground,
                });
            }
        }
    }
}
