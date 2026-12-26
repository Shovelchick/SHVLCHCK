<div align="center">

  <img src=".github/logo/SHVLCHCK-ENGN-Red-RedShirt.jpeg" alt="SHVLCHCK-ENGN logo">

  <br>
  <br>

  ![Release 26.12.0.8](https://img.shields.io/badge/Release-26.12.0.8-teal)&nbsp;
  ![Apache 2.0 license](https://img.shields.io/badge/License-Apache_2.0-blue)&nbsp;
  ![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)&nbsp;
  ![Platform: Windows](https://img.shields.io/badge/Platform-Windows-lightgrey)&nbsp;

  <h1>SHVLCHCK</h1>

  <strong>An AI-First Game Engine</strong>

  [MANUAL](docs/man/README.md)&nbsp;&bull;&nbsp;[AI GUIDE](docs/man/AI-Guide.md)&nbsp;&bull;&nbsp;[GAMES](games/README.md)&nbsp;&bull;&nbsp;[ROADMAP](docs/ROADMAP.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)

</div>

---

## About SHVLCHCK

SHVLCHCK is an open source, code-first game engine for building 2D and 3D desktop games with C# and .NET 11. It uses [SDL3](https://www.libsdl.org/) for access to windows, input, sound and graphics, and provides its own game-facing libraries and tools.

There is no editor to learn. A game is a C# program with its rules in code and its settings, levels, pictures and sounds in external data files. The engine handles common tasks such as the game loop, drawing, input, audio, data validation and packaging, while the game decides how it plays.

SHVLCHCK is designed for AI models to write and test games, as well as for programmers who prefer working in code.

**Development status:** Early development, currently version 26.12.0.8. The engine is being built around real games and test programs. Its APIs and data formats can still change.

<div align="center">

  <img src=".github/readme/Breakout.png" alt="Breakout gameplay with colored bricks, a ball and paddle, and the score, level and remaining balls displayed at the top" width="640">

  <p><em>Breakout, a playable game built with SHVLCHCK.</em></p>

</div>

## What makes it AI-first?

The engine gives AI coding assistants a way to work on games without needing to interact with a graphical editor or a live game window.

- **Code and data:** AI models can read and change C# source and JSON files directly.
- **Headless execution:** Run games without opening a window, using recorded input or a written script.
- **Inspectable results:** Read JSON game-state reports, inspect screenshots and see which sounds started.
- **Repeatable testing:** Replay the same input with a fixed random seed and fixed simulation steps. The same program and data produce repeatable results on the same computer.
- **Clear diagnostics:** Validate game data before play, with errors that identify the file and explain the problem.
- **Documented workflow:** The [AI guide](docs/man/AI-Guide.md) contains engine-specific examples and commands, and the repository's tests check its examples.

These tools help an AI assistant implement, inspect and test changes. A person still needs to judge how a game sounds, looks and feels during normal play.

## What works today

| Area | Current capabilities |
|---|---|
| Game loop | Fixed-step simulation, interpolated drawing and seeded random numbers |
| 2D and 3D graphics | PNG textures, sprites, sprite sheets, basic meshes, orthographic and perspective cameras, a camera that follows something, mixed 2D/3D scenes |
| Lighting | Directional lighting, shadows, smooth edges for 3D shapes, and upright or camera-facing sprites |
| Text | Bitmap fonts, world and screen text, wrapping and alignment |
| Input | Named keyboard, mouse and gamepad actions; input recording and playback |
| Physics | Balls that roll, slide, bounce and push each other on 3D ground of any shape, with moving platforms, bumpers and areas that notice them; an optional library |
| Menus | Title, pause and settings screens for keyboard, mouse and gamepad, with volume and full-screen settings; an optional library |
| Audio | Uncompressed WAV sound effects, sounds that go on and change while they play, and one looping music track, with separate volume controls; simple sounds made from JSON descriptions |
| Game data | JSON configuration, schema generation and validation, external assets and packaged data |
| Player data | Settings, high scores and saves stored separately from the game |
| Testing | Headless games, scripted input, screenshots, JSON state reports and sound-event checks |
| Tools and export | Game scaffolding, data validation, game execution without a window, data packing and standalone game exports |

The engine does not yet provide physics for anything but balls, model loading, scene and entity systems, animations, particles or tile maps.

See [Known issues](docs/KNOWN-ISSUES.md) for limitations and [Roadmap](docs/ROADMAP.md) for planned work.

### Supported platforms

| Platform | Status |
|---|---|
| Windows x64 | Tested on Windows with a Direct3D 12-capable graphics card; requires 64-bit Windows 10 or newer |
| macOS (Apple Silicon) | Experimental platform code and Metal shaders; CI has built and signed a sample, but graphics and gameplay have not been verified on a real Mac. Not supported yet. |
| Linux, mobile, consoles and browsers | Not supported or currently planned |

The Windows testing so far is limited to one development computer. See [platform limitations](docs/KNOWN-ISSUES.md#platforms) for details.

## Play Breakout

Breakout is SHVLCHCK's first complete game, with three levels, menus, sounds and high scores.

Download [Breakout.zip](games/Breakout/release/Breakout.zip), extract the archive and start `Breakout.exe` on Windows. Players do not need to install .NET or SDL3.

The program is unsigned, so Windows may warn you or block it. See [what players see on Windows](docs/man/Exporting.md#what-players-see-on-windows).

Move the paddle with the arrow keys, A and D, the mouse or a gamepad. Press Space to launch the ball. For the full controls, see the [Breakout manual](games/Breakout/docs/manual.md).

### More games and samples

| Project | Description | Play or explore |
|---|---|---|
| Breakout | Brick-breaking game with three levels | [Manual](games/Breakout/docs/manual.md) · [Download](games/Breakout/release/Breakout.zip) |
| Paddle Duel | Table tennis against the computer | [Manual](games/Pong/docs/manual.md) · [Download](games/Pong/release/Pong.zip) |
| Marble Run | Roll a marble through three timed 3D courses with checkpoints, moving platforms and bumpers | [Manual](games/MarbleRun/docs/manual.md) · [Download](games/MarbleRun/release/MarbleRun.zip) |
| Starter | The starter game copied when a new game is created | [Source](games/Starter/src) |

The [full games and samples list](games/README.md) also includes Window, MixedScene and ManySprites, which demonstrate individual engine capabilities.

## Getting started

To develop games or work on the engine, you need:

- A supported Windows computer with Direct3D 12 graphics.
- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0); the repository uses SDK 11.0.100 as specified in [global.json](global.json).
- An internet connection for the first setup and dependency restore.

Clone or download this repository. Run the following commands from its root, the directory containing `Shvlchck.slnx`.

Install and verify the engine's required SDL3 library:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

Run an existing game from source:

```sh
dotnet run --project games/Breakout/src
```

To explore the engine's mixed 2D and 3D rendering instead:

```sh
dotnet run --project games/MixedScene/src
```

## Make your own game

Create a new project from Starter, a working game about catching falling stars:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
dotnet run --project games/StarCatch/src
```

The `new` command creates the game under `games/StarCatch/`, creates its test project and adds both projects to the solution.

A game's entry point is small. For example, [Starter's Program.cs](games/Starter/src/Program.cs) contains:

```csharp
using Shvlchck.Engine;
using Shvlchck.Games.Starter;

return GameRunner.Run(args, start => new StarterGame(start));
```

Your game defines how it loads resources, updates its rules, draws each frame and reports its state.

Validate the game data, run the game without a window for 120 simulation steps, capture a screenshot and run its tests:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/StarCatch
dotnet run --project tools/Shvlchck.Cli -- run games/StarCatch --steps 120 --screenshots end
dotnet test --project tests/Shvlchck.StarCatch.Tests
```

The headless run saves the state report and screenshot to `artifacts/runs/StarCatch/`. The game-specific test command runs the tests created for your game. Before running the entire repository's test suite, add the new game to [the games list](games/README.md), as required by the repository's tests.

When the game is ready, export a standalone Windows program. This step also requires Visual Studio with **Desktop development with C++**:

```sh
dotnet run --project tools/Shvlchck.Cli -- export games/StarCatch
```

The export produces `games/StarCatch/release/StarCatch.zip`. Players can run the packaged game without installing the engine, SDK or native dependencies.

Follow the [manual](docs/man/README.md) for a complete walkthrough, the [AI guide](docs/man/AI-Guide.md) for examples, [Command line tool](docs/man/Command-Line.md) for every command and [Exporting a game](docs/man/Exporting.md) for packaging and licensing requirements.

## Repository structure

| Location | Purpose |
|---|---|
| [src/Shvlchck.Core](src/Shvlchck.Core) | Core types, timing, game data, input and player files |
| [src/Shvlchck.Platform](src/Shvlchck.Platform) | Native SDL3 integration and platform services |
| [src/Shvlchck.Graphics](src/Shvlchck.Graphics) | Rendering, cameras, sprites, meshes, lighting, textures and fonts |
| [src/Shvlchck.Audio](src/Shvlchck.Audio) | Sound loading and mixing |
| [src/Shvlchck.Music](src/Shvlchck.Music) | Songs of the Soundtrack Editor, for games that want them |
| [src/Shvlchck.Physics](src/Shvlchck.Physics) | Balls and everything they touch, for games that want them |
| [src/Shvlchck.Menus](src/Shvlchck.Menus) | Menus and player settings, for games that want them |
| [src/Shvlchck.Engine](src/Shvlchck.Engine) | Game lifecycle, game loop and headless execution |
| [tools/Shvlchck.Cli](tools/Shvlchck.Cli) | Setup, scaffolding, validation, execution and export commands |
| [games/](games/) | Playable games, prototypes and test programs |
| [tests/](tests/) | Engine, tooling and game tests |
| [schemas/](schemas/) | Shared JSON schemas |
| [docs/](docs/) | Manuals, design documentation, roadmap and support information |

## Development and documentation

After the initial setup, build the repository or run its full test suite:

```sh
dotnet build Shvlchck.slnx
dotnet test
```

Some graphics tests require a suitable graphics card and are skipped when the required platform or device is unavailable.

| Resource | What it covers |
|---|---|
| [Manual](docs/man/README.md) | Building your first game and using engine features |
| [Command line tool](docs/man/Command-Line.md) | Every command, with an example of each |
| [AI guide](docs/man/AI-Guide.md) | Engine examples and workflow for AI coding assistants and developers |
| [Engine design](docs/dev/Engine-Design.md) | Architecture, design decisions and implementation steps |
| [Development](docs/dev/DEVELOPMENT.md) | Building, testing, exporting and contributing to the engine |
| [Roadmap](docs/ROADMAP.md) | Completed and upcoming development steps |
| [Known issues](docs/KNOWN-ISSUES.md) | Current limitations and unverified features |
| [Troubleshooting](docs/TROUBLESHOOTING.md) | Engine error codes and solutions |
| [FAQ](docs/FAQ.md) | Short answers to common questions |
| [Changelog](docs/CHANGELOG.md) | What has changed |
| [Release notes](docs/rn/README.md) | What each release has and what is known not to work |
| [Repository instructions](AGENTS.md) | Rules for developers and AI coding assistants |
| [Support](docs/SUPPORT.md) | Reporting bugs and requesting features |

## License

Copyright &copy; 2026 [Shovelchick Software](https://github.com/Shovelchick)

SHVLCHCK is distributed under the [Apache License, Version 2.0](LICENSE). See [Notices](docs/NOTICES.md) for the licenses and credits of third-party software used by the engine.
