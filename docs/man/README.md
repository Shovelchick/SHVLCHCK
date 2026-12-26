❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Manual</h1>

</div>

This manual is for people who make games with SHVLCHCK. It starts with a first game and then explains each part of the engine. [The guide for AI models](AI-Guide.md) has the complete examples and the rules of thumb, and is short enough for people too. [The command line tool](Command-Line.md) lists every command with an example. To let an AI model make a whole game, give it [this prompt](New-Game-Prompt.md).

| CONTENTS |
|---|
| [What you need](#what-you-need) |
| [Your first game](#your-first-game) |
| [How a game works](#how-a-game-works) |
| [Drawing](#drawing) |
| [Input](#input) |
| [Physics](#physics) |
| [Menus](#menus) |
| [Sound](#sound) |
| [Text](#text) |
| [Data](#data) |
| [Exporting](#exporting) |

***

## What you need

- 64-bit Windows 10 or newer, with a graphics card that supports Direct3D 12. There is code for Macs, but [nobody has tried it on a real one](../KNOWN-ISSUES.md#platforms).
- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).
- This repository, cloned or downloaded. It is the engine's folder, the one with `Shvlchck.slnx`.

Download SDL3 once, in the engine's folder. It opens the window and reads input:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

## Your first game

A new game is a small one that already works: a title screen, a ball that you steer around a field until the time is up, a pause menu and a result screen. You change it into your own.

**1. Make it.** The name starts with a capital letter, has only letters and digits, and does not end in `Game`:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch "C:/Games/Star Catch"
```

The folder can be anywhere outside the engine's folder, and must be new or empty. The game uses the engine from there, and never changes it. Run all other commands in the game's folder:

```sh
cd "C:/Games/Star Catch"
```

**2. Play it.** A window opens. Choose **Play**, move the ball with the arrow keys or W, A, S and D, pause with Escape, and close the window to end:

```sh
dotnet run --project src
```

**3. Change something.** Open `src/data/rules.json` and make `playerSize` larger. Play again, and the ball is bigger. No code changed. The texts and colors of the menus are in `data/menus.json`.

**4. Check the data.** A spelling mistake or a missing value is found without starting the game:

```sh
dotnet run --project engine -- check .
```

**5. Look at it without a window.** This plays 120 steps, which is two seconds of the title screen, then prints the game's state and saves a picture:

```sh
dotnet run --project engine -- run . --steps 120 --screenshots end
```

The picture and the state are in `artifacts/runs/StarCatch/`. To press keys too, make a file named `play.txt` with these lines:

```text
press menu-select
hold move-left for 45 steps
hold move-up for 30 steps
```

Then give it to the game:

```sh
dotnet run --project engine -- run . --input play.txt --screenshots end
```

**6. Test it.** The new game brings its own tests:

```sh
dotnet test
```

**7. Tell players who made it.** `src/data/game.json` has the title and the publisher. Write your own name there before anyone else plays the game, because their settings are kept in a folder with that name.

The code to change is in `src/`. `Match.cs` has the rules, `GameFlow.cs` says which screen follows which, `StarCatchGame.cs` connects both to input, picture and sound, and `DataFiles.cs` describes the data files. [The guide](AI-Guide.md#the-files-of-a-game) explains each one.

### Where a game can be

The game above has a folder of its own. `engine-folder.txt` in it says where the engine is. That is the only thing to correct when you move the engine, or when you give the game's folder to somebody whose engine is in another place.

The games that come with the engine are in its `games/` folder instead. To make one there, leave out the folder:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
```

This makes the game in `games/StarCatch/` and its tests in `tests/Shvlchck.StarCatch.Tests/`, and adds both to the solution. Add a row for it to [games/README.md](../../games/README.md), with links to `StarCatch/docs/manual.md`, `StarCatch/src` and, after the first export, `StarCatch/release/StarCatch.zip`. A test of the engine fails until you do. Commands then run in the engine's folder and name the game, such as `dotnet run --project tools/Shvlchck.Cli -- check games/StarCatch`. The other pages of this manual show commands in this way, and [the guide](AI-Guide.md#where-the-game-is) has a table with both.

## How a game works

A game is a class that inherits `Game`. `Program.cs` only starts it:

```csharp
return GameRunner.Run(args, start => new StarterGame(start));
```

The engine calls these methods:

| Method | When | What goes in it |
|---|---|---|
| `Load` | Once, at the start | Making textures, fonts and sounds |
| `Update` | A fixed number of times per second, usually 60 | All the rules and movement |
| `Draw` | For each picture on the screen | Drawing only. It must not change the game |
| `ReportState` | When run without a window | What someone who cannot see the picture needs, such as the score |

Because `Update` runs at a fixed rate and `Draw` follows the screen, draw moving things between their last two places, using `frame.Blend`. A game must give the same result from the same input, so take random numbers from `start.Random` and never from the system. [The main ideas](AI-Guide.md#the-main-ideas) says more.

## Drawing

Pictures are PNG files. Several parts can share one picture, and a white or gray part takes any color with `Tint`. The world is measured in units, with Y pointing **up** and 0,0 in the middle. The screen is measured in pixels, from the top left, with Y pointing down.

One camera shows the world flat or in perspective. Sprites and 3D shapes can be in the same scene. A light from one direction makes 3D shapes throw shadows, and sprites can stand upright among them. A camera can follow something smoothly, such as the player. A game can turn on [smooth edges](AI-Guide.md#smooth-edges) for its 3D shapes, or [pixel art](AI-Guide.md#pixel-art), which stays crisp in a window of any size.

[Draw](AI-Guide.md#draw) has complete examples, including 3D, light and shadows.

### 2D levels

For a game with 2D levels, seen from the side or from above, the engine has four parts. Use any of them on its own:

- **Tile maps:** a level is a drawing made of text in a data file. Boxes move through it, stop at walls and walk up slopes, and the game can change a tile while it plays.
- **Animations:** a picture has all frames of a character, and a file says which ones make up each movement.
- **A camera** that waits, looks ahead and stays inside the level.
- **Backgrounds** that repeat and scroll more slowly than the level.

The game decides how things fall and jump. Tile maps and animations are in libraries of their own, `Shvlchck.TileMaps` and `Shvlchck.Animation`, so a game without them does not carry them. [2D levels](AI-Guide.md#2d-levels) builds a small game with all four, and [Spadework](../../games/Spadework/docs/manual.md) is a whole one. [Deep Sett](../../games/DeepSett/docs/manual.md), which is seen from above, has a village, a forest and a burrow with fights so far.

## Input

Code asks for actions, such as `move-left`, and never for keys. `data/input.json` connects each action to keys, mouse buttons and gamepad controls:

```json
"move-left": ["keyLeft", "keyA", "gamepadLeft", "gamepadLeftStickLeft"],
```

A few old or uncommon gamepads are [not found on Windows](../TROUBLESHOOTING.md#a-gamepad-does-not-work). The names of all controls are in [`input.schema.json`](../../schemas/input.schema.json). [Input](AI-Guide.md#input) says which question to ask in code.

A player can also drag files onto the window, which is the only way for a game to read a file from somewhere else. [The jukebox](../../games/Jukebox/docs/manual.md) plays songs that way, and [the guide](AI-Guide.md#files-that-the-player-drags-onto-the-window) has an example.

You can record a game in the window and play it back. A recording starts like a new player and does not touch your own settings or high scores:

```sh
dotnet run --project games/Breakout/src -- --record artifacts/my-game.json
```

```sh
dotnet run --project games/Breakout/src -- --play artifacts/my-game.json
```

## Physics

The engine can move balls: they roll, slide, bounce, spin and push each other. The ground can have any shape made of triangles, with slopes, walls and gaps. Platforms carry balls, bumpers push them away, and areas notice them, for example at a finish. How a surface feels is a few numbers, which belong in a data file.

Only balls move freely. There are no boxes that fall over, no people that walk and no 2D physics. The physics is in a library of its own, `Shvlchck.Physics`, so a game without it does not carry it. [Physics](AI-Guide.md#physics) shows a ball on a floor with a slope, a moving platform and an area, and [Marble Run](../../games/MarbleRun/docs/manual.md) is a whole game made with it.

## Menus

The engine has menus that work with the keyboard, the mouse and a gamepad. A menu is a heading and a list of lines. A line does something that your game decides, or it shows a setting: the volume of the music, the volume of the sounds, or full screen. The menu changes and saves settings by itself.

Texts, places, sizes and colors are in a data file, so you can change the look without code. Menus are in a library of their own, `Shvlchck.Menus`, so a game without them does not carry it. [Menus](AI-Guide.md#menus) shows a whole title screen.

## Sound

Sounds are uncompressed WAV files. Load them in `Load` and play them in `Update`. An effect can have a volume, a place from left to right and a pitch, and one piece of music can repeat. When its file has loop points, which many music programs can write, an intro plays only once. A sound can also go on until the game stops it, and change while it plays, such as an engine that gets faster. Effects and music each have a volume for the player's settings. On a computer without sound the game goes on in silence.

Bring your own sounds, or describe simple ones in JSON and let the `sounds` command make the files. [Sound](AI-Guide.md#sound) has the calls, and [Make sounds](AI-Guide.md#make-sounds) the command.

A song that was made with the [Soundtrack Editor](https://github.com/Shovelchick/SHVLCHCK_SNDTRKEDTR) can play straight from its project file, without a WAV file, also when the player drags it onto the window. It sounds as in the editor, and the game can follow its bars, beats and layers. It can also change the song while it plays, such as for a fight or low health, and play short tunes over it. [Play a song of the Soundtrack Editor](AI-Guide.md#play-a-song-of-the-soundtrack-editor) shows how, and the [jukebox](../../games/Jukebox/docs/manual.md) is an example.

## Text

A font is a PNG with white characters and a JSON file that says where each character is. A new game brings one with the characters of a US keyboard. `games/Breakout/src/data/fonts/plain.json` shows the format.

Text can be drawn in the world or on the screen, wrapped, aligned and measured. A character that the font does not have is an error, so check with `font.CanDraw` before you show text that a player typed or that was translated. [Draw](AI-Guide.md#draw) has an example.

## Data

Everything a person may want to change goes in `data/`: sizes, speeds, timings, colors and words. The code reads it through a C# record, which also says what is allowed. The engine makes a JSON schema from the record, so editors can help while you type.

- Every file starts with `$schema` and `formatVersion`.
- A misspelled name or a missing value is an error that names the file and the line. Nothing is quietly replaced with a default.
- File names have only lowercase letters, digits, hyphens and dots.
- Settings, high scores and saves go in the player's own folder, never next to the game.

[Data files](AI-Guide.md#data-files) shows how to add a new kind of file, and [Troubleshooting](../TROUBLESHOOTING.md) explains every error code.

## Exporting

Exporting makes one program with your game's name, icon and data, which players start without installing anything. On Windows you also need Visual Studio with **Desktop development with C++**:

```sh
dotnet run --project engine -- export .
```

The result is `release/StarCatch.zip` in the game's folder. [Exporting a game](Exporting.md) covers names, icons, licenses and what players see.

***

❰ [Back to repository main page](../../README.md)
