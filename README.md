# RecompLauncher Library for Playnite

Playnite 10 library plugin that imports games installed by [RecompLauncher](https://recomplauncher.com) and launches them through `recomplauncher.exe`.

This repository is structured so the Playnite-facing plugin stays thin and the library parsing, path expansion, and metadata mapping can be unit tested without Playnite.

## Features

- Native Playnite library (`LibraryPlugin`, `Type: GameLibrary`) named **RecompLauncher**
- Reads RecompLauncher `library.json` format 4 from `%APPDATA%\com.recomplauncher.app\`
- Skips large `files[]` arrays while parsing so multi-megabyte libraries stay cheap to import
- Imports only ready/built games by default (`prepare.done` paths plus the game executable)
- Optional playtime and last-activity sync from `played_secs` / `last_played`
- Optional clean titles for metadata matching (`Donkey Kong Bananza PC Recomp` → `Donkey Kong Bananza`)
- Fallback covers from `%APPDATA%\com.recomplauncher.app\covers\<id>.png|.jpg|.jpeg|.webp`
- Play action runs `recomplauncher.exe --play <id>` and tracks the install directory so Playnite can record playtime
- Install and uninstall open RecompLauncher instead of editing `library.json`
- Opens RecompLauncher in Big Picture (`--bigpicture`) when Playnite is in Fullscreen mode

## Requirements

- Playnite 10.45 or later (plugin targets Playnite SDK 6.14 / .NET Framework 4.6.2)
- RecompLauncher installed, typically at `%LOCALAPPDATA%\RecompLauncher\recomplauncher.exe`

## Install the `.pext`

1. Download `RecompLauncherLibrary.pext` from a release, or build it with the packaging scripts below.
2. In Playnite, open **Add-ons → Install from file** and select the `.pext`.
3. Restart Playnite if prompted.
4. Enable **RecompLauncher** under **Settings → Libraries**.
5. Update the game library.

You can also drop the extracted extension folder into `%APPDATA%\Playnite\Extensions\`.

## Settings

Open **Settings → Libraries → RecompLauncher**:

| Setting | Default | Purpose |
| --- | --- | --- |
| RecompLauncher executable | blank | Auto-detects `%LOCALAPPDATA%\RecompLauncher\recomplauncher.exe`. Use Browse to pick another path. |
| `library.json` | blank | Auto-detects `%APPDATA%\com.recomplauncher.app\library.json`. |
| Import only ready/built games | on | Requires the executable and every expanded `release_file.prepare.done` path to exist. |
| Sync playtime and last activity | on | Copies `played_secs` and `last_played` into Playnite. |
| Use clean official names | on | Strips `PC Recomp` / `Recomp` suffixes before metadata matching. |

## RecompLauncher data format

Default data directory: `%APPDATA%\com.recomplauncher.app\`

`library.json` format 4 looks like:

```json
{
  "format": 4,
  "installed": {
    "dkb-pc-recomp": {
      "id": "dkb-pc-recomp",
      "name": "Donkey Kong Bananza PC Recomp",
      "repo": "Lucas-blip-png/dkb-pc-recomp",
      "tag": "v0.7.3",
      "version": "0.7.3",
      "path": "D:\\Emulation\\recomp\\dkb-pc-recomp",
      "exe": "DKB-Recomp.exe",
      "size": 133667604,
      "verified": true,
      "played_secs": 766,
      "last_played": 1798236420,
      "release_file": { "prepare": { "done": ["{install}/..."] } }
    }
  }
}
```

Other known entries include `longshot` (`Longshot.exe`) and `mkw-recomp` (`mkw.exe`).

Placeholder expansion for `prepare.done`:

| Placeholder | Replacement |
| --- | --- |
| `{install}` | Game `path` |
| `{data}` | `<path>\recompdata` |
| `{config}` | `%APPDATA%` |
| `{local}` | `%LOCALAPPDATA%` |

Launch commands used by the plugin:

- Play: `recomplauncher.exe --play <id>`
- Open launcher in Playnite Fullscreen: `recomplauncher.exe --bigpicture`
- Open launcher in Playnite Desktop: `recomplauncher.exe`

The plugin never writes `library.json`. If RecompLauncher is missing or the library file is empty/corrupt, import returns no games and writes a Playnite log entry.

## Build from source

Requires the .NET 8 SDK. The plugin project targets `net462` and enables Windows targeting so it can be compiled on Linux or Windows.

```bash
dotnet test
dotnet build src/RecompLauncherLibrary.Plugin/RecompLauncherLibrary.Plugin.csproj -c Release
./scripts/package-pext.sh
```

On Windows:

```powershell
dotnet test
dotnet build src/RecompLauncherLibrary.Plugin/RecompLauncherLibrary.Plugin.csproj -c Release
./scripts/package-pext.ps1
```

The packaged extension is written to `artifacts/RecompLauncherLibrary.pext`. The package includes `extension.yaml`, `icon.png`, `RecompLauncherLibrary.dll`, `RecompLauncherLibrary.Core.dll`, and the `System.Text.Json` dependency assemblies. It does not include `Playnite.SDK.dll` or .NET Framework runtime assemblies.

Regenerate the icon with:

```bash
python3 scripts/generate-icon.py
```

## Solution layout

- `src/RecompLauncherLibrary.Core` — `netstandard2.0` parser, evaluator, and metadata builder
- `src/RecompLauncherLibrary.Plugin` — Playnite `net462` WPF library plugin
- `tests/RecompLauncherLibrary.Core.Tests` — xUnit tests
- `scripts/` — `.pext` packaging and icon generation

## License

MIT. See [LICENSE](LICENSE).
