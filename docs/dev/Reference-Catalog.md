# SHVLCHCK reference catalog

The read-only reference library is at `D:\Repositories\SHVLCHCK_DEV\<Category>\<Project>`. This catalog uses the local READMEs, licence files, directory listings and selected source headers. The “Useful for” column points to areas worth investigating.

## Licence key

Our own rule comes first: take ideas, never code, from every project here, and record them in `docs/dev/Inspiration.md` (see `AGENTS.md`). This key only says what each licence itself allows.

| Mark | What the licence allows |
|---|---|
| MIT, zlib | Ideas and code are fine. Keep the copyright notice with copied code (zlib: do not misrepresent origin, mark altered source). |
| Apache-2.0 | Fine. Keep the licence and notices, and mark files you change. |
| Ms-PL | Ideas are fine. Copied source stays under Ms-PL, with its licence included. |
| GPL, LGPL | Check the project's licence and notices for the terms that apply to that checkout. |
| **RESTRICTED** | Do not copy code. |
| **NONE** | No licence file or statement found. Do not copy code. |

## Editor

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| ldtk | 2D level editing and JSON export for tile layers, entities, custom fields, and separate level files | `docs/JSON_DOC.md`, `src/electron.renderer/` | Haxe | MIT |

## Engine

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| FNA | Small, faithful XNA4 runtime: game loop, math types, graphics device, input, audio | `src/` (`Game.cs`, `Graphics/`, `Input/`, `FNAPlatform/`) | C# | Ms-PL (parts MIT; `LzxDecoder.cs` Ms-PL/LGPL) |
| kni | XNA/MonoGame-derived framework with many platform backends and a content pipeline | `src/Xna.Framework*`, `Platforms/`, `Tools/` | C# | Ms-PL (parts MIT) |
| Nez | 2D framework layer: scenes/entities/components, spatial hash, collisions, tweens, particles, lighting, pathfinding, AI, debug console | `Nez.Portable/` (`ECS/`, `Graphics/`, `Physics/`, `AI/`, `UI/`) | C# | MIT; UI code Apache-2.0 (`UI_LICENSE`) |
| FlatRedBall | Mature 2D engine with an editor; entity and screen workflow | `Engines/FlatRedBallXNA/`, `Engines/Forms/`, `FRBDK/` (editor) | C# | MIT |
| stride | Full 3D engine: rendering, assets, editor | `sources/engine/` (`Stride.Engine`, `Stride.Graphics`, `Stride.Rendering`, `Stride.Input`) | C# (some C++) | MIT; some bundled third-party parts are GPL (ffmpeg), LGPL or MPL (see `THIRD-PARTY-NOTICES.md`) |
| godot | Very large 2D/3D engine; design reference for almost any subsystem | `servers/` (rendering, physics, audio, text), `scene/` (2d, gui, animation) | C++ | MIT (`thirdparty/` has its own) |
| sbox-public | The managed C# half of a shipping engine on .NET 11: hot reload of running game code, an SDL3 layer, a renderer that collects, prepares and draws each frame without allocating, scene objects and components, UI. The native Source 2 core is not included | `engine/Borealis/` (`README.md`, `Pipeline/`), `engine/Borealis.Sdl/`, `engine/Sandbox.Hotload/`, `engine/Sandbox.Engine/` (`Scene/`, `Systems/`) | C# | MIT source; native binaries in `game/bin` are under the s&box EULA; see `game/thirdpartylegalnotices` |
| Torque2D | Complete 2D engine: sprite batching, selectable draw-order sorting, particles, asset system, in-engine asset and GUI editors. Physics is Box2D | `engine/source/2d/` (`core/BatchRender.*`, `core/SpriteBatch.*`, `scene/SceneRenderQueue.*`, `sceneobject/`, `assets/`), `editor/` | C++, TorqueScript | MIT |
| Torque3D | Older full 3D engine: scene zones and portals, terrain, forests, vehicles, player movement, post effects | `Engine/source/` (`scene/`, `T3D/`, `terrain/`, `forest/`, `postFx/`) | C++, TorqueScript | MIT (`LICENSE.md` also carries third-party notices) |
| o3de | Very large 3D engine built from optional modules ("Gems") over a core library: event bus, jobs, serialization, render hardware layer | `Code/Framework/AzCore/AzCore/` (`EBus/`, `Task/`, `Serialization/`), `Gems/` (`Atom/`, `PhysX/`) | C++ | Apache-2.0 or MIT, your choice; third-party parts differ |
| Babylon.js | Web 3D rendering, post-processing, and glTF loading | `packages/dev/core/src/Rendering/`, `packages/dev/postProcesses/`, `packages/dev/loaders/src/glTF/` | TypeScript | Apache-2.0 (see `NOTICE.md`) |
| boardgame.io | Turn-based game state, moves, phases, and multiplayer state synchronization | `src/core/`, `src/master/`, `src/plugins/`, `examples/` | TypeScript, JavaScript | MIT |
| DGEngine | Diablo-style game data and resource parsing, with a reusable engine core | `DGEngine.core/src/`, `src/Parser/`, `src/Resources/` | C++ | zlib without Diablo format support, GPL-3.0 with it (see `LICENSE.txt`) |
| Fyrox | A Rust engine with separate packages for scene graphs, animation, UI, and resources | `ARCHITECTURE.md`, `fyrox-impl/src/scene/`, `fyrox-graph/`, `fyrox-animation/`, `fyrox-resource/` | Rust | MIT |
| GDevelop | Visual events, reusable game behaviours, and a runtime that executes editor-authored games | `Core/`, `GDJS/Runtime/`, `Extensions/`, `newIDE/` | C++, JavaScript, TypeScript | MIT for the core, runtime, editor, and extensions (see `LICENSE.md`) |
| horizon | Voxel world storage and multiplayer architecture in a Rust rewrite of Minecraft | `crates/horizon-chunk-store/`, `crates/horizon-client-render/`, `crates/horizon-server/` | Rust | LGPL-3.0-or-later for original work. Earlier contributions remain available under MIT (see `THIRD_PARTY_NOTICES.md`) |
| openage | RTS pathfinding, event-driven simulation, and conversion of original game data | `libopenage/pathfinding/`, `libopenage/event/`, `libopenage/gamestate/`, `openage/convert/` | C++, Python | GPL-3.0-or-later by default (see `copying.md` for exceptions). Original game assets are separate |
| OpenDiablo2 | Isometric maps, inventory and item data, and action RPG screen organization in a Go reimplementation | `d2core/d2map/`, `d2core/d2inventory/`, `d2core/d2item/`, `d2game/d2gamescreen/` | Go | GPL-3.0 (see `LICENSE`) |
| raylib | Small, code-first game library with examples for graphics, input, audio, and windowing | `src/rcore.c`, `examples/core/`, `examples/shapes/`, `examples/audio/` | C | zlib |
| RPGCreator | In-development MonoGame RPG toolkit with an editor, entity components, and separate player and plugin projects | `RPGCreator.Core/ECS/`, `RPGCreator.UI/`, `RPGCreator.Player/`, `RPGCreator.SDK/` | C# | Apache-2.0 (see `NOTICE.md`) |
| scummvm | Point-and-click adventure engines with shared graphics and platform services. Runs on original game data | `engines/scumm/`, `graphics/`, `backends/` | C++ | GPL-3.0-or-later for core code (see `COPYING` and `LICENSES/`) |
| SimplexRpgEngine | Room and object editing, autotiles, collision shapes, and particle effects | `SimplexCore/GameRoom.cs`, `SimplexCore/Autotile.cs`, `SimplexCore/ParticleEngine.cs`, `SimplexIde/` | C# | **RESTRICTED**. The bundled `LICENSE.md` names version 2 and describes custom OPEN-EDU and commercial terms. The README identifies version 3 |
| WickedEngine | Real-time 3D renderer, scene management, and shader examples | `WickedEngine/wiRenderer.cpp`, `WickedEngine/wiScene.cpp`, `WickedEngine/shaders/`, `Samples/` | C++, HLSL | MIT (see `third_party_software.txt`) |

