# World of Warcraft — Gameplay and Systems

## Core loop

1. Create or select a character in a retail or Classic mode.
2. Choose a class and specialization; equip gear and configure talents.
3. Complete quests or content, earning experience, currency, reputation, and gear.
4. Use Delves, dungeons, raids, PvP, world events, crafting, or housing to pursue a current goal.
5. Exchange collected gear and reagents through the Great Vault, market, profession, Warband, and guild systems.
6. Advance shared/character/account goals and enter the next difficulty or season.

## Class and specialization register

| Class | Armor / key roles | Specializations |
|---|---|---|
| Warrior | Plate; tank/damage | Arms, Fury, Protection |
| Hunter | Mail; damage | Beast Mastery, Marksmanship, Survival |
| Mage | Cloth; damage | Arcane, Fire, Frost |
| Rogue | Leather; damage | Assassination, Outlaw, Subtlety |
| Priest | Cloth; healer/damage | Discipline, Holy, Shadow |
| Warlock | Cloth; damage | Affliction, Demonology, Destruction |
| Paladin | Plate/shield; tank/healer/damage | Holy, Protection, Retribution |
| Druid | Leather; tank/healer/damage | Balance, Feral, Guardian, Restoration |
| Shaman | Mail; healer/damage | Elemental, Enhancement, Restoration |
| Monk | Leather; tank/healer/damage | Brewmaster, Mistweaver, Windwalker |
| Demon Hunter | Leather; tank/damage; ranged or melee modes | **Devourer**, Havoc, Vengeance |
| Death Knight | Plate; tank/damage | Blood, Frost, Unholy |
| Evoker | Mail; healer/damage | Augmentation, Devastation, Preservation |

The official class index is live evidence for 13 classes and 40 specializations. Class, spec, role, resources, weapon, armor, race, and talent rules are versioned and should not be copied as permanent constants.

## Dracthyr Evoker

The official Evoker page states that Dracthyr Evokers were created to wield all five dragonflight magics. It separates:

- **Empowered abilities**: variable cast strength
- **Essence / mana**: resources used by powers
- **Healer, ranged damage roles**: Augmentation, Devastation, Preservation
- **Draconic mobility**: Soar and aerial or in/out-of-combat movement
- **Available race**: Dracthyr

Do not assume Evokers have every race, every weapon, or every combat role. Design a corresponding class from original lore and a variable-cast/energy mechanic instead of recreating the draconic class presentation.

## The War Within systems

| System | Research baseline |
|---|---|
| World | Khaz Algar content reaches 70–80 progression and underground/surface travel |
| Hero talents | Additional talent specialization, layered over the class/spec talent trees |
| Delves | Instanced 1–5 player content with a persistent/temporary companion, escalating difficulty, rewards, and season progression |
| Warbands | account-level camp and character family, shared bank/collections/reputation features, and cross-character convenience |
| Earthen | The War Within allied race in the current retail roster |
| Dalaran-era continuity | faction-neutral social/travel hub remains a gameplay hub for the expansion |
| Professions | expansion crafting specialization, knowledge, concentration, quality, reagents, work orders, and patron orders |

## Midnight live systems

| System | Official live-page evidence |
|---|---|
| Zones | Silvermoon City, Eversong Woods, Zul'Aman, Harandar, and Voidstorm |
| Raids/dungeons/Delves | eight dungeons, nine bosses across three raids, and eleven Delves |
| Housing | every player gets a home, public/private neighborhoods, shared decoration and cross-faction visits |
| Haranir | a recruitable new playable race/community faction for Midnight |
| Devourer Demon Hunter | Void-fragment ranged DPS specialization introduced for Midnight |
| Prey | sign up to pursue elites or rare targets across the world |
| Transmog | streamlining and saved gear-slot appearance presets |

Exact numbers of Season 3 raid bosses, Delve variants, Housing decor, or Prey target pools should be read from the active patch page rather than this baseline.

## Delves

Delves are designed as flexible, shorter PvE encounters that can be entered solo or with a small group and generally include a companion for support. The system includes tiers/difficulty scaling, Curios or companion improvements, treasure/rewards, and season progression. TWW introduced the baseline; Midnight continues it with increased level caps and season variants. Delve content is not a raid and not an exact Mythic+ key replacement.

## Warbands

The Warband concept connects characters beneath an account-level identity:

- camp and character family presentation
- Warband bank and shared items
- shared storage/collections in selected systems
- transmog, mount/pet, achievements, and other collection continuity
- reputation/renown features with account-level behavior
- cross-faction/cross-character house access in Midnight

Maintain server, region, game-mode, character ownership, and account-policy boundaries in a clone. Classic characters and separate retail data should not be silently conflated.

## Group Finder

The in-game Group Finder is a social/discovery tool rather than a matchmaking-only queue. It exposes categories for premade dungeons and raids, quests, PvP, world events, and recruitable guilds. Leaders configure descriptions, roles, difficulty, realm, and cross-realm conditions; players filter and apply/join based on the supported category.

## Mythic+

| Mechanic | Research-level implementation |
|---|---|
| Entry | a seasonal keystone and selected dungeon |
| Party | fixed small instanced group, typically five players |
| Timer | complete the dungeon before a keystone's time window |
| Difficulty | level key and affixes scale enemy health/damage and mechanics |
| Depletion/replacement | failing/over-time behavior and keystone upgrade/downgrade are season-bound |
| Rewards | end-of-run loot, weekly Great Vault choices, rating and achievements |
| Rotation | a mix of current and legacy dungeons changes by season |

Midnight Season 3 additionally ranks top 1%/top 5% Mythic+ players within specialization and introduces Keystone Paragon. Numeric 2026 thresholds and exact reward tiers are patch/season data.

## Raids

Retail raids provide flexible 10–30 player content, but modes and difficulties vary by encounter and season. Blizzard's official model distinguishes raid-finder-style access, Normal, Heroic, and Mythic. TWW seasons include Nerub-ar Palace, Liberation of Undermine, and Manaforge Omega at its later stage; Midnight introduces new raids and Season 3's **The Worldcore**. Lockouts, boss counts, loot, and class-set sources are tier-specific.

## PvP

| Format | Baseline |
|---|---|
| World PvP / War Mode | opt-in PvP and PvE scaling/policy varies by region and realm |
| Battleground | team objective play |
| Arena | 2v2/3v3 team play |
| Rated Solo Shuffle | solo queue rated short rounds |
| Rated Battleground Blitz | instance-scale battleground queue |
| Seasons | rated rewards, titles, and class sets rotate |

Midnight Season 3 will include a PvP season and class-set rewards. Preserve bracket, participation, role, and season constraints rather than inventing a global PvP item level.

## Professions and crafting

| Profession category | Examples |
|---|---|
| Gathering | Herbalism, Mining, Skinning, Fishing |
| Equipment | Blacksmithing, Leatherworking, Tailoring |
| Accessories/crafting | Jewelcrafting, Engineering, Inscription, Alchemy |
| Utility | Cooking, Enchanting |

The War Within crafting model uses specialization trees and profession knowledge, concentration, crafting quality ranks, optional reagents, crafting orders, and patron orders. Mining/herbalism nodes and recipes can expose stats and quality. Midnight/season updates may add recipes and mechanics.

## Housing

Midnight Housing gives each player a house shared across a Warband, with public or private neighborhoods and cross-faction visitability. Decor is placed through a visual editor, interior floorplan and room/floor growth progress through Neighborhood Favor, and monthly neighborhood endeavors unlock community rewards. No lottery, recurring upkeep, or purchase cost is claimed by the live official feature description.
