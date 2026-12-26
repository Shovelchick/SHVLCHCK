# Deep Sett

The start of a role-playing game that is seen from above. So far there is one test area, in which a woman walks around between walls, water and trees. There is nothing to do or to win yet, and there are no sounds. Everything is drawn with plain colored shapes, which later steps replace.

[The plan](../../../docs/dev/Engine-Design.md#the-honey-badger-rpg) says what the game will be.

## Start the game

There is no download yet. Run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/DeepSett/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Walk in any direction | Arrow keys, or W, A, S and D | Left stick or direction buttons |
| Pause | Escape or P | Start button |
| Choose a line of a menu | Up and down arrow keys, W and S, or the mouse | Left stick or direction buttons |
| Do what the line says | Enter, Space or a click | Bottom button or Start button |
| Read the data files again | F5 | |
| Show the boxes that stop her, and hide them again | F6 | |

A stick that is pushed only a little makes her walk slowly. The game also pauses when you switch to another window. F5 and F6 are for making the game and do nothing in an exported one.

## The test area

| Thing | What it does |
|---|---|
| Walls, trees, stones and posts | They stop her. She can walk behind them, and they cover her |
| Water | Stops her |
| Soft ground, which is brown | Nothing yet. Later she can dig there |

She starts below a ruin. These places are worth a try:

- **The door of the ruin,** exactly one tile wide. Walk at it a little to the left or right of its middle, and she slips in.
- **The stairs of walls** on the right. Hold two arrow keys and slide along them.
- **The narrow way** at the bottom, with a bend.
- **The posts** at the bottom left. Walk between them in zigzag.
- **The trees** on the left. Walk behind one and in front of it.

## Change how she walks

The numbers are in [`src/data/walk.json`](../src/data/walk.json). Change one while the game runs, save the file, and press F5 in the game. She stays where she is. When there is a mistake in a file, the game shows it and goes on with the old numbers.

| Value | What it changes | Try |
|---|---|---|
| `tilesPerSecond` | How fast she walks | 4 to 7 |
| `secondsToFullSpeed` | How long she takes to get going. More feels heavier | 0.05 to 0.2 |
| `secondsToStop` | How long she takes to stop. More feels like sliding | 0.03 to 0.15 |
| `secondsToTurn` | How long she takes to stop when you steer the other way | 0.03 to 0.1 |
| `cornerHelp.tilesAside` | How far she goes aside by herself to get around a corner. 0 turns it off | 0 to 0.5 |
| `cornerHelp.mostLean` | How far a stick may lean to the side and still get this help | 0.1 to 0.5 |
| `leanToTurn` | How clearly a stick must point to another side before she looks there | 1 to 1.5 |
| `box` | The size of the box at her feet, in tiles | F6 shows it |

To see what the large badger will need, make the box 2.5 tiles wide and 1.5 high. When there is no room for the new box where she stands, she goes back to the start.

The camera is in [`camera.json`](../src/data/camera.json). `secondsBehind` and `secondsBehindInHeight` say how long it takes to catch up with her. Colors and shapes are in [`look.json`](../src/data/look.json).

## Change the area

[`areas/test-area.json`](../src/data/areas/test-area.json) is a drawing made of text, with one character for each tile. Its legend says what each character means, and `look.json` says how each mark looks. F5 reads it again too.

## How it is made

| Folder | What is in it |
|---|---|
| `src/Walking` | How she walks. It knows nothing about the rest of the game, because it moves into the engine when the game is finished |
| `src/Drawing` | The order in which things are drawn, and their shapes |
| `src/Files` | What the data files may contain |

Things are drawn from the top of the screen to the bottom, sorted by the lower edge of their box on the ground. So whoever stands lower covers what is behind.

[What step 35 settled](../../../docs/dev/Engine-Design.md#what-step-35-settled) has the reasons.
