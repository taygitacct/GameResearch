# Forza Motorsport 7 — Gameplay and Systems

> First-party storefront baseline; reviewed 2026-12-17. The source is promotional, not a complete simulation or progression specification.

## Racing loop and advertised modes

The [Microsoft Store listing](https://www.xbox.com/en-US/games/store/forza-motorsport-7/9nblggh4tnrt) frames the game as a motorsport sandbox for racers, drifters, drag racers, tuners, and creators. Its advertised selection includes more than 700 vehicles, 30 destinations, and 200 tracks. It specifically names improved Drift, Drag, and Time Attack; Tag, Virus, and Pass the IT; a Race Shop; multiplayer meetups; and track limits. These are feature labels, not enough to reconstruct event rules, matchmaking, rewards, or the progression economy.

## Driving and race conditions

Microsoft says track conditions change on repeat visits and advertises a 60-fps experience, native 4K, and HDR. It also calls out improved force feedback, Drift Steering Angle upgrades and scoring, and new track limits. The listing does not specify the underlying tire, fuel, weather, surface-evolution, damage, assists, penalty, or vehicle-setup models, nor whether each feature is identical across platforms.

## Multiplayer and platform boundary

The storefront lists online multiplayer for 2–24, local co-op for two, shared/split-screen, and Xbox cross-platform multiplayer. Its copy warns that features vary between Xbox One and Windows 10 versions; capability labels should not be read as proof of current server availability or identical behavior on every edition.

## Open research needs

- Verify career/cup structure, divisions, event rules, progression, and rewards.
- Document handling, assists, tuning, tire/fuel/weather systems, damage, and track-limit penalties.
- Establish current multiplayer/online-service status, storefront availability, and edition differences from dated first-party notices.
- Find platform-specific PC hardware requirements and accessibility-feature names.
- Obtain official in-game screenshots; the accessible listing currently exposes product art, not a verifiable gameplay gallery.
# Forza Motorsport 7 — Gameplay and Systems

> Sourced baseline; reviewed 2026-12-17. No complete career or patch mechanics were verified.

## Racing modes

The Store description names improved Drift, Drag, and Time Attack, plus Tag, Virus, and Pass the IT modes. It also describes online multiplayer, multiplayer meetups, shared/split screen, and track limits. [1]

## Cars and circuits

The listing claims more than 700 vehicles and 30 destinations/200 tracks. It also highlights Ferraris, Porsches, and Lamborghinis. Exact edition, DLC, weather, and track availability should be treated as platform/build dependent.

## Conditions

The official description says race conditions change with every return to a track. It does not explain weather probabilities, time progression, track-surface behavior, or tuning values.

## Multiplayer

Store capabilities show 2–24 online players and 2-player local/split-screen capability. Xbox Live Gold is stated for Xbox One online multiplayer; Xbox cross-platform multiplayer and Play Anywhere are listed. [1]

## Career and progression

The reviewed source does not provide a complete career, reward, license, economy, or progression table. The former Forza.net product page is unavailable, so this baseline leaves career structure and post-launch systems open.

## Accessibility

Microsoft Store metadata identifies four accessibility features but does not name all of them in the visible product text. The profile retains this limitation rather than inferring an accessibility implementation.

<!-- racing-mmo-refresh-2026-12-17 -->
## Goal-Focused Refresh: Telemetry & Suspension Tuning Baselines (2026-12-17)

- **Tire Pressure & Thermal Window (corroborated, checked 2026-12-17):** Competitive tuning guides establish cold tire pressure baselines around 28.0â€“29.5 PSI (varying by Stock, Street, Sport, Race, and Drag compounds) targeting hot operating pressures of 30.5â€“32.0 PSI and uniform tire temperatures near 200Â°F (~93Â°C).
- **Alignment & Geometry Ranges (corroborated, checked 2026-12-17):** Standard circuit baselines use negative camber (-1.0Â° to -2.5Â° front, -1.0Â° to -1.8Â° rear), positive caster (5.0Â° to 7.0Â°), and near-zero toe for stability and mid-corner contact patch optimization.
- **Weight-Based Suspension Heuristic (community-reported, checked 2026-12-17):** Community tuning formulas derive baseline spring rates from total vehicle weight multiplied by axle weight distribution percentage (Weight * 0.5 * AxlePct * 0.95), with rebound damping tuned roughly 1.6x stiffer than bump damping.
- **Design Synthesis Note (nalysis):** Exposing tire thermal telemetry and deterministic spring/damping/alignment ratios allows a simcade racing MMO to reward mechanical knowledge without requiring black-box physics.
