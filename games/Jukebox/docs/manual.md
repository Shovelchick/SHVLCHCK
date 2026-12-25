# Jukebox

Listen to a song that was made with the [Soundtrack Editor](https://github.com/Shovelchick/SHVLCHCK_SNDTRKEDTR). The jukebox makes its sound from the notes while it plays, and it sounds exactly as in the editor. Buttons change the music while it plays, as a game would.

It is not finished. Playing your own songs will follow.

## What you see

- The line below the name says which part of the song plays, with the bar in it and the beat in that bar.
- The line below that says what waits for the next beat or bar.
- Each of the seven bars is a layer of the song, such as the drums or the melody. The louder a layer is, the higher is its bar. A layer that is silent has an empty one.
- A green button is heard now, and an orange one still waits. The white frame is around the button that the keyboard and the gamepad press.

## The buttons

| Buttons | What they do | When |
|---|---|---|
| State | Choose how the song sounds in a moment of a game, such as a fight. Layers come and go, and some states muffle the sound | With the next bar |
| Stinger | Play a short tune over the song, which gets quieter for it. Each has three versions, and none is heard twice in a row | With the next beat |
| Break | A few quiet bars. Then the song goes on with part A | With the next bar |
| End | The ending of the song. Then it is silent | With the next bar |
| Start again | The song from its beginning | With the next bar, or at once after the end |

The song starts in the state "Exploration", as in the editor. Only the state "Boss" has all seven layers.

While the window is minimized, the song pauses.

## Controls

| | Keyboard | Gamepad |
|---|---|---|
| Choose a button | Arrow keys, or W, A, S and D | Left stick or directional pad |
| Press it | Enter or Space | Bottom button, such as A |
| Read the licenses | F1 | Back button |

With the mouse, click a button. Close the window to end the program.

## Start it

There is no download yet. To start it from the source, run this in the folder of the repository. [Build and run](../../../docs/dev/DEVELOPMENT.md#build-and-run) says what you need first:

```sh
dotnet run --project games/Jukebox/src
```

## Change it

The song, its name, its first state and its volume are in [`music.json`](../src/data/music.json). To play another one, copy its project file into `src/data/songs/`, and give it a name in lowercase that ends in `.song`, such as `castle.song`. Then write that name into `music.json`. The places, sizes, colors and words are in [`look.json`](../src/data/look.json), and those of the buttons are in [`buttons.json`](../src/data/buttons.json). The buttons for the states come from the song. After a change, run this to find mistakes, also in the song:

```sh
dotnet run --project tools/Shvlchck.Cli -- check games/Jukebox
```
