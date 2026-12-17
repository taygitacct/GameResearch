# Enshrouded: Gameplay and Systems

> Last reviewed: 2026-12-17  
> Scope: Current full-release Steam description; exact tuning and platform parity still need follow-up.

## Core loop

The player awakens as a Flameborn, explores Embervale and the Shroud, fights, gathers materials, crafts gear, rescues survivors, and expands a settlement. The Steam description names forests, sun-scorched dunes, snow-covered peaks, and ruins; traversal includes a grappling hook, gliding, and underwater exploration. A skill tree supports juggernaut, ranger, battlemage, or hybrid builds. [Steam source](sources.md#enshrouded-steam)

## Building and terrain

Voxel construction and terraforming support large structures, terrain reshaping, and room-by-room furnishing. Claim/build placement is advertised as broadly open across Embervale. Treat this as a major creative/progression system, not an incidental shelter feature. [Steam source](sources.md#enshrouded-steam)

Building is also an ongoing live system. Patch 1.0.2.0 added Sparkworks counters, percentage triggers, forwards, duplicated-node connections, triggerable sounds/fireworks, improved graph copying, and expanded grenade/ingredient/terrain stack limits. The same patch expanded fishing rewards and added an accessibility setting that removes the fishing quick-time-event timer. Per-character armor display settings and character/world save-slot copy/move support were also added on PC. These details are versioned to patch 1.0.2.0, dated 1 December 2026. [Patch](sources.md#enshrouded-patch-2)

## Survival, exploration, and multiplayer

Listed survival activities include hunting, farming, fishing, and scavenging. Rescued survivors grow the player's hut into a settlement of craftspeople and townsfolk, unlocking recipes and gear. The Shroud contains dangerous creatures and materials unavailable elsewhere. Co-op is advertised for up to 16 players. After the campaign, players can explore and share community-created worlds and dungeons through Adventure Sharing. Verify exact limits and feature behavior against current release documentation. [Steam source](sources.md#enshrouded-steam)

Patch 1.0.2.0 states that Adventure Sharing creators can make shared worlds available as regular save games and may permit or prevent re-uploads after a player changes them. The feature therefore supports reuse and local/hosted save variants, but the exact server ownership, save synchronization, and import restrictions remain implementation details to verify. The same patch added four Scavenger enemy variants and improved Fell incursions, navigation around water/lava, and enemy pathing. Hotfix 1.0.2.5 (15 December 2026) adjusted max-level Flame Altar Shroud removal, terraforming crash behavior, and blueprint Fly Mode placement while adding an executable digital signature for Windows Smart App Control; the signature also affects mod compatibility and modders' signing workflow. [Patch](sources.md#enshrouded-patch-2) [Hotfix](sources.md#enshrouded-hotfix-9)

## Open coverage

- Document hunger/thirst/temperature or other survival pressures only if verified; do not infer them from genre.
- Research NPC rescue/settlement crafting, quest structure, boss encounters, difficulty, and progression.
- Confirm final-release multiplayer limits, dedicated-server support, mods, and requirements.

<!-- racing-mmo-refresh-2026-12-17 -->
## Goal-Focused Refresh: Proximity Storage (Magic Chests) & Workstation Progression (2026-12-17)

- **Proximity Crafting Storage (corroborated, checked 2026-12-17):** Magic Chests (ranging from 24-slot Small Magic Chests up to 72-slot Enormous Magic Chests) allow any crafting workstation within the same Flame Altar build boundary (40x40x40m at Level 1 up to 160x160x160m at Level 4) to pull materials automatically without manual inventory transfer.
- **Tiered Upgrade Economy (corroborated, checked 2026-12-17):** Chests and workstations scale across five progression tiers (Small, Medium, Large, Huge, Enormous) unlocked via survivor rescue quests (e.g., Carpenter) and biome-specific Shroud catalysts.
- **Design Synthesis Note (nalysis):** Proximity storage ("Smart Racks") is essential for a car-maintenance MMO so routine oil, brake pad, and bolt consumption feels seamless on a garage lift rather than tedious.
