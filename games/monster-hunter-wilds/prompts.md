# Monster Hunter Wilds — Implementation Dossier

> Purpose: A non-imitative implementation brief based on the sourced profile. It converts researched ecology, hunting, equipment, and multiplayer patterns into an original large-creature expedition game.

## Evidence basis and guardrails

- Source baseline: [overview](overview.md), [gameplay and systems](gameplay-and-systems.md), [world and characters](world-and-characters.md), [art direction](art-direction-and-visual-references.md), [technical and assets](technical-and-assets.md), and [sources](sources.md).
- Supported patterns include a hunt–harvest–craft loop, 14 broad weapon classes, wound/weak-point targeting, dynamic regions, a mobile field unit, online assistance, and cross-platform play.
- Exact camp, quest, species, armor, skill, ingredient, title-update, DLC, and update-rank mechanics require a separate live-build pass.
- Release snapshot: 27 February 2025 Steam date and a live-update ecosystem. Performance figures and 75 GB/DirectStorage disclosures belong to the dated Windows listing.
- Originality rule: invent the creatures, locales, tribes, faction, companions, weapon forms, UI, and hunt objectives. Do not reproduce Monster Hunter names, exact armor/weapons, Palico or Seikret designs, logos, monster animations, or scenes.

## Vision and art direction

Create an original expedition-hunting RPG in a volatile ecosystem. Teams track specimen behavior, use locale resources, and craft practical field gear from material evidence rather than a merchant-only economy.

- Primary palette: ochre plains, storm teal, red-brown wet forest, oil-dark basin, and pale snow.
- Silhouette rules: weapon or gear form must remain readable beside a large creature's anatomy.
- Materials: woven utility cloth, treated leather, bone alternatives, plant fibers, field metals, and repair patches.
- Scale: show one small hunter in the composition and reserve the largest body volume for the creature or geological landmark.
- Weather can change routes and visibility but must preserve clear action reads.

## UI

- Use a compact expedition HUD: health/stamina, weapon state, status, tracked objective, remaining supplies, party/member status, and context prompt.
- Add a wound/weak-point marker only when a source is line-of-sight visible and not obscured by vegetation.
- Quest board: locale, objective, threat tier, recommended ecology, weather, supplies, and party/solo support mode.
- Crafting: required parts, alternative parts, skill contribution, rarity, durability, and repair status.
- Map: camps, tracks, specimen markings, weather zones, and route objectives; no constantly glowing full-species locations.
- Include ping, emote, text/voice status, support-request, and accessibility text.

## Character silhouettes and properties

Create original roles:

- Hunter: customizable, practical, class-neutral base rig with weapon-specific profiles.
- Field Handler: navigation/field-knowledge specialist; not a combat damage carry.
- Smith: equipment specialist with visible workbench loop.
- Expedition Guide: locale expert and camp coordinator.
- Companion Creature: distinct mount/support role, not a clone of a named source species.
- Astrum-type support unit: optional NPC hunter, companion, and engineer roles kept separate from player party.

Every hunter weapon class must have a distinct active silhouette and recognizable recovery pose.

## Theme and narrative

- The opening expedition investigates a village disruption or wildlife migration.
- Nata-style missing identity is replaced with an original witness and original settlement.
- Local communities explain where creatures range and what ecology means to their livelihood.
- Story progression reveals one region at a time, tying monster behavior to settlement need.
- Villainy should emerge from ecology, resource conflict, or improper access rather than generic evil factions.
- Keep all character and faction names spoiler-light until official world lore is defined for the new project.

## Itemization and loadouts

- Define 12–14 original weapon families or deliberately begin with 6–8; do not label 14 without implementing each tree.
- Each weapon: resource/stance, wound interaction, one guard/offset rule, strong action, and recovery.
- Armor: build by set and slot, with 2–4 skills and limited upgrade ranks.
- Supplies: healing, stamina, traps, field utility, ranged ammunition, and weather protection.
- Part drops: deterministic break rewards plus common harvest rewards.
- Crafted gear should alter silhouette and at least one gameplay interaction.
- Save modifiable loadouts separately from quest/environment state.

## Combat loop

1. Scout: read tracks, sign, tracks, endemic life, and weather.
2. Engage: choose approach and first weapon tool.
3. Observe: target wounds, stamina, element resistance, and behavior changes.
4. Break: stagger or damage a phase-specific weak point.
5. Harvest: leave an active defense state, collect materials, and decide to continue or return.

