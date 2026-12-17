# Pokémon Champions — Implementation Dossier

## Purpose and evidence boundary

This is an original game-implementation dossier derived from the researched official battle, roster, ranking, and platform baselines. It does **not** copy Pokémon, trainer artwork, logos, names, move lists, abilities, species silhouettes, or the Pokémon Battle presentation. Use no recognizable franchise identity. The source title is cross-platform battle software for Switch/Switch 2 and compatible mobile devices, with cross-play, three core battle modes, rank/season competition, VP, and regulated recruitment/training. Current eligible rosters, VP prices, rank thresholds, season rewards, exact ticket costs, and regional rule variations remain live-service unknowns and must be treated as data-table inputs.

## 1. Guardrails

- Create fictional elemental creatures, Ability systems, and move effects with independent names and silhouettes.
- Build a **Ruleset snapshot** object: platform, region, regulation ID, season start/end, roster hash, format, item restrictions, rank/VP rules, and source data timestamp.
- Never hard-code a static “complete” roster or imply that one season's eligible entities persist in later seasons.
- Present player-facing rules and availability by season; keep deprecated values readable but disabled.
- Preserve cross-platform intent, but do not claim PC support or fixed mobile/Switch feature parity.
- Avoid protected names in code, UI, assets, analytics events, logs, and generated prompts.
- Make economy values server-authoritative when multiplayer is enabled. Victory Points must not be directly purchasable unless a separately sourced design revision says so.
- Keep random recruitment, free refresh cadence, trials, and permanent recruit access behind configurable policies.
- For every legal acquisition or transfer, distinguish permanent ownership, trial ownership, visitor status, and cross-service restrictions.

## 2. Original art and UI style

Design an original modern esports creature-battle arena: clean geometry, readable 10-second tactical states, restrained spectacle, and strong team-color separation. Recommended palette: deep graphite neutral field, one bright primary team color, one contrasting secondary team color, and white/near-black text. Creature designs should use separate body plans, proportions, and silhouette families.

UI requirements:
- 16:9 and mobile portrait-safe battle shells.
- Persistent HP, guard, status, clock, initiative, move-charge, and team slots.
- Non-color-only team, status, and target indicators.
- Distinct move, training, recruitment, and ranked-result panels.
- Arena HUD must remain readable during camera or creature motion.
- Include text alternatives and scalable key labels.

## 3. Theme and competitive entities

Theme: a professional “Elemental Exhibition” or “Confluence Circuit” that showcases compact, high-skill creature matches. The theme should support a stadium, practices, rankings, and recruitment rather than a story campaign.

Create original combat entities from independent archetypes:
- Brutes: close-range pressure and guard.
- Skirmishers: hit-and-run with gap control.
- Controllers: zones, hazards, forced movement.
- Anchors: durable team support.
- Specialists: uncommon high-skill mechanics.

Every entity stores elemental affinities, role tags, passive traits, active abilities, stat budget, legal moves, animation sets, unlock state, and season eligibility. No exact franchise species or protected trait combinations may be copied.

## 4. Itemization and roster systems

Represent permanent recruited entities, visitor entities, and trial entities separately. Roster Ranch-style recruitment can present a refreshable random lineup:
- Free lineup refresh configured by a live policy, never assumed to be 22 hours.
- Daily trial token optional and configurable.
- Trial cannot train or persist outside its match window.
- Quick-access coupons reduce wait time.
- Permanent-pass tickets bypass VP for a defined recruit.
- Training consumes VP or ticket substitutes and can modify AP/DP/special stats, passives, and moves.
- Store all mutation results in a versioned entity-build object.

Items:
- Recruitment voucher
- Training voucher
- Team cosmetic token
- Arena music unlock
- Match cosmetic/gesture
- Season participation reward

## 5. Gameplay loop

1. Start from a hub showing current regulation and season.
2. Recruit or receive visitor/trial entities.
3. Build one or more team templates for single/double team formats.
4. Use practice or casual battle to verify legality.
5. Enter Ranked, Casual, or Private matchmaking.
6. Resolve turn/team mechanics and return rewards.
7. Spend progression currency on recruitment/training.
8. Validate the team against the active regulation before each match.

## 6. Mechanics and progression

Prototype a deterministic rules engine. Define turn order, initiative, move priority, range/area, charge time, guard break, status expiry, substitution, team size, and Mega-like transformation as modular optional features rather than core assumptions. If an evolved/transformation mode is enabled, require a separate meter or bond event, a clear activation state, fixed match duration, and server-visible start/end rules.

Progression:
- Season rank derived from match result and a configurable skill estimator.
- Rank bands and thresholds are remote data.
- VP earned by ranked/out-of-ranked actions only through configured rules.
- VP has no direct cash purchase in the baseline.
- Season reward snapshot is locked at season completion.
- Roster and training records persist per account, while visitors/trials follow separate retention rules.

## 7. Multiplayer and competition

Implement authoritative or rollback/lockstep networking appropriate to platform. Offline action validation must not create legal-state divergence. Ranked matchmaking uses region and skill bucket, with narrow-to-wide search, disconnect handling, and season resets. Casual and private battle use relaxed matchmaking and shareable lobby codes. For mobile, profile switch and account linking must not depend on a storefront account unless verified.

