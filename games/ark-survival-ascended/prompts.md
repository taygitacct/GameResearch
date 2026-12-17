# ARK: Survival Ascended — Original Implementation Prompt Dossier

## Purpose

Use this dossier as a neutral implementation brief for an original prehistoric-survival sandbox. It derives feature goals from the sourced profile, but every design decision must become an original, non-replicative game. Do not copy creatures, character designs, maps, names, logos, UI layouts, or protected locations.

## 1. Global guardrail

- Produce a separate work, not a remake or content clone.
- Invent creature silhouettes, species ecology, avatar identities, tribal organizations, settlements, maps, branding, and prop taxonomy.
- No named creature, map, character, logo, promotional image, or exact composition may be reproduced.
- Separate **confirmed baseline facts**, **marketing claims**, and **unresolved items** in code comments, documentation, and test labels.
- Preserve version, map, server, DLC, mode, and platform qualifiers.
- Do not present store population figures or roadmap milestones as universal rules.
- Do not extract or redistribute proprietary files. Use only lawful first-party links in the research.

## 2. Identity

- **Genre:** open-world prehistoric survival sandbox with tribes, taming, breeding, crafting, construction, exploration, and combat.
- **Editorial direction:** a remade-feeling-quality survival world, but not an adaptation or replacement of any published franchise.
- **Player role:** a customizable, nameless survivor.
- **Lifecycle status:** storefront is still labeled Early Access on the 2026-12-17 baseline; Steam gives a 25 October 2023 release date. Windows, Xbox Series X/S, and PS5 metadata has conflicting month/day launch records; retain those conflicts.
- **Engine disclosure:** Steam identifies Unreal Engine 5. This is a publisher claim, not a reason to infer unavailable project settings.
- **Platforms:** PC, Xbox Series X/S, and PS5 records exist. Exact parity is unresolved.

## 3. Original art and UI style

- Favor readable prehistoric scale: dense biome layers, sunlit scale landmarks, soft atmospheric depth, weathered stone and timber, improvised fabric, and biologically varied creatures.
- Create wholly invented anatomy and ecology; species may suggest broad size categories but must not closely imitate recognizable protected fauna or franchise designs.
- UI: rugged field-journal and marker-language visual vocabulary, high legibility over foliage, distinct health/stamina/hunger, tribe, map, crafting, mount, and command panels.
- Prioritize icon distinction for color-blind and fast-glance use.
- Art and UI must distinguish local world objects from network/team information.

## 4. Theme

- **Core theme:** ascend from exposed individual survivor to a cooperative steward of a living, dangerous territory.
- Combine wonder and hardship: rare discoveries, hostile weather, scarce resources, territorial creatures, and improvised belonging.
- Encounters should support multiple solutions: avoidance, observation, trap design, capture, mounted mobility, or tribal combat.

## 5. Itemization

Build from original categories:

- Tools: gathering, skinning, repair, medicine, construction, taming aids.
- Weapons: primitive ranged and melee, firearm-like late tiers, craftable ammunition, and creature-mounted options.
- Resources: fibers, timber, mineral, hide, bone, plant, fuel, and water.
- Structures: camp, storage, workstations, shelters, defenses, gates, raised routes, and automated utility nodes.
- Creature gear: saddle, carry capacity, work harness, inventory, and role-specific utility.
- Consumables: food, antidotes, stamina, hydration, healing, and temporary environmental resistance.
- Tiers must be server-configurable and never assume a specific official formula.

## 6. Gameplay modes

Implement selectable templates rather than guaranteed-world rules:

- Single-player
- Co-op
- PvE server
- PvP server
- LAN/split-screen where supported
- Private/configurable server
- Cross-platform session only when both connected platforms and host policies confirm support

The PS5 Store advertises up to 70 online players and 1-2 local players. It is a platform-store capability figure, not a universal player cap. PC, Xbox, private, official, PvE, and PvP limits remain separate configuration fields.

## 7. Gameplay loop

1. Spawn with minimal gear.
2. Gather water and shelter materials.
3. Craft a basic tool and learn local hazards.
4. Map safe routes and resource nodes.
5. Tame or befriend an appropriate creature.
6. Expand storage, craft stations, mounted mobility, and defensive structures.
7. Join a tribe or maintain a solo base.
8. Hunt rarer creatures, explore map regions, and unlock progression gates.
9. Breed or develop creature lineages, fight for resources, and defend territory.
10. Extract, migrate, or prepare for the next server/map cycle according to mode settings.

Server wipes, map transfer, and DLC availability are not to be inferred until confirmed.

## 8. Combat, survival, and automation mechanics

- Use stamina, health, hydration, nourishment, exposure, oxygen/locomotion, and fall/injury variables only with explicit tunable defaults.
- Separate melee damage, ranged damage, armor, creature resistances, status effects, and hit zones.
- Taming: establish a transparent mini-game or affinity system, feeding, confinement, escape risk, and creature-specific prerequisites.
- Creature behavior: need states, territoriality, flock/herd roles, mounts, escorts, harvesting, and combat classes.
- Breeding and lineage: parameterize parent inheritance, imprinting, maturation, gestation, mutation, food use, and server limits. Do not publish undocumented exact formulas.
- Structures: collision, decay, claim ownership, support, repair, raid resistance, and tribe permissions.
- Automation: server-authoritative work assignments, station recipes, storage routing, fuel, maintenance, and no duplicate crafting.

## 9. Progression and economy

- Player progression: survival levels, attribute points, recipe unlocks, tribal ranks, and quality tiers.
- Creature progression: trust/taming, maturation, attributes, genetics, and training.
- Economy: native resources, exchange ratios, player trade, tribe logistics, server merchants, and DLC/edition-only items clearly tagged.
- Decouple cosmetic rewards from required stats.
- Paid map, content, and expansion availability must be tagged by build and platform.

