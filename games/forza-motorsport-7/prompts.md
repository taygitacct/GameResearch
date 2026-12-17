# Forza Motorsport 7 — Implementation Dossier

## Purpose and evidence boundary

This dossier turns the official-storefront baseline into an original motorsport implementation. It retains useful systems: a 700+ vehicle-sized class system, 30-destination/200-track-style catalog, changing conditions, career/race events, drift/drag/time-attack, Track Limits, Tag/Virus/Pass-the-IT, Race Shop, multiplayer meetups, tuning, and a 2–24 player competitive shell. It does not reproduce Forza assets, branding, real-world models, UI, or licensed liveries. Store claims are promotional evidence only. Windows edition, Xbox One, and Xbox Series X|S behavior is not assumed identical. Career rules, full tuning model, tire/fuel/weather behavior, damage, rewards, GPU/DX/storage requirements, accessibility feature details, and live multiplayer status remain open.

## 1. Guardrails

- Invent the vehicle, class, manufacturer, circuit, and event names.
- Do not claim a store claim is final behavior across editions.
- Tag every data bundle as **PC/Windows**, **Xbox One**, **Xbox Series X|S**, **edition**, **region**, and **build/date**.
- Keep 700+, 30 destinations, and 200 tracks as storefront-derived catalog targets only, not verified implementation counts.
- Do not represent a vehicle or track as downloadable, licensed, or accessible until entitlement verification.
- Model a track, weather, damage, and replay state as versioned data.
- Mark online multiplayer, leaderboards, and server features as unverified live status until a dated service notice is available.
- Separate minimum/recommended settings; the partial storefront OS/CPU/RAM data is not a complete requirement table.
- Keep all economy and progression server-aware; no source verified exact career or reward tables.

## 2. Original art and UI style

Create an original premium motorsport identity: crisp black graphite, white/type hierarchy, trackside amber, and one configurable livery accent. Vehicles should use fictional brands and geometry. Spectators and infrastructure should support scale without recognizable real-world branding.

UI:
- Race setup, class, assists, tuning, replay, and track-conditions panels.
- Large lap delta, position, lap, gear, speed, and tire/repair warnings.
- Drift scoring has direction, angle, speed, chain, multiplier, and zone status.
- Track Limits panel distinguishes corner exit, lap invalidation, and repeated penalty.
- Accessible icons plus text for pit, weather, damage, and penalties.
- Same readable layouts across 16:9, ultrawide, and split-screen.

## 3. Theme and roster

Theme: a professional “Velocity Summit” circuit series connecting fictional city, park, desert, and coastal destinations.

Vehicle roster:
- Fictional road, touring, prototype, drift, drag, rally/track, and super/experimental families.
- Each class uses P-rating or independent PI-like class stats.
- Physical package: drivetrain, curb weight, center of gravity, tire widths, aero, engine, gearing, brakes, suspension, differential, and damage state.
- Two- and four-wheel handling classes.
- Livery sets, wheel sets, tuning parts, and upgrades are original.

The player role is a racer/tuner/creator with no fixed story character. Add an optional avatar/profile and crew identity if needed, but do not invent a canonical protagonist.

## 4. Itemization and vehicle systems

Vehicles are inventory/garage entities. Upgrades include:
- Engine, induction, and cooling.
- Drivetrain and gearbox.
- Tires and wheels.
- Brakes.
- Suspension and alignment.
- Aero.
- Weight.
- Differential.
- Drift-angle component.
- Drag launch or track-specific component.

Use a class/PI score derived from tunable stats. Parts must report changed behavior and current legal class. Preserve stock, tuned, and sanctioned build profiles.

Race Shop:
- Buy and sell vehicles or test a licensed build.
- Install upgrades with visible credit costs.
- Rebuild or apply a preset.
- Store a race, drift, drag, time-attack, and split-screen setup.
- No casino/loot/economic assumptions unless separately sourced.

## 5. Gameplay loop

1. Choose event and weather/conditions.
2. Select or tune a vehicle.
3. Inspect legal class and track limits.
4. Practice or qualify.
5. Race with assists, fuel/tires/damage policy, and session rules.
6. Earn credit, reputation, collectable vehicle, or event unlock.
7. Apply tuning/parts.
8. Revisit the track under evolving conditions.
9. Enter online, meetups, or creator mode.

Career structure remains unknown; implement a data-driven series node graph rather than a fixed modernized sequence.

## 6. Mechanics

Simulation modules:
- Tire load, grip, slip angle, slip ratio, temperature, wear, and pressure.
- Brakes, ABS, traction control, stability, differential, aero, drivetrain, and engine torque.
- Fuel and damage only if event rules enable them.
- Surface, water, rubber, and curb state.
- Track limits: boundary, cut, repeated violation, reset, and penalty.
- Dynamic weather, time, cloud, humidity, track temp, and runoff.

Race:
- Grid, starting, formation, rolling, sprint, and endurance variants.
- AI skill, aggression, race line, rubbering in, and failure states.
- Safety conditions and session restarts.
- Time attack sectors and ghosts.
- Drift zones, angle, speed, chain, gate, and multiplier.
- Drag staging, launch, shift, and red-light start.

Every event rule must be serialized and replayable.

## 7. Progression and economy

Use account-level:
- Motorsport career rank.
- Manufacturer/region reputation.
- Garage/class collection.
- Credits.
- Parts.
- Event licenses or divisions.
- Cosmetic unlocks.
- Unverified “Race Shop” entitlements.

No exact product-store credit values or DLC rewards may be invented. All progression is idempotent and event-transaction audited. Repeated track conditions can create new event states without altering permanent world rules.

