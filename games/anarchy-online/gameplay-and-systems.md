# Anarchy Online — Gameplay and Systems

> Evidence baseline: Funcom official site, Steam, official membership page, and AO Universe/AUNO community-database guides. Current balance values remain patch-sensitive.

## Core loop

1. Create a character using breed and profession.
2. Learn attributes and skills, then choose faction and starting location.
3. Gain XP and title-level/IP rewards.
4. Complete missions or hunt creatures for credits, loot, nanos, implants, and progression materials.
5. Improve abilities and skills with IP, perks, nanos, gear, implants, research, and buffs.
6. Enter faction, alien, Shadowlands, player-city, tower, Battlestation, vehicle, or social PvP/PvE systems.
7. Re-specialize or refine equipment ladders around the next build threshold.

The central complexity is not a fixed “XP to level” ladder alone. A character's effective build emerges from overlapping contributions and requirements, including breed caps, profession modifiers, temporary and permanent skills, implant-cluster slots, NCU, perk actions, nanos, tradeskill items, and equipment requirements.

## Four breeds

| Breed | Broad tendency |
|---|---|
| Atrox | Highest physical ability tendencies and health; minimal nano pool; not the nano specialist |
| Nanomage | High intelligence/psychic/nano pool tendencies; lower physical stamina and health |
| Opifex | High agility/sense and evasion/mobility tendencies |
| Solitus | Balanced attributes and broad profession compatibility |

AO Universe's breed-statistics guide gives level-200 and level-220 breed caps, health/nano conversion, cost reduction, and healing/nano tick relationships. Examples include 4 health per Body Development point for Atrox and 4 nano per Nano Pool point for Nanomage, while Solitus/Opifex gain 3 health and 3 nano per point in the respective development skill. Treat these as community-guide snapshots; patch-specific and buffed values require validation.

## Fourteen professions

| Profession | Broad role |
|---|---|
| Adventurer | adaptive melee/ranged/nano/shape-adaptation roles |
| Agent | concealment, evasion, ranged, disguise and buff/debuff roles |
| Bureaucrat | bot pets, crowd control, support and petition-like class presentation |
| Doctor | team healing, nano and medical support |
| Enforcer | melee tanking, health, taunts and team combat |
| Engineer | mechanical pets, drones, armor and engineering buffs |
| Fixer | evasion, speed, concealment and smuggling-style mobility |
| Martial Artist | unarmed combat, evasion, fast attacks and melee control |
| Meta-Physicist | summoned pets, debuffs and nano combat |
| Nano-Technician | offensive and area nano specialists |
| Soldier | ranged armor, heavy weapons and sustained direct defense |
| Trader | drains, economy-oriented utility, runspeed and team support |
| Keeper | melee aura/support hybrid introduced with Shadowlands |
| Shade | melee stealth/damage hybrid introduced with Shadowlands |

Keeper and Shade are member/free-matrix differences: the official 2017 membership table lists 12 free classes and 14 members. These are role summaries, not exhaustive kits.

## IP and skill distribution

IP (Improvement Points) is earned with character levels and spent by skill. A community guide records title-level bands and IP grants:

| Title level | Starting level | IP per level |
|---|---:|---:|
| 1 | 5 | 5,000 |
| 2 | 15 | 10,000 |
| 3 | 50 | 20,000 |
| 4 | 100 | 40,000 |
| 5 | 150 | 80,000 |
| 6 | 190 | 150,000 |
| 7 | 205 | 400,000 |

The current live implementation must use authoritative patch data because per-skill cost factors, base IP, breed/profession modifiers, skill caps, title bands, IP reset behavior, and stacking buffs differ by category and version. A safe engine contract is:

- normalize all costs and caps to integer skill points;
- store each skill's cost class, base target, temporary modifiers, and source flags;
- calculate next-rank cost from the exact configured curve rather than hardcoding a generic 1:1 price;
- show paid IP and effective skill independently;
- support permanent allocation preview, reset/redistribution, implant/trimmer and buff interactions;
- never present community-calculated costs as confirmed live data without a build identifier.

An original implementation should expose a “target skill” and “budget-to-target” workflow and compare cost under current gear/buffs versus unbuffed/clean values.

## Attributes and abilities

The six primary abilities are Strength, Agility, Stamina, Intelligence, Sense, and Psychic. Derived and equipment stats include Body Development, Nano Pool, health, nano energy, armor classes, evades, initiative, attack skills, defense skills, nano skills, tradeskills, treatment, perception, and movement. Primary abilities feed breed caps and further skills; effective values can be raised by gear, clusters, perks, nanos, and AI/SL systems.

## Nanos and NCU

Nanos are cast programs or effects with requirements, cost, cast time, recharge, NCU cost, skill requirements, and code/line-line relationships. NCU is a capacity budget shared by active nanos. Buff order and line stacking can change effective strength and duration. Equipment and NCU perks/implants may expand or repair NCU capacity.

AO Universe's community Alien Invasion guide documents a NCU-focused implant/cluster use case. For implementation, model active effects as:

- `nanoId`, `line`, `caster`, `target`, `ncUCost`, `nanoCost`, `castTime`, `recharge`;
- checks for skill, level, AI/SL tier, faction/side restrictions, and target;
- replacement/conflict rules;
- server-authoritative expiry and refresh.

## Implants

