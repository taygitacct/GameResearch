# Project Rubi-Ka — Gameplay and Systems

## Core emulator compatibility

The FAQ confirms support for walking, running, jumping, swimming, zoning, all major transportation (Whompahs, Grid, Fixer Grid), chat channels, equipping weapons/armor/implants, concealment and searching, attacks and damage, death/looting, XP/title levels, IP investment, NPC shops/conversations/missions, insurance/reclaim/XP pool, crafting, perks, nanos, and missions. **Confirmed.**

The project explicitly marks this list as incomplete and says items and mechanics may differ from live. It does not provide a complete per-feature or per-class test matrix. **Unknown for full coverage.**

## 18.4 baseline and modifications

The compatibility database is patch 18.4 with slight PRK modifications. Version 18.4 was chosen to better align items/nanos with the latest live client binaries. It was not a copy of Funcom server source and should not be described as exact live parity. **Confirmed.**

## Core combat, movement, and character growth

PRK aims to implement AO-style:

- Regular and special attacks and line-of-sight/range behavior.
- Attack and recharge timing.
- Nano combat, buffs, pets, Hots/Dots, stuns, mezz, debuffs, drains, and damage.
- Evades, armor, damage, death, loot, aggro, and leashing.
- Professions, skill/attribute IP, title levels, perks, implants, and nano programs.
- Class-specific mechanics are likely present in varying completeness.

The public changelog should be used for exact date-specific fixes. Examples include nanoline cooldown enforcement, friendly nanos, implant-clinic restrictions, range/LoS checks, pet behavior, ranged-follow behavior, and concealment cooldown changes. **Confirmed for the listed snapshot.**

## Missions and `.mishroll`

Missions were launched in April 2026 using the ACG/dynamic mission system. A chain/Chosen reward mode in November lets a character search for an item and QL, then complete a three-stage chain and receive that reward. The original-client command is `.mishroll <item id>`; status and clear subcommands are `.mishroll status` and `.mishroll clear`.

In May, `.mishroll` fixes tied reward prices to target item QL and added a minimum QL floor to close an exploit. Mission-rolling tools such as ClickSaver and MishBuddy are permitted. **Confirmed.**

The exact reward database, all ACG rules, and every mission bug should be treated as versioned data. The public server can differ from live. **Unknown/partial.**

## GMI

The Global Marketplace Interface launched in preview May 2026. It provides buy orders, sell orders, price history, and order-book depth. Listings go into escrow, listing count was 6 per character at preview, and the 1B credit cap applied. October 2026 updates raised offer limits to 30 buy and 30 sell, added Trends and item filters, and exposed buy/sell counts and item details. **Confirmed.**

The GMI is a server-authoritative economy feature. The public snapshot does not document escrow internals, transaction protocols, anti-manipulation controls, or exact historical retention. **Unknown.**

## Alien Invasion

Alien Invasion became live in October 2026. Public confirmed rules include:

- One Alien Invasion armor piece may be worn, whether Combined or a component.
- Alien XP carries over to the next alien level.
- Kyr'Ozch Guardian CRU chance scales with aliens cleared (15% at full clear).
- Medics heal; Technicians cast nanos.
- City Raids use team-controlled raid start rules, controller draining/hacking, and first-CRU claims.
- Alien mission spawning and grunts are level/raid-aware.

This is a high-level snapshot, not a complete encounter manual. **Confirmed.**

## Battle Stations

November 2026 Battle Stations are open to levels 20–49. Sign-up terminals exist in Borealis, Newland City, Newland, and Andromeda. Two players on each side start a battle, joining a running battle is allowed, PvP flags are not applied, and death has no XP cost. Victory Points are not yet rewarded. **Confirmed.**

## Pandemonium

Pandemonium and its instanced mode are live. The instanced raid gives one 18-hour lockout per raid copy. A Raid window displays team members. The Beast, Zodiacs, and Night Heart are scripted fights with waves and kite pullback behavior. Exact encounter HP, mechanics, loot, and raid balance are not published in a complete public dossier. **Confirmed/partial.**

## Account-wide ignore

`/ignore <name>` blocks every character owned by that player, including future alts. Ignore data is shared by characters across game accounts registered to the same email. It blocks tells, chat, invites, and duel challenges; `/ignore list` and toggling ignore again manage entries. **Confirmed.**

## Shadowlevel IP

The November 2026 changelog establishes 600,000 Shadowlevel IP per level from level 205, allowing level 220 characters to receive their full IP. It does not publish a complete Shadowlevel IP table or every class-specific spending rule. **Confirmed on policy; detailed table unknown.**

## QoL and stability fixes

Notable public stability fixes include team session stability, client large-memory allocation, team disconnect fixes, team/zone regressions, line-of-sight/range checks, pet and mezz behavior, loot weight, XP wrapping, zone state, mission layouts, door/locker behavior, and server memory. May's changelog cites crash/disconnect, NPC, and long-session fixes. **Confirmed.**

## Unsupported or incomplete areas

Official not-supported features are Land Control/Tower Battles, Lost Eden, and Legacy of the Xan. The FAQ says Inferno/Penumbra issues remain, so those should not be presented as fully implemented. Expansion support is expected to grow, but no fixed support matrix or roadmap is public. **Confirmed.**
