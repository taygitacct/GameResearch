# Palworld — Gameplay and Systems

> First-party/storefront scope; reviewed 2026-12-17. Patch and platform specifics should be rechecked against the current build.

## Core loop

The Steam listing describes an open-world survival/crafting loop spanning combat, farming, building, exploration, and working with Pals. Pocketpair's official page adds capture/raising, combat partners, base construction, resource gathering, production, crops, and power generation.

## Pals and base work

Pocketpair describes Pals with distinct skills and attributes, use as combat partners, and assignment to jobs at player bases. Pals can be assigned to farms or factories; the listing names planting, watering, harvesting, fire production, electricity, and ore mining as Pal-enabled jobs. Automation depends on feeding assigned Pals. The Steam copy also describes breeding with inheritance of parental characteristics; capture probabilities, work suitability, breeding constraints, and progression rules need dedicated versioned verification.

## Multiplayer and progression

Steam lists single-player, online co-op, cross-platform multiplayer, and Workshop support. The current store description states online co-op supports up to 4 players and dedicated servers up to 32; it also mentions player battles and Pal trading. Confirm cross-platform limits, server rules, progression pacing, and PvP behavior from current platform-specific documentation.

## Traversal and exploration

The Steam description says Pals can serve as mounts across land, sea, and air. Dungeons and wildlife sanctuaries are named as exploration targets; the listing frames sanctuary entry and rare-Pal capture as a risky activity. Exact mount eligibility, dungeon generation, and sanctuary enforcement rules remain open.

## Survival pressures

Publisher copy names scarce food and poachers as survival threats and says players may face difficult choices around food and their Pals. Treat this as promotional description; document actual survival meters, penalties, and creature-care behavior only from current system documentation or gameplay verification.

## Version 1.1 update snapshot

Pocketpair's 15 Dec 2026 announcement for v1.1 "Side by Side" says a new mission makes all tower bosses recruitable, adds a new story, 22 Pal skins, furniture, and Extreme difficulty above Hard for some bosses. It also names queued item crafting and bulk switching of base Pals as quality-of-life features. The short announcement does not provide mission prerequisites, boss list, exact queue behavior, or platform rollout details; consult the linked patch notes before treating those specifics as established.

## Research needs

- Map capture, party, breeding, and Pal progression systems with current patch references.
- Document crafting/building progression, base limits, and job/needs simulation.
- Establish current multiplayer modes/player limits and platform differences.
- Capture version and region for live-service/event claims.
# Palworld — Gameplay and Systems

> Sourced baseline; reviewed 2026-12-17. Marketing and patch claims are separated from implementation evidence.

## Core loop

Players explore, fight, weaken and capture Pals, train them, travel on them, breed variants, and assign them to base or factory work. Food, rest, and creature motivation affect base work. Poaching, rare wildlife sanctuaries, crafting, production, and player-versus-player conflict form additional loops. [1][2]

## Capture, combat, and progression

- Pals are captured with spheres; lowering a target's health is described as increasing capture probability.
- Pals have elements, skills, individual stats, and different work suitability.
- Mounts traverse land, sea, and sky.
- Breeding can pass inherited characteristics to offspring.
- The Steam description mentions sacrifice, but this is marketing phrasing and should not be expanded into a precise mechanic unless implementation is confirmed.

## Base and automation

Pals collect resources, farm, generate power, mine, and operate factory machinery. The official page says their motivation depends on food and rest. The v1.1 update adds queued item crafting and a bulk switch for Pals assigned to base work. [1][3]

## Multiplayer and conflict

Official copy supports 4-player co-op and 32-player dedicated servers. It also describes fighting or trading Pals and attacking other players to take Pals or items. Exact raid rules, PvP balancing, server settings, and platform restrictions remain unresolved. [1][2]

## Update 1.1 snapshot

Pocketpair's 2026-12-15 notice states:

- All tower bosses can become allies through a new mission.
- A new story, 22 Pal skins, furniture, and Extreme difficulty beyond Hard are added.
- Item crafting can be queued.
- Base Pals can be switched in bulk.

The announcement is a claim-level summary; exact boss names, unlock gates, bosses receiving Extreme, quantities, and balance changes require the Steam patch notes or another implementation-specific source. [3]

## Open systems gaps

Detailed recipe/economy tables, day/night survival tuning, hunger, temperature, stamina, tech unlocks, Pal stats, breeding probabilities, sanctuary rules, raid outcomes, and server mods are not documented in this baseline.

[1] [Pocketpair official Palworld page](https://www.pocketpair.jp/games/palworld/)  
[2] [Steam store page](https://store.steampowered.com/app/1623730/Palworld/)  
[3] [Pocketpair v1.1 announcement](https://www.pocketpair.jp/game-news/%e3%80%8e%e3%83%91%e3%83%ab%e3%83%af%e3%83%bc%e3%83%ab%e3%83%89%e3%80%8fv1-1%e3%82%a2%e3%83%83%e3%83%97%e3%83%87%e3%83%bc%e3%83%88%e3%80%8cside-by-side%e3%80%8d%e9%85%8d%e4%bf%a1%e9%96%8b%e5%a7%8b/)
