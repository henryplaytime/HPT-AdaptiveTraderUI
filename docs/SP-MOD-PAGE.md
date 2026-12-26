# sp-mod.com（The Forge）页面文案 · HPT-AdaptiveTraderUI v2.0.0

> 用途：直接复制到 Forge 的「Teaser」「Description」字段。
> Forge 的 Description 支持 Markdown + 原生 HTML；它自带标签页脚本，会自动把
> `<div class="tabset">` 里的每个 `.tab-panel` 变成一排切换按钮（按钮文字取自 `.tab-title`）。
> 不需要写 JS。每个 panel 必须有唯一的 `id` 和 `.tab-content`，否则该 panel 会被脚本跳过。

---

## 1. Teaser（复制这一行，137 字符）

```
Trader UI for SPT 5.0: scrollable trader strip with position memory and auto-match, configurable merchant list layout, and optional player card tweaks.
```

---

## 2. Description（复制下面整段，含 HTML 标签）

```html
A trader UI enhancement plugin for **SPT 5.0** (IL2CPP / BepInXDX 6). It adds mouse-wheel scrolling and position memory to the top trader card strip, a configurable merchant selection list, and optional player-card visual tweaks — one standalone plugin, no other trader UI mod needed.

**Requirements:** SPT 5.0 · EFT 1.3.5.1.48982 (IL2CPP) · BepInXDX / BepInEx 6 · .NET 10

<div class="tabset">
<div id="tabset-1-panel-1" class="tab-panel">
<div class="tab-title">Features</div>
<div class="tab-content">

- **Scrollable trader strip** — mouse-wheel horizontal scrolling on the top trader card strip; traders hidden behind the player panel are reachable. Elastic or clamped.
- **Strip position memory** — returning to the trader screen restores your last scroll position (current session only, not saved to disk).
- **Match selected trader** — switching traders scrolls the strip to the selected trader's card; Start / Center / End alignment.
- **Merchant list layout** — `Wrap` (N per row, vertical scroll), `Horizontal` (single row, horizontal scroll), or `None` (vanilla).
- **Player card tweaks** — optional money panel offset, spacing, background tile and dark background; can be turned off.
- **Safe by design** — guarded patches fall back to the vanilla layout; no network access, no telemetry, no changes to saves or game files. Diagnostics are off by default.

</div>
</div>

<div id="tabset-1-panel-2" class="tab-panel">
<div class="tab-title">Installation</div>
<div class="tab-content">

1. Close the game.
2. Remove or rename older trader UI mods: `Kaeno-TraderScrolling.dll`, `AdjustableTraderRows.dll`, `Kaeno-AdaptiveTraderUI.dll`, and any earlier `HPT-AdaptiveTraderUI.dll`.
3. Extract the `BepInEx` folder from the release package into the SPT game root (next to `EscapeFromTarkov.exe`):
   `BepInEx\plugins\HPT-AdaptiveTraderUI.dll`
4. Start the game. The config is generated at `BepInEx\config\com.henryplaytime.adaptivetraderui.cfg`.
5. Open the trader screen and scroll the top card strip with the mouse wheel.

</div>
</div>

<div id="tabset-1-panel-3" class="tab-panel">
<div class="tab-title">Configuration</div>
<div class="tab-content">

Edit `BepInEx\config\com.henryplaytime.adaptivetraderui.cfg` (or press F12 in game if a config manager is installed).

**[Config]**

- `Scroll Wheel Speed` = `30` — pixels per wheel notch (1–500)
- `Trader Strip Scrolling` = `true` — horizontal scrolling on the top trader strip
- `Use Elastic` = `true` — elastic overscroll (`false` = clamped)
- `Remember Strip Position` = `true` — restore last strip position on re-entry
- `Match Selected Trader` = `true` — scroll to the selected trader's card
- `Selected Trader Alignment` = `Center` — `Start` / `Center` / `End`
- `Enable Player Card Tweaks` = `true` — player card visual tweaks

**[Layout]**

- `Merchants Layout Mode` = `Wrap` — `Wrap` / `Horizontal` / `None`
- `Merchants Per Row` = `8` — merchants per row in `Wrap` mode (1–20)
- `Trader Columns` = `0` — legacy key; `>0` overrides `Merchants Per Row`

**[Advanced]**

- `Diagnostic Dump` = `false` — write `BepInEx\HPT-AdaptiveTraderUI-diag.txt`
- `Debug Logging` = `false` — verbose log output

To compare against vanilla, set `Trader Strip Scrolling = false` and `Merchants Layout Mode = None`.

</div>
</div>

<div id="tabset-1-panel-4" class="tab-panel">
<div class="tab-title">Compatibility &amp; FAQ</div>
<div class="tab-content">

**Requires SPT 5.0 / EFT 1.3.5.1.48982 (IL2CPP).** Not compatible with other game versions.

- **I'm on SPT 4.1.x (Mono / BepInEx 5):** use **v1.1.1** (Versions tab on The Forge). The two builds are not interchangeable.
- **Config from v1.x:** path and key names are unchanged; existing configs carry over.
- **Other trader UI mods:** not individually verified. If something conflicts, turn off the relevant feature.
- **Old plugins:** the plugin detects `Kaeno-TraderScrolling.dll` at startup and refuses to enable patches until you remove it.
- **Troubleshooting:** set `[Advanced] Diagnostic Dump = true`, reproduce, then share `BepInEx\LogOutput.log` and `BepInEx\HPT-AdaptiveTraderUI-diag.txt`.

</div>
</div>
</div>

*Independent implementation, MIT License. Inspired by Kaeno-TraderScrolling (MIT) and AdjustableTraderRows (Unlicense). Not affiliated with Battlestate Games or the SPT project.*
```

---

## 3. 为什么能切换（机制备注）

- Forge 的前端脚本（`initializeTabs`）扫描 `.user-markdown` 里的 `.tabset`。
- 每个 `.tab-panel` 需要：唯一 `id`、`.tab-title`（按钮文字）、`.tab-content`（内容）。
- 脚本生成 `.tab-navigation > button.tab-link`，点击时只给对应 `.tab-content` 显示，其它加 `hidden`。
- 首个 panel 默认激活；缺 `id` / `tab-title` / `tab-content` 的 panel 会被跳过。
- 因此不需要写任何 JS，贴 HTML 标签即可；Markdown 内容放在 `.tab-content` 内，中间留空行即可照常渲染。
