# Black Myth: Wukong — Implementation Dossier

> Purpose: A non-imitative implementation brief derived from the researched profile. It translates observed design patterns into an original mythic action-RPG scope and keeps all uncertain mechanics explicitly provisional.

## Evidence basis and guardrails

- Source baseline: [overview](overview.md), [gameplay and systems](gameplay-and-systems.md), [world and characters](world-and-characters.md), [art direction](art-direction-and-visual-references.md), [technical and assets](technical-and-assets.md), and [sources](sources.md).
- Product evidence supports a 2024-era, single-player staff-combat action RPG with spells, temporary transformations, defensive counters, a charged resource, and foe-specific stories.
- Detailed cooldowns, stamina, upgrade costs, enemy rosters, chapter structure, patch behavior, and complete PC/console parity are not established. Do not invent those values as verified facts.
- Release-date ambiguity: 19 August 2024 appears on Steam and 20 August 2024 in Chinese official metadata; implement a region-neutral release-state label unless the final brief is rebuilt for a different target.
- Originality rule: invent the protagonist, factions, creatures, staff forms, spell names, mythology, dialogue, maps, and visual compositions. Do not reproduce Journey to the West adaptations, named series characters, exact costumes/weapons, logo marks, or screenshot poses.
- Use the broad reference: staff reach, layered forest scale, high-contrast encounter framing, transformations, and character-folklore rewards.

## Vision and art direction

Build a single-player third-person action RPG called a **Mythic Pilgrimage**. The player follows a solitary, staff-bearing pilgrim through monumental folklore regions, uncovering why each supernatural rival protects or fears a forgotten sacred place.

- Palette: charcoal foliage and weathered stone with controlled gold, jade, or ember accents.
- Silhouettes: compact rival bosses, tall antlered guardians, fluid aerial foes, and a nimble humanoid with a staff readable at distance.
- Materials: damp cloth, bark, rusted ritual bronze, lichen-covered stone, wet wood, and sparse ceremonial lacquer.
- Camera language: wide enough to preserve boss intent, close enough for staff spacing and limb warnings.
- Avoid named mythological characters and exact cultural artifacts unless separately researched for the new IP.

## UI

- Minimal combat HUD: health, essence/focus, spirit state, active discipline, potion/medicine count, and one context icon.
- Boss presentation: silhouette or faction emblem, health segments, vulnerability phase, and one readable status strip.
- Journal: encounter page, discovered origin, personality, relationship, and a spoiler toggle.
- Loadout UI: primary staff discipline, 2–4 spells, one temporary vessel/form, curio, medicine, and upgrade rank.
- Map: region landmarks and pilgrimage objectives; do not reveal every foe or secret until discovered.
- Confirm exact text, icon, subtitle, and accessibility patterns after playtests.

## Character silhouettes and properties

Create 6–8 archetypes rather than named adaptations:

1. Pilgrim: medium humanoid, staff held vertically, low-shoulder profile, fast light/charged heavy attack transitions.
2. Wallbreaker: broad, low stance, shield-like forearm, telegraphed charge.
3. Mist Duelist: thin and tall, cloth strips, horizontal cuts, rapid reposition.
4. Root Sentinel: massed bark/stone torso, delayed overhead, environment interaction.
5. Celestial Envoy: floating upper body or ribbons, long-range control, limited ground recovery.
6. Bestial Vanguard: four-legged pressure, claw arcs, burst phases.

Keep weak points, action lines, and head/weapon orientation clear. Separate playable form, spirit skill form, and boss form in animation and silhouette tests.

## Theme and narrative

Present folklore as local testimony rather than as a taxonomy of famous legends.

- Story spine: the pilgrim seeks the origin of a stolen title or memory.
- Each major encounter reveals a biographical fragment: deed, regret, allegiance, or transformation.
- Optional witness nodes connect enemies to villages, landscapes, and earlier choices.
- World regions have distinct belief systems and environmental contradictions.
- Boss defeat grants knowledge or a temporary form before a later narrative consequence.
- Maintain a spoiler-aware cast and chapter database.

## Itemization and loadouts

- Staff disciplines: lightweight, crushing, reach, or counter discipline; each has separate light chains and charged heavy effects.
- Spells: immobilization, reposition, defensive timing, zone control, and summoned pressure.
- Spirit skills: one consumable or bounded soul-charge transformation with a distinct moveset.
- Boss forms: acquired after specific defeats; test for 6–10 actions plus a clear exit condition.
- Curios: at most 3, with passive/conditional effects that alter resources or counters.
- Medicine and talismans: inventory-limited consumables with visible recharge or rest refill.
- Keep gear numeric data in data tables, and ensure every build choice has a readable in-world effect.

