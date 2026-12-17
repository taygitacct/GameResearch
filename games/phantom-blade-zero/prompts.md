# Phantom Blade Zero — Implementation Dossier

> Purpose: A non-imitative implementation brief built from the researched profile, with explicit uncertainty for future release and one-documented patch snapshot.

## Evidence basis and guardrails

- Source baseline: [overview](overview.md), [gameplay and systems](gameplay-and-systems.md), [world and characters](world-and-characters.md), [technical profile](technical-and-assets.md), [art direction](art-direction-and-visual-references.md), [sources](sources.md), and [research questions](research-questions.md).
- The public baseline supports a single-player wuxia-fantasy action/RPG, combo combat, dodge/deflection/counters, an arsenal framed as more than 30 primary weapons and 20 Phantom Edges, exploration, a 66-day narrative timer, and a patch-controlled build.
- Exact release, console, Epic, combat, economy, enemy, and patch behavior remain incomplete. Preserve the official 29 October 2026 versus Steam 28 October 2026 discrepancy.
- Version 1.0304629 is a publisher patch snapshot, not independent verification.
- Originality rule: invent the protagonist, martial world, factions, locations, equipment, 66-day mechanic, and visual motifs. Do not copy named characters, exact costumes/weapons, the "kungfupunk" label as franchise identity, or known screenshot layouts.

## Vision and art direction

Create an original **martial-fantasy action-RPG** blending precise hand-to-hand combat, ritual machinery, damp timber architecture, folk horror, and industrial ruin. A time-bounded protagonist investigates a conspiracy while their body/guaranteed fate alters available techniques.

- Palette: charcoal, mist teal, tarnished iron, deep red, and limited lantern/ember orange.
- Silhouette: narrow, fast combatants with one clear weapon form and a readable empty-hand stance.
- Environment: rain-worn courtyards, tiled roofs, flood bridges, village palisades, carved halls, and mechanical sites.
- Action cues: short curved trails, restrained sparks, and impact shadows; never obscure the opponent's next motion.
- Build cultural motifs with independent research rather than recycling exact game signifiers.

## UI

- Combat: health, focus/vitality, Sha-Chi-like **Chronicle Energy** only with an original name, current stance, guard, weapon, consumables, and transformation/edge state.
- Time: a separate, unobtrusive countdown or narrative objective tied to the actual design, not copied from the 66-day premise.
- Enemy: name only when known, health segments, posture, and one state icon.
- Loadout: primary weapon, secondary/Phantom-Edge-style skill slots, armor, talismans, quick consumables, and assist settings.
- Journal: quests, locations, factions, encountered enemies, patch data, and spoiler-gated lore.
- Text and accessibility: subtitle size, contrast, aim, camera, volume, vibration, color, and flash controls.

## Character silhouettes and properties

Create five original archetypes:

- Cursed courier: fast, medium build, narrow weapon; narratively bounded resources.
- Bastion practitioner: broad stance, shield/gauntlet silhouette, guard pivot.
- Thread-master: tall puppet-like posture, corded weapon, delayed attacks.
- Masked ritualist: asymmetrical mask, summon/zone pressure, low mobility.
- Mechanized foe: industrial plates, exposed springs, predictable hydraulic telegraphs.

Implement a consistent `head`, `weapon`, `stance`, and `color accent` profile for each to ensure combat clarity.

## Theme and narrative

- The protagonist's remaining time creates urgency and mechanically unlocks limited transformations or restorations.
- The conspiracy story is told through districts, faction questions, and active hunt objectives.
- Every boss encounter can reveal an old oath or a conflicting faction motive.
- Folk-horror elements should come from original legends and environmental consequences.
- Patch notes and story changes need version markers; do not rewrite unresolved future plot facts.

## Itemization and loadouts

- Create 30+ primary weapons only after 30 distinct move/stance designs exist; avoid a marketing count without distinct implementation.
- Weapon categories: direct cut, reach, paired, blunt, ranged, fan-like tool, defensive/utility, and industrial implement, all with original identity.
- Skills/edges: summoned action, stance shield, reach strike, resource restoration, crowd control, or mobility.
- Armor/talismans: a small set of passive slots, no filler loot; every effect has a visible combat or narrative trigger.
- Upgrade resources: Bronze Essence-style name replaced; separate skill, weapon, armor, and quest currencies.
- Edition rewards: cosmetic/early unlock only unless progression can also earn the item.

