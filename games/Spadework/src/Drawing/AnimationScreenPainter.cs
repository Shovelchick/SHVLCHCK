using System.Globalization;
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws the screen that shows each animation on its own: enlarged, and in the size of the game facing left.</summary>
/// <param name="look">The colors, sizes and words.</param>
/// <param name="picture">The frames.</param>
/// <param name="plainSquare">One white pixel, which becomes the ground.</param>
/// <param name="view">The part of the world that the picture shows.</param>
internal sealed class AnimationScreenPainter(
    AnimationScreenLook look, AnimationPicture picture, SpriteSheet plainSquare, RoomView view)
{
    private const float MarkWidth = 1f / 16f;

    public Color Background => look.Background;

    public void Draw(Frame frame, AnimationViewer viewer)
    {
        int cell = viewer.Player.Cell;
        Vector2 feet = new(view.TopCenter.X, look.GroundHeight);

        DrawRectangle(frame, new Vector2(feet.X, look.GroundHeight / 2f), new Vector2(view.Width, look.GroundHeight), look.Ground);
        DrawMarks(frame, viewer.Distance);
        frame.Draw(picture.CreateSprite(cell, feet, isMirrored: false, look.Scale) with { Layer = DrawLayer.Character });
        frame.Draw(
            picture.CreateSprite(cell, feet + new Vector2(look.SmallPictureRight, 0f), isMirrored: true) with { Layer = DrawLayer.Character });
    }

    /// <summary>Says which frame shows.</summary>
    public string GetTitle(AnimationViewer viewer)
    {
        AnimationPlayer player = viewer.Player;
        IEnumerable<string> moments = player.Animation.Moments.Where(moment => moment.Frame == player.Frame).Select(moment => moment.Name);

        return look.Title
            .Replace("{name}", player.Animation.Name, StringComparison.Ordinal)
            .Replace("{frame}", player.Frame.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{last}", (player.Animation.FrameCount - 1).ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{slowness}", viewer.Slowness.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{moments}", string.Join(", ", moments), StringComparison.Ordinal);
    }

    /// <summary>The marks go back under the large picture as fast as the ground does when she moves forward.</summary>
    private void DrawMarks(Frame frame, double distance)
    {
        float left = view.TopCenter.X - (view.Width / 2f);
        float shift = (float)(distance % 1d) * look.Scale;

        for (float x = left - shift; x < left + view.Width + look.Scale; x += look.Scale)
        {
            float height = look.GroundHeight / 2f;
            DrawRectangle(
                frame, new Vector2(x, look.GroundHeight - (height / 2f)), new Vector2(MarkWidth * look.Scale, height), look.Mark, DrawLayer.Mark);
        }
    }

    private void DrawRectangle(Frame frame, Vector2 center, Vector2 size, Color color, int layer = DrawLayer.Tiles)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
            Layer = layer,
        });
    }
}