## 10. Multiplayer

- Authoritative server with client prediction for movement and actions.
- Tribe identity, member permissions, ownership, attack/defend rules, diplomacy, invitations, and logs.
- PvP, PvE, LAN, and private configuration must use explicit server policies.
- Cross-platform and transfer rules are feature gates, not assumptions.
- Server browser data must expose mode, region, player count, settings, wipes, and DLC dependencies.
- Persist owner IDs, tribe IDs, creature IDs, structure IDs, inventories, and taming state.

## 11. Naming

- Naming system for: player avatars, tribes, creature species, variants, individual creatures, bases, maps, and server instances.
- Validate length, allowed characters, uniqueness scope, moderation, and profile privacy.
- Do not use known franchise names or protected species names in shipped assets or copy.

## 12. Physics

- Support character collision, ragdolls for feedback only, mounted locomotion, creature weight, carried load, structure stability, buoyancy, climbing, falling, and deterministic projectile hits.
- Use server reconciliation and tolerances for severe lag.
- Perform spatial partitioning for creature AI and structures.
- Guard against destructible-resource, taming, and inventory duplication exploits.

## 13. Controls

- PC: configurable keyboard/mouse.
- Console: full remapping where platform certification allows.
- Gamepad, split-screen, context prompts, radial menus, and accessible text scaling.
- Minimum gameplay: gather, fight, tame, mount, open journal/map, build, craft, tribe manage, emote, and interact.
- Maintain separate cursor and camera settings for menus and third-person combat.

## 14. Camera

- Third-person default; alternate first-person where the mode permits.
- Creature and structure scale require camera FOV, collision, zoom, and occlusion rules.
- Use shoulder/cinematic mounts, death/interaction camera, and builder preview.
- No cinematic camera may compromise inventory or multiplayer ownership feedback.

## 15. Audio

- Invent species, environment, UI, crafting, and combat sound signatures.
- Layered ambience, weather, biome state, creature distance, tribal activity, and combat-direction cues.
- Provide subtitles, volume buses, dynamic mix, non-verbal alerts, and accessible directional indicators.
- Audio must help identify danger and resource state without relying on language.

## 16. Lighting

- Biome-specific day/night, sunrise/sunset, dense foliage, underwater, volcanic, snowy, and fog states.
- Balance creature silhouettes and readable threat shapes.
- Night lighting must support accessibility and server performance.
- Avoid visual nostalgia or exact recreation of a known game's palette.

## 17. Environment and weather

- Implement multiple original biome templates with hydrology, temperature, altitude, flora, shelter, and resource distribution.
- Weather: rain, storms, heat, cold, wind, floods, drought, and ash/dust, where included.
- Trigger encounter, resource, fire, creature migration, and building-damage effects through data.
- Map/DLC and weather availability remain build-specific.

## 18. Persistence

- Save player, tribe, structures, creatures, inventories, crafting queues, world state, map instance, server settings, and DLC dependencies.
- Support atomic transaction and rollback.
- Preserve or expose wipe scope.
- Back up server state and restore corrupt records safely.
- Steam/EOS/cloud/console save behavior must be platform-documented; do not assume cross-save.

## 19. Performance

- Minimum targets: 16 GB RAM, SSD-required 180 GB storage, DX12 baseline, as stated for Windows Steam on the 2026-12-17 profile. These are publisher targets, not independent benchmarks.
- Recommended targets: 32 GB RAM and SSD; DX12.
- Budget CPU cost for creature AI, tribe network state, structure rendering, terrain, and foliage.
- Streaming: levels, instancing, LOD, occlusion, density reduction, and scalable effects.
- Define low/medium/high presets and collect frame-time, crash, memory, and server tick data.

## 20. QA acceptance tests

1. New survivor can hydrate, gather, craft, build, and save in each platform target.
2. Creature capture or taming state survives disconnect, server transfer where enabled, and restart.
3. Breeding, maturation, ownership, inventory, and tribe permissions produce no duplicate IDs or lost resources.
4. PvE/PvP/solo/private server settings change combat and rules correctly.
5. Cross-platform or LAN features reject unsupported combinations clearly.
6. Wipe scope resets only the documented systems.
7. Structure decay, raid protection, permissions, and repair match server settings.
8. Frame-rate and memory remain within the agreed budget under maximum creature/foliage/load scenarios.
9. No protected reference asset or exact named creature/map remains.
10. UI, audio, and controls pass accessibility and localization checks.

## 21. Phased implementation

- **Phase 0 — Content and rules:** data schemas, mode matrix, unresolved-fact register, original creature/biome concepts.
- **Phase 1 — Vertical slice:** one original island-like region, basic survivor, one build craft loop, three creatures, one tame/automation path.
- **Phase 2 — Survival systems:** meters, crafting tiers, structures, tribes, creature behavior, saves.
- **Phase 3 — Combat and progression:** PvE/PvP templates, weapons, levels, breeding, server configuration.
- **Phase 4 — World expansion:** multiple maps/biomes, DLC-like modular packs, mounted travel, weather, ecology.
- **Phase 5 — Multiplayer and hardening:** cross-platform gates, transfer/wipe policy, economy validation, anti-cheat, rollback.
- **Phase 6 — QA and release:** performance matrices, platform certification, accessibility, live patching.

## 22. Source snapshot

Baseline files: `overview.md`, `gameplay-and-systems.md`, `world-and-characters.md`, `art-direction-and-visual-references.md`, `technical-and-assets.md`, and `sources.md`.

This is a 2026-12-17 sourced baseline. It leaves species formulas, map inventory, server rules, platform parity, exact lore, and independent benchmarks unresolved. Update all version-sensitive claims before implementation sign-off.
