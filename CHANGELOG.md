# Changelog

Standalone continuation built with permission on Jehree's MIT-licensed BOOBS (`v3.2.1` for SPT 4.0).

## [2.0.0]

> **SPT `5.0.x` (`.NET 10`) · Server-Only *(FIKA Host Only)* · Standalone Forge Launch**
> Extract `LooseBrass-2.0.0.zip` into your SPT root folder so the mod sits at `SPT_Runtime/user/mods/LooseBrass/`.
> **On SPT `4.1.x`?** Download [`1.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/1.0.0). **On SPT `4.0`?** Stay on Jehree's [`v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs).

Initial standalone **Loose Brass** release for SPT `5.0.x` (`.NET 10`), featuring 186 curated ammo packs with fresh deterministic IDs, modded ammo auto-discovery, PMC level-scaling presets, and a built-in Server Information Center web configuration UI.

### Highlights
- **Standalone identity & fresh deterministic IDs:** Published under `com.terribleturtle.loose-brass` ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)) with freshly minted SHA-256 24-hex item IDs (`com.terribleturtle.loose-brass:ammobox:v1:`) shared identically across all 173 common boxes between `1.0.0` (SPT 4.1) and `2.0.0` (SPT 5.0), plus 13 new SPT 5.0 ammo packs (186 curated packs total across 28 calibers) and 32 curated ordnance & flare items (including `V40`, `M8230` CS gas, and `ROP-30` / `RSP-30` handheld flares).
- **Built-in Server Information Center web UI (`/loose-brass`) & live reload:** Appears automatically in SPT 5.0's web dashboard across three tabs (**General & Rules**, **Calibers & Maps**, and **Item Overrides**) and registers under `/configs` → **Mods** for raw JSON and Section 5 `custom` tables. Writes minimal diffs to `config.user.jsonc` while keeping `config.jsonc` comments untouched, applies most changes live on your next raid, detects `/configs` drift, warns on startup-only changes, and provides a confirmed **Reset Overrides** action.
- **18 SPT 5.0 raid maps:** Full support for `factory_event`, `icebreaker`, `laboratory_dark`, `laboratory_event`, and `terminal` (skipping the `sandbox_start` tutorial), with overarching `"factory"` and `"laboratory"`/`"labs"` map multiplier inheritance and PascalCase `LocationTable` normalization.
- **Five presets & solo/FIKA progression:** `Balanced` (default), `Classic` (Jehree's `v3.2.1` flat weights, with opt-in level scaling), `Hardcore`, `Abundant`, and `Custom`. Scales AP rounds and high-tier ordnance to your solo PMC or active FIKA human squad average while ignoring FIKA Headless profiles.
- **Automatic modded ammo support & save-file safety:** Auto-discovers playable modded ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares (including `PostLoad` weapon-filter wiring and ballistics re-tiering), skips shrapnel, airsoft BBs, seasonal/Halloween event variants, and unfireable items, inherits matching vanilla box models/grid sizes across all client locales, excludes custom packs from the Flea Market while keeping them trader-sellable, protects keycards/keys/containers/gun racks and mixed-spot non-ammo shares, and keeps templates registered even when disabled.

### Upgrading from legacy BOOBS
- Remove any old `SPT_Runtime/user/mods/BOOBS/` folder and unpack or sell legacy BOOBS packs in your stash before installing Loose Brass mid-wipe (Loose Brass uses separate item IDs so it never collides with legacy BOOBS profiles).

## [1.0.0]

> **SPT `4.1.x` (`.NET 10`) · Server-Only *(FIKA Host Only)* · Standalone SPT 4.1 Release**
> Extract `LooseBrass-1.0.0.zip` into your SPT root folder so the mod sits at `SPT_Runtime/user/mods/LooseBrass/`.
> **On SPT `5.0.x`?** Download [`2.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/2.0.0). **On SPT `4.0`?** Stay on Jehree's [`v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs).

Initial standalone **Loose Brass** release for SPT `4.1.x` (`.NET 10`).

### Highlights
- **Standalone identity & shared deterministic IDs:** Published under `com.terribleturtle.loose-brass` ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)) with 173 curated ammo packs across 25 calibers (using deterministic IDs shared bit-for-bit with `2.0.0` for SPT 5.0) and 31 curated ordnance & flare items.
- **Five presets & solo/FIKA progression:** `Balanced` (default), `Classic` (Jehree's `v3.2.1` flat weights, with opt-in level scaling), `Hardcore`, `Abundant`, and `Custom`.
- **Automatic modded ammo support & save-file safety:** Auto-discovers playable modded ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares with `PostLoad` ballistics re-tiering, vanilla box model inheritance across all client locales, Flea exclusion with trader sellability, root-only gun-rack protection, mixed-spot non-ammo preservation, comment-preserving `config.user.jsonc` overrides with Draft 2020-12 JSON Schemas, and save-safe template registration even when disabled.
