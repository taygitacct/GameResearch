# ROB RUN — Original Implementation Prompt Dossier

## Purpose

Build an original multiplayer urban crime-survival sandbox from broad researched themes only: player-run organizations, territory, raids, resource risk, hideouts, police roles, and server resets. Do not reproduce ROB RUN's assets, maps, HUD, branding, characters, exact outfits, or specific compositions.

## 1. Global guardrail

- Keep every location, organization, item, UI, and character original.
- Do not romanticize or provide instructions for real-world violent or criminal conduct. Gameplay can use fictional abstractions and non-graphic consequences.
- Treat 15,000 surrounding players, wipe claims, and Early Access roadmap text as marketing/development claims, not verified server rules.
- Preserve the 4 November 2026 Steam Early Access release and 6–12-month estimate as date-sensitive.
- Preserve Easy Anti-Cheat kernel-level disclosure and Steam AI-content disclosure.
- Do not infer player/server caps, wipe cadence, or raid outcomes without live patch evidence.

## 2. Identity

- **Genre:** free-to-play multiplayer MMO/crime sandbox with PvP and PvE infrastructure.
- **Setting:** an invented urban underworld with banks, districts, businesses, hideouts, and territorial zones.
- **Players:** user-controlled rival crews and law-enforcement roles.
- **Business model:** free-to-play, Early Access baseline.
- **Platforms:** Steam/Windows only established here; no console parity claimed.

## 3. Original art and UI style

- Gritty, contemporary, readable, and practical; avoid exact store imagery.
- Invent district identities, crew insignia, hideout props, and law-role uniforms.
- UI must distinguish personal loot, crew inventory, territory, arrest/medical state, bounty/heat, raid timers, and server reset data.
- Mature content should be communicated through stylized non-graphic feedback.

## 4. Theme

- The central theme is unstable power: alliances and territory can disappear, and accumulated influence can reset.
- Success comes from logistics, negotiation, raid preparation, and crew coordination—not a single authored hero.
- Show consequences of betrayal, heat, and loss without providing real-world operational detail.

## 5. Itemization

- Non-mappable abstract resources: influence, cash-like credits, construction parts, fuel, vehicles, equipment, consumables, keys, and contraband.
- Hideout infrastructure: storage, workstations, vehicle bays, reinforcement, generators, safes, and crew facilities.
- Weapons and tools: fictionalized combat/utility categories with clear tiers and server economy values.
- Cosmetics remain separate from power.
- Each item defines durability, stackability, ownership, heat/risk, transfer, insurance, and wipe persistence.

## 6. Gameplay modes

- Instanced or server-wide urban district
- Crew-vs-crew raid
- Police-vs-sandbox conflict
- Territory-control season
- Private or custom match
- PvP opt-in and PvE-friendly server templates
- Seasonal wipe server

Each mode must advertise population, map, rule set, loot loss, raid outcome, persistence, and wipe schedule.

## 7. Gameplay loop

1. Choose cop or criminal role on a fictional server.
2. Complete safe tutorial activities and identity setup.
3. Join or create a crew.
4. Gather and transport resources.
5. Upgrade hideout storage and workstations.
6. Conduct abstracted raid/territory objectives.
7. Defend against players or law role.
8. Build influence and negotiate truces.
9. Reinvest in crew capability.
10. Finish or reset according to the documented server lifecycle.

## 8. Combat, raids, and survival

- Server-authoritative combat, armor, damage, health, stamina, arrest/incapacitation, and heat.
- Raids use authorized objective points, preparation windows, player telemetry, and deterministic loot transactions.
- No real-world robbery procedures or weapon construction details.
- Hideouts have owners, permissions, repair, reinforcement, and defensible state.
- Wipes reset only fields declared in a wipe policy.
- Loss of possessions must use server transactions and recovery/rollback.
- Police and bounty systems use configurable NPC/server rules; the baseline does not establish AI police or arrest mechanics.

## 9. Progression and economy

- Crew rank, territory, personal reputation, bounty/heat, equipment tiers, hideout upgrades, and achievements.
- Economy: mission rewards, territory income, crafting, market, auction/trade, tax, and sink mechanics.
- Player ranks and achievements are roadmap claims until shipped in the live build.
- Avoid scarcity values or wipe timing without source/build confirmation.

## 10. Multiplayer

- Server authority for all loot, territory, vehicles, clan, raid, arrest, and wipe state.
- Crew permissions, role assignment, invitations, diplomacy, betrayals, and audit logs.
- Region, population, moderation, server type, anti-cheat, and event state visible before joining.
- Cross-server/server-migration behavior must be explicit.
- Party and crew IDs remain stable across seasons if carryover is enabled.

