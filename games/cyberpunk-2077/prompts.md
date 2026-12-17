# Cyberpunk 2077 — Original Megacity-RPG Implementation Dossier

> Basis: the sourced Cyberpunk 2077 baseline. This is an original systems and genre dossier, not a recreation of Night City, V, Johnny Silverhand, Panam, Judy, factions, brands, maps, or protected story elements.

## 1. Design target

Build a first-person/third-person optional open-world cyberpunk action RPG in a fictional megacity. The player is a customizable freelance courier who takes gigs, modifies a body and skill network, and navigates corporate, underworld, and street-faction choices. Keep base campaign, paid district expansion, and free update data separate.

**Pillars**
- classless or hybrid build progression;
- gig selection with consequential outcomes;
- augmentations and hacking;
- dense vertical districts;
- shooter, stealth, melee, and dual-wield approaches;
- a district expansion with espionage and faction control.

## 2. Art direction

Use layered corporate towers, market streets, industrial sprawl, transit rings, dense signage, and ruined peripheral districts. Invent city geometry, brands, advertising, implant styles, and fashion. The palette may combine cool glass with warm cabin and market light, but no exact Night City art or copyrighted character designs.

**Art prompt:** “Create an original neon-noir megacity split by polished corporate towers and improvised street districts, with rain, dense transit, practical body-modification culture, and synthetic signage. Invent all brands, implants, characters, maps, and architecture.”

## 3. UI and HUD

Use:
- health/armor/charge, ammo and cyberware capacity;
- minimap, objective, district heat, and network trace;
- phone/mission board and consequences feed;
- implant management, perk tree, inventory, crafting and appearance;
- combat and hacking overlays with clear target state.

Support text scaling, subtitle style, color-independent markers, reduced HUD, and remappable controls. Separate base, expansion, and mod inventory content.

## 4. Characters and themes

Create:
- **Rook**, a customizable courier protagonist;
- an anarchic musician engram or original AI contact;
- a nomad pilot, braindance archivist, street fixer, and corporate defector.

Theme: power over identity. Body modification, debt, data ownership, and institutional control create tension. Every major choice should identify a district, relationship, or objective consequence.

## 5. Itemization

Separate:
- weapons: sidearm, rifle, shotgun, melee, smart, silenced, and dual-wield configurations;
- cyberware: optic, nervous, skeleton, arm, dermal, organ, and utility slots;
- gear by slots and attribute families;
- consumables and crafting components;
- clothing by style/cyberware compatibility;
- cosmetic “Glamdocs” with no stat advantage.

Use item tiers, mod sockets, durability, and build caps. Keep exact 2.0/2.5 balancing separate and implementation-defined.

## 6. Action and driving modes

Deliver:
- ranged, melee, stealth, takedown, cover, and dual-wield playstyles;
- hacking: trace, access, reboot, distraction, and chain-attack mechanics;
- vehicle classes for road, air, and mass transit;
- on-foot and vehicle combat with controlled exit/entry.

Vehicle handling needs acceleration, grip, brake, mass, damage, and weather. No real-world brands or exact motor models.

## 7. Core gameplay loop

`receive gig -> investigate -> choose entry -> prepare build -> execute -> resolve consequence -> harvest intel/gear -> upgrade -> unlock district or ending`

Use gig templates for extraction, espionage, courier, courier theft, rescue, sabotage, and investigation. Dynamic missions must have authored tests for fail/recovery.

## 8. Progression and economy

Track:
- street role XP and perk points;
- cyberware slots, capacity, and side effects;
- weapon crafting and mod quality;
- credits, repair, fast travel, implant, and vehicle costs;
- district reputation and faction trust;
- gear ownership and stash capacity.

Avoid paid stat items. Expansion content uses a dedicated progression tree and separate DLC entitlements. Free updates are additive and must preserve existing saves.

## 9. World systems

World modules:
- district traffic and transit;
- peds with occupation, alert, and witness state;
- police/corporate security escalation;
- data and hacking networks;
- business hours and dynamic contracts;
- property, gang control, and radio dispatch.

NPC AI uses perception, search memory, armor, alarm, and retreat behaviors. Ecological systems are optional and unsupported by this source baseline.

## 10. Multiplayer

Research confirms no multiplayer requirement for the sourced baseline. Keep the first release single-player. Optional co-op DLC would require:
- separate instanced missions;
- host authority;
- player build sync;
- loot and anti-cheat rules;
- privacy and crossplay documentation.

Do not claim exact mode or player count.

## 11. Naming

Title: **Chrome Current**
City: **Irix Nine**
Districts: **Glass Crown, Low Relay, Kestrel Ward, Red Current, The Badlands Ring**
Leads: **Rook**, **Vela**, **Jun Mercer**

Run trademark and real-person likeness checks.

## 12. Controls, camera, audio

Provide first-person default and optional third-person view for selected activities. Aiming, melee, hacking, driving, and cover require separate profiles. Include remapping, aim assist, hold/toggle, reduced motion, subtitles, and visual network states.

Audio: spatial gunfire, implanted HUD tones, data-stream sounds, street markets, transit, rain, broadcast music, and original synth/industrial score. Hacking has a distinct cadence and no copied station identities.

## 13. Lighting, environment, weather

Use dense city lighting, rain reflection, fog, smog, neon spill, interior practicals, and haze. Lighting must communicate zoning and danger. Weather affects traction, visibility, reflections, and network noise. Avoid unsafe seizure patterns and limited-contrast status effects.

## 14. Persistence and performance

Persist:
- appearance and augmentations;
- inventory/crafting;
- quests, choices, reputation;
- hacked systems and district state;
- installed DLC and update flags.

Use streamed districts, async asset loading, pooled vehicles/peds, and a relocation-safe save migration format. Steam performance data is not a substitute for platform benchmarks.

## 15. QA tests

- all builds and dual-wield loadouts;
- implant capacity and respec;
- hacking chain interruption;
- base vs. expansion inventory and quest state;
- free update with old saves;
- DLC removed or unavailable;
- driving, combat, and loading-state transitions;
- mod rejection and crash recovery;
- localization, subtitles, color, seizure, and remapping.

## 16. Staged build prompts

**Prompt 1 — Megacity block:** “Create a playable original city block with two corporate/market approaches, rain, transit, traffic, interior and rooftop traversal.”

**Prompt 2 — Hacking/combat:** “Build a configurable five-skill cyberware system with guns, melee, stealth, dual wield, scanning, and network tracing.”

**Prompt 3 — Gig economy:** “Implement data-driven gigs with entry, extraction, espionage, witness, district reputation, and consequence outcomes.”

**Prompt 4 — Expansion:** “Create a separate walled expansion district with its own faction roster, dedicated skill tree, missions, weapons, and save boundary.”

**Prompt 5 — Mod/io framework:** “Create an in-game opt-in content browser with integrity signing, sandboxed file ingestion, and explicit compatibility state.”

**Prompt 6 — Production:** “Complete 12–20 hours of original campaign plus replayable gigs, accessibility, platform profiles, DLC/update separation, save migration, and QA.”

