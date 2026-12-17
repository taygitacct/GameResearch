# Delta Force — Implementation Prompt Dossier

> Implementation-oriented dossier derived from the sourced baseline. Preserve profile conflicts and unknowns; this is an original game brief, not a request to copy protected characters, settings, maps, logos, names, costumes, operators, or source assets.

## 1. Global guardrail

Act as a lead game architect and implement a coherent original **tactical multiplayer shooter** with separate extraction and large-scale combined-arms modes. Invent all operators, factions, regions, bosses, maps, mission names, gear names, UI graphics, signage, and assets. Do not copy real or source-specific protected names, insignia, campaign plot, map geometry, costume signatures, weapons, or profile art.

- Reconcile uncertain counts and claims, never silently.
- `24v24` and `64-player` Warfare claims are conflicting and must remain separate until a mode/platform/build reconciliation is obtained.
- Exact operator availability, skills, vehicle lists, balance values, Operations exits, loss/stash rules, and campaign scope are unknown.
- Keep campaign, Operations, Warfare, and custom/live content clearly separated.
- Use server-authoritative data and testable feature flags.

## 2. Game identity

Create an original near-future tactical action product with:
- **Extraction Operations:** squad-based looting, AI threats, rival squads, and extraction.
- **Large-scale Warfare:** land/sea/air combined-arms battle with a configurable team count.
- **Campaign scope:** optional linear or replayable fiction after platform/entitlement confirmation.

The default is free-to-play systems, but do not assume monetization rules. Account, pass, premium, and cosmetic entitlements require current data.

## 3. Art style

- Functional, credible near-future military equipment with severe readability.
- Regional dust, storms, flooded/coastal settlements, urban, mountain, and island terrain.
- Neutral palette plus strong objective and threat-state colour coding.
- Invent operator kits and avoid ornate/recognizable weapon or character signatures.
- Separate profile art, key art, and gameplay media in the pipeline.
- Build modular military facilities and destruction-ready environment kits.

## 4. UI/UX

Build distinct UI flows for:
- Account/launcher and mode selection.
- Operator selection and role loadout.
- Operations stash, workbench, exit plan, mission and party readiness.
- Warfare vehicle, reinsertion, objective, squad, and team-status states.
- Campaign mission, checkpoint, and debrief.

Use consistent tactical typography, map legends, network/lobby feedback, rebinding, accessibility, and controller support. Clearly label live vs. offline, PvP vs. PvE, region, build, and mode. Do not imply 24v24 or 64 players in UI until the configured mode is confirmed.

## 5. Character style

Support original operator classes: a mobile/assault archetype, recon, support/medic, and engineer. Implement as modular roles with:
- Signature tactical gadget.
- Trait.
- Team-visible role/silhouette.
- Loadout and cosmetic slots.
- No guaranteed balance data or availability.

Named profile characters and bosses are out-of-profile candidates only. The implementation must not adopt or recreate their names, national identities, biographies, or exact equipment. Create new placeholder casts until an approved original roster is supplied.

## 6. Theme and narrative

Frame Operations as a high-risk deployment into a contested region controlled by invented hostile groups. Warfare is a global, large-scale engagement that combines objectives and combined arms. The campaign should remain modular and not be assumed to exist on every platform.

Tell narrative through mission radio, documents, maps, environmental evidence, and faction-neutral briefing. Do not merge Operations, Warfare, and campaign lore into one canon without an approved story bible.

## 7. Itemization and equipment

Create:
- Weapon families, attachments, ammunition, armor, consumables, tactical gadgets, and mission items.
- Shareable weapon-build records as JSON, with server validation and ownership checks.
- Vehicles, seats, mounted weapons, fuel/health, and resupply state.
- Operations extractable loot and stash/workbench progression.
- Boss drops and entry/hidden-location loot only after approved balance.

Store weapon, armor, vehicle, gadget, and loot data with stat blocks, durability, rarity, slot, fit restrictions, server caps, build numbers, icon, prefab, and unknown fields. Do not assign the exact source operator's loadouts or weapons.

## 8. Gameplay modes

