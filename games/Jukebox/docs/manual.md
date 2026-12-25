# Jukebox

Listen to a song that was made with the [Soundtrack Editor](https://github.com/Shovelchick/SHVLCHCK_SNDTRKEDTR). The jukebox makes its sound from the notes while it plays, and it sounds exactly as in the editor. After the intro, the song goes on without an end.

It is not finished. Buttons that change the music, and playing your own songs, will follow.

## What you see

- The line below the name says which part of the song plays, with the bar in it and the beat in that bar.
- Each of the seven bars is a layer of the song, such as the drums or the melody. The louder a layer is, the higher is its bar. A layer that is silent has an empty one.

While the window is minimized, the song pauses.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Read the licenses | F1 | Back button |

Close the window to end the program.

## Start it

There is no download yet. To start it from the source, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Jukebox/src
```

## Change it

The song, its name and its volume are in [`music.json`](../src/data/music.json). To play another one, copy its project file into `src/data/songs/`, and give it a name in lowercase that ends in `.song`, such as `castle.song`. Then write that name into `music.json`. The places, sizes, colors and words are in [`look.json`](../src/data/look.json). After a change, run this to find mistakes, also in the song:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Jukebox
```
