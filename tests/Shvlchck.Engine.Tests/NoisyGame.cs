using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine.Tests;

/// <summary>
/// Asks for its tune in every step, and plays a hit on the right side when "jump" is pressed. A motor runs while "duck" is
/// held.
/// </summary>
internal sealed class NoisyGame : Game
{
    private readonly Sound tune = CreateSound("tune.wav");
    private readonly Sound hit = CreateSound("hit.wav");
    private readonly Sound motor = CreateSound("motor.wav");
    private SoundMixer? mixer;
    private SoundLoop? runningMotor;

    protected internal override void Load(GameDevices devices)
    {
        mixer = devices.Mixer;
        mixer.PlayMusic(tune, volume: 0.5f);
    }

    protected internal override void Update(StepTime time, InputState input)
    {
        mixer!.PlayMusic(tune, volume: 0.5f);

        if (input.WasPressed("jump"))
        {
            mixer.PlayEffect(hit, volume: 0.75f, pan: 1f, pitch: 2f);
        }

        if (!input.IsDown("duck"))
        {
            runningMotor?.Stop();
            runningMotor = null;
        }
        else if (runningMotor is null)
        {
            runningMotor = mixer.PlayLoop(motor, volume: 0.25f);
        }
    }

    protected internal override void Draw(Frame frame)
    {
    }

    private static Sound CreateSound(string name)
    {
        return new Sound(name, [0.1f], channelCount: 1, SoundMixer.SamplesPerSecond);
    }
}
