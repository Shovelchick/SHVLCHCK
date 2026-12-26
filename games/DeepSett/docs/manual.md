<div align="center">

  <img src="../img/DeepSett-Cartridge.png" alt="Deep Sett" width="346">

</div>

The start of a role-playing game that is seen from above. So far a woman runs through a village, a forest and a burrow and fights rats, boars and toads with her shovel. The areas are not connected yet, there is no story, and there are no sounds.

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
| Swing the shovel | X or J | Left button |
| Roll | Space or K | Bottom or right button |
| Pause | Escape or P | Start button |
| Choose a line of a menu | Up and down arrow keys, W and S, or the mouse | Left stick or direction buttons |
| Do what the line says | Enter, Space or a click | Bottom button or Start button |
| Read the data files again | F5 | |
| Show the boxes and the ground that a swing hits, and hide them again | F6 | |
| Show all movements of the hero, and go back | F7 | |
| Start the area again, with all enemies | F8 | |
| Go to the next area: village, forest, burrow, test area | F9 | |

The game also pauses when you switch to another window. F5 to F9 are for making the game and do nothing in an exported one, which so far shows only the village.

## Fighting

The hearts in the lower left corner say how many hits she can still take. After the last one she lies on the ground for a moment, and the area starts again with all enemies.

- **Swing** at what is in front of her or beside her. She hits the ground around her up to one and a half tiles away, but nothing behind her and nothing behind a wall. She can walk slowly meanwhile.
- **Roll** to where you steer, or to where she looks. Nothing hurts her during most of a roll, so she can also roll through an attack. A roll starts at once, even in the middle of a swing.
- **A press that comes a little too early still counts.** So you can press the next swing before the last one is over.
- **After a hit she blinks,** and nothing hurts her until she stops.

No enemy hurts her just by touching her. Each one shows a yellow sign first, and no longer turns shortly before it attacks. So step aside late, not early.

| Enemy | What it does | What helps |
|---|---|---|
| Rat, gray | Comes close, crouches and leaps at her. Two swings beat it | Hit it while it crouches. That stops the leap |
| Boar, brown | Paws the ground and runs straight ahead from far away. Hits do not stop it. Four swings beat it | Step aside or roll. When it runs into a wall, water or a tree, it is dazed for a while |
| Toad, blue | Keeps away, swells up and spits, also over water. Two swings beat it | Sweep the spit away with the shovel, or roll through it. Then run at the toad |

At most two of them attack at the same time. They find their way around walls, and give up when she is far away. When all are beaten, the game says so.

## The areas

The game begins in the village. F9 goes to the next area.

| Area | What to see there |
|---|---|
| Village | Houses, a well, beehives, fences, a pond and two fields. A beekeeper, a baker, a smith, a child and a grandmother turn to her and talk with their hands when she comes near. Nobody says anything yet. No enemies |
| Forest | Old and young trees, a pond, cliffs, logs and mushrooms, with rats, boars and toads |
| Burrow | Dark earth, pillars, roots, bones and glowing mushrooms, with more enemies closer together |
| Test area | The first area, for trying out how she walks and fights |

A small honeyguide sits in each of the first three. When she comes near, it flies up and circles.

| Thing | What it does |
|---|---|
| Walls, houses, trees and all other tall things | They stop her. She can walk behind them, and they cover her |
| Paths, flowers, mushrooms, ferns and bones | Nothing. She walks over them |
| Water | Stops her |
| Soft ground, orange-brown clods that look the same everywhere | Nothing yet. Later she can dig there |

## The test area

Press F9 three times to get there. She starts below a ruin, away from all enemies. Two rats live in the ruin, one at the lower left and one between the posts. The boars are at the trees, right of the start and at the bottom right, and the toads at the pond. These places are worth a try:

