# Anarchy Online — Original Implementation Prompt Dossier

## Purpose

Create an original sci-fi MMO from broad mechanics and evidence: 14 roles, 4 body archetypes, 3 factions, skill/IP ladders, implants, nanos, perks, Research, tower conflict, alien raids, Battlestations, and dynamic missions.

This dossier must not copy Funcom names, Rubi-Ka, canonical characters, exact classes, brands, logos, faction symbols, costume silhouettes, UI, locations, or screenshot composition. Invent all named content.

## 1. Global guardrails

- Every content item uses stable IDs and build-tagged balance tables.
- Confirmed Funcom facts are product identity and broad features only; not a fixed modern economy.
- Free/member and expansion entitlements are separate account feature flags, never implied by lore.
- IP, costs, breed caps, NCU, implants, perks, nanos, Research, Shadowlevel-like progression, Alien Levels, tower values, and Battlestations must be data-driven.
- Community-derived values require `source`, `sourceVersion`, `reviewDate`, and `confidence`.
- No protected-expression assets, proprietary binaries, database dumps, or extracted meshes/textures/sounds.

## 2. Product definition prompt

“Build an original persistent-world sci-fi MMO in a rich, dangerous frontier where a corporation, rebel network, and independent coalition compete for notum-like technology. The player plans a role from body type, class, attributes, skills, nanos, implants, perks, research, gear, faction reputation, and organization. The best implementation makes constrained choices and trade-offs legible; it does not turn every stat into an arbitrary level bonus.”

## 3. Data architecture prompt

Create normalized schemas for:

- account, character, organization, faction, reputation, title, build
- breed, role/profession, ability, skill, skill cost curve, cap and modifier
- nano line, nano effect, cast/recharge, NCU, requirements
- implant slot, cluster grade, implant QL, tradeskill recipe
- weapon, armor, ammunition, weapon skill, armor class, requirements
- perk, perk rank, action, cooldown, prereq, effect
- research line, research action/proc, XP/SK allocation
- alien level, shadow-level-like tier, research tier
- title level, title rank, IP grants
- tower, field, generator, defense, battle state
- Battlestation, match, objective, reward, schedule
- mission template, instance, objective, mob budget, reward table
- entitlements and feature flags

Store values as effective integer/decimal values, formula references, constraints, and content source.

## 4. Breed/class prompt

Implement:

- four invented body archetypes: physical, nano, agility, and balanced
- 14 distinct role classes
- 56 allowable breed/role combinations only if balance tables permit
- ability caps, natural pools, health/nano conversion, tick, movement, evasion, or other archetype modifiers
- unique class stat budgets and no “free respec every level” default

Generate a breed-class matrix from data and show:

- clean abilities
- buffed abilities
- skill caps
- health/nano
- likely role
- trade-offs
- missing data or unknowns

QA: Atrox-like physical vs Nanomage-like nano extremes must not be zero-sum from a missing table.

## 5. Dedicated IP/skill allocation engine prompt

Implement the central IP engine exactly as a deterministic, auditable service.

Inputs:

```text
breedId
roleId
accountLevel
titleLevel
currentAbilityValues
currentSkillValues
skillTargets
buffedTemporaryModifiers
permanentPermanentModifiers
costTableId
entitlementVersion
ipResetRules
item/implant snapshots
```

Outputs:

```text
ipAvailable
ipRequired
rankSteps
costPerStep
cumulativeCost
cleanValue
effectiveValue
capValue
blockedPrerequisites
warnings
explanation
```

Engine requirements:

- split ability, skill, action, and reset cost calculations.
- support cost classes such as 1:1, 2:1, 3:1 or formulas from the active table.
- do not approximate skill cost by level alone.
- include base cost, breed modifier, role modifier, class/profession modifier, trimmer/implant contributions, temporary buff interactions, and title IP grants.
- calculate raising and lowering individually.
- support atomic rollback of allocation transactions.
- cache only immutable snapshots; invalidate on patch/build change.
- show alternate plans: cheapest, highest combat value, highest utility, balanced, and user-constrained.
- prohibit negative or non-integer IP unless the source explicitly defines a mechanic.