## Combat loop

1. Light and strong chains establish spacing and posture.
2. Dodge, sidestep, guard, or deflection generates a resource or counter opening.
3. Phantom-edge/skill action creates a high-value trade.
4. Weapon/stance switch changes the route; it must not be instant invulnerable without explicit assist or design.
5. Finish boss phases with a fatal execution only if execution resources and camera behavior are defined.

Implement action cancellation rules, guard side/height, sidestep invulnerability, hit-stop, stagger, camera lock, and assist options in data. Patch-driven values such as a sidestep window must be versioned.

## Encounter systems

- Each arena has one spatial rule: rain, flooded ground, bridge, hanging cords, lanterns, machines, or narrow stairs.
- Add elite roles: opener, defender, ranged, ritual, puppet, and boss.
- Break and stagger states consume a shared posture resource with visible thresholds.
- Bosses use sequences and environmental reactions instead of random invulnerability cycles.
- Exploration encounters can include traps, mechanisms, hidden passages, and story discoveries.

## Boss and mob AI

- Utility inputs: range, angle, player guard, stance, resource, consecutive hits, environment, and player camera.
- Utility outputs: gap close, retreat, guard break, area control, summon, overhead, low cut, and recovery.
- Boss phases alter move pools and arena; do not only increase damage.
- Seven-fighter content is a choreographed encounter only if authorized; otherwise implement 2–3 coordinated elites with a solo player.
- Puppetry/cord mechanics are visualized by tether direction and must not confuse hitboxes.

## Progression and economy

- Quest currencies: mission reward, collection memory, and shard/amber-like crafting resource, all original.
- Weapon and armor upgrades require transparent rank graphs.
- Skill resources and edge costs: data-driven, with a documented exchange/restoration rule.
- New Game+ should be a separate reward/content state, not a silent rebalance.
- Collections and achievements share a stable ID to prevent quest or reward duplication.
- Never use edition exclusivity to make core progression impossible.

## Traversal

- Link village, courtyard, workshop, forest, underground, and memorial regions.
- Provide short climbs, ladders, environmental mechanisms, hidden passages, and spirit shortcut doors.
- Avoid a large empty open world unless the project budget explicitly supports it.
- Fast travel should occur at named resting/signature nodes and preserve quest/arena state.

## Multiplayer

- The current public baseline is single-player. Do not add co-op without a separate product decision.
- Test the future if it is ever approved: party synchronization, boss AI authority, revive, loot, save ownership, and assist settings.
- Do not present Steam features such as achievements/Cloud/Family Sharing as proof of Epic or console parity.

## Naming

- Use original martial-order, artifact, location, and enemy names.
- Keep source-language and transliteration separate.
- Avoid the names Soul, Mó Yuan, Bastion of Mó, Lady of the Veil, Memory Flower, Sha-Chi, or exact S-GAME terms if this dossier is used to build another IP.
- Preserve trademark collision and historical term review.

## Physics

- Weapon mass influences impact, knockback, stamina/energy, and stepback.
- Cloth, cords, chain, and puppet parts use visual-only constraints unless gameplay definitions are authored.
- Water, mud, wood, metal, and stone effects use separate impact, footstep, and slip rules.
- Unreal Engine 5 is reported publicly; do not infer specific engine features or implementation in the absence of an engine design.

## Controls and camera

- Keyboard/mouse and controller; remap every combat action.
- Camera lock-on, target switch sensitivity, strong/automatic assist, normal attack assist, and no-assist modes.
- Guard Stance sidestep should expose a stated invulnerability window and no permanent assist advantage.
- Default: move, dodge/sidestep, guard, lock-on, primary attack, strong attack, edge/skill, execute, interact, and weapon switch.
- No-mouse target switching option, adjustable sensitivity, camera dead zone, and reduced shake.
- The patch-reported mouse lock-on sensitivity is versioned, not assumed present across Epic/console builds.

## Audio

- Steel, rain, wood, silk, chain, ritual, and mechanical sound families.
- Strong/deflect/guard and fatal-execution cues must have independent priority.
- Boss phases use musical state, sound cue, and silhouette changes rather than volume alone.
- Mix dialogue, subtitle, combat cues, environmental ambience, and music separately.
- All lore-critical story cues should have text alternatives.

## Lighting, environment, and weather