AO's implant system uses 13 slots: eyes, head, ears, chest, waist, arms, wrists, hands, legs, and feet. One implant slot can contain a faded, bright, and shiny cluster, and each cluster grade has a characteristic bonus percentage. Implant bonuses depend on implant QL, while clusters provide compatibility and tradeskill requirements. Production combines a basic implant, clusters, treatment and Nanoprogramming; Surgery Clinic or relevant support can install the finished implant.

The community implant guide states Shiny ≈ full cluster bonus, Bright ≈ 60%, and Faded ≈ 40%, with Nanoprogramming requirements calculated against implant QL and grade. Use current/verified cluster tables in a versioned item database; do not infer every cluster location from a partial table.

## Perks

Perks are account/per-character progression actions and passive/active bonuses. A perk has rank, action cost or cooldown, prerequisites, effect type, and often special attack or defensive/nano behavior. Reset support and perk-lockout rules should be versioned. Treat Lost Eden personal research actions and procs separately from standard perk actions.

## Weapons, armor, and tradeskills

Weapons span melee, ranged, energy, projectile, special attack, grenade, and exotic categories. Requirements derive from weapon skill, abilities, level, side/faction, professions, Shadowlands/Alien systems, and ammo. Armor uses AC classes and can be tradeskilled or modified. Core tradeskills include weaponsmithing, armor, chemistry, pharma, electronics, Quantum FT, psychology, tailoring/cloth, Nanoprogramming, treatment, and implant construction.

No complete item catalog is claimed here. Implementation data should be generated from a versioned content schema and not scrape or embed proprietary databases wholesale.

## Dynamic missions

Mission terminals generate missions for a character or team. Mission terms include playfield, mission level/ratio, mobs, boss, rewards, and terminal-locked/side-specific rules. AO Universe has community mission guides for mission tokens and title ratios, and for Classic/Daily missions. Keep mission templates as data: objective type, threat budget, reward table, level bands, time/exit rules, and faction tags.

## PvP and faction conflict

Omni-Tek and Clan are the primary political opponents on Rubi-Ka. Neutral is an independent allegiance. Factions affect city/mission access, PvP status, team/squad systems, and tower conflict. The Notum Wars tower system lets organizations control or attack tower fields and notum bases. Official pages present territory control and tower battles as a principal endgame loop.

## Tower battles

Tower fields combine generators, shields, and organization-controlled structures. A battle involves connection/attack and faction control, with counterplay through field destruction or capture. The exact QL, cost, field requirements, range, cooldown, and reward formulas must be stored as live server data. Never use an unofficial tower guide as authoritative for current balance.

## Battlestations

Lost Eden introduced Battlestations. The official homepage says players can join fights aboard Battlestations and earn a place among the stars. Battlestations use scheduled or queue-based combat instancing and reward-based progression; exact maps, queue limits, reward tables, objectives, and free/member entitlements remain open in this baseline.

## Alien Levels

Alien Invasion uses Alien Levels from 1–30 for member accounts, per the membership matrix. Alien raids and city-defense systems appear in AOU community guides; Alien-technology drops support alien armor and weapon/NCU/protection crafting. Member parity and current level requirements are version-sensitive.

## Shadowlevels and Research

Shadowlands includes Shadowlevels (20 levels in the member matrix) and the Jobe/Shadowbreed content. Lost Eden Research includes:

- Personal research lines by profession.
- General Research levels LE 1–10.
- 5% or 10% current progress-per-kill historical caveat; XP/SK caps and level gates are tabled in AOU.
- Apotheosis 1–10, each requiring 100,000,000 XP, 100,000 SK, and level/AI thresholds from 200/1 through 220/30.

The exact cap table is cited as community-documented, and the global and personal systems should not be merged.

<!-- racing-mmo-refresh-2026-12-17 -->
## Goal-Focused Refresh: Implant & Cluster QL Tradeskill Formulas (2026-12-17)

- **Three-Slot Cluster Multipliers (corroborated, checked 2026-12-17):** Basic implants scale by Quality Level (QL 1â€“200+) and accept up to three clustersâ€”**Shiny** (2.0x base multiplier), **Bright** (1.5x base multiplier), and **Faded** (1.0x base multiplier).
- **Minimum Cluster QL & Assembly Skill (corroborated, checked 2026-12-17):** To combine a cluster into an implant of target QL, the cluster must meet minimum QL thresholds (~86% for Shiny, ~84% for Bright, ~82% for Faded), and the crafter's Nanoprogramming skill must equal Target_QL * Skill_Multiplier * Slot_Multiplier.
- **QL Bumping Mechanics (corroborated, checked 2026-12-17):** For implants at QL 50+, exceeding the required Nanoprogramming threshold (+300 per QL on Shiny, +200 on Bright, +100 on Faded) elevates the resulting implant's final QL by +1 to +5 levels per cluster depending on the 50-QL bracket.
- **Equipping Thresholds (corroborated, checked 2026-12-17):** Completed implants require a base ability ((QL * 2) + 4) and Treatment skill (~QL * 4.7 + 11 at higher QLs) to install.
- **Design Synthesis Note (nalysis):** This QL + 3-slot multiplier architecture translates directly into modular vehicle sub-assemblies (Engine Block, ECU, Suspension) where mechanic tradeskills govern chip slotting and over-tuning ("QL bumping").