## 8. Multiplayer and competition

Support 2–24 player sessions for the advertised target, with 2-player local/split-screen where platform policy allows. Implement lobby host, class restrictions, private/public meetup, spectator, voting, qualifying, race duration, and rolling grid.

Separate:
- Practice/time attack.
- Standard race.
- Drift.
- Drag.
- Tag.
- Virus.
- Pass the IT.

Tag-like games require rules for tag state, immunity, role switch, reset, score, and spectator-readable status. No exact Microsoft implementation should be cloned.

Maintain cross-platform compatibility behind explicit edition flags. Xbox Live/online subscription requirements and current server availability remain a setup-time service check, not a hard claim.

## 9. Naming

Use fictional vehicle brands, model names, destinations, race series, and modes. Never reuse real-world logos or protected livery motifs. Keep stable IDs for makers, models, tracks, parts, events, and reward bundles. Naming and catalog order must be locale-aware.

## 10. Physics and handling

Implementation targets:
- Fixed-step 180/360 Hz physics in a platform-appropriate loop.
- 1 ms-to-frame telemetry budget validation.
- Wheel/suspension, tire, drivetrain, aero, and chassis modules.
- Force feedback with torque, curb, slip, engine, damper, and tire-effects.
- Controller steering curves, dead zones, linearity, assist, and sensitivity.
- Steering Angle and drift-specific control upgrades.
- Platform parity: no identical behavior until tested.

Controls:
- Keyboard, controller, wheel, accessibility presets.
- Remappable controls.
- Difficulty levels.
- No rapid button press.
- Single-stick mode.
- Camera comfort settings.
- Automatic or user-defined transmission.

Camera:
- Chase, near chase, bumper, cockpit, orbit, TV, and replay.
- Cockpit camera remaps.
- Split-screen independent.
- Replay timeline and telemetry overlay.

Audio:
- Engine orders, intake/exhaust, transmission, tire, aero, curb, wet track, spectator, and penalty cues.
- Captions/visual indicators for countdown and critical alerts.
- Mix independent engine, effects, voices, and music.

## 11. Lighting, environment, and weather

Support clear, overcast, rain, wet-dry transition, dawn/dusk/night, HDR tone, and local post effects. Reflections should communicate water, wet asphalt, brake heat, and vehicle class. Weather must not make off-track boundaries unreadable or hide track-limits surfaces.

Create 30 fictional destination areas with 200 event-layout variants only as an aspirational target, not a sourced count. Track conditions vary by weather and repeated return, with replay serialization.

## 12. Persistence and performance

Persist garage, builds, tuning, credits, unlocks, career, settings, livery, event records, ghosts, race shop, and online entitlement state.

Performance:
- Store partial Windows OS/CPU/RAM metadata only as a legacy claim.
- Measure GPU, DX, storage, minimum/recommended, and FPS/4K targets from test rigs.
- Platform matrix: PC, Xbox One, Xbox Series X|S.
- Server, save, and ghost integrity.
- Use atomic save and cloud conflict policy.
- Track 2–24-player bandwidth and split-screen frame cost.

## 13. QA acceptance tests

1. Track, build, tire, weather, damage, and rule states serialize identically in replay.
2. Track Limits penalties are visible and not based on color alone.
3. Every vehicle part reports class/PI impact before purchase.
4. Split-screen supports two players without cross-camera input or HUD corruption.
5. 2–24-player lobby rejects illegal class/build conditions.
6. Host migration/reconnect preserves race state where supported.
7. Offline systems remain functional if online service is unavailable.
8. Weather/time transitions produce the configured grip/surface state.
9. Drift, drag, time-attack, Tag, Virus, and Pass-the-IT have isolated rule validation.
10. Store/current US availability does not alter local service assumptions.
11. Xbox/PC control and camera profiles are edition-specific.
12. Partial OS/CPU/RAM data is not presented as complete requirements.
13. Missing service or current server status is shown as unknown, not available.

## 14. Phased implementation prompts

### Phase 1 — Platform and content model
“Create a platform-tagged Forza-like original racing data model for fictional vehicles, classes, parts, circuits, events, weather, track limits, tunes, saves, and edition/DLC entitlements. Do not use licensed brands or real-world names. Include evidence fields and unresolved-live-service state.”

### Phase 2 — Driving and handling
“Implement a fixed-step original circuit prototype with tire, brake, differential, aero, suspension, steering, controller presets, and 1–2 local players. Add replay/telemetry, assist profiles, and no assumed Force Feedback implementation.”

### Phase 3 — Event and career framework
“Implement a data-driven race series for sprint/endurance, drift, drag, and time attack with original tracks and vehicles. Add qualifying, pits, penalties, rewards, tuning, garage, and Race Shop-style purchase flows.”

### Phase 4 — Conditions and track catalog
“Add changing weather, rubber, surface, curb, time, track resets, and replay. Build a catalog of fictional destinations and layouts. Never hard-code the 700/30/200 marketing numbers as verified runtime inventory.”

### Phase 5 — Multiplayer
“Implement 2–24-player lobbies, 2-player split screen, meetups, reconnect, class validation, and original Tag/Virus/Pass-the-IT rules. Separate Xbox One, Xbox Series X|S, and Windows behavior; check live-service availability at runtime.”

### Phase 6 — Performance and launch QA
“Create PC/Xbox matrix, graphics, accessibility, input, split-screen, 24-player, force-feedback, replay, save, and live-service test plans. Verify Windows GPU/DX/storage and report benchmarked values only.”
