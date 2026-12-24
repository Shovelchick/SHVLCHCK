using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

[Collection(SdlTestControl.CollectionName)]
public sealed class PlatformSessionTests
{
    [Fact]
    public void InstalledSdlIsThePinnedVersion()
    {
        Assert.Equal(SdlVersion.Number, SdlPlatform.GetVersion());
    }

    [Theory]
    [InlineData(3_004_022)]
    [InlineData(3_004_030)]
    public void VersionCheckAcceptsThePinnedVersionAndLaterFixes(int installedVersion)
    {
        PlatformSession.CheckVersion(installedVersion);
    }

    [Theory]
    [InlineData(3_004_021, "3.4.21")]
    [InlineData(3_006_000, "3.6.0")]
    [InlineData(4_004_022, "4.4.22")]
    public void VersionCheckRejectsOtherVersionsAndSaysHowToFixIt(int installedVersion, string versionText)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => PlatformSession.CheckVersion(installedVersion));

        Assert.Equal("SHV1002", error.Code);
        Assert.Contains($"Found SDL3 {versionText}", error.Message);
        Assert.Contains("needs 3.4.22", error.Message);
        Assert.Contains("-- setup", error.Message);
    }

    [Fact]
    public void FailingToStartGivesSdlsReason()
    {
        SdlTestControl.UseDisplayDriver("no-such-driver");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => new PlatformSession());

        Assert.Equal("SHV1003", error.Code);
        Assert.Contains("SDL3 says: no-such-driver", error.Message);
    }
}
