<div align="center">

  <img src="../logo/RepositorySHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Development Notes</h1>

</div>

## End of interation cycle


Update:

- Repository root:
  - `README.md`

- `docs/`
  - `CHANGELOG.md`
  - `rn/rn0.0.md`
  - `FAQ.md`
  - `KNOWN-ISSUES.md`
  - `NOTICES.md`
  - `ROADMAP.md`
  - `TROUBLESHOOTING.md`

- `docs/rn/`
  - `rn0.0.md`

- `docs/man/*`

- `docs/dev/*`



## When `games/*` are built for downloading, build MacOS versions too



- Manual

  - Instructions on how to change things
  - If you make a mistake in a file, this lists every problem with its line: <- in manual

- Can we move `shvkchck.slnx` to `src/`?

- What is `artifacts/*`, and can we move it?  
The artifacts/ folder is SHVLCHCK's local working directory for generated files, downloaded dependencies, development tools and diagnostic output.

- What is `build/*`, and can we move it?
The build/ folder contains shared MSBuild configuration for games created with SHVLCHCK.

Unlike artifacts/, it contains permanent, source-controlled files that define how games are compiled, configured and exported. \

- What is `schemas/*`, and can we move it?

- What is `samples/*`, and can we move it?

- What is `tests/*`, and can we move it?

- What is `TestResults/*`, and can we move it? And why is it cased differently?

- What is `tools/*`, and can we move it?

- Can we organize `games/*` like this:
  - `games/breakout/src/*`
  - `games/breakout/release/*`
  - `games/breakout/doc/* <- manual.md

- What is `./global.json`, and can we move it?
- What is `./.editorconfig`, and can we move it?



- What is `Directory.Build.props`?

- What is `Directory.Build.targets`?

Downloading https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/SDL3-3.4.22.dmg
hdiutil: WARNING: 'hdiutil attach -nobrowse -readonly -mountpoint ...' is deprecated. Please use 'diskutil image attach --mountOptions nobrowse --readOnly --mountPoint ...' instead.
hdiutil: WARNING: 'hdiutil detach ...' is deprecated. Please use 'diskutil eject ...' instead.

Upcoming iteration games:

- Marble game (what are we attempting to add?)
- Space Invaders
- Centipede
- Donkey Kong
- Defender
- Asteroids

Game updates:

- Atherfall III
- Footballs 2
- Gloom & Glitter 3
- NOXXAZ II
- Survive This! 3!
- Racing Street 3!
- Super Fighting Fight II Turbo
- Sanctum of Ashes III
- The Lamp of Brinewick III
