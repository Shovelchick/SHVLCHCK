<div align="center">

  <img src="../img/Pong-Cartridge.png" alt="Pong" width="346">

</div>

Play table tennis against the computer. You have the paddle on the left. Get the ball past the computer to score a point. The first to 7 points wins.

Where the ball hits your paddle decides where it goes: the nearer to an end of the paddle, the steeper the angle. The ball gets faster with every hit, until a point is scored.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Start a match | Space or Enter | Bottom button |
| Move your paddle | Up and down arrow keys, or W and S | Left stick or direction buttons |
| Pause, and go on | Esc or P | Start button |
| During a pause, go back to the title | Q | Right button |
| On the title screen, close the game | Q | Right button |
| On the winner screen, go back to the title | Space or Enter | Bottom button |
| Read the licenses | F1 | Back button |

The game also pauses when you switch to another window, and stays paused until you go on.

## Start the game

Unpack the zip in the `release` folder next to this one, and start the program inside. It is for 64-bit Windows 10 or newer, and nothing needs to be installed. The export command makes the zip.

Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Pong/src
```

## Change the game

The speeds, sizes, the winning score and how well the computer plays are in [`rules.json`](../src/data/rules.json). `computerPaddleSpeed` and `computerAimError` decide how hard it is to beat. The words are in [`texts.json`](../src/data/texts.json), and the colors and places in [`art/look.json`](../src/data/art/look.json). After a change, run this to find mistakes:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Pong
```
