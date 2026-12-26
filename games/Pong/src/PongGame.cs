using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Pong;

/// <summary>What the game is showing.</summary>
internal enum Screen
{
    Title,
    Playing,
    Paused,
    Winner,
}

/// <summary>Connects the rules to the screens, the player, the picture and the sound.</summary>
internal sealed class PongGame : Game
{
    private readonly GameData data;
    private readonly RandomNumbers random;
    private readonly RulesFile rules;
    private readonly LookFile look;
    private readonly TextsFile texts;
    private readonly SoundsFile sounds;
    private float secondsOnWinnerScreen;
    private Devices? devices;

    public PongGame(GameStart start)
    {
        data = start.Data;
        random = start.Random;
        rules = data.Read(RulesFile.FileName, RulesFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        texts = data.Read(TextsFile.FileName, TextsFile.Format);
        sounds = data.Read(SoundsFile.FileName, SoundsFile.Format);
        Match = new Match(rules, random);
    }

    public Screen Screen { get; private set; } = Screen.Title;

    public Match Match { get; private set; }

    protected override void Load(GameDevices gameDevices)
    {
        Texture picture = gameDevices.Graphics.CreateTexture(Image.Load(data, look.Picture));
        Font font = Font.Load(data, look.Font, gameDevices.Graphics);

        devices = new Devices(
            gameDevices.Window,
            gameDevices.Mixer,
            new PongPainter(look, texts, rules, new SpriteSheet(picture, pixelsPerUnit: 1f), font),
            new SoundSet(data, sounds));
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Window.ShowLicenses();
        }

        switch (Screen)
        {
            case Screen.Title:
                UpdateTitle(input);
                break;
            case Screen.Playing:
                UpdatePlaying(time, input);
                break;
            case Screen.Paused:
                UpdatePaused(input);
                break;
            case Screen.Winner:
                UpdateWinner(time, input);
                break;
        }
    }

    protected override void Draw(Frame frame)
    {
        GetDevices().Painter.Draw(frame, Screen, Match);
    }

    protected override void ReportState(GameState state)
    {
        state.Add("screen", Screen.ToString());
        state.Add("playerScore", Match.PlayerScore);
        state.Add("computerScore", Match.ComputerScore);
        state.Add("winner", Match.Winner?.ToString() ?? "none");
        state.Add("isServing", Match.IsServing);
        state.Add("playerY", Match.PlayerPaddle.Y);
        state.Add("computerY", Match.ComputerPaddle.Y);
        state.Add("ballX", Match.Ball.X);
        state.Add("ballY", Match.Ball.Y);
    }

    private void UpdateTitle(InputState input)
    {
        Match.Hold();

        if (input.WasPressed("start"))
        {
            Match = new Match(rules, random);
            Screen = Screen.Playing;
        }
        else if (input.WasPressed("quit"))
        {
            GetDevices().Window.Close();
        }
    }

    private void UpdatePlaying(StepTime time, InputState input)
    {
        if (input.WasPressed("pause") || input.WasFocusLost)
        {
            Match.Hold();
            Screen = Screen.Paused;
            return;
        }

        Match.Step(input.GetStrength("move-up") - input.GetStrength("move-down"), time.StepSeconds);
        PlaySounds();

        if (Match.Winner is not null)
        {
            secondsOnWinnerScreen = 0f;
            Screen = Screen.Winner;
        }
    }

    private void UpdatePaused(InputState input)
    {
        Match.Hold();

        if (input.WasPressed("pause"))
        {
            Screen = Screen.Playing;
        }
        else if (input.WasPressed("quit"))
        {
            Screen = Screen.Title;
        }
    }

    private void UpdateWinner(StepTime time, InputState input)
    {
        Match.Hold();
        secondsOnWinnerScreen += time.StepSeconds;

        // A short wait, so that nobody skips the result by accident.
        if (secondsOnWinnerScreen >= rules.SecondsBeforeLeavingResult && input.WasPressed("start"))
        {
            Screen = Screen.Title;
        }
    }

    private void PlaySounds()
    {
        Devices loaded = GetDevices();
        SoundSet set = loaded.Sounds;

        if (Match.HasHitPaddle)
        {
            set.Paddle.Play(loaded.Mixer);
        }

        if (Match.HasHitWall)
        {
            set.Wall.Play(loaded.Mixer);
        }

        if (Match.PointWonBy is Side scorer)
        {
            bool endsMatch = Match.Winner is not null;
            LoadedSound sound = scorer == Side.Player
                ? (endsMatch ? set.Win : set.Point)
                : (endsMatch ? set.Lose : set.Miss);
            sound.Play(loaded.Mixer);
        }
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(GameWindow Window, SoundMixer Mixer, PongPainter Painter, SoundSet Sounds);
}
