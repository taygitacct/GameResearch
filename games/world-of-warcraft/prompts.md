# World of Warcraft — Original Implementation Prompt Dossier

## Purpose

Create an original fantasy MMORPG inspired only by broad researched themes: class specialization, account-family identity, tiered group content, flexible outdoor/instanced progression, seasonal Mythic+ style keys, raid team coordination, PvP formats, crafting specializations, Delves, and neighborhood housing. Do not copy World of Warcraft, named races, maps, factions, zones, quests, UI, characters, armor, weapons, logos, Elven/Dracthyr silhouettes, or exact promotional compositions.

## 1. Global guardrails

- Model retail and Classic as separate products with independent data, versions, currencies, items, talents, groups, and save ownership.
- The War Within and Midnight are live-generation baselines, but season numbers, raids, loot, affixes, and balance are versioned data.
- Midnight's Haranir, Devourer, Housing, and Prey features are not a reason to infer exact Blizzard implementation or protected art.
- Warbands are account-level family concepts, not automatic character merging.
- Do not invent exact patch counts, item levels, hardware requirements, raid lockouts, player counts, or launch dates.
- Every named entity, outfit, species, location, enemy, and lore conflict must be invented.

## 2. Identity and modes

**Genre:** persistent fantasy MMORPG.

**Player role:** a customizable adventurer joining a faction, guild, Warband/account family, or independent path.

**Modes:**

- solo quest/exploration
- 5-player dungeon
- flexible 10–30 player raid
- 1–5 player or solo companion Delve
- timed keystone dungeon
- arena, battleground, solo rated, and world PvP
- neighborhood/public housing
- profession and crafting orders
- guild, party, and cross-faction social features

Each mode defines a party model, persistence owner, reset cadence, difficulty, loot, matchmaking, cross-realm policy, and content eligibility.

## 3. Art and UI direction

- Original high-fantasy stylization with readable silhouettes and faction cues.
- Distinct architecture families: light-gothic, deep jungle roots, subterranean crystal, Void/cosmic, and invented colonial frontier.
- Use armor and creature readability by role, resource, and rarity, not exact franchise sets.
- UI: quest tracker, role-assigned party frames, cooldown layers, cast empower meter, objective map, keystone panel, Great Vault reward preview, housing layout editor, Warband camp/bank, and profession crafting board.
- Accessibility: scalable text, sound cue alternatives, colorblind objective symbols, input rebinding, configurable combat text, and reduced motion.

## 4. Combat class framework

Build from:

- 13 original archetype classes or fewer configurable archetypes
- each class has 2–4 specialization variants
- roles: tank, healer, melee damage, ranged damage, support
- resource options: energy, mana, rage, stacks, essence, cooldown state
- armor and weapon type limits
- class talents and specialization talents
- optional hero specialization unlocked by narrative/progression

No exact ability list or visual is required. Implement one or more variable-strength abilities to create an Empower mechanic, but name and animate them independently.

## 5. Character and account progression

Store two layers:

| Layer | Example state |
|---|---|
| Character | race/spec/talents, gear, quests, reputation progress, skill rank |
| Account family | shared bank, pets/mounts, cosmetics, camp, selected renown, house |

Define ownership, transfer, deletion, server, and duplicate-item rules before implementing.

## 6. Theming and world loop

World north star: "Underground consequences reshape the surface world."

One original map can combine a threatened capital, a layered subterranean empire, ancient roots, frontier settlements, and a Void frontier. Outdoor loops:

- quest chains
- elite hunts
- faction reputation
- hidden discoveries
- dynamic events
- resource nodes
- mounts/travel
- seasonal bosses
- Delve entrances
- housing resources

Do not reproduce known Warcraft names or locations.

## 7. Delve prompt

Implement compact procedural or authored instanced encounters:

- 1–5 player size
- party roles and optional companion AI
- 10–12 difficulty tiers
- mode: objective/escape/elite/boss variant
- Curio-like companion upgrades
- clear failure and retry states
- season level cap and reward curve
- solo viability without removing group rewards
- no raid-sized mechanics

Generate original creatures and hazards, and data-drive variants and rewards.

## 8. Group Finder prompt

Implement role-aware discovery:

