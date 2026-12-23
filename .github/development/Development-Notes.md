<div align="center">

  <img src="../logo/RepositorySHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Development Notes</h1>

</div>


2D first. 3D adds a lot of rendering, asset and tooling work before anything is playable.

Built on MonoGame, not from scratch. It handles windowing, graphics, input and audio, so your effort goes into the engine itself. Your repo has MonoGame guides, but there's also a MonoGame-Agents.7z in the archive folder dated today. If you're moving away from MonoGame, tell me. The main alternative is writing your own layer on SDL3, which gives you more control but takes much longer to reach a first game.

.NET 11 and C# 15, as your MonoGame guide says. .NET 11 is out, and Microsoft's release data ends its support on the same day as .NET 10 (November 14, 2028), so the newer version costs you no support time.

Desktop only: Windows, macOS and Linux, as your README says. MonoGame's new Vulkan version covers all three and is meant to eventually replace its OpenGL one. I'd keep the engine's own code independent of that choice.

Code first, no visual editor until a real game shows which tools you need.


New engine agent (Dotnet-CSharp-EngineDevelopment.agent.md): it covers the engine/game boundary, public API, main loop, per-frame performance and native resources. It doesn't assume any framework.

Changelog agent: it now follows your RYY.MM (YYYY-MM-DD) headings and docs/CHANGELOG.md.

Commit agent: if it spots a possible secret while writing straight into GitHub Desktop, it outputs DO NOT COMMIT: possible secret in <file> instead of a commit message.

README agent: its MonoGame section is now a general section about engines.
Copilot: copilot-instructions.md now has the off-limits rule and points to AGENTS.md. I also added descriptions to all 12 agent files.