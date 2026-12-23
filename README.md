# Loose Brass (SPT 5.0 & 4.1)

> [!NOTE]
> Built on Jehree's original MIT-licensed [BOOBS (Balanced Overhaul Of Bullet Spawns)](https://github.com/Jehree/SPT-BOOBS) (`v3.2.1`, [Forge #981](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs)), published as a standalone continuation for SPT 4.1 and 5.0 with Jehree's permission. Credit for the original mod, 173-pack base catalog, and `Classic` preset weights goes to Jehree; Loose Brass is maintained by TerribleTurtle ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)).

Loose Brass is a server-only Single Player Tarkov (SPT) mod that replaces repetitive loose ammo spawns in raid across SPT `5.0.x` and `4.1.x`. Instead of finding the same handful of vanilla boxes every raid, loose ammo spots pull from boxed ammo packs across every playable caliber, plus grenades, 40mm UGL shells, and signal flares. Static containers, bot loadouts, traders, quests, and hideout crafts stay untouched.

## Downloads by SPT version

| Your SPT Version | Release to Download | Notes |
| :--- | :--- | :--- |
| SPT `5.0.x` | [`2.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/2.0.0) | `.NET 10`, includes Server Information Center web UI (`/loose-brass`) and live reload |
| SPT `4.1.x` | [`1.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/1.0.0) | `.NET 10`, SPT `4.1.x` build (`2.0.0` will not load on `4.1.x`) |
| SPT `4.0` | [Jehree's `v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs) | Original BOOBS SPT `4.0` release on Forge |

## What it does

- Ships 186 curated ammo packs across 28 calibers on SPT 5.0 (Jehree's original 173 plus 13 new SPT 5.0 rounds; 173 on SPT 4.1) with deterministic save-safe IDs. Pack templates stay registered even when `enabled` or `enableAutoDiscovery` is `false`, so disabling the mod mid-wipe won't break packs sitting in your stash.
- Reuses matching vanilla ammo pack models and grid sizes so icons don't stretch, with EFT-style round counts in English (`5.45x39mm BS ammo pack (30 pcs)`), `{bullet} ({count})` names in other languages, and distinct short tags like `.50 AE` vs `.50 BMG`.
- Auto-discovers playable ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares added by SPT updates or weapon mods, assigning stable deterministic IDs and stat-based rarity tiers while skipping shrapnel, mounted weapons, airsoft BBs, and unfireable items.
- Scales AP ammo and high-tier ordnance to your solo PMC level (or active FIKA squad average) on level-scaled presets. Switch `"preset"` to `"Classic"` anytime for Jehree's flat `v3.2.1` weights.
- Leaves keycards, keys, containers, and gun racks alone. Mixed spots keep their full share of non-ammo barter and med loot, and generated packs sell to traders without cluttering the Flea Market (loose rounds still trade normally).
- Adds a Server Information Center (SIC) web UI at `/loose-brass` on SPT 5.0 (plus raw JSON under `/configs` -> Mods) to switch presets, toggle ordnance or level scaling, tune caliber and map multipliers, and search items by name or ID. Most edits apply live on your next raid, save minimal diffs to `config.user.jsonc` without touching `config.jsonc` comments, warn on startup-only changes or `/configs` drift, and support a confirmed Reset Overrides action.

## Pick a preset

`Balanced` is active out of the box and fits a standard wipe. Switch presets live in SPT's Server Information Center (`/loose-brass` on SPT 5.0), or change `"preset"` in `config.user.jsonc` (or `config.jsonc`) and restart the server:

| Preset | Base Spawn Mult | Level Scaling | Curve (min / full / max) | Feel |
| :--- | :---: | :---: | :---: | :--- |
| `Classic` | 1.0x | Off *(opt-in)* | Static *(1 / 24 / 42 if on)* | Jehree's `v3.2.1` flat weights (set `enableLevelScaling: true` to add progression) |
| `Hardcore` | 0.75x | On | 1 / 30 / 48 | Scarcer packs, tighter early AP limits, slower late-wipe ramp |
| **`Balanced`** *(default)* | 1.0x | On | 1 / 24 / 42 | Early flesh and mid-tier ammo that opens into late-wipe AP |
| `Abundant` | 1.4x | On | 1 / 18 / 36 | More frequent packs with higher AP and ordnance odds |
| `Custom` | Custom | Custom | Configurable | Full control via the `custom` block in `config.jsonc` |

## Install

1. Stop your SPT server.
2. Extract `LooseBrass-2.0.0.zip` into your SPT root folder (the folder with `EscapeFromTarkov.exe` and `SPT_Runtime/`) so the mod lands at `SPT_Runtime/user/mods/LooseBrass/`.
3. Check that all 7 files (`LooseBrass.dll`, `LICENSE.txt`, `config.jsonc`, `data/ammo_catalog.jsonc`, `schemas/config.schema.json`, `schemas/config.user.schema.json`, and `schemas/ammo_catalog.schema.json`) are in that folder.
4. Start the server and look for `[LooseBrass] Ready v2.0.0 (...)` in the console (it prints active box/ordnance counts and any non-default overrides).

> [!WARNING]
> **Upgrading from legacy BOOBS?** Loose Brass uses its own standalone GUID (`com.terribleturtle.loose-brass`) and freshly minted deterministic item IDs. Remove any old `SPT_Runtime/user/mods/BOOBS/` folder (and open or sell legacy BOOBS packs in your stash) before installing Loose Brass mid-wipe.

> [!NOTE]
> **FIKA Co-op:** Install on the SPT server host only. Clients and Headless machines don't need Loose Brass.

## Tweaking config (Web UI or `config.user.jsonc`)

Use SPT's Server Information Center (`/loose-brass`, or `/configs` -> Mods for raw JSON and Section 5 `custom` tables) to edit settings live without restarting for most changes. Mod updates overwrite `config.jsonc`; personal overrides live in `config.user.jsonc`, which updates never touch. For manual edits, remove the leading `//` on any line in `config.user.jsonc` and restart the server:

```jsonc
{
  "$schema": "./schemas/config.user.schema.json",
  "preset": "Balanced",
  "spawnChanceMultiplier": 1.15,

  // Optional: also replace loose single-round spawnpoints (default: false)
  "includeLooseAmmoSpawnpoints": false,

  // Optional per-map multipliers ("factory" covers day + night + event; "labs" covers dark + event; set a key to null to clear a base entry)
  "mapMultipliers": {
    "factory": 1.1,
    "reserve": 1.25,
    "streets": 0.9
  },

  // Optional caliber or category multipliers ("UGL" = 40mm UGL shells; "12x70"/"20x70"/"23x75" = shotgun shells)
  "caliberMultipliers": {
    "5_45x39": 1.2,
    "Grenades": 0.75
  },

  // Optional per-item multipliers, exclusions, or explicit opt-ins (24-hex item ID for a bullet, ordnance/flare, or Loose Brass box)
  "itemMultipliers": {},
  "excludedItems": [],
  "includedItems": []
}
```

- Quick toggles (`enabled`, `enableGrenades`, `enableUglShells`, `enableFlares`, `enableAutoDiscovery`, and `debugLogs`) sit at the top of `config.jsonc` and apply on every preset.
- In `mapMultipliers`, `"factory"` covers day, night, and event Factory unless you set `"factory_day"`, `"factory_night"`, or `"factory_event"`, and `"laboratory"` (or `"labs"`) covers `"laboratory_dark"` and `"laboratory_event"` unless overridden. All 18 raid map slugs (tutorial `sandbox_start` is skipped) and 31 caliber/category keys (`"UGL"` for 40mm shells; `"12x70"`, `"20x70"`, and `"23x75"` for shotguns) are listed inside `config.jsonc`.
- Pass 24-hex item IDs from `data/ammo_catalog.jsonc` or the [SPT Item Finder](https://db.sp-tarkov.com/) in `itemMultipliers`, `excludedItems`, or `includedItems` (`excludedItems` wins if both are set). Entries in `spawnpointItemBlacklist` inside `config.user.jsonc` append onto the 4 built-in keycard, key, and container protections (`null` clears the list).
- A typo or wrong value type falls back only for that field and prints a `"did you mean"` hint in the console instead of throwing out the rest of your settings. Broken JSON leaves both files untouched on disk and falls back to defaults. Editors like VS Code read `schemas/` for autocomplete and hover tooltips.

## Mod compatibility

- Tested alongside `SVM`, `Lots of Loot Redux`, `Custom Loot Pool`, `Ultimate Loot Editor`, and `Live Flea Prices`.
- Picks up playable ammo and ordnance from packs like `WTT-CommonLib`, `Lots of Ammo`, `Make Shotguns Great Again`, `WTT-Legends`, `9x39 Pack`, `CSGas`, `AmmoStats`, and `Lotus` (including rounds whose weapon filters are wired at `PostLoad`), and runs cleanly with `SPT-MapVariants`.
- Tested with `SAIN`, `QuestingBots`, `LootingBots`, `MoreBotsAPI`, `ProgressiveBotSystem`, `HardcoreLoot`, and `P.L.A.T.E.`. When a realism or ballistics mod changes bullet stats, Loose Brass re-tiers affected rounds automatically (except on `Classic`, which keeps static tiers).
- Scales FIKA co-op loot to your active human PMC squad average and ignores Headless host profiles.
- Set `"enabled": false` mid-wipe to stop all loot changes (or `"enableAutoDiscovery": false` to stop spawning uncurated modded ammo) while keeping existing stash packs working.

<details>
<summary>Technical compatibility notes (FIKA squad timing, loose containers, and ballistics)</summary>

- On P2P-hosted FIKA sessions, Raid 1 scales to the host's PMC level because FIKA generates initial map loot when the lobby is created before guests join. Subsequent map transits average the full joined human squad. Headless-hosted Raid 1 falls back to logged-in human sessions rather than the level-1 Headless profile.
- Loose Brass only edits world loose-loot spawnpoints. Mods that populate loose backpacks or ammo cases from the global item database (such as `Lots of Loot Redux`) can still roll filled Loose Brass packs naturally while generated packs stay excluded from the Flea Market.
- A second discovery pass runs right before profile load (pre-registering dormant save-safe pack templates for priced modded ammo), then promotes weapon-wired rounds and refreshes stat tiers at `PostLoad + 100,000` (`1,100,000`) after frameworks like `WTT-CommonLib` and ballistics overhauls like `P.L.A.T.E.` finish editing filters and bullet stats. Rounds with no compatible gun installed stay dormant and never spawn.

</details>

## How this is built

AI writes the code; I handle the design, testing, and maintenance.

## Credits, license, and deeper docs

- Jehree: original creator of BOOBS (SPT 3.11 and 4.0), 173-pack base catalog, and `Classic` preset weights.
- TerribleTurtle: standalone Loose Brass continuation for SPT 4.1 & 5.0 (`.NET 10`), 13 new SPT 5.0 ammo packs, Server Information Center web UI, modded ammo auto-discovery, and level-scaling presets.

Licensed under MIT. See [LICENSE.txt](LICENSE.txt).

- [How It Works & Math Reference](docs/how-it-works.md): preset matrix, box and ordnance weight math, mixed-spot probability table, modded ammo discovery rules, and FIKA level tracking.
- [Building, Testing & Releasing](CONTRIBUTING.md): `.NET 10` build and test commands, live `SPT_Data` parity checks, and release automation.
- [Report a Bug](https://github.com/TerribleTurtle/loose-brass/issues/new?template=bug_report.yml): open an issue with your SPT version, active preset, and `[LooseBrass]` server console log.
