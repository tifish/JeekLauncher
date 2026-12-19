# AGENTS.md

- JeekLauncher is a keyboard-first Windows application launcher.

## Project Conventions

- Daily development & launch: run `Run.cmd` (or `Build.cmd` / Debug `dotnet build`). Use `Publish.cmd` only for Release packaging into `publish\`.
- MCP verification: register tools in `DebugMcpServer` (`AddTool`) and `DebugMcpContract` (`BuildToolList`); connect via `JeekLauncherDebugMcp.cmd` at the repo root.
- The launcher window is hidden in the tray and summoned by a global hotkey. Use `show_launcher` / `hide_launcher` to drive it, and `search_probe` to test ranking without UI.

## Layout

- `JeekLauncher/` — Avalonia app. `Services/` holds non-UI logic (scanning, search, config, updates, MCP).
- `Tools/JeekLauncherMcp/` — stdio MCP adapter published into `bin\Runtime\`, linking `McpPipeNames.cs` and `McpAdapterRegistry.cs`.
- `JeekTools.NET/` — shared library submodule (`SettingsStorage` / `JsonSettingsFile` / `SharedDataFile`, `JeekTools.Update`, `LogManager`, `McpHost`).
- `bin/` — run/publish directory. `JeekLauncher.exe` sits at the root; managed/native binaries live in `Runtime/`, and version-controlled runtime files (`Data/`, `Scripts/`) live directly under `bin/`.
