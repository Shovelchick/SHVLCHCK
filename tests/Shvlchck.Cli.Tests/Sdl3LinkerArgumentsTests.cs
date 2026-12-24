using Shvlchck.Cli.Export;

namespace Shvlchck.Cli.Tests;

public sealed class Sdl3LinkerArgumentsTests
{
    [Fact]
    public void WindowsLibrariesGetTheNamesMicrosoftsLinkerExpects()
    {
        const string Description = "Name: sdl3\r\nLibs: -L${libdir}  -lSDL3-static   -lkernel32 -luser32\r\nCflags: -I${includedir}\r\n";

        Assert.Equal(["kernel32.lib", "user32.lib"], Sdl3LinkerArguments.Read(Description, ExportPlatform.Windows));
    }

    [Fact]
    public void MacArgumentsStayAsTheyAre()
    {
        const string Description = "Name: sdl3\nLibs: -L${libdir} -lSDL3 -Wl,-framework,Cocoa -Wl,-weak_framework,CoreHaptics -lm\n";

        Assert.Equal(
            ["-Wl,-framework,Cocoa", "-Wl,-weak_framework,CoreHaptics", "-lm"],
            Sdl3LinkerArguments.Read(Description, ExportPlatform.MacOS));
    }

    [Fact]
    public void AMissingListIsAnError()
    {
        ExportException error = Assert.Throws<ExportException>(
            () => Sdl3LinkerArguments.Read("Name: sdl3", ExportPlatform.MacOS));

        Assert.Contains("Libs:", error.Message);
    }
}