- lists vs. automatic queue modes
- dungeon, raid, quest, PvP, Delve, guild, event filters
- leader role requirements
- minimum/maximum level
- voice/locale/moderation tags
- cross-faction and cross-realm configuration
- apply/auto-join/decline states
- expiry and spam protections
- explicit matchmaking data disclosure

## 9. Mythic/keystone prompt

Create a seasonal dungeon key system:

- five-player party
- seasonal dungeon pool
- timer and optional completion tiers
- enemy scaling and affix schedule
- key level and success/depletion rules
- rating and specialization ranking
- weekly vault-style choice
- in-run loot and end-run chest
- leaderboard boundaries
- content-eligibility data

Balance rewards with level, time, affix, and role. No protected dungeon names or exact mechanics.

## 10. Raid prompt

Build a raid planner with:

- 10–30 player flexible roster
- raid difficulty, lockout, loot, and boss reset schemas
- role, item-level, and token eligibility
- boss encounter data
- warm-start/respawn
- group and public assists
- class set and weekly vault rewards
- raid-finder and guild-finder variants

Preserve persistent progression only where the design chooses to, and record it by season.

## 11. PvP prompt

Data-drive:

- arena 2v2/3v3
- battleground objectives
- solo-rated queue
- battleground blitz
- world-PvP opt-in
- rating/MMR, role, and season
- PvP scaling, resiliency, or guard rules
- map pool and rotation
- cosmetic/reward milestone

Keep PvP balance independent of PvE item scaling unless explicitly configured.

## 12. Professions prompt

Create 10–12 production/utility professions:

- gathering, equipment, consumable, enchantment, utility
- knowledge/reputation unlock tracks
- optional reagents
- quality ranks
- work orders and patron orders
- concentration or equivalent resource
- crafting station and skill conditions
- repair/degradation policy
- profession equipment and specialization builds

Use inventories, node instances, recipes, station capacity, and QA determinism to prevent lost materials.

## 13. Housing prompt

Implement Midnight-inspired functional housing in an original style:

- account-family ownership
- public/private neighborhood
- property plot
- interior floorplan and room unlock
- free decor placement, snapping, bulk move, copy/paste
- decor categories and placement budgets
- neighboring social permissions
- monthly neighborhood event
- unlock via objectives/Neighborhood Favor
- no upkeep unless explicitly monetized or justified

No Warcraft building, exact furnishings, or named property layout.

14. Progression economy prompt

Separate:

- combat currency
- crafting currency
- quest reputation
- cosmetic currency
- housing currency
- auction/store economy
- bind-to-account vs. bind-to-character
- season resets
- sell-back/refund rules

All rarity and price values should be server/config driven.

## 15. World/character prompt

Invent:

- a dark cosmic antagonist
- a subterranean culture
- a crystal allied race
- a jungle-root race
- a Void and Light specialization pair
- 13 class archetypes
- faction and guild organizations
- named landmarks and lore trees

Character biographies, voice, and art must be original. Do not generate close substitutes for Arthas, Illidan, Xal'atath, Sylvanas, Dracthyr, or faction leaders.

## 16. Technical prompt

- authoritative server, clients predict where safe
- combat simulation and damage snapshot
- account, character, guild, inventory, auction, housing, and Warband services
- zone instance and open-world replication
- party, raid, keys, PvP, Delve, and match lifecycle
- season patch and hotfix schema
- observable telemetry for dungeon timers and reward curves
- anti-cheat and role validation
- macOS/Windows parity through a build matrix

## 17. Staged build prompts

1. Vertical slice: create a character, quest, class, dungeon, inventory, and basic account bank.
2. Add 3 specs and role combat with original talents.
3. Add Delves and companion AI.
4. Add Group Finder and Warband/house state.
5. Add keystone dungeons and Great Vault-style rewards.
6. Add 10-boss raid or chosen group size.
7. Add PvP queues and ratings.
8. Add profession crafting orders and housing editor.
9. Add season patching and reset policies.
10. Add Classic-era mode boundaries and QA parity.

## 18. Acceptance criteria

- retail and Classic data are isolated
- no protected names, maps, UI, lore, or exact art appear
- systems have tables, states, and version schemas
- unknown hardware and numeric balances remain unknown
- Housing and Warband account ownership rules are explicit
- every mode supports role and target player counts
- source files and assets stay separate from the implementation
