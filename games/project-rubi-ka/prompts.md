# Project Rubi-Ka — Implementation Dossier

## Purpose and evidence boundary

This dossier describes a hypothetical original MMO/emulator implementation using confirmed public compatibility, protocol-model, QoL, and operational patterns from Project Rubi-Ka. It does **not** copy Anarchy Online source code, assets, protected names, exact lore, exact maps, or a Funcom server implementation. It avoids pretending that public PRK pages expose proprietary protocol or server internals.

Use the PRK claims only as boundaries:

- target compatibility is based on a versioned 18.4-like client/data baseline plus explicit modifications
- original and modern clients may coexist
- server state is authoritative
- no public emulator host or source is available
- reset/stability constraints are real operations constraints
- no cash shop/donation baseline
- third-party gameplay automation is prohibited
- original-client DLL tooling is incompatible or unsupported in Spiritech

## 1. Emulator compatibility boundaries

Create a version manifest containing:

- client/build ID
- RDB/item/nano/build ID
- protocol revision
- supported zone/transport/mission feature set
- server rules revision
- database schema revision
- original/modern-client capability flags

Rules:

- 18.4-like baseline values must be data-driven, never silently replaced.
- Every project-specific modification must have a flag and regression test.
- Live/18.4 conflict, missing item, or unknown nano must produce explicit unknown/error states.
- The server must fail closed for ambiguous exploit-prone transactions.
- Legacy original-client protocol and fresh Spiritech protocol should share semantic entities but allow separate transport/adapters.
- Never implement or distribute DRM bypasses or proprietary binaries.

## 2. Server protocol model

Use a versioned transport with typed messages:

- `SessionHello`, `Authenticate`, `SessionEstablished`
- `EnterZone`, `ZoneSnapshot`, `EntitySpawn`, `EntityDespawn`
- `MoveRequest`, `MoveAccepted`, `MoveRejected`
- `AttackRequest`, `CastNano`, `SpecialAttack`, `CombatResult`
- `InventorySnapshot`, `Equip`, `Unequip`, `ContainerMove`
- `TradeOpen`, `TradeUpdate`, `TradeConfirm`, `TradeCommit`
- `MissionRequest`, `MissionSeed`, `MissionState`, `MissionReward`
- `MarketOfferCreate`, `MarketOfferUpdate`, `MarketBuy`, `MarketHistory`
- `IgnoreRequest`, `IgnoreList`, `IgnoreUpdate`
- `AdminEvent`, `RestartWarning`, `ResetNotice`

Every mutation should use a monotonic server sequence, idempotency key, actor ID, zone/instance ID, and snapshot ID. The transport adapter must preserve client compatibility but never let a client set inventory, credits, XP, combat damage, or rank directly.

## 3. Play-engine model

Run multiple play-engine processes against shared replicated state.

- session gateway for authentication/routing
- zone engine for NPC, movement, aggro, combat, missions
- world state service for persistence and idempotent transactions
- market service for escrow and order book
- chat service for channels and account-wide ignore
- mission service for seeded generation
- event ledger for recovery/restarts
- observability, replay, and bug-report tooling

No play engine may own authority over shared market, escrow, XP, inventory, or reset state.

## 4. Character and class/IP system

Create fictional professions or parameterized classes using a generic build model:

- base attributes and title level
- skill and attribute maps
- improvement-point budget
- perk points and perk dependencies
- nano or ability programs
- implants and implant-clinic restrictions
- profession-specific pet, morph, and summoned-enemy policies
- shadowlevel XP and shadowlevel IP, e.g. 600k per level from level 205 in a project snapshot

Do not assume exact 18.4 numeric values. Store balance tables by compatibility revision and mark unknown values.

Implant rule:

- changing implants requires authorized clinic access
- no overlapping swaps
- undo/rollback must preserve no-duplication invariants
- profession-specific exceptions must be explicit data records

## 5. Combat and nano prompt

