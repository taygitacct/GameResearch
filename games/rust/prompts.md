# Rust — Implementation Prompt Dossier

> Implementation-oriented dossier derived from the sourced baseline. Preserve profile conflicts and unknowns; this is an original game brief, not a request to copy protected characters, settings, maps, logos, names, costumes, skins, monuments, or source assets.

## 1. Global guardrail

Act as a lead multiplayer systems architect and implement an original **persistent survival sandbox** on an island or hostile archipelago. Invent all monuments, species, clans, items, UI graphics, server rules, maps, and avatar identities. Do not copy exact buildings, monuments, skins, suits, logos, map layouts, landmarks, or player-visible source names.

- Server configuration is canonical; no one wipe, monument, raid, clan, or social rule is universal.
- Clearly distinguish vanilla, official, community, modded, and custom server behavior.
- December 2026 engine and 2026 feature snapshots are dated and staged.
- Rust Premium, Verified Servers, and companion perks are optional live services; do not turn them into default gameplay power.
- Keep exact survival thresholds, crafting balances, wipe cadence, raid rates, and server caps TBD.

## 2. Game identity

Create a multiplayer survival game with minimal starting gear, a hostile environment, scavenging, shelter, crafting, exploration, cooperation, and player conflict. The design should be playable in many server configurations and should support social, economic, and territorial emergence.

No fixed protagonist or authored story is assumed. Survivor identity and server rule state must be configurable.

## 3. Art style

- Coastal island, temperate/harsh natural landscapes, degraded industrial zones, improvised shelters.
- Weathered timber, scrap, sheet metal, concrete, and salvaged fabric.
- No recognizable suit silhouettes or monument compositions.
- Yellow/orange protective clothing may be an original survival cue but must not copy exact source cosmetics.
- Clear base-building readability, claim/owner signals, and loot/container shapes.
- Modular, reuseable PBR environment and decay sets.

## 4. UI/UX

Implement:
- Server browser and rule summary.
- Spawn/identity and first-run prompts.
- Craft, research/blueprint, inventory, body/gear, map, clan, chat and notification surfaces.
- Base building, door/locker, electricity, automation, monument, and raid tooltips.
- Companion/partner data as optional read/act views.
- Server, privacy, adult content, chat/voice, and accessibility controls.

Use inventories optimized for drag/drop and controller; expose decay, durability, ownership, lock state, and server rule context. Every server should display wipe/build/region/mod policy.

## 5. Character style

The survivor is player-created and server-defined. Provide:
- Modular avatar skin/hair/clothing/face options.
- First-person and third-person body presentation.
- Optional player-to-player tattoo, faction mark, or persistent customization if scope.
- Radiation/fade and wipe/season removal are configurable data rules.
- No fixed protagonist biography.

NPC, wildlife, and faction role identities require original definitions and server labels.

## 6. Theme and narrative

Frame the world as a contested frontier of player-created shelters, trade routes, settlements, and hostile infrastructure. Narrative is environmental and emergent, told through ruins, signs, vending, radio, clan memories, and survivor-driven events.

Do not assume NPC factions or a lore canon; community groups may be player-created. Player-maintained monuments or rental systems, if included, must be server-modular.

## 7. Itemization and equipment

Create:
- Tools, weapons, clothing, armor, food/drink, medical, resources, components, electronics, vehicles, boats, building parts, deployables, and automation.
- Blueprint/workbench/tech-tree unlock nodes.
- Research, salvage, repair, durability, condition, and decay.
- Weapon ammo and modular attachments.
- Server loot tables and spawn maps.
- Workbench, electricity, smart switch/alarm, fuel generator, and livestock/recipe prototypes where scoped.

Items require ID, category, size/weight, stack, durability, gather/craft cost, trade eligibility, decay, loot tags, asset, economy, and mod hooks. No exact tech-tree or item balance from the source may be copied or inferred.

## 8. Gameplay modes

Support:
- Official/community server sandbox.
- PvP and PvE settings.
- Cooperative/team/clan systems.
- Solo/duo/100? player server templates only as explicit configuration.
- Modded/community map and server-rule modes.
- Time-limited wipe or seasonal reset.
- Optional companion-linked server status and remote notifications.

Do not assume server rules apply across official, community, and modded deployments.

## 9. Gameplay loop

1. Join a server and view its rules/wipe.
2. Spawn with server-defined starter state.
3. Gather, hunt, craft, and find safe progress.
4. Build shelter and establish storage/defenses.
5. Research/build improved technology and utilities.
6. Explore monuments, negotiate/trade, or raid.
7. Defend, relocate, or recover.
8. Advance through a wipe or season while preserving server-defined account/Clan state.

## 10. Mechanics

- Hunger, thirst, temperature, radiation, oxygen, bleeding, stamina, and sleep/fatigue if scoped.
- Wildlife AI, player combat, armor, ballistics, melee, traps, and explosives.
- Building privilege, decay, upkeep, doors, locks, base stability, fire, and electricity.
- Crafting, inventory, workbench, blueprints, research, and item repair.
- Vehicles/boats with fuel and deep/trade routes if approved.
- Clan, team, shop, rent, and player-maintained monument systems.
- Server-side wipe, loot, NPC, weather, and event configuration.
- Premium/perks and cosmetic access must be feature-flagged.

## 11. Progression and economy

Separate:
- Blueprint/tech unlock.
- Character identity/cosmetics.
- Clan reputation/team state.
- Base/territory/decay.
- Player shops and trading.
- Server currency if enabled.
- Season/permanent subscription inventory.

