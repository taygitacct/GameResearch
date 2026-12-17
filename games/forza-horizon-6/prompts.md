# Forza Horizon 6 — Original Open-World Racing Implementation Dossier

> Basis: the sourced Forza Horizon 6 baseline. This dossier is for an original open-world racing experience and explicitly avoids licensed cars, real brands, exact Japan map data, exact campaign copy, and protected festival identity.

## 1. Design target

Build an original open-world racing festival that begins in a touring/rookie role and progresses toward festival leadership. Set it in a fictional East-Asian-inspired region with dense cities, suburbs, mountains, coasts, industrial districts, forests, and seasonal weather. The campaign combines discovery, vehicle collection, time attacks, social meets, and community creation.

**Pillars**
- welcoming discovery over punishment;
- arcade-simulation handling with assists;
- event, road, off-road, touge, and drag variety;
- seasonal and social events;
- player-built estate and community tools;
- 550–car-scale scope as a production aspiration, not a requirement.

## 2. Art direction

Use four-season landscapes, late-afternoon mountain roads, night market streets, wet docks, rural forest passes, and a lively neon festival. Vehicles must be fictional or properly licensed. Avoid real-world game locations and exact brand liveries. Reference broad landscape and motorsport imagery only.

**Art prompt:** “Create an original open-world racing festival across a fictional coastal mountain region with invented cars, liveries, signs, roads, and festival architecture. Use scenic scale and welcoming motion rather than a specific real or fictional map.”

## 3. UI and HUD

Use a low-clutter driving HUD:
- speed, gear, route, delta, lap and checkpoint;
- assists, damage/vehicle integrity, weather and surface;
- wristband/rank, discovery, collection, and online status;
- event start, replay, garage, meet, and creation menus.

Accessibility features:
- granular high contrast;
- proximity radar;
- route guidance and sign language/subtitle alternatives;
- scalable text and audio cue controls;
- color-independent race signals.

Do not assume the exact accessibility post-launch state; test shipped features.

## 4. Characters and theme/narrative

Create the player as a customizable guest driver. Festival cast includes an organizer, rival, mechanic, photographer, off-road guide, and touring host. Rival and mentor roles should be concise and original. Theme: mastery through local knowledge and shared motoring culture rather than hostile domination.

Event stories are modular and avoid imitation of named expansion cast or campaign arcs.

## 5. Vehicle/itemization

Vehicle classes:
- hatch, compact, touring, grand tourer, sports, hyper, rally, drift, off-road, truck, and electric;
- fictional manufacturers and models;
- no paid stat advantage.

Attributes:
- power, acceleration, braking, handling, grip, weight, aero, drivetrain, and terrain.

Upgrades:
- engine, drivetrain, tires, suspension, brakes, aero, weight, and cosmetics;
- class/index rating from deterministic data;
- shared tuning and preset metadata.

Cosmetics include paint, decals, rim, aero, and window patterns. A 550+ roster is aspirational; initially ship 40–80 vehicles and expand.

## 6. Driving/action modes

Modes:
- road sprint, circuit, touge, drag, drift, rally, time attack, festival knockout, and playground skill events;
- solo, co-op, PvP, Car Meet, drag meet, and hide/seek;
- co-op Link Skills and shared objective routes.

Handling:
- accessible grip; intermediate; simulation;
- steering line, tire slip, toe/camber, brake bias, aero, differential, suspension, weight transfer, traction control and ABS assists;
- wheel 540-degree support only if hardware is tested;
- drift and off-road modes must have distinct tuning envelopes.

## 7. Core gameplay loop

`discover route -> enter meet -> qualify -> tune/car-hop -> complete event -> earn rank/wristband -> unlock festival tier -> collect/build -> share -> revisit`

Use a Collection Journal and season or playlist cycle for repeatable goals. Event rewards are skill, credit, rank, vehicle, or cosmetic—never mandatory player purchases.

