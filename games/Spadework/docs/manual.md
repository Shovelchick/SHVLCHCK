# Spadework

A small 2D platformer about a woman with a shovel. It is being built step by step. So far, she runs and jumps through a long test level and a small test room. Digging and the real levels come later. [The roadmap](../../../docs/ROADMAP.md) says when.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Run | Left and right arrow keys, or A and D | Left stick or direction buttons |
| Jump. Hold the button longer to jump higher | Space, up arrow key or W | Bottom button |
| Drop through a wooden ledge | Down arrow key or S, and jump | Left stick or direction button down, and jump |
| Read the data files again and go back to the start | F5 | |
| See each animation on its own, and go back | F6 | |
| Go to the next level | F7 | |
| Read the licenses | F1 | Back button |

You can jump up through the wooden ledges. The brown ground with grass on it and the light, loose earth are solid. Trees, bushes and other plants are only there to look nice. Later, her shovel will dig the loose earth.

Three small helps make jumps work that you only just missed:

- You can still jump a moment after you ran off an edge.
- A jump that you press a moment before landing still counts.
- When your head only just hits a corner, you slip past it.

## Start the game

There is no download yet. Run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Spadework/src
```

## Change how it feels

The pictures of the hero only follow what the controls do, so they never delay a jump or a turn. Everything that changes how moving feels is in [`feel.json`](../src/data/feel.json). Leave the game running, change a number, save the file and press F5. The game tells you when something is wrong, and goes on with the old numbers until you correct it. F5 works only while the game is being made, and not in an exported game.

Heights and distances are in tiles, and times in seconds. These are good ones to try first:

| Value | Now | What changes |
|---|---|---|
| `jump.secondsToTop` | 0.38 | Less makes the jump quicker and snappier, more makes it float. The height stays the same |
| `jump.secondsToFall` | 0.32 | Less makes the character heavier on the way down |
| `jump.tilesHigh` | 3.25 | How high a long press jumps. In the test room, the ledge at the top left needs a little more than 3 |
| `jump.shortestTilesHigh` | 1 | How high a tap jumps |
| `run.tilesPerSecond` | 7 | The full speed |
| `run.onGround` and `run.inAir` | 0.06 to 0.2 | How long it takes to speed up, stop and turn. 0 is at once, and more feels like ice |

## Change the camera

The camera waits while she moves only a little, looks ahead to the side that she runs to, and stays calm while she jumps. It never shows anything outside the level. Its values are in [`camera.json`](../src/data/camera.json), and F5 reads them again:

| Value | Now | What changes |
|---|---|---|
| `lookAhead.tiles` | 4 | How far the view goes ahead of her. 0 keeps her in the middle |
| `lookAhead.secondsBehind` | 0.4 | More makes the view swing over more slowly when she turns |
| `waitingArea.tilesWide` | 1.5 | How far she can go back and forth before the view moves |
| `waitingArea.tilesUp` | 3.75 | How high she can jump before the view follows. Keep it above `jump.tilesHigh`, or the view moves with each high jump |
| `waitingArea.tilesDown` | 0.5 | How far she can fall before the view follows |
| `heightAboveFeet` | 1.5 | More shows more of what is above her |
| `secondsBehind` and `secondsBehindInHeight` | 0.15 and 0.3 | More is softer, and 0 is stiff |
| `edgeSpace` | 3 | How near she can come to the edge of the picture in a long fall |

## See each animation

Press F6 while the game runs. The screen shows one animation enlarged, and the same picture in the size of the game, facing left. The marks in the ground move as fast as she runs, so a foot that slides would show. The line at the top names the animation, its frame, the speed, and moments such as `foot-down`.

| Key | What it does |
|---|---|
| Left and right | Another animation |
| Space | Pause and go on |
| Comma and period | One frame back or forward |
| Down | Full speed, a quarter and a twelfth |
| F5 | Read the pictures and all other data again |
| F6 | Back to the level |

The digging and the being hit are only here so far. The game gets the rules for them later. An exported game does not have this screen.

## Change how she looks and moves

Nobody drew her frames one by one. She is a puppet, described in text files in [`games/Spadework/art/hero`](../art/hero), and a program draws every frame from them:

| File | What is in it |
|---|---|
| `colors.json` | The four tones of each material, such as `hair` and `shirt`, the outline, and where the light comes from |
| `puppet.json` | The length and thickness of each part, the shapes of the head and the shovel, and how strongly the hair and the shovel swing |
| `motions/*.json` | One movement each, as a few key poses. The program works out the frames between them |

After a change, run this in the folder of the repository. It takes a few seconds:

```sh
dotnet run --project games/Spadework/art -- games/Spadework
```

When the game is open, press F5 in it to see the new pictures.

**A color:** in `colors.json`, change for example `"middle": "#8a7566"` under `shirt`. `middle` is the main tone, `light` and `dark` are the sides toward the light and away from it, and `line` is the thin line where the part covers another one.

**A pose:** in `motions/run.json`, for example, each entry of `keys` is a key pose, and `at` is its frame. An entry names only what it changes.

| Value | What it means |
|---|---|
| `hips` | The place of the hips in pixels. `y` is the height above the ground, so a lower number bends the knees more |
| `lean`, `curl` and `headTilt` | How far the body leans forward, how round the back is, and how far the head looks up, in degrees |
| `nearFoot` and `farFoot` | The place of the ball of each foot, and how far the foot is tilted. The knees follow by themselves. The near one is closer to you |
| `nearArm` and `farArm` | How far the arm swings forward, and how far the elbow is bent, in degrees |
| `shovel` | Its place and angle |
| `turn` | How far she turns to you, in degrees. 0 is from the side and 90 is from the front |

A foot with `"planted": true` moves back exactly as fast as the ground. Keep the way between two such keys at `pixelsPerFrame` for each frame, or a test says that the foot slides.

`src/data/art/hero.png` and `src/data/animations/hero.json` are made by the program, so do not change them by hand. A test compares them with the text files.

When which animation shows is in [`hero.json`](../src/data/hero.json). Nothing there changes how she moves.

## Change how the world looks

A program draws the ground, the plants and the background too, from text files in [`games/Spadework/art/world`](../art/world):

| File | What is in it |
|---|---|
| `colors.json` | The four tones of each material, and where the light comes from |
| `tiles.json` | The sizes of the stones, the grass, the clods in the loose earth and the planks |
| `decorations.json` | The shapes of the trees, bushes, flowers and other plants |
| `background.json` | The hills, trees, clouds and the sky behind the level, in two pictures |

**A color:** in `colors.json`, change for example `"middle": "#558f43"` under `grass`. As with the hero, `middle` is the main tone, `light` and `dark` are toward the light and away from it, and `line` is the thin line around things. These are good ones to try first:

| Material | What it is |
|---|---|
| `grass`, `earth` and `stone` | The hard ground |
| `looseEarth` and `pebble` | The loose earth |
| `plank` and `iron` | The ledges |
| `leaf` and `bark` | Trees and bushes |
| `sky` | The sky, from `light` at the horizon to `line` at the top |
| `farthestHills`, `farHills` and `nearHills` | The three rows of hills |

Then run the same command as for the hero, and press F5 in the game:

```sh
dotnet run --project games/Spadework/art -- games/Spadework
```

The program writes `src/data/art/tiles.png`, `far.png`, `near.png` and `src/data/tiles/world.json`, so do not change those by hand. A test compares them with the text files. Other tests make sure that the hero stands out against the background, and that loose earth is much brighter than hard ground.

The game chooses the edges of each tile from its neighbors, and where the plants grow. How often each plant grows is under `decorations` in [`look.json`](../src/data/look.json), where a `chance` of 0.1 is one in ten places. F5 is enough for that.


## Change a level

[`levels.json`](../src/data/levels.json) lists the levels in their order. The game starts with the first one, and F7 goes to the next. An exported game does not have this key.

A level is a drawing made of text, such as [`levels/long-level.json`](../src/data/levels/long-level.json) and [`levels/test-room.json`](../src/data/levels/test-room.json). Each character is one tile, and `legend` says what each one is. All rows need the same length, and the start `S` must be there once. F5 reads the levels again too.

| Character | Tile |
|---|---|
| `.` | Nothing |
| `#` | Solid ground |
| `%` | Loose earth. It is solid too, and always a whole tile |
| `=` | A ledge that holds only what comes from above |
| `d` and `b` | A steep slope that goes up to the right, and one that goes up to the left |
| `rR` and `Ll` | A gentle slope that goes up to the right, and one that goes up to the left. Each is two tiles long |
| `S` | The start |

The words on the screen and their colors are in [`look.json`](../src/data/look.json). So are the pictures behind the level: `background` has one entry for each layer, from the farthest to the nearest. `speed` says how fast a layer scrolls, where 1 is as fast as the level and 0 stands still.

The game is drawn as [pixel art](../../../docs/man/AI-Guide.md#pixel-art). `view` in `look.json` is what the game wishes to show, 20 by 11.25 tiles. Each pixel of the pictures becomes 1, 2, 3 or more pixels of the window, so a window of another size or shape shows more of the level, or a little less.

Two commands find mistakes. The first one checks the values in all files, and the second one also reads the levels as the game does, and names the line and the column of each mistake:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Spadework
```

```sh
dotnet run --project tools/Shvlchck.Cli -- run games/Spadework --steps 1
```