Add clamp/targeting, focus-like view alignment, wound highlights, and power-clash/offset systems only if the game is designed and tuned for those exact response types.

## Encounter systems

- Ecology state: calm, scarcity, storm, abundance, or a project-specific equivalent.
- State changes alter roaming, aggro, resource nodes, hazards, and NPC support.
- Creature AI uses territory, hunger/threat, and rival awareness.
- Herd and pack behavior share a coordinator budget so the player is never overwhelmed unfairly.
- Environmental interactions: mud, sand, floods, flame, cliffs, or wind have consistent collision and damage rules.
- A creature can flee to a feeding area and resume pursuit only if the quest's territory rules allow.

## Boss and mob AI

- Mob actions: alarm, flee, forage, herd, fight, and territorial reset.
- Large creature actions: probe, feint, approach, ranged reach, wound, retreat, enrage, and return.
- Phase criteria: damage, wound count, stress, weather, or territory—not a hidden random timer only.
- Wound state: reduce a body-specific reaction, expose harvest/break reward, and repair at a defined interval.
- No pathing action may run through solid geometry or ignore arena boundary walls.
- NPC support has cooldown, disengage range, and revive behavior independent of player input.

## Progression and economy

- Localized rank: guild standing, locale reputation, weapon mastery, and craft access.
- Quests award rank progression, materials, and optional research discoveries.
- Crafting: items, armor, weapons, coatings/ammo, camp structures, and medicine.
- Rare parts are source-stable but not required to complete a build; provide alternate routes.
- No one-time paywalled quest or gear power should be required for core progression.
- Keep title-update content behind documented content flags and versioned data.

## Traversal

- Mount/support creature: mounted tracking, fast ride, auto-path only on safe routes, supply access, and dismount combat.
- Camps: base, pop-up, or emergency variants with explicit unlock and multiplayer rules.
- Scouting: climb, glide, zip, swim, or field-tool abilities if scoped; keep them consistent across locales.
- Fast travel: from discovered camps and expedition nodes with active-hunt restrictions.
- Seikret/Mount mechanics must remain original and can be replaced with a research mount or glider team.

## Multiplayer/co-op

- Baseline modes: solo, 2–4 player hunt, support member/NPC assist, lobby, and private/link group.
- Lobby: document 100-player social world separately from hunt-party caps; do not conflate them.
- SOS/request: nearby and cross-region help, cooldown, timeout, and return-to-quest state.
- Quest authority: host or server determines objective state; client receives predictable hit and damage feedback.
- Loot ownership: choices for shared rewards, host authority, and respawn should be defined in the data model.
- Cross-play: platform parity must be versioned and opt-in mode state.
- Support Hunters: remain available only if human-capacity checks fail and test their combat budget.

## Naming

- Invent species names from anatomy, behavior, and ecology, avoiding pseudo-Latin names copied from source terminology.
- Separate common, regional, and scientific names.
- Character naming: locale, role, rank, and relationship; not a fixed-name cast unless final.
- Record trademark collision checks for all weapons and creature classes.

## Physics

- Creature mass affects displacement, collision, climbing, fall recovery, and breakable terrain.
- Hit reactions vary by wound, armor, hit angle, and weapon impact; do not turn every hit into a stagger.
- Environmental objects should have authored break states and network-safe late joins.
- Mount movement uses stable camera/body roots and distinct dismount collision recovery.

## Controls and camera

- Four weapon engagement modes: slashing, blunt, ranged, or tech; all share remappable base actions.
- Focus mode: align attacks/guards toward camera target or tracking mode, with a toggle and sensitivity cap.
- Lock-on and no-lock options; camera can follow a target hitbox, not a specific boss animation.
- Accessibility: aim assist, auto-guard, combat assist, larger target indicators, separate vibration, and reduced motion.
- Keep weapon-specific actions visible during state changes.

## Audio

- Bioacoustic families: warning, territorial, rut/mating, distress, and weather response.
- Weapon families have impact, connect, parry, break, and harvesting sounds.
- Audio cues indicate pack coordination and creature wound/recovery transitions.
- Ambient weather must transition without clipped loops or masking telegraphs.
- Mixer separates dialogue, HUD, combat, creature, environment, and music.

