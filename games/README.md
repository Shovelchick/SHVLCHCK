❰ [Back to repository main page](../README.md)

# Games

Everything we have made with the SHVLCHCK engine so far, from the first test program to a complete game. Each one has its source and a simple manual. The finished ones also have a download, so you can play them and then see how they work.

The downloads are for 64-bit Windows 10 or newer. Unpack the zip and start the program inside. Windows may warn you, because the programs are not signed. [What players see on Windows](../docs/man/Exporting.md#what-players-see-on-windows) explains the warning. There are no downloads for Macs yet.

## Games

| Game | What it is | | | |
|---|---|---|---|---|
| **Fixin'** | Formerly Breakout. A complete game with three levels, menus, sounds and high scores | [Manual](Breakout/docs/manual.md) | [Source](Breakout/src) | [Download](Breakout/release/Breakout.zip) |
| **Paddle Duel** | Table tennis against the computer, with sounds, a title screen and a winner screen | [Manual](Pong/docs/manual.md) | [Source](Pong/src) | [Download](Pong/release/Pong.zip) |
| **Marble Run** | Roll a marble to the finish of three 3D courses before the time runs out. It has menus, best times, sounds and scenery | [Manual](MarbleRun/docs/manual.md) | [Source](MarbleRun/src) | [Download](MarbleRun/release/MarbleRun.zip) |
| **Jukebox** | Plays songs of the Soundtrack Editor, also your own when you drag them onto the window. Buttons change the song while it plays, and a bar shows each of its seven layers | [Manual](Jukebox/docs/manual.md) | [Source](Jukebox/src) | [Download](Jukebox/release/Jukebox.zip) |
| **Spadework** | A 2D platformer in pixel art. Its hero digs, jumps and rides platforms through three levels with creatures, seeds and hidden golden eggs, with menus, sounds, kept progress and music that follows what happens | [Manual](Spadework/docs/manual.md) | [Source](Spadework/src) | [Download](Spadework/release/Spadework.zip) |
| **Deep Sett** | Unfinished: the start of a role-playing game seen from above. So far its hero fights three kinds of enemy in a village, a forest and a burrow that are not connected yet | [Manual](DeepSett/docs/manual.md) | [Source](DeepSett/src) | |
| **Starter** | The game that the `new` command copies: a title screen, a ball to steer until the time is up, a pause menu and a result screen | [Manual](Starter/docs/manual.md) | [Source](Starter/src) | [Download](Starter/release/Starter.zip) |

## Test programs

These are not games. Each one was made to try one part of the engine.

| Program | What it shows | | | |
|---|---|---|---|---|
| **Window** | A window whose background slowly changes color. It was the first thing the engine could do | [Manual](Window/docs/manual.md) | [Source](Window/src) | [Download](Window/release/Window.zip) |
| **MixedScene** | Flat pictures and a turning 3D crate in the same world | [Manual](MixedScene/docs/manual.md) | [Source](MixedScene/src) | [Download](MixedScene/release/MixedScene.zip) |
| **ManySprites** | 20,000 moving dots, to measure how fast the engine draws | [Manual](ManySprites/docs/manual.md) | [Source](ManySprites/src) | [Download](ManySprites/release/ManySprites.zip) |

## How the folders work

| Folder | What is in it |
|---|---|
| `<Name>/src/` | Everything needed to work on the program: the project, the code and the data |
| `<Name>/docs/` | `manual.md`, which explains the program and its controls |
| `<Name>/release/` | The finished program, as `<Name>.zip` for Windows and `<Name>-macOS.zip` for a Mac |

To make a game of your own, see [the guide for AI models](../docs/man/AI-Guide.md). It is the shortest introduction for people too. Add every new game to this page.

***

❰ [Back to repository main page](../README.md)
