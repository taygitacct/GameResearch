# Enshrouded — Original Implementation Prompt Dossier

## Purpose

Create an original fantasy action-survival and voxel-building game from broad researched themes: fog-bound reclamation, customizable hero builds, settlement rescue, crafting, exploration, action combat, terraforming, co-op, and player-shared worlds. Do not copy Enshrouded's Embervale, characters, creature designs, UI, named enemies, buildings, or exact scenes.

## 1. Global guardrail

- Invent all settings, factions, survivor roles, creatures, symbols, and architecture.
- Preserve the 24 January 2024 Early Access, 15 October 2026 Steam full-release listing, and unknown console status as version-specific facts.
- Preserve patch 1.0.2.0 and hotfix 1.0.2.5 when specifying those features; do not generalize them into permanent base behavior.
- The 2027 roadmap is announced, not shipped.
- Community wiki roles are secondary until verified.
- Do not present 16-player co-op or Adventure Sharing as confirmed on every platform.

## 2. Identity

- **Genre:** co-op fantasy action-RPG, survival-crafting, voxel building, and exploration.
- **Player role:** customizable “last hope” survivor with no fixed canonical biography.
- **World:** an original fallen realm divided by a hazardous magical fog and reclaimed through settlement, crafting, and quests.
- **Lifecycle:** Steam currently presents a full release dated 15 October 2026, after Early Access starting 24 January 2024.
- **PC target:** Windows 64-bit, 60 GB store baseline. Minimum 16 GB; recommended 16 GB with SSD.
- **Console parity:** unresolved.

## 3. Original art and UI style

- Use original fantasy architecture mixing stone, timber, ruins, cloth, and local natural materials.
- Fog should have a readable but mysterious identity: luminous edge, particulate, color shift, and danger boundary.
- Combat silhouettes must distinguish weapon archetype, enemy family, class, and elemental state.
- UI: restrained adventuring journal, settlement ledger, voxel builder, Flame/anchor-like safe-zone state, skill tree, inventory, co-op roster, and save/world-sharing controls.
- No exact character costumes or named symbols may be reused.

## 4. Theme

- Reclaiming a broken realm through shelter, rescue, and craft.
- Safe sites become social nodes; danger zones yield rare materials and story.
- Mix exploration wonder with the cost of living inside hostile terrain.
- Players choose a combat identity, but identity remains customizable and not biography-locking.

## 5. Itemization

- Gathering tools, melee weapons, ranged weapons, magic focus, armor, food, medicine, fishing gear, terrain tools, and grappling/traversal equipment.
- Construction: voxels, structural anchors, doors, roofs, stairs, furnishings, counters, triggers, lights, terrain materials, and logic nodes.
- Crafting: stations, recipes, survivor specialties, ingredient tiers, and world-restricted materials.
- Loot should be deterministic at its data source and clearly distinguish gear quality, stat range, cosmetic variant, and durability.
- Build stack, ownership, permissions, and copy/move behavior by patch and character/world scope.

## 6. Gameplay modes

- Solo
- Up to 16-player co-op (store claim, verify network/host behavior)
- Hosted or dedicated session where established
- Campaign/progression world
- Post-campaign exploration
- Adventure Sharing: creator-controlled save sharing, re-upload permission, and local/host save variants

Feature declarations must state build, save ownership, player cap, and content dependencies.

## 7. Gameplay loop

1. Awaken without a fixed biography.
2. Explore a safe edge of the hazardous realm.
3. Gather, hunt, fish, scavenge, or farm.
4. Craft traversal, armor, weapons, and a build anchor.
5. Enter the fog for rare materials and danger.
6. Rescue and unlock settlement specialists.
7. Build a shelter and functional village.
8. Advance skill archetypes and equipment.
9. Follow campaign quests or community worlds.
10. Share, copy, or move worlds according to the current save rules.

## 8. Combat, survival, and automation mechanics

- Build combat from stamina, range, melee/ranged/magic archetypes, dodge/parry/block, enemy states, status effects, abilities, and boss phases.
- Survivor roles unlock recipes and quests; do not implement community-only names until verified.
- Survival is data-driven: document hunger, thirst, temperature, or rest only when first-party evidence or test data establishes them.
- Shroud/fog: containment, exposure, removal, safe anchor radius, resource exclusivity, and danger scaling.
- Voxel terrain: mining, placement, support, terraforming, blueprints, collision, undo/redo, and server ownership.
- Automation: Sparkworks-style logic in an original trigger/graph system for counters, forwards, node duplication, sounds, effects, and doors.
- Fishing and enemy variants must remain patch-gated.
- Hotfix 1.0.2.5 changed Shroud removal, terraforming crash behavior, Fly Mode blueprint placement, and executable signing. Preserve these version notes.

## 9. Progression and economy

- Skill trees: juggernaut/tank, ranger, battlemage, and hybrid patterns can inspire broad archetypes, but names and values must be original.
- Character progression: attribute/skill points, quests, gear tiers, recipes, survivors, and Flame/anchor upgrades.
- Settlement progression: recruit, house, specialize, unlock services, and protect.
- Economy: gathering, station recipes, loot, trade, quest reward, map/world gate, and DLC cosmetic-only items.
- 2027 vanity packs and expansion adventures are announced future scope.

## 10. Multiplayer

