# Deep Sett

The start of a role-playing game that is seen from above. So far there is one test area, in which a woman runs around between walls, water and trees. There is nothing to do or to win yet, and there are no sounds. She is finished pixel art, and everything around her is drawn with plain colored shapes, which later steps replace.

[The plan](../../../docs/dev/Engine-Design.md#the-honey-badger-rpg) says what the game will be.

## Start the game

There is no download yet. Run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/DeepSett/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Run in any direction | Arrow keys, or W, A, S and D | Left stick or direction buttons |
| Walk | Hold Shift as well | Push the stick only a little |
| Pause | Escape or P | Start button |
| Choose a line of a menu | Up and down arrow keys, W and S, or the mouse | Left stick or direction buttons |
| Do what the line says | Enter, Space or a click | Bottom button or Start button |
| Read the data files again | F5 | |
| Show the boxes that stop her, and hide them again | F6 | |
| Show all movements of the hero, and go back | F7 | |

The game also pauses when you switch to another window. F5, F6 and F7 are for making the game and do nothing in an exported one.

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
| `tilesPerSecond` | How fast she runs | 4 to 7 |
| `slowShare` | How much of that speed is left while you hold Shift | 0.3 to 0.5 |
| `secondsToFullSpeed` | How long she takes to get going. More feels heavier | 0.05 to 0.2 |
| `secondsToStop` | How long she takes to stop. More feels like sliding | 0.03 to 0.15 |
| `secondsToTurn` | How long she takes to stop when you steer the other way | 0.03 to 0.1 |
| `cornerHelp.tilesAside` | How far she goes aside by herself to get around a corner. 0 turns it off | 0 to 0.5 |
| `cornerHelp.mostLean` | How far a stick may lean to the side and still get this help | 0.1 to 0.5 |
| `leanToTurn` | How clearly a stick must point to another side before she looks there | 1 to 1.5 |
| `box` | The size of the box at her feet, in tiles | F6 shows it |

To see what the large badger will need, make the box 2.5 tiles wide and 1.5 high. When there is no room for the new box where she stands, she goes back to the start.

The camera is in [`camera.json`](../src/data/camera.json). `secondsBehind` and `secondsBehindInHeight` say how long it takes to catch up with her. Colors and shapes of everything but the hero are in [`look.json`](../src/data/look.json).

[`hero.json`](../src/data/hero.json) says which movement shows. `runsFrom` and `walksBelow` are the speeds at which she changes between walking and running, and `secondsToTurnAround` is how long the picture takes to turn. None of it changes where she goes. Her steps follow the way over the ground, so her feet stay in place at every speed.

## Look at her movements

Press F7. The large picture shows one movement from one side, and the four small ones show the same moment from all four sides in the size of the game.

| Key | What it does |
|---|---|
| Left and right arrow | Another movement |
| Up and down arrow | Turn her. Walking, running, starting, stopping and turning are drawn from 16 sides, and the rest from 4 |
| Comma and period | Stop, and go picture by picture |
| Space | Stop, and go on |
| Tab | Another speed: usual, 4 times slower or 12 times slower |
| F5 | Read the pictures again |
| F7 | Back to the game |

The marks on the ground move back below her as she goes, so you can see that no foot slides. The swing, the roll, digging, being hit and being beaten show only here until she can fight and dig.

## Change the area

[`areas/test-area.json`](../src/data/areas/test-area.json) is a drawing made of text, with one character for each tile. Its legend says what each character means, and `look.json` says how each mark looks. F5 reads it again too.

## How she is drawn

Nobody drew her pictures one by one. She is a puppet with round parts, described in text files in [`games/DeepSett/art/hero`](../art/hero), and a program draws every picture from every side:

| File | What is in it |
|---|---|
| `colors.json` | The colors of her hair, skin, shirt and so on |
| `puppet.json` | The sizes and shapes of her parts, how her ponytail and the shovel swing, and the sizes of the pictures |
| `motions/*.json` | One movement each, as a few key poses. The program works out everything between them |

After a change, run this in the folder of the repository. It takes about 15 seconds. Then press F5 in the game:

```sh
dotnet run --project games/DeepSett/art -- games/DeepSett
```

**Change a color.** In [`colors.json`](../art/hero/colors.json), every material has three colors for light and shadow, and one for the line between two parts. For a green shirt, change the four colors of `shirt`.

**Change a pose.** In [`motions/run.json`](../art/hero/motions/run.json), `lean` is 13 degrees. With 22 she leans much farther forward while she runs. Each key pose names only what changes: `hips`, `rightFoot`, `leftArm`, `shovel` and so on. `x` is forward, `y` is up and `side` is to her right, in pixels, and angles are in degrees. Your editor explains every value while you type, because the files name their schemas.

**A step toward the viewer** looks longer than one to the side. `keysFromFront` has other key poses for the legs, which count when she is seen from the front or from behind.

The pictures in `src/data/art` and the files in `src/data/animations` are made by the program, so a change in them is lost the next time. A test fails when they do not match the text files.

## How it is made

| Folder | What is in it |
|---|---|
| `src/Walking` | How she walks. It knows nothing about the rest of the game, because it moves into the engine when the game is finished |
| `src/Animating` | Which picture of her shows. It only watches how she walks |
| `src/Drawing` | The order in which things are drawn, and their shapes |
| `src/Files` | What the data files may contain |
| `art` | The program that draws her, and her text files |

Things are drawn from the top of the screen to the bottom, sorted by the lower edge of their box on the ground. So whoever stands lower covers what is behind.

The design document has the reasons for [how she walks](../../../docs/dev/Engine-Design.md#what-step-35-settled) and for [how she is drawn](../../../docs/dev/Engine-Design.md#what-step-36-settled).
