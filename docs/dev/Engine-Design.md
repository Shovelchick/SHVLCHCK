❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Engine Design</h1>

</div>

This document says what SHVLCHCK is, how it will be built, and the steps to build it. It was written on 2026-12-23, before any engine code existed, so everything under [Design](#design) is a plan until a step proves it. Steps 1 to 8 are done. On Windows they have proven the window, the game loop, the project layout, the single-file export, drawing 2D and 3D together, loading data from outside the engine, input, sound and text. The first game, Breakout, is complete, with menus, sounds and high scores, and is exported as one file that players can start.

| CONTENTS |
|---|
| [What we are building](#what-we-are-building) |
| [Decisions](#decisions) |
| [Design](#design) |
| [Risks](#risks) |
| [Open questions](#open-questions) |
| [How the steps work](#how-the-steps-work) |
| [Rules for every step](#rules-for-every-step) |
| [Steps](#steps) |
| [Sources](#sources) |

***

## What we are building

SHVLCHCK is an open source game engine for Windows and macOS desktops. It is a set of C# libraries, closer to MonoGame than to Unity or Godot, and it has no editor. An AI model writes most of the games made with it.

| Goal | How the design meets it | Proven in |
|---|---|---|
| Code first | Games are ordinary C# programs that use the engine's libraries | Step 1 |
| AI first | Runs without a window, repeatable results, screenshots, exact error messages, a guide written for AI | Steps 7 and 9 |
| Windows and Apple Silicon Macs | SDL3 underneath, with our own layer over it | Steps 1, 2 and 8 |
| 2D first, with real 3D | Sprites and models share one world, one camera and one depth buffer | Step 3 |
| Many genres | Each game proves one new technology, and the reusable parts move into the engine | Step 11 onward |
| Modular | A few libraries with one-way dependencies | Step 1 |
| Information kept outside the engine | Settings, levels, art and text live in data folders and JSON | Step 4 |
| Games start as "GameName", in one file when possible | Each game is exported as its own program with its data inside | Steps 2 and 8 |

### Not planned for now

- An editor.
- Linux, phones, consoles and browsers. The design avoids blocking Linux later.
- C# mods for exported games.
- Networking.
- Copying code from other projects. `AGENTS.md` has the rule.

***

## Decisions

| Decision | Status | Reason |
|---|---|---|
| Apache 2.0 license | Decided, may change | Easiest to change before other people contribute code |
| .NET 11 and C# 15 | Decided | Both were released in November 2026 |
| Not built on MonoGame | Decided | We build most of the technology ourselves |
| SDL3 for windows, input, sound output and graphics access | Decided | It covers Windows and macOS through one interface, and we can replace it because games never see it |
| Breakout is the first game | Decided | Small, but it needs drawing, input, sound, text, data and export |
| Features move into the engine once a game proves them | Decided | Keeps one-off code out of the engine |
| Exported games read their packed data in place and never unpack it | Decided | An update can never run with old data |
| No C# mods in exported games | Decided | Exported games are compiled to native code, which cannot load new C# |
| Code names use `Shvlchck` | Decided | Matches the engine's name, SHVLCHCK |
| "Open Anyway" on Macs is acceptable | Decided | Avoids the $99 a year Apple account |
| Everything that changes how a game plays or looks is in data files, where possible | Decided | csb wants to tune games without touching code |
| Everything needed to work on a game is in `games/<Name>/src/`, with its data and build output | Decided | Its manual and its download are next to it |
| Exported games are committed as zips in `games/<Name>/release/` | Decided | Visitors can download the sample games next to their source. Git keeps every committed version, so a zip is replaced only when it is worth it |
| Game logic stays in C#, and JSON holds only data | Proposed | Stops JSON turning into a second programming language |
| A marble game is the second game | Proposed | It needs physics and mixed 2D and 3D together |

***

## Design

### Repository layout

```text
src/
  Shvlchck.Core/        time, random numbers, input state, data loading, packs, errors
  Shvlchck.Platform/    SDL3 calls, windows, input devices, sound device
  Shvlchck.Graphics/    textures, sprites, meshes, cameras, text
  Shvlchck.Audio/       sounds, music, mixing
  Shvlchck.Engine/      the game loop, and the one library a game starts from
tools/
  Shvlchck.Cli/         setup, new, check, run, pack, export and shaders commands
build/                  build settings shared by every program made with the engine
games/                  games, and small test programs that each show one feature
  README.md             a list of all of them, with links to their manuals, sources and downloads
  Starter/              the game that the new command copies
  Breakout/
    docs/               manual.md, which explains the game to players
    release/            the exported game for visitors to download, one zip for each system
    src/                everything needed to work on the game: the project, the code, the schemas and the build output
      data/             everything a person or an AI might want to change
tests/
```

A game keeps everything that is needed to work on it in its `src/` folder, and next to it are its manual and its download. People who read about the engine find a sample game, its source and the finished program in one place. The `check`, `run`, `pack` and `export` commands accept the short form, such as `games/Breakout`, and name everything after the project and never after the folder. `dotnet run` does not know the short form and needs `games/Breakout/src`. The samples in this document are the test programs Window, MixedScene and ManySprites. They were in a folder of their own until csb asked for everything to be in one place.

Dependencies go one way. `Core` depends on nothing else here. `Platform` and `Audio` depend on `Core`, `Graphics` depends on `Core` and `Platform`, and `Engine` depends on all of them. A library is split only when a game would really want one half without the other. Physics, voice and user interface libraries will be added when a game needs them.

`Core`, `Audio` mixing and every game's rules must run without a window, graphics card or sound device, so that tests can cover them.

### Names

Namespaces, projects, packages and commands start with `Shvlchck`. If the engine's name has to appear in a program, it comes from one place in the code.

### SDL3

- Use the stable 3.4 series, pinned to 3.4.22. SDL 3.6 is in beta and expected in January 2027, so step 11 decides whether to move.
- Write our own small set of bindings for only the SDL functions we call, internal to `Shvlchck.Platform` and `Shvlchck.Graphics`. Building SDL3 into an exported game needs control over how it is linked, which is why we do not start from a ready-made binding package. Tests check the size and layout of every structure we pass to SDL.
- No SDL type appears in the public API. `Shvlchck.Platform` has no public types at all, and a test keeps it that way.
- During development, SDL3 is a normal separate library next to the program. Only exporting builds it in. The `export` command builds that version from the official source of the same release, and keeps it in `artifacts/native/sdl3-static/`.
- The `setup` command downloads the pinned version, checks it and puts it in `artifacts/native/sdl3/`, which git ignores. Every fresh copy of the repository needs it once before building, including an automatic build. The command is `dotnet run --project tools/Shvlchck.Cli -- setup`.
- The version number is in `src/Shvlchck.Platform/Sdl3/SdlVersion.cs`, and the checksums are in `tools/Shvlchck.Cli/Setup/Sdl3Package.cs` and `tools/Shvlchck.Cli/Export/Sdl3Source.cs`. Change them together.

### Game loop and time

Each frame runs in this order: read input, run zero or more simulation steps, update sound, draw, present.

The simulation runs in fixed steps, 60 a second unless the game's settings say otherwise. Drawing happens as often as the display allows and blends between the last two steps. After a stall the loop runs at most five steps and drops the rest, so a slow moment never snowballs.

A game is a class that inherits `Game`. Its `Program.cs` has one line, `return GameRunner.Run(args, start => new MyGame(start));`. The `GameStart` holds the game's data, the player's files and the random numbers. The engine opens the window and calls these methods:

- `Load` makes the game's textures, meshes, fonts and sounds. It runs once, at the start, and a game can leave it out. It gets the `GameDevices`: the graphics card, the sound mixer and the window. Through the window a game can switch to full screen or end itself.
- `Update` runs one simulation step. It gets the step's number and length, and what the player does in that step.
- `Draw` draws one picture and gets a `Frame`, whose `Blend` value says how far the picture is between the last two steps.
- `ReportState` adds what someone who cannot see the picture needs to know, such as the score and the places of things. A game can leave it out.

During development, the options after the program's name decide how it runs. Without any, it opens a window. `--record` and `--play` are described under [Input](#input), and `--headless` under [AI first](#ai-first).

While the window is minimized the game and its sound pause. It does not catch up on that time afterwards.

Game code gets the time, random numbers and input from the engine and never from the system. `RandomNumbers` always gives the same numbers for the same seed, on every system. A game in a window gets a new seed each time, and a run without a window uses 0 unless it is told another. The same build, starting number and recorded input must then give the same result on the same machine. We do not promise identical results between Windows and macOS, because floating-point math can differ.

### Input

A game's code knows only the names of actions, such as "move-left". Its `data/input.json` connects each action to keys, mouse buttons, gamepad buttons and stick directions:

```json
{
  "$schema": "../../../../schemas/input.schema.json",
  "formatVersion": 1,
  "actions": {
    "move-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
    "launch": ["keySpace", "mouseLeft", "gamepadSouth"]
  }
}
```

Step 5 built this. What it settled:

- **`InputState`** answers three questions about an action: `IsDown`, `WasPressed` and `GetStrength`, which goes from 0 to 1 for a stick that is pushed only partly. It also has the place of the mouse and the size of the picture. An unknown action is an error that lists the actions the game has.
- **Keys go by their place on the keyboard,** named after the letters of a US keyboard, so "keyA" is in the same place on every keyboard.
- **Short presses count.** A key that is pressed and let go between two steps is still down for one step.
- **All connected gamepads** control the same player. Several players on one computer wait for a game that needs them.
- **Recordings** hold the seed and the actions of each step, not the keys. They still work after `input.json` connects other keys, but only with the same program and data. They are JSON and list only what changed.
- **Recording and playing back** work in a window with `--record <file>` and `--play <file>`, for every game. Runs and tests without a window can use the same recordings.
- **Scripts** are written input, such as `hold move-left for 30 steps`. They work wherever a recording does. Step 7 added them.
- **Not there yet:** changing keys inside a game, the mouse wheel, typing text, vibration, and hiding or holding on to the mouse pointer.

### Drawing 2D and 3D together

- **One world.** X points right, Y points up and Z points toward the viewer. Models in the common glTF format use the same directions. Sprites are flat shapes placed in this world, and each sprite sheet says how many pixels make one unit.
- **Screen space** is separate and is for text and menus. It starts at the top left with Y pointing down, and is measured in pixels. `Frame.DrawOnScreen` draws there, always on top of the whole world. The mouse and `Camera.WorldToScreen` use the same places.
- **One camera type** with a flat (orthographic) or perspective view. A 2D game uses the flat view and never has to think about Z.
- **One depth buffer.** In each draw layer, the solid models are drawn first. The sprites and see-through models follow from back to front, and the depth buffer hides the parts that are behind a solid model. All sprites count as see-through, because their edges usually are.
- **Draw layers.** A higher layer always covers a lower one, whatever the positions are, so a 2D game can force the order. Sprites in the same layer with the same Z cover the ones drawn before them.
- **Graphics access** goes through SDL3's GPU interface, which uses Direct3D 12 on Windows and Metal on macOS. On Windows it needs Windows 10 or newer.
- **Shaders** are written once in HLSL and converted ahead of time for each system with SDL_shadercross. The converted files are kept in the repository, so only someone changing a shader needs the converter. The `shaders` command builds the converter and runs it, and a test fails when a shader changed but was not converted again. [DEVELOPMENT.md](DEVELOPMENT.md#change-a-shader) has the versions.
- **Drawing without a window** uses the same code and writes to an image instead of the screen. This is how an AI takes screenshots.

Step 3 proved this on Windows with the MixedScene sample. What it settled:

- **Sprites** always face the positive Z direction. They turn only within their own plane, around their center.
- **Batches.** Sprites that follow each other in the drawing order and use the same texture are drawn with one command. A game with many sprites should put them on few sheets.
- **Two see-through things that pass through each other** are drawn whole, one after the other, so the overlap can look wrong. A sprite passing through a solid model is right.
- **Screen and world.** `Camera.WorldToScreen` gives the pixel of a place in the world. `Camera.ScreenToWorld` gives the place under a pixel at a chosen Z, which is 0 for most 2D games. Both can answer that there is no such place.
- **PNG.** Our own reader handles every kind of color, interlacing and transparency in the PNG standard. It ignores color profiles.
- **Colors** are mixed in the same values that image files store, as most 2D programs do. Lighting will need a different way of mixing.
- **Speed.** On csb's PC (GeForce RTX 4070), 180,000 moving see-through sprites stay above 60 pictures a second in a normal release build, and 150,000 in an exported one. Drawing makes no garbage. The processor is the limit, and most of its time goes to putting the sprites in order.
- **Not there yet:** lighting, model files, smaller copies of textures for things that are far away, smoothed model edges, and a way to free a texture or mesh before the game ends.

### Data outside the engine

Each game has a `data/` folder next to its project. During development the game reads it directly, so changing a file and restarting is enough. An exported game reads the same files from a pack inside the program. The starting file is `data/game.json`:

```json
{
  "$schema": "../../../../schemas/game.schema.json",
  "formatVersion": 1,
  "id": "breakout",
  "title": "Breakout",
  "publisher": "Shovelchick",
  "version": "0.1.0",
  "window": { "width": 1280, "height": 720 },
  "stepsPerSecond": 60
}
```

- **Everything a person might tune.** Sizes, positions, speeds, timings, colors and counts are in data files, also for things that are only drawn. A number stays in the code only when it is part of how the code works. csb decided this after playing Breakout.
- **Strict.** An unknown name, a missing value or a wrong type is an error that gives the file, the line, what was expected and how to fix it. Nothing is silently replaced with a default. A value can be left out only when its C# type can be null.
- **Described.** Each kind of file has a JSON schema generated from the C# type that reads it, so the description cannot drift from the code. Editors and AI models can both use it.
- **Versioned.** Each file has a `formatVersion`, so a later engine can recognize an older file.
- **Checked.** `check` reads all of a game's data and lists every problem at once, without starting the game.
- **Small files.** One file per level, item or character, in clearly named folders, instead of one huge settings file.
- **Exact names.** File names are lowercase, and the wrong case is an error on every system, so a game cannot work on Windows and fail elsewhere.

JSON is read with .NET's source-generated reader, because exported games cannot use the reflection-based one.

Player settings, high scores and saves go in the player's own folder: `%APPDATA%` on Windows and `~/Library/Application Support` on macOS, in folders named after the publisher and the game's `id`. They never go next to the game.

Step 4 built this. What it settled:

- **One checker.** A game and the `check` command use the same code. `check` does not know a game's C# types, so it reads the schema that each file names in `$schema`. Every JSON file in a data folder therefore needs a `$schema`. Rules that no schema can express, such as "each level has at least one brick", belong in the game's own tests.
- **A new kind of file** is a C# record whose properties have a `[DataValue]` description, plus one `DataFormat`. [DEVELOPMENT.md](DEVELOPMENT.md#add-a-kind-of-data-file) shows how.
- **Schemas** are in `schemas/` for the engine and in a `schemas/` folder next to each game's `data/`. A test fails when one is out of date, and gives the command that updates it.
- **References.** A value can be the name of another data file. A name with no file behind it is an error on the line that has it.
- **Pictures and sounds.** `check` also reads every PNG and WAV file completely.
- **Broken JSON.** When a file is not JSON at all, only its first mistake is listed, because everything after it would be a guess. The other files are still checked.
- **Packs** have a checksum for the index and one for each file, so any damage is noticed. Only the index stays in memory, and a file is read when the game asks for it.
- **Saves** are written next to the old file, which is then replaced in one step. A save that cannot be read is kept with `.unreadable` after its name when a new one is written.
- **Colors** are text such as `"#2b2b2b"`, or `"#2b2b2b80"` for one that is half see-through. Step 5 added them.
- **Not there yet:** listing or deleting player files, and reading a very large file in parts.

### Exporting a game

Exporting turns a game into its own program with its own name, icon and version. The player never sees the engine's name unless the game shows it.

1. `check` runs, and any data problem stops the export.
2. The `data/` folder becomes one pack file, with an index that lets the game read any entry in place.
3. The game is compiled to native code with .NET's Native AOT, with SDL3 built in as a static library.
4. The pack is embedded in the program during the build. On Windows the result is one `.exe`, and on macOS the program is inside the `.app`, which players see as one item.
5. A game is moved into `games/<Name>/release/`, as `<Name>.zip` for Windows and `<Name>-macOS.zip` for a Mac.

The Windows version is built on Windows and the Mac version on a Mac, because Native AOT does not build one from the other. The development commands are left out of exported games.

Step 2 proved part 3 on Windows with the Window sample. Building SDL3 in works, so the fallback of an `.exe` plus `SDL3.dll` is not needed there. GitHub's Mac has built and signed the Mac version of the sample, but nobody has started it on a real Mac yet. What step 2 settled:

- The command is `dotnet run --project tools/Shvlchck.Cli -- export <program folder>`, and the result went in `artifacts/export/` until the games got their `release/` folders. Step 4 added parts 1, 2 and 4.
- `dotnet publish` alone would leave the data out, so the build refuses it and names the export command.
- A program can be exported when its folder imports `build/Shvlchck.Game.props` and `build/Shvlchck.Game.targets`, the way `games/` does.
- The export stops if the build makes any other file that the program may need, so a second file can never be forgotten.
- Exported Windows programs open no console window.
- On a Mac, the oldest supported version is macOS 14, the same as .NET 11. SDL3, the program and the `.app` all say so.

Step 8 did the rest with Breakout. What it settled, and [Exporting.md](../man/Exporting.md) explains it for people who make games:

- **`game.json` names the game.** The file, its properties and its icon come from `title`, `publisher`, `version` and `icon`, read from the pack that goes into the program. The icon is one PNG of 1024 by 1024 pixels, and the export makes the Windows and Mac formats from it.
- **Development options are gone.** A switch that the export sets removes their code while compiling. An exported game ignores all arguments.
- **A problem shows a message.** It says what the player can do and has the error text for the people who made the game. It needs neither a window nor a graphics card.
- **Licenses.** The export puts the licenses of the engine, SDL3 and .NET into the program. `GameWindow.ShowLicenses` opens them in the player's text program, because they are too long for a game's own screen. Every game has to offer this itself.
- **Not there yet:** a warning when a game never offers its licenses, and signing with a certificate. The program also has the paths of the folders it was built in.

A very large game may need its pack as a separate file.

### AI first

No AI model has seen this engine before, so these are core features:

- **One way to do each thing**, with small and predictable names, so that a model does not have to guess.
- **Errors that say how to fix the problem**, not only what went wrong.
- **Runs that check themselves.** One command runs a game without a window for a set number of steps with recorded input, then saves screenshots and the game's state as JSON.
- **A guide for AI** at `docs/man/AI-Guide.md`. It is short enough to read in one go, and every example in it is built by the tests.
- **A real test.** In step 9, a model that knows only the guide has to build a small game.

Step 7 built this. What it settled:

- **The `run` command** builds a game, starts it as a separate program with `--headless` and shows what it says. A game that crashes completely can therefore still be reported. The exit code tells a mistake in the data (1) from wrong options (2), a mistake in the game's code (3) and one that keeps it from building (4).
- **A step that takes longer than 30 seconds** ends the run, because it is most likely an endless loop.
- **`state.json`** holds the seed, the number of steps and what the game reported at the end and at each screenshot. Two equal runs give the same file, byte for byte, so it has no times or dates in it.
- **Runs, recordings and tests** start like a new player. They keep the player's files in memory, so they never read or change the real ones.
- **`HeadlessGame`** plays the real game in a test, in the same way as the run command. A graphics card is needed only for screenshots.
- **The `new` command** copies `games/Starter` and its tests, and changes the names. Starter is built and tested like everything else, so a new game cannot be out of date.
- **The guide's examples** are parts of files that the tests build, and a test compares them word for word.

### Sound and text

Our own mixer combines sounds, and SDL3 sends the result to the speakers. WAV comes first, because Breakout needs only short sounds. Compressed music waits for a game that needs it.

Text uses fonts stored as an image plus a JSON file. Reading TTF files directly waits for a game with a lot of text.

Step 6 built both. What it settled for sound:

- **`SoundMixer`** plays effects and one piece of music, which repeats. Each effect has a volume, a left-right position and a pitch. Effects and music also have a volume of their own, for the player's settings.
- **Up to 64 effects** play at once. One more takes the place of an older one, so a game never has to count them.
- **Loud moments** are squeezed instead of cut off, so many sounds at once do not crackle.
- **WAV files** can be mono or stereo with 8, 16, 24 or 32 bits, at any common speed. The mixer works at 48,000 samples a second.
- **No sound device** is not an error. The game writes one warning to the console and goes on in silence. Tests and screenshots use the mixer without a device.
- **Not there yet:** compressed files, fading from one piece of music to another, and stopping one effect early.

And for text:

- **`Text`** has a font, words, a position, a line height and a color, and can be wrapped and aligned. The same type is drawn on the screen or in the world, and `Measure` says how large it is.
- **A missing character** is an error that names it, because an empty box would go unnoticed. `Font.CanDraw` asks first.
- **Characters are drawn as sprites,** so text needs no shader of its own. One font picture serves all sizes and gets softer when it is much larger than it was made.
- **Not there yet:** letters that move closer together in pairs, several colors in one text, outlines, and languages that join letters or are written from right to left.

The menus are in Breakout and not in the engine. Step 11 decides what moves. Breakout ships its settings for a new player in `data/settings.json`, and writes the player's own in the player's folder.

***

## Risks

| Risk | What we do about it |
|---|---|
| An exported program has never been started on a real Mac. GitHub's Mac built and signed the Window sample, and ran it for 5 seconds | Someone has to try it. If SDL3 built into the program causes trouble, the `.app` can carry SDL3 as a separate library, and players still see one icon |
| "General purpose" grows without end | Nothing enters the engine unless a game needs it |
| GitHub does not always have a Mac free. On 2026-12-23 it gave up on several Mac builds after about 15 minutes, and the run turned red although nothing was wrong | Look at the reason before looking for a mistake, and use **Re-run failed jobs** |
| Mac problems go unnoticed because most work happens on Windows | `.github/workflows/build.yml` builds, tests and exports on a Mac after each push to `development` or `main` |
| Automatic builds use up GitHub's monthly allowance if the repository is private, and Mac minutes cost about six times as much as Windows minutes | A new push cancels the run before it. If the allowance runs low, run the Mac build only for `main` |
| An automatic Mac build cannot show how a game looks, sounds or feels | Someone has to play on a real Mac before we call macOS supported |
| SDL_shadercross has no published release | The `shaders` command pins exact commits and checks their checksums, and the converted shaders stay in the repository. GitHub makes the archives of the commits itself. If it ever packs them differently, the command refuses them until someone checks the new ones |
| The Metal shaders have never drawn anything | The automatic Mac build tries to draw MixedScene and keeps the pictures |
| Graphics cards draw slightly differently, so saved pictures may not match on another one | The comparison allows small differences. It has only been tried on an NVIDIA card |
| Windows warns players about unsigned programs | Accepted for now, and mentioned in the notes that ship with a game |
| `.gitignore` skips `x64/`, `artifacts/`, `Release/`, `*.obj`, `*.cache` and `*.meta` | Avoid those names for files we want to keep, and use glTF for models. `games/*/release/` is an exception and is kept |
| Each committed export makes the repository about 5 to 10 MB larger forever | Commit a new zip only for a version that visitors should have |

***

## Open questions

1. **Do you have an Apple Silicon Mac?** GitHub builds the Mac version automatically, but somebody has to see and play the result.
2. **Is the marble game second?** Step 11 plans it unless you choose another.
3. **Does game logic stay in C#, with JSON only for data?** The design assumes yes.
4. **Should players be able to change a game's data?** The data is packed inside an exported game, so this would need a folder of replacement files in the player's own folder. It is not in the steps yet, and a game could turn it on later.
5. **Should the README still list Linux?** Its badge does, but Linux is waiting. Step 10 removes it unless you say otherwise.

***

## How the steps work

When a step is finished, say **"Start the next step on a new thread"** in the project chat. A new thread opens with the model, effort and prompt written here.

- The models are Claude Opus 5.6 (`claude-opus-5-6`) and Claude Sonnet 5.6 (`claude-sonnet-5-6`). Opus is Anthropic's suggested starting point for long coding work. Sonnet costs half as much and suits smaller, well-defined work.
- Higher effort is for steps that later steps are built on, where a mistake is expensive. Medium is the normal setting for both models.
- Claude Fable 5.2 (`claude-fable-5-2`) costs twice as much as Opus. Use it at high effort if a step fails twice on Opus. Claude Haiku 5.5 is not suggested for any of these steps.
- The prompts give permission for the downloads they name. Starting a step gives that permission.

***

## Rules for every step

1. Read `AGENTS.md`, this document and the specialist files that `AGENTS.md` lists for the task. `.github/development/` is off-limits.
2. Do only the step you were given. If it turns out to be too big, finish a part that runs, then say what is left.
3. Stage the files you changed, and only those. Never commit or push, because csb does both. Another thread may be working in the same folder, so leave its changes alone.
4. Study the projects in `docs/dev/Reference-Catalog.md` for ideas, but write our own code. Record each inspiration in `docs/dev/Inspiration.md`.
5. Check your work: follow the "Code rules" in `AGENTS.md`, including tests for all the code you add or change. Build without warnings, run all the tests, then run the program. If something could not be checked, say so. A sound, or how a game feels, needs csb.
6. Re-read the current file in `docs/dev/makingof/` just before adding your work to it.
7. Update this document: set the step's status, and correct any part of the design that turned out differently. If a later step or its prompt has to change, change it here and include the new text in your final report, because the project's memory holds a copy of the steps.
8. Finish with a short report in plain words: what works now, the exact command to see it, what csb should look at, and anything csb must decide.

***

## Steps

| Step | Status | What you can see at the end | Model | Effort |
|---|---|---|---|---|
| [1. Open a window](#step-1-open-a-window) | Done | A colored window | Opus 5.6 | high |
| [2. Prove the single-file export](#step-2-prove-the-single-file-export) | Done | One `.exe` that opens the window | Opus 5.6 | high |
| [3. Draw sprites and a model together](#step-3-draw-sprites-and-a-model-together) | Done | A scene mixing 2D and 3D | Opus 5.6 | xhigh |
| [4. Load and check game data](#step-4-load-and-check-game-data) | Done | Clear errors for broken data | Opus 5.6 | medium |
| [5. Make Breakout playable](#step-5-make-breakout-playable) | Done | A playable game | Opus 5.6 | medium |
| [6. Add sound, text and menus](#step-6-add-sound-text-and-menus) | Done | A complete small game | Opus 5.6 | medium |
| [7. Let AI run and check games](#step-7-let-ai-run-and-check-games) | Done | A game that is played and pictured by one command | Opus 5.6 | high |
| [8. Export Breakout](#step-8-export-breakout) | Done | `Breakout.exe` and `Breakout.app` | Opus 5.6 | medium |
| [9. Have a new AI build a game](#step-9-have-a-new-ai-build-a-game) | Next | A second small game | Sonnet 5.6 | medium |
| [10. Write the README and manual](#step-10-write-the-readme-and-manual) | Waiting | A front page that explains the engine | Sonnet 5.6 | medium |
| [11. Plan the second game](#step-11-plan-the-second-game) | Waiting | The next set of steps | Opus 5.6 | high |

Status is one of Waiting, Next, In progress or Done.

### Step 1: Open a window

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** the project layout, the game loop and the SDL3 layer are hard to change later.

**Result:** done on 2026-12-23. `dotnet run --project games/Window/src` opens the window on Windows, and `dotnet test` runs the tests. macOS is untested: the code and the setup command have a macOS path that has never been run. Drawing to a real window is not covered by the automatic tests, and was checked by running the sample.

```text
Do step 1 of the SHVLCHCK game engine: open a window.

SHVLCHCK is a new C# game engine in D:\Repositories\Shovelchick\SHVLCHCK. It has no engine code yet. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there. Follow the design and its "Rules for every step".

Build:
- A solution for .NET 11 with the folder layout from the design. Create only the projects this step needs: Shvlchck.Core, Shvlchck.Platform, Shvlchck.Graphics, Shvlchck.Engine, Shvlchck.Cli, a sample named Window, and tests.
- A Directory.Build.props that turns on EnforceCodeStyleInBuild, so that every build checks the braces rule in .editorconfig.
- Shared build settings: nullable reference types on, warnings treated as errors, and the Native AOT compatibility checks on for the libraries.
- Our own minimal SDL3 bindings, kept internal, with tests for structure sizes and layouts.
- A "setup" command in Shvlchck.Cli that downloads the pinned SDL3 version into a folder git ignores and verifies its checksum.
- Code names that start with Shvlchck.
- The game loop from the design, with fixed steps, the limit after a stall and blending between steps. Test it with a fake clock.
- The Window sample: it opens a window through SDL3's GPU interface, slowly changes its background color, survives resizing and minimizing, and closes cleanly.

You may download SDL 3.4.22 from the official libsdl-org/SDL releases on GitHub, and xUnit with its test runner from NuGet.

Leave out sprites, sound, game data and exporting. Later steps cover them.

Done when one command, given in your report, opens the window on Windows, the tests pass, and SDL's own types do not appear in the public API. This PC cannot test macOS, so say that macOS is untested.
```

### Step 2: Prove the single-file export

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** this is the least certain part of the plan, and linking problems take patience.

**Before you start it:** Windows exports need **Desktop development with C++** in Visual Studio Community 2026. It was installed when step 2 checked on 2026-12-23.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- export games/Window` makes one `Window.exe` of 3.9 MB with SDL3 inside, and it runs from an empty folder with nothing beside it. On csb's PC (Windows 11, NVIDIA GeForce RTX 4070) its window appears after about 0.06 seconds and its first picture after about 0.55 seconds, measured over 10 starts. It has not been tried on a PC without developer tools. The Mac export, the `.app` and the GitHub Actions workflow are written but have not run, because they need a push first.

```text
Do step 2 of the SHVLCHCK game engine: prove that a program made with it can be exported as a single file.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Exporting a game" and "Rules for every step". Step 1 made a sample named Window that opens a window through SDL3.

First check that Visual Studio's "Desktop development with C++" workload is installed. If it is not, stop and ask csb to add it in the Visual Studio Installer.

Build:
- An "export" command in Shvlchck.Cli that compiles a program with Native AOT for win-x64 and, on a Mac, for osx-arm64.
- SDL3 built from source as a static library and linked in with the DirectPInvoke and NativeLibrary build items. Use the same SDL version as step 1.
- On macOS, a .app bundle with an ad-hoc signature.
- A GitHub Actions workflow that builds, tests and exports on Windows and on an Apple Silicon Mac after a push to development or main, and keeps the exported programs as downloads. It must need no secrets.
- SDL's license notice in docs/NOTICES.md.
- The results in the "Still unproven" table of .github/agents/SHVLCHCK-Export.agent.md.

You may download the SDL source from the official libsdl-org/SDL releases on GitHub, and the .NET packages Native AOT needs from NuGet.

If static linking still fails after you have tried to fix the real cause, use the fallback in the design, which is the .exe plus SDL3.dll. Record what failed and why in the design document.

Done when the exported Window.exe runs on Windows from an empty folder with nothing beside it, or with only SDL3.dll if you used the fallback. Report its size and start time. The Mac build can only run after csb pushes, so tell csb where to find its result and what to check on a real Mac.
```

### Step 3: Draw sprites and a model together

**Model:** `claude-opus-5-6` · **Effort:** xhigh · **Why:** adding 3D to a 2D renderer later would mean rewriting it, so this step gets the most thought.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/MixedScene/src` shows a turning crate with sprites behind it, in front of it and passing through it, and the space bar switches the view. Tests draw both views without a window and compare them with saved pictures. The exported `MixedScene.exe` is 4.3 MB and draws exactly the same pictures. Windows' own checks for Direct3D mistakes were not used, because its optional Graphics Tools are not installed on csb's PC. Nothing was tried on a Mac or on another graphics card.

```text
Do step 3 of the SHVLCHCK game engine: draw sprites and a 3D model in the same scene.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Drawing 2D and 3D together" and "Rules for every step". Steps 1 and 2 made the window, the game loop and the export command.

Look at the drawing code of FNA, Monogame-Extended, Apos.Shapes and stride for ideas. docs/dev/Reference-Catalog.md says where they are.

Build in Shvlchck.Graphics:
- Loading PNG images into textures, with a decoder of our own in C#.
- Sprites with position, size, rotation, tint, a region of a sheet, a draw layer and pixels per unit, drawn in large batches.
- Simple textured meshes made in code. Loading model files comes later.
- One camera type with a flat and a perspective view, and conversion between screen and world positions.
- One depth buffer shared by sprites and meshes, with see-through things sorted from back to front.
- Shaders written in HLSL and converted ahead of time with SDL_shadercross for Direct3D 12 and Metal. Keep the converted files in the repository, and write down the exact converter version and how to run it.
- Drawing without a window into an image that can be saved as a PNG.
- A sample named MixedScene: sprites in front of, behind and passing through a turning cube, with a key that switches between the flat and perspective views.

You may download SDL_shadercross and the tools it needs from the official libsdl-org repositories, Microsoft's DirectXShaderCompiler releases and KhronosGroup's SPIRV-Cross. Make any test art yourself.

Done when MixedScene runs on Windows, a test draws it without a window and compares the picture with a saved one within a small tolerance, and you have looked at the screenshots yourself and confirmed the overlaps are right. Report how many sprites it draws at 60 frames a second, whether drawing creates garbage each frame, and whether the exported version still works.
```

### Step 4: Load and check game data

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** every game depends on the file formats, but the design already settles most of it.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- check games/MixedScene` checks a sample's data. All three samples start from a `game.json`, and the pictures of MixedScene did not change. The exported `MixedScene.exe` is 7.3 MB, up from 4.3 MB. It read its data from the pack inside it, alone in another folder, and drew exactly the same pictures. A test program was stopped 25 times while it was saving, and its save was complete every time. A power failure was not tried, and nothing was tried on a Mac.

```text
Do step 4 of the SHVLCHCK game engine: load game data from outside the engine, and check it.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Data outside the engine" and "Rules for every step". Steps 1 to 3 made the window, the game loop, the export command and drawing.

D:\Repositories\SHVLCHCK_DEV\Other\Dungine is an older engine of csb's that shows how they like to keep data outside the engine. Use it for ideas only and do not reuse its code.

Build in Shvlchck.Core, with nothing that needs a window:
- Reading JSON strictly with .NET's source-generated reader. Every error gives the file, the line, what was expected and how to fix it.
- The game.json format, with a formatVersion.
- JSON schemas generated from the C# types, saved in the repository, and a test that fails when they are out of date.
- One way to read data that works the same for a loose folder and for a pack file. File names must match exactly, including upper and lower case, on every system.
- A pack file format of our own with an index, read in place and never unpacked. A damaged pack must give a clear error.
- Reading and writing player settings and saves in the player's own folder, written so that a crash cannot leave a half-written file.
- "check" and "pack" commands in Shvlchck.Cli. "check" lists every problem at once.

Change the samples to start from a game.json file, and move the art of MixedScene from the program into its data folder. The tests in tests/Shvlchck.Samples.Tests compare MixedScene with saved pictures, which must stay the same.

The export command stops when a program needs a second file, so build each sample's pack into the program.

Done when the tests cover good data, each kind of mistake, wrong upper and lower case, and damaged packs, and an exported sample still reads its data. In your report, show csb three real error messages from deliberately broken files, and the command to try it themselves.
```

### Step 5: Make Breakout playable

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** the game is small and well known, and the hard parts are already in place.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/Breakout/src` starts the game with its three levels. Tests cover the bounces, scoring, winning and losing. They play 300 games with random bricks, angles and speeds in which the ball never enters a brick and always comes back, show that every level can be won, and replay a recorded game of 17,090 steps through all three levels with exactly the same result. Another recording was made with the mouse in a real window and played back there. The exported `Breakout.exe` is 7.8 MB and played the same recording alone in another folder. Real key presses in a window, a real gamepad, and how the game feels need a person, so csb has to try those. Automatic tests cover keys and gamepads with pretend ones. Nothing was tried on a Mac.

```text
Do step 5 of the SHVLCHCK game engine: make a playable Breakout-style game with it.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, including "Rules for every step". Steps 1 to 4 made the window, the game loop, the export command, drawing and data loading.

This is the first real game, and its purpose is to prove the engine. Put it in games/Breakout. Give the games folder the same Directory.Build.props and Directory.Build.targets as the samples folder, so that games can be exported. Code that only Breakout needs stays in the game, even if it looks reusable. Step 11 decides what moves into the engine.

Build in the engine:
- Input from keyboard, mouse and gamepad, through named actions such as "move-left" that data files connect to keys and buttons. This replaces Game.KeyPressed and the Key type, which step 3 added as a stand-in. Change the MixedScene sample to use an action.
- Recording input to a file and playing it back.

Build in the game:
- A paddle, a ball, walls, and bricks that take one or more hits. Where the ball hits the paddle changes its angle. The ball must never pass through a brick or get stuck in an endless loop.
- Lives, a score, winning a level and losing the game. Show them with simple shapes for now, because text comes in step 6.
- At least three levels, each in its own JSON file, with brick types, speeds and colors in data files as well. "Add a kind of data file" in docs/dev/DEVELOPMENT.md shows how. Data files cannot hold colors yet, so teach Shvlchck.Core to read them as text such as "#2b2b2b".
- Simple original art, made by you.

Keep the rules separate from drawing, so that tests can play the game without a window.

Done when csb can play all three levels on Windows with a keyboard, mouse or gamepad, "check" passes, and tests cover the bounces, scoring, winning and losing, plus one recorded game that ends the same way every time. In your report, give the command to play, and one level file csb could edit to see a change.
```

### Step 6: Add sound, text and menus

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** three small, separate parts with clear results.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project games/Breakout/src` starts with a title screen and has settings, pause, results and five high scores that are kept. Every text, volume, place and color of the menus is in `data/menus.json` and `data/sounds/sounds.json`. The recording from step 5 still ends the same way. A second one goes through the menus, changes the volumes, pauses and loses. The exported `Breakout.exe` is 10.0 MB and played it alone in another folder. Nobody has heard the sounds yet. The numbers show that they are not too loud, start and end in silence, and that the tune repeats without a jump. Real key presses, a real gamepad and full screen in Breakout need a person. Nothing was tried on a Mac.

```text
Do step 6 of the SHVLCHCK game engine: add sound, text and menus, so that Breakout becomes a complete small game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Sound and text" and "Rules for every step". Step 5 made a playable Breakout in games/Breakout, and named actions for keyboard, mouse and gamepad.

For ideas, look at Duack for sound and FontStashSharp for text. docs/dev/Reference-Catalog.md says where they are.

Build in the engine:
- Shvlchck.Audio: loading WAV files, and a mixer of our own that plays many sounds at once with volume, left-right position and pitch, plus separate volumes for music and effects. SDL3 sends the result to the speakers. The mixer must be testable without a sound device, and a missing sound device must not stop the game.
- Drawing in screen space, on top of the world, which the engine cannot do yet.
- Text drawn from an image font described by a JSON file, on the screen or in the world, with measuring and wrapping.

Build in the game:
- Sounds for the paddle, walls, bricks, losing a ball and winning, plus a short looping tune. Make them all yourself with code.
- A title screen, pause, game over and a settings screen with volume and full screen. Keyboard, mouse and gamepad must all work in the menus.
- Score and lives as text instead of the bars and balls in games/Breakout/src/Drawing/StatusPainter.cs, and high scores that are still there after a restart. PlayerFiles in Shvlchck.Core keeps files in the player's own folder.

Keep every volume, size, position, color, timing and text of the menus in data files, and move what games/Breakout/src/data/art/look.json holds for the score and lives along with it.

Keep the menu code in the game. Do not build a user interface library yet.

Done when csb can start Breakout, change the volume, play, pause, lose, see a high score, and still see it after restarting. The recorded game in tests/Shvlchck.Breakout.Tests must still end the same way, or be recorded again if the title screen changes its input. Tests must cover the mixer, text measuring and high score saving. You cannot hear the result, so tell csb exactly which sounds to listen for.
```

### Step 7: Let AI run and check games

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** this is what sets the engine apart, and it needs good judgment about what another model will find confusing.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- run games/Breakout --input tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json --screenshots 0,450,end` plays 700 steps in about 0.3 seconds. Two runs gave the same state and the same pictures, byte for byte. `new` makes a small game about catching stars that builds, runs, and passes `check` and its own four tests. One trial game was exported, and its `.exe` gave the same state and picture as the normal build. Another got a new kind of data file by following the steps in the guide, but the Claude that did this had written the guide. Several names in the public API changed, and [the making of 26.12.0.3](makingof/R26.12.00.03.md) lists them with the reasons. Step 9 has the guide read by a model that does not know the engine. Nothing was tried on a Mac.

```text
Do step 7 of the SHVLCHCK game engine: let an AI run a game, check it and learn the engine without help.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "AI first" and "Rules for every step". Breakout, in games/Breakout, is complete. It starts with a title screen, so input has to choose "Play" first. tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json does that. Runs and recordings must not read or change the player's own settings and high scores. The engine can already record input and play it back, and GameRunner.TakeScreenshot draws a game without a window after playing part of a recording. "Input" in the design explains recordings.

AI models will write most of the games made with this engine, and none of them has seen it before.

Build:
- A "run" command in Shvlchck.Cli that plays a game without a window, faster than real time, for a chosen number of steps, with a chosen starting number and recorded or written input. It can save screenshots at chosen steps and the game's state as JSON. It exits with a clear code when something fails.
- A simple written input format, so that a model can say "hold left for 30 steps" without recording anything.
- Random numbers in Shvlchck.Core that always follow from the starting number. The engine has none yet.
- A small, clear way for a game to say what goes into its state.
- A "new" command that creates a small game that runs right away, with its data folder and one test.
- docs/man/AI-Guide.md: how to create, run, check and export a game, the main ideas, the common mistakes and complete short examples. A model should be able to read it in one go. The tests must build every example.
- A review of the public API and the error messages from the view of a model that knows only the guide. Fix confusing names now, while only Breakout depends on them.

Done when one command plays a recorded Breakout game without a window, gives the same final state every time on this PC, and saves screenshots that you have looked at. "new" must create a game that builds, runs and passes "check". In your report, list the API names you changed and why.
```

### Step 8: Export Breakout

**Model:** `claude-opus-5-6` · **Effort:** medium · **Why:** step 2 already solved the hard part, and this adds the data and the finishing touches.

**Result:** done on 2026-12-23 for Windows. `dotnet run --project tools/Shvlchck.Cli -- export games/Breakout` makes one `Breakout.exe` of 10.3 MB with its own name, icon, version and publisher. It ran alone in an empty folder that it could not write to. A newer export in the place of an older one used its new data at once and still showed the old high score. Without a usable graphics card it shows a message that says so. These runs were on a hidden desktop of csb's PC, with mouse clicks sent by a script. It has not been tried on a PC without developer tools, and the Windows warning for downloaded files has not been seen. The GitHub workflow exports Breakout for both systems, but has not run since that change. Nobody has started it on a Mac.

```text
Do step 8 of the SHVLCHCK game engine: export Breakout as a game that players can start.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, above all "Exporting a game" and "Rules for every step". Step 2 proved the export with a small sample, and its results are recorded in the design document. Step 4 made the export check the data, pack it and build the pack into the program.

Players should start "Breakout", not the engine.

Build:
- A test of the data in the exported game: it must come from the pack inside the program, and a problem that "check" finds must stop the export. Both already work for the samples.
- The game's own name, icon, version and publisher, taken from game.json. Today the export takes the version from the project instead. Make a simple original icon.
- Exported games leave out the development options and never write next to themselves. Today an exported game still understands --headless, --record and --play, which GameArguments in src/Shvlchck.Engine reads.
- The license notices an exported game must include, available to the player.
- A clear message when the game cannot start, for example when the graphics card is not supported.
- The Mac export added to the GitHub Actions workflow.
- docs/man/Exporting.md: how to export a game, and what players see when they open an unsigned game on Windows and macOS.
- The results in the "Still unproven" table of .github/agents/SHVLCHCK-Export.agent.md.

Done when Breakout.exe runs on Windows from an empty, read-only folder, with nothing beside it unless the design document says step 2 used the SDL3.dll fallback. Replacing it with a newer export must use the new data at once and keep the high scores. Tell csb what to check on a Mac after pushing, and do not call macOS supported until csb confirms it on a real one.
```

### Step 9: Have a new AI build a game

**Model:** `claude-sonnet-5-6` · **Effort:** medium · **Why:** this tests the engine, not the model. If a mid-priced model can build a game from the guide alone, "AI first" works.

```text
Do step 9 of the SHVLCHCK game engine: build a small game using only its guide, to find out whether the guide and the engine are good enough.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Read AGENTS.md, "Rules for every step" and "Step 9" in docs/dev/Engine-Design.md, and docs/man/AI-Guide.md.

This is a test of the engine and not of you, so work like someone who has only just found it. Until the game is finished, do not read the engine's source in src/, the Breakout game in games/, or the rest of the design document. Use only the guide, the documentation comments your tools show, the JSON schemas, the error messages and the commands. When you get stuck, write down what you were trying to do, what you expected and what happened. If you truly cannot continue without reading the source, note it, read as little as possible, and carry on.

Build a Pong-style game in games/Pong for one player against the computer:
- Create it with the "new" command, which puts the project, the code and the data in games/Pong/src. Keep everything needed to work on the game in there.
- Keep speeds, sizes, positions, timings, colors, texts and the winning score in data files.
- Give it sound, a score, a title screen and a winner screen.
- Test its rules, and use the "run" command to play it without a window and look at the screenshots.
- Export it for Windows, which puts it in games/Pong/release, and correct games/Pong/docs/manual.md so that it explains your game and its controls.
- Add the game to games/README.md, with links to its manual, source and download. A test fails until it is there.

Do not change the engine while you build. When the game is finished, you may read everything. Then write docs/dev/Engine-Feedback.md, listing every problem you noted, the worst first, each with a suggested fix. Fix the mistakes in the guide, and leave engine changes for step 11.

Done when csb can play Pong on Windows, its tests and "check" pass, and the feedback is written. In your report, say plainly how often you had to read the source, and the three things that slowed you down most.
```

### Step 10: Write the README and manual

**Model:** `claude-sonnet-5-6` · **Effort:** medium · **Why:** the facts exist by now, so this is careful writing rather than design.

```text
Do step 10 of the SHVLCHCK game engine: write its front page and manual.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md and docs/dev/Engine-Design.md there, including "Rules for every step". AGENTS.md names one specialist file for the root README and another for all other documentation. Use both.

The engine now has two small games, games/Breakout and games/Pong. The README still has a placeholder description and links that lead nowhere.

Write:
- README.md: what the engine is, who it is for, what works today, a screenshot, and how to build and play Breakout. Point visitors to games/README.md, which lists every game and test program with its manual, source and download. Say clearly that it is at an early stage. Remove Linux from the platform badge, because it is not supported yet, unless csb has said to keep it. List macOS as supported only if the design document says it was checked on a real Mac.
- docs/man/README.md: a manual that starts with making a first game, then explains drawing, input, sound, text, data and exporting. Link to docs/man/AI-Guide.md and docs/man/Exporting.md instead of repeating them.
- docs/ROADMAP.md: what is done and what comes next, taken from the design document.
- docs/KNOWN-ISSUES.md: the real ones, from the design document and docs/dev/Engine-Feedback.md.

Do not change any code. If the documentation and the code disagree, describe what the code does and report the difference.

Done when you have run every command you wrote on Windows, every link between files works, and no placeholder text is left in the files you changed. In your report, list any link that needs something from csb, such as a website address.
```

### Step 11: Plan the second game

**Model:** `claude-opus-5-6` · **Effort:** high · **Why:** it decides what becomes a lasting part of the engine and sets up the next round of steps.

```text
Do step 11 of the SHVLCHCK game engine: decide what the first two games taught us, and plan the next game.

The engine is in D:\Repositories\Shovelchick\SHVLCHCK. Before you start, read AGENTS.md, all of docs/dev/Engine-Design.md, docs/dev/Engine-Feedback.md and the files in docs/dev/makingof/. Then read the engine and both games, games/Breakout and games/Pong.

This is a planning step. Change documents only, not code.

Do this:
- List the code in the games that another game would reuse, such as collisions, screens or menus. For each, say whether it should move into the engine now, move later or stay, and why. Prefer moving only what both games needed.
- Sort the problems in Engine-Feedback.md into fix now, fix later and leave.
- Say which parts of the design turned out wrong, and correct them.
- Check whether SDL 3.6 has been released, and say whether we should move to it.
- Plan the second game. The proposal is a "Marble Madness" style game, because it needs 3D physics and mixes 2D and 3D. If the design document shows that csb chose another game, plan that one.
- We build most technology ourselves, so plan our own physics, no larger than this game needs. Study jitterphysics2 and Aether.Physics2D for ideas. docs/dev/Reference-Catalog.md says where they are.

Add the new steps to docs/dev/Engine-Design.md in the same form as the first eleven: what csb can see at the end, a model, an effort level, a reason and a complete prompt that makes sense to a Claude that has seen nothing else. The first new steps should move the proven code into the engine and fix the worst feedback.

Done when the document has the new steps, with the first one marked Next. In your report, summarize what moves into the engine, describe the plan for the game in a few sentences, list the decisions that are csb's to make, and include the full text of the new steps for the project's memory.
```

***

## Sources

Checked on 2026-12-23:

- [.NET 11 and C# 15 release](https://infoq.com/news/2026/11/dotnet-11-release)
- [Native AOT: requirements and limits](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [Native AOT: building native libraries in](https://learn.microsoft.com/dotnet/core/deploying/native-aot/interop)
- [Native AOT: requirements for Windows and macOS](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites)
- [GitHub's build computers](https://github.com/actions/runner-images) and [their prices](https://docs.github.com/billing/reference/actions-runner-pricing)
- [Native AOT: building for another system](https://learn.microsoft.com/dotnet/core/deploying/native-aot/cross-compile)
- [SDL releases](https://github.com/libsdl-org/SDL/releases)
- [SDL3 GPU interface: requirements, coordinates and drawing without a window](https://wiki.libsdl.org/SDL3/CategoryGPU)
- [SDL3 static library option](https://wiki.libsdl.org/SDL3/README-cmake)
- [SDL_shadercross](https://github.com/libsdl-org/SDL_shadercross)
- [FNA's advice on Native AOT](https://fna-xna.github.io/docs/appendix/Appendix-E:-NativeAOT-on-PC)
- [Choosing a Claude model](https://platform.claude.com/docs/en/about-claude/models/choosing-a-model) and [effort levels](https://platform.claude.com/docs/en/build-with-claude/effort)

***

❰ [Back to repository main page](../../README.md)
