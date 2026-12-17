# 04-TECHNICAL-ARCHITECTURE.md — *Apex Compound*

> **Engine:** Godot 4.x (.NET / C#) + Jolt Physics
> **Backend:** Nakama (Open-Source Game Server) or Headless C# Authoritative Server

---

## 1. Repository & Project Folder Architecture

```text
ApexCompound/
├── AGENTS.md                   # AI coding assistant rules & architecture constraints
├── project.godot
├── data/                       # External JSON balance tables (hot-reloadable)
│   ├── vehicles/               # Base chassis mass, drag, wheelbase, weight distribution
│   ├── assemblies/             # Sub-assembly definitions (QL scaling, base stats)
│   ├── chips/                  # Tuning chip multipliers & skill requirements
│   └── garage_props/           # Snap dimensions, credit costs, workstation tiers
├── src/
│   ├── Core/                   # Shared deterministic math (PI, QL slotting, wear formulas)
│   │   ├── PICalculator.cs
│   │   ├── AssemblySlotting.cs
│   │   └── WearSimulation.cs
│   ├── Vehicle/                # Raycast suspension, Pacejka-lite tire model, telemetry
│   ├── Garage/                 # Free-cam prop builder, Smart Rack storage, lift UI
│   └── Network/                # Nakama client wrapper, state interpolation, blueprint sync
└── tests/                      # Headless NUnit tests for PI math, QL bumping, and wear
```

---

## 2. Multiplayer & Persistence Topology

1. **Shared Open-World Shards (16–32 Players):**
   * Lightweight state sync (`20 Hz` position, velocity, steering angle, wheel RPM, PI badge) with client-side dead-reckoning interpolation.
   * Server validates race checkpoints and lap times against the vehicle's server-verified `PI_Rating`.
2. **Instanced Player Garages (1–8 Players):**
   * Garage layouts are serialized as compact JSON prop arrays (`prop_id`, `grid_pos`, `rot_y`, `variant`) stored in Nakama Storage Objects.
   * When a player opens their garage to visitors or shares a blueprint code, the server serves the verified JSON layout (`< 15 KB`) for instant client reconstruction.

---

## 3. AI Coding Agent Guardrails (`AGENTS.md` Rules)
1. **Strict Separation of Math & Nodes:** All PI calculations, QL slotting rules, and wear decay math must live in pure C# classes inside `src/Core/` with zero Godot `Node` dependencies so they run identically in headless unit tests and server validation.
2. **Data-Driven Everything:** Never hardcode vehicle mass, tire grip coefficients, or prop costs in C# scripts; load all values from `data/*.json`.
3. **Deterministic Physics Tick:** Run vehicle raycast suspension and tire thermal integration strictly inside `_PhysicsProcess(double delta)` at a fixed `60 Hz` tick rate.
