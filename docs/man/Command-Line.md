❰ [Back to the manual](README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Command line tool</h1>

</div>

SHVLCHCK comes with one tool that you type commands into. It sets up the repository, makes new games, checks and tries them, and packages them for players. This page lists every command with an example.

| CONTENTS |
|---|
| [How to use it](#how-to-use-it) |
| [All commands](#all-commands) |
| [setup](#setup) |
| [new](#new) |
| [check](#check) |
| [run](#run) |
| [pack](#pack) |
| [export](#export) |
| [sounds](#sounds) |
| [song](#song) |
| [shaders](#shaders) |
| [help](#help) |
| [Options of a game](#options-of-a-game) |

***

## How to use it

Open a terminal in the engine's folder, the one with `Shvlchck.slnx`. Every command starts the same way, and what you want comes after `--`:

```sh
dotnet run --project tools/Shvlchck.Cli -- <command>
```

The first time, this builds the tool, which takes a moment.

The examples on this page are for games in the engine's folder. **For a game in a folder of its own**, open the terminal in the game's folder and start the commands like this. The `<program>` is then a dot:

```sh
dotnet run --project engine -- check .
```

Everything that a command makes is then saved in the game's folder, also where this page says `artifacts/`. Nothing in the engine's folder is ever changed.

Where a command asks for a `<program>`, give the folder of a game, such as `games/Breakout`. Its `src` folder or its `.csproj` file work too.

When a command cannot do its job, it says why. It returns 0 when all went well, 1 when something failed and 2 when the command was typed wrongly. [run](#run) has two more.

## All commands

| Command | What it does |
|---|---|
| [`setup`](#setup) | Downloads SDL3, which the engine needs |
| [`new <Name> <folder>`](#new) | Makes a new game that works right away |
| [`check <program>`](#check) | Lists every mistake in a game's data |
| [`run <program> <options>`](#run) | Plays a game without a window |
| [`pack <program>`](#pack) | Puts a game's data into one file |
| [`export <program>`](#export) | Makes the zip that you give to players |
| [`sounds <program>`](#sounds) | Makes simple sounds from descriptions |
| [`song <file> <wav>`](#song) | Turns a song into a WAV file |
| [`shaders`](#shaders) | Converts the engine's shaders |
| [`help`](#help) | Lists the commands |

## setup

Downloads SDL3, which opens the window and reads input, and checks that the download is the expected one. Run it once after you get the repository, and again when the engine moves to a new version of SDL3. When SDL3 is already there, it says so and downloads nothing. A game in a folder of its own uses the SDL3 of the engine. When the engine has none, the command puts it in the `artifacts` folder of the game.

```sh
dotnet run --project tools/Shvlchck.Cli -- setup
```

## new

Makes a small game and a test project for it. The game has a title screen, a ball that the player steers until the time is up, a pause menu and a result screen. Change it into your own game. [Your first game](README.md#your-first-game) walks through this.

With a folder after the name, the game gets that folder for itself, anywhere on the computer. This is the way for most games. The folder must be new or empty, and outside the engine's folder:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch "C:/Games/Star Catch"
```

The game uses the engine and never changes it. Its file `engine-folder.txt` has the path of the engine, which is the only thing to correct when the engine moves. A path that does not start with a drive or `/`, such as `../SHVLCHCK`, starts at the game's folder. `AGENTS.md` tells AI models how to work there, and [a prompt](New-Game-Prompt.md) lets one make the whole game.

Without a folder, the game becomes a part of the engine's repository, in `games/<Name>` with its tests in `tests/`, and is added to the solution:

```sh
dotnet run --project tools/Shvlchck.Cli -- new StarCatch
```

The name starts with a capital letter, has only the letters A to Z and digits, and does not end in `Game`. A name that C# or the engine already uses, such as `Camera`, is refused.

## check

Reads all of a game's data without starting the game, and lists every problem at once, such as a misspelled name or a missing value. [Troubleshooting](../TROUBLESHOOTING.md) explains each error code.

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Breakout
```

## run

Builds a game and plays it without a window, much faster than real time. It prints what the game reports about itself, such as the score, and can save pictures. A *step* is one update of the game, and 60 steps are usually one second.

This plays two seconds and saves a picture at the end:

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Breakout --steps 120 --screenshots end
```

This plays a recording that is part of the repository, and saves three pictures:

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Breakout --input tests/Shvlchck.Breakout.Tests/Recordings/menus-and-losing.json --screenshots 0,450,end
```

Give `--steps`, `--input` or both.

| Option | Meaning |
|---|---|
| `--steps <number>` | How many steps to play. Without it, as many as the input has |
| `--input <file>` | What the player does: a script (`.txt`) or a recording (`.json`) |
| `--seed <number>` | What the random numbers follow from. It is 0 if you leave it out |
| `--screenshots <steps>` | After which steps to save a picture, such as `0,60,end` |
| `--size <size>` | The size of the pictures, such as `640x360` |
| `--output <folder>` | Where to save. Files there with the same names are replaced |

Without `--output`, the results are in `artifacts/runs/<Name>/`, which is emptied first. A script is a text file that says which actions to press and for how long. [The guide](AI-Guide.md#play-without-a-window) shows how to write one.

Besides 0 and 2, `run` returns 1 for a problem that is not in the game's code, such as a data file, 3 when the game's code failed or never finished, and 4 when the game does not build.

## pack

Checks a game's data and puts it into one file in `artifacts/pack/`. `export` does this by itself, so you only need `pack` to look at the file.

```sh
dotnet run --project tools/Shvlchck.Cli -- pack games/Breakout
```

## export

Makes a game that players can start without installing anything, as a zip in the game's `release` folder. Windows games are exported on Windows, and Mac games on a Mac. [Exporting a game](Exporting.md) says what you need to install, and how to set the name and icon.

```sh
dotnet run --project tools/Shvlchck.Cli -- export games/Breakout
```

This replaces the game's earlier zip for the same system.

## sounds

Makes WAV files from the sound descriptions in a game's `src/sounds` folder, and saves them in `src/data/sounds`. Only files that change are written. Run it again after you change a description. [Make sounds](AI-Guide.md#make-sounds) shows what a description looks like.

```sh
dotnet run --project tools/Shvlchck.Cli -- sounds games/MarbleRun
```

## song

Turns a project file of the [Soundtrack Editor](https://github.com/Shovelchick/SHVLCHCK_SNDTRKEDTR) into a WAV file, so that you can listen to it without a game. The file has the intro, and then the loop twice.

```sh
dotnet run --project tools/Shvlchck.Cli -- song games/Jukebox/src/data/songs/test1.song
```

This saves `artifacts/songs/test1.wav`. To choose the file, give its path after the song. It must end in `.wav`:

```sh
dotnet run --project tools/Shvlchck.Cli -- song games/Jukebox/src/data/songs/test1.song artifacts/songs/castle.wav
```

## shaders

Only people who change the engine itself need this. It is refused in the folder of a game. Shaders are small programs for the graphics card, and this converts them after one was changed. It works on Windows only. [Change a shader](../dev/DEVELOPMENT.md#change-a-shader) says more.

```sh
dotnet run --project tools/Shvlchck.Cli -- shaders
```

## help

Lists the commands and the options of `run`. `--help` and `-h` do the same.

```sh
dotnet run --project tools/Shvlchck.Cli -- help
```

## Options of a game

A game has two options of its own. They are not commands of the tool: you give them to the game, and it opens a window. `--record` saves what you do while you play, and `--play` shows it again. Exported games ignore both.

```sh
dotnet run --project games/Breakout/src -- --record artifacts/my-game.json
```

```sh
dotnet run --project games/Breakout/src -- --play artifacts/my-game.json
```

***

❰ [Back to the manual](README.md)
