# Pokémon Legends: Z-A — Implementation Dossier

## Purpose and evidence boundary

This dossier translates a researched real-time creature-RPG baseline into an original implementation plan. The target keeps the independently useful structure: a modern urban district, constructed nature zones, real-time battles, daytime exploration/preparation, nighttime ranked encounters, partner choices, customizable movement, and episodic mega-like transformation. It does **not** copy Lumiose, Pokémon, character names, exact creatures, signatures, UI, or assets. Base-game and DLC content must remain separate. Edition and platform facts: Nintendo Switch and Switch 2 Edition, with stated Switch 2 resolution/frame-rate improvements but no numeric targets; 2–4 local/online battle support in the researched listing; 1-player single system; Switch Online required for online play; an external transfer service; and paid Mega Dimension-like DLC boundaries. Numeric tuning, all encounter tables, full cast relationships, and performance targets remain open.

## 1. Guardrails

- Invent all districts, landmarks, creatures, NPCs, factions, abilities, and visual marks.
- Separate **Base**, **Edition Add-on**, **Free Update**, and **Paid DLC** content with content IDs and save migrations.
- Keep partner choice, player appearance, and companion/friend choice independent of fixed canon identity.
- Do not present a numbered performance claim unless it comes from an edition-specific measured build.
- Use data-driven move timing, area, cooldown, range, capture chance, and escalation rules; no marketing-only tuning.
- Separate capture success from lowering a target's conflict state or stealth.
- Rogue transformation conflicts, rank promotion, and wish/story goals must be modular scripted systems.
- Preserve unknown city/cast details as unresolved, not invented lore.
- For DLC, require ownership of the base edition and record post-base-game progression before activation.

## 2. Original art and UI style

Build a contemporary urban action-RPG with artful transit lines, clean concrete, planted terraces, and warm public interiors. Use a high-readability creature-exposition style: round-shouldered silhouettes, saturated but distinct elemental colors, clear attack volumes, and no exact franchise inspiration.

UI:
- Compact world HUD; world markers for districts, partner actions, safe points, and bounty/rank events.
- Separate capture aim reticle, target intent, move cooldown, creature switch, and bond/transformation meter.
- Rank panel shows current tier, points, bonus objectives, and promotion requirements.
- Accessibility: scalable text, aim snapping, aim assist options, target filtering, captioned battle cues.
- Use text and icons for move area/targeting and no red/green-only state indicators.

## 3. Theme and roster

Theme: a newly redeveloped “Vesper City” where shared habitats reconnect people and wildlife. Night districts become controlled challenge zones through boundaries and civic event rules.

Original cast groups:
- The playable traveler.
- One selectable companion and one alternate NPC friend.
- Habitat stewards.
- Civic redevelopment officials.
- Challenge-ladder rivals.
- Independent merchants and researchers.
- A small roster of original creature families for partners, wild zones, rogue conflicts, and DLC habitats.

Partner roster has three visually distinct base entities with different ecology and utility. Each entity has ID, regional form, move list, bond state, habitat, capture condition, and visual variant.

## 4. Itemization and systems

Core consumables:
- Capture ovoid
- Healing tonic
- Bond resin
- Zone ticket
- Sponsor permit
- Stealth lure
- Target-priority decoy
- District repair kit

Equipment:
- Traversal harness
- Throwing and aim modules
- Creature-switch module
- Civic scanner
- Bond/keystone-like but original transformation component

Use:
- Crafting or purchase prerequisites with transparent quantities.
- An inventory with stack limits, durability if needed, and account-item flags.
- Creature move/ability unlocks separate from cosmetic outfit state.
- Merchants, rank rewards, and district activities feed the economy rather than a real-money shop baseline.

## 5. Gameplay loop

Day:
1. Receive a district objective or open incident.
2. Explore a wild/shared habitat.
3. Scout, hide, battle, or capture original creatures.
4. Prepare a team and spend currency on consumables/upgrades.
5. Repair or improve a district service.

Night:
1. Enter a boundary-controlled challenge zone.
2. Earn encounter points through victories and bonus-card conditions.
3. Upgrade a rank permit by defeating rivals or fulfilling objectives.
4. Complete a promotion battle.
5. Advance rank and unlock new district content.

The loop should support both returnable rank progression and persistent story/world changes.

## 6. Mechanics

Real-time battle:
- Player moves, locks targets, switches creatures, issues moves, dodges, and interrupts.
- Every move has cast, travel, active, recovery, range, area, cooldown, and cancellation fields.
- A move server or replay engine validates state transitions.
- Surprise from stealth can alter opening initiative or accuracy.
- Low-health capture is a separate weighted probability with explicit modifiers.
- Creature switching has invulnerability only if configured, and must reveal the duration.

Stealth and capture:
- Sight cones, hearing, cover, line of sight, and scent/noise states.
- Fleeing targets choose safe routes.
- Capture uses aim quality, target state, and consumable tier.
- Avoid random hidden values where a capture probability is meant to inform the player.

Rank and transformation:
- Rank ladder: Z to A or similarly original tier names.
- Encounter points and bonus conditions feed a rank permit/challenge ticket.
- Promotion battles are deterministic match IDs.
- Bond meter/Key resonance is an optional transformation mode, with activation, meter drain, cancellation, and one-use/return rules.
- Rogue creatures are world bosses or encounters with a defined phase transition and reward table.

## 7. Progression and economy

