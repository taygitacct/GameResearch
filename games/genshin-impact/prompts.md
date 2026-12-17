# Genshin Impact — Implementation-Oriented Dossier

> Dossier based on the folder's overview, systems, world, art, technical, and source pages, reviewed 2026-12-17. It converts broad public evidence into an original production brief, not a reconstruction of protected expressions.

## Global guardrail

**Build an original anime-fantasy exploration RPG.** Use the seven-nation open-world premise, traveling-player group, elemental combat, and live-region model only as broad functional anchors. Do not copy existing characters, sibling identities, region names, costumes, symbols, voice, music, quests, scene compositions, UI layouts, or map routes. Invent a separate world, cast, nations, terminology, silhouettes, interfaces, and visual effects. No exact formula or numerical balance should be inferred from a live-service title.

Verified snapshot: Version 7.3 was presented as current in the official notice dated 2026-12-16. The dossier is therefore version-sensitive and must retain that cutoff.

## Original visual, UI, and character style

- Establish distinct readable biomes, landmarks, settlement vernacular, and elemental weather palettes across invented regions.
- Use expressive costumes and silhouette differences, but create new motifs, materials, and cultural details.
- Build a clean action-HUD: party state, ability cooldown/energy, objective marker, interaction prompts, minimap, quest log, inventory, and equipment screens.
- Character art should communicate role and element through motion language and effects, not by reproducing existing designs.
- Add scalable UI density and text readability for handheld, controller, and PC input.

## Theme and narrative

Center a player-created traveler searching for a missing companion across a world governed by a limited set of independent powers. Structure story as regional acts, with a stable central mystery and self-contained local conflicts. Keep lore, faction, romance, and spoiler dependencies behind content IDs and authored arcs. Do not claim a chapter chronology beyond sourced baselines.

## Itemization, acquisition, and gacha economy

Separate account, character, weapon, artifact-like equipment, talent, consumable, and currency progression. The profile evidence confirms character elements, weapons, skills/bursts, reactions, and equipment/build variation, but gives no reliable economy values.

For an original design:
- Use deterministic early progression and clearly labeled premium/limited/random rewards.
- Publish probability, cap, duplicate, conversion, and pity rules in a versioned economy manifest.
- Keep currency names, reward tables, event shops, and banner data data-driven.
- Include pity/guarantees only if approved; never promise mechanics, odds, or schedules not implemented.
- Monetization boundary: cosmetic and convenience purchase options may be offered only after local parental controls, disclosures, spending controls, receipts, and age-appropriate consent flows are approved.

Unknown: exact banner/pity, resin-equivalent, stamina gating, daily/weekly economy, and character/weapon/gear costs.

## Combat and elemental/system mechanics

Implement a party-based 3D action system with weapon attacks, active character switching, separate skill and ultimate resources, dodge/guard, enemy stagger, and invented elemental reactions. The sourced baseline confirms these broad labels (elements, elemental skills/bursts, reactions, energy, artifact sets, off-field effects), not formulas.

Production rules:
- Make element affinity, reaction priority, timing, cooldown, and immunity data-driven.
- Separate visual telegraph, gameplay state, and tuning tables.
- Expose a combat debugger for damage, energy, cooldown, reaction, and status propagation.
- Keep scaling functions versioned and testable.
- Unknown: stamina, cooldown, damage, reaction priority, party size, off-field timing, and endgame entry limits.

## Exploration

Create large region streaming with authored landmarks, traversal verbs, collectible state, quests, world bosses, puzzles, and regional fast travel. Use stamina only if it has a documented design purpose. Support weather, resource respawn, settlement service, and map discovery. The source record supports region exploration but does not establish exact stamina or gating.

## Progression

Use an account/world level, character level, skill/talent, weapon, equipment, consumables, quests, and activities. Each subsystem needs independent definitions for XP, caps, costs, duplication, and migration. Keep permanent story and live events separate from character unlock progression.

## Multiplayer and co-op

The research records no confirmed multiplayer limits or activity restrictions. Propose session co-op for a bounded range of exploration and missions, with server-authoritative progress and world-host rules. Define party size, player ownership, loot, respawns, hostile scaling, save authority, social permissions, and unsupported activities before implementation. Record all regional/service conditions.

## Naming

Use worldbuilder-owned names for regions, currencies, resources, factions, skills, reactions, and organizations. Maintain pronunciation, localization, alias, forbidden-near-match, and trademark review fields. Do not transliterate or mimic existing protected names.

## Physics, movement, camera, and controls

Support walking, sprinting, swimming, climbing, gliding, jump variants, ledge recovery, and swimming where suitable. Use inertia and stamina only where approved. Camera: third-person follow, lock-on, aim, combat snap, fall-safe framing, and camera collision. Controls: keyboard/mouse, touch, and controller with remapping, sensitivity, aim assists, invert options, and input glyph switching.

## Audio

Create an original music language for each region and a reactive combat/exploration state mix. Separate localized VO, subtitles, ambience, wind, weather, ability, and UI buses. Build audio occlusion and combat ducking. Preserve content volumes and caption options.

## Lighting, environment, and weather

Use a dynamic day/night cycle if in scope, world-partitioned lighting, authored weather volumes, readable elemental cues, and accessibility-safe flash/contrast settings. Mobile translucency sharpening is known only as a Version 7.3-specific option; do not generalize it into a universal renderer requirement.

## Persistence

Use versioned save schemas for story flags, quest state, world collectibles, character builds, inventory, currencies, settings, and event rewards. Server-authoritative accounts should reconcile offline progress and co-op ownership. Define migration, corruption recovery, rollback, privacy retention, and deletion behavior.

## Performance

Targets must be selected by product. Known hardware requirements were not retrieved, so no benchmark or platform target is asserted. Establish scalable profiles for low/mid/high mobile and PC/console, with budget sheets for draw calls, meshes, texture memory, shader variants, streaming, GC, frame time, and installed size. Mobile must retain the 2026-12-17 graphics-option observation only as a version-specific reference.

## QA and acceptance tests

Test reaction tables, status ordering, switching, AI, stamina, death/revive, save migration, offline/online resume, co-op ownership, banner/accountledgers, and event expiry. Add region streaming, map/gate, weather, controller/keyboard/touch, localization, accessibility, privacy, anti-cheat, and store-purchase tests. Acceptance requires a verified build and source cutoff; no unproven feature is considered complete.

## Phased build plan

1. **Prototype:** original traversal, party switching, two elements, reaction prototype, inventory, and a single region.
2. **Vertical slice:** three nations? No; three regions, combat, quest flow, hub, gear, UI, save, and first-party asset pipeline.
3. **Systems expansion:** full gear/economy, enemies, live-event host, co-op, localization, telemetry.
4. **Content production:** regional acts, characters, art, VO, accessibility, and world QA.
5. **Live readiness:** rollout, store compliance, economy audit, moderation, rollback, privacy, and support.
6. **Post-launch:** versioned balance, event operations, new regions, and retroactive migration review.
