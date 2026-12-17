# GTA 6 — Original Coastal-Crime Implementation Dossier

> Basis: the sourced GTA VI public baseline. This dossier separates confirmed public framing from unknown mechanics. It contains no clone map, mission, character, quote, logo, brand, or protected setting. GTA VI's mechanics, online mode, PC status, performance, and engine remain unknown unless first-party sources are later added.

## 1. Design target

Create an original dual-protagonist, modern coastal-crime game about a couple or interdependent pair caught in a regional conspiracy. Use a fictional state with a tropical port, subtropical wetlands, island chain, refinery country, and remote uplands. The public GTA VI baseline confirms a dual-lead premise and regional setting only; no playable mechanic, mode, mission, progression, or online feature should be presented as GTA VI fact.

**Original pillars**
- Two specialists whose lives and decisions influence the campaign.
- Heat, witness, pursuit, and fugitive-state systems.
- Region-spanning jobs across dense city, coast, swamp, and rural areas.
- Grounded relationship progression and faction consequences.
- Separate confirmed/unknown documentation for every implementation claim.

## 2. Art direction

Use sun-saturated tropical glamour, reflective waterfronts, dense neon and art-deco-inspired architecture, wetlands, working marinas, and heavily commercialized tourist zones. Invent every building, street name, wildlife behavior, vehicle, and costume. Use contrasting palettes: sea-glass cyan, coral, humid gold, storm violet, refinery amber, and night-market magenta.

**Art prompt:** “Create an original tropical coastal state for a crime-drama game, with a bright modern city, vacation coast, island waters, wetlands, industrial hinterland, and remote uplands. Invent every landmark, vehicle, brand, character, and map. Avoid any real-world game map or identifiable franchise imagery.”

## 3. UI and HUD

Build a clean, contextual HUD with:
- lead status, wanted/heat, vehicle integrity, ammo, and objective;
- active relationship and faction signals;
- mission route, witness, pursuit, and contraband indicators;
- pair swap and shared-plan panel;
- photo, radio, map, and evidence boards.

Menus must distinguish campaign, free-roam, and not-yet-confirmed services. Avoid “GTA-style” brand shells and keep real devices, brands, and stores out of mockups.

## 4. Characters and theme/narrative

Create two original leads:
- **Inez Vale**, a resourceful former marine technician rebuilding family stability.
- **Cole Mercer**, a former dock medic tied to a regional smuggling network.

They are protagonists, not a protected-character imitation. Theme: trust under structural pressure—debt, family obligation, corruption, tourism, and ecology all shape choices. Supporting roles include a friend/handler, boatyard operator, club owner, media hustler, bandit, and predatory banker. Keep relationship state, public obligation, and trust in separate data systems.

## 5. Itemization

Define four categories:
- tools: lock bypass, scanners, underwater camera, signal relay;
- combat gear: original weapon classes, armor, thrown utility;
- mobility: road/boat/air/light off-road vehicles;
- job assets: disguise sets, storage, crew supplies, and safehouses.

Inventory should remain readable without licensed weapons or exact protected item designs. Use durability, encumbrance, heat legality, and replacement cost. Cosmetics may be separate and must not grant a combat advantage.

## 6. Driving/action modes

MVP action:
- on-foot cover and melee, ranged combat, stealth, swimming, and climbing;
- road and off-road handling for wet, sand, gravel, and bridge conditions;
- boats with hydrodynamics, tides, prop damage, shallow water, and docking;
- aircraft only if a scope-approved pilot mode; do not infer confirmation from another series.
- chase, escape, and evidence cleanup modes.

Use surface traction, dive buoyancy, weight, suspension, tire slip, drag, and damage tuning. No exact clone of real or fictional vehicle handling.

## 7. Core gameplay loop

`hear opportunity -> choose lead -> gather evidence -> secure tools -> plan route -> execute -> evade/resolve -> divide consequences -> repair/upgrade -> unlock regional tier`

At least two approaches per score should alter NPC and police response. Partner abilities influence planning but should not be mandatory; both leads must have a complete solo mode.

## 8. Progression and economy