### Operations
- Squad preparation and operator/gadget choice.
- Dynamic raid entry and map objectives.
- AI mercenary classes, boss encounters, rival-player squads.
- Hidden locations, entry-code concepts, extraction-choice modules.
- Loot extraction and sell/use/stash actions.
- Operations Center upgrades as a configurable backend.

Exact exits, including rocket, wingsuit, or sewer concepts, and raid loss/persistence rules remain unverified and must not be presented as universal rules.

### Warfare
- Objectives, sectors, reinforcement, infantry, armor, aircraft, naval vehicles where approved.
- Configurable team count and server size.
- Destructible battlefield feature flags.
- Urban, mountain, coastal, and island map modules.
- Respawn, ticket, capture, and vehicle resupply values all TBD.

### Campaign
- Implement only after verifying free Black Hawk-style DLC/edition scope and platform entitlements. The profile supports a separate listed product but does not establish campaign mode scope.

## 9. Gameplay loop

Operations:
1. Prepare operator, equipment, stash, and party.
2. Enter selected raid and secure loot/objectives.
3. Fight or evade AI and players.
4. Use one configured extraction.
5. Account for carried loot and raid outcome.
6. Sell/use gear or upgrade base systems.
7. Repeat with new contracts.

Warfare:
1. Join mode/region.
2. Select class/operator/vehicle/loadout.
3. Complete objectives and support teammates.
4. Respawn/reinforce.
5. End on objective/ticket/time rules.
6. Update account rewards without affecting fairness.

## 10. Mechanics

- Modern first-person shooting with recoil, ballistics, weapon state, attachments, penetration where approved, and hit zones.
- Server-authoritative movement, crouch/prone if scoped, vaulting, swimming, parachuting, and wingsuit only as explicit modules.
- AI classes for shield, sniper, machine gun, rocketeer, flamethrower, and other tactically distinct concepts.
- Drones, sonar/trap, medic support, engineering cover, recon disruption, and mobility gadgets, all abstracted under original names.
- Destructible cover and environment with network-safe damage state.
- Storm/flooded-city environmental encounters, but no copied scene or exact event implementation.
- Season and balance values use a versioned data package.

## 11. Progression and economy

Separate:
- Operations stash and permanent/cycle state.
- Operator unlock/trait state.
- Weapon build/attachment progression.
- Operations Center upgrade effects.
- Warfare account progression.
- Campaign progression.
- Cosmetics and paid entitlements.

Do not assume pay-to-win, pricing, or season availability. Use server validation and ledgers for purchases, progression, loot, and sale. Exact stash size and gear unlock rules remain TBD.

## 12. Multiplayer and server behavior

- Authoritative server with client prediction/reconciliation.
- Party and squad formation across supported platforms.
- Region/race selection, matchmaking, reconnection, lobby, and duplicate sessions.
- Operations loot ownership, extraction transaction, rollback, and disconnect grace.
- Warfare team assignment, player count, respawn, server migration, and large-area replication.
- Cross-platform support as a requirement to configure, not as an automatic claim on every mode.
- Kernel anti-cheat and account/EULA integration are platform disclosures and may require publisher SDKs.
- Log abusive trade, purchase, loot, damage, and progress mutations.

## 13. Naming

Use original callsigns, factions, items, maps, units, and UI labels. Prohibit automatic reuse of the source roster names or profile terms. Stable technical IDs may mention generic categories only. Do not add recognizable insignia or exact weapon names.

## 14. Physics

Use fixed-tick server simulation for player, projectiles, vehicles, aircraft, naval bodies, and environmental destruction. Configure impulse, drag, penetration, buoyancy, climb, fall, and collision. Reconcile vehicles and infantry at remote frame rates. Keep cosmetic movement separate from gameplay.

## 15. Controls

Support rebinding and sensitivity for keyboard/mouse and controllers. Include aim-down-sight, lean if approved, crouch/prone, sprint, interact, inventory, map, comms, gadgets, deployable, vehicle, and reinsertion actions. Provide aim assist settings on supported controllers and UI gamepad navigation.

