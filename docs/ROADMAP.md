❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Roadmap</h1>

</div>

SHVLCHCK is built in steps, and each one ends with something to see. There are no dates. [The engine design](dev/Engine-Design.md) has the details of every step, and [known issues](KNOWN-ISSUES.md) lists what is missing or untested today.

## Done

| Step | What it gave |
|---|---|
| 1 | A window and the game loop |
| 2 | A program exported as a single file |
| 3 | Sprites and a 3D shape in one scene |
| 4 | Game data outside the code, with clear errors |
| 5 | Fixin', then called Breakout, playable with keyboard, mouse and gamepad |
| 6 | Sound, text and menus |
| 7 | Running and testing a game without a window, and a guide for AI models |
| 8 | Fixin' exported as a game that players can start |
| 9 | A second game, Paddle Duel, built from the guide alone |
| 10 | This front page, manual, roadmap and list of known issues |
| 11 | [What the first two games taught us](dev/Engine-Design.md#what-the-first-two-games-taught-us), and a corrected plan |
| 12 | A camera that keeps a whole field visible, tests that can check sounds, and less code in each game |
| 13 | [A marble](../games/MarbleRun/docs/manual.md) that rolls over a plain test course, the first part of the marble game below |
| 14 | A moving platform, a bumper and loose marbles on the same course |
| 15 | Light, shadows and standing sprites on the course |
| 16 | Three courses with a clock, checkpoints and a finish: the first [marble game](../games/MarbleRun/docs/manual.md) that can be won and lost |
| 17 | Menus, settings and best times in the [marble game](../games/MarbleRun/docs/manual.md), with menus that any game can use |
| 18 | Sounds, a tune, scenery and small effects in the [marble game](../games/MarbleRun/docs/manual.md), and a command that makes simple sounds from descriptions |
| 18b | Smooth edges on the walls of the [marble game](../games/MarbleRun/docs/manual.md), which any game can turn on |
| 19 | [Physics](man/README.md#physics) and a following camera that any game can use, and the [marble game](../games/MarbleRun/docs/manual.md) as a download |
| 20 | [Music](man/README.md#sound) whose intro plays only once |
| 21 | A new library that makes a song of the Soundtrack Editor sound exactly as in the editor, and a command that saves it as a WAV file |
| 22 | Songs of the Soundtrack Editor [play in a game](man/README.md#sound), which can follow their beat and layers. A [jukebox](../games/Jukebox/docs/manual.md) shows it |
| 23 | Songs that change with the game: states that bring layers in and out, short tunes for events, a break and an end. The [jukebox](../games/Jukebox/docs/manual.md) has a button for each |
| 24 | The [jukebox](../games/Jukebox/docs/manual.md) as a download, which plays any project of the Soundtrack Editor that is dragged onto its window. Any game can take files that way |
| 25 | A plain box that [runs and jumps](../games/Spadework/docs/manual.md) through a test room with slopes and ledges, the first part of the platformer below |
| 26 | The hero of the platformer, whom a program draws as pixel art from text files, with 22 animations that follow the controls |
| 27 | [Pixel art](man/AI-Guide.md#pixel-art) that stays crisp in a window of any size, for any game, and a long level for the platformer with a camera that follows the hero |
| 28 | The world of the platformer: ground, slopes, ledges, loose earth, plants and two backgrounds, drawn by a program from text files |
| 29 | [Things to do](../games/Spadework/docs/manual.md#what-there-is) in the platformer: digging, moving platforms, spikes, three kinds of creatures, seeds, a golden egg, checkpoints and an exit |
| 30 | Three [levels](../games/Spadework/docs/manual.md#the-levels) for the platformer, with a golden egg hidden in each |
| 31 | [Menus, sounds](../games/Spadework/docs/manual.md#the-menus), small effects and kept progress for the platformer |
| 32 | [Music](../games/Spadework/docs/manual.md#change-the-music) for the platformer that reacts to danger |
| 33 | The [platformer](../games/Spadework/docs/manual.md) as a download, and [parts for 2D levels](man/README.md#2d-levels) that any game can use: tile maps, animations, a camera and scrolling backgrounds |
| 34 | A smaller game that new games start from, with a title, a pause and a result screen |
| 35 | A woman made of plain shapes who [walks around a test area](../games/DeepSett/docs/manual.md) seen from above, the first part of the game below |
| 36 | The same woman in finished pixel art. She runs, walks and turns smoothly, seen from [16 sides](../games/DeepSett/docs/manual.md#how-she-is-drawn) |
| 37 | [Fighting](../games/DeepSett/docs/manual.md#fighting): she swings the shovel and rolls away from rats, boars and toads, each with a warning before it attacks |
| 38 | [A village, a forest and a burrow](../games/DeepSett/docs/manual.md#the-areas) in pixel art, with animated enemies, five villagers and a small bird that will show the way |
| 38b | Games that are made in [a folder of their own](man/README.md#where-a-game-can-be), without changing the engine, and [a prompt](man/New-Game-Prompt.md) for AI models that make them |

All of it was made and tried on Windows.

## Next: a role-playing game

The next game is Deep Sett. The hero of Spadework, now seen from above, saves the world from a giant honey badger. She walks, fights with her shovel in real time, digs, talks to people and finds things, in a game of about 20 minutes that can be saved and continued.

| Step | What it will give |
|---|---|
| 39 | Several areas, and a game that can be continued |
| 40 | Conversations with choices |
| 41 | Items, quests and things to dig up |
| 42 | The fight against the badger |
| 43 | The whole adventure from start to end |
| 44 | Menus and sounds |
| 45 | Music for each place and fight |
| 46 | A download, and more parts that any game can use |

After it comes Roadworks, a 3D racing game with three courses of our own, in steps 47 to 53. [Its plan](dev/Engine-Design.md#the-racing-game) is still a proposal, except for its name, the courses, and that it has no split screen.

[The engine design](dev/Engine-Design.md#the-honey-badger-rpg) has the plan and what it depends on, and [lists other work](dev/Engine-Design.md#not-in-a-step-yet) that has no step yet.

## To revisit

- **Comparing Windows and Mac.** GitHub built and tested on a Mac after each push, and compared the physics with Windows. We stopped for now, because GitHub often had no free Mac. Find a long-term answer, so that nobody has to watch for differences between the two.
- **The Soundtrack Editor.** Rebuild it (repository `SHVLCHCK_SNDTRKEDTR`) with SHVLCHCK. Today it is based on MonoGame, and we want to go on with SHVLCHCK only. The engine first needs what such a program uses, such as typed text, scrolling, general buttons, tabs and file dialogs.

## Not planned for now

- An editor.
- Linux, phones, consoles and browsers.
- Networking.
- C# mods for exported games.

***

❰ [Back to repository main page](../README.md)
