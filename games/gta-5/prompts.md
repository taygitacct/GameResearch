# GTA 5 — Original Open-World Crime-Drama Implementation Dossier

> Basis: systems and genre synthesis from this profile's sourced GTA V baseline. This is not a clone specification. Every proper noun, mission, character, map, vehicle, brand, and visual identity below is invented or intentionally generic.

## 1. Design target

Build an original contemporary, three-lead open-world crime drama set in a fictional sunlit coastal metropolis and adjacent badlands. Deliver a complete single-player campaign plus a separate, opt-in online co-op experience. The differentiator is a shared-world job economy in which the player rotates among three specialists whose abilities complement one another; no copy of Los Santos, named GTA protagonists, Rockstar brands, or mission structure is permitted.

**Reference-derived pillars**
- Grounded urban exploration, vehicle travel, and outdoor districts.
- Heist planning and replayable score preparation.
- Character switching or parallel objective ownership.
- Contrasting neighborhoods and social worlds.
- A persistent criminal career with meaningful cash and reputation tradeoffs.

**Scope boundary:** target a vertical slice, not a complete 300-hour economy. Preserve multiple difficulty and quality tiers in configuration.

## 2. Art direction

Use a cinematic but grounded style: warm coastal light, pale high-rise districts, amber residential neighborhoods, industrial ports, wet-road reflections, and a pink-to-violet twilight palette. Architecture, vehicles, signage, fashion, and devices must be invented. Avoid exact real or protected landmarks, celebrity likenesses, logos, or recognizable vehicle silhouettes. Produce:
- 3 readable lead silhouettes and distinct wardrobe families.
- 12 urban biome sheets: harbor, casino strip, old town, suburb, canyons, wetlands, refinery, airport, hills, suburbs, transit core, and trailer districts.
- 3 weather families: dry heat, rain, and marine fog.
- Interface art that resembles tactical broadcast equipment rather than a franchise-themed menu.

**Art prompt:** “Design an original modern coastal crime world with believable neighborhoods, invented infrastructure, mixed vehicle traffic, reflective streets, and a cinematic dusk palette. Avoid real brands, landmarks, maps, logos, characters, and recognizable game assets.”

## 3. UI and HUD

Use a compact camera-safe HUD with contextual controls, objective distance, wanted/heat level, heat-source indicators, vehicle integrity, health, ammo, and active cooperative status. Maintain separate Story and Online menu shells. Suggested systems:
- world map with search, filter, legal heat, business income, and fast-travel costs;
- job board for score setup, approach, crew, gear, getaway, and risk;
- character swap panel with location, armor, inventory, and relationship state;
- codex for neutral-faction reputation and owned properties;
- full in-game settings for text scale, color blindness, subtitle size, camera shake, and controls.

No license-plate, advertiser, or graphic treatment should imply a real brand.

## 4. Characters and theme/narrative

Create three original playable specialists:
- a retired planner with institutional knowledge;
- a street-trained fixer with local networks;
- a reckless infiltrator with high-risk mobility.

The central theme is interdependence under unequal personal stakes. Give every lead a private objective, a public crew objective, and at least two relationship choices. Keep criminal consequences visible through changed vendor prices, patrol behavior, and faction trust rather than arbitrary morality points.

NPC cast must use authored roles: planners, wardens, couriers, investigators, dock foremen, witnesses, and rival crews. Bio and dialogue data should remain separate from world-state flags.

## 5. Itemization and equipment

Separate combat, infiltration, planning, and social/vehicle gear:
- damage classes: blunt, compact, rifle, shotgun, nonlethal, and special utility;
- tactical items: smoke, scanner, door bypass, EMP pulse, distraction, armor;
- vehicles: speed, handling, durability, capacity, disguise, and heat signature;
- utility purchases: garages, safehouses, workshop slots, evidence lockers;
- cosmetic-only items clearly isolated from gameplay power.

Use tiered illegal-market inventory with stock, heat-gated sales, durability, and replacement cost. No real weapons or brands unless deliberately licensed. Keep unrecoverable progression out of randomized loot.

## 6. Driving/action modes

Implement:
- on-foot traversal, cover, melee, ranged combat, stealth, swimming, and climbing;
- vehicles for road, off-road, boat, aircraft, and emergency responder classes;
- chase modes using road grip, vehicle damage, traffic response, and pursuing-unit line-of-sight;
- handoff sequences where a lead may switch control while a crew drives or holds a position.

Create a minimum of two handling profiles per vehicle: accessible and simulation, plus traction, brake, weight, and weather modifiers. Chases should route around occlusion and avoid unfair collision spawns.

## 7. Core gameplay loop

`discover opportunity -> investigate -> plan approach -> recruit/prepare -> execute -> escape -> resolve consequences -> invest/reconnect -> unlock harder tiers`

Jobs should contain at least two routes: loud and quiet, each with setup, entry, objective, escape, and cleanup phases. Scores may vary via randomized route conditions, but authored fail states and checkpoint recovery must remain deterministic for QA.