## Combat loop

Implement a readable three-step loop:

1. Open with light sequences and spacing to build a focus-style charge.
2. Choose sustained pressure, dodge/parry, charged finishers, a spell, or a bounded transformation.
3. Spend charge/resources to break a phase, reposition, or create a safe recovery window.

Use input buffering, rollback-safe local hit validation, dodge invulnerability windows, and separate poise from hit reaction. Perfect defensive timing should open a visible counter state; ordinary defensive timing should reduce risk but not create a guaranteed reward.

## Encounter systems

- Each encounter has intent, range, recovery, punishment, and phase criteria.
- Use a 3-layer telegraph: posture/weapon preparation, movement/target hint, impact volume.
- Implement repeatable target locks with a no-lock fallback for accessibility.
- Wounds or weak points are discoverable but not mandatory for combat completion.
- Elite/rival encounters include one signature mechanic and at least two response options.
- Break mechanics must have diminishing returns and restore predictably after a timeout.

## Boss and mob AI

Use utility-based action selection over a monolithic state machine:

- Input facts: player range, angle, health, recent attacks, defense state, terrain, and available arena hazards.
- Output actions: approach, disengage, dodge, punish, ranged setup, summon, enrage, or recovery.
- Boss phases: changes to move pool, movement, and arena conditions, not only larger damage numbers.
- Mob roles: feeder, controller, defender, ranged support, and healer/ritual support.
- Coordinator: prevents every mob from attacking at once and communicates local crowd-control budgets.
- Enemies must not path through walls or attack without an understood reaction beat.

## Progression and economy

Create a minimal verifiable model:

- Earn **Essence** from encounters and exploration.
- Earn **Memories** from story and named foe journals.
- Spend Essence on staff ranks, spell ranks, or curio slots.
- Spend rare materials on form upgrades or equipment enhancements.
- Rest sites restore charges and resources, refresh normal encounters, and preserve major boss defeat state.
- Avoid a package store or forced currency economy unless later product requirements justify it.
- Define respec cost and limits before balancing; do not silently duplicate paid premium functions.

## Traversal

- Traversal should support linear pilgrim routes, hidden ravines, short climbs, jump gaps, and spirit-mediated shortcuts.
- Use landmarks, sunlight, color, or subtle wind cues rather than large HUD markers.
- Maintain a consistent vault/climb rule set and provide context prompts for interactive surfaces.
- Fast travel: unlock at pilgrim shrines or map nodes; boss/quest state must control whether travel is interrupted.

## Multiplayer

The research baseline is single-player only. Do not add co-op by default.

- Any stretch feature must be isolated behind a mode flag and preserve the narrative/save authority.
- If co-op is approved, define party size, host authority, boss scaling, loot ownership, revive rules, penalties, and save persistence in advance.
- Never alter the production target to imply cross-platform or online support absent verified requirements.

## Naming

- Use original, culturally respectful proper nouns with a canon/working-name distinction.
- Keep one source-language form and one transliteration where relevant.
- Search for collisions with existing marks/names before finalization.
- Never name enemies after characters or exact weapons from the source games.

## Physics

- Separate visual cloth/particles from gameplay collision volumes.
- Staff reach, hit stops, stagger, and stepback should derive from animation and authored curves.
- Wet surfaces may alter traversal/running but must not introduce hidden delays or random slips.
- Preserve deterministic hit reaction for boss and co-op-independent combat prototypes.

## Controls and camera

- Support keyboard/mouse and controllers, with remappable core actions.
- Defaults: move, dodge, guarded counter, light/heavy attack, spell, spirit/form, lock-on, interact, and camera reset.
- Lock-on should allow switching, persist or release by config, and expose line-of-sight breaks.
- Camera collision must prioritize the player and telegraph impact; avoid forced cinematic angles during dangerous attacks.
- Provide target lock toggle, camera sensitivity, aim smoothing, reduced shake, and no-film-burn visual modes.

## Audio

- Locally spatialize staff impacts, cloth, cloth-versus-metal deflection, and enemy posture cues.
- Use distinct sound families for focus charge, counter windows, spell activation, and boss phase transitions.
- Score motifs by region and relationship, with restrained boss themes rather than constant music.
- Provide separate master, music, dialogue, effects, ambience, and accessibility cue sliders.
- Subtitle all important narrative and mechanical warnings; avoid flashing icons as the only cue.

## Lighting, environment, and weather

- Build region anchors: forest, mountain shrine, flooded hollow, cave, and wind-worn stone town.
- Use one key light, one accent light, and environmental occlusion for readability.
- Rain/wetness may alter reflections and footprint persistence but must not obscure telegraphs.
- Volumetric fog is capped and quality-scaled; silhouette priority always outranks atmospheric density.
- Weather should affect ambience and traversal/encounter setup only if each rule is observable and documented.

