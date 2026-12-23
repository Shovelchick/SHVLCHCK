using Shvlchck.Cli;
using Shvlchck.Cli.Setup;

using HttpClient httpClient = new();
SetupCommand setup = new(new Sdl3Installer(httpClient), Console.Out, Console.Error);
return await new CommandLine(setup, Console.Out, Console.Error).RunAsync(args);
