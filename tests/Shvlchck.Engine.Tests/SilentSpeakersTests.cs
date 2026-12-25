using Shvlchck.Audio;
using Shvlchck.Audio.Tests;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine.Tests;

/// <summary>Checks that music that is made while it plays also goes on when nothing can be heard.</summary>
public sealed class SilentSpeakersTests : IDisposable
{
    private readonly TestGameData files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    /// <summary>With 7 steps in a second, the time of one step is not a whole number of samples.</summary>
    [Theory]
    [InlineData(60)]
    [InlineData(7)]
    [InlineData(1000)]
    public void ASecondOfStepsIsASecondOfMusic(int stepsPerSecond)
    {
        SoundMixer mixer = new();
        CountingMusic music = new([0.5f, 0.5f]);
        SilentSpeakers speakers = new(mixer, stepsPerSecond);
        mixer.PlayMusic(music);

        for (int step = 1; step <= 3 * stepsPerSecond; step++)
        {
            speakers.PlayStep();
            Assert.Equal((long)step * SoundMixer.SamplesPerSecond / stepsPerSecond, music.Played);
        }

        Assert.Equal(3 * SoundMixer.SamplesPerSecond, music.Played);
    }

    [Fact]
    public void AGameWithoutAWindowSeesTheMusicMoveOnInEachStep()
    {
        using HeadlessGame<ListeningGame> game = HeadlessGame.Start(_ => new ListeningGame(), data: files.Data);
        int samplesPerStep = SoundMixer.SamplesPerSecond / game.StepsPerSecond;

        game.Play("wait 3 steps");
        game.Play("wait 1 step");

        Assert.Equal([samplesPerStep, 2 * samplesPerStep, 3 * samplesPerStep, 4 * samplesPerStep], game.Game.PlacesInMusic);
        Assert.Equal([new PlayedSound(Step: 0, "songs/test.song", IsMusic: true, 0.5f, Pan: 0f, Pitch: 1f)], game.PlayedSounds);
    }

    /// <summary>Plays music while it loads, and writes down in each step how much of it was played.</summary>
    private sealed class ListeningGame : Game
    {
        private readonly CountingMusic music = new([0.5f, 0.5f]);

        public List<long> PlacesInMusic { get; } = [];

        protected internal override void Load(GameDevices devices)
        {
            devices.Mixer.PlayMusic(music, volume: 0.5f);
        }

        protected internal override void Update(StepTime time, InputState input)
        {
            PlacesInMusic.Add(music.Played);
        }

        protected internal override void Draw(Frame frame)
        {
        }
    }
}