- **The door of the ruin,** exactly one tile wide. Walk at it a little to the left or right of its middle, and she slips in.
- **The stairs of walls** on the right. Hold two arrow keys and slide along them.
- **The narrow way** at the bottom, with a bend.
- **The posts** at the bottom left. Walk between them in zigzag.
- **The trees** on the left. Walk behind one and in front of it.

## Change how fighting feels

The numbers are in two files, in tiles and seconds. Change one while the game runs, save the file and press F5. The fight then begins anew, with all enemies, where she stands. F6 shows the ground that a swing hits, and the boxes of everybody: hers is yellow, or light blue while nothing can hurt her, and an enemy's is red while it hurts.

These change the most, all in [`fight.json`](../src/data/fight.json):

| Value | What it changes | Now | Try |
|---|---|---|---|
| `swing.secondsBeforeHit` | How long after the press the blade hits. More feels heavier | 0.05 | 0 to 0.12 |
| `swing.secondsAfterHit` | How long until she can do something else. Less makes swings follow each other faster | 0.1 | 0 to 0.25 |
| `swing.tilesOfReach` | How far the shovel hits. The picture of the blade stays the same | 1.5 | 1.2 to 2 |
| `swing.speedShare` | How much of her speed is left during a swing. 0 makes her stand | 0.35 | 0 to 1 |
| `roll.tiles` and `roll.seconds` | How far and how fast she rolls | 2.8 and 0.38 | 2 to 4, and 0.3 to 0.5 |
| `roll.secondsSafe` | For how long nothing hurts during a roll. Less needs better timing | 0.3 | 0.15 to 0.38 |
| `secondsOfImpact` | For how long everything stands still when a blow lands. More feels stronger | 0.05 | 0 to 0.1 |
| `secondsRemembered` | How much too early a press may come | 0.2 | 0.05 to 0.3 |
| `hurt.secondsSafe` | How long she blinks after a hit | 1.2 | 0.6 to 2 |
| `mostHits` | How many hits she can take | 5 | 3 to 8 |

And these are in [`enemies.json`](../src/data/enemies.json), for each kind of enemy:

| Value | What it changes |
|---|---|
| `attack.secondsOfWarning` | How much time you have to answer. The most important one for being fair |
| `attack.secondsWithoutAiming` | How long before the attack it no longer turns. More makes stepping aside easier |
| `attack.secondsUntilNext` | How long it waits between two attacks |
| `attack.startsWithinTiles` | From how far away it attacks |
| `hurt.stopsAttack` | Whether a hit stops its attack. Only boars ignore hits |
| `mostHits` | How many swings it takes |
| `mostAttackersAtOnce` | How many may attack at the same time. This one counts for all kinds together |
| `tilesOfLeap`, `tilesPerSecondOfCharge`, `tilesPerSecondOfSpit` | How far a rat leaps, how fast a boar runs and how fast spit flies |

Your editor explains the other values while you type. The signs, shadows and hearts are in [`look.json`](../src/data/look.json).

## Change how she walks

The numbers are in [`src/data/walk.json`](../src/data/walk.json). Change one while the game runs, save the file, and press F5 in the game. She stays where she is, and the enemies begin anew. When there is a mistake in a file, the game shows it and goes on with the old numbers.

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

The camera is in [`camera.json`](../src/data/camera.json). `secondsBehind` and `secondsBehindInHeight` say how long it takes to catch up with her. Shadows, signs, hearts and texts are in [`look.json`](../src/data/look.json).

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

The marks on the ground move back below her as she goes, so you can see that no foot slides. Digging shows only here until she can dig.

## Change an area

Each file in [`areas`](../src/data/areas) is a drawing made of text, with one character for each tile. Its legend says what each character means. F5 reads it again too.

- **`place`** is `village`, `forest` or `burrow`, and decides how the ground, paths, water and walls look. Their edges fit by themselves.
- **Enemies** are `r` for a rat, `b` for a boar and `t` for a toad in the forest. You can put them on any free tile.
- **A house covers several tiles.** Its character, such as `H`, is at the lower left, and an `x` is on all the others. When they do not fit, the game says what is wrong.
- **A new area** is a new file, listed in [`areas.json`](../src/data/areas.json). The game begins in the first one of that list.

