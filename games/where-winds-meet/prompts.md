# Where Winds Meet — Implementation Dossier

> Purpose: A non-imitative implementation brief derived from the sourced profile, covering a historical wuxia open world, social roles, and shared-world features.

## Evidence basis and guardrails

- Source baseline: [overview](overview.md), [gameplay and systems](gameplay-and-systems.md), [world and characters](world-and-characters.md), [art direction](art-direction-and-visual-references.md), [technical and assets](technical-and-assets.md), and [sources](sources.md).
- The baseline supports a free-to-play 10th-century-China wuxia open world, a customizable wanderer, melee/ranged/stealth builds, 20+ regions, social/lifestyle systems, reputation/law choices, co-op, guild content, PvP, cross-play/progression claims, and cosmetic-only monetization language.
- Exact faction, profession, PvP, party, account, mobile, and cross-platform rules remain version/region-sensitive.
- Steam's 14 November 2025 release date and Windows requirements are dated storefront facts.
- AI disclosure: real-time NPC text/voice and optional face generation from uploaded media are disclosed; no data processing/provider/retention details are verified.
- Originality rule: invent names, factions, professions, locations, costume systems, combat effects, and narrative. Do not copy exact named characters or screenshots.

## Vision and art direction

Create an original historical-fantasy wuxia open world in which a customizable wanderer builds reputation through martial skill, livelihood, law, and social relationships.

- Palette: dawn terracotta, jade hills, pale masonry, river blue, lantern gold, and forest green.
- Silhouette: layered robes and practical belts, with weapon shapes readable from rooftops and in crowds.
- Architecture: tiled roofs, masonry, bridges, markets, frontier encampments, ruins, imperial institutions, and river towns.
- Scale: wide routes and high verticality without constant marker density.
- Historical frame: a loosely inspired period; do not claim exact one-to-one reconstruction.

## UI

- HUD: health/energy, weapon, mystic technique, stealth/reputation state, companion/party status, and context objective.
- World map: regional identity, travel nodes, settlements, professions, factions, and activities discovered.
- Character: appearance, identity/role, faction, profession, weapon mastery, technique, and reputation.
- Social/law: bounty, warrant, reputation, faction standing, and heat/wanted state with clear consequences.
- Group: lobby/party, co-op activity, guild, duels, raid/dungeon, and shared-world opt-in state.
- Accessibility: text size, subtitle, aim/camera, icon/shape options, reduced motion, and color-blind UI.

## Character silhouettes and properties

Create a modular wanderer and original NPC archetypes:

- Wanderer: medium, neutral stance, customizable clothing and face.
- Courtyard defender: heavy robe/low stance, pole-arm reach.
- Dual-discipline scout: narrow profile, paired tools and quick sidestep.
- Rope-tool skirmisher: asymmetrical line/anchor equipment.
- Healer/folk specialist: practical satchel and staff-like implement.
- Disguise/stealth operative: low-profile cloak and face visibility rules.

Do not assume one fixed protagonist appearance. Separate silhouette, outfit, and role properties in data.

## Theme and narrative

- Identity: where the wanderer came from and what reputation they cultivate.
- The Jianghu: personal loyalty, faction power, public law, and community consequence.
- Quest structure combines story scenes, local disputes, profession duties, and social role choices.
- Altruism/chaos should produce visible opportunities or restrictions, not a binary cosmetic label.
- Preserve regional, faction, and spoiler boundaries.
- Do not imply a fixed romantic or historical outcome until product lore is approved.

## Itemization and loadouts

- Weapons: sword, spear, paired tools, line/rope tool, bow, fan, and shield/umbrella-like utility, all with original names.
- Mystic arts: movement, control, stealth, healing, strike, or social effects.
- Three loadout slots: melee, ranged/utility, and stealth/social.
- Clothing: visual identity, weather, faction, armor, weight, and social role.
- Profession tools: crafting, performance, medicine, astronomy, construction, and agriculture/civic utility.
- Economy: coin, regional resources, reputation, faction tokens, and one-to-many crafting components.
- Cosmetic monetization must be isolated from combat power and progression.

## Combat loop