Progression:
- District reputation.
- Challenge rank.
- Creature bond.
- Habitat restoration.
- Move training.
- Character traversal/utility unlocks.
- Story incident completion.

Economy:
- Currency split by experience/municipal credit, battle credit, and premium-like cosmetic token only if the design requires it.
- Shops have edition/region timestamps.
- Capture and consumables must have visible recurring acquisition routes.
- DLC items must not create a non-DLC requirement unless explicitly marked and stored separately.

## 8. Multiplayer and competition

Support up to four Trainers with one-player, 2–4 local, and 2–4 online modes only if hardware/platform verification is retained. Use Nintendo account/service caveats from the source baseline, with online service requirements clearly disclosed.

Implement lobby host migration, player readiness, private code, spectator mode optional, and P2P/authoritative anti-cheat policy. Rank ladder is single-player or separate from informal 2–4 battles unless competition data says otherwise. Player and creature state must be legal-validated by the active rules snapshot.

## 9. Naming

Use an original city name, district labels, fictional creature taxonomy, and neutral rank names. Avoid Pokémon terms beyond evidence-specific documentation; use “creature,” “bond meter,” “rank permit,” and “wild habitat” in implementation. Store public names and IDs with locale-ready strings. Prevent generated names from resembling protected names or existing named cast.

## 10. Physics and handling

Use real-time navmesh/collision, gravity, jump, climb, glide, and mount/vehicle modules. Creature movement uses acceleration, turning, lateral control, inertia, knockback, and stop-on-wall options. Battle projectiles use swept collision, travel speed, and deterministic area tick. Stealth sight cones use world geometry.

## 11. Controls, camera, and audio

Controls:
- Keyboard/gamepad, Switch controller, and remappable mappings.
- Context action for throw, battle, inspect, interact, and switch.
- No motion/touch-only interaction.
- Optional aim assistance and rapid-button replacement.

Camera:
- Third-person chase with 30–70 degree vertical adjustment.
- Combat camera can temporarily prioritize two creatures and all active move effects.
- Soft collision against roofs, walls, and trees.
- World photo mode uses a separate camera and no gameplay spoilers.

Audio:
- Spatial creature vocalizations, environmental ambience, UI confirmation, move telegraphs, capture cues, rank fanfare.
- Directional high-value alerts for stealth and attack windup.
- Captions and per-category mixing.

## 12. Lighting, environment, and weather

Use a bright redeveloped city, seasonal vegetation, night contrast, and readable holographic challenge boundaries. District lighting should support safe navigation and stealth without darkening target silhouettes. Dynamic weather can affect visual tracking, traversal, and zone effects only with documented mechanics. Preserve weather state in battle replay and DLC saves.

## 13. Persistence and performance

Persist player appearance, companion choice, story flags, district reputation, rank, inventory, creature team, bond state, discovered habitats, shop state, DLC ownership, and settings.

Edition performance:
- No hard-coded resolution or FPS.
- Record target and runtime metrics on Switch 1 and Switch 2 Edition builds.
- Profile streaming across dense city zones, creature crowds, holographic barriers, and 2–4-player battles.
- Atomic save slots and cloud/save migration where platform APIs support it.
- DLC save migration must preserve the base character and world; unlocks are not deleted if DLC is disabled.

## 14. QA acceptance tests

1. Switching editions does not lose or duplicate base save data.
2. DLC content cannot activate before base campaign/post-base ownership.
3. Free updates and paid DLC are distinct in manifests and store UI.
4. All partner choices can complete the same core combat loop.
5. Stealth, line of sight, capture, and fleeing behave identically in replay.
6. Move range/area/cooldown match server and animation rules.
7. Rank permit/bonus objective/promotion match cannot grant duplicate rank points.
8. Rogue transformation start/end states persist through reconnect.
9. 2–4-player mode stays synchronized without target/area desync.
10. Unmeasured Switch 2 claims remain labeled as marketing; no invented benchmark is printed.
11. Story/roster content remains compatible with locale, region, and DLC availability.
12. Accessibility settings do not remove essential target, status, or weather cues.

## 15. Phased implementation prompts

### Phase 1 — Data and saves
“Create the Vesper City action-RPG content model with base, edition, free update, and paid DLC manifests; original NPC, district, creature, move, habitat, capture, rank, and story schemas; save migration; and unresolved/open-field conventions. Do not use protected names or species.”

### Phase 2 — City and real-time gameplay
“Build a third-person traversable city prototype with dense streets, nature habitat zones, hiding, creature capture, and a real-time 3-creature battle state machine. Include original entities and no franchise assets.”

### Phase 3 — Loop and rank
“Implement daytime preparation, wild-zone objectives, night challenge boundaries, encounter points, bonus objectives, rank permits, promotion battles, and Rogue-like transformation encounters. Make all tuning data-driven.”

### Phase 4 — Economy and city progression
“Implement shops, crafting, capture consumables, district reputation, habitat restoration, creature bond, move unlocks, and base/DLC economy boundaries. Add deterministic reward ledgers.”

### Phase 5 — Multiplayer
“Add 2–4-player local/online battle lobbies with service requirements modeled per platform, replay, reconnect, host migration, and server-authoritative move/capture validation. Keep ranked ladders isolated from the research baseline if not sourced.”

### Phase 6 — Edition and launch QA
“Profile Switch and Switch 2 Edition builds for measured frame, resolution, load, memory, and multiplayer behavior. Build accessibility, save migration, DLC gate, region, and live-update test suites. Report unknown values rather than guessing.”