Season and regulation policy:
- `/competition.snapshot` fetches the active regulation.
- Game client rejects entities and moves unavailable in that snapshot.
- Rules changes require backward-compatible save migration.
- Ranked season finalization, reward grants, and VP recalculation must be idempotent.

## 8. Naming

Use consistent terms: entity, trainer, team, regulation, rank, season, visitor, trial, recruit, VP, and training. Avoid familiar franchise words and exact protected move/ability names. Auto-generated names must pass cultural, trademark, length, and profanity checks. Use one canon spelling per locale and keep IDs stable.

## 9. Controls, camera, and audio

Controls:
- Mobile: virtual directional pad or direct target drag, confirmed action button, two-handed optional, scalable UI.
- Switch: controller mapping, remappable face buttons where possible, no rapid-button-only requirements.
- Disable one-stick/rapid press assumptions unless explicitly validated.

Camera:
- Fixed isometric or elevated three-quarter competitive camera.
- Target and aim indicators remain in screen.
- Spectator and replay cameras rotate around the arena but never hide team states.

Audio:
- Event-based team cues, ability cues, status cues, and match countdown.
- Customizable battle music selection.
- Captions for important audio cues and no information that is communicated only by color or sound.

## 10. Physics, combat feedback, and environment

Use lightweight physical collision, hit radius, projectile path, area duration, knockback, and guard state. Physics must be deterministic across network clients. Keep movement/aim readable rather than purely realistic. Arena floor should communicate targets, safe zones, and hazards with icons plus color.

## 11. Lighting, atmosphere, and weather

Default to a modern stadium interior: neutral key light, reflected team colors, moderate bloom, and no excessive lens flare. Use material response that distinguishes creature, floor, barriers, and spectators. Create multiple arena skins with no gameplay-affecting visual occlusion. Optional weather or arena hazards must be explicitly legal rules and use an accessible icon.

## 12. Persistence and performance

Persist account profile, settings, cosmetic ownership, entity builds, currencies, recruitment state, trial state, visitor bindings, season rank, VP, reward ledger, and pending server operations.

Targets should be set per platform and validated rather than invented:
- Mobile battery, memory, and thermal budgets.
- Switch/Switch 2 30/60 fps policy if hardware-specific measurement is available.
- Battle-state desync error budget.
- P95 lobby join and P95 match restoration targets.
- Download and account-data size budgets.

Use content-addressed rule and asset bundles so a retired regulation remains auditable. Rotate logs and never store account credentials in game save data.

## 13. QA acceptance tests

1. Rule snapshot changes season roster and rejects illegal entities.
2. Trial recruitment never grants permanent ownership or training.
3. Free refresh, wait reduction, and permanent ticket flows follow server policy.
4. VP cannot be purchased directly in the baseline and cannot be duplicated.
5. Visitor entity cannot transfer out of Champions-like scope.
6. Training is isolated to the entity/build and cannot corrupt another entity.
7. Ranked and season rewards are assigned once.
8. Match reconnect restores exact position, initiative, timers, HP, statuses, and meter.
9. Cross-platform lobby prevents control, camera, and text incompatibilities.
10. Player can complete recruitment, team building, and one match without rapid presses.
11. Rules, status, target, and team identity remain readable on mobile portrait and Switch TV modes.
12. All remote economy/rules updates are versioned and show stale-data warnings.

## 14. Phased implementation prompts

### Phase 1 — Rules and data
“Create a platform-neutral entity battle rules engine with a versioned regulation snapshot. Include fictional entity, move, ability, status, team-format, rank, season, recruitment, training, and trial schemas. Add validation and JSON fixtures for a match, retired roster, and active roster. Do not use protected franchise names or exact designs.”

### Phase 2 — Combat prototype
“Implement a local deterministic 1v1 and 2v2 creature battle prototype with initiative, move timing, range, status, guard, substitution, and a clear HUD. Provide an original arena and 12 fictional entities across distinct archetypes. Add replay recording and state export.”

### Phase 3 — Roster and economy
“Implement Roster Registry, random lineup refresh, daily trial recruitment, permanent recruitment ticket, VP spending, and training modifiers. Make all rates, refresh durations, and VP values data-driven and server-authoritative. Persist separate permanent, visitor, and trial states.”

### Phase 4 — Ranked competition
“Add skill matchmaking, Casual and Private battles, Ranked seasons, regulation snapshots, season rewards, reconnect, and disconnect penalties. Build idempotent reward/VP ledgers and end-of-season reconciliation. Expose only non-sensitive match telemetry.”

### Phase 5 — Platform and accessibility
“Build Switch and mobile input profiles, lobby flow, cross-platform account linking, text scaling, remapping, no-rapid-button practice, and camera comfort settings. Profile memory, thermal, battery, frame, and reconnect behavior on each target.”

### Phase 6 — QA and live update
“Create automated legality, save-migration, economy, and season-cutover tests. Add rollback-safe live-rule bundles and a signed audit report. Validate that every player-facing rule identifies platform, region, season, and regulation date.”
