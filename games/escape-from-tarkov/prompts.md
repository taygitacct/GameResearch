# Escape from Tarkov — Implementation Prompt Dossier

> Implementation-oriented dossier derived from the sourced baseline. Preserve profile conflicts and unknowns; this is an original game brief, not a request to copy protected characters, settings, maps, logos, names, costumes, gear, factions, or source assets.

## 1. Global guardrail

Act as a lead game architect and implement an original **hardcore multiplayer extraction FPS**. Invent all factions, PMC identities, maps, traders, quests, items, creature/AI names, UI graphics, signage, and assets. Do not copy real or protected setting details, exact gear, maps, logos, named factions, or visual identities.

- Preserve every unknown raid, stash, death, insurance, Scav, extraction, quest, Hideout, flea-market, wipe, and edition rule.
- Do not infer USEC/BEAR, hidden faction lore, or named protagonists from profile gaps.
- Patch 1.3.5.0 is a dated 24 November 2026 snapshot. Unity 6, RenderStack, and planned DX12/FSR/DLSS features must not be assumed evergreen.
- Storefront edition/PvE zone rules are unverified.
- Prefer data-driven, server-authoritative, version-tagged systems.

## 2. Game identity

Create a grounded, tactical first-person extraction experience where a player prepares, enters a high-risk conflict zone, must locate loot/objectives, and attempts to leave with spoils. The main loop may include PMC-like and Scav-like operator modes, but exact identities and split behavior are unknown.

Use a mature, practical tone with weight, injury, inventory, and uncertainty. Avoid making an exact known-world conflict or lore faction.

## 3. Art style

- Grounded abandoned industrial/wooded settlement language.
- Naturalistic weather, damaged infrastructure, practical neutral clothing, worn manufactured surfaces.
- Legible silhouettes for tactical readability; no source faction insignia or exact gear.
- First-person and inventory views must share consistent scale and prop quality.
- Build modular ruined interiors, timber, concrete, industrial depots, and overgrown roads.
- Green night-vision reference is permitted only as an original lighting and optics concept, not as copied scene recreation.

## 4. UI/UX

Create separate:
- Account/edition/launcher.
- Character, stash, inventory, insurance, trader and Hideout flows.
- Pre-raid loadout/secure container/quest selection.
- In-raid map, health, injury, comms, loot, and extraction UI.
- Death/debrief, loss/insurance, and post-raid salvage.

Use dense but readable inventory grids, item comparisons, tooltips, weight/stack/durability, quest status, and context actions. Provide scalable UI, subtitles, high-contrast choices, accessible key hints, controller or keyboard/mouse layouts, and clear irreversible-action confirmations.

Do not invent exact inventory volume or loss amounts.

## 5. Character style

Keep the playable operator generic and modular until original cast is approved:
- Player-created head/voice/appearance if product scope allows.
- Practical clothing and armor.
- Modular helmet, armor, rig, headwear, and handwear.
- Injury/limping/gear presentation.
- Third-person? only as a configurable contextual or multiplayer presentation; core profile is first-person.

NPC/trader/faction biographies are unverified. Build generic template records and leave names, histories, and portraits blank or approved originals.

## 6. Theme and narrative

Use a sealed conflict zone where competing groups and opportunists raid abandoned infrastructure. The narrative should emerge from traders, quests, local documents, radio, environment, and map locations. Do not assert a canonical faction conflict or story ending.

Current event/Scav behavior and patch 1.3.5.0 changes are live-snapshot only. Keep any content tied to a Halloween, seasonal, PvE, or raid event versioned.

## 7. Itemization and equipment

Implement data schemas for:
- Guns, ammunition, magazines, attachments, melee, helmets, armor, headsets, rigs, medical, food/drink, containers, keys/keycards, valuables, quest items, hideout resources, and crafting inputs.
- Durability, repairability, weight, size, stack, caliber/round, slots, armor zones, protection, recoil, ergonomics, and rarity/market class.
- Insurance and secure-container concepts only with explicitly sourced rule data.
- Flea-market/trade data behind feature flags.
- Hideout crafting recipes and station levels.

The handbook categories, 1.3.5.0 Hideout references, Solar Power, Management, Hall of Fame, and discount hub are dated evidence only. Do not assign final values.

## 8. Gameplay modes

### Raid
- Preparation and deployment.
- Player PvP/PvE encounters.
- PMC and alternate/Scav-like role support if scoped.
- Objectives, quests, loot, extraction.
- Loss/stash/insurance according to configurable source-backed rules.

### PvE zone
- Separate product flag/edition entitlement.
- Verify bot gear, local-raid task rewards, progression, and mode scope before implementing progression linkage.

### Training/community
- Optional offline/solo practice, bot range, or private server if accepted.

Exact raid duration, squad limits, map extracts, death outcome, Scav cooldown, and AI behavior remain TBD.

## 9. Gameplay loop

1. Prepare character, secure/stash equipment, and quests.
2. Enter selected raid/build mode.
3. Navigate, loot, fight/evade, and complete objectives.
4. Use valid extraction or suffer the configured raid outcome.
5. Account for carried item loss, insurance, and quest progress.
6. Return to stash/trader/Hideout.
7. Craft, repair, trade, upgrade, and prepare next raid.

Every transition must be server logged and rollback tested.

## 10. Mechanics

- Health and limb damage, bleeding, fracture, pain, hydration, energy, and optional status systems with configurable thresholds.
- Ammo and armor penetration; magazines; reload; misfire/jam? only if product scope.
- Inertia, stamina, weight, noise, crouch/prone, lean, vault/obstacle, and inventory encumbrance.
- AI and player visibility, hearing, reconnection, hit registration, and packet-loss mitigation.
- Scav/player role behavior behind server flags.
- Death, insurance, reconnect, door sync, quest, and raid state modules.
- Hideout stations, fuel, crafting, management, and Solar Power from a dated snapshot.

