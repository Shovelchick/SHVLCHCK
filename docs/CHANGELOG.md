❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Changelog</h1>

</div>

## Unreleased

> Please see the [release notes](rn/rn26.12.md) for more details.

This covers versions 26.12.0.1 to 26.12.3.1.

| Version | What it brought |
|---|---|
| 26.12.3.1 | The engine's new address, the new name Fixin' for Breakout, cartridge pictures in the manuals, and recordings that no longer erase an older one when a game cannot start |
| 26.12.3.0 | A smaller game to start new ones from, games in a folder of their own with a prompt for AI models, and the unfinished start of Deep Sett: walking seen from above, its animated hero, fighting, and a village, a forest and a burrow |
| 26.12.1.0 | Spadework finished with its three levels, menus, sounds, music that follows the game and a download, tile maps, animations and a level camera in the engine, games that no longer go on after they are closed, and new downloads |
| 26.12.0.8 | Songs that change with the game, files dragged onto the window, a jukebox for any song with a download, the first eight steps of Spadework with crisp pixel art and the command line tool page |
| 26.12.0.7 | Music with an intro, songs of the Soundtrack Editor that sound as in the editor, and a first jukebox |
| 26.12.0.6 | The documents brought up to date, with release notes, games that pause when you switch windows, and new downloads |
| 26.12.0.5 | Menus and physics in the engine, smooth edges, and Marble Run finished with sounds, scenery and a download |
| 26.12.0.4 | Shared game code in the engine, sound checks, light and shadows, and the three courses of Marble Run |
| 26.12.0.3 | The first engine code, export, testing without a window, the AI guide, Breakout and Paddle Duel |
| 26.12.0.2 | The design of the engine, its new name SHVLCHCK and the rules for code |
| 26.12.0.1 | The ground rules of the project, before any engine code |

### Added

- Game loop with fixed simulation steps, smooth drawing between them and seeded random numbers.
- 2D and 3D drawing in one scene, with flat and perspective cameras, a camera that follows something, one light with shadows, smooth edges that a game can turn on, and pixel art that stays crisp in a window of any size.
- Text, sound effects, sounds that go on and change while they play, and music, which can have an intro that plays once before the rest repeats.
- Keyboard, mouse and gamepad input, with recording and playback. A game can read a file that the player drags onto its window. A game is told when its window loses focus, and the games with a pause open it.
- Game data in JSON files with schemas and clear error messages, and settings and saves kept for each player.
- Parts for 2D levels, seen from the side or from above: a camera that waits, looks ahead and stays inside the level, and backgrounds that repeat and scroll more slowly.
- Optional libraries for tile maps that boxes move through, for animations from a picture with many frames, for menus, for the physics of balls and for songs of the Soundtrack Editor, which can change state and play stingers as the game goes on.
- Running and testing games without a window, with scripted input, screenshots, state reports and sound checks.
- Commands to set up, make, check, run, pack and export games, to make simple sounds from descriptions, and to write a song to a WAV file.
- Games that are made in any folder of the computer and never change the engine, and a prompt that lets an AI model make one.
- Export of a game as one program for Windows, which the game can tell from a run during development. The Mac export is written but has never been tried on a real Mac.
- The games Fixin' (formerly Breakout), Paddle Duel, Marble Run, Jukebox and Spadework, the Starter game and three test programs.
- Spadework is a 2D platformer. Its hero digs, jumps and rides platforms through three levels with creatures, spikes, seeds, checkpoints and hidden golden eggs. It has menus, sounds, small effects, kept progress and a song that changes when a creature is near or she is nearly beaten.
- Deep Sett is the unfinished start of a role-playing game seen from above. Its animated hero walks through a village, a forest and a burrow and fights rats, boars and toads with her shovel. The areas are not connected yet, and there is no story, talking or saving. It has no download.
- A manual, a page with every command of the command line tool, and a guide for AI models with tested examples.

***

❰ [Back to repository main page](../README.md)
