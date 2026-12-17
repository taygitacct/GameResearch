# Infinity Nikki — Implementation-Oriented Dossier

> Dossier based on all researched Infinity Nikki pages, with source details and the 2026-12-17 review snapshot preserved. The brief is for a new fashion-exploration game, not a copy of protected characters or scenes.

## Global guardrail

**Build an original whimsical open-world collection game where outfits grant activity-specific abilities.** The broad source-supported anchor is a fantasy journey with exploration, puzzles, platforming, crafting, photography, home design, and optional co-op. Invent protagonist, companion, world, costume forms, icons, UI, story, and fashion language. Do not copy named characters, exact outfits, Miraland-specific symbols, logo, pose, or screenshot composition.

## Original visual, UI, and character style

- Favor original storybook geometry, crafted detail, readable fabric motion, and exaggerated scale without reproducing existing designs.
- Ability outfits are original functional archetypes. Communicate function using modular patterns and effects.
- UI should clearly separate wardrobe, ability slot, collection, crafting, camera, building, map, party, and store areas.
- Support avatar calibration and accessibility, including fabric color alternatives, motion, contrast, and color-blind-safe indicators.

## Theme and narrative

A traveler and companion arrive in a region where local stories and natural phenomena interact. Link main chapters to crafting, ability discovery, photography, puzzles, and community service. The Steam snapshot names Cicia/Ceremius and a Cicia chapter, but those are version-specific and must not constrain the original game's geography.

## Itemization, acquisition, and gacha economy

The research confirms ability outfits and clothing collection as feature concepts, not exact unlock/craft rules.

Implement:
- outfit pieces, ability skills, crafting materials, dyes/pattern modules, set bonuses, and home items;
- independent cosmetic and progression inventories;
- transparent acquisition paths: quests, exploration, crafting, events, shops, or approved randomization;
- data-driven probability, duplicate, pity, exchange, and storefront manifests.

Monetization boundary: no manipulative blind-box layout or hidden cost. Disclose prices and rates, enforce spending controls and parental consent where required, preserve non-purchase styling and progression, and provide clear refund/purchase status.

Unknown: exact outfit skills, cooldown/stamina, collection scoring, co-op drops, banner rates, pity, and crafting costs.

## Combat and elemental/system mechanics

Combat is a sampled store feature, not a rules specification. If included, define original action options: contact, evasion, charged ability, boss pattern, and outfit power. Keep styling, collection, and combat progression logically separate unless design testing proves a connection. Add damage, stun, elemental-like tags, cooldown, stamina, and enemy weakpoints only to a documented original design.

## Exploration

Build scenic open regions with climb/jump/hover, puzzles, crops/fish, resource gathering, NPC requests, photography targets, and discoverable routes. Track stamina or energy only if it improves the economy. Region streaming should avoid objective overload and preserve cozy pacing.

## Progression

Track account, story, region reputation, outfit ability levels, crafting recipes, photo collection, wardrobe, home, companion, and co-op achievements. Separate cosmetic XP from power progression to avoid mandatory monetization.

## Multiplayer and co-op

The Steam listing advertises cross-platform multiplayer/co-op and a Floating Island, but does not establish party size or shared activity scope.

Define a party size and host model, and explicitly support or disable city/story/quest, puzzle, combat, crafting, home, and loot synchronization. Build server-authoritative inventory and safe permission controls. Add party privacy, reporting, harassment, and noninteractive photo/share controls.

## Naming

Invent region, material, creature, outfit, ability, currency, and chapter names with localization and near-match checks. Keep "Nikki" and "Momo" only in attribution, not as implementation names.

## Physics, movement, camera, and controls

Provide responsive third-person movement, sprint, jump, glide, swim, climb, ledge, dress-tail/fabric simulation, and grounded photo pose controls. The camera needs orbit, first-person photo, lock framing, auto-return, collision, and accessible motion options. Support controller, keyboard/mouse, touch, and remapping. Cloth and animation must remain readable under low latency.

## Audio

Use light, regional orchestration and environmental layers for wind, fabric, water, wildlife, crafting, and UI. Implement original composition and voice lines. Capture volume categories, captions, lip-sync, and sound-effect-only modes.

## Lighting, environment, and weather

Design distinct regional light identities, magical materials, dynamic skies, indoor lighting, and weather. Avoid dependency on bright star effects that trigger photosensitivity. Use UE5 only as the disclosed PC engine family; exact engine build and rendering configuration are unknown.

## Persistence

Version save/wardrobe/camera/home data, including outfit slots, recipes, crop/fish state, quest flags, photo metadata, co-op ownership, store entitlements, and privacy settings. Add cloud conflict and server reconciliation rules. Define deletion and account unlink behavior.

## Performance

Steam lists Windows 10 22H2, 16 GB RAM, 60 GB storage, and minimum/recommended GPUs varying as GTX 1060/RX590/Arc A380 through RTX2060/3050/RX5700XT/ArcA580. It is PC metadata, not a benchmark.

Add quality tiers for foliage, shadows, cloth, cloth physics, particles, translucency, resolution, and streaming. Target 30/60 fps only after hardware-specific validation. Exact UE5 build/APIs, save paths, and file formats are unknown.

## QA and acceptance tests

Test all ability outfits, crafting, stamina/cooldowns, puzzle checks, collection, styling, home building, photo metadata, co-op authority, privacy/reporting, platform cross-save, account linkage, purchase receipt, 16 GB memory, low-storage behavior, graphics scaling, and kernel anti-cheat behavior.

## Phased build plan

1. **Prototype:** three original ability outfits, traversal puzzle, simple combat, camera, and collection.
2. **Vertical slice:** two regions, quests, wardrobe/craft, home space, photo mode, and a networked social session.
3. **Systems expansion:** full progression, co-op permissions, events, economy, and live store.
4. **Production:** character/region art, VO, cinematics, localization, clothing/accessibility, and performance.
5. **Certification:** PC and target platforms, anti-cheat, privacy, purchases, moderation, and account restoration.
6. **Live operations:** regional releases, outfits, events, economy tuning, and migration.
