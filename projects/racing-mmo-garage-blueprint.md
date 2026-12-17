# Concept Blueprint & Production Plan: *Apex Compound* (Working Title)

> **User Request:** *"racing mmo with building and maintaining your garage and cars"*
> **Framework Version:** `game-research-to-production-framework-v3.md`

---

## Step 1: Agent Concept & Scope Proposal (`CONCEPT_BRIEF.md`)

### 1. Refined Game Pitch
* **1-Sentence Hook:** A shared-world street and circuit racing MMO where players build, expand, and customize physical player-owned garages, maintain and tune wear-and-tear mechanical builds using slotted component upgrades, and compete in open-world meets, pink-slip/wager runs, and sanctioned events.
* **Camera & Core Loop:** 3rd-person / hood-cam driving in a seamless open-world map combined with a free-cam / 1st-person interactive garage workshop.
  * **Core Loop:** *Race / Cruise / Deliver* $ightarrow$ *Earn Credits & Salvage Parts* $ightarrow$ *Maintain Wear & Tune/Upgrade Cars in Custom Garage* $ightarrow$ *Host Garage Meets & Enter Higher-Tier Races*.

### 2. Genre Blending (Across `GameResearch` Categories)
This concept synthesizes **4 of the 7 categories** in your `Games-Research.txt` catalog [cite: 3]:
1. **Driving (Primary):** Simcade physics, telemetry tuning, and social open-world meets.
2. **MMORPG (Social & Progression Backbone):** Persistent shared hubs, player-driven parts/blueprint economy, crew/club territories, and deep slotted character/vehicle build math.
3. **RPG/Survival (Base & Maintenance Layer):** Physical garage expansion, workstation/lift tiers, and mechanical wear/maintenance (tires, oil, brake pads, engine thermal wear) that gives racing stakes without lethal survival punishment.
4. **Open World (World Structure):** Seamless highway/touge/circuit districts with dynamic weather, traffic, and seamless drive-in transitions to player garages.

### 3. Recommended Reference Games (From Your 32-Folder Catalog)
Pull directly from these **4 reference folders** in `games/`:

| Reference Folder (`games/<slug>/`) | Catalog Category | Specific Systems & Dossiers to Extract |
| :--- | :--- | :--- |
| **`forza-horizon-6`** | Driving [cite: 3] | **Social Garage & Open-World Loop:** Extract the customizable garage prop-stamping/layout sharing system, seamless drive-in garage transitions, visitor permissions, and open-world Horizon-style meet/event pacing [cite: 1.2.2, 1.2.7]. |
| **`forza-motorsport-7`** | Driving [cite: 3] | **Tuning & Simulation Math:** Extract tire pressure/temperature curves, camber/toe alignment, spring/damping/ARB suspension geometry, gearing ratios, and Performance Index (PI) class brackets [cite: 1.3.1, 1.3.5, 1.3.7]. |
| **`anarchy-online`** | MMORPG [cite: 3] | **Deep Build & Slot Math (`prompts.md`):** Adapt the **Implant + 3-Cluster (Shiny/Bright/Faded) & Quality Level (QL)** architecture into modular car sub-assemblies (e.g., *Engine Block, ECU, Suspension Assembly* slotted with *Shiny/Bright/Faded* tuning chips/components) and mechanic trade-skill requirements [cite: 1.4.2, 1.4.5]. |
| **`enshrouded`** | RPG/Survival [cite: 3] | **Workshop & Base Progression:** Adapt the workstation-tier progression (basic jack/workbench $ightarrow$ hydraulic lift, dyno, paint booth, CNC fabricator) and "Magic Chest" proximity inventory so garage tools pull parts automatically from garage storage racks [cite: 1.5.1, 1.5.2]. |

*(Optional Secondary Reference)*: **`gta-5` / `gta-6`** (Open World) for multi-car garage storage UX, street-race wagering, and crew/club social structure.