1. Scout or enter a zone.
2. Choose melee, ranged, or stealth engagement.
3. Build technique energy through correct timing, spacing, or movement.
4. Use a mystic art to control, reposition, counter, heal, or damage.
5. Exit via travel, retreat, pursuit, or faction consequence.

Implement light/strong attacks, parry/deflect, dodge, weapon switch, aim, stealth takedown, and one posture/energy resource. Separate PvE and PvP tuning.

## Encounter systems

- Human encounter roles: guards, martial novices, bounty hunters, faction elites, stealthers, and ranged units.
- Beast/environment encounters: original wildlife, ruins, bandits, weather, and traps.
- Encounter factions respond to crime, reputation, disguise, and previous choices.
- Open-world objectives can be interrupted by changing weather/time and co-op players.
- Difficulty scaling must use data rather than hidden multipliers and must preserve fair PvP.

## Boss and mob AI

- Utility inputs: range, angle, weapon, stance, player stealth, reputation/heat, allies, terrain, and weather.
- Utility outputs: approach, disengage, parry, area strike, ranged attack, summon, call reinforcements, or surrender.
- Bosses use signature martial patterns, phases, weapon changes, and arena adaptations.
- No lock-on teleport or AI should bypass walls, cliffs, or expected boundaries.
- Social NPCs run role-based behavior separate from combat AI.

## Progression and economy

- Separate:
  - Weapon mastery
  - Mystic-art mastery
  - Reputation and faction
  - Profession skill
  - Social/identity rank
  - Crafting and economy
- Quests, crafting, guild, PvP, and lifestyle systems share no forced catch-up mechanic.
- Free-to-play cosmetic store must never sell direct stat or progression advantages.
- Purchases, event inventory, and currencies use server/receipt validation and regional terms.
- Document respec and profession switching before UI implementation.

## Traversal

- Parkour: wall run/climb, railing/roof movement, vault, rope, and controlled drop.
- Movement state must be visible to combat and collision systems.
- Fast travel uses discovered nodes and can be denied for pursuit, encounter, or instance.
- Mounts/gliders or water transit require a separate budget decision.
- Rooftop routes need guard/intent logic and line-of-sight to avoid unintended entry.

## Multiplayer/co-op

- Baseline solo narrative plus 4-player co-op only if the product scope is maintained.
- Separate shared-world, story instance, dungeon/raid, guild war, and duel modes.
- Define party caps, session authority, loot, quest state, host transition, cross-save, and PvP opt-in.
- Cross-play/cross-progression: label platform/account pairing and regional availability separately.
- If AI NPC text/voice or face generation ships, make each feature optional and disclose consent, moderation, retention, provider, and regional privacy controls.

## Naming

- Invent region, faction, profession, quest, weapon, and NPC names in a controlled naming language.
- Separate common, official, and local names.
- Use period-inspired terms only after factual/historical review.
- Avoid named source characters, sect names, exact visual sigils, and source weapon brands.

## Physics

- Parkour has deterministic ledge, collision, wall, and fall states.
- Cloth and rope use visual constraints with separate gameplay volumes.
- Water, roof tile, mud, ice, and masonry alter traversal with explicit rule sets.
- Ranged ballistics and melee reach use consistent data and network interpolation.

## Controls and camera

- Keyboard/mouse, controller, mobile controls; no assumptions of identical inputs.
- Remap combat, parkour, interact, stealth, techniques, pings, party chat, and camera.
- Lock-on for melee/bosses and reticle aim for ranged; allow target switching and no-lock.
- Camera must support close roofs, ledges, crowds, and cinematic scenes without losing enemy telegraphs.
- Provide FOV, sensitivity, smoothing, vibration, reduced motion, camera shake, and target-outline options.

## Audio

- Martial, cloth, steel, rope, wood, masonry, market, and ritual instrument families.
- Law/heat, stealth, wound, technique, faction, and party cues have independent mixes.
- Regional music changes by settlement, danger, profession, or quest state.
- AI voice output must use moderation and user consent; transcribe and subtitle all critical instructions.
- No unbounded live AI text/voice should be used for accessibility-critical combat cues.

## Lighting, environment, and weather