Test cases:

1. Zero to target skill with a known table.
2. 1:1, 2:1, 4:1, and formula-based cost classes.
3. Raising more than one skill with shared ability dependencies.
4. Buffed value above cap and clean value below cap.
5. Trimmer/implant removal after allocation.
6. Refund/reset under member/free entitlement.
7. Title-level transition, including level 15, 50, 100, 150, 190, and 205 bands if used.
8. Patch-table migration: old build versus new build.
9. Concurrent allocations on two clients.
10. Integer overflow and 220-level maxima.

Acceptance: a cost change is reproducible with a data export and written formula; no UI or hardcoded patch values disagree.

## 6. Attribute/skill prompt

Six base abilities feed:

- health
- nano pool
- attack
- defense
- armor
- tradeskill
- initiative
- movement and evade
- nano and perception

Model:

- ability
- clean value
- temporary buff
- permanent buff
- breed cap
- role cap
- equipment/implant cap
- final effective value

Explain each result in the build panel.

## 7. Implant prompt

Build 13 slot bodies and cluster grade:

- 3 cluster grades
- implant quality
- cluster quality/compatibility
- Shiny/Bright/Faded bonus ratios
- Nanoprogramming/treatment requirements
- surgery/add/remove flow
- rescan after each change
- no three clusters from the same category in one implant

Provide install preview, QL mismatch, skill requirement, treatment result, and undo/rollback.

QA: Cluster grade must affect the selected implant, not the implant's QL bonus; implant QL must control the resulting bonus. Verify all 13 slot mappings against source data.

## 8. Nano prompt

Implement nanos as dataclass records:

- id
- nanoline
- school
- target
- nano cost
- NCU cost
- cast
- recharge
- skill requirements
- duration
- stacking/conflict
- buff/debuff action
- faction/level/AI/entitlement gates

Use server-authoritative line conflicts and active-NCU capacity. Add preview for overlap, replacement, cap, tick, duration, resist, and purge.

## 9. Perk and Research prompt

Perks:

- rank progression
- passive and active categories
- cooldown
- prerequisites
- counter/defense/offense categories
- reset rules
- action-bar placement

Research:

- profession-specific personal lines
- general/research line
- XP/SK allocation percentages
- progress caps
- 12-hour or configured update tick
- faction/global lines
- side-exclusive or cooperative progress
- action procs that trigger in 5%-like or configured chance bands

Keep classic research, Apotheosis, and Shadowlevels separate in progression state.

## 10. Mission prompt

Create a terminal-driven mission generator:

1. select target level/role ratio
2. choose objective
3. select zone instance
4. generate encounters
5. validate boss/key/exit
6. generate reward tokens and loot table
7. persist mission seed
8. cleanly leave/reenter

Objectives include fetch, rescue, terminal, escort, boss, infiltration, defense, and alien/dynamic objectives. Never generate impossible maps or rewards below token cost.

## 11. Weapon/armor prompt

Create content schemas for:

- melee, ranged, projectile, energy, explosive, exotic
- handedness, speed, attack skill, damage, range, ammo
- armor slot, armor type, AC categories, shield/energy/physical resist
- profession/breed/level/skill/side requirements
- tradeskill and upgrade recipes
- set or nano compatibility

Item effectiveness must derive from the same stat engine used for character planning.

## 12. Tower battle prompt

“Build organization-controlled tower fields in an original hub world.”

Implement:

- field state
- organization ownership
- generator/tower defense
- shield/overload
- attack/capture/destruction
- out-of-range and disconnected players
- cooldown
- map pings
- reward/credit
- global/faction event log

Tower values are versioned and show source/build. Add anti-duplicate capture and server-authoritative ownership.

## 13. Battlestation/schedule prompt

Implement schedule-driven team battles with:

