using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>Keeps SDL3 running. Create it before any window, and dispose it after the last one is closed.</summary>
/// <remarks>Use it on the thread that started the program, because macOS allows windows on no other thread.</remarks>
internal sealed class PlatformSession : IDisposable
{
    private const string SetupAdvice =
        "Run the setup command, then build again. In the engine's repository folder it is: dotnet run --project tools/Shvlchck.Cli -- "
            + "setup. In the folder of a game that is somewhere else: dotnet run --project engine -- setup";

    private bool isDisposed;

    public PlatformSession()
    {
        CheckVersion(ReadInstalledVersion());
        LeaveOutKeyboardAndMouseList();

        if (!SdlPlatform.InitSubSystem(SdlInitFlags.Video))
        {
            throw SdlError.Create("Could not start SDL3, which opens windows.");
        }
    }

    /// <summary>Accepts the version the bindings were checked against, and later fixes to the same 3.x series.</summary>
    internal static void CheckVersion(int installedVersion)
    {
        bool isSameSeries = installedVersion / 1_000 == SdlVersion.Number / 1_000;

        if (!isSameSeries || installedVersion < SdlVersion.Number)
        {
            throw new ShvlchckException(
                PlatformErrorCodes.Sdl3WrongVersion,
                $"Found SDL3 {SdlVersion.Describe(installedVersion)}, but the engine needs {SdlVersion.Text}. {SetupAdvice}");
        }
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        SdlPlatform.QuitSubSystem(SdlInitFlags.Video);
    }

    /// <summary>Keeps SDL from asking every keyboard and mouse for its name, which can keep a closed game running.</summary>
    /// <remarks>
    /// Windows waits 5 seconds for each answer. SDL asks on a thread of its own, but when it stops, it waits until it has asked them
    /// all. The engine does not use the names. Keys, mouse and gamepads work without this list.
    /// </remarks>
    private static void LeaveOutKeyboardAndMouseList()
    {
        SdlPlatform.SetHint(SdlPlatform.KeyboardAndMouseListHint, "0");
    }

    private static int ReadInstalledVersion()
    {
        try
        {
            return SdlPlatform.GetVersion();
        }
        catch (DllNotFoundException exception)
        {
            throw new ShvlchckException(
                PlatformErrorCodes.Sdl3Missing,
                $"The SDL3 library was not found next to the program in '{AppContext.BaseDirectory}'. {SetupAdvice}",
                exception);
        }
    }
}
