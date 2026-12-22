# JeekLauncher

English | [简体中文](README.zh.md)

A fast, keyboard-first **Windows application launcher**: stays quietly in the system tray, opens on a global hotkey, and finds apps in a few keystrokes using English initials, Chinese Pinyin, or fuzzy substrings.

**Download**: [Windows Installer (install.cmd)](https://github.com/tifish/JeekLauncher/releases/download/latest/install.cmd) | [Windows Portable (zip)](https://github.com/tifish/JeekLauncher/releases/download/latest/JeekLauncher-win-x64.zip)

## Key Features

### Instant Keyboard Flow & Smart Bilingual Matching
- **Summon and Dismiss Effortlessly**: Default `Alt+Space` global hotkey (customizable), navigate with arrows or `Tab`, press `Enter` to launch, `Esc` or click outside to hide.
- **English, Initials & Chinese Pinyin**: Matches app names, English initials, Chinese Pinyin initials, and full Pinyin with prefix, substring, and subsequence matching (e.g. `vsc`, `bl`, `wangyi`).

### Learns Your Launch Habits
- **Query-to-App Memory**: Remembers which app you launch for a query and pins it to the top next time; ties break by launch frequency, and an empty query surfaces your most-used apps.
- **Resilient Shortcuts**: Preserves keyword mappings even if an app shortcut disappears temporarily, restoring automatically after reinstall.

### Automatic App Discovery & Live Watching
- **Unified App Index**: Automatically discovers Start Menu `.lnk`/`.url` entries (all users & current user) and launchable Microsoft Store / MSIX apps, deduplicating entries and filtering clutter.
- **Custom Folder Watching**: Add portable-app folders and track additions, deletions, and renames in real time without manual rescans.

### Lightweight Native AOT & Clean Integration
- **Zero Runtime Prerequisites**: Compiled with Avalonia + Native AOT — no .NET runtime needed. Installer sets up a per-user logon scheduled task for instant startup without registry clutter.
- **Portable, Bilingual & Auto-Updating**: Separates roaming preferences from machine-local paths/stats, supports portable mode, English/Chinese, light/dark themes, dual-mirror auto-updates, and a built-in MCP interface.

## Development & License

Requires the .NET 10 SDK. Run `Run.cmd` for Debug builds; see [docs/REQUIREMENTS.md](docs/REQUIREMENTS.md) for design details.

License: [Apache-2.0](LICENSE)
