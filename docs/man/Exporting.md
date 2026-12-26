❰ [Back to repository main page](../../README.md)

<div align="center">

  <img src="../../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Exporting a game</h1>

</div>

Exporting turns a game into one file that players start by its own name. They need neither .NET nor anything else, and the engine's name does not appear unless the game shows it.

**Windows is tested. The Mac export is written, but nobody has started an exported game on a real Mac yet.**

| CONTENTS |
|---|
| [What you need](#what-you-need) |
| [Export](#export) |
| [Name, version and icon](#name-version-and-icon) |
| [Licenses](#licenses) |
| [What differs from the development build](#what-differs-from-the-development-build) |
| [Before you give it to players](#before-you-give-it-to-players) |
| [What players see on Windows](#what-players-see-on-windows) |
| [What players see on a Mac](#what-players-see-on-a-mac) |

***

## What you need

A Windows game is exported on Windows, and a Mac game on a Mac with Apple Silicon. Besides the .NET 11 SDK you need:

- **On Windows:** Visual Studio with **Desktop development with C++**.
- **On a Mac:** Apple's command line tools (`xcode-select --install`) and [CMake](https://cmake.org/download).

## Export

In the folder of a game that has [a folder of its own](README.md#where-a-game-can-be), run this:

```sh
dotnet run --project engine -- export .
```

For a game in the engine's `games/` folder, run this in the engine's folder:

```sh
dotnet run --project tools/Shvlchck.Cli -- export games/Breakout
```

The command first checks the game's data, and any problem stops it. It then packs the data, compiles the game and puts the data inside. The first export also downloads and builds SDL3, which can take a few minutes.

| System | Result |
|---|---|
| Windows | `games/Breakout/release/Breakout.zip`, with `Breakout.exe` inside |
| macOS | `games/Breakout/release/Breakout-macOS.zip`, with `Breakout.app` inside |

A game with a folder of its own has its zip in `release/` there. Its export never writes into the engine's folder: it uses the SDL3 that the engine has already built, or builds one in the game's `artifacts/`.

A release folder that has no Mac zip yet has a `Where-is-the-MacOS-version.md` instead, which asks visitors to check back later. Delete it when you add the Mac zip.

A new export replaces the zip for its system. Give players only this file. The zips in `games/` are part of the repository, so that visitors find each game next to its source, and Git keeps every version that is ever committed. Commit a new one only when it is worth its size. `artifacts/publish/` has files for finding the cause of a crash, which players do not need.

## Name, version and icon

They come from the game's `data/game.json`:

| Value | Where players see it |
|---|---|
| `title` | The file's name, the window's title and the file's properties. Characters that a file name cannot have are left out |
| `publisher` | The file's properties, and the folder with the player's saves |
| `version` | The file's properties |
| `icon` | The program's icon. It names a PNG of 1024 by 1024 pixels in the data folder, such as `"art/icon.png"`. It can be left out, and then the system shows a plain icon |

Do not change `publisher` or `id` after players have the game. Their saves are in a folder with these names, so the game would no longer find them.

## Licenses

An exported game contains the engine, SDL3 and parts of .NET. Their licenses ask you to pass their notices on, so the export command puts all of them in the game.

The game must offer a way to read them. Call `ShowLicenses()` on the window that `Load` gets as `devices.Window`. It opens the texts in the player's text program. Breakout has a **Licenses** line in its settings, and a game made with the `new` command has one on its title screen. The command cannot notice when a game leaves this out.

If your game uses pictures, sounds or fonts by other people, take care of their licenses yourself.

## What differs from the development build

- It reads its data from inside the program. A `data` folder next to it is ignored, and nothing is ever unpacked.
- It ignores all options, such as `--headless`, `--record` and `--play`.
- It never writes next to itself. Settings and saves are in `%APPDATA%` on Windows and in `~/Library/Application Support` on a Mac, in folders named after the publisher and the game's `id`. The licenses are written to the temporary folder when the player asks for them.
- When it cannot start, or an error ends it, it shows a message. The message says what the player can do and has the error text for you.

A new version replaces the old file. It uses its own data at once, and the player's settings and saves stay.

## Before you give it to players

1. Raise `version` in `game.json`, and export.
2. Unpack the zip in another folder, better still on another computer, and play it.
3. Put it over an older version, and check that your settings and saves are still there.
4. Bring `docs/manual.md` in the game's folder up to date. It explains the game and its controls to players.
5. Tell players what the game needs, and which warning to expect. The next two sections have the facts.

| System | Needs |
|---|---|
| Windows | 64-bit Windows 10 or newer, and a graphics card with Direct3D 12 |
| macOS | macOS 14 or newer on Apple Silicon. Intel Macs do not work |

## What players see on Windows

The game is not signed, because a certificate costs money. This part comes from the documents of Microsoft and has not been tried with Breakout.

- **"Windows protected your PC"** can appear when the file was downloaded. The player clicks **More info**, then **Run anyway**. Windows can stop showing it once many people have downloaded the same file. Every new version is a new file and starts again. [Microsoft explains it here](https://learn.microsoft.com/windows/apps/package-and-deploy/smartscreen-reputation).
- **Smart App Control**, which is on for some Windows 11 computers, can block the game completely. It has no exception for a single program. [Microsoft's answers are here](https://support.microsoft.com/windows/smart-app-control-faq-285ea03d-fa88-4d56-882e-6698afdb7003). Do not ask players to turn off protection for your game.

## What players see on a Mac

The game has only the free kind of signature that Apple Silicon requires, which does not say who made it. This part comes from Apple's documents and has not been tried with Breakout.

1. The player opens the game. macOS refuses and says that it could not check it. The player closes the message.
2. In **System Settings** they choose **Privacy & Security**, scroll down to **Security** and click **Open Anyway**. The button is there for about an hour after the attempt.
3. They confirm with their password. From then on the game opens normally.

Holding Control while clicking the game no longer gets around this since macOS 15. [Apple explains the steps here](https://support.apple.com/guide/mac-help/mh40616/mac).

Give players the `.zip` as the export command made it. Unpacking and packing it again on another system can lose the information that the program may be run.

***

❰ [Back to repository main page](../../README.md)
