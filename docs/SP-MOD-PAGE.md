# SP-Mod / The Forge page copy (English)

Paste-ready text for the sp-mod.com (The Forge) listing. Wording is kept platform-neutral
and independent of any specific hosting page.

## Title

HPT-AdaptiveTraderUI

## Short description (one line)

Trader UI enhancement for SPT 5.0 (IL2CPP): scrollable top trader card strip with position
memory and auto-match, adjustable merchant list layout, and optional player card tweaks.

## Full description

**HPT-AdaptiveTraderUI** is a single, standalone trader UI enhancement plugin for SPT 5.0
(IL2CPP / BepInXDX 6). It makes the top trader card strip scrollable, remembers where you left
it, and jumps to the trader you picked in the merchant list. The merchant selection list can
show a configurable number of traders per row with vertical scrolling, and the player info
panel gets optional visual tweaks.

It is an independent implementation inspired by Kaeno-TraderScrolling (MIT) and
AdjustableTraderRows (Unlicense). No other trader UI mod is required.

### Features

- **Scrollable trader strip**: mouse-wheel horizontal scrolling on the top trader card strip,
  so traders hidden behind the player panel are reachable; elastic or clamped scrolling.
- **Strip position memory**: re-entering the trader screen restores your last scroll position
  (current game session only, not saved to disk).
- **Match selected trader**: switching traders in the merchant list scrolls the strip to the
  selected trader's card; choose Start / Center / End alignment.
- **Merchant list layout**: `Wrap` (N merchants per row, vertical scrolling), `Horizontal`
  (single row, horizontal scrolling), or `None` (vanilla).
- **Player card tweaks**: optional money panel offset, spacing, background tile and dark
  background adjustments; can be disabled.
- **Safe by design**: patches are guarded and fall back to the vanilla layout if a UI node is
  missing. No network access, no telemetry, no changes to saves or game files. Diagnostics are
  off by default.

### Requirements

- SPT 5.0
- EFT client 1.3.5.1.48982 (IL2CPP, Unity 6000.5.7f1)
- BepInXDX / BepInEx 6 (built against 6.0.0-be.94), .NET 10

### Installation

1. Close the game.
2. Remove or rename older trader UI mods that conflict with this plugin:
   `Kaeno-TraderScrolling.dll`, `AdjustableTraderRows.dll`,
   `Kaeno-AdaptiveTraderUI.dll`, and any earlier `HPT-AdaptiveTraderUI.dll`.
3. Extract the `BepInEx` folder from the release package into the SPT game root folder
   (next to `EscapeFromTarkov.exe`). Result:
   `<SPT folder>\BepInEx\plugins\HPT-AdaptiveTraderUI.dll`.
4. Start the game. The config file is generated at
   `BepInEx\config\com.henryplaytime.adaptivetraderui.cfg`.

### Compatibility

- Built for SPT 5.0 / EFT 1.3.5.1.48982 (IL2CPP). Not compatible with other game versions.
- SPT 4.1.6 (Mono / BepInEx 5) users should use v1.1.0 instead; the two builds are not
  interchangeable.
- Config path and key names are unchanged from v1.x, so existing configs carry over.
- Compatibility with other mods that modify the trader UI has not been individually verified;
  if needed, set `Trader Strip Scrolling = false` and `Merchants Layout Mode = None` to return
  to the vanilla behaviour.

### Configuration summary

`[Config]`: `Scroll Wheel Speed` (30), `Trader Strip Scrolling` (true), `Use Elastic` (true),
`Remember Strip Position` (true), `Match Selected Trader` (true),
`Selected Trader Alignment` (Center), `Enable Player Card Tweaks` (true).

`[Layout]`: `Merchants Layout Mode` (Wrap), `Merchants Per Row` (8), `Trader Columns` (0).

`[Advanced]`: `Diagnostic Dump` (false), `Debug Logging` (false).

## Changelog — v2.0.0

**SPT 5.0 (IL2CPP) support.** This release ports the plugin to SPT 5.0 with all features kept
from v1.x.

### What's new

- Ported to **SPT 5.0 / EFT 1.3.5.1.48982** (IL2CPP, Unity 6000.5.7f1), using BepInXDX 6
  (BepInEx 6.0.0-be.94) and `.NET 10`.
- All features retained: horizontal wheel scrolling on the top trader card strip, strip
  position memory, auto-match on selected trader, merchant list layouts
  (`Wrap` / `Horizontal` / `None`), and player card tweaks.
- Patch entry points adapted and verified for IL2CPP:
  `TraderScreensGroup.Show`, `MerchantsList.Show`, `DisplayMoneyPanelTMPText.Show`.
- Unchanged plugin identity: GUID `com.henryplaytime.adaptivetraderui`, mod name
  `henryplaytime-AdaptiveTraderUI`, DLL `HPT-AdaptiveTraderUI.dll`; config path and key names
  are unchanged and existing v1.x configs carry over.
- Diagnostics and fail-safe behaviour unchanged: no diagnostic file by default; original
  layout is kept if a UI node is missing.

### Upgrade notes

- Remove or rename old trader UI DLLs (`Kaeno-TraderScrolling.dll`,
  `AdjustableTraderRows.dll`, `Kaeno-AdaptiveTraderUI.dll`, and older
  `HPT-AdaptiveTraderUI.dll`) before installing.
- v2.0.0 supports SPT 5.0 only. SPT 4.1.6 (Mono / BepInEx 5) users should stay on v1.1.0.

### Known limitations

- Developed for SPT 5.0 / EFT 1.3.5.1.48982 only; compatibility with other trader UI mods has
  not been individually verified.

## Credits and license

- Code: MIT License.
- Inspired by: Kaeno-TraderScrolling (Copyright (c) 2024-2025 Kaeno / Naekami and CWX, MIT)
  and AdjustableTraderRows (public domain / Unlicense, by JustNU; SPT 4.x maintenance by
  Wrath_Jr).
- Full third-party notices are included in the release package (`THIRD-PARTY-NOTICES.md`).
- Not affiliated with or endorsed by Battlestate Games, the SPT project, or the authors named
  above. "Escape from Tarkov" is a trademark of Battlestate Games.