- launch windows
- time zones
- registration
- bracket or queue
- team composition
- side/faction eligibility
- objectives
- disconnect/reconnect
- reward tokens
- spectator/replay if original
- server leaderboards
- maintenance cancellation

The schedule engine must use UTC source, local display, holiday/rotation overrides, and expiry rules. Never hide an event's edition/entitlement requirement.

## 14. Alien/encounter prompt

Build alien/mothership encounters with:

- alien level/encounter tier
- squad scaling
- raid objective
- city or sector defense
- hierarchy/leader phases
- loot and alien technology
- player-city defenses
- reward transaction
- recovery and revive

Alien Level is a separate progression track, not a fake base level.

## 15. Title, level, Shadowlevel, and Research prompt

Use separate progression tracks:

- base level 1–220 (with free/member max as entitlement)
- title level/rank
- title IP grant
- Alien Level 1–30
- Shadowlevel 1–20
- Lost Eden Research 1–10
- Apotheosis 1–10
- named original future tracks

Do not display 220/base or 30/20/10 tracks as continuous experience; each needs source and thresholds.

## 16. Free/member/expansion prompt

Implement account entitlements:

- free versus member
- 12 versus 14 role availability
- 200 versus 220 level
- zone/gear/mothership/vehicle access
- alien/shadow/research access
- mail and market
- cosmetics and reward claims
- DLC/bundle entitlements

Apply entitlements server-side and in UI previews. Steam/console/store packages must not unlock server systems client-side.

## 17. Original art/UI prompt

Create a readable sci-fi character, inventory and mission HUD:

- clear faction, objective, health/nano, threat, NCU, organization, and title
- dense stat panel collapses to mobile/console
- implants laid over an invented body silhouette
- nano NCU queue
- cost engine plan with effective and clean values
- tower map and Battlestation schedule
- no direct AO brand or exact UI copy

## 18. QA acceptance tests

1. Character creation produces exactly one breed/role entitlement-valid record.
2. Four breeds produce the same 4/attribute engine but breed-specific caps.
3. All 14 roles have a role profile and at least one distinctive combat system.
4. Omni/Clan/Neutral-style factions have side entitlements and no shared-account exploit.
5. IP plans are deterministic across reset and relog.
6. Cost formulas match the exported table to the final rank.
7. 13 implant slots, cluster grades, and QLs validate.
8. NCU cannot exceed capacity through line stacking or reconnect.
9. Nano cast, recharge, expiry, resist and removal are server-authoritative.
10. Perk and Research progress never duplicates or charges twice.
11. Mission seeds generate valid exits, objectives, and rewards.
12. Tower ownership has no duplicate state on disconnect.
13. Battlestation schedules resolve in UTC and local time.
14. Alien and Shadow progression remain separate.
15. Free/member boundaries reject locked content server-side.
16. Patch migration changes no item/skill silently.
17. No proprietary asset/name appears in exported data or logs.
18. Keyboard-only and low-vision flows pass for complex panels.

## 19. Staged implementation plan

- **Phase 0:** normalized content schema, patch IDs, entitlement flags, original fiction and visual language.
- **Phase 1:** four breed archetypes, six abilities, 14 role budgets, and deterministic IP engine.
- **Phase 2:** nanos, NCU, perks, 13-slot implants, clusters and surgery.
- **Phase 3:** missions, terminal generation, gear, armor, weapons and dynamic encounters.
- **Phase 4:** title/IP progression, research, alien/shadow tiers, reward and reset systems.
- **Phase 5:** factions, organizations, tower fields and world conflict.
- **Phase 6:** Battlestations, schedules, alien raids, player cities and mechanisms.
- **Phase 7:** free/member server entitlements, DLC packaging and account migrations.
- **Phase 8:** accessibility, balancing, performance, rollback, and QA.

## 20. Source snapshot

Baseline files: README and all six core/profile pages plus this dossier.

This prompt set intentionally leaves live numeric tables, full profession perks/nanos, exact IP formulas, patch status and hardware requirements as input data. Implementers must supply a dated balance export and block or label every unknown.
