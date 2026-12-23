# Changelog

Standalone continuation built with permission on Jehree's MIT-licensed BOOBS (`v3.2.1` for SPT 4.0).

## [2.0.0]

> SPT `5.0.x` (`.NET 10`) · Server-Only *(FIKA Host Only)* · Standalone Forge Launch
> Extract `LooseBrass-2.0.0.zip` into your SPT root folder so the mod sits at `SPT_Runtime/user/mods/LooseBrass/`.
> On SPT `4.1.x`? Download [`1.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/1.0.0). On SPT `4.0`? Stay on Jehree's [`v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs).

### Upgrading from legacy BOOBS
- Remove any old `SPT_Runtime/user/mods/BOOBS/` folder and open or sell legacy BOOBS packs in your stash before installing Loose Brass mid-wipe. Loose Brass uses its own GUID (`com.terribleturtle.loose-brass`) and separate item IDs so it won't collide with legacy profiles.

### Highlights
- Publishes under `com.terribleturtle.loose-brass` ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)) with deterministic SHA-256 24-hex item IDs (`com.terribleturtle.loose-brass:ammobox:v1:`) shared identically across all 173 common boxes with `1.0.0` (SPT 4.1).
- Ships 186 curated ammo packs across 28 calibers (173 shared + 13 SPT 5.0 packs) and 32 curated ordnance & flare items, including `V40`, `M8230` CS gas, and `ROP-30` / `RSP-30` handheld flares.
- Adds a Server Information Center web UI (`/loose-brass`) with three tabs (General & Rules, Calibers & Maps, Item Overrides) plus raw JSON editing under `/configs` -> Mods. Writes minimal diffs to `config.user.jsonc` without touching `config.jsonc` comments, applies most edits live on the next raid, detects `/configs` drift, warns on startup-only changes, and includes a confirmed Reset Overrides action.
- Covers all 18 SPT 5.0 raid maps, including `factory_event`, `icebreaker`, `laboratory_dark`, `laboratory_event`, and `terminal` (skipping `sandbox_start`), with `"factory"` and `"laboratory"`/`"labs"` map multiplier fallbacks and PascalCase `LocationTable` normalization.
- Includes five presets (`Balanced` default, `Classic` with Jehree's `v3.2.1` flat weights and opt-in level scaling, `Hardcore`, `Abundant`, and `Custom`) scaled to your solo PMC or active FIKA human squad average while ignoring Headless profiles.
- Auto-discovers playable modded ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares (including `PostLoad` weapon-filter wiring and ballistics re-tiering) while skipping shrapnel, airsoft BBs, seasonal/Halloween event variants, and unfireable items.
- Inherits matching vanilla box models and grid sizes across all client locales, excludes custom packs from the Flea Market while keeping them trader-sellable, protects keycards, keys, containers, gun racks, and mixed-spot non-ammo shares, and keeps templates registered when disabled.

## [1.0.0]

> SPT `4.1.x` (`.NET 10`) · Server-Only *(FIKA Host Only)* · Standalone SPT 4.1 Release
> Extract `LooseBrass-1.0.0.zip` into your SPT root folder so the mod sits at `SPT_Runtime/user/mods/LooseBrass/`.
> On SPT `5.0.x`? Download [`2.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/2.0.0). On SPT `4.0`? Stay on Jehree's [`v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs).

### Highlights
- Publishes under `com.terribleturtle.loose-brass` ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)) with 173 curated ammo packs across 25 calibers (using deterministic IDs shared bit-for-bit with `2.0.0` for SPT 5.0) and 31 curated ordnance & flare items.
- Includes five presets (`Balanced` default, `Classic` with Jehree's `v3.2.1` flat weights and opt-in level scaling, `Hardcore`, `Abundant`, and `Custom`) scaled to your solo PMC or active FIKA human squad average while ignoring Headless profiles.
- Auto-discovers playable modded ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares with `PostLoad` weapon-filter wiring and ballistics re-tiering, while skipping shrapnel, airsoft BBs, and unfireable items.
- Inherits matching vanilla box models across all client locales, excludes custom packs from the Flea Market while keeping them trader-sellable, protects keycards, keys, containers, gun racks, and mixed-spot non-ammo shares, writes comment-preserving `config.user.jsonc` overrides with Draft 2020-12 JSON Schemas, and keeps templates registered when disabled.
- Upgrading from legacy BOOBS: remove any old `SPT_Runtime/user/mods/BOOBS/` folder and open or sell legacy BOOBS packs in your stash before installing mid-wipe.
