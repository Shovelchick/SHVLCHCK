<div align="center">

  <img src="../img/MixedScene-Cartridge.png" alt="Mixed Scene" width="346">

</div>


This is a test program and not a game. It shows that flat pictures and a 3D model share one world: a turning crate with sprites behind it, in front of it and passing through it. The star is behind the crate too, but on a higher layer, so the crate does not hide it.

## Start the program

1. Download [MixedScene.zip](../release/MixedScene.zip). It is for 64-bit Windows 10 or newer.
2. Unpack it, and start `SHVLCHCK MixedScene sample.exe`. Nothing needs to be installed.

Windows may warn you, because the program is not signed. [What players see on Windows](../../../docs/man/Exporting.md#what-players-see-on-windows) explains the warning.

To start it from the source instead, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/MixedScene/src
```

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Switch between the flat and the perspective view | Space | Bottom button |
| Read the licenses | F1 | Back button |

Close the window to end the program.
