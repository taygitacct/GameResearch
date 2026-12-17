# 01-CORE-LOOP-AND-UX.md — *Apex Compound* (Working Title)

> **Project:** Racing MMO with Garage Building & Car Maintenance
> **Engine Target:** Godot 4.x (C# + Jolt Physics) + Nakama Backend
> **Reference Anchors:** `forza-horizon-6`, `forza-motorsport-7`, `anarchy-online`, `enshrouded`

---

## 1. Moment-to-Moment Driving & Workshop Verbs

### 1.1 Driving Mode (3rd-Person / Hood / Telemetry Overlay)
* **Core Verbs:** Accelerate, Brake/Trail-Brake, Steer, Shift (Manual/Auto/Clutch), Handbrake/Drift Initiate, Nitrous/Boost Purge (if equipped), Headlight Flash (challenge trigger).
* **Real-Time Wear & Thermal Feedback:**
  * Tire surface/core temperature (target sweet spot: 80–105°C) dynamically alters lateral grip.
  * Continuous redline operation and hard braking decrement `tire_integrity`, `brake_pad_life`, and `oil_viscosity`.
  * Reaching `< 25%` component integrity triggers progressive tactile cues (brake fade, understeer push, slight power loss) rather than sudden instant vehicle death.

### 1.2 Garage Workshop Mode (Free-Cam Build + Walk/Inspect)
* **Build Mode (Adapted from `forza-horizon-6`):**
  * Enter free-camera layout editor inside the player's instanced garage space.
  * Snap-to-grid or free-place props (lifts, tool chests, tire racks, lighting rigs, display pads) up to the garage's **Prop Budget** and **Display Car Limit (4 active display bays)**.
  * Removing or swapping layouts refunds 100% of prop credit value so players can redesign freely without punishment.
  * Toggle **Visitor Permissions** (`Closed`, `Crew/Friends Only`, `Public Open House`) and publish shareable **Garage Layout Blueprints** for credit royalties when downloaded.
* **Maintenance & Assembly Mode (Adapted from `enshrouded` + `anarchy-online`):**
  * **Proximity Storage ("Smart Racks"):** Any consumables (oil jugs, brake pads, tire sets, bolts) or tuning chips stored in placed garage toolboxes/racks automatically feed nearby lifts and workbenches within the garage bounds—zero manual inventory shuffling.
  * **One-Click Routine Service:** Parking on a Hydraulic Lift offers a single *"Service Wear & Fluids"* action (consuming stocked consumables + small credit fee) to restore 100% integrity, alongside deep *"Sub-Assembly & Tuning"* menus.

---

## 2. Macro Session Loop & Progression Flow

```text
[1. GARAGE PREP & BUILD]
   ├── Routine Maintenance (Service wear/fluids via Smart Racks)
   ├── Assembly Slotting (Slot Shiny/Bright/Faded tuning chips by Mechanic Skill)
   └── Dyno & Geometry Tuning (Set PSI, camber, springs, gearing within PI Class Cap)
           │
           ▼
[2. SHARED OPEN-WORLD & SOCIAL MEET]
   ├── Cruise seamless district (Highway Loop, Touge Pass, Dockyard Meet Hub)
   ├── Visit open player garages (inspect builds, download layouts, trade parts)
   └── Headlight-flash impromptu sprints or queue for 8-player Sanctioned Events
           │
           ▼
[3. REWARDS & SALVAGE LOOP]
   ├── Earn Credits, Reputation, and Mechanic Skill XP
   ├── Collect salvage crates / blueprint fragments / QL-tiered tuning chips
   └── Return to Garage -> Expand Lift Tiers & Build Next Class Car
```

---

## 3. Genre Conflict Resolutions

| Genre Conflict | Design Resolution |
| :--- | :--- |
| **Maintenance Realism vs. Tedium** | Gradual wear per km driven; routine fluid/pad/tire service is 1-click on a lift using Smart Rack supplies. Deep wrenching is reserved for upgrading or tuning builds. |
| **MMO Progression vs. Fair Racing** | Races are locked to **Performance Index (PI) Brackets** (`D-400`, `C-500`, `B-600`, `A-700`, `S-800`). Higher Mechanic Skill and Tier-3 workstations unlock *build efficiency, tighter tuning tolerances, and blueprint crafting*, not uncapped power in lower classes. |
| **Seamless MMO vs. Personal Garage** | Open world runs in 16–32 player shards; driving into any garage bay transitions seamlessly into an instanced personal/party workshop server so prop building never lags the open world. |