## 8. Progression and economy

Track:
- credits, rank, wristbands, collection slots, house/estate, garage, parts, and seasonal rewards;
- reward pools with pity/probability documentation;
- tuning and share economy;
- edition and DLC entitlements.

No paid loot boxes or stat-exclusive purchases. Housing/estate building uses a separate budget and placement validation.

## 9. World systems

World modules:
- traffic population and mixed road users;
- rival AI by race type;
- dynamic weather and four seasons;
- road temperature/wetness and surface types;
- radio, meet, and festival state;
- discovery, road, speed, and drift records.

Traffic should have route classes, density, merge, lane, and parking behavior. AI has skill, aggression, line choice, recovery, drafting, and rubber-banding controls in data.

## 10. Multiplayer

MVP:
- co-op campaign and free-roam;
- private and public sessions;
- ranked/event lobbies;
- The Eliminator and Hide & Seek if scoped;
- server or authoritative relay for races;
- reconnect and region failover.

Document cross-platform and persistent internet requirements before implementation. Festival creation and estate building may be local state plus synchronized snapshots.

## 11. Naming

Title: **Sunline Festival**
Region: **Kazanara**
City: **Aster Bay**
Mountain pass: **Sumi Ridge**
Coast: **Glasswater Peninsula**
Rivals: **Mira Tan**, **Theo Vale**, **Sora Kato** (invented and subject to name-check)

## 12. Controls, camera, audio

Support gamepad, keyboard, wheel, and assist profiles. Camera modes:
- chase, near, cockpit, bumper, cinematic, photo.

Camera collision and FOV must maintain road readability. Wheel input: linear range, deadzone, saturation, force feedback, and per-vehicle steering angle.

Audio:
- engine harmonics, turbo/EV sound, tire, suspension, surface, impacts;
- spatial traffic and crowd;
- original radio genres;
- accessibility cues for route and opponents.

## 13. Lighting, environment, weather

Use PBR materials, seasonal foliage, wet asphalt, puddles, fog, snow, heat haze, wind and light shafts. Night signs and storefronts support navigation without licensed brands. Weather and daylight can alter friction and visibility through configuration.

## 14. Persistence and performance

Persist player profile, garage, rank, tuning, journal, estate, community creations, DLC, and online state. Server state includes race results, leaderboard proofs and unlock claims.

Use world streaming, vehicle/ped pooling, LOD, occlusion, and async save. PC baseline should use 16 GB tier targets only as a design reference and require real benchmarks. Console and PS5 parity are unknown until platform builds exist.

## 15. QA tests

- 540-degree wheel and all assists;
- wet/snow/dirt/gravel/drag grip;
- traffic density and AI rubber-banding;
- 1–8 player race and reconnect;
- estate placement and file-size limits;
- tuning share tampering;
- DLC/entitlement removal;
- save corruption/cloud overwrite;
- 4-season streaming and lighting;
- contrast, subtitles, remapping, and localization.

## 16. Staged build prompts

**Prompt 1 — Driving slice:** “Create 8 km of fictional mountain/coastal road with invented traffic and vehicles, four handling profiles, two race types, weather and wheel support.”

**Prompt 2 — Festival campaign:** “Implement rank, wristband, Collection Journal, meet events, and a rookie-to-Legend progression on original names and assets.”

**Prompt 3 — World and AI:** “Build traffic, route planning, festival rivals, seasonal weather, road surfaces, and a mixed-district open world.”

**Prompt 4 — Social creation:** “Implement EventLab-style route creation, estate building, garage sharing, Car Meets, and replay-safe community uploads.”

**Prompt 5 — Multiplayer:** “Add co-op, private/public lobbies, race authority, reconnect, co-op skills, and anti-tamper leaderboards.”

**Prompt 6 — Production:** “Complete 30–50 hours of content, 40–80 fictional vehicles, accessibility, platform profiles, DLC separation, localization, and QA.”

