# Once Human — Implementation Prompt Dossier

> Implementation-oriented dossier derived from the sourced baseline. Preserve profile conflicts and unknowns; this is an original game brief, not a request to copy protected characters, settings, maps, logos, names, costumes, creatures, items, or source assets.

## 1. Global guardrail

Act as a lead game architect and implement an original **strange-world multiplayer survival-action game** with scenarios, PvE, PvP, custom servers, and season content. Invent all characters, classes, factions, creatures, anomalies, scenarios, items, UI graphics, and names. Do not recreate protected characters, exact anomalies, monsters, costumes, maps, faction logos, or specific source imagery.

- Scenario, season, reset, and custom-server rules are versioned.
- The profile cannot establish a canonical protagonist or cast.
- Exact gun counts, category names, Sanity thresholds, Territory limits, reset consequences, season rewards, and platform parity are unknown.
- Keep PvE, competitive PvP, seasonal Visional Wheel, scenario, and custom-server state separate.
- Use data-driven servers and a clear build/version ID in every live content record.

## 2. Game Identity

Create a free-to-play-capable third-person/first-person strange-survival world. The loop combines contaminated environment survival, cooperative or PvP exploration, modular firearms, territory building, anomalous enemies, and scenario objectives.

The player is a player-controlled survivor. Character class and narrative identity must remain separate from cosmetic creation. No fixed protagonist, voice, or lore is assumed.

## 3. Art Style

- Post-apocalyptic industrial salvage layered with surreal, impossible organic forms.
- Strange but readable anomalies and environmental storytelling.
- Worn practical gear, improvised housing, contamination indicators, and luminous/unreal materials.
- Invent one original visual language for anomalies: shape, palette, deformation, and movement rules.
- Do not reproduce suspended creatures, exact map compositions, named entities, or profile asset poses.
- Build modular ruined landscapes, territorial structures, industrial props, contamination materials, and season-safe VFX.

## 4. UI/UX

Implement distinct surfaces for:
- Launcher, account, platform, scenario, season, and server selection.
- Character creation/class and cosmetic loadout.
- Health/Sanity/contamination, inventory, crafting, gun workbench, territory and map.
- Scenario objectives, raid/PvP state, season event, Echo/instance progress.
- Custom-server host configuration and server rule summary.

Use clear survival indicators, item rarity/categories, mod/gear slots, objective hierarchy, server build tags, and accessibility controls. Add keyboard/mouse/controller layouts, subtitles, high-contrast UI, and robust reconnect/error views.

## 5. Character Style

Support:
- Player-created survivor appearance.
- Class/role selection and skill choice.
- Modular clothing, backpack, armor, weapon presentation, emotes and cosmetic slots.
- Character model data independent from class stats and scenario narrative.
- Third-person exploration and first-person optional aiming/combat.

No named protagonist or fixed cast is established. Any “Echo,” relic, companion, or anomaly character must be a versioned original or approved original NPC, not copied.

## 6. Theme and Narrative

Frame the setting as a future after a widespread contamination, where factions, settlements, and player territories investigate impossible enemies and conflicts. Narrative arrives through codex entries, faction documents, scenario missions, radio, world objects, and bosses.

Keep scenarios independent. Include Rosetta/Mayflies-like rival factions only as abstract original factions. Never merge scenario or season lore into a single canon. The player can influence server objectives and resources, but exact reset consequences remain TBD.

## 7. Itemization and Equipment

Create:
- Modular weapons across a configurable category set.
- Ammunition, barrels, optics, accessories, parts, weapon perks, ammunition/armor, blueprints and crafting stations.
- Consumables for contamination, Sanity, HP, stamina, hydration and crafting.
- Territory blocks, generators, storage, defenses and utilities.
- Accessories, gear/mods, companions/deviations, relic/anomaly items and seasonal items.
- Quest, faction, key and scenario tokens.

Store values for ID, category, rarity, size/weight/stack, durability, contamination/Sanity interaction, mod slot, stat, craft cost, loot table, scenario, season and entitlement. The 100-blueprint/7-category Steam count is a store summary and must not be hard-coded.

