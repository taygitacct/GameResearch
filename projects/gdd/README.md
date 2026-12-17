# *Apex Compound* — Game Design & Production Index (`gdd/`)

> **Working Title:** *Apex Compound*  
> **Genre Blend:** Racing / Simcade Driving + Garage Base-Building + Vehicle Maintenance & Slotted Tuning MMO  
> **Target Stack:** Godot 4.x (.NET / C#) + Jolt Physics + Nakama Authoritative Server  
> **Research Basis:** Synthesized from `GameResearch` (`forza-horizon-6`, `forza-motorsport-7`, `anarchy-online`, `enshrouded`)

---

## 1. Project Overview

*Apex Compound* is a shared-world street and circuit racing MMO where players build, expand, and customize physical player-owned garages, maintain and tune wear-and-tear mechanical builds using slotted sub-assemblies, and compete in open-world meets, wager runs, and class-bracketed events.

### Core Pillars
1. **Tactile Garage Ownership:** Free-cam grid/prop garage building with zero-penalty layout iteration, proximity-linked **Smart Racks**, 4-car display showcases, and shareable layout codes.
2. **Deep Mechanical Customization:** Six core vehicle sub-assemblies scaled by Quality Level (`QL 1–200`) and socketed with `Shiny (2.0x)`, `Bright (1.5x)`, and `Faded (1.0x)` tuning chips gated by Mechanic skill.
3. **Consequential Maintenance Without Tedium:** Tires, brake pads, oil viscosity, and engine health degrade dynamically with driving abuse and heat, serviced via a 1-click lift action using stocked consumables.
4. **Fair Class-Bracketed Competition:** Open-world social shards (16–32 players) and 8-player races balanced around deterministic **Performance Index (PI)** class ceilings (`D` through `S`).

---

## 2. GDD Document Index

| Document | Scope & Contents |
| :--- | :--- |
| **[01-CORE-LOOP-AND-UX.md](01-CORE-LOOP-AND-UX.md)** | Moment-to-moment driving & workshop verbs, Smart Racks proximity storage, social garage permissions, macro session loop, and genre conflict resolutions. |
| **[02-SYSTEMS-AND-MATH.md](02-SYSTEMS-AND-MATH.md)** | Sub-assembly QL & 3-slot cluster formulas, QL bumping, suspension/alignment/tire pressure baselines, real-time wear decay equations, PI class math, and JSON schemas. |
| **[03-ART-AND-AUDIO-DIRECTION.md](03-ART-AND-AUDIO-DIRECTION.md)** | Garage & coastal industrial visual pillars, unbranded vehicle silhouette archetypes, procedural audio/wear cues, and the mandatory IP exclusion checklist. |
| **[04-TECHNICAL-ARCHITECTURE.md](04-TECHNICAL-ARCHITECTURE.md)** | Godot 4 (.NET/C#) + Jolt Physics folder architecture, Nakama shard/instance topology, server validation rules, and Milestone 1 starter blueprint. |
| **[AGENTS.md](AGENTS.md)** | Operational guide for AI coding agents working in this repository—defining the 4-phase production pipeline, coding guardrails, and IP/data rules. |

---

## 3. Production Roadmap Summary

| Phase | Milestone | Primary Focus | Exit Gate |
| :--- | :--- | :--- | :--- |
| **Phase 1** | **Mechanical Greybox** | 4-wheel raycast suspension, basic wear tick, drive-in lift reset, and live PI calculation on a greybox loop. | Playable 60+ FPS core loop with zero progression/economy bloat. |
| **Phase 2** | **Headless Data & Systems Engine** | External JSON tables (`vehicles`, `assemblies`, `chips`, `garage_props`), QL slotting/bumping, Smart Racks, and NUnit tests. | All formulas pass headless unit tests and match `02-SYSTEMS-AND-MATH.md`. |
| **Phase 3** | **Vertical Slice (1 Complete Loop)** | Snap-grid garage builder, functional HUD/dyno UI, original unbranded vehicle/garage assets, and 1 complete playable district/race loop. | External playtester completes full loop (`Garage -> Cruise -> Race -> Service -> Upgrade`) unassisted. |
| **Phase 4** | **Content Scaling & MMO Polish** | Expand chassis/assembly roster, Nakama shard sync, shareable garage layout codes, balance tuning, and build packaging. | Feature-complete MVP ready for closed playtest or demo release. |