- Four anchors: imperial masonry, river city, frontier wilds, and mountain ruins.
- Dawn/dusk cycle alters law, NPC routes, shop, events, and stealth visibility.
- Rain, wind, fog, snow, and heat alter lighting and traversal only as documented.
- Use volumetric effects at quality tiers and preserve character/weapon silhouette.
- Weather can change plants/water/routes but must not hide telegraphs or objective state.

## Persistence and performance

- Windows: 130/200 GB minimum/recommended disk listing, 16/32 GB memory, SSD, broadband as dated Steam targets.
- Store story, appearance, identity/role, faction/reputation, profession, inventory, quests, co-op, and settings separately.
- Preserve cross-progression with server authority and platform/account IDs.
- Test privacy/consent records for face/voice AI features.
- Stream regions, NPC schedules, weather, and social instances independently.
- No claim of PS5/Xbox/mobile performance or parity until a platform-specific source exists.

## QA acceptance tests

1. All melee/ranged/stealth states have reachable, remappable controls on keyboard, controller, and approved mobile layouts.
2. Reputation/heat and faction outcomes are predictable and restore correctly after save/reload.
3. 4-player co-op does not duplicate loot, quest flags, or shared-world NPC state.
4. Cross-play joins isolate party/progression/account rules and report mismatched mode support.
5. Cosmetic-only purchase state never grants stat or progression advantage.
6. Optional AI feature consent is explicit and failed/blocked AI falls back safely.
7. Parkour cannot bypass arena, building, and intent rules through ledge or roof exploits.
8. Quest, profession, crafting, faction, inventory, appearance, and settings survive cloud rollback.
9. 130/200 GB targets are displayed only for Windows and exclude a versioned update reserve.
10. No exact named character, costume, weapon, logo, sigil, or screenshot is used.

## Staged implementation prompts

### Stage 1 — Wanderer core

> Build an original historical-fantasy third-person wanderer prototype. Implement appearance customization, sword and ranged weapon, dodge, guard, mystic-technique slot, parkour, stealth, and one reputation meter. Separate identity, outfit, and stats. Do not copy source characters or exact designs.

### Stage 2 — Parkour and traversal

> Create rooftops, masonry walls, market scaffolds, ladders, ledges, and water. Implement vault, wall traversal, controlled drop, fast travel, fall recovery, and camera collision. Prove every route is traversable in at least two quality settings.

### Stage 3 — Wuxia combat

> Implement three loadouts: melee, ranged, and stealth. Add guard/deflect, ranged aim, takedown, weapon switch, technique, and stamina/energy. Build PvE and PvP tuning flags with separate data tables.

### Stage 4 — Regions and ecosystem

> Build one imperial district, river town, mountain village, and frontier ruin. Link one regional map with 20+ discoverable points as a stretch target, but implement only original, authorized content. Add day/night and weather state.

### Stage 5 — Social/law

> Implement original faction, bounty, heat, witness, reputation, and profession systems. Provide positive and negative outcomes, UI explanations, save/rollback, and no hard paywall. Add NPC schedules and faction patrol behavior.

### Stage 6 — Professions and economy

> Add crafting, medicine, performance, architecture, astronomy, and folk-games as data-defined professions. Implement station, rank, recipe, resource, and reward. Validate that cosmetic and paid items remain separate from power.

### Stage 7 — Encounters and bosses

> Create one martial elite and one faction boss with co-op-aware phases and no-lock readability. Implement utility AI, ranged/melee roles, reinforcements, surrender/retreat, and a distinctive but original environment mechanic.

### Stage 8 — Shared-world multiplayer

> Implement 4-player co-op, private session, duels, dungeon/raid stub, guild feature flags, loot, quests, reconnect, and server-authoritative state. Separate social lobby and active party limits. Do not claim cross-play until platform tests pass.

### Stage 9 — AI disclosure and privacy

> If approved, add optional NPC text/voice and face generation behind explicit consent. Store consent and processing events, implement moderation and fallback, and document provider/retention information before enabling a public build.

### Stage 10 — UI/performance/release

> Implement map, loadout, faction, profession, guild, party, privacy, subtitle, camera, FOV, graphics, and Windows disk settings. Run the acceptance tests and produce region/platform/build matrices. Verify no exact franchise-derived name or visual remains.