- Rain: local wet reflections, puddle caustics, and reduced horizon detail.
- Village: warm lantern accents, smoke, muddy roads, palisades, and golden-hour haze.
- Interior: carved timber, hanging cords, mechanical wheels, and ember pockets.
- Mist: depth and scale, with fog caps and enemy silhouette priority.
- Ray tracing/DLSS/DLSS 4/MFG are reported features or future targets, not proof of all-platform parity.

## Persistence and performance

- Steam/PC requirements: 145 GB and SSD as dated listing targets, not console or Epic requirements.
- Memory, patch download, and shader-cache behavior are versioned.
- Save journal, quest, collectible, weapon, skill, equipment, patch state, accessibility settings, and New Game+ separately.
- Cache shader files out-of-band and validate corrupted shader/mod conflict recovery.
- Support 1080p/30, 1440p/60, and ray/path tracing targets only if hardware tiers and independent results exist.
- Keep a 10–15% storage reserve and test post-patch updates.

## QA acceptance tests

1. The same combat chain works at 30/60 fps with no lost input or guard damage.
2. Every dodge/guard/sidestep window is visible in debug and in a no-UI combat test.
3. Lock-on switching and mouse sensitivity have independent values and disable/enable as designed.
4. Every primary weapon has distinct reach, stance, strong action, recovery, and edge interaction.
5. Boss phases use data-defined health or posture thresholds and cannot skip their defined telegraph.
6. Patch values for Sha-Chi/energy, edge cost, and named skills are documented with build IDs.
7. New Game+ cannot duplicate achievements, quest rewards, collectibles, or edition unlock claims.
8. Save/quit/reload restores current arena, quest, inventory, and camera assist settings.
9. Steam, Epic, PS5, and any future platform are separately labeled for features and requirements.
10. Release-date text resolves to a documented convention and no exact franchise/costume/weapon names remain.

## Staged implementation prompts

### Stage 1 — Wuxia combat core

> Create an original single-player third-person martial-fantasy combat prototype. Implement three weapon archetypes, dodge, sidestep, guard, parry/counter, light/strong chains, a lock-on camera, and a short-burst skill. Define all invulnerability and cancel values in data. Do not copy named styles or exact source armor/weapons.

### Stage 2 — Combat assist and camera

> Add camera assist modes, mouse target switching with sensitivity and disable, controller target switching, no-lock fallback, and a debug view for hitbox, angle, range, posture, and guard. Ensure disabling assist never removes normal user camera adjustment.

### Stage 3 — Resource and skill system

> Implement a visible original combat resource, five edge/skill actions, guard stance, sidestep, weapon switch, and cooldown/recovery. Version all values and add tests for restore, cost, and resource overflow.

### Stage 4 — Exploration

> Build a graybox village, courtyard, bridge, carved interior, and mechanical hall. Add hidden passages, mechanisms, rest nodes, short jumps/climbs, and one fast-travel route. Create three collectible and quest flows.

### Stage 5 — Encounter AI

> Implement utility-driven enemies for a defender, duelist, ranged controller, ritualist, and mechanized mob. Include coordinated attacks, no-clipping, recovery, and a shared posture system. Record each decision in a debug log.

### Stage 6 — Boss vertical slice

> Build an original rain-and-fire boss with 3 phases, 2 arena hazards, guard breaks, one summon/ritual mechanism, and a final cinematic fallback. Ensure every impact and phase cue works without lock-on or a single color.

### Stage 7 — Progression and economy

> Add weapon ranks, armor slots, talismans, three currencies, memory collectibles, quest rewards, early-unlock equivalence, and New Game+. Build a CSV or database-backed economy and test every reward once per save state.

### Stage 8 — World and narrative

> Create one original conspiracy with a protagonist, faction, 66-day-style optional timer if approved, named locations, NPC witnesses, and spoiler-gated endings. Keep all lore facts separate from trailer or marketing interpretation.

### Stage 9 — UI/audio/performance

> Implement combat HUD, boss status, journal, loadout, map, subtitle, camera, assist, graphics, and storage settings. Add steel/rain/wood, guard, skill, and boss-audio cue families. Build 30/60-fps and quality presets.

### Stage 10 — Release QA

> Run all acceptance tests, produce platform/edition/build matrices, and verify the 28/29 October discrepancy is not silently normalized. Inspect patch 1.0304629 values only as a dated snapshot. Remove any protected character, costume, weapon, logo, or screenshot-copying risk.
