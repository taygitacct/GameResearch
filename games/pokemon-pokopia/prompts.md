# Pokémon Pokopia — Implementation Dossier

## Purpose and evidence boundary

This dossier converts the sourced Switch 2-exclusive life-restoration premise into an original implementation plan. It preserves the useful patterns: a transforming protagonist, learned world-moves, desolate-to-cozy restoration, resident requests, crafting, habitat-driven population, four-player visits, and separately dated free/DLC updates. It does not copy Ditto, Tangrowth, Pokémon, exact creatures, Pokémon forms, or franchise designs. The official baseline identifies Nintendo Switch 2 exclusivity, up to four-player worlds, a free Dive update, Bubbly Basin, Dazzling Decorations, and planned 2027 content. It does not provide numeric performance, save structure, full habitat rules, exact economy, or request tables.

## 1. Guardrails

- Invent a transforming helper character, original creatures, names, forms, world moves, and community setting.
- Separate base game, free updates, and paid Expansion Pass parts in content manifests.
- Record exact software, DLC, and story prerequisites for each region and update.
- Do not imply Switch 1 support or PC support.
- Do not assume 2026 or 2027 announced content is available until verified at launch.
- Keep in-world “moves” as transformation tools and world verbs, not a battle combat clone.
- Separate host save authority, visitor actions, and visitor-carried companion state.
- Distinguish final gameplay media from media that may be pre-release or development footage.
- No protected creature silhouette, color cluster, name, or franchise icon may be used.

## 2. Original art and UI style

Use a soft 3D cozy-creation aesthetic: rounded stone, tactile wood and fabric, gentle shadow, readable foliage, warm key light, and thick visual accents for buildable surfaces. Creature characters should have independent silhouettes and proportions.

UI:
- Wrist/handheld radial tool wheel.
- Low-clutter building preview with grid state, collision state, and snap direction.
- Inventory split into blocks, furniture, plants, consumables, tools, and quest items.
- Resident request cards with destination, reward, prerequisite, and regional/gift lock indicators.
- Friend/host roster shows permissions, save ownership, and carried companion.
- Camera and text settings scale for TV, tabletop, and handheld modes.

## 3. Theme and original characters

Theme: “The Renewal Community,” a world where a small shapeshifting restorer and independent wildlife rebuild a social habitat after a vanished civilization.

Create:
- A transforming protagonist with no fixed human form.
- A resident scholar/guide with an original species and independent identity.
- Resident worker, gardener, builder, researcher, and artist archetypes.
- Wildlife families with habitat needs, utility abilities, and distinct personalities.
- One or more new towns for DLC, each with a culture and settlement system, but only after first-party prerequisite verification.

No character may be presented as canonical if the current source only documents a species or marketing example.

## 4. Itemization and roster

Create original item categories:
- Renewable and rare materials.
- Blocks and terrain pieces.
- Furniture sets.
- Clothing/hair/cosmetic recipes.
- Seeds/crops.
- Utility tools and world-transform abilities.
- Resident gifts and requests.
- Companions/visitor kits.

Creature/companion data:
- Entity ID.
- Habitat tags.
- Utility learned ability.
- Social need.
- Build contribution.
- Sleep/active time.
- Gift preferences.
- Resident state.
- Base, update, or DLC content source.

No static species inventory should be treated as complete until the live catalog is queried.

## 5. Gameplay loop

1. Survey a desolate region.
2. Gather materials and shape terrain.
3. Learn a world utility through a resident or story task.
4. Restore environment level and satisfy habitat thresholds.
5. Complete resident requests.
6. Build homes, work areas, and public amenities.
7. Invite residents and wildlife; raise friendship.
8. Unlock a new habitat/tool/town route.
9. Host or visit one to three other players and share a world activity.

The loop should support short one-action sessions and long planning/build sessions.

## 6. Mechanics

World verbs:
- Shape: place/remove/sculpt blocks.
- Grow: seed and accelerate original flora.
- Break: remove reinforced terrain.
- Cross: swim, climb, glide, dive, or traverse.
- Restore: apply a habitat recipe and track environment level.
- Befriend: gifts, requests, and assisted tasks.
- Transform: swap utility form/ability presentation.

Use deterministic habitat scoring: water, light, terrain, shelter, temperature, flora, noise, and population density. A resident should expose unresolved requirements as in-world hints rather than hidden multipliers.

DLC gates:
- Dive unlock is a free-update prerequisite to the available underwater town.
- Dazzling Decorations requires version 3.0.0 and named story prerequisites.
- Future town content remains announced-only until product content is verified.

## 7. Progression and economy

Progression:
- Environment level.
- Story chapter.
- Habitat tier.
- Tool/world move unlock.
- Resident friendship.
- Town facilities.
- Recipe/cosmetic library.
- Content-part unlock.

Economy:
- Materials from gathering and residents.
- Item crafting recipes.
- Resident-request rewards.
- One or more town currencies only if an original design explicitly needs them.
- No paid currency baseline without sourced evidence.
- Purchase DLC or update bonuses are tracked as entitlement grants, not base-economy rewards.

Avoid economy duplication or retroactive reward exploits when DLC ownership changes.

