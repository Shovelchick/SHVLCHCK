using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>
/// Plays a song of the Soundtrack Editor and lets the player change it. It shows where the song is, how loud each layer is and
/// which changes wait.
/// </summary>
internal sealed class JukeboxGame : Game
{
    private readonly GameData data;
    private readonly MusicFile music;
    private readonly LookFile look;
    private readonly SongPlayer player;
    private readonly LayerBar[] bars;
    private readonly ButtonsFile buttonsFile;
    private readonly ButtonPanel buttons;
    private readonly Camera camera;
    private Devices? devices;

    public JukeboxGame(GameStart start)
    {
        data = start.Data;
        music = data.Read(MusicFile.FileName, MusicFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        player = new SongPlayer(Song.Load(data, music.Song), music.State);
        bars = [.. Enum.GetValues<SongLayer>().Select(layer => new LayerBar(layer, look.Bars))];
        buttonsFile = data.Read(ButtonsFile.FileName, ButtonsFile.Format);
        camera = new Camera { MinimumViewWidth = look.Width };
        buttons = new ButtonPanel(JukeboxButtons.Create(buttonsFile, player, start.Random), buttonsFile.Look, camera);
        Position = player.Position;
    }

    /// <summary>Where the song was in the last step.</summary>
    public SongPosition Position { get; private set; }

    /// <summary>What waits for the next beat or bar, as it is written in the picture.</summary>
    public string Waiting { get; private set; } = "";

    public IReadOnlyList<LayerBar> Bars => bars;

    public ButtonPanel Buttons => buttons;

    protected override void Load(GameDevices gameDevices)
    {
        SpriteSheet plainSquare = CreatePlainSquare(gameDevices.Graphics);
        Font font = Font.Load(data, look.Font, gameDevices.Graphics);
        devices = new Devices(gameDevices.Window, plainSquare, font, new ButtonPainter(buttonsFile, plainSquare, font));
        gameDevices.Mixer.PlayMusic(player, music.Volume);
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Window.ShowLicenses();
        }

        buttons.Step(input);
        Position = player.Position;
        Waiting = look.WaitingWords.Describe(buttons.Buttons);

        foreach (LayerBar bar in bars)
        {
            bar.Step(player.GetLoudness(bar.Layer), time.StepSeconds);
        }
    }

    protected override void Draw(Frame frame)
    {
        frame.Clear(look.Background);
        frame.UseCamera(camera);
        DrawLine(frame, music.Title, look.Title);
        DrawLine(frame, player.HasEnded ? look.PositionWords.Ended : look.PositionWords.Describe(Position), look.Position);
        DrawLine(frame, Waiting, look.Waiting);
        GetDevices().ButtonPainter.Draw(frame, buttons);

        for (int index = 0; index < bars.Length; index++)
        {
            // The bar in the middle of the row is in the middle of the picture.
            float x = (index - ((bars.Length - 1) / 2f)) * look.Bars.Spacing;
            DrawBar(frame, bars[index], x);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("section", Position.Section.ToString());
        state.Add("bar", Position.Bar);
        state.Add("beat", Position.Beat);
        state.Add("hasEnded", player.HasEnded);
        state.Add("state", player.State);
        state.Add("stinger", player.Stinger?.ToString());
        state.Add("waiting", Waiting);
        state.Add("chosenButton", buttons.Chosen.Text);
        state.AddList("layers", bars, (group, bar) =>
        {
            group.Add("name", bar.Layer.ToString());
            group.Add("loudness", player.GetLoudness(bar.Layer));
            group.Add("level", bar.Level);
        });
    }

    /// <summary>Everything except the texts is a rectangle, so one white pixel is the only picture that is needed.</summary>
    private static SpriteSheet CreatePlainSquare(GraphicsDevice graphics)
    {
        Image image = new(1, 1);
        image.SetPixel(0, 0, Color.White);
        return new SpriteSheet(graphics.CreateTexture(image), pixelsPerUnit: 1f);
    }

    private void DrawLine(Frame frame, string text, LineLook line)
    {
        frame.Draw(new Text(GetDevices().Font, text)
        {
            LineHeight = line.Height,
            Position = new Vector3(0f, line.Top, 0f),
            Alignment = TextAlignment.Center,
            Color = line.Color,
        });
    }

    private void DrawBar(Frame frame, LayerBar bar, float x)
    {
        LayerLook layer = look.Layers[bar.Layer];
        float level = float.Lerp(bar.PreviousLevel, bar.Level, frame.Blend);
        DrawColumn(frame, x, look.Bars.Height, look.Bars.EmptyColor, drawingLayer: 0);
        DrawColumn(frame, x, look.Bars.Height * level, layer.Color, drawingLayer: 1);

        frame.Draw(new Text(GetDevices().Font, layer.Name)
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
        frame.Draw(new Sprite(GetDevices().PlainSquare)
        {
            Position = new Vector3(x, look.Bars.Bottom + (height / 2f), 0f),
            Size = new Vector2(look.Bars.Width, height),
            Tint = color,
            Layer = drawingLayer,
        });
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(GameWindow Window, SpriteSheet PlainSquare, Font Font, ButtonPainter ButtonPainter);
}