Implement server-authoritative ledgers for loot, builds, item trade, wipe, clan, and entitlement. No exact tech-tree cost or subscription benefit may be copied.

## 12. Multiplayer and server behavior

- Dedicated server, region, ping, network tick, and snapshot configuration.
- Server browser with rules, player count, map, wipe, mod, and anti-cheat status.
- Team/clan, permission, storage ownership, trade, chat, VOIP, and moderation.
- Building and raid transaction authority.
- Reconnect, item/loot rollback, decay updates, base owner, and wipe migration.
- Modding APIs and community map tools behind documented sandbox boundaries.
- Rust+ companion read-only or controlled switch/alarm actions, with authentication and rate limits.
- Easy Anti-Cheat/EULA/account is a platform concern; do not infer exact API requirements.

## 13. Naming

Invent clan, monument, settlement, item, server, map, and UI names. Do not copy a known source name or exact brand term. Stable technical IDs and localized display names must be separate.

## 14. Physics

Use server authority for player, projectile, melee, vehicle/boat, building, and deployable state. Implement buoyancy, gravity, collision, stability, fire/explosion impulse, and stability/decay in data. Keep cosmetic animation separate. Add GPU/CPU profiling paths for map scale and large bases.

## 15. Controls

Support keyboard/mouse and controllers, rebinding, sensitivity, sprint, crouch/prone if scoped, interact, inventory, build, rotate, inspect, map, clan/chat, weapon, melee, and vehicle. Provide gamepad navigation and safe disassembly/lock confirmation.

## 16. Camera

First-person core. Third-person must be server/platform-approved and clearly disallowed if competitive settings require it. Implement FOV, shake, head bob, building camera, vehicle cameras, map/compass, and occlusion. Keep aim origin server consistent.

## 17. Audio

Provide environmental, weather, wildlife, player, weapon, explosive, raid, building, utility, VOIP, chat, and UI audio. Add occlusion, reverb, wind/rain, direction, subtitles, and category sliders. Use no source-specific VO or effects.

## 18. Lighting

Support dynamic sun/weather, night, interior, base, industrial, monument, and fire/fog. Ensure base ownership and raid state remain readable. Add quality presets and accessibility contrast. Do not infer new-engine console parity.

## 19. Environment and weather

Create a hostile island with ocean, coast, grassland, forests, mountains, settlements, industrial areas, monuments, and player bases. Support rain, fog, wind, temperature, storms, radiation, tide, ocean/deep travel if scoped. Server settings control event frequency and hazard values.

## 20. Performance

Windows requirements:
- Minimum: Windows 11, Ryzen 5 1400/Core i5-6600, 12 GB, RX 470/GTX 1060/Arc A580, DirectX 11, 45 GB.
- Recommended: Windows 11, Ryzen 7 3700X/Core i7-6700K, 16 GB, RX 6600 XT/RTX 3060/Arc B580, DirectX 12, SSD.

macOS requirements are separately listed from Steam and require independent benchmark. Implement quality presets for texture, shadow, foliage, view distance, post-process, effects, water and particles.

The December 2026 new-engine announcement is staged: server branch GPU meshlets/Vulkan/.NET 11 is not a confirmed public-client baseline. Architect graphics and code behind engine branches and test Vanilla compatibility. No public save paths or mod APIs are known.

## 21. Persistence and save

Implement server-authoritative:
- World entity, building, door lock, storage and item state.
- Character/skin and account entitlement.
- Clan/team and shop/territory state.
- Decay, maintenance, raid, monument, and wipe.
- Companion subscriptions/remote permissions.

Unknown local save/config/log formats and public modding APIs must remain blank. Add server backup, atomic transactions, corruption migration, wipe archive, and reconnect rules.

## 22. QA and acceptance tests

Test:
- Official/community/modded server rule isolation.
- Spawn, gather, craft, blueprint, workbench and wipe.
- Building privilege, stability, decay, locks and raid transaction.
- Clan/team, chat, moderation and ownership.
- Vehicle/boat/fuel/terrain and companion remote actions.
- Loot and base rollback on disconnect/crash.
- Wildlife and radiation thresholds.
- Tattoo/skin fade/wipe state if included.
- Premium/Verified/priority queue isolation from gameplay power.
- macOS/Windows performance and staged-engine fallback.
- Long-duration base/server soak and save corruption.

Acceptance requires no source-protected asset, no hidden Premium gameplay advantage, no universal server-rule claim, no exact sourced survival balance treated as established, and no duplicate wipe/loot mutation.

## 23. Staged implementation plan

**Phase 1 — Vertical slice**
- One original island, spawn/gather/craft, minimal shelter, wildlife, player combat, one official-like server.

**Phase 2 — Base and progression**
- Building privilege, decay, locks, workbench/blueprint, electricity, vehicles and loot.

**Phase 3 — Social and live**
- Team/clan, chat/moderation, server browser, shop, rental/monument or optional event systems.

**Phase 4 — Companion/services**
- Rust+ analogue status, notifications, remote controls and permissions.
- Premium/cosmetic and Verified Servers as separate account services.

**Phase 5 — Engine/content**
- Staged engine migration, quality tiers, maps, weather, world events, macOS/Windows parity research.

**Phase 6 — QA/release**
- Long-running server soak, wipe/migration, modded-server isolation, accessibility, anti-cheat, backups and public-API documentation.
