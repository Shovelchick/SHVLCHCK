using Shvlchck.Cli;
using Shvlchck.Cli.Export;
using Shvlchck.Cli.External;
using Shvlchck.Cli.Setup;
using Shvlchck.Cli.Shaders;

using HttpClient httpClient = new();
VerifiedDownloader downloader = new(httpClient);
SetupCommand setup = new(new Sdl3Installer(downloader), Console.Out, Console.Error);

ProgramRunner programs = new();
CMakeFinder cmakeFinder = new(programs, Environment.GetEnvironmentVariable("PATH"));
Sdl3StaticBuilder sdl3Builder = new(downloader, cmakeFinder, programs, Console.Out);
ExportCommand export = new(sdl3Builder, programs, ExportPlatform.ForThisComputer, Console.Out, Console.Error);

ShaderConverterBuilder converterBuilder = new(downloader, cmakeFinder, programs, Console.Out);
ShadersCommand shaders = new(
    converterBuilder, programs, ExportPlatform.ForThisComputer, Console.Out, Console.Error);

return await new CommandLine(setup, export, shaders, Console.Out, Console.Error).RunAsync(args);