## Examples

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| SDL_gpu_examples | Small SDL3 GPU programs for render passes, vertex buffers, stencil tests, and compute shaders | `Examples/BasicTriangle.c`, `Examples/BasicStencil.c`, `Examples/BasicCompute.c`, `Content/Shaders/Source/` | C, HLSL | zlib |

## Extension (libraries that extend a framework)

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| Monogame-Extended | Cameras, 2D collision, bitmap fonts, tilemaps, particles, screens, timers, tweening, viewport adapters | `source/MonoGame.Extended/` | C# | MIT |
| Aether.Extras | 3D skeletal animation (GPU and CPU), sprite atlas and tilemap importers, shaders | `Animation/`, `Atlas/`, `Tilemap/`, `Shaders/` | C# | Apache-2.0 |
| three.js | 3D library for the web: scene graph, math types, cameras, materials, animation mixing and blending, model loaders, and many small worked examples of effects | `src/` (`math/`, `animation/`, `renderers/common/`), `examples/`, `examples/jsm/` | JavaScript | MIT |

## Graphic

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| Apos.Shapes | GPU SDF shapes, gradients, outline text and SVG, one batch for everything | `Source/ShapeBatch.cs`, `Source/Content/apos-shapes.fx` | C#, HLSL | MIT |
| YotsubaShader | Write shaders in C# and compile to SPIR-V, HLSL, GLSL, MSL, WGSL and more | `YotsubaShader.Compiler.*`, `YotsubaShader.IR/`, `YotsubaShader.Language/` | C# | Ms-PL (see `NOTICE`) |