## 8. Gameplay Modes

### Scenario PvE
- A server/scheduling loop for original exploration and settlements.
- Contamination, monsters, bosses, crafting and territory.
- Configurable season state and scenario resets.

### PvP
- Standard contested resource and territory play.
- Separate RaidZone analogue if approved as PvP-only early access.
- Limited server capacity and matching must be configurable.

### Seasonal Visional Wheel
- Feature flag versioned season rules.
- Event regions, tuning, season dungeon/instance, combat companions, mods and rewards.
- 18 November 2026 S5 snapshot is only a historical test, not evergreen.

### Custom Server
- Host-controlled loot spawns, buffs/debuffs, weather, enemy spawns/difficulty, scheduling, regions and notifications.
- Preview 2026 behavior remains subject to live release.

### Co-op
- Squad of up to four for Echo-style instances if product scope uses that value.
- Raid, lobby and combat state server-authorized.

## 9. Gameplay Loop

1. Select platform/account, scenario and server.
2. Create a survivor/class/gear.
3. Survive contamination and resource scarcity.
4. Fight creatures/bosses and loot.
5. Craft modular weapons/gear and build/relocate territory.
6. Complete scenario, faction or season objectives.
7. Engage PvP or a competitive mode.
8. Advance account, season, class and scenario state under explicit reset rules.

Do not assume progress transfers between every scenario or server.

## 10. Mechanics

- Sanity and contamination: configure food/water contamination, Sanity, max HP and recovery; exact thresholds TBD.
- Health, stamina, food, hydration, temperature and environmental exposure.
- Modular gun building, ammo, recoil, accuracy, reload and perk interaction.
- Enemy AI, boss stages, weaknesses and server difficulty.
- Territory Core, claimed plot, storage, power, crafting, defense and relocation.
- Character classes/skills and mods as data assets.
- Companion/Deviation acquisition and utility as separate systems.
- Seasonal skill/tuning and Echo instance content behind build IDs.
- Scenarios and server resets must declare what persists.

## 11. Progression and Economy

Separate:
- Character/class levels and skills.
- Scenario progression and faction reputation.
- Season pass/Battle Pass and event currency.
- Crafting/territory unlock.
- Gear/mod/crate acquisition.
- Cosmetic/paid entitlements.

Use server ledgers and event replay protection. Do not assume 2026 reward values or crate availability. Keep custom dyes and holiday content versioned.

## 12. Multiplayer and Server Behavior

- Server-authoritative player, loot, territory, encounter and scenario state.
- Cross-platform server access only after platform parity/release verification.
- Cross-progress and save transfer must be explicit per platform.
- Party, lobby, reconnect, private instance and server migration.
- PvP and PvE anti-abuse, loot ownership, team, faction and scoring.
- Custom server host permissions and scheduled event scheduler.
- Rate-limit chat, group, trade and event rewards.
- Entitlement checks for paid/free modes and DLC/add-ons.
- Log account and progression mutations.

## 13. Naming

Invent characters, scenarios, classes, monsters, Deviations, factions, items, and UI labels. Do not reuse source season or mode names. Keep source terms solely in source/research metadata. Localized display names must not be used as stable technical identifiers.

## 14. Physics

Use fixed-tick server simulation for player, projectiles, vehicles if scoped, anomaly effects, territory structures and boss attacks. Implement gravity, collision, fall, buoyancy, ragdoll, explosion and knockback. Keep surreal anomaly movement deterministic and decoupled from normal collision unless intentionally authored.

## 15. Controls

Support keyboard/mouse and controllers with rebinding and sensitivity. Include move, sprint, crouch/prone if approved, jump, interact, inventory, map, melee, aim/fire, reload, weapon switch, gadget, territory and emote. Define aim assist and deadzones by platform. Provide confirmations for destructive crafting/territory actions.

## 16. Camera

