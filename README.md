# HPT-AdaptiveTraderUI

A trader UI enhancement plugin for **SPT 5.0** (IL2CPP / BepInXDX 6). It adds mouse-wheel
scrolling and position memory to the top trader card strip, a configurable merchant selection
list, and optional player-card visual tweaks — all in one standalone BepInXDX plugin.

适用于 **SPT 5.0（IL2CPP / BepInXDX 6）** 的商人界面增强插件：顶部商人卡片条可滚轮横向滚动并记住位置、
在商人列表里选中商人后自动对齐卡条、商人选择列表每行数量可调，以及玩家信息面板美化。
单一独立插件，无需安装其它商人界面模组。

Requirements: SPT 5.0 / EFT 1.3.5.1.48982 (IL2CPP, Unity 6000.5.7f1) · BepInXDX / BepInEx 6 · .NET 10  
SPT 4.1.x (Mono) users: use v1.1.0 instead. Builds for the two platforms are not interchangeable.

## Features

| Area | What it does |
|---|---|
| **Top trader card strip** | The row of trader cards at the top of the trader screen scrolls horizontally with the mouse wheel, so traders hidden behind the player panel are reachable. Elastic or clamped scrolling is selectable. |
| **Strip position memory** | Re-entering the trader screen returns the strip to the last scroll position you left it at (kept in memory for the current game session only). |
| **Match selected trader** | Switching traders in the merchant list scrolls the card strip to that trader's card; alignment can be Start / Center / End. |
| **Merchant selection list** | Adjustable merchants-per-row, with three layout modes: `Wrap` (N per row, vertical scrolling), `Horizontal` (single row, horizontal scrolling), `None` (leave vanilla). |
| **Player card tweaks** | Optional visual adjustments to the player info panel (money panel offset, spacing, background tile and dark background). Can be turned off. |
| **Safe by default** | All patches and UI edits are guarded; if a UI node cannot be found the original layout stays in place and only a log line is written. No network access, no data collection, no changes to saves or game files. Diagnostics are off by default. |

## Download

- Current release: **v2.0.0** (SPT 5.0 / IL2CPP).
- Release packages contain `BepInEx/plugins/HPT-AdaptiveTraderUI.dll`, README, LICENSE,
  third-party notices, CHANGELOG, a sample config and SHA256 checksums.
- Releases page: <https://github.com/henryplaytime/HPT-AdaptiveTraderUI/releases>
- Forge / sp-mod listing copy (English, paste-ready): see [docs/SP-MOD-PAGE.md](docs/SP-MOD-PAGE.md).

## Installation