## 8. Progression and economy

Use:
- crew skill trees tied to role;
- income, expenses, bounty/heat, property, workshop, and reputation ledgers;
- fixed mission rewards plus variable bonus for stealth, time, or cargo integrity;
- legal and illegal vendor access;
- limited salvage and durable gear;
- optional cosmetic-only online purchases.

Avoid economy surprises, all virtual-currency lockboxes, or pay-to-win stat items. Balance with a 30-hour campaign target and a spreadsheet of reward curves.

## 9. World systems

World state variables should include time of day, weather, district heat, police posture, traffic density, business hours, and faction availability. Add:
- public events and ambient disputes;
- reactive pedestrians with witness memory;
- district-specific job offers and inventory;
- environmental damage, alarms, locked doors, and destructible utility props;
- radio and emergency dispatch driven by actual game events.

AI entities require a finite state machine, alert levels, search memory, hearing, vision, and friendly/suspicious/hostile tags. Traffic is a population system with route planning, not a hand-placed effect.

## 10. Multiplayer

Keep multiplayer a separate service from Story Mode. MVP:
- 4–8 player free-roam;
- co-op prep and score instances;
- role loadouts and sessioned instancing;
- server-authoritative progress and purchase validation;
- private lobbies and reconnection;
- telemetry opt-in and anti-cheat hooks.

Clearly define cross-platform, matchmaking, save migration, and content entitlements before server work. Do not assume 30-player support.

## 11. Naming

Title: **Neon Harbor**
City: **Marrow Bay**
State/region: **Coastal Commonwealth**
Leads: **Elias Vale**, **Mara Kestrel**, **Jonah Pike**
Factions: **Harbor Union**, **Civic Directorate**, **Ashline Crew**

Names must pass a trademark and real-person likeness check.

## 12. Physics, handling, controls, camera, and audio

Use tuned rigidbody or character controller motion; preserve source magnitudes for easy tuning. Vehicles require suspension, load transfer, tire slip, steering speed, brake bias, and damage geometry. On foot, use root motion with procedural aim and recoil.

Controls:
- left stick move, right stick look, aim and fire separated;
- context action, swap lead, heist tablet, and vehicle exit;
- complete keyboard/mouse and remapping support.

Camera: shoulder combat, chase, cinematic, traffic-aware camera collision, and wheel-to-wheel race orbit. Audio: spatial dialogue, district radio, engine/load harmonics, tire surfaces, weather, sirens, reverb zones, and a licensed-independent score.

## 13. Lighting, environment, and weather

Use a physically based pipeline with time-of-day sun, multiple cloud profiles, rain pooling, wet roughness, fog, and thermal haze. Pooling and puddle routing must be materially and physically coherent. Lighthouse, vessel, signage, and tower lighting should support navigation. Seasonal or weather content is configured in data, not baked as static art.

## 14. Persistence and performance

Save Story state, character inventories, relationships, job results, owned assets, heat, weather, and world timers. Persist online jobs server-side and generate a recoverable replay log. Use async streaming, HLOD, pooled traffic, culling, and budgeted animation systems.

Initial targets: 60 Hz on recommended PC hardware, 30–60 Hz on console profiles where declared, and 1080p–4K internal/render-scale policies. Actual targets require testing. Avoid 100 GB+ minimums unless asset and compression budgets prove it necessary.

## 15. QA test matrix

- three-lead swap during pursuit and in interiors;
- all approach/escape combinations;
- wanted level transitions, witness loss, and reload consistency;
- traffic density at 0–100%, rain/fog/night;
- co-op host migration and reconnect;
- save corruption, cloud overwrite, entitlement removal;
- remapping, FOV, subtitles, color vision, and high contrast;
- driving wheel and gamepad profile tests;
- economy exploit and duplicate-item checks;
- platform suspend/resume and low-memory behavior.

## 16. Staged build prompts

**Prompt 1 — Prototype:** “Create a playable vertical slice of Marrow Bay: one coastal hub, one residential district, one industrial port, third-person movement, cover, three inventory-ready leads, and 12 drivable vehicle prototypes.”

**Prompt 2 — Heist system:** “Implement one planable five-stage score with loud/quiet approaches, crew prep, vehicle escape, witness heat, replay checkpoints, and deterministic fail/recovery states.”

**Prompt 3 — World AI:** “Generate a traffic population, peds, witness, police, and faction-state system that reacts to crime, weather, and time of day without using authored map clones.”

**Prompt 4 — Economy:** “Build the data-driven earnings, reputation, property, gear, and service-cost economy with server-validation hooks and anti-cheat telemetry.”

**Prompt 5 — Online:** “Add 4-player co-op free-roam and instanced scores, reconnect, private lobby, cross-platform policy hooks, and session-save protection.”

**Prompt 6 — Production:** “Complete a 8–12 hour original campaign, 40 replayable activities, accessibility pass, performance profiles, localization pipeline, and QA acceptance suite.”

