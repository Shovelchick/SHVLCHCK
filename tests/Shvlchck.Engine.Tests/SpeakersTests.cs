using Shvlchck.Audio;
using Shvlchck.Platform;
using Shvlchck.Platform.Tests;

namespace Shvlchck.Engine.Tests;

[Collection(SdlTestControl.CollectionName)]
public sealed class SpeakersTests
{
    private readonly StringWriter warnings = new();

    [Fact]
    public void WithoutASoundDeviceTheGameOnlyGetsAWarning()
    {
        SdlTestControl.UseSoundDriver("no-such-driver");

        SoundDevice? device = Speakers.TryOpen(new SoundMixer(), warnings);

        Assert.Null(device);
        Assert.StartsWith("Warning: the game has no sound. SHV5002: ", warnings.ToString());
    }

    [Fact]
    public void TheSpeakersPlayWhatTheMixerMakes()
    {
        SdlTestControl.UseSoundDriver(SdlTestControl.FakeSpeakers);
        SoundMixer mixer = new();
        mixer.PlayEffect(new Sound("test.wav", new float[100], channelCount: 1, SoundMixer.SamplesPerSecond));

        using SoundDevice? device = Speakers.TryOpen(mixer, warnings);
        device!.Play();

        // The short sound ends only when the speakers take it.
        Assert.True(SpinWait.SpinUntil(() => mixer.PlayingEffects == 0, TimeSpan.FromSeconds(10)));
        Assert.Empty(warnings.ToString());
    }
}