## Lighting, environment, and weather

- Build four ecosystem anchors:
  - Wind-cut ochre plains with sandstorms and thunder
  - Flooded red-water forest with deep pools
  - Oil-dark industrial basin with fire phases
  - Snowbound cliffs with blizzard returns
- Use local shadow and reflection maps for large creature detail.
- Weather states have data-driven duration, threat, resource, and behavior fields.
- Night or rain changes visibility but never removes silhouette key lines.

## Persistence and performance

- Windows target: 75 GB, SSD, DirectStorage, 1080p/30 and 1080p/60 modes as dated publisher targets only.
- Persist locale discovery, quest state, armor/craft, party settings, title-update content, and save build.
- Separate display settings from save story data.
- Stream creatures, foliage, weather, and body parts independently.
- Test lobby joins, quest migration, post-break rewards, and late join before database integration.
- No claim of console resolution or independent benchmark performance until verified.

## QA acceptance tests

1. Every weapon class has a complete move, wound, recovery, guard/offset, and ammunition/resource test.
2. Each dynamic state changes at least two observable systems and resets to a deterministic recovery state.
3. Wound markers remain on screen, recover on the correct body part, and do not trigger twice.
4. Quest harvest yields match part-break and locale tables.
5. Mount dismount, fast travel, camp, and quest join do not duplicate rewards or creature state.
6. A lobby of up to the social cap can coexist with a 4-player hunt; limits remain labeled separately.
7. SOS and Support Hunter timeout rules are deterministic with and without network latency.
8. Save and cloud restore preserve craft, rank, quest, locale, and title-update state.
9. 75 GB disk target leaves an update reserve and is not treated as a minimum for PS5/Xbox.
10. No source-game species, armor, companion, exact weapon, icon, or scene is shipped.

## Staged implementation prompts

### Stage 1 — Hunt prototype

> Build a third-person, solo hunt prototype for an original creature. Implement tracking, 10-minute tracks, damage zones, wound breaks, harvest, fast retreat, and camp return. Use no named Monster Hunter assets or exact creature anatomy. Add a test species with clear body, leg, head, and tail silhouette. Record state, range, and wound data.

### Stage 2 — Weapon systems

> Implement three original weapons with distinct roles: one heavy impact weapon, one rapid two-tool system, and one ranged pressure tool. Add guarding, offset/deflection, a focus alignment mode, stamina or charge, and recovery. Expose every timing and damage value to data.

### Stage 3 — Ecology

> Build a dynamic locale with four states: calm, storm, scarce, and abundant. Each state changes creature location, available resources, rival behavior, and an authored travel hazard. Create deterministic transitions and a test log.

### Stage 4 — Creatures

> Implement one original large creature and one herd mob. Add approach, probe, feint, retreat, enrage, feed, rival, and wound states. Add coordinated pack actions and prevent more than the authored mob count from attacking at once.

### Stage 5 — Expedition camps

> Create a pop-up camp, field smith, supplies, hunter/handler UI, and rematch return. Separate camp unlock, active-hunt, solo, and co-op restrictions. Make every camp action stop or resume in a deterministic state.

### Stage 6 — Progression

> Add locale rank, hunt rank, weapon mastery, armor skills, crafting, rare materials, and repair. Provide multiple sources for rare ingredients and test for permanent build blockers.

### Stage 7 — Mount/traversal

> Create an original field mount for tracking and safe travel. Implement summon, mountable route, fast travel, dismount, supply access, and camera lock. Do not copy a source mount or Seikret character design.

### Stage 8 — Multiplayer

> Add solo, private 4-player hunt, support request, NPC fallback, and lobby separation. Implement deterministic objective state, synchronized wound rewards, loot ownership, revive, reconnect, and host migration or server-authoritative rules.

### Stage 9 — UI/audio/weather

> Build quest, loadout, crafting, map, party, and wound UI. Add creature alarm, impact, wound, weather, and camp audio layers. Implement four region visuals with quality-scaled shadow, fog, rain, and post-process.

### Stage 10 — Release QA

> Run the acceptance tests above. Produce a live-build matrix for DLC, title updates, platform features, camp rules, monster availability, and performance. Remove any exact franchise-derived names or visuals before sign-off.