Do not fill exact values or maps until supplied.

## 11. Progression and economy

Model:
- Trader reputation and quests.
- Skill and Hideout progression.
- Stash/secure container.
- Item economy, insurance, repair, trade and market.
- Edition entitlements.
- Wipe/cycle state.
- Season or event rewards.

Keep wipe resets and persistence distinct. Do not assume flea-market availability or exact personal discount behavior.

## 12. Multiplayer and server behavior

- Server-authoritative player, loot, door, hit, extraction, insurance, and quest state.
- Reconnect, packet-loss resilience, packet validation, and rollback.
- Raid state replicated by server tick.
- BattlEye/EAC-like anti-cheat integration is a platform concern, not a gameplay mechanic.
- Steam account linking and standalone launcher account state must remain separate.
- PvP, PvE Zone, and private/local raid sessions must isolate progression/entitlements.
- Reconcile Player Scav behavior and kill penalties only from a current build snapshot.
- Log account, raid, inventory, extraction, and market mutations.

## 13. Naming

Invent all faction, trader, map, quest, item, class, and UI names. Do not reuse source faction identities or known map names. Use stable IDs and neutral aliases. Protect names from accidental display in analytics and public data exports.

## 14. Physics

Use fixed-tick server physics for movement, projectiles, grenade/throwables, doors, and destructible interactions. Implement weight-dependent movement, recoil, fall, lean, and collision. Reconcile door state and hit registration on low-latency and lossy connections. Decouple cosmetic ragdolls.

## 15. Controls

Support full keyboard/mouse rebinding and optional controller support. Include movement, stance, lean, inspect, interact, inventory, quick use, firing, reload, melee, grenade, map, comms, and zoom. Define deadzones/sensitivity and accessibility options. Prevent accidental loot/discard and show confirmation for destructive actions.

## 16. Camera

Primary first-person camera with FOV, shake, head-bob, crouch/lean, inventory, and optician/weapon sight offsets. Preserve aiming parity between local and server state. Add nighttime, thermal/night-vision, and optic post-process only as original modules. Controller aim assist is platform-approved only.

## 17. Audio

Provide spatial gunfire, suppression, echoes, weapon/armor, footsteps, foliage, door, weather, injury, UI, radio, and objective audio. Add occlusion, reverb zones, proximity, subtitles, VOIP, push-to-talk, mute, and category mixing. Use audio cues for combat noise and nearby threats.

## 18. Lighting

Support interior/exterior, fog, rain, seasonal transitions, night/day if scoped, and low-light optics. Keep silhouettes readable with practical light sources and no source-specific lighting signatures. Expose shadow, post-process, upscaling, and frame-generation options only if engine support is verified.

## 19. Environment and weather

Create original wooded settlements, depots, industrial interiors, roads, checkpoints, and abandoned infrastructure. Support weather, rain, mud, dust, fog, vegetation, night/optic visibility, and seasonal material transitions. Mark any environmental effect with server and performance cost.

## 20. Performance

Steam requirements:
- Minimum: Windows 10, Ryzen 5 3600/similar, 16 GB, GTX 1660/similar, 80 GB.
- Recommended: Windows 11, i7-14700F/similar, 64 GB, RTX 4070/similar, 80 GB.

These are storefront targets, not benchmarks. Profile Unity 6/RenderStack branches separately. Implement quality presets for vegetation, distant rendering, shadows, decals, upscaling, texture, post-process, and fullscreen effects only when supported. No DX12/FSR/DLSS feature is accepted until verified implemented.

## 21. Persistence and save

Implement server-authoritative account, character, stash, secure/container, quest, trader, skill, Hideout, item durability, insurance, and wipe data. Preserve exact rules in a versioned schema. Unknown:
- Local save/config/log paths.
- Insurance and death.
- Wipe and progression.
- Edition entitlements.
- Modding support.

Add migration, backup, conflict, replay/reconnect, and corrupted-item handling.

## 22. QA and acceptance tests

Test:
- Raid entry, objective, extraction, disconnect, and reconnect.
- Death/loot/insurance behavior for each sourced rule.
- PMC/alternate role and Scav role behavior.
- Squad limits and malformed party.
- Quest, trader, inventory, item duplication and rollback.
- Hideout, crafting, fuel, and solar state.
- Wipe/migration and edition entitlement.
- Door sync, hit registration, packet loss, and server packet caps.
- PvE Zone bot gear and task reward isolation.
- Map, extraction, UI, accessibility, localization, and memory soak.
- Unity 6/RenderStack graphics fallbacks and unsupported-feature handling.

Acceptance requires no assumed exact rules, no source-protected assets, no client-authoritative loot/raid state, no duplicate quest or insurance reward, and test logs for every destructive mutation.

## 23. Staged implementation plan

**Phase 1 — Vertical slice**
- One original raid map, one PMC-like role, one alternate/Scav-like role prototype, loot, one extraction, generic inventory and HUD.

**Phase 2 — Core systems**
- Limb health, armor, injury, weapons, ammo, repair, stash, trader, quests, Hideout, and a sourced ruleset.

**Phase 3 — Multiplayer**
- Server authority, reconnect, door sync, hit registration, PvP/PvE modes, PvE Zone isolation.

**Phase 4 — Economy/live**
- Wipe/cycle, insurance, market/trade, Scav logic, edition entitlements, season snapshot framework.

**Phase 5 — World/render**
- Original maps, maps-of-maps, weather, RenderStack-like modular graphics, localization, audio.

**Phase 6 — QA/release**
- Requirements benchmark, accessibility, stress, anti-cheat, launcher/store integration, save migration, and content certification.