## Physic

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| Aether.Physics2D | 2D rigid bodies: continuous collision, joints, broadphase, polygon tools | `Physics2D/` (`Collision/`, `Dynamics/`, `Common/`) | C# | Ms-PL |
| jitterphysics2 | 3D rigid and soft bodies, no dependencies | `src/Jitter2/` (`Collision/`, `Dynamics/`, `World*.cs`) | C# | MIT |
| JoltPhysicsSharp | C# bindings to the native Jolt 3D physics library. The physics itself is in `joltphysics` | `src/JoltPhysicsSharp/` | C# | MIT |
| box3d | 3D rigid bodies by the author of Box2D: rolling without bumps on mesh seams, height fields, rolling resistance, sensors, same results on every system. Main reference for our own 3D physics | `src/` (`mesh_contact.c`, `height_field.c`, `contact_solver.c`, `sensor.c`), `shared/ghost_*.c`, `docs/simulation.md` | C | MIT |
| joltphysics | Large 3D physics engine used in big games: edges of meshes, fast objects, vehicles, characters, determinism | `Docs/Architecture.md`, `Jolt/Physics/` (`Collision/`, `Character/`, `Vehicle/`) | C++ | MIT |
| reactphysics3d | Smaller, simpler 3D physics engine; readable contact solver. No protection against fast objects passing through thin ones | `src/` (`systems/`, `collision/`) | C++ | zlib |

## Sound

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| NAudio | Deep audio library: mixing, resampling, DSP and effects, file formats, device output (Windows, Linux) | `src/NAudio.Core/`, `src/NAudio.Wasapi/`, `src/NAudio.Sampler/` | C# | MIT |
| Duack | Game audio layer: crossfades, ducking, buses, playlists, voice limits, 2D positional sound | `src/Duack/` (`BusMixer.cs`, `DuckMixer.cs`, `MusicManager.cs`, `SfxManager.cs`) | C# | MIT |
| MonoSound | Loading many audio formats, streaming, sound filters ported from SoLoud | `Audio/`, `Streaming/`, `Filters/`, `XACT/` | C# | MIT; some files are MonoGame's under Ms-PL |

## SpriteAndAnimation

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| monogame-aseprite | Loading Aseprite files: sprites, tags, animations, tilemaps, slices | `source/MonoGame.Aseprite/` | C# | MIT |
| Apos.Tweens | Tween design: immutable tweens, chaining, easing, splines, retargeting | `Source/` | C# | MIT |
| MonoGame.Spritesheet | Minimal packed and grid sprite sheets | `MonoGame.Spritesheet/`, `MonoGame.Spritesheet.Pipeline/` | C# | MIT |
| TexturePacker-MonoGameLoader | Minimal loader and renderer for TexturePacker sheets | root `.cs` files (`SpriteSheetLoader.cs`, `SpriteRender.cs`) | C# | MIT |
| spine-runtimes | Skeletal 2D animation runtimes for many platforms | `spine-csharp/src/`, `spine-monogame/` | C#, C++, others | **RESTRICTED**: Spine Runtimes License, needs Spine Editor licences |

## Text

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| FontStashSharp | Runtime font rendering: TTF and BMFont, atlas, SDF, stroke and blur, rich text, optional HarfBuzz | `src/FontStashSharp/`, `src/XNA/` | C# | zlib |
| SpriteFontPlus | Older, small TTF and BMFont baking. Superseded by FontStashSharp | `src/` (`TtfFontBaker.cs`, `BMFontLoader.cs`) | C# | MIT |
| GoogleFonts | Font files to ship or test with (not code) | `ofl/`, `apache/`, `ufl/` | fonts | Per font: OFL-1.1, Apache-2.0 or Ubuntu. Check each family's folder. `cc-by-sa/` is documentation under CC BY-SA 4.0: do not copy its text |