Support third-person exploration and first-person aiming/combat as a scoped camera module. Add FOV, shake, head-bob, crouch/vehicle, cover/occlusion, and anomaly camera effects. Camera collision must not create unfair hit/shot origins. Server and client damage traces must reconcile.

## 17. Audio

Provide spatial combat, wildlife/monster, anomaly, contamination, crafting, territory, weather, vehicle, boss, UI and objective audio. Add music states for calm/exploration/combat/season. Include VOIP, push-to-talk, mute, subtitles and category sliders. No source music or character VO.

## 18. Lighting

Support day/night, contamination, anomaly, industrial, interior, weather, boss and seasonal lighting. Keep enemy silhouettes and objective readability. Implement quality tiers for post-process, fog, shadows, textures and VFX. Test accessibility and common color vision.

## 19. Environment and Weather

Create ruined industrial/settlement/landscape regions with original landmarks and a contaminated/surreal treatment. Weather host settings may include rain, fog, wind, temperature and anomaly intensity. Server authorizes weather state and gameplay effect. Preserve scenario and season date/build tags.

## 20. Performance

Steam PC requirements:
- Minimum: Windows 10 64-bit, i5-4460 or Snapdragon X, 8 GB, GTX 750 Ti/RX 550/Adreno X1, DirectX 11, 100 GB SSD highly recommended.
- Recommended: i7-7700 or Snapdragon X2 Elite, 16 GB, GTX 1060/RX 580/Arc A380/Adreno X2, DirectX 12, 100 GB.

These are storefront targets, not benchmarks. Mobile/console parity and performance remain open. Implement resolution/quality presets, LOD, streaming, occlusion, VFX pooling, and telemetry for frame time, memory, bandwidth and server tick.

## 21. Persistence and Save

Implement server-authoritative:
- Character/class/cosmetics.
- Inventory, gear/mod, gun build and crafting.
- Territory and building state.
- Scenario, season and reset state.
- Companion/anomaly state.
- Custom-server host config and event state.
- Cross-platform entitlement/save state only if verified.

Unknown engine version, save/config/log paths, file formats and modding support must remain unknown. Add migrations, corruption handling, transaction rollback, duplicate rewards and reconnect rules.

## 22. QA and Acceptance Tests

Test:
- Sanity/Stardust contamination and max HP with source-backed thresholds.
- Gun craft/mod/blueprint and item duplication.
- Territory Core build/defense/relocation/reset.
- Scenario reset/persistence matrix.
- PvE, standard PvP and RaidZone mode isolation.
- Seasonal/Visional Wheel event and Echo instance.
- Custom server host scheduling, loot, buffs, weather and enemy rules.
- Squad size/party/reconnect/migration.
- Cross-platform account/save/entitlement if enabled.
- Platform-specific 100 GB/quality and memory soak.
- Crate/mod/season reward duplicate prevention.
- Accessibility, controller, subtitles and UI.

Acceptance requires no source-protected asset, no guessed Sanity/economy value, no scenario reset hidden from the UI, no client-authoritative territory or loot, no season/paid entitlement assumed across platforms, and all live data tagged to a build date.

## 23. Staged Implementation Plan

**Phase 1 — Vertical slice**
- One contaminated original region, player survivor, third-person movement, one anomaly family, one boss, basic gun crafting, one territory core.

**Phase 2 — Core systems**
- Sanity/status, health, crafting, inventory, gun mods, loot, faction-neutral quests and Territory relocation.

**Phase 3 — Scenarios and social**
- Scenario state/reset matrix, party/co-op, PvE instances, standard PvP and server browser.

**Phase 4 — Live systems**
- Season framework, Battle Pass/event rewards, Echo/instance analogue, Deviations/companions and custom-server scheduler.

**Phase 5 — Platform/services**
- Cross-platform and cross-progression verification, console/mobile hooks, account/entitlements, companion services.

**Phase 6 — QA/release**
- Platform parity, independent performance, server/client soak, save migration, accessibility, localization, anti-abuse and live patch rollback.
