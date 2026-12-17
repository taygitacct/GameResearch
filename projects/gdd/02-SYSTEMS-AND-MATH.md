# 02-SYSTEMS-AND-MATH.md — *Apex Compound*

> **Evidence Separation:** Formulas marked **[Ref: FM7]** or **[Ref: AO]** are adapted from verified reference mechanics; values marked **[Original Tuning]** are balanced for *Apex Compound*.

---

## 1. Modular Sub-Assembly & Slotting Math **[Ref: AO]**

Inspired by *Anarchy Online*'s Implant + 3-Cluster architecture, every vehicle equips **6 Core Sub-Assemblies** (*Engine Block, Forced Induction/Intake, ECU, Transmission/Diff, Suspension, Brake System*).

### 1.1 Quality Level (QL) & Slot Multipliers
Each Sub-Assembly has a **Quality Level (`QL 1` to `QL 200`)** and **3 Tuning Chip Slots**:
* **Primary Slot (`Shiny` Equivalent):** `2.0x` Mechanic Skill multiplier | Contributes `50%` of assembly stat weight.
* **Secondary Slot (`Bright` Equivalent):** `1.5x` Mechanic Skill multiplier | Contributes `30%` of assembly stat weight.
* **Tertiary Slot (`Faded` Equivalent):** `1.0x` Mechanic Skill multiplier | Contributes `20%` of assembly stat weight.

### 1.2 Assembly & Installation Formulas **[Ref: AO + Original Tuning]**
* **Minimum Chip QL Rule:** To slot a chip into an assembly of `Base_QL`, the chip must be at least:
  $$	ext{Min\_Chip\_QL} = \lfloor 	ext{Base\_QL} 	imes 0.85 floor$$
* **Required Mechanic Skill to Assemble:**
  $$	ext{Req\_Skill} = \lfloor 	ext{Base\_QL} 	imes 	ext{Chip\_Base\_Multiplier} 	imes 	ext{Slot\_Multiplier} floor$$
  *(Where `Slot_Multiplier` = `2.0` Primary, `1.5` Secondary, `1.0` Tertiary).*
* **QL Bumping (Over-Tuning):** If a player's Mechanic Skill exceeds `Req_Skill` by `+150` per bump step (for `QL >= 50`), assembling the chip elevates the final Sub-Assembly by `+1` to `+3 QL`, increasing output stats without changing its base chassis compatibility.
* **Install & Over-Equipping Check:** Installing a completed assembly onto a chassis requires `Driver_Engineering >= (Final_QL * 2.0) + 4`. If a player removes temporary garage buffs and drops below `80%` of the required skill, the assembly suffers a `25%` efficiency penalty until re-tuned.

---

## 2. Vehicle Physics & Tuning Parameters **[Ref: FM7 + Original Tuning]**

### 2.1 Telemetry & Alignment Baselines
* **Tire Pressure (`PSI`):** Cold baseline `28.0–29.5 PSI`; optimal hot operating window `30.5–32.0 PSI` (`80–105°C`). Grip multiplier peaks at `1.00` inside the thermal window and drops off symmetrically outside it.
* **Suspension Baseline Formula (Imperial/Metric Equivalent):**
  $$	ext{Spring\_Rate}_{	ext{axle}} = 	ext{Total\_Weight} 	imes 0.50 	imes 	ext{Axle\_Weight\_Pct} 	imes 0.95$$
  $$	ext{Bump\_Damping}_{	ext{axle}} = 13.0 	imes 	ext{Axle\_Weight\_Pct} 	imes 0.65, \quad 	ext{Rebound\_Damping}_{	ext{axle}} = 	ext{Bump\_Damping}_{	ext{axle}} 	imes 1.60$$
* **Alignment & Differential:**
  * Camber: `-0.5°` to `-2.5°` (increases lateral cornering grip at the cost of straight-line braking contact patch).
  * Caster: `5.0°` to `7.0°` (adds dynamic negative camber under steering lock).
  * Differential: `60–65%` Acceleration lock / `20–30%` Deceleration lock baseline.

### 2.2 Performance Index (PI) Calculator
$$	ext{PI} = 	ext{Clamp}\Big(100, 999, \lfloor w_1 \cdot 	ext{PowerToWeight} + w_2 \cdot 	ext{LateralG} + w_3 \cdot 	ext{BrakingG} + w_4 \cdot 	ext{AeroIndex} floor\Big)$$
* **Class Brackets:** `D (100–400)`, `C (401–500)`, `B (501–600)`, `A (601–700)`, `S (701–800)`.

---

## 3. Wear & Maintenance Economy **[Original Tuning]**

$$\Delta 	ext{Wear} = 	ext{Distance\_km} 	imes 	ext{Base\_Decay\_Rate} 	imes 	ext{Thermal\_Stress\_Mult} 	imes 	ext{Surface\_Mult}$$

* **Consumables Required for 1-Click Service (Pulled from Smart Racks):**
  * *Synthetic Oil Jug* (restores `oil_viscosity` to `1.00`)
  * *Composite Brake Pads* (restores `brake_pad_life` to `1.00`)
  * *Tire Compound Set* (restores `tire_integrity` to `1.00`)
  * *Alloy Repair Scrap* (restores `engine_health` / chassis integrity)