“Implement a server-authoritative sci-fi MMO combat engine with range, line of sight, facing when required, auto attack, special attacks, recharge, nano cooldown, status stacking, damage shields, healing, pets, and zone/leash behavior. Use deterministic tick phases and content data. Add tests for zone crossing, pet ownership, friendly nanos, immunity/countered/resisted states, shadows, concealment, and 18.4-baseline modifications. Never infer exact live values; require a snapshot table.”

## 6. Mission and `.mishroll` prompt

“Create a seeded dynamic mission generator with static mission layouts and chained reward modes. Allow a player to choose a target item and quality tier, validate the chain cost, place a mission-reward chain in the mission service, and generate three stages. Implement `.mishroll <item id>`, `status`, and `clear`, and an original-client-neutral UI. Tie preview price to item tier/QL and enforce a minimum QL/anti-exploit floor. Mission credits, loot, and reward escrow must be server-authoritative.”

QA:

- target item and QL cannot change after lock
- duplicate commands cannot create duplicate chains
- mission exit/reentry cannot duplicate keys or rewards
- no player data is visible outside the selected instance
- reset/seed migration recreates a deterministic but not unsafe replay state

## 7. GMI/market prompt

“Build a server-authoritative game market with buy/sell offers, escrow, quantity, quality/version filters, order history, price trends, and admin/audit tooling. Separate offer count, credit escrow, and final transaction. Make the 1B/30+30 example values configurable policies, not permanent constants. Use idempotent ledger entries and no direct client credit mutation.”

QA:

- items entering escrow cannot be dupe/refund-sold
- buyers cannot sell an item before escrow completion
- credits and items commit in one server transaction
- canceled offers return state exactly once
- stale prices show snapshot date and revision
- account bans/restarts cannot corrupt ledger

## 8. Alien, Battle Station, and Pandemonium prompt

“Implement modular group encounters as data-driven systems:

- raid instance generation and 18-hour instance lockout
- raid team window and team-membership visibility
- scripted boss phase state, adds, immunities, and pullback
- level-20-to-49 Battle Station queue and team pairing
- no-XP-loss and no-PvP-flags policies
- one alien armor piece and alien XP carryover policies
- City Raid controller/hacker state and 1-CRU claim window

Use server-owned encounter state and replay logs. Preserve explicit differences in instanced and world encounters.”

## 9. Account-wide ignore prompt

“Implement ignore as account-owner policy: an ignore record maps source account owner to blocked player owners, including alts created later. Share ignore records across characters on an account identity group. Block tells, chat, invites, and duels; support list and toggle operations. Make identity changes auditable and never expose private account identity in public chat.”

## 10. Spiritech UI prompt

“Build a cross-platform 64-bit desktop client from a clean engine, with Windows, Linux, and Apple-Silicon macOS targets. Separate transport, semantic state, renderer, UI, shader, and content APIs. Make all UI and HUD elements scalable, accessible, remappable, and no-DLL-injection. Implement inventory/bank/shop search, account-wide bank, chosen mission reward, chat font/color, settings sync, map zoom, addons, backpack names, FPS and frame-limit controls, and window/HUD snapping.”

UI architecture:

- engine-neutral semantic widgets
- Lua or equivalent data/scripting API only if explicitly published
- signed and reviewed optional content packages
- no client filesystem access beyond a sandbox
- no network/bot automation APIs
- asset shader/model API isolated from engine internals
- server settings remain server-authoritative

Do not claim exact live PRK UI or its proprietary assets.

## 11. Native platform and compatibility prompt

“Create a 64-bit native desktop shell for Windows, Linux, and Apple-Silicon macOS. Share core protocol/state code with the server but keep platform-specific rendering/input/adapters isolated. Maintain a compatibility adapter for the original client protocol and an alternate adapter for the modern client. Add client memory limits, crash reports, reconnect state, and long-running-session soak tests.”

No public hardware targets should be invented. Use profiling and platform CI to determine frame, memory, storage, and battery targets.

## 12. Security and third-party-tool policy

Implement:

- server anti-automation signals
- one-human/one-account policy
- account sharing detection only with explicit privacy boundaries
- exploit bug reporting workflows
- no gameplay automation SDK
- client APIs for UI/shaders/models but not memory manipulation or automation
- optional shader mods
- optional read-only damage meters
- mission tools as in-service mechanics, not external automation