## Persistence and performance

- Windows baseline targets: use the researched 130 GB Steam-install listing as capacity only, not a feature or engine requirement.
- Persist map discoveries, boss state, loadouts, curio upgrades, journal facts, settings, and inventory.
- Save at shrine/rest interactions and before major transitions; include a recoverable last-safe checkpoint.
- Validate corrupted and interrupted saves.
- Cap enemy VFX, shadows, particles, streaming, and post-process costs independently.
- Expose resolution, upscaling mode, frame generation where supported, field of view, quality presets, HDR, and motion options.

## QA acceptance tests

1. Staff archetype: light, charged, counter, dodge, and spell inputs complete without dropped actions at 30/60 fps.
2. Every boss action is readable in a no-lock camera and in a camera-constrained run.
3. A focus charge never becomes impossible to fill or spend after 10 repeated encounters.
4. Resting restores defined resources, respawns normal mobs, preserves boss flags, and rolls back safely on crash.
5. Spirit form cancels only in defined states and cannot bypass a boss's invulnerable state.
6. Journal reveals encounter biography only after the configured discovery condition.
7. Save, quit, reload, and restore cloud save preserve inventory and quest state.
8. HDR/off-HDR, wide-screen, ultrawide, and 16:9 crops keep HUD and boss telegraphs visible.
9. 130 GB disk planning excludes source-media assets and leaves a 10–15% runtime update reserve.
10. No exact named franchise character, costume, weapon, icon, or screenshot layout appears in shipped text or assets.

## Staged implementation prompts

### Stage 1 — Prototype foundation

> Create a prototype for an original, single-player mythic action RPG. Implement one third-person pilgrim, a staff, three light attacks, one charged heavy attack, dodge, guard/counter, focus charge, and a rest shrine. Use graybox forests and stone architecture. Preserve the staff's reach in the data model and implement hit-stop, stamina-independent hit reactions, input buffering, and 30/60-fps testing. Do not copy named characters or protected designs.

### Stage 2 — Combat resource

> Add one original focus resource with documented gain and spend rules. Implement two spells: one temporary restraint and one reposition/deflection. Add a short-burst spirit form with no permanent unlock and one visible exit condition. Build a debug HUD for state, cooldown, charge, invulnerability, and cancel window.

### Stage 3 — Encounter architecture

> Implement a utility-action AI for three original enemies: an armored wallbreaker, a mist duelist, and a root sentinel. Define approach, evade, ranged setup, punish, and recovery actions. Add posture, range, angle, terrain, and health inputs. Expose action and recovery values to data tables.

### Stage 4 — Boss vertical slice

> Create one original forest boss with at least three phases, posture-driven wounds, two arena hazards, one enrage transition, and two counterable actions. Use silhouette, impact, and audio telegraphs. Add checkpoints, journal unlock, and a rematch path while keeping the boss biographical text spoiler-aware.

### Stage 5 — World and traversal

> Build three linked regions: wet forest, ruined mountain shrine, and stone valley. Include vaults, narrow climbs, jump gaps, winding paths, hidden shrines, weather changes, and readable landmarks. Keep all named lore original.

### Stage 6 — Progression and economy

> Add Essence, memory fragments, rare crafting materials, staff ranks, two spell ranks, curio slots, and a lossless respec option. Implement rest inventory/refill rules and journal rewards. Define all economy values in spreadsheets/data tables rather than code constants.

### Stage 7 — UI and presentation

> Build a restrained combat HUD, boss health/status panel, loadout screen, map, rest menu, and spoiler-aware journal. Add key rebinding, subtitle, camera, FOV, vibration, reduced-flash, and difficulty accessibility options. Validate with controller and keyboard.

### Stage 8 — Audio and environment

> Implement regional ambience, staff/contact sounds, defensive cues, focus/spirit activation, and two boss phases. Create wet, foggy, and ember-lit environment variants with quality-scaled fog and particles. Prioritize telegraph readability.

### Stage 9 — Persistence and build

> Implement versioned save slots, inventory, journal, shrine, boss, and quest-state persistence. Add interrupted-save recovery and platform-quality settings. Create a 30/60-fps capture suite and package a 130 GB-class disk-plan warning without claiming more about engine/storage requirements.

### Stage 10 — Release QA

> Run the acceptance tests above. Verify that all assets, names, icons, and prompts are original and do not reproduce protected folklore adaptations or exact source-game content. Produce a discrepancies report for release dates, platforms, requirements, and unresolved patch behavior.