## 11. Naming

- Player, crew, server, district, hideout, vehicle, and organization names.
- Enforce moderation, reserved terms, uniqueness scope, and rename policy.
- Gang and police faction names must be original.

## 12. Physics

- Character, vehicle, projectile, climbing, falling, ladder, destructible prop, and ragdoll rules.
- Fast, readable police chase and traffic simulation; no real-world route replication.
- Hideout collision and building placement.
- Server reconciliation and anti-cheat validation.
- Prevent loot, vehicle, territory, and raid duplication.

## 13. Controls

- Configurable keyboard/mouse and gamepad.
- Crew commands, radar, inventory, build, vehicle, raid, surrender/arrest, and communication.
- Text, voice, and quick chat with moderation.
- Color-independent heat, bounty, raid, police, and teammate cues.

## 14. Camera

- Third-person default; tactical/first-person and vehicle cameras as options.
- Clear crew and threat display.
- Hideout build preview and top-down territory overview.
- Camera must not hide hostile raid or server reset states.

## 15. Audio

- Original district ambience, vehicle cues, raid sirens, crew chat, UI, arrest/incapacitation, and weather.
- Directional, audio-priority, and subtitle systems.
- No audio can teach real-world evasion or weapon handling.

## 16. Lighting

- Contemporary urban daylight, overcast, night, interior, neon, flash, smoke, and fog.
- Crime/raid state must remain clear without over-saturating blood or mature content.
- Distinguish public, restricted, safe, and contested spaces.

## 17. Environment and weather

- Invented districts, businesses, industrial areas, transport corridors, rooftops, and hideout interiors.
- Weather affects traffic, visibility, rooftop navigation, and server events through configurable systems.
- Map inventory is unresolved; do not assume more than a Steam baseline.

## 18. Persistence

- Player, crew, territory, hideout, inventory, vehicles, bank, rank, heat, transaction, server, and wipe records.
- Define hard, soft, seasonal, and map migration reset scopes.
- Use immutable transaction history for raid loot and owner changes.
- Steam Cloud, in-app accounts, or cross-platform saves are not established.

## 19. Performance

- Steam-listed Windows minimum/recommended targets: i5-6600K/Ryzen 5 1600, 12 GB, GTX 1050 Ti/RX580/Arc A380; i5-9600K/Ryzen 5 3600, 16 GB, RTX 2070/RX5700XT/Arc B570; 20 GB, DX11.
- Set server population, AI, vehicle, network tick, distance, and streaming budgets independently.
- Expose network latency and quality settings.
- Kernel Easy Anti-Cheat requires platform/driver and support testing.

## 20. QA acceptance tests

1. Player roles, raid outcomes, loot, arrest state, and territory persist consistently.
2. Crew ownership and permissions survive reconnect and server restart.
3. Wipe resets exactly the documented fields and exports an audit snapshot.
4. A player can never create duplicate inventory, vehicle, territory, or crew resources.
5. 15,000-player marketing text never leaks into server UI as an unverified cap.
6. Unsupported player counts and regions are rejected with clear messages.
7. Anti-cheat and kernel-mode disclosure are visible and platform-consistent.
8. Mature content can be moderated and no real-world harmful instructions appear.
9. Early Access roadmap features remain disabled or labeled until shipped.
10. No protected ROB RUN asset, exact map, brand, or character is reproduced.

## 21. Phased implementation

- **Phase 0:** fictional-world rules, server/wipe matrix, original art, and safety review.
- **Phase 1:** role selection, one district, crew, hideout, abstract raid, loot, and police state.
- **Phase 2:** territory, clan permissions, vehicles, market, and server persistence.
- **Phase 3:** raid balancing, heat, arrest, moderation, anti-cheat, and 6–12-month roadmap feature gates.
- **Phase 4:** additional maps/modes and live seasons.
- **Phase 5:** economy, wipe, rollback, scale, accessibility, and platform hardening.
- **Phase 6:** launch and live QA.

## 22. Source snapshot

Baseline files: `overview.md`, `gameplay-and-systems.md`, `world-and-characters.md`, `art-direction-and-visual-references.md`, `technical-and-assets.md`, and `sources.md`.

The 2026-12-17 baseline is an Early Access Steam profile. Population, raid, wipe, faction, map, economy, and console facts remain unresolved. Validate the live build before sign-off.
