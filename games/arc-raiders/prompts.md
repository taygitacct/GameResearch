# ARC Raiders — Implementation Prompt Dossier

> Implementation-oriented dossier derived from the sourced baseline. Preserve profile conflicts and unknowns; this is an original game brief, not a request to copy protected characters, settings, maps, logos, names, costumes, or source assets.

## 1. Global guardrail

Act as a lead game architect and implement one coherent original **PvPvE extraction-adventure**. Build for a realistic future Earth after a civilization-scale collapse, but invent all factions, place names, machines, item names, UI graphics, signage, dialogue, and identities. Do not recreate the reference title, its characters, exact maps, branded factions, signature silhouettes, costumes, machines, logos, or award/project names.

- Separate verified profile facts from assumptions.
- Mark any value not established in the profile as `TBD`.
- Do not invent exact raid timers, extraction loss rules, stash rules, matchmaking caps, skill costs, quest rewards, season rates, map catalogs, or launch-state availability.
- Do not present store/EULA/DRM statements as gameplay.
- Keep live-update rules date-stamped.
- Prefer data-driven configuration, deterministic server-authoritative checks, and mod-friendly schema boundaries.
- Deliver buildable systems with tests and acceptance evidence, not concept-only prose.

## 2. Game identity

Create a premium 3D multiplayer extraction adventure with a central underground settlement and surface raids. The player role is a player-defined surface scavenger, not a fixed canonical hero. Support solo or **up to three** players per party only as a configurable squad-size baseline; expose squad size and matchmaking as server/deployment settings because exact matchmaking behavior is open.

The core promise is preparation, a lethal topside run, salvage, return/extraction, and under-street crafting/repair. A run should combine environmental danger, mechanical enemy pressure, and other player teams. The exact raid duration and loss/extraction rules are unknown and must remain explicit configuration until sourced.

## 3. Art style

- Vivid, weathered Mediterranean landscape language blended with severe industrial infrastructure.
- Use grounded historical remnants, overgrown civic structures, and unfamiliar mechanical scale.
- Industrial surfaces should show wear, repair, salt, dust, and improvised components.
- Reserve bright orange or strong safety colors for readable faction-neutral objective/state cues, not as copied costumes.
- Keep all machines, characters, emblems, symbols, and compositions original.
- Build a reusable PBR material library, LOD-friendly modular environment kit, and weatherable prop set.
- Enemies must be readable by threat class and body region rather than exact source-unit replication.

## 4. UI/UX

Design three readable surfaces:
1. Settlement/party and inventory management.
2. Raid preparation, objective, condition, and squad status.
3. In-raid HUD, map, loot, extraction, injury, and network feedback.

Use clear icon silhouettes, high-contrast text, scalable accessibility settings, controller and keyboard/mouse layouts, and minimal diegetic clutter. Never hide an extraction timer, mission state, teammate status, or critical warning in decorative UI. For a player inventory, make weight, rarity, value, quest state, and salvage category immediately distinguishable.

Include menus for accessibility, graphics, audio, key bindings, squad privacy, network region, and responsible live-service notices. Exact in-game economy labels and final iconography are TBD.

## 5. Character style

Implement player-controlled Raiders as customizable role avatars with modular headwear, protective clothing, backpacks, arm/leg protection, and cosmetic identity slots. Do not establish a fixed protagonist, voice, or biography. Provide:
- Profile/cosmetic selection.
- A readable third-person self representation and first-person arm/held-item representation.
- Surface gear weight and armor visual feedback.
- Coherent silhouettes for team identification.
- Neutral placeholder NPC/event actors, because named contemporary cast and exact faction biographies remain open.

## 6. Theme and narrative

Use survival, reconstruction, and contested cooperation as the thematic frame: under-settlement communities send scavengers outside to recover useful remnants while machines and rival crews compete for the same resources. Tell the story through settlements, quest favors, environment, radio fragments, and faction-neutral contracts rather than one authored hero journey.

Keep any named NPC, faction, or story event as optional JSON narrative content. Do not assume the live 2.9.0 snapshot: Snowblind, Ceasefire, Flickering Flames/Reward Pass, Contrada representatives, Celeste, and Cassio are dated examples only and must be represented behind versioned live-content data. Their implementation is deferred until product owners provide current product rules.

## 7. Itemization and equipment

