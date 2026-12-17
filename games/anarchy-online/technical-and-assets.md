# Anarchy Online — Technical and Assets

> Reviewed 2026-12-17. Steam lists Windows requirements; no proprietary binaries, game files, or extracted assets are preserved.

## Official/store technical disclosures

The Steam listing identifies:

- Base app 396280
- 27 June 2001 release date
- Windows PC
- Free to Play
- MMO, multi-player, single-player tags
- in-app purchases and Family Sharing
- Funcom Anarchy Online account requirement
- English interface/full audio/subtitles
- third-party EULA

The Steam requirements section was not fully reproduced in this baseline. Full minimum/recommended CPU, GPU, memory, storage, API, and OS fields should be rechecked directly before implementation or porting decisions.

## Patch/build and expansion status

No universal current engine/build identifier was verified from a first-party page. Official launcher updates and patch notices remain the best source for live build changes. A 2026 first-party copyright/contact page and a 2017 membership matrix do not prove a 2026 parity or balance state.

## Asset preservation

The `assets/manifest.json` record contains:

- original URL
- local path
- SHA-256
- byte count
- content type
- source Markdown file
- download timestamp

Preserved assets:

- official Funcom logo
- official Funcom homepage gameplay image
- official Steam header

No game executable, client, database export, proprietary item catalog, patch package, or extracted 3-D/sound/video content is included.

## Save/config/log locations

- Not verified from official documentation.
- Account, chat, add-ons, settings, screenshots, logs, and cache locations vary by launcher/version.
- Do not present a Windows registry, AppData, Documents, or install path as confirmed until official support or a local instrumented test establishes it.

## Implementation technology

This profile does not infer engine, renderer, server, protocol, or file format from appearance or age. Any external implementation must be based on a public API or an original engine, not reverse-engineered proprietary client data.

## Performance and accessibility

No current independent benchmark or complete accessibility statement was verified. Steam language/audio fields and account disclosures are not an accessibility certification.

Before a production implementation:

- record minimum/recommended OS, CPU, GPU, memory, storage, API, resolution, and network rate;
- define low/medium/high presets and benchmark maps;
- support remapping, text scaling, subtitles, color-independent objective markers, hold/toggle alternatives, UI contrast, reduced motion, and controller support;
- test chat, terminal, implant, inventory, trade, missions, and group UI with keyboard-only input;
- avoid assuming old Windows support equals current patch compatibility.
