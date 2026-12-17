# AGENTS.md — AI Agent Development & Production Guide (`Apex Compound`)

> **Purpose:** Operational instructions, architectural guardrails, and the 4-phase execution pipeline for AI coding agents and assistants building *Apex Compound* from the `gdd/` specifications.

---

## 1. Mission & Source of Truth

You are building an original-IP racing and garage-management MMO (*Apex Compound*). Before writing code, creating data tables, or generating assets, consult the design specifications in this `gdd/` directory:
1. `01-CORE-LOOP-AND-UX.md` — Gameplay loops, workshop UX, and genre conflict rules.
2. `02-SYSTEMS-AND-MATH.md` — Exact formulas for PI, QL slotting, suspension/tire tuning, and wear decay.
3. `03-ART-AND-AUDIO-DIRECTION.md` — Visual/audio direction and strict copyright/trademark exclusions.
4. `04-TECHNICAL-ARCHITECTURE.md` — Godot 4 (.NET/C#) + Jolt Physics + Nakama folder layout and boundaries.

---

## 2. The 4-Phase Production Pipeline

Execute development sequentially across four gated phases. **Do not build Phase 3/4 features (multiplayer matchmaking, UI polish, content bloat) before passing earlier phase exit gates.**

### Phase 1: Mechanical Greybox (Core Loop Proof)
* **Goal:** Prove that driving, accumulating mechanical wear, and servicing/swapping parts on a garage lift feel responsive using untextured greybox primitives.
* **Key Tasks:**
  * Implement 4-wheel raycast suspension and Pacejka-lite lateral/longitudinal tire grip in `src/Vehicle/`.
  * Wire real-time wear tracking (`TireIntegrity`, `BrakePadLife`, `OilViscosity`, `EngineHealth`) in `src/Core/VehicleWearState.cs`.
  * Build a primitive test circuit connected to a drive-in garage bay with a functional Hydraulic Lift (`1-click Service` + `Assembly Swap` + live `PI` readout).
* **Exit Gate:** Stable `60 Hz` deterministic physics tick, smooth driving feel, and verified `Drive -> Wear -> Lift Service -> Drive` loop.

### Phase 2: Headless Data & Systems Engine
* **Goal:** Implement all progression, slotting, tuning, and economy math as pure, data-driven C# logic backed by external JSON tables.
* **Key Tasks:**
  * Implement `PICalculator.cs` (`D/C/B/A/S` brackets), `AssemblySlotting.cs` (`QL 1–200`, `Shiny 2.0x / Bright 1.5x / Faded 1.0x`, QL bumping, over-equipping checks), and suspension/alignment math in `src/Core/`.
  * Move all vehicle weights, grip coefficients, chip multipliers, and prop costs into `data/*.json`.
  * Implement proximity-based **Smart Racks** storage logic for garage consumables.
  * Write headless NUnit tests in `tests/` covering edge cases (invalid chip QLs, skill shortages, over-equipping penalties, wear clamping).
* **Exit Gate:** 100% of core formulas covered by passing headless unit tests with zero hardcoded stats in gameplay scripts.

### Phase 3: Vertical Slice (One Complete Playable Loop)
* **Goal:** Assemble one complete, polished end-to-end game loop combining the garage builder, tuning dyno, open-world district, and single/local race event.
* **Key Tasks:**
  * Build the free-cam snap-grid garage prop editor (`100%` credit refund on prop removal, 4 display vehicle pads, JSON layout serialization).
  * Implement functional HUD overlays (tachometer, 4-wheel thermal/wear widget, live PI delta preview, dyno torque curve).
  * Replace greybox meshes with original unbranded placeholder/production models and procedural RPM/wear audio cues per `03-ART-AND-AUDIO-DIRECTION.md`.
* **Exit Gate:** A new playtester can boot the build, customize their garage, tune a car within a PI class cap, complete a race, and service/upgrade their car without developer guidance.

### Phase 4: Content Scaling & MMO Polish
* **Goal:** Scale content using established JSON templates, integrate multiplayer persistence/shards, and prepare release builds.
* **Key Tasks:**
  * Integrate Nakama backend for account persistence, 16–32 player open-world state sync (`20 Hz` with dead-reckoning), 8-player race lobbies, and shareable garage layout codes.
  * Expand starter chassis roster (4 archetypes), sub-assembly catalogs, and chip tiers using existing schemas.
  * Run server-side anti-cheat validation (verifying `PI_Rating` class eligibility and `ReqSkill` thresholds before race start).
* **Exit Gate:** Feature-complete MVP ready for closed multiplayer playtest or public demo release.

---

## 3. Mandatory Coding & Architecture Guardrails

1. **Zero Godot Dependencies in `src/Core/`:** Never import `Godot.*` namespaces inside `src/Core/`. All math (`PICalculator`, `AssemblySlotting`, `WearSimulation`) must remain pure C# so it executes identically in Godot, NUnit tests, and the headless authoritative server.
2. **Externalize All Balance Data:** Never hardcode horsepower, tire grip, wear decay rates, or prop costs in C# classes. Load all parameters from `data/*.json`.
3. **Fixed Physics Timestep:** Run vehicle raycast suspension, tire thermal updates, and wear accumulation strictly inside `_PhysicsProcess(double delta)` at a fixed `60 Hz` tick rate.
4. **Compact Network Serialization:** Serialize player garage layouts as lightweight JSON prop arrays (`prop_id`, `grid_pos`, `rot_y`, `variant`) under `15 KB` per garage.
5. **Provenance & Confidence Separation:** When referencing mechanics from `02-SYSTEMS-AND-MATH.md`, preserve the distinction between `[Ref: FM7/AO]` baselines and `[Original Tuning]` parameters so balance adjustments remain traceable.

---

## 4. Strict IP & Copyright Rules

* **Zero Real-World Trademarks:** Never use real-world car manufacturers, model names, tire brands, oil brands, or aftermarket part trademarks. All in-game brands must be 100% original fiction.
* **No Replicated Protected Expression:** Never copy exact vehicle silhouettes, UI icons, logos, named characters, or screenshot compositions from reference games (*Forza*, *Anarchy Online*, *Enshrouded*, *GTA*).
* **Asset Tracking:** Record every external CC0/MIT shader, texture, font, or audio file in `assets/manifest.json` with source URL and license type.

---

## 5. Agent Workflow Checklist (Before Every Commit / Task)

- [ ] Does this task belong to the **current active Phase** (no premature Phase 4 bloat during Phase 1/2)?
- [ ] Are all new stats/formulas placed in `src/Core/` and loaded from `data/*.json`?
- [ ] Did all NUnit tests in `tests/` pass after modifying math or schemas?
- [ ] Are all new names, assets, and prompts free of third-party trademarks and copyrighted references?
