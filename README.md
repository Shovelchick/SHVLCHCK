
<div align="center">

  <img src=".github/logo/SHVLCHCK-ENGN-Red-RedShirt.jpeg" alt="SHVLCHCK-ENGN">

  <br>
  <br>

  ![Release 26.12.0.5](https://img.shields.io/badge/Release-26.12.0.5-teal)&nbsp;
  ![Apache 2.0 license](https://img.shields.io/badge/License-Apache-blue)&nbsp;
  ![Platform: Windows](https://img.shields.io/badge/Platform-Windows-lightgrey)&nbsp;

  <h1>SHVLCHCK</h1>

  <h3>An AI-First Game Engine</h3>

</div>

---

<h6 align="center">

  [MANUAL](docs/man/README.md)&nbsp;&bull;&nbsp;[GAMES](games/README.md)&nbsp;&bull;&nbsp;[ROADMAP](docs/ROADMAP.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)

</h6>

| CONTENTS |
|---|
| [About SHVLCHCK](#about-shvlchck) |
| [What works today](#what-works-today) |
| [Play Breakout](#play-breakout) |
| [Make your own game](#make-your-own-game) |
| [License](#license) |

***

## About SHVLCHCK

SHVLCHCK is an open source game engine written in C#. It is a set of libraries for 2D and 3D games on desktop computers, and it has no editor. A game is a normal C# program with a folder of JSON files, pictures and sounds next to it.

It is made for AI models, which are expected to write most of the games, and for programmers who like to work in code. An AI model can run a game without a window, read its state as JSON and look at screenshots. Error messages say what is wrong and how to fix it, and [a short guide](docs/man/AI-Guide.md) teaches a model the engine.

**SHVLCHCK is at an early stage.** It has two small games, and its names and file formats can still change.

<div align="center">

  <img src=".github/readme/Breakout.png" alt="Breakout: rows of green, yellow and red bricks with a gap broken in them, a ball and a paddle below, and the score, level and number of balls above" width="640">

</div>

## What works today

| Area | What you get |
|---|---|
| Drawing | 2D sprites and simple 3D shapes in one scene, with light and shadows, and text from image fonts |
| Input | Keyboard, mouse and gamepad through named actions, with recording and playback |
| Sound | WAV effects and one looping piece of music |
| Data | Settings, levels and art in files outside the code, checked before you play |
| Testing | Runs without a window, repeatable results, screenshots, a list of the sounds that started and a test helper |
| Export | One program with the game's own name, which players start without installing anything |

It is not there yet: model files, physics, built-in menus and more. [Known issues](docs/KNOWN-ISSUES.md) lists what is missing, and the [roadmap](docs/ROADMAP.md) says what comes next.

**Platforms:** 64-bit Windows 10 or newer, with a graphics card that supports Direct3D 12. There is code for Macs with Apple Silicon, but nobody has tried it on a real Mac, so macOS is not supported yet.

## Play Breakout

Breakout is the first complete game: three levels, menus, sounds and high scores.

**Just play it:** download [Breakout.zip](games/Breakout/release/Breakout.zip), unpack it and start `Breakout.exe`. Nothing needs to be installed. Windows may warn you, because the game is not signed. [What players see on Windows](docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

**Build it from the source:** you need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) and an internet connection the first time. Clone or download this repository, and run these commands in its folder.

Download SDL3, which opens the window and reads input. This is needed once:

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

Then start the game:

```sh
dotnet run --project games/Breakout/src
```

Move the paddle with the arrow keys, A and D, the mouse or a gamepad. Space starts the ball. [The manual of Breakout](games/Breakout/docs/manual.md) has all the controls.

[The list of games](games/README.md) has every game and test program, each with its manual, source and download.

## Make your own game

Make a game that runs right away, then change it:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
```

[The manual](docs/man/README.md) takes you through your first game. To work on the engine itself, see [Development](docs/dev/DEVELOPMENT.md). Found a problem? [Support](docs/SUPPORT.md) says where to report it.

## License

Copyright &copy; 2026 [Shovelchick Software](https://github.com/Shovelchick)  
Distributed under the [Apache 2.0 License](LICENSE). [Notices](docs/NOTICES.md) lists the software that the engine uses.