## 13. Reset and data policy

The database can reset without warning in the public baseline. Implement:

- versioned player save documents
- reset/export notice
- idempotent account operations
- wipe-safe ledgers
- no live-character import
- account password bcrypt or equivalent established security policy
- post-incident forced credential reset
- audit and telemetry retention policies appropriate to privacy

The emulator host must remain private until a documented self-hosting/security plan exists.

## 14. Staged implementation prompts

### Phase 1 — Snapshot and protocol
“Create a version manifest and compatibility harness for an 18.4-like MMO baseline with explicit modifications. Build a typed protocol gateway, zone snapshots, inventory, session, and combat state stubs. No proprietary source or assets.”

### Phase 2 — Core world
“Implement walking, zoning, chat, teams, NPC dialogue, vendors, XP, IP, implants, perks, nanos, pets, looting, reclaim, and room-aware aggro. Cover each feature with data and regression fixtures.”

### Phase 3 — Combat and encounters
“Implement server-authoritative combat, line of sight, range, cooldowns, special attacks, pet ownership, NPC leashing, and scripted encounter phases. Add idle/restore/replay tests.”

### Phase 4 — Missions and economy
“Implement dynamic mission seeds, exit/reentry, chosen `.mishroll` reward chains, GMI buy/sell escrow, history/trends, and 1B/offer limits as configurable snapshot values.”

### Phase 5 — Scale and stability
“Add multiple play-engine routing, shared state, disconnection recovery, team stability, memory allocation profiling, restart safety, and restart warnings. Run 300- and 465-concurrent soak goals against synthetic load.”

### Phase 6 — High-end content
“Implement or fixture Alien Invasion, Battle Stations, Pandemonium, account ignore, Shadowlevel IP, and 18.4-or-newer data revisions with explicit unsupported flags.”

### Phase 7 — Spiritech beta
“Create the native 64-bit client shell, scalable UI, bank/search, mission reward UI, chat customization, settings sync, map zoom, addons, crash reporting, reconnect UI, and original-client compatibility mode.”

### Phase 8 — QA, release, hosting
“Build cross-version regression suites, reset/recovery tools, exploit tests, anti-automation hooks, bug export via `.bug`, and a no-public-host safety plan. A public host release must remain blocked until a complete deployment, privacy, and security package exists.”

## 15. Verification tests

1. Protocol snapshot IDs reject mismatched or missing client/data revisions.
2. Two engine processes cannot mutate the same escrow, inventory, XP, or raid state.
3. Movement/zone crossing cannot duplicate entities or leave zombie sessions.
4. 18.4 and modified snapshots isolate item/nano values in separate revisions.
5. IP total and Shadowlevel IP are exact and cannot exceed title-level budgets.
6. Implant changes require clinic access and cannot overlap.
7. Nano and pet cooldowns survive zoning and reconnect correctly.
8. Mission seeds cannot place mobs outside layouts, duplicate keys, or strand players.
9. `.mishroll` preview and commit use the same QL/item record and charge exactly once.
10. GMI escrow cannot duplicate credits/items; canceled offers restore state exactly once.
11. Alien armor count, XP carryover, and CRU ownership follow data policy.
12. Battle Station pairing requires level and side rules; no XP/PvP state is changed incorrectly.
13. Pandemonium instance lockout is 18-hour and raid-specific.
14. Account ignore blocks future-created alts and all specified social actions.
15. Spiritech settings sync follows the account and does not grant proprietary live-service support.
16. Original-client compatibility works even if modern UI APIs are absent.
17. DLL/automation and memory hooks are rejected or outside the public API.
18. Database reset, account reset, restart, and replay use idempotent ledger operations.
19. 300/465 synthetic sessions remain stable; reconnect, zone, and market latency targets are measured rather than guessed.
20. Every unsupported feature is labeled, especially Land Control, Lost Eden, Legacy of the Xan, Inferno/Penumbra gaps, and uncertain live parity.
