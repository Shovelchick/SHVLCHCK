❰ [Back to repository main page](../README.md)

<div align="center">

  <img src="../.github/logo/SHVLCHCK-Logo-Small.png" alt="SHVLCHCK">

  <h1>Frequently Asked Questions</h1>

</div>

## What is SHVLCHCK?

An open source game engine for 2D and 3D desktop games in C# and .NET 11. You make a game by writing code and data files, or by having an AI model write them. The [front page](../README.md) says more.

## Is there an editor?

No, and none is planned for now.

## Which computers does it work on?

64-bit Windows 10 or newer, with a graphics card that supports Direct3D 12. There is code for Macs with Apple Silicon, but they are not supported yet. Linux, phones, consoles and browsers do not work. See [platforms](KNOWN-ISSUES.md#platforms).

## Is it ready to use?

It is at an early stage. Its APIs and data formats can still change. [Known issues](KNOWN-ISSUES.md) lists what is missing and untested.

## How do I play the games?

Download one from [the list of games](../games/README.md), unpack the zip and start the program inside. Nothing needs to be installed.

## Why does Windows warn me about a game?

The programs are not signed. [What players see on Windows](man/Exporting.md#what-players-see-on-windows) explains the warning.

## Why is my gamepad not found?

See [A gamepad does not work](TROUBLESHOOTING.md#a-gamepad-does-not-work).

## Where are my settings and saves?

On Windows, in `%APPDATA%`, in folders named after the publisher and the game, such as `%APPDATA%\Shovelchick\breakout`. Delete a file there to start fresh.

## How do I make a game?

Follow [your first game](man/README.md#your-first-game) in the manual. If an AI model writes the game, give it [this prompt](man/New-Game-Prompt.md). The game can be in any folder, and the engine stays as it is.

## Can I sell a game that I make with it?

The engine's [Apache 2.0 license](../LICENSE) allows commercial use. An exported game has to let players read the licenses of the software in it. See [licenses](man/Exporting.md#licenses).

## Does it have physics?

Only for balls, in an optional library. See [physics](man/README.md#physics).

***

❰ [Back to repository main page](../README.md)
