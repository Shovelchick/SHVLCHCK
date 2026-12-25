using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Plays a song of the Soundtrack Editor, with a square that grows with its drums and is yellow on the first beat of a bar.</summary>
internal sealed class SongGame(GameStart start) : Game
{
    private SpriteSheet? white;
    private SongPlayer? player;
    private SongPosition position;
    private float drums;

    protected override void Load(GameDevices devices)
    {
        Image pixel = new(1, 1);
        pixel.SetPixel(0, 0, Color.White);
        white = new SpriteSheet(devices.Graphics.CreateTexture(pixel), pixelsPerUnit: 1f);

        player = new SongPlayer(Song.Load(start.Data, "songs/test1.song"));
        devices.Mixer.PlayMusic(player);
    }

    protected override void Update(StepTime time, InputState input)
    {
        position = player!.Position;
        drums = player.GetLoudness(SongLayer.Drums);
    }

    protected override void Draw(Frame frame)
    {
        frame.Draw(new Sprite(white!)
        {
            Size = new Vector2(2f + (4f * drums)),
            Tint = position.Beat == 1 ? new Color(1f, 0.8f, 0.3f) : Color.White,
        });
    }

    protected override void ReportState(GameState state)
    {
        state.Add("section", position.Section.ToString());
        state.Add("bar", position.Bar);
        state.Add("beat", position.Beat);
    }
}
