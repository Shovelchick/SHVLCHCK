using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Games.MarbleRun.Playback;

namespace Shvlchck.MarbleRun.Tests.Sounds;

/// <summary>How the rolling sound follows the speed of the marble.</summary>
public sealed class RollingSoundTests
{
    private const float StepSeconds = 1f / 60f;

    /// <summary>Six steps from silent to the full volume.</summary>
    private static readonly RollingSettings Settings = new()
    {
        File = "sounds/rolling.wav",
        Volume = 0.8f,
        SlowestSpeed = 2f,
        FastestSpeed = 12f,
        LowestPitch = 0.5f,
        HighestPitch = 1.5f,
        FadeSeconds = 0.1f,
    };

    private readonly RollingSound rolling = Create(Settings);

    [Fact]
    public void ASlowMarbleIsSilent()
    {
        Step(speed: 0f, steps: 60);
        Assert.False(rolling.IsPlaying);

        Step(speed: 2f, steps: 60);
        Assert.False(rolling.IsPlaying);

        Step(speed: 2.1f, steps: 1);
        Assert.True(rolling.IsPlaying);
    }

    [Theory]
    [InlineData(4.5f, 0.2f, 0.75f)]
    [InlineData(7f, 0.4f, 1f)]
    [InlineData(12f, 0.8f, 1.5f)]
    [InlineData(30f, 0.8f, 1.5f)]
    public void AFasterMarbleIsLouderAndHigher(float speed, float volume, float pitch)
    {
        Step(speed, steps: 10);

        Assert.Equal(volume, rolling.Volume, 0.001f);
        Assert.Equal(pitch, rolling.Pitch, 0.001f);
    }

    [Fact]
    public void ItRisesAndFadesInSmallSteps()
    {
        Step(speed: 12f, steps: 3);
        Assert.Equal(0.4f, rolling.Volume, 0.001f);

        Step(speed: 12f, steps: 3);
        Step(speed: 0f, steps: 5);
        Assert.True(rolling.IsPlaying);
        Assert.InRange(rolling.Volume, 0.1f, 0.2f);

        // It would sound slower while it fades.
        Assert.Equal(1.5f, rolling.Pitch);

        Step(speed: 0f, steps: 2);
        Assert.False(rolling.IsPlaying);
        Assert.Equal(0f, rolling.Volume);
    }

    [Fact]
    public void WithoutAFadeItChangesAtOnce()
    {
        RollingSound sudden = Create(Settings with { FadeSeconds = 0f });

        sudden.Step(12f, StepSeconds);
        Assert.Equal(0.8f, sudden.Volume);

        sudden.Step(0f, StepSeconds);
        Assert.False(sudden.IsPlaying);
    }

    private static RollingSound Create(RollingSettings settings)
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        return new RollingSound(settings, Sound.Load(data, settings.File), new SoundMixer());
    }

    private void Step(float speed, int steps)
    {
        for (int step = 0; step < steps; step++)
        {
            rolling.Step(speed, StepSeconds);
        }
    }
}
