# Special Research Project: HD-2D Overhaul Research

> Filed: 2026-12-19  
> Status: Complete — ready for handoff to separate HD-2D game codebase  
> Companion Dossiers: 8 sourced benchmark folders under [`../../games/`](../../games/)

## Start Here

- **[Gemini-Helium Handoff & Phased Integration Plan](GEMINI-HELIUM-HD2D-OVERHAUL-HANDOFF.md)** — Complete summary, verified gotchas, 7-phase integration plan, exact bundle manifest, and starter prompt for the receiving Gemini-Helium instance.
- **[HD-2D Master Research & Architecture Blueprint](hd2d-pokemon-research-and-architecture.md)** — Original Three.js + PixiJS v8 dual-pass architecture doc, scratchpad log, and completed research track index.

## Engineering Guides (`01`–`10`)

1. [01 — Tiled JSON to 3D Map Loader](01-tiled-json-to-3d-map-loader.md)
2. [02 — Sprite Sheet Animation & Facing](02-sprite-sheet-animation-and-facing.md)
3. [03 — Post-Processing: Tilt-Shift DoF & Bloom](03-post-processing-tiltshift-dof-and-bloom.md)
4. [04 — Adaptive Audio & Polyphony Throttling](04-adaptive-audio-and-polyphony-throttling.md)
5. [05 — HD-2D Camera Choreography & Battle Transitions](05-hd2d-camera-choreography-and-battle-transitions.md)
6. [06 — Spatial Partitioning & Fixed-Timestep Simulation](06-spatial-partitioning-and-fixed-timestep-sim.md)
7. [07 — Enemy AI, Swarm Steering & Boss Telegraphs](07-enemy-ai-swarm-steering-and-boss-telegraphs.md)
8. [08 — Palette LUTs & Unified Day/Night Lighting Spec](08-palette-luts-and-day-night-lighting-spec.md)
9. [09 — Pixel-Art UI, HUD & Dialog Architecture (PixiJS v8)](09-pixel-ui-hud-and-dialog-architecture.md)
10. [10 — Save Migrations, Checksums & Headless Fuzz Testing](10-save-migrations-checksums-and-fuzz-testing.md)

## Linked Benchmark Game Dossiers (`../../games/`)

- [Octopath Traveler II](../../games/octopath-traveler-ii/README.md) — Canonical HD-2D lighting, Day/Night toggle, camera swings, BP/Break/Latent Power
- [Sea of Stars](../../games/sea-of-stars/README.md) — Crisp dynamic sun lighting, in-place battles, Timed Hits, Locks, Live Mana
- [Vampire Survivors](../../games/vampire-survivors/README.md) — Wave pacing, 6+6 evolutions, [Arcanas & stage wave tables](../../games/vampire-survivors/wave-and-arcana-tables.md), v1.14/v1.15 co-op
- [Halls of Torment](../../games/halls-of-torment/README.md) — Restrained dark-fantasy contrast, manual aim toggle, Vault meta-progression
- [Brotato](../../games/brotato/README.md) — Compact 20–90 s wave breathers, inter-wave lock/merge shop, verified stat formulas
- [Pokémon Red](../../games/pokemon-red/README.md) — Route progression, trainer LoS, [Kanto encounter tables](../../games/pokemon-red/kanto-encounter-tables.md)
- [Pokémon Blue](../../games/pokemon-blue/README.md) — Paired version exclusives, trade evolutions, JP vs. International lineage
- [Fortnite](../../games/fortnite/README.md) — Biome lighting presets, storm curves, spatial danger cues, storm vignette

*(All source games remain filed under `games/<slug>/` per the master catalog structure; this folder organizes the special HD-2D engineering guides and handoff docs cleanly out of the repository root.)*