Build a data-driven item system for:
- SMGs, rifles, shotguns, railguns, energy weapons, and future categories.
- Ammunition, grenades, traps, ziplines, deployables, armor, healing/supplies, salvage, materials, keys/tools, and quest items.
- Blueprints that unlock craft recipes.
- Workshop repair, upgrade, and crafting stations.
- Weapon mods and augment slots if designed as product scope; do not add values invented from the source.

Every item needs ID, category, rarity, weight, stack rules, value, durability, legality/condition compatibility, loot-table tags, trade eligibility, loss/extraction behavior, icon, prefab, and `TBD`/unknown fields. Field improvisation may be a constrained crafting interaction, but exact recipe list, costs, and field durability are unknown.

## 8. Gameplay modes

Implement a base **PvPvE extraction raid**:
- Underground pre-raid settlement.
- Party or solo deployment.
- Surface scavenging.
- ARC-machine threats.
- Rival-player encounters.
- Objective/favor and trial support.
- Extraction or unresolved/fail state.

Include configuration hooks for future conditions and encounters:
- Visibility/weather condition.
- Player damage policy.
- ARC hostility/density.
- Locked structures.
- Unique loot or route access.
- Timed public projects and reward tracks.

Do not hard-code disputed or undocumented counts, timers, rewards, or condition rotation. Preserve current condition names only as a live snapshot and label them dated.

## 9. Gameplay loop

Implement and test:
1. Enter settlement and select party/session.
2. View contracts, skill state, equipment, stash, and condition.
3. Craft, repair, upgrade, buy/sell, or accept quest objectives.
4. Deploy into a configured map/condition.
5. Navigate, loot, complete objectives, avoid or fight threats.
6. Read extraction and danger signals.
7. Extract, fail, or lose carried inventory according to an explicitly sourced rule.
8. Return loot/rewards to persistent account or stash.
9. Advance tree/quests/trials and prepare next raid.

## 10. Mechanics

- Add stamina, strength, mobility, stealth/looting, and conditioning skill branches, but leave point costs, reset rules, and exact modifiers configurable.
- Implement firearms with aiming, recoil, reload, ammo, optics, fire modes, and server-authoritative hit resolution.
- Support melee, grenade, trap, zipline, and deployable interactions from a data schema.
- Implement ARC threat classes with patrol, investigation, combat, stun, and body-region damage parameters. Named units and exact patch balance are unknown.
- Add noise propagation that can attract nearby player or machine threats.
- Add environmental condition effects such as visibility loss, strong wind, locked shelters, key/material access, and friendly-fire policy only through versioned condition modules.
- Include inventory volume/weight and container interactions; exact values remain TBD.

## 11. Progression and economy

Build:
- Settlement reputation/contract track.
- Raider XP and skills.
- Workshop station tiers.
- Blueprints and unlockables.
- Stash and account item inventory.
- Coins/credits and player-facing sale values.
- Trials/leaderboards if part of accepted scope.
- Optional season reward track behind feature flags.

Separate permanent progression from season/account progression. Do not infer premium-currency pricing or reward rate. Every economy mutation must be server logged and auditable.

## 12. Multiplayer and server behavior

- Authoritative server with client prediction and reconciliation for movement, shooting, damage, and loot.
- Solitary, party, and cross-platform session support; cross-play is confirmed in profile but exact platform parity is open.
- Region selection, parties, lobby, ready state, reconnect, and disconnect handling.
- Graceful extraction, late join, host migration where required, and authoritative loot ownership.
- Matchmaking and party capacity must be configurable and surfaced in telemetry.
- Kernel-level anti-cheat and Denuvo are storefront disclosures, not an implementation design. Do not describe or expose those systems beyond integration configuration.
- Rate-limit chat, matchmaking, trades, inventory actions, and season rewards.

## 13. Naming

Use original, clear names for all systems and content. Never use names documented as protected source names, project names, faction names, character names, map names, or Contrada/event names. Name files and APIs with stable IDs and a neutral content namespace. Keep live source names only in source notes, not visible implementation assets.

## 14. Physics

Use fixed-tick server physics for player, vehicle (if later enabled), projectile, grenade, and deployed-object interactions. Use CharacterController/capsule primitives, gravity, step/climb limits, and climbable surfaces. Decouple cosmetic ragdolls from gameplay simulation. Support destructible/blocked route flags per map without assuming actual source mechanics.

## 15. Controls

