# Honkai: Star Rail — Implementation-Oriented Dossier

> Dossier based on the researched store, first-party, technical, world, art, and source pages, reviewed 2026-12-17. It is an original implementation brief, not a reconstruction of a protected game.

## Global guardrail

**Build an original interstellar science-fantasy RPG with team turn-based combat and world-hopping progression.** Retain only broad concepts: an express-like transit hub, distinct planets, crew ensemble, enemy weaknesses, and rotating live modes. Do not copy names, factions, Aeon concepts as protected expression, trains, character designs, costumes, UI, battle presentation, music, dialogue, maps, or exact mechanics. Invent all symbols, lore, organizations, traveler roles, and encounter language.

The public snapshot showed Version 4.7 on 2026-12-17. Its Aha and Planarcadia references are version-specific and must not be treated as permanent design.

## Original visual, UI, and character style

- Combine high-speed transit infrastructure with each planet's own architecture, climate, and culture.
- Create clear character archetypes and silhouettes through new costume language and readable role markers.
- Design turn-order, team, skill, target, weakness, and reward screens with accessible iconography and controller parity.
- Avoid celestial-grail, Aeon, or existing faction visual signatures; invent new systems and icon families.

## Theme and narrative

An expanding crew travels a self-contained route, encountering an original cosmic threat and choosing how to resolve local societies' problems. Use chapter arcs, companion bonds, and a recurring transit hub. Keep the central story and episodic missions modular. Never expand lore beyond sourced official baselines.

## Itemization, acquisition, and gacha economy

Create original roster, equipment, relic-like, currency, and account progression manifests. Store copy confirms team composition, weakness break, follow-ups, and damage-over-time at feature level, but not formulas or banners.

Rules:
- Publish dropped rarity, upgrade, duplicate, exchange, pity/guarantee, hard-currency, and event-shop data.
- Separate permanent from limited acquisition and preserve audit logs.
- Keep purchase/earn/convert sources explicit.
- Monetization boundary: optional character/equipment economy must use lawful disclosures, odds, parental controls, purchase receipts, spending limits, and no hidden pressure; consent and age gates remain jurisdictional requirements.

Unknown: turn order, speed, toughness/break values, ultimate and skill costs, team size, relic set rules, and gacha pity.

## Combat and turn/system mechanics

Implement an original queue-based system with:
- action order and turn modifiers;
- one or more roles per party member;
- element-like or force-like weakness tags;
- break/stagger, follow-up, and repeated-effect systems;
- visible action cost and target preview.

The official store supports weakness break, follow-ups, damage-over-time, and team matching only as labels. Do not assign values or exact interactions without testing and approved specifications. Use data tables for statuses, priority, speed, action points, break thresholds, counter states, and immunity.

## Exploration

Create a hub-and-world system: an explorable transit station, mission districts, puzzle spaces, optional routes, collectibles, combat encounters, and management or mini-game modules. Puzzle complexity must be authored independently and support accessibility.

## Progression

Track player, crew, equipment, relic-like gear, skills, route unlock, and season content. Separate account earnings from character-specific investment. Version balance and unlock requirements. Live events, management, minigames, and endgame modes must be feature-gated by tested availability.

## Multiplayer and co-op

No confirmed co-op mode was established. If social multiplayer is in scope, specify hosted challenges, asynchronous assists, shared lobby activities, or co-op encounters explicitly. Define discovery, region, party, ownership, loot, progression, and anti-cheat rules. Do not imply cross-platform parity until tested.

## Naming

Invent transit, faction, world, character, stat, currency, equipment, and status names. Build a localization and trademark review list. Use terms to describe gameplay states, never as substitutes for existing protected brands.

## Physics, movement, camera, and controls

Use exploration with third-person movement or a scene-directed action mode, plus zoomed and target-confirmed battle cameras. On exploration maps, support sprint, interact, jump/ledge, puzzle, and vehicle/ride verbs where designed. In combat, ensure target validity, camera cutaways, queue interruption, and remappable keyboard/controller/touch controls.

## Audio

Create original exploration themes and faction motifs, then connect them to a dynamic battle and menu mix. Use VO as a data-driven localized layer with subtitle, lip-sync, accessibility, and mixing options. Do not recreate copyrighted music or signature arrangements.

## Lighting, environment, and weather

Give each world a distinct light model and environmental signature: station interiors, alien surfaces, weather, industrial haze, and local hazards. Use clear telegraphs and avoid sensory overload.

## Persistence

Persist crew selection, action unlocks, gear, currencies, quest state, event progress, and settings. Use versioned schemas and server reconciliation. Define account migration, cloud save, privacy, rollback, restore purchases, and corruption handling.

## Performance

No current PC/Android requirements or engine details were established. The Apple US listing displayed 3.9 GB app size and iOS 13+, iPadOS 13+, visionOS 1+ only; it is a regional app-size snapshot, not a universal install or final build target.

Set budgets for mobile and PC, including memory, shader variants, texture resolution, battle sequence streaming, GC spikes, save payload, and loading. Test warm/cold starts and patch cache growth.

## QA and acceptance tests

Verify action order, speed tie-breaking, weakness/break, follow-ups, over-time effects, immobilize/stun, ultimate and energy, team composition, AI, event gates, pity ledgers, and account/server rollback. Add touch/controller remapping, subtitle/VFX, localization, privacy, refund, anti-cheat, and platform parity tests.

## Monetization boundaries

No loot-box presentation, odds, or pricing may be added to the build without approved product rules and jurisdiction-specific notices. Free progression must remain possible for all core modes. Avoid deceptive bundle countdowns, duplicate pressure, or purchase dark patterns.

## Phased build plan

1. **Prototype:** one original transit hub, one destination, five crew archetypes, and a turn queue.
2. **Vertical slice:** three worlds, weakness/break, follow-up, DOT, equipment, one endgame, and live event shell.
3. **Systems expansion:** economy, pity ledger, relic-like progression, management/minigame framework, social.
4. **Content pass:** story, VO, localization, VFX, art, and accessibility.
5. **Platform/live QA:** privacy, receipts, refunds, anti-cheat, service resilience, patch migration.
6. **Operations:** timed events, balance, new crew, worlds, and deprecation.
