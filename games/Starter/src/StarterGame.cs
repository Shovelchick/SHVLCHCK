using System.Globalization;
using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Games.Starter;

/// <summary>Steer a thing around a field. This class connects the rules and menus to the player, the picture and the sound.</summary>
internal sealed class StarterGame : Game
{
    private readonly GameData data;
    private readonly RulesFile rules;
    private readonly LookFile look;
    private readonly MenusFile menus;
    private readonly SafePlayerFiles playerFiles;
    private readonly Camera camera;
    private Devices? devices;

    public StarterGame(GameStart start)
    {
        data = start.Data;
        rules = data.Read(RulesFile.FileName, RulesFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        menus = data.Read(MenusFile.FileName, MenusFile.Format);

        // A damaged file or a full disk must not keep the player from playing.
        playerFiles = new SafePlayerFiles(start.PlayerFiles);
        SettingsKeeper settings = new(playerFiles, data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Flow = new GameFlow(menus, rules, settings);

        // The whole field stays visible in a window of any shape.
        camera = new Camera { MinimumViewWidth = rules.FieldWidth };
    }

    /// <summary>The screens that lead through the game.</summary>
    public GameFlow Flow { get; }

    private PlayerSettings Settings => Flow.Settings.Current;

    protected override void Load(GameDevices gameDevices)
    {
        GraphicsDevice graphics = gameDevices.Graphics;
        Texture picture = graphics.CreateTexture(Image.Load(data, look.Picture));
        Font menuFont = Font.Load(data, menus.Style.Font, graphics);

        devices = new Devices(
            gameDevices.Window,
            gameDevices.Mixer,
            new SpriteSheet(picture, pixelsPerUnit: 1f),
            Font.Load(data, look.Font, graphics),
            new MenuPainter(menus.Style, menuFont, graphics),
            Sound.Load(data, look.BumpSound));
        devices.Window.IsFullScreen = Settings.IsFullScreen;
    }

    protected override void Update(StepTime time, InputState input)
    {
        Devices loaded = GetDevices();
        bool wasFullScreen = Settings.IsFullScreen;
        Flow.Step(ReadDirection(input), MenuInput.Read(input), time.StepSeconds);
        ApplySettings(loaded, wasFullScreen);

        if (Flow.HasBumped)
        {
            loaded.Mixer.PlayEffect(loaded.BumpSound);
        }

        // Every exported game must let the player read these.
        if (Flow.AreLicensesRequested)
        {
            loaded.Window.ShowLicenses();
        }

        if (Flow.IsQuitRequested)
        {
            loaded.Window.Close();
        }
    }

    protected override void Draw(Frame frame)
    {
        Devices loaded = GetDevices();
        frame.Clear(look.Background);
        frame.UseCamera(camera);

        frame.Draw(new Sprite(loaded.Parts)
        {
            Region = look.FieldPart.Pixels,
            Size = new Vector2(rules.FieldWidth, rules.FieldHeight),
            Tint = look.FieldColor,
        });

        // On the title screen it would shine through the line in the middle.
        if (Flow.Screen != GameScreen.Title)
        {
            DrawThing(frame, loaded.Parts);
        }

        if (Flow.Menu is Menu<MenuAction> menu)
        {
            loaded.MenuPainter.Draw(frame, menu, Flow.GetNote());
            loaded.MenuPainter.DrawProblem(frame, playerFiles.Problem, menus.PlayerFiles);
        }
        else
        {
            DrawTimeLeft(frame, loaded.Font);
        }
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Flow.Screen);
        Flow.Menu?.ReportState(state);
        state.Add("note", Flow.GetNote());
        state.Add("secondsLeft", Flow.Match.SecondsLeft);
        state.Add("position", Flow.Match.Position);
        state.Add("bumps", Flow.Match.Bumps);
        state.Add("playerFileProblem", playerFiles.Problem);
        Settings.ReportState(state.AddGroup("settings"));
    }

    private static Vector2 ReadDirection(InputState input)
    {
        return new Vector2(
            input.GetStrength("move-right") - input.GetStrength("move-left"),
            input.GetStrength("move-up") - input.GetStrength("move-down"));
    }

    /// <summary>The volumes count at once. The window changes only when the player switches it, because it may refuse.</summary>
    private void ApplySettings(Devices loaded, bool wasFullScreen)
    {
        loaded.Mixer.MusicVolume = Settings.MusicLoudness;
        loaded.Mixer.EffectsVolume = Settings.EffectsLoudness;

        if (Settings.IsFullScreen != wasFullScreen)
        {
            loaded.Window.IsFullScreen = Settings.IsFullScreen;
        }
    }

    private void DrawThing(Frame frame, SpriteSheet parts)
    {
        Match match = Flow.Match;

        // Behind a menu nothing moves, and drawing between the last two steps would make the thing tremble.
        float blend = Flow.Screen == GameScreen.Playing ? frame.Blend : 1f;

        frame.Draw(new Sprite(parts)
        {
            Region = look.PlayerPart.Pixels,
            Position = new Vector3(Vector2.Lerp(match.PreviousPosition, match.Position, blend), 0f),
            Size = new Vector2(rules.PlayerSize),
            Tint = look.PlayerColor,
            Layer = 1,
        });
    }

    private void DrawTimeLeft(Frame frame, Font font)
    {
        string seconds = MathF.Ceiling(Flow.Match.SecondsLeft).ToString(CultureInfo.InvariantCulture);

        frame.Draw(new Text(font, look.TimeLeftText.Replace("{seconds}", seconds, StringComparison.Ordinal))
        {
            LineHeight = look.TextLineHeight,
            Position = new Vector3(0f, look.TextTop, 0f),
            Alignment = TextAlignment.Center,
            Color = look.TextColor,
            Layer = 2,
        });
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(
        GameWindow Window, SoundMixer Mixer, SpriteSheet Parts, Font Font, MenuPainter MenuPainter, Sound BumpSound);
}
