# Hogwarts Legacy — Original Academy-Fantasy Implementation Dossier

> Basis: the sourced Hogwarts Legacy baseline. This dossier translates open-world magic-school systems into an original fantasy academy. It does not request protected characters, spells, locations, lore, artifacts, uniforms, marks, or Harry Potter franchise elements.

## 1. Design target

Build a single-player open-world action RPG about a student at a historical magical academy whose bloodline or rare ability exposes an ancient secret. The player explores a living school, a nearby town, wilderness, settlements, ruins, and a mountable landscape. The tone is discovery-first and choice-conscious; it has no global morality meter.

**Core pillars**
- class and spell progression;
- exploration puzzles and secret passages;
- companion quests and relationship consequences;
- creature care and harvest/crafting;
- house/faction identity with no lockout from all content.

## 2. Art direction

Use original gothic and vernacular architecture, moss, stained glass, bridges, caves, fog, enchanted gardens, and seasonal ecosystems. Invent uniforms, sigils, creatures, plants, runes, and magical effects. Avoid Hogwarts, Hogsmeade, Forbidden Forest, named spells, houses, creatures, books, or films. Art references should support silhouette, scale, material, and lighting only.

**Art prompt:** “Create an original historical magical academy and surrounding valley, with invented stone architecture, secret courtyards, old workshops, forest paths, and a welcoming regional town. Invent all characters, emblems, creatures, spells, uniforms, and locations.”

## 3. UI and HUD

Use a restrained contextual HUD:
- vitals, focus, spell loadout, utility potions, mounted speed;
- objective marker and compass;
- notebook, field guide, relationship panel, map, and quest log;
- crafting/care/room customization interfaces;
- accessibility: text size, subtitle spacing, color mode, icon labels, remapping.

No UI should rely on a licensed school crest or visual identity. Use iconography that can be understood without magical franchise language.

## 4. Characters and themes

Create a player-created student and four companion archetypes:
- a principled archivist;
- a reckless family-bound duelist;
- a village healer with forbidden contacts;
- a creature keeper seeking sanctuary.

Theme: inherited secrecy vs. chosen responsibility. Companion choices affect missions and trust, not a binary morality score. NPCs include faculty, villagers, rangers, rebels, and magical researchers. Keep voice, dialogue, and animation identity separate from student appearance.

## 5. Itemization

Define:
- 8 spell disciplines (kinetic, restorative, shield, summon, concealment, elemental, matter, time-like/utility);
- plants and reagents with batch, growth, and stability variables;
- potions by duration and effect;
- gear by defense, focus, mana/charge, utility, and set bonus;
- creature equipment and mount saddles;
- cosmetic/facility customization items.

Keep stat tiers configurable. Avoid loot duplication and create a deterministic story reward plus an economy/collection reward.

## 6. Action and exploration modes

Implement:
- third-person spell combat with aim, block, parry, crowd control, and combo chains;
- stealth, lockbreaking, puzzle, broom-equivalent flight, and mount travel;
- on-foot and flying parkour;
- creature rescue and habitat care;
- dedicated puzzle, herbology, alchemy, and facility rooms.

Controls must support both spell bars and a fast-cast radial. Combos are data tables, not one-off script sequences.

## 7. Core gameplay loop

`attend/learn -> gather clues -> explore -> solve -> encounter -> craft/prepare -> progress relationships -> unlock deeper region -> confront secret`

Each story chapter should introduce a new spell family, new traversal tool, companion opportunity, and region challenge. Exploration rewards should feed crafting and customization rather than inflation.

## 8. Progression and economy

Progress with:
- student level and discipline XP;
- talent points with respeccing;
- companion trust and quest states;
- region discovery and puzzle completion;
- collectible book/field-guide records;
- crafting quality and facility upgrades.

Use a local currency for travel, gear, upgrades, and consumables. Keep DLC and cosmetic entitlements in platform inventory; do not create paid power. The current research has no evidence for a precise economy, so balance is implementation-defined.

## 9. World systems

World modules:
- class schedule and public hours;
- NPC routines;
- day/night and weather;
- creature habitat, stress, and migration;
- plant growth and gathering respawn;
- dungeon and room puzzle state;
- faction patrol and threat escalation.

No live 2.5D concealment logic; use perception, noise, line of sight, and cover. Avoid a morality meter.

## 10. Multiplayer

Target single-player only, consistent with the sourced Hogwarts Legacy baseline. Online/account features may be limited to achievements, cloud save, and optional user-generated item import. Mods:
- PC mod support may be considered but must use signed/declared content;
- no hidden executable content or protected asset import;
- separate quality and multiplayer risk.

## 11. Naming

Title: **The Luminous Year**
Academy: **Avenclere Academy**
Town: **Briarwake**
Region: **The High Wolds**
Ancient force: **The Veiled Current**

Factions: **Ledger Circle**, **Mossbound**, **Crown Conservatory**, **Night Lanterns**

## 12. Physics, handling, controls, camera, audio

Use physical spell projectiles and debris, but standardize hit response for accessibility. Mount and broom-equivalent flight should model pitch, roll, lift, wind, and obstacle avoidance. Provide no-loss recovery and terrain snapping.

Camera: over-the-shoulder combat, exploration third-person, and mounted flight. Provide FOV, camera sway, zoom, aim sensitivity, and invert options.

Audio: spatial speech, hall reverb, wind, creature calls, spell release/impact, potion bubbles, wood/stone surfaces, and an original orchestral/folk score.

## 13. Lighting, environment, weather

Use season, fog, rain, wind, and moonlight. Interiors require localized magical light, occlusion, and stable shadow budgets. Spell color must not be sole information for status. Preserve readable silhouettes in bright and dark scenes.

## 14. Persistence and performance

Persist:
- appearance, house/faction, level, inventory, talents;
- companion, quest, choice, and world flags;
- creature/plant/facility state;
- secrets and respawn state.

Use async streaming, HLOD, pooled wildlife, and culling. Steam-style targets cannot replace real test targets. Initial test budgets: 60 fps on recommended PC profile, 30 fps console baseline if a console build is accepted, and resolution scaling with mode-specific telemetry.

## 15. QA tests

- house/faction and appearance changes;
- companion quest interruptions and time jumps;
- all spell interactions and talent respecs;
- potion/plant/crafting overflow;
- creature capture, care, and habitat reset;
- mounted flight, entering/exiting indoor volumes;
- puzzle reset and multiplayer/no-online boundary;
- save corruption, cloud sync, and DLC entitlement removal;
- accessibility, localization, and mod package rejection.

## 16. Staged build prompts

**Prompt 1 — Academy:** “Create a vertical slice of Avenclere Academy with invented gothic architecture, one original house/faction area, class interiors, courtyards, and secret passage puzzles.”

**Prompt 2 — Combat:** “Implement eight original magic disciplines with aim, cover, parry, combo, shield, stealth, and three enemy archetypes.”

**Prompt 3 — Open world:** “Build the Briarwake town and High Wolds forest with routines, weather, gathering, puzzles, creature habitats, and mount travel.”

**Prompt 4 — Companion system:** “Create four companions with trust, quests, combat roles, relationship choice states, and no morality score.”

**Prompt 5 — Crafting/facility:** “Implement reagents, plants, potions, gear, creature care, and a configurable progression facility.”

**Prompt 6 — Production:** “Complete a 10–15 hour story and free exploration, accessibility, localization, no paid power, save hardening, performance profiles, and QA.”

