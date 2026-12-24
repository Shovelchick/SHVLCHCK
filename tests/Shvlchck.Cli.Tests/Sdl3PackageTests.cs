using System.Runtime.InteropServices;
using Shvlchck.Cli.Setup;

namespace Shvlchck.Cli.Tests;

public sealed class Sdl3PackageTests
{
    [Fact]
    public void EachSupportedComputerGetsItsOwnPackage()
    {
        Assert.Same(Sdl3Package.Windows, Sdl3Package.For(isWindows: true, isMacOS: false, Architecture.X64));
        Assert.Same(Sdl3Package.MacOS, Sdl3Package.For(isWindows: false, isMacOS: true, Architecture.Arm64));
    }

    [Theory]
    [InlineData(true, false, Architecture.Arm64)]
    [InlineData(false, true, Architecture.X64)]
    [InlineData(false, false, Architecture.X64)]
    public void OtherComputersAreRejected(bool isWindows, bool isMacOS, Architecture architecture)
    {
        SetupException error = Assert.Throws<SetupException>(() => Sdl3Package.For(isWindows, isMacOS, architecture));

        Assert.Contains("does not support this computer", error.Message);
    }

    [Fact]
    public void PackagesComeFromThePinnedOfficialRelease()
    {
        const string OfficialRelease = "https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/";

        Assert.StartsWith(OfficialRelease, Sdl3Package.Windows.Url.ToString());
        Assert.StartsWith(OfficialRelease, Sdl3Package.MacOS.Url.ToString());
    }
}
