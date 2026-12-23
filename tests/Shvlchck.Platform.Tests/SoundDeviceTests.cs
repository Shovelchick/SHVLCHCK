using Shvlchck.Core;

namespace Shvlchck.Platform.Tests;

/// <summary>Runs the real SDL3 library against its fake speakers.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class SoundDeviceTests
{
    private const int SamplesPerSecond = 48_000;

    private static readonly TimeSpan LongestWait = TimeSpan.FromSeconds(10);

    [Fact]
    public void ThePlayingDeviceAsksForSoundAgainAndAgain()
    {
        SdlTestControl.UseSoundDriver(SdlTestControl.FakeSpeakers);
        using CountdownEvent requests = new(initialCount: 5);
        using SoundDevice device = new(output => FillAndCount(output, requests), SamplesPerSecond);

        device.Play();
        device.Play();

        Assert.True(requests.Wait(LongestWait, TestContext.Current.CancellationToken));
    }

    [Fact]
    public void ANewDeviceWaitsAndAPausedOneStops()
    {
        SdlTestControl.UseSoundDriver(SdlTestControl.FakeSpeakers);
        int requests = 0;
        using ManualResetEventSlim firstRequest = new();
        using SoundDevice device = new(
            output =>
            {
                output.Clear();
                Interlocked.Increment(ref requests);
                firstRequest.Set();
            },
            SamplesPerSecond);
        WaitForSeveralBuffers();
        Assert.Equal(0, requests);

        device.Play();
        Assert.True(firstRequest.Wait(LongestWait, TestContext.Current.CancellationToken));
        device.Pause();
        int requestsBeforePause = requests;
        WaitForSeveralBuffers();

        Assert.Equal(requestsBeforePause, requests);
    }

    [Fact]
    public void AClosedDeviceAsksForNothingMoreAndCanBeDisposedAgain()
    {
        SdlTestControl.UseSoundDriver(SdlTestControl.FakeSpeakers);
        int requests = 0;
        SoundDevice device = new(
            output =>
            {
                output.Clear();
                Interlocked.Increment(ref requests);
            },
            SamplesPerSecond);
        device.Play();

        device.Dispose();
        device.Dispose();
        int requestsBeforeClosing = requests;
        WaitForSeveralBuffers();

        Assert.Equal(requestsBeforeClosing, requests);
    }

    [Fact]
    public void AComputerWithoutSoundGivesAnErrorWithSdlsReason()
    {
        SdlTestControl.UseSoundDriver("no-such-driver");

        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => new SoundDevice(output => output.Clear(), SamplesPerSecond));

        Assert.Equal("SHV5002", error.Code);
        Assert.Contains("SDL3 says: ", error.Message);
    }

    private static void FillAndCount(Span<float> output, CountdownEvent requests)
    {
        output.Clear();

        if (!requests.IsSet)
        {
            requests.Signal();
        }
    }

    /// <summary>The fake speakers ask about a hundred times per second.</summary>
    private static void WaitForSeveralBuffers()
    {
        Thread.Sleep(TimeSpan.FromMilliseconds(100));
    }
}
