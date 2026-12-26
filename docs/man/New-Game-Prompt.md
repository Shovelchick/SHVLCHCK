❰ [Back to the manual](README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Let an AI model make a game</h1>

</div>

This page has a prompt that you can give to any AI model. It makes a game with SHVLCHCK in a folder of its own, anywhere on your computer, and never changes the engine.

| CONTENTS |
|---|
| [What you need](#what-you-need) |
| [The prompt](#the-prompt) |
| [An example](#an-example) |
| [What you get](#what-you-get) |
| [What the AI model cannot do](#what-the-ai-model-cannot-do) |

***

## What you need

- 64-bit Windows 10 or newer, with a graphics card that supports Direct3D 12.
- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).
- **The engine.** Get it with [Git](https://git-scm.com), in a folder of your choice:

  ```sh
  git clone https://github.com/SHVLCHCK/SHVLCHCK_ENGN
  ```

  Without Git, choose **Code** and then **Download ZIP** on [the page of the engine](https://github.com/SHVLCHCK/SHVLCHCK_ENGN), and unpack it.
- **An AI model in a program that can work on your computer:** it must be able to read and write files and run commands. Give it access to two folders, the one with the engine and the one for the game. A chat in a browser cannot do this.
- Only to make a file for players: Visual Studio with **Desktop development with C++**. [Exporting a game](Exporting.md#what-you-need) has the details.

## The prompt

Copy this and fill in the five lines at the top, from **THE GAME** to **Folder for the game**. Leave the rest as it is, because the AI model takes the name and the folder from there. The folder for the game must be new or empty, and outside the engine's folder.

```text
Make a game with the SHVLCHCK game engine.

THE GAME: <what the player does, how you win or lose, 2D or 3D, how it should look and feel, and the controls>

Name: <GameName> (starts with a capital letter, only letters and digits, does not end in "Game")
Made by: <the name that players see as the maker>
Folder of the engine: <the folder that has the file Shvlchck.slnx>
Folder for the game: <a new folder outside the engine's folder>

SETUP:
1. In the engine's folder, run this once. It makes a small game that already works:
   dotnet run --project tools/Shvlchck.Cli -- new <GameName> "<folder for the game>"
2. From then on, run all commands in the game's folder.
3. Read the game's AGENTS.md, and all of docs/man/AI-Guide.md in the engine's folder, before writing code. Do not guess names from other engines.
4. If a build says that SDL3 is missing, run this once: dotnet run --project engine -- setup

RULES:
- The engine is read-only. If it lacks something or has a bug, do not work around it by changing the engine. Say what is missing, and suggest a simpler way for the game.
- Do not add packages or other libraries, and do not copy code or art from other projects.
- Keep speeds, sizes, colors and texts in the game's data files.
- Do not commit or push.

HOW TO WORK:
- Start with the smallest version that can be played, then add one thing at a time.
- After each change, use the "run" command with written input, and look at the screenshots and the state it prints.
- Write tests for the rules, and use the "check" command after changing data.

WHEN YOU ARE DONE:
- Run the game's tests and "check".
- Then say how to play it, which values change how it feels, what you could not check, and what you missed in the engine.
```

To get a file for other people too, add this line at the end: `Then export the game, and say where the file is.`

## An example

The five lines could look like this:

```text
THE GAME: You steer a basket along the bottom of the screen and catch falling stars. Each star is a point. Three missed stars end the game. 2D, a calm night sky, slow at first and then faster. Left and right arrow keys, or A and D.

Name: StarCatch
Made by: Robin's Games
Folder of the engine: C:\Games\SHVLCHCK_ENGN
Folder for the game: C:\Games\Star Catch
```

## What you get

Everything about your game is in its own folder:

| Path | What it is |
|---|---|
| `src/` | The game: its code, and its data in `src/data/` |
| `tests/` | The tests of its rules |
| `docs/manual.md` | How to play it |
| `AGENTS.md` | What an AI model must know to work on it. Many find it by themselves, so you can also ask for changes later without this page |
| `engine-folder.txt` | Where the engine is. This is the only line to change when you move the engine |
| `engine/` and the other files | They connect the game to the engine. Leave them as they are |
| `release/` | The zip for players, after an export |
| `artifacts/` | What builds and test runs make. You can delete it at any time |

Open a terminal in the game's folder to use it yourself:

```sh
dotnet run --project src
dotnet test
dotnet run --project engine -- check .
dotnet run --project engine -- run . --steps 120 --screenshots end
dotnet run --project engine -- export .
```

The first one plays the game. [The command line tool](Command-Line.md) explains the others. Building the game needs the engine's folder, but the zip for players does not.

## What the AI model cannot do

- **Without the internet**, it cannot get the engine, and the first build of a game cannot download SDL3 and the packages that .NET needs for tests and exports. Once a game was built, tested and exported on your computer, all of this also works offline.
- **Without access to the engine's folder**, it can neither read the guide nor build anything. It should stop and ask you for access. If it starts to write code from memory instead, stop it, because the names will be wrong.
- **It cannot see the game move, hear it or feel how it plays.** It looks at single pictures and at numbers. Play the game yourself, and say what to change.
- **It cannot add what the engine does not have.** [The guide](AI-Guide.md#what-the-engine-does-not-have) lists that, such as 3D models from other programs, or games over the internet.

***

❰ [Back to the manual](README.md)
