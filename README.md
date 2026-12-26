# SHVLCHCK

<div align="center">
  <img src=".github/logo/SHVLCHCK-ENGN-Logo.jpeg" alt="SHVLCHCK engine logo" width="420">

  <h1> A game engine</h1>

[![Release 26.12.0.8](https://img.shields.io/badge/Release-26.12.0.8-teal)](docs/CHANGELOG.md)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](global.json)
[![Apache 2.0 license](https://img.shields.io/badge/License-Apache_2.0-blue)](LICENSE)

</div>

---

## About SHVLCHCK

SHVLCHCK is an open-source toolkit for making 2D and 3D computer games, from a simple brick breaker to a timed race through a 3D obstacle course. It handles drawing the game, playing sounds, and reading the controls, so you can focus on the rules, levels, and characters.

You can start with a game that already works, make it your own, and replay the same moves to see what changed. The tools are designed for people who write their games in code, with or without an AI coding assistant.

The engine draws [inspiration from other open-source projects](docs/dev/Inspiration.md).

[Manual](docs/man/README.md) · [AI guide](docs/man/AI-Guide.md) · [Games and samples](games/README.md) · [Roadmap](docs/ROADMAP.md) · [Known issues](docs/KNOWN-ISSUES.md)

## Play a game

Download a ZIP, extract it, and launch the executable inside. The games run on 64-bit Windows 10 or newer with Direct3D 12 graphics. The ZIPs include the runtime dependencies, and Windows may warn about the [unsigned executables](docs/man/Exporting.md#what-players-see-on-windows).

| Game | What you’ll play | Windows download | Controls |
| --- | --- | --- | --- |
| **Breakout** | Clear three brick-breaking levels and chase a high score | [Breakout.zip](games/Breakout/release/Breakout.zip) | [Breakout manual](games/Breakout/docs/manual.md) |
| **Paddle Duel** | Play table tennis against the computer | [Pong.zip](games/Pong/release/Pong.zip) | [Paddle Duel manual](games/Pong/docs/manual.md) |
| **Marble Run** | Race a marble through three timed 3D courses with checkpoints, moving platforms, and bumpers | [MarbleRun.zip](games/MarbleRun/release/MarbleRun.zip) | [Marble Run manual](games/MarbleRun/docs/manual.md) |

The [games and samples catalog](games/README.md) includes source links, Jukebox, the Spadework prototype, and small rendering demos.

## Run a game from source

Use a Windows x64 computer with Direct3D 12 graphics, the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0), and an internet connection for initial setup and dependency restore. The repository specifies SDK 11.0.100 in [global.json](global.json).

Clone or download the repository and open a terminal in the directory containing `Shvlchck.slnx`. The first command installs and verifies SDL3. The second launches Breakout.

```powershell
dotnet run --project tools/Shvlchck.Cli -- setup
dotnet run --project games/Breakout/src
```

For a small rendering example, [MixedScene](games/MixedScene/src) draws sprites and a rotating 3D crate in the same scene.

```powershell
dotnet run --project games/MixedScene/src
```

## Make your own game

Scaffold a working star-catching game and open it. The CLI creates the game under `games/StarCatch/`, creates its test project, and adds both projects to the solution.

```powershell
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
dotnet run --project games/StarCatch/src
```

[Starter’s entry point](games/Starter/src/Program.cs) shows how a game hands control to the engine. The game supplies its own resource loading, rules, drawing, and state reports.

```csharp
using Shvlchck.Engine;
using Shvlchck.Games.Starter;

return GameRunner.Run(args, start => new StarterGame(start));
```

Validate the game data, run 120 simulation steps without a window, and run the generated tests.

```powershell
dotnet run --project tools/Shvlchck.Cli -- check games/StarCatch
dotnet run --project tools/Shvlchck.Cli -- run games/StarCatch --steps 120 --screenshots end
dotnet test --project tests/Shvlchck.StarCatch.Tests
```

The headless run saves a state report and a screenshot in `artifacts/runs/StarCatch/`. Add new games to the [games catalog](games/README.md) before running the full repository test suite, which checks the catalog.

To ship a standalone Windows build, follow the [export guide](docs/man/Exporting.md) to set up Visual Studio with **Desktop development with C++**, then run the export command. It writes `games/StarCatch/release/StarCatch.zip`.

```powershell
dotnet run --project tools/Shvlchck.Cli -- export games/StarCatch
```

## What the engine provides

| Area | Capabilities |
| --- | --- |
| Game loop and input | Fixed simulation steps, interpolated rendering, seeded randomness, and named keyboard, mouse, and gamepad actions with recording and playback |
| 2D and 3D rendering | Sprites, sprite sheets, basic meshes, bitmap text, orthographic and perspective cameras, and directional lighting and shadows |
| Audio and music | Uncompressed WAV effects and looping music, separate volume controls, sound effects defined in JSON, and optional Soundtrack Editor song playback |
| Game and player data | External assets, JSON schemas and validation, data packs, and separate storage for settings, high scores, and saves |
| Optional libraries | Menus for title, pause, and settings screens, plus 3D rolling-ball physics with collisions, moving platforms, bumpers, and triggers |
| Developer tools | Game scaffolding, data checks, headless runs, and standalone export |

### Testing without a game window

Use a fixed seed and scripted or recorded input to repeat a run on the same computer. Inspect JSON state reports, screenshots, and sound events to check what changed. Data validation identifies the files that need attention. These are the same tools an AI coding assistant can use from the command line. Play the game normally to judge how it looks, sounds, and feels. [AI guide](docs/man/AI-Guide.md)

### Platform status

The engine is early in development. Windows x64 has been tested on one development computer. Apple Silicon support is experimental. A sample was built and signed, and rendering and gameplay on real Mac hardware still need verification. See the [platform limitations](docs/KNOWN-ISSUES.md#platforms) and [roadmap](docs/ROADMAP.md) for the current scope.

## Work on the engine

After running setup, build the solution and run its tests from the repository root. Graphics tests that need a suitable platform or device skip when it is unavailable.

```powershell
dotnet build Shvlchck.slnx
dotnet test
```

| Path | What’s inside |
| --- | --- |
| [src/](src/) | Engine runtime, including its platform, graphics, audio, and optional libraries |
| [tools/](tools/) | Command-line tools for working with the engine and its games |
| [games/](games/) | Games, prototypes, and samples |
| [tests/](tests/) | Engine, CLI, and game tests |
| [schemas/](schemas/) | Shared JSON schemas |
| [docs/](docs/) | Manuals, engine design, and release documentation |

- **Build a game** · [Manual](docs/man/README.md) · [CLI reference](docs/man/Command-Line.md) · [AI guide](docs/man/AI-Guide.md)
- **Work on the engine** · [Development guide](docs/dev/DEVELOPMENT.md) · [Engine design](docs/dev/Engine-Design.md) · [Repository instructions](AGENTS.md)
- **Follow development** · [Changelog](docs/CHANGELOG.md) · [Release notes](docs/rn/README.md) · [Roadmap](docs/ROADMAP.md)
- **Get help** · [Known issues](docs/KNOWN-ISSUES.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [FAQ](docs/FAQ.md) · [Support](docs/SUPPORT.md)

## License

Copyright © 2026 [Shovelchick Software](https://github.com/Shovelchick).

SHVLCHCK is distributed under the [Apache License, Version 2.0](LICENSE). See [Notices](docs/NOTICES.md) for third-party licenses and credits.