Support keyboard/mouse and controllers with rebinding and sensitivity. Provide sprint, crouch/prone if approved, interact, inventory, map, comms, weapon, melee, grenade, deployable, and quick-use actions. Include aim assist only where the platform/build explicitly requests it. Disallow conflicting bindings and prevent irreversible inventory actions with confirmation where appropriate.

## 16. Camera

Primary player camera: configurable third-person in world, first-person while aiming or for held-object views if scoped. Smooth collisions, no excessive head bob, pitch limits, and clear teammate occlusion. Add accessible camera shake and FOV settings. Match first/third-person projection and hit origin server-side to prevent unfair aim offsets.

## 17. Audio

Provide category-based combat, machine, environment, footstep, proximity, objective, extraction, and UI audio. Support 3D/occlusion attenuation and multichannel devices. Combat noise should feed a noise-awareness system and be testable from a data table. Add master/category sliders, text communication, subtitles, and no copyrighted or source-specific audio.

## 18. Lighting

Support time, weather, and condition-specific indoor/outdoor lighting. Preserve readable enemy silhouettes and objective signals. Use authored interior contrast, fog/dust, emissive state markers, and post-process budgets. Avoid spectral/colour combinations that impair common colour vision. Do not imply console visual parity until tested.

## 19. Environment and weather

Create modular maps with historical ruins, overgrown civic spaces, industrial centers, underpasses, extraction structures, and severe-surface infrastructure. Weather/conditions must alter:
- Visibility.
- Movement.
- Wind or navigation.
- Enemy behavior.
- Shelter accessibility.
- Loot/routes.

Current event names and exact effects remain dated and versioned.

## 20. Performance

Target PC only after independent profiling; the profile lists minimum/recommended GPUs and 12/16 GB memory but no storage size or independent benchmark. Implement quality presets for resolution, shadows, effects, foliage, post-process, texture pools, view distance, DLSS/FSR, and particles when engine support is present.

Set budgets for assets and frame time rather than exact 60/30/120 FPS targets until QA chooses platforms:
- Streaming, async loading, LOD, occlusion, pooled VFX.
- Telemetry for frame time, CPU, GPU, network packet, and memory.
- Crash and desync reports with privacy-safe data.

## 21. Persistence and save

Implement server-authoritative account, inventory, stash, skills, quests, contracts, cosmetics, workshop, and season state. Specify conflict strategy for reconnect, duplicate item, partial transaction, and extraction loss. Unknown:
- Stash ownership/limits.
- Death loss.
- Extraction transaction.
- Local save/config/log paths.
- Modding support.

Do not invent client-local formats or expose protected backend assumptions.

## 22. QA and acceptance tests

Add automated tests for:
- Solo, duo, and three-player party validation; larger and malformed party rejection.
- Character and inventory serialization.
- Server-authoritative item transfer and rollback.
- Raid state transitions.
- Extraction success and configured fail/loss state.
- Noise attracts the correct threat class.
- Weather/condition toggles.
- Skill point and quest reward double-spend prevention.
- Reconnect and packet loss.
- Friendly-fire policy and body-region damage.
- Save corruption and migration.
- LOD, memory, and GPU stress across profile minimum/recommended hardware.
- Accessibility and control validation.

Acceptance requires no placeholder source-name assets, no unlabelled guessed values, no loss of non-quest inventory in an unspecified state, no client-authoritative loot mutation, and traceable test logs for multiplayer paths.

## 23. Staged implementation plan

**Phase 1 — Vertical slice**
- Settlements, Raider customization shell, one original map, one machine family, one rival-player simulation, prep/inventory/extraction loop.

**Phase 2 — Systems**
- Skills, crafting, repair, contracts, loot containers, stash, economy transactions, raid conditions, trials/leaderboards.

**Phase 3 — Multiplayer**
- Parties, matchmaking, cross-play hooks, server authority, reconnect, extraction loss rules, anti-abuse, telemetry.

**Phase 4 — Content and performance**
- Original environment kit, machine variants, quest favors, weather conditions, audio, localization, PC quality tiers.

**Phase 5 — Live operations**
- Versioned condition catalog, season reward framework, patch migration, rollback and incident telemetry.
- Reconcile exact retail requirements and store claims before release.

**Phase 6 — QA/release**
- Full automated and multiplayer soak, save migration, accessibility, localization, memory/crash, anti-cheat integration, platform certification, and post-launch monitoring.
