# Anarchy Online

> Research status: Research complete — sourced baseline
> Last reviewed: 2026-12-17
> Source-list category: MMORPG
> Coverage note: Core/faction/lifecycle information uses first-party Funcom and Steam records; detailed live balance, class tables, exact IP costs, and all expansion data remain build/date-sensitive.

## Summary

Anarchy Online is a 2001 science-fiction MMORPG developed and published by Funcom. Players create a character on the terraformed planet Rubi-Ka, choose Omni-Tek, Clan, or Neutral allegiance, and advance through skill and stat allocation, equipment, nanos, perks, implants, mission contracts, social organizations, faction conflict, and expansion zones. The official site describes an open sci-fi universe with four character breeds, 14 classes in the member program, the Shadowlands, Alien Invasion content, and Notum-controlled tower warfare.

## Research index

- [Overview](overview.md)
- [Gameplay and systems](gameplay-and-systems.md)
- [World and characters](world-and-characters.md)
- [Art direction and visual references](art-direction-and-visual-references.md)
- [Technical and assets](technical-and-assets.md)
- [Sources](sources.md)
- [Implementation prompt dossier](prompts.md)

## Verified baseline

- Four base breeds: Atrox, Nanomage, Opifex, and Solitus.
- 14 professions: Adventurer, Agent, Bureaucrat, Doctor, Enforcer, Engineer, Fixer, Martial Artist, Meta-Physicist, Nano-Technician, Soldier, Trader, Keeper, and Shade.
- Three factions: Omni-Tek, Clan, and Neutral.
- Title levels and levels 1–220 are distinct progression concepts; the member page lists 220 as the member maximum and 200 as the free-account maximum.
- Free/membership entitlements include a 12-versus-14 class limit and differing access to expansion, level, vehicle, market, alien, Shadowlevel, and research systems.
- IP is gained on levels and spent across abilities and skills; title-level bands change IP awards. Exact live cost curves and tables require versioned data and an in-game/exported calculator.
- Lost Eden research levels run from LE 1 through 10, with Apotheosis levels 1 through 10 extending beyond base Research under Lost Eden.

## Open gaps

- Exact current 200/220 skill/ability caps and breed/profession combinations for all live patches.
- Complete IP cost formula, curve coefficients, temporary skill reset mechanics, and duplicate calculations for all skill types.
- Full 14-profession strengths, nanoline lists, weapon/armor pools, perk trees, and 13 implant-slot cluster mappings.
- Versioned NCU, weapon, armor, tower-field, Battlestation, alien-level, Shadowlevel, perk, and nano catalogs.
- Confirmation of current expansion packaging, service status, account entitlements, and PC hardware beyond the Steam/store baseline.
- Named NPC and faction-role mapping with direct in-game or first-party imagery remains incomplete.

## Design observations

The game's most reusable idea is the interplay of non-exclusive character growth systems: breed and profession constrain a ladder, but attributes, skills, IP, equipment, nanos, perks, research, and implants can be rebalanced toward a role. That produces planning, optimization, and substitution loops rather than simple level rewards. For an original build, keep the systems modular and versioned, with one authoritative stat-budget engine and explicit entitlements rather than a fixed modern-MMORPG class/level kit.
