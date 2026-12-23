# Changelog

Standalone continuation built with permission on Jehree's MIT-licensed BOOBS (`v3.2.1` for SPT 4.0).

## [1.0.0]

> **SPT `4.1.x` (`.NET 10`) · Server-Only *(FIKA Host Only)* · Standalone SPT 4.1 Release**
> Extract `LooseBrass-1.0.0.zip` into your SPT root folder so the mod sits at `SPT_Runtime/user/mods/LooseBrass/`.
> **On SPT `5.0.x`?** Download [`2.0.0`](https://github.com/TerribleTurtle/loose-brass/releases/tag/2.0.0). **On SPT `4.0`?** Stay on Jehree's [`v3.2.1`](https://sp-mod.com/mod/981/balanced-overhaul-of-bullet-spawns-boobs).

Initial standalone **Loose Brass** release for SPT `4.1.x` (`.NET 10`), featuring 173 curated ammo packs with fresh deterministic IDs, modded ammo auto-discovery, and PMC level-scaling presets.

### Highlights
- **Standalone identity & shared deterministic IDs:** Published under `com.terribleturtle.loose-brass` ([Forge #3686](https://sp-mod.com/mod/3686/loose-brass)) with freshly minted SHA-256 24-hex item IDs (`com.terribleturtle.loose-brass:ammobox:v1:`) shared bit-for-bit across all 173 curated ammo packs with `2.0.0` (SPT 5.0), plus 31 curated ordnance & flare items across 25 calibers.
- **Five presets & solo/FIKA progression:** `Balanced` (default), `Classic` (Jehree's `v3.2.1` flat weights, with opt-in level scaling), `Hardcore`, `Abundant`, and `Custom`. Scales AP rounds and high-tier ordnance to your solo PMC or active FIKA human squad average while ignoring FIKA Headless profiles.
- **Automatic modded ammo support & save-file safety:** Auto-discovers playable modded ammo, shotgun shells, grenades, 40mm UGL shells, and signal flares (including `PostLoad` weapon-filter wiring and ballistics re-tiering), skips shrapnel, airsoft BBs, and unfireable items, inherits matching vanilla box models/grid sizes across all client locales, excludes custom packs from the Flea Market while keeping them trader-sellable, protects keycards/keys/containers/gun racks and mixed-spot non-ammo shares, writes comment-preserving `config.user.jsonc` overrides with Draft 2020-12 JSON Schemas, and keeps templates registered even when disabled.

### Upgrading from legacy BOOBS
- Remove any old `SPT_Runtime/user/mods/BOOBS/` folder and unpack or sell legacy BOOBS packs in your stash before installing Loose Brass mid-wipe (Loose Brass uses separate item IDs so it never collides with legacy BOOBS profiles).