## How she is drawn

Nobody drew her pictures one by one. She is a puppet with round parts, described in text files in [`games/DeepSett/art/hero`](../art/hero), and a program draws every picture from every side:

| File | What is in it |
|---|---|
| `colors.json` | The colors of her hair, skin, shirt and so on |
| `puppet.json` | The sizes and shapes of her parts, how her ponytail and the shovel swing, and the sizes of the pictures |
| `motions/*.json` | One movement each, as a few key poses. The program works out everything between them |

After a change, run this in the folder of the repository. It takes about 25 seconds. Then press F5 in the game:

```sh
dotnet run --project games/DeepSett/art -- games/DeepSett
```

**Change a color.** In [`colors.json`](../art/hero/colors.json), every material has three colors for light and shadow, and one for the line between two parts. For a green shirt, change the four colors of `shirt`.

**Change a pose.** In [`motions/run.json`](../art/hero/motions/run.json), `lean` is 13 degrees. With 22 she leans much farther forward while she runs. Each key pose names only what changes: `hips`, `rightFoot`, `leftArm`, `shovel` and so on. `x` is forward, `y` is up and `side` is to her right, in pixels, and angles are in degrees. Your editor explains every value while you type, because the files name their schemas.

**A step toward the viewer** looks longer than one to the side. `keysFromFront` has other key poses for the legs, which count when she is seen from the front or from behind.

The pictures in `src/data/art` and the files in `src/data/animations` are made by the program, so a change in them is lost the next time. A test fails when they do not match the text files.

## How the world is drawn

The same program draws everything else from these text files:

| File | What is in it |
|---|---|
| [`art/world/colors.json`](../art/world/colors.json) | The colors of the ground, walls, water, houses and plants |
| [`art/world/grounds.json`](../art/world/grounds.json) | The patterns of the ground, how uneven their edges are, and which ones belong to which place |
| [`art/world/things.json`](../art/world/things.json) | Houses, trees and all other things, each made of layers |
| [`art/figures/colors.json`](../art/figures/colors.json) | The colors of the animals and the villagers |
| `art/figures/rat.json` and the others | One animal or villager each: its parts and all its movements |

Run the program after a change, as above, and press F5.

**Change a color.** `looseEarth` in the colors of the world is the soft ground, and `meadow` the grass of the village. A test fails when soft ground gets too similar to other ground, or when the hero or an enemy does not stand out anymore.

**Change a thing.** In `things.json`, 0, 0 is the middle of its lower edge, `x` goes to the right and `y` up, in pixels. `tilesWide` and `tilesDeep` say how many tiles it covers.

**Not perfect yet:** an enemy that steps back shows its usual walk, slanted paths and ponds have steps, and all trees of a kind look the same.

## How it is made

| Folder | What is in it |
|---|---|
| `src/Walking` | How everybody walks and finds the way around walls. It knows nothing about the rest of the game, because it moves into the engine when the game is finished |
| `src/Fighting` | The rules of a fight. They know nothing about keys and pictures, and list what happened in each step |
| `src/Animating` | Which picture of her, the enemies, the villagers and the bird shows. It only watches what they do |
| `src/Drawing` | The order in which things are drawn, and how the ground is put together |
| `src/Files` | What the data files may contain |
| `art` | The program that draws everything, and its text files |

Things are drawn from the top of the screen to the bottom, sorted by the lower edge of their box on the ground. So whoever stands lower covers what is behind.

The design document has the reasons for [how she walks](../../../docs/dev/Engine-Design.md#what-step-35-settled), [how she is drawn](../../../docs/dev/Engine-Design.md#what-step-36-settled), [how she fights](../../../docs/dev/Engine-Design.md#what-step-37-settled) and [how the world is drawn](../../../docs/dev/Engine-Design.md#what-step-38-settled).
