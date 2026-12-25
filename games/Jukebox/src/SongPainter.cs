using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Jukebox;

/// <summary>Draws the lines about the song, and a bar for each of its layers.</summary>
/// <param name="look">The places, sizes, colors and texts.</param>
/// <param name="plainSquare">One white pixel, which becomes every rectangle.</param>
/// <param name="font">The font of the texts.</param>
internal sealed class SongPainter(LookFile look, SpriteSheet plainSquare, Font font)
{
    /// <param name="frame">The picture to draw on.</param>
    /// <param name="deck">The song.</param>
    /// <param name="position">Where the song is, as one line.</param>
    /// <param name="waiting">Which changes wait, or an empty text.</param>
    /// <param name="bars">The bars of the layers.</param>
    public void Draw(Frame frame, SongDeck deck, string position, string waiting, IReadOnlyList<LayerBar> bars)
    {
        DrawLine(frame, deck.Title, look.Title);
        DrawLine(frame, position, look.Position);
        DrawNews(frame, deck.Message, waiting);

        for (int index = 0; index < bars.Count; index++)
        {
            // The bar in the middle of the row is in the middle of the picture.
            float x = (index - ((bars.Count - 1) / 2f)) * look.Bars.Spacing;
            DrawBar(frame, bars[index], x);
        }
    }

    /// <summary>One line has room for the most important of three things.</summary>
    private void DrawNews(Frame frame, string? message, string waiting)
    {
        if (message is not null)
        {
            DrawLine(frame, message, look.Message);
        }
        else if (waiting.Length > 0)
        {
            DrawLine(frame, waiting, look.Waiting);
        }
        else
        {
            DrawLine(frame, look.HintText, look.Hint);
        }
    }

    /// <summary>Draws a line in the middle of the picture. One that is too long gets smaller.</summary>
    private void DrawLine(Frame frame, string content, LineLook line)
    {
        Text text = new(font, content)
        {
            LineHeight = line.Height,
            Position = new Vector3(0f, line.Top, 0f),
            Alignment = TextAlignment.Center,
            Color = line.Color,
        };
        float width = text.Measure().X;
        frame.Draw(width <= look.Width ? text : text with { LineHeight = line.Height * look.Width / width });
    }

    private void DrawBar(Frame frame, LayerBar bar, float x)
    {
        LayerLook layer = look.Layers[bar.Layer];
        float level = float.Lerp(bar.PreviousLevel, bar.Level, frame.Blend);
        DrawColumn(frame, x, look.Bars.Height, look.Bars.EmptyColor, drawingLayer: 0);
        DrawColumn(frame, x, look.Bars.Height * level, layer.Color, drawingLayer: 1);

        frame.Draw(new Text(font, layer.Name)
        {
            LineHeight = look.Bars.NameHeight,
            Position = new Vector3(x, look.Bars.Bottom - look.Bars.NameDistance, 0f),
            Alignment = TextAlignment.Center,
            Color = look.Bars.NameColor,
        });
    }

    /// <summary>Draws a rectangle that stands on the bottom of the bars.</summary>
    private void DrawColumn(Frame frame, float x, float height, Color color, int drawingLayer)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(x, look.Bars.Bottom + (height / 2f), 0f),
            Size = new Vector2(look.Bars.Width, height),
            Tint = color,
            Layer = drawingLayer,
        });
    }
}
