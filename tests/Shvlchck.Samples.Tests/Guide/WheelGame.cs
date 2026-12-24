using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Shows a sound that goes on, follows a speed and stops.</summary>
internal sealed class WheelGame(GameStart start) : Game
{
    private const float FastestSpeed = 10f;
    private const float SpeedChangePerSecond = 5f;

    private SoundMixer? mixer;
    private Sound? spinSound;
    private SoundLoop? spinLoop;
    private float speed;

    protected override void Load(GameDevices devices)
    {
        mixer = devices.Mixer;
        spinSound = Sound.Load(start.Data, "sounds/catch.wav");
    }

    protected override void Update(StepTime time, InputState input)
    {
        float change = input.IsDown("move-right") ? SpeedChangePerSecond : -SpeedChangePerSecond;
        speed = Math.Clamp(speed + (change * time.StepSeconds), 0f, FastestSpeed);
        UpdateSpinSound();
    }

    protected override void Draw(Frame frame)
    {
    }

    private void UpdateSpinSound()
    {
        if (speed > 0f)
        {
            float share = speed / FastestSpeed;
            spinLoop ??= mixer!.PlayLoop(spinSound!, volume: 0f);
            spinLoop.Volume = share;
            spinLoop.Pitch = 0.5f + share;
        }
        else
        {
            spinLoop?.Stop();
            spinLoop = null;
        }
    }
}