Track:
- role XP, skill ranks, relationship trust, regional reputation;
- cash, debt, lawful income, illicit income, fees, and property;
- crew cost and reliability;
- vehicle and equipment upgrades;
- hidden variables for witness memory and contraband.

Recommended anti-unknowns: no battle pass or seasonal currencies until official scope; no randomized paid loot; no stat advantage in cosmetics. Every economy number lives in balance tables.

## 9. World systems

World modules:
- traffic, boats, and public transport;
- peds with routines, confidence, memory, and witness behavior;
- heat tied to observation, alert duration, and escape zones;
- radio and emergency dispatch based on live events;
- business hours and route closures;
- wetland/riparian ecology and seasonal wildlife.

For GTA VI unknown mechanics, mark any specific online, pursuit, or AI claim as a proposed implementation, not a confirmed Rockstar feature.

## 10. Multiplayer

Because official public sources reviewed here do not confirm an online mode, multiplayer is **out of scope for the first vertical slice** unless the customer changes scope. Predefine service boundaries for:
- profile data;
- session invites;
- private/public lobbies;
- co-op mission instances;
- server-authoritative rewards;
- crossplay and content entitlements.

Do not represent GTA+, GTA Online, or a released in-game purchase model as a GTA VI fact.

## 11. Naming

Title: **Tidebound**
State: **Solara**
City: **Cinderhaven**
Regions: **Keys of Nacre, Glasswind Wetlands, Port Gallow, Ambersaw, Kalora Peaks**
Leads: **Inez Vale** and **Cole Mercer**

Run trademark, geography, character, and title checks before production.

## 12. Controls, camera, audio

Support:
- two-stick combat/cover, context vehicles, pair switching, and remapping;
- shoulder and lead-follow cameras with interior collision;
- accessibility toggles for camera shake, aim assist, subtitles, and reticle contrast.

Audio: physicalized weather, marina ambience, animal and insect bed, tropical rain, docking waves, spatial radio, ferry traffic, and an original score by brass, synth, steel, and percussion. No copied soundtrack or radio station identities.

## 13. Lighting, environment, weather

Use physically based wetness, sea haze, high noon glare, cloud shadows, marine fog, storms, and sunset saturation. Wetlands should use dynamic water levels and navigation changes. Wildlife and plant scenes are ecological context, not exact protected designs. Provide performance-safe low, medium, and high weather profiles.

## 14. Persistence and performance

Persistence:
- lead state, inventory, relationship, assets, heat, score outcomes;
- evidence, crew, witness, district, and weather-state data;
- server profiles if multiplayer is later approved.

Use streamed cells, pooled vehicles/peds, async world-loading, LOD/occlusion, and deterministic seeds. Do not promise console resolution or frame rate. Set budgets as acceptance targets after a platform build exists.

## 15. QA tests

- dual-lead swap in vehicle, chase, and interior states;
- wet grip, boat draft, and shallow-water recovery;
- storm, flood, and lightning performance;
- witness, heat, and clean-escape edge cases;
- no unresolved mission flags or partner stuck states;
- save migration and corrupted-save recovery;
- subtitle, contrast, camera, remap, and hold-toggle variants;
- benchmark and memory stress on each platform.

## 16. Staged build prompts

**Prompt 1 — Vertical slice:** “Create Cinderhaven Bay: one authored district, marina, wet-road driving, two original leads, cover movement, swimming, boat launch, and weather/radio systems.”

**Prompt 2 — Dual-lead story:** “Implement a local two-lead campaign where each lead has an independent route and a shared consequence state. Invent all names and factions.”

**Prompt 3 — Regional world:** “Build the Keys, wetlands, industrial port, and uplands as distinct streaming regions with original flora/fauna and traffic patterns.”

**Prompt 4 — Score loop:** “Create one evidence board with intel, crew, entry, escape, witness, and post-job consequence phases.”

**Prompt 5 — Pursuit/heat:** “Prototype a configurable observation, heat, chase, search, and de-escalation system with road, foot, boat, and air support policies.”

**Prompt 6 — Production:** “Add original content, accessibility, localization, save hardening, telemetry, platform profiles, and QA; stop before any online or PC claim unless explicitly confirmed.”