## Tool

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| recastnavigation | Building navigation meshes from 3D level geometry, finding paths at runtime, and steering groups around obstacles | `Recast/`, `Detour/`, `DetourCrowd/`, `RecastDemo/Source/Sample_SoloMesh.cpp` | C++ | zlib |
| YarnSpinner | Compiling and running branching dialogue, with player choices and commands that a game can handle | `YarnSpinner.Compiler/`, `YarnSpinner/`, `Tests/Options.yarn` | C# | MIT |

## UserInterface

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| Gum | Layout engine, controls, themes, data binding, visual UI editor | `GumRuntime/` (`GraphicalUiElement*.cs`), `GumCommon/`, `Tool/` | C# | MIT |
| Myra | Retained-mode widgets, XML layout language, skinning, layout editor | `src/Myra/`, `src/MyraPad/` | C# | MIT (includes MIT code from MonoGame.Extended) |
| NanoUI | Small UI and vector drawing with no dependencies; docking, theming | `source/` (`Nvg/`, `Components/`, `Layouts/`, `INvgRenderer.cs`) | C# | MIT |
| Apos.Gui | Immediate-mode style game UI that keeps state; gamepad navigation | `Source/` | C# | MIT |
| MLEM | Input handling, text formatting, animations, cameras, pathfinding, content loading, UI | `MLEM.Ui/`, `MLEM/`, `MLEM.Data/` | C# | MIT |
| ImGui.NET | Debug and tool UI: C# wrapper over native Dear ImGui | `src/` | C# | MIT |
| Noesis.Monogame | Renderer that plugs NoesisGUI into MonoGame | `Noesis.MonoGame/` | C# | MIT wrapper; NoesisGUI itself is a commercial product |
| Intuitive-GUI-for-Monogame | Small WPF-like grid menus, keyboard and gamepad support. Old (MonoGame 3.6) | `Intuitive GUI for Monogame/` | C# | **NONE** |
| monobrowser | Rendering Markdown inside a game. Early development | `monobrowser-core/` | C# | **NONE** |

## Other

| Project | Useful for | Look in | Language | Licence |
|---|---|---|---|---|
| Dungine | csb's earlier MonoGame work on .NET 11 (now a game): single-file export with an `AppData.pak` beside it, game data in external files, generated voices. Reference only | `src/`, `src/AppData/`, `docs/` | C# | Apache-2.0 |

## Where to look by topic

| Designing | Start with |
|---|---|
| Game loop, platform, windowing | FNA, kni, raylib, sbox-public (`Borealis.Sdl`, for SDL3 from C#) |
| Scenes and entities | Nez, FlatRedBall, godot, stride, sbox-public, Fyrox |
| Sprite batching and shapes | FNA, Apos.Shapes, Torque2D |
| Sprite animation | monogame-aseprite, Nez, Monogame-Extended |
| Tweening | Apos.Tweens |
| 2D physics and collision | Aether.Physics2D, Monogame-Extended, Nez |
| 3D physics | box3d first, then joltphysics, reactphysics3d and jitterphysics2 |
| Audio | Duack (game behaviour), NAudio (low level) |
| Text | FontStashSharp, Apos.Shapes |
| UI | Gum, Apos.Gui, NanoUI, Myra, MLEM.Ui |
| Cameras, tilemaps, particles | Monogame-Extended, Nez |
| Shaders | Apos.Shapes, YotsubaShader |
| SDL3 GPU API | SDL_gpu_examples |
| 3D rendering | sbox-public (`Borealis`), stride, godot, three.js, Babylon.js, WickedEngine |
| Visual game authoring | GDevelop, RPGCreator, SimplexRpgEngine |
| 2D level editing and JSON export | ldtk |
| Turn-based games | boardgame.io |
| RPGs and adventure games | DGEngine, OpenDiablo2, RPGCreator, scummvm |
| Branching dialogue | YarnSpinner |
| Strategy simulation and pathfinding | openage |
| 3D navigation and crowd movement | recastnavigation |
| Voxel worlds and multiplayer | horizon |
| Hot reload of game code | sbox-public (`Sandbox.Hotload`) |
| Export and data packing | Dungine |