### 4. Recommended Engine & Tech Stack
* **Primary Recommendation: Godot 4 (C# or GDScript + Jolt Physics)**
  * **Why it fits:** Open-source (zero licensing fees), lightweight for AI-assisted coding workflows, strong community vehicle physics (`VehicleBody3D` or custom raycast suspension with Jolt Physics), and native C# support for sharing deterministic stat/tuning math between client and authoritative server.
  * **Networking Stack:** Nakama (open-source game server) or a lightweight C#/.NET headless authoritative server for lobby sync, player garage layout persistence, and asynchronous/live race matchmaking.
* **Alternative (If targeting Browser/WebGL first):** **Three.js / Rapier3D (TypeScript)** — lower visual fidelity, but instant zero-install multiplayer testing in a browser.

### 5. Realistic Scope & MVP Guardrails (Solo + AI-Assisted)
* **MVP Scope (8–12 Weeks):**
  * **Map:** 1 compact open-world district (1 highway loop + 1 mountain pass/touge + 1 industrial dockyard meet zone) with instanced drive-in garages.
  * **Vehicles:** 4 distinct base chassis archetypes (FWD Hatch, RWD Coupe, AWD Rally/Street, RWD Muscle) with modular part swaps (no licensed real-world car brands—100% original IP).
  * **Garage Building:** Grid/snap prop placement (lifts, toolboxes, tire racks, lighting, display pads) with functional tiers (Tier 1 Jack $ightarrow$ Tier 2 Two-Post Lift $ightarrow$ Tier 3 Dyno).
  * **Multiplayer:** Shared open-world roaming (up to 16–32 players per shard), 8-player point-to-point/circuit races, and invite-only garage visits.
* **Post-MVP Deferrals (Cut from V1):** Complex soft-body crash deformation, player-driven auction houses (start with NPC/blueprint vendors + direct trade), and massive multi-region maps.

---

## Step 2: Goal-Focused Live Research & Gap Refresh Notes

Targeted web research was executed to verify current mechanics for the 4 anchor games so your repository profiles (`games/<slug>/`) stay accurate and goal-focused:

1. **`forza-horizon-6` (2026 Release Mechanics Verified):**
   * Confirmed via official Forza sandbox notes and 2026 gameplay coverage that FH6 expands Player Houses into **Customizable Garages** supporting prop placement/stamping, full credit refunds on prop removal, multi-car display locators (up to 4 cars), character pose placement, drone/free-cam inspection, visitor permissions, and downloadable community garage layouts [cite: 1.2.2, 1.2.4, 1.2.6].
   * *Action for Repo:* Update `games/forza-horizon-6/gameplay-and-systems.md` and `sources.md` with these 2026 garage customization specifics.
2. **`forza-motorsport-7` (Tuning & PI Reference Verified):**
   * Confirmed deterministic tuning parameters: tire pressure sweet spots (~28–34 PSI / 80–105°C compound peaks), camber (-1° to -2°), caster (5°–7°), ARB stiffness, spring/damping rebound ratios, brake bias (48–55%), and differential accel/decel locks [cite: 1.3.4, 1.3.5].
   * *Action for Repo:* Map these formulas directly into `02-SYSTEMS-AND-MATH.md` as our simcade physics baseline.
3. **`anarchy-online` (Implant/Cluster Math Verified):**
   * Confirmed QL-scaled socket rules: each assembly holds 3 slots—**Shiny (2.0x multiplier)**, **Bright (1.5x multiplier)**, and **Faded (1.0x multiplier)**—where total bonus scales off the base assembly's Quality Level (QL) and requires a trade-skill threshold (`QL * Cluster Multiplier`) to assemble [cite: 1.4.2, 1.4.4].
   * *Action for Repo:* Reuse `games/anarchy-online/prompts.md` IP/implant engine to power vehicle sub-assembly crafting and mechanic skill progression.
4. **`enshrouded` (1.0 Workshop & Storage Progression Verified):**
   * Confirmed tier-gated workstation unlocks and proximity storage ("Magic Chests" feeding nearby crafting stations directly) [cite: 1.5.1, 1.5.2].
   * *Action for Repo:* Apply proximity storage to garage toolboxes/racks so players never manually drag bolts/oil from chests while wrenching on a lift.

---

## Step 3: Core Production Architecture & Milestone 1 Action Plan

### A. Genre Conflict Resolutions (`01-CORE-LOOP-AND-UX.md`)
* **Maintenance vs. Tedium:** Part wear (tires, brake pads, oil viscosity, engine heat stress) degrades gradually over miles driven and spikes during redline/crash events. Routine maintenance is a 1-click "Service All" on a garage lift using stocked consumables, while deep part swaps/tuning happen when upgrading.
* **MMO Economy vs. Pay-to-Win:** Car performance is capped by **Performance Index (PI) Class Brackets (D, C, B, A, S)** [cite: 1.3.7]. High-tier garage workstations unlock *crafting efficiency, custom tuning presets, and cosmetic/blueprint fabrication*, rather than uncapped stat inflation.

### B. Data Schema Preview (`02-SYSTEMS-AND-MATH.md`)
```json
{
  "vehicle_id": "chassis_rwd_coupe_01",
  "pi_rating": 598,
  "pi_class": "B",
  "wear_state": {
    "tire_integrity": 0.84,
    "oil_viscosity": 0.91,
    "brake_pad_life": 0.78,
    "engine_health": 0.96
  },
  "assemblies": {
    "engine_block": {
      "ql": 60,
      "slots": {
        "shiny": "chip_turbo_spool_ql60",
        "bright": "cam_high_lift_ql60",
        "faded": "injector_flow_ql60"
      }
    }
  }
}
```

### C. Milestone 1: Mechanical Greybox Action Plan (Week 1–2)
1. **Project Setup (`Godot 4 + Jolt`):** Create repo structure (`src/physics/`, `src/garage/`, `src/systems/`, `data/parts/`, `data/vehicles/`).
2. **Raycast Vehicle Controller:** Implement 4-wheel raycast suspension with configurable spring stiffness, damping, tire grip curve, and gear ratios (`data/vehicles/base_rwd.json`).
3. **Greybox Test Track & Drive-In Trigger:** Build a primitive loop with a speed trap, drift corner, and a drive-in garage trigger zone.
4. **Headless Wear & Maintenance Loop:** Track distance driven and RPM redline time to decrement `tire_integrity` and `oil_viscosity`, then restore them when parked on a greybox lift pad.