## 8. Multiplayer and competition

Baseline: one host and up to three visitors; visitors may bring a companion only if that companion belongs to the host policy. There is no sourced competitive ranking requirement, so no ranked PvP should be invented.

Implement:
- Host-owned save authority.
- Session/world invitation.
- Permission tiers: build, inventory, plant/harvest, resident requests, travel, and photo.
- Visitor companion representation and inventory handoff.
- Determinable revisit persistence.
- Disconnect rejoin and save rollback.
- Optional GameShare/local/online support based on platform verification.
- Region/account/Switch Online caveats in setup.

## 9. Naming

Name the protagonist, guide, residents, towns, tools, DLC areas, and currencies independently. Use original taxonomy such as “restorer,” “resident,” “world move,” and “habitat.” Keep public IDs stable while names/locales can change.

## 10. Physics and handling

Use navmesh/collision for residents and wildlife. Building grid uses occupancy, support, overlap, foundation, roof, and door-connection rules. Terrain editing applies bounded operations, undo transactions, and chunk-safe serialization. Diving uses buoyancy, oxygen if chosen, underwater camera filtering, and stable water surface transitions. Gliding uses lift/drag with no uncited real-world performance assumptions.

## 11. Controls, camera, and audio

Controls:
- Controller-first, remappable action layout.
- One-handed? No; offer large target zones and optional hold-to-activate.
- Photo capture, crafting, inventory, build preview, and resident interaction have dedicated/contextual actions.
- No motion/touch requirement.

Camera:
- Cozy third-person chase.
- Building free camera/overhead editor.
- Smooth cut to residents and photo targets.
- Underwater, high climb, and first-person inspection modes.
- Collision and zoom auto-recovery.

Audio:
- Soft material footsteps, planting/growth cues, tool feedback, resident social sounds, dynamic biome ambience.
- Captioned resident prompts and important quest cues.
- Separate world ambience, music, dialogue, and effects mixing.

## 12. Lighting, environment, and weather

Create desolate muted opening, lush restored zones, warm settlement interiors, beach/surf, underwater low-light, and future festive decoration theme. Use light to show water, plant growth, buildable planes, and excavation depth. Keep creature and resident silhouettes against weather.

Weather can affect:
- Crop timing.
- Resident activities.
- Creature habitat.
- Light and underwater visibility.
- Event scheduling.

Every weather consequence should be data-defined and tested, never implied by art alone.

## 13. Persistence and performance

Persist:
- World seed and chunk changes.
- Furniture, blocks, crop growth, resident homes, requests, friendship, inventory, character settings, world moves, and visitor permissions.
- DLC part ownership and entitlements.
- Update/version migration.
- World and player playtime.

Performance targets:
- Do not claim a resolution/frame target without a measured build.
- Profile Switch 2 memory, chunk streaming, large furniture sets, four-player sessions, underwater scenes, and save loading.
- Use chunked autosave and bounded transaction logs.
- Maintain separate host save and ephemeral session state.
- Validate save corruption and rollback.

## 14. QA acceptance tests

1. Base save opens when Dive/DLC is absent.
2. Each update/DLC gate is enforced by content and software version.
3. A 2027-announced part never appears as available in product code.
4. Host and visitor permissions cannot overwrite host inventory or quest state.
5. World edits remain after host/visitor disconnect and rejoin.
6. One visitor companion does not duplicate or escape save ownership.
7. Habitat score and creature migration are deterministic and visible.
8. Terrain, furniture, and support rules reject invalid placements.
9. Crop/weather/request timers survive save reload and time-zone changes.
10. Four-player mode stays in memory/thermal budgets.
11. Building UI has no motion/touch-only reliance and retains text contrast.
12. DLC materials and content remain tied to entitlements and do not leak to a new base save.

## 15. Phased implementation prompts

### Phase 1 — World and save
“Create a Switch 2-targeted cozy-restoration world prototype with a host-owned save, chunk streaming, terrain editing, inventory, original transforming helper, and base/free-update/DLC manifests. Do not use franchise characters or exact species.”

### Phase 2 — Habitat and residents
“Implement environment scoring, growth, resident requests, original wildlife/friendship, learned world verbs, and transparent habitat requirements. Add deterministic test worlds for a desolate, restored, water, and future DLC environment.”

### Phase 3 — Building and economy
“Implement block/terrain operations, furniture, support/collision, crafting, seeds/crops, weather timers, and an original material/reward economy with entitlement-safe DLC bonuses.”

### Phase 4 — Multiplayer
“Add a 1-host/1–3-visitor session with permission tiers, companion state, reconnect, inventory handoff, save rollback, and measured Switch 2 memory/thermal/frame profiles.”

### Phase 5 — Update/DLC content
“Implement Dive and underwater town support as separate base/free-update/paid-content phases. Add version 3.0.0 and story gates for decoration content and create announced-only placeholders for the future 2027 town.”

### Phase 6 — Launch QA
“Create save migration, entitlement, permission, restoration, habitat, crop timer, weather, multiplayer, accessibility, and performance test suites. Reject any unsupported claim of Switch 1 or PC availability.”