1. Close SPT / EFT completely.
2. Remove or rename older trader UI mods that conflict with this plugin:
   - `BepInEx\plugins\Kaeno-TraderScrolling.dll`
   - `BepInEx\plugins\AdjustableTraderRows.dll` (or the REVIVED build)
   - `BepInEx\plugins\Kaeno-AdaptiveTraderUI.dll` (if present)
   - any earlier `HPT-AdaptiveTraderUI.dll` / `BepInEx\plugins\HPT-AdaptiveTraderUI\` install
3. Extract the `BepInEx` folder from the release package into the SPT game root
   (the folder containing `EscapeFromTarkov.exe`), resulting in:
   ```
   <SPT folder>\BepInEx\plugins\HPT-AdaptiveTraderUI.dll
   ```
4. Start the game. On first run the config is created at:
   ```
   BepInEx\config\com.henryplaytime.adaptivetraderui.cfg
   ```
5. Open the trader screen and scroll the top card strip with the mouse wheel to verify.

## Plugin identity

| Item | Value |
|---|---|
| GUID | `com.henryplaytime.adaptivetraderui` |
| Mod name | `henryplaytime-AdaptiveTraderUI` |
| Version | `2.0.0` |
| Assembly | `HPT-AdaptiveTraderUI.dll` |
| Config file | `BepInEx\config\com.henryplaytime.adaptivetraderui.cfg` |
| Target | SPT 5.0 / EFT 1.3.5.1.48982 / IL2CPP / BepInXDX 6.0.0-be.94 / .NET 10 |

## Configuration

Edit `BepInEx\config\com.henryplaytime.adaptivetraderui.cfg` (or use the in-game F12 config
manager if one is installed). A sample is in
[`config/com.henryplaytime.adaptivetraderui.cfg.sample`](config/com.henryplaytime.adaptivetraderui.cfg.sample).

### `[Config]`

| Key | Default | Description |
|---|---|---|
| `Scroll Wheel Speed` | `30` | Scroll speed in pixels per wheel notch (1–500); used for both horizontal and vertical scrolling. |
| `Trader Strip Scrolling` | `true` | Enables horizontal scrolling on the top trader card strip; `false` restores vanilla behaviour for that strip. |
| `Use Elastic` | `true` | Strip scrolling: `true` = elastic overscroll, `false` = clamped. The merchant list is always clamped. |
| `Remember Strip Position` | `true` | Return to the last strip scroll position when re-entering the trader screen; `false` = always start at the first card. Session memory only. |
| `Match Selected Trader` | `true` | Scroll the strip to the selected trader's card after switching traders; `false` = only restore the remembered position. |
| `Selected Trader Alignment` | `Center` | Alignment when matching: `Start` / `Center` / `End` (also accepts `Left` / `Middle` / `Right`). |
| `Enable Player Card Tweaks` | `true` | Enables the player card / money panel visual tweaks. |

### `[Layout]` (merchant selection list)

| Key | Default | Description |
|---|---|---|
| `Merchants Layout Mode` | `Wrap` | `Wrap` (N per row with vertical scrolling) / `Horizontal` (single row, horizontal scrolling) / `None` (vanilla). |
| `Merchants Per Row` | `8` | Number of merchants per row in `Wrap` mode (1–20, clamped to the actual merchant count). |
| `Trader Columns` | `0` | Legacy key: `0` = ignored; `>0` overrides `Merchants Per Row`. |

### `[Advanced]`

| Key | Default | Description |
|---|---|---|
| `Diagnostic Dump` | `false` | Writes strip geometry/scroll/count diagnostics to `BepInEx\HPT-AdaptiveTraderUI-diag.txt`. |
| `Debug Logging` | `false` | Writes more detailed debug logs. |

## Troubleshooting

- If the strip or merchant list does not lay out as expected, first try
  `Trader Strip Scrolling = false` and `Merchants Layout Mode = None` to confirm the plugin is
  the source of the difference.
- For a diagnostic report: set `[Advanced] Diagnostic Dump = true`, open the trader screen,
  scroll the strip to the far right, change any setting once, exit the game, then attach
  `BepInEx\LogOutput.log` and `BepInEx\HPT-AdaptiveTraderUI-diag.txt` to an issue.
  The CHECK1–CHECK7 entries describe what is wrong and where.
- Other mods that alter the trader UI (e.g. trader search, trader generation, UI fix mods)
  have not been individually verified; if something conflicts, disable the relevant feature.

## Compatibility

- Built for **SPT 5.0 / EFT 1.3.5.1.48982 (IL2CPP, Unity 6000.5.7f1, BepInXDX 6.0.0-be.94)**.
  Other game versions are not supported by this build.
- **SPT 4.1.x (Mono / BepInEx 5)** users should stay on **v1.1.0**.
- Configuration path and key names are unchanged from v1.x; existing configs carry over.
- The plugin detects an old `Kaeno-TraderScrolling.dll` at startup; if found it refuses to
  enable its patches and asks you to remove it.
- This project is an independent implementation. It is not affiliated with the authors of
  Kaeno-TraderScrolling, AdjustableTraderRows or Escape from Tarkov.

## Build from source (developers)

- Windows, .NET SDK 10.0 or newer (target framework `net10.0`).
- NuGet restore needs access to `https://nuget.sp-tushonka.com/v3/index.json`
  (configured in the repository's `nuget.config`).
- Compile-time references come from NuGet packages (`EscapeFromTushonka.GameLibs`,
  `BepInEx.Unity.IL2CPP`, `SPTushonka.Modules`); no local game install is required and no
  game assemblies are committed or redistributed.

```powershell
# Build directly in the repository root
dotnet build -c Release

# Or use the helper script (also copies output to artifacts\)
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\build.ps1

# Package a release zip (after building)
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\package.ps1
```

Output: `bin\Release\HPT-AdaptiveTraderUI.dll`, and
`artifacts\HPT-AdaptiveTraderUI-v<version>.zip`.

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for implementation notes and
[docs/SPT5-PORT.md](docs/SPT5-PORT.md) for the SPT 5.0 / IL2CPP port details.

## License & credits

- This project's code is released under the **MIT License** — see [LICENSE](LICENSE).
- Inspired by / feature references:
  - **Kaeno-TraderScrolling** — Copyright (c) 2024-2025 Kaeno (Naekami) and CWX, MIT License.
  - **AdjustableTraderRows** — public domain (Unlicense), by JustNU; SPT 4.x maintenance by Wrath_Jr.
- Full third-party license texts: [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
- Thanks to the SPT team, BepInEx, HarmonyX and everyone who tested or gave feedback.

## Disclaimer

This project is not affiliated with or endorsed by Battlestate Games, the SPT project, or the
authors of the projects listed above. "Escape from Tarkov" is a trademark of Battlestate Games.
Using this plugin requires a legitimately owned copy of Escape from Tarkov with SPT and BepInEx
installed; follow the applicable terms of use of the game and the platform.
