# NTE: Neverness to Everness — Implementation-Oriented Dossier

> Dossier based on all researched NTE pages, reviewed 2026-12-17. It is an original urban-supernatural game brief, not a recreation of protected setting, characters, outfits, UI, or media.

## Global guardrail

**Build an original supernatural urban RPG combining anomaly investigation, vehicle travel, social systems, and team combat.** Use broad findings—city districts, commissions, companion cast, homes, transit, and unusual hazards—as systems prompts. Invent the city, anomalies, factions, names, vehicles, UI, map, events, and character designs. Do not use or closely reproduce existing posters, exact character silhouettes, weapons, named factions, or art.

Steam lists a 7 July 2026 release, while the title appears as “Neverness to Everness” on the official site. Retain both naming variants only in source notes and cite Version 1.5 as a dated storefront snapshot.

## Original visual, UI, and character style

- Create a dense original city in which ordinary transit and commerce meet abnormal phenomena.
- Use faction colors and readable investigation symbols that are new and localization-safe.
- UI: commission board, anomaly journal, squad, route/transport, home, social, event, inventory, and combat readiness.
- Characters should have distinct visual roles and readable silhouettes without copying sampled posters or role archetypes.

## Theme and narrative

The player works for an original investigation shop on an unlicensed or regulated commission track. The central mystery concerns the city's unstable zones and its institutions. District arcs connect residents, anomalies, faction conflict, and personal motives. Mark any plot revelations as spoilers.

## Itemization, acquisition, and gacha economy

The public evidence does not confirm character acquisition, banners, currency, pity, or progression formulas.

Define:
- account, character, skill, equipment, vehicle, home, and social/commodity progression;
- deterministic quest rewards plus limited, rotating, and random reward tables;
- probability, pity, duplicate, conversion, currency, inventory, and starter-pack manifests;
- exact entitlements for paid starter/core expansions.

Monetization boundary: clearly price and label paid packs, disclose random rewards, enforce regional age/parental/purchase controls, preserve essential story progression through earned paths, and avoid loot pressure or false scarcity.

## Combat and elemental/system mechanics

No stable official combat rules or team size were found. Implement only an approved original loop: anomaly investigation, target analysis, action combat, companion roles, and encounter rewards.

Before coding, define:
- party and swap rules;
- basic/special/evasive/dodge/assist actions;
- anomaly tags, resistance, weakness, status, stagger, or disruption;
- enemy phases and encounter authority;
- equipment and skill upgrades.

Do not infer abilities or weapons from character posters.

## Exploration

Implement districts with traversal routes, shops, commissions, anomalies, transit, vehicle driving, homes, and social spaces. Separate city data from instance data. Make Ghost Train-like transit an invented network with time, route, fare, and fast-travel rules. Unknown: system limits or shared services.

## Progression

Track license/rank, commission reputation, companion trust, equipment, anomaly library, vehicle, home, city logistics, currencies, and event status. Decouple cosmetics and convenience from essential combat progression.

## Multiplayer and co-op

Steam lists single-player and online co-op, but no party limit or shared activity scope.

Define lobby, party cap, host/migration, dungeon vs. city activity, ownership of quest and loot, social-space permission, instancing, and server reconciliation. Add a Perfect World-like account requirement only if the actual backend and jurisdiction are chosen; verify ACE use and privacy implications.

## Naming

Create original city, district, organization, character, anomaly, commission, transit, vehicle, currency, and status names. Preserve title-name variants in sources only. Run trademark and localization checks.

## Physics, movement, camera, and controls

Support walking, sprint, vault, climb, swim/vehicle where approved, target lock, combat combo, aim, dodge, and companion assist. Build third-person default, photo/cinematic cameras, aim assist, camera collision, and accessible sensitivity. Support keyboard/mouse and controller; platform and touch parity is unknown.

## Audio

Use district-specific music, anomaly sound signatures, city ambience, transit, shop, combat, and VO buses. Make hazard sounds spatial and accessible through visual indicators and captions. Avoid linking specific voices or cues to protected expressions.

## Lighting, environment, and weather

Use realistic contemporary city lighting plus a distinct anomaly rendering language. Separate anomaly readability from screen-flash risk. Add day/night, rain/fog, traffic, interior, and district presets. Weather must affect visuals and gameplay only with explicit rules.

## Persistence

Persist account, character, inventory, city flags, commissions, anomaly state, vehicle, home, social, event, and co-op data in versioned schemas. Define server authority and offline resume. Include purchase, privacy, moderation, delete, restore, and rollback behavior.

## Performance

Steam publishes Windows 10 64-bit, 16 GB minimum/32 GB recommended, GTX1660/Radeon5600/AdrenoX1 or RTX3060/Radeon6700/AdrenoX2, DirectX11/12, 110 GB storage. It is storefront metadata, not a benchmark.

Create quality tiers for city density, traffic, shadows, reflections, draw distance, effects, texture, and streaming. Measure Snapdragon/Windows arms only from approved test devices. Exact engine/APIs/file formats are unknown.

## QA and acceptance tests

Test every district, commission state, party size, vehicle, home permission, inventory/loot, gacha ledger, event expiry, account migration, purchase, anti-cheat, network split, camera collision, localization, and controller. Verify 110 GB storage and memory tiers with production assets.

## Phased build plan

1. **Prototype:** one district, anomaly commission, companion party, vehicle, and team combat.
2. **Vertical slice:** investigation loop, home, transit, social, shops, one boss, co-op lobby.
3. **Systems expansion:** economy, character acquisition, progression, event/calendar, city logistics.
4. **World pass:** remaining districts, factions, narrative, VO, art, and accessibility.
5. **Live QA:** certification, anti-cheat, purchases, privacy, moderation, rollback.
6. **Operations:** event cadence, anomalies, new districts, balance, and migrations.