## 16. Camera

First-person for most gameplay. Add stabilized third-person only for menu/social or explicitly scoped features. Provide FOV, shake, head-bob, crouch camera, vehicle camera, and aircraft/sea vehicle modes. Camera collision and aim ray must match server hit rules. Avoid motion effects without accessibility toggles.

## 17. Audio

Implement spatial gunshots, echoes, vehicle, jet/propulsion, storm, wave, debris, footsteps, comms, objective, and AI audio. Add radio VOIP, push-to-talk, mute, dynamic mix, subtitles, and no source-specific VO. The "battlefield" audio bed must distinguish friendly/enemy/AI and vehicle direction clearly.

## 18. Lighting

Support day/night, storm, dust, flood, smoke, fire, muzzle flash, vehicle searchlight, and interior lighting. Preserve objective and role readability. Use low/high quality render settings and test console/PC frame targets. Do not infer exact render feature support from marketing.

## 19. Environment and weather

Create:
- Dusty contested region.
- Storm-flooded high-rise coast.
- Mountain, island, urban, and industrial sectors.
- Dynamic water where approved.
- Dust, fog, rain, wind, floods, lightning, and debris.

All weather modules must declare server replication, gameplay effects, performance cost, and fallback. Do not copy exact scene compositions or known landmarks.

## 20. Performance

Use Steam PC requirements only as a baseline:
- 88 GB storage listed.
- 8/16 GB minimum/recommended memory.
- Published GPUs range from GTX 660/Radeon HD 7870 to GTX 1060/RX 5500 XT plus Intel A380/A580.

Build independent profiles for each mode. Large Warfare needs replication budgets, culling, AI scheduling, vehicle/persistent-object limits, and async streaming. Add frame-time, draw-call, GPU, memory, bandwidth, desync, and server tick telemetry.

## 21. Persistence and save

Implement server-authoritative:
- Account/operator/weapon state.
- Stash and Operations loot.
- Campaign state.
- Warfare progression.
- Party and entitlement state.
- Season/live data.

Provide migration, backup, conflict, rollback, duplicate reward, failed transaction, and reconnect rules. Local save/config/log paths are unknown; do not add assumptions or store sensitive account data on the client.

## 22. QA and acceptance tests

Test:
- Player counts for configured teams and reject mismatches.
- 24v24, 64-player, and platform-specific declared values remain labelled in the build report.
- Solo/party/squad Operations.
- AI class behavior and boss states.
- Loot ownership, extraction, disconnect, and rollback.
- Hidden entry, exit, and lost loot rules.
- Weapon build validation and attachment unlock.
- Vehicle seats, replication, damage, and destruction.
- Campaign entitlements and platform availability.
- Cross-play/account/EULA/anti-cheat path.
- Save corruption and migration.
- Storm/flood and low-visibility settings.
- Networking, server tick, memory, and CPU/GPU soak.
- Controller, rebind, accessibility, and UI readability.

Acceptance: no unlabelled 24/64 player claims, no source-protected asset, no client-authoritative loot, no duplicate reward, no campaign DLC entitlement assumed, and all balance values traceable to a versioned source.

## 23. Staged implementation plan

**Phase 1 — Vertical slice**
- One Operations map, one original squad role, one AI class, one rival-squad simulation, preparation, raid, one extraction.
- Separate one 16/24/64-configurable Warfare prototype, one objective, one vehicle, infantry and server replication.

**Phase 2 — Core systems**
- Operator gadgets, weapon builds, loot, stash, Operations Center, AI classes, vehicle system.

**Phase 3 — Campaign**
- Verify platform/edition scope, then add isolated missions and debrief progression.

**Phase 4 — Multiplayer and live**
- Cross-play hooks, matchmaking, regions, reconnection, telemetry, progression, season framework.

**Phase 5 — World/content**
- Original environment kit, weather, flood/storm states, mission types, profile roster, visual/audio localization.

**Phase 6 — QA/release**
- Independent performance, large-server soak, save/entitlement tests, platform certification, anti-abuse, accessibility, and publish pipeline.
