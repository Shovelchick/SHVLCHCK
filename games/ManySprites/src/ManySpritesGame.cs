using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Games.ManySprites;

/// <summary>Moves many see-through sprites around, each at its own distance, to find out how many the engine can draw.</summary>
internal sealed class ManySpritesGame(GameStart start, int spriteCount) : Game
{
    private const int DotSize = 32;
    private const float PixelsPerUnit = 80f;

    private readonly SpeedMeter meter = new($"{spriteCount} sprites");
    private readonly Mover[] movers = CreateMovers(start.Random, spriteCount);
    private GameWindow? window;
    private SpriteSheet? dots;

    protected override void Load(GameDevices devices)
    {
        window = devices.Window;
        dots = new SpriteSheet(devices.Graphics.CreateTexture(CreateDot()), PixelsPerUnit);
    }

    protected override void Update(StepTime time, InputState input)
    {
        // Every exported game must let the player read these.
        if (input.WasPressed("show-licenses"))
        {
            window?.ShowLicenses();
        }

        foreach (ref Mover mover in movers.AsSpan())
        {
            mover.Move();
        }
    }

    protected override void Draw(Frame frame)
    {
        SpriteSheet sheet = dots ?? throw new InvalidOperationException("The engine draws only after loading.");
        frame.Clear(new Color(0.05f, 0.05f, 0.10f));

        foreach (ref readonly Mover mover in movers.AsSpan())
        {
            frame.Draw(new Sprite(sheet)
            {
                Position = Vector3.Lerp(mover.PreviousPosition, mover.Position, frame.Blend),
                Tint = mover.Tint,
            });
        }

        meter.CountPicture();
    }

    private static Mover[] CreateMovers(RandomNumbers random, int count)
    {
        Mover[] movers = new Mover[count];

        for (int index = 0; index < count; index++)
        {
            movers[index] = Mover.CreateRandom(random);
        }

        return movers;
    }

    protected override void ReportState(GameState state)
    {
        state.Add("sprites", spriteCount);
        state.Add("firstSprite", movers[0].Position);
    }

    /// <summary>Makes a white dot with a soft edge.</summary>
    private static Image CreateDot()
    {
        Image image = new(DotSize, DotSize);
        Vector2 center = new(DotSize / 2f);

        for (int y = 0; y < DotSize; y++)
        {
            for (int x = 0; x < DotSize; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center) / center.X;
                float alpha = Math.Clamp((1f - distance) * 4f, 0f, 1f);
                image.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        return image;
    }
}
