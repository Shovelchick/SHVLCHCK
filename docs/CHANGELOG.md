❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Changelog</h1>

</div>

## Unreleased

> Please see the [release notes](rn/rn26.12.md) for more details.

This covers versions 26.12.0.1 to 26.12.0.6.

| Version | What it brought |
|---|---|
| 26.12.0.6 | The documents brought up to date, with release notes, games that pause when you switch windows, and new downloads |
| 26.12.0.5 | Menus and physics in the engine, smooth edges, and Marble Run finished with sounds, scenery and a download |
| 26.12.0.4 | Shared game code in the engine, sound checks, light and shadows, and the three courses of Marble Run |
| 26.12.0.3 | The first engine code, export, testing without a window, the AI guide, Breakout and Paddle Duel |
| 26.12.0.2 | The design of the engine, its new name SHVLCHCK and the rules for code |
| 26.12.0.1 | The ground rules of the project, before any engine code |

### Added

- Game loop with fixed simulation steps, smooth drawing between them and seeded random numbers.
- 2D and 3D drawing in one scene, with flat and perspective cameras, a camera that follows something, one light with shadows, and smooth edges that a game can turn on.
- Text, sound effects, sounds that go on and change while they play, and music.
- Keyboard, mouse and gamepad input, with recording and playback. A game is told when its window loses focus, and the games with a pause open it.
- Game data in JSON files with schemas and clear error messages, and settings and saves kept for each player.
- Optional libraries for menus and for the physics of balls.
- Running and testing games without a window, with scripted input, screenshots, state reports and sound checks.
- Commands to set up, make, check, run, pack and export games, and to make simple sounds from descriptions.
- Export of a game as one program for Windows. The Mac export is written but has never been tried on a real Mac.
- The games Breakout, Paddle Duel and Marble Run, the Starter game and three test programs.
- A manual, and a guide for AI models with tested examples.

***

❰ [Back to repository main page](../README.md)
