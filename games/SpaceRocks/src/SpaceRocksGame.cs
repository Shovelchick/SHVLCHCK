using System.Numerics;
using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Games.SpaceRocks;

/// <summary>The player catches falling stars with a basket. This class connects the rules to the player, the picture and the sound.</summary>
internal sealed class SpaceRocksGame : Game
{
    private readonly GameData data;
    private readonly RandomNumbers random;
    private readonly RulesFile rules;
    private readonly LookFile look;
    private Devices? devices;

    public SpaceRocksGame(GameStart start)
    {
        data = start.Data;
        random = start.Random;
        rules = data.Read(RulesFile.FileName, RulesFile.Format);
        look = data.Read(LookFile.FileName, LookFile.Format);
        BestScore = new BestScore(start.PlayerFiles);
        Match = new Match(rules, random);
    }

    public Match Match { get; private set; }

    public BestScore BestScore { get; }

    protected override void Load(GameDevices gameDevices)
    {
        Texture picture = gameDevices.Graphics.CreateTexture(Image.Load(data, look.Picture));

        devices = new Devices(
            gameDevices.Window,
            gameDevices.Mixer,
            new SpriteSheet(picture, pixelsPerUnit: 1f),
            Font.Load(data, look.Font, gameDevices.Graphics),
            Sound.Load(data, look.CatchSound),
            Sound.Load(data, look.MissSound));
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            GetDevices().Window.ShowLicenses();
        }

        if (Match.IsOver && input.WasPressed("start"))
        {
            Match = new Match(rules, random);
        }

        Match.Step(input.GetStrength("move-right") - input.GetStrength("move-left"), time.StepSeconds);
        PlaySounds(GetDevices());

        if (Match.IsOver)
        {
            BestScore.Offer(Match.Score);
        }
    }

    protected override void Draw(Frame frame)
    {
        Devices loaded = GetDevices();
        frame.Clear(look.Background);

        foreach (Star star in Match.Stars)
        {
            frame.Draw(new Sprite(loaded.Parts)
            {
                Region = look.StarPart.Pixels,
                Position = new Vector3(star.X, float.Lerp(star.PreviousY, star.Y, frame.Blend), 0f),
                Size = new Vector2(look.StarSize),
                Tint = look.StarColor,
            });
        }

        frame.Draw(new Sprite(loaded.Parts)
        {
            Region = look.BasketPart.Pixels,
            Position = new Vector3(float.Lerp(Match.PreviousBasketX, Match.BasketX, frame.Blend), rules.GroundY, 0f),
            Size = new Vector2(rules.BasketWidth, look.BasketHeight),
            Tint = look.BasketColor,
        });

        DrawTexts(frame, loaded.Font);
    }

    protected override void ReportState(GameState state)
    {
        state.Add("isOver", Match.IsOver);
        state.Add("score", Match.Score);
        state.Add("lives", Match.Lives);
        state.Add("bestScore", BestScore.Points);
        state.Add("basketX", Match.BasketX);
        state.AddList("stars", Match.Stars, (group, star) =>
        {
            group.Add("x", star.X);
            group.Add("y", star.Y);
        });
    }

    private void PlaySounds(Devices loaded)
    {
        if (Match.HasCaughtStar)
        {
            loaded.Mixer.PlayEffect(loaded.CatchSound);
        }

        if (Match.HasMissedStar)
        {
            loaded.Mixer.PlayEffect(loaded.MissSound);
        }
    }

    private void DrawTexts(Frame frame, Font font)
    {
        frame.Draw(new Text(font, $"Score {Match.Score}    Lives {Match.Lives}    Best {BestScore.Points}")
        {
            LineHeight = look.TextLineHeight,
            Position = new Vector3(0f, look.TextTop, 0f),
            Alignment = TextAlignment.Center,
            Color = look.TextColor,
            Layer = 1,
        });

        if (Match.IsOver)
        {
            frame.Draw(new Text(font, "Game over\nPress Space to play again\nF1 shows the licenses")
            {
                LineHeight = look.MessageLineHeight,
                Position = new Vector3(0f, look.MessageLineHeight, 0f),
                Alignment = TextAlignment.Center,
                Color = look.TextColor,
                Layer = 1,
            });
        }
    }

    private Devices GetDevices()
    {
        return devices ?? throw new InvalidOperationException("The engine plays and draws only after loading.");
    }

    /// <summary>What exists only after loading.</summary>
    private sealed record Devices(GameWindow Window, SoundMixer Mixer, SpriteSheet Parts, Font Font, Sound CatchSound, Sound MissSound);
}