- Server authority for voxel changes, survivor state, loot, quests, inventory, and Shroud anchors.
- Support join/host save ownership, 16-player target, session migration, and content/build mismatch messaging.
- Adventure Sharing must define creator rights, re-upload policy, world copy, character copy, and save-slot ownership.
- Steam Cloud and PC save-slot copy/move are feature references, not an assumption for console.
- Patch 1.0.2.0 may support character/world save-slot copy/move on PC; preserve that platform scope.

## 11. Naming

- Separate stable IDs for characters, survivors, world slots, builds, blueprints, creatures, anchors, and servers.
- Display names for player avatars, NPCs, settlements, worlds, blueprints, and Adventure Sharing uploads.
- Validate moderation, uniqueness, and localization.
- Do not use known survivor or faction names unless independently verified.

## 12. Physics

- Voxel collision, break/placement, support, fall, buoyancy, climbing, gliding, grappling, and terrain deformation.
- Character and enemy movement must handle caves, water, lava, roofs, ladders, and large structures.
- Projectiles, melee reach, trigger logic, terrain effects, and damage use server rules.
- Save/undo operations are atomic and no duplicate loot or nodes may appear.
- Patch hotfixes for terraforming crashes and Fly Mode placement require regression testing.

## 13. Controls

- Configurable PC and gamepad controls.
- Context prompts for interact/build/harvest/fishing/share.
- Graph, voxel, and blueprint editors for keyboard/mouse and controllers.
- Build snapping, rotate/flip/mirror, copy, undo/redo, and Fly Mode.
- Accessibility: fishing timer removal, text scaling, remapping, subtitles, color-independent fog states, and reduced motion.

## 14. Camera

- Third-person explorer camera and optional first-person look.
- First-person or orbit build preview for voxel construction.
- Grapple, glide, underwater, mounted, settlement, and cutscene behavior.
- Collision and composition must preserve terrain and teammate visibility.

## 15. Audio

- Invent aural language for safe anchors, fog, weather, settlement, crafting, tools, and monster families.
- Buses for ambience, combat, UI, voice, building, and co-op chat.
- Subtitles and visual cues for shroud, enemy, objective, and quest states.
- Fishing and logic-trigger sounds must be configurable.

## 16. Lighting

- Safe warm habitation against cold or luminous danger.
- Biomes: forest, desert, high snow, ruins, caves, water, lava, and fog.
- Readable voxel shadows, interior fire, beacon, and Shroud edge.
- Balanced high-quality and performance modes.

## 17. Environment and weather

- Create original region types, ecology, altitude, and weather.
- Rain, snow, heat, fog, wind, day/night, and water/lava hazards must affect gameplay only through declared data.
- Patch 1.0.2.0 improved pathing around water/lava; it should inform navigation tests, not add lore.
- Named resident or enemy types require verified biography and visual mapping.

## 18. Persistence

- Character, world, skill, inventory, equipment, survivors, anchors, quests, voxel changes, blueprints, save slots, shared worlds, and host metadata.
- Use atomic transactions for building and sharing.
- Local and Steam Cloud save behavior must be platform-specific.
- Preserve copy/move/import/re-upload and permissions in the data model.
- Windows executable signature changes may affect mod/unsigned content compatibility; surface it as build guidance.

## 19. Performance

- Steam targets: i5-6400/Ryzen 5 1500X, 16 GB, GTX 1060 6 GB/RX580/Arc A380 minimum; i7-8700/Ryzen 7 2700X, 16 GB, RTX2070S/RX6700XT/ArcA770 recommended; 60 GB SSD.
- Pixel budget for voxel detail, fog, co-op characters, and trigger graphs.
- Use LOD, streaming, chunking, instancing, and network interest management.
- Separate graphics, world draw distance, effects, and multiplayer population.

## 20. QA acceptance tests

1. Character and world save copy/move/re-upload behavior follows current platform/build rules.
2. Sixteen-player co-op or a lower documented target stays synchronized.
3. Voxel placement, blueprint Fly Mode, undo, and terrain operations never duplicate nodes or resources.
4. Fog, anchors, and Shroud removal follow patch-specific tuned rules.
5. Survivor/NPC roster is verified or clearly marked secondary.
6. Fishing timer accessibility works for keyboard, mouse, and gamepad.
7. Trigger graphs, counters, and duplicated connections execute once.
8. Water/lava and enemy pathing pass navigation regression tests.
9. Signed Windows build supports or clearly disables incompatible mod paths.
10. No protected Enshrouded asset, named character, logo, or exact scene remains.

## 21. Phased implementation

- **Phase 0:** original lore, biome and class matrix, save/share schema, version register.
- **Phase 1:** one fog edge, one settlement, one customizable hero, combat, gather/craft, and voxel shelter.
- **Phase 2:** skill archetypes, survivors, fog removal, terraforming, blueprints, and logic nodes.
- **Phase 3:** co-op, hosting, save copy/move, Adventure Sharing, and 16-player test.
- **Phase 4:** expanded biomes, quests, boss/enemy families, fishing/farming, and live patch migration.
- **Phase 5:** platform parity, mod/signature policy, economy balancing, performance, and accessibility.
- **Phase 6:** QA and release.

## 22. Source snapshot

Baseline files: `overview.md`, `gameplay-and-systems.md`, `world-and-characters.md`, `art-direction-and-visual-references.md`, `technical-and-assets.md`, and `sources.md`.

This is a 2026-12-17 sourced baseline. Named NPC biographies, final tuning, console editions, exact co-op limits, dedicated-server support, and technical implementation remain unresolved.
