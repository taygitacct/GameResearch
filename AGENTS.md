# Research Continuation Guide

## Mission

Continue the sourced research library described in [RESEARCH-PLAN.md](RESEARCH-PLAN.md), using [Games-Research.txt](Games-Research.txt) as the catalog source. The goal is to create evidence-based profiles that can inform an original game design, not to reproduce protected characters, settings, art, or other game expression.

## Current handoff

- The catalog contains 40 unique game/clone profiles (updated 2026-12-19 with HD-2D/arena research targets: [Vampire Survivors](games/vampire-survivors/README.md), [Fortnite](games/fortnite/README.md), [Pokémon Red](games/pokemon-red/README.md), [Pokémon Blue](games/pokemon-blue/README.md), [Octopath Traveler II](games/octopath-traveler-ii/README.md), [Sea of Stars](games/sea-of-stars/README.md), [Halls of Torment](games/halls-of-torment/README.md), and [Brotato](games/brotato/README.md)). Enshrouded appears in two source categories but has one profile folder.
- New MMORPG profiles: [World of Warcraft](games/world-of-warcraft/README.md), [Anarchy Online](games/anarchy-online/README.md), and [Project Rubi-Ka](games/project-rubi-ka/README.md).
- Every game folder has the seven core profile pages: `README.md`, `overview.md`, `gameplay-and-systems.md`, `world-and-characters.md`, `art-direction-and-visual-references.md`, `technical-and-assets.md`, and `sources.md`.
- All 40 visual-reference pages have prompt-ready content and implementation dossiers. The 8 HD-2D/arena benchmark profiles also include `research-questions.md` and `data/*.json` structured research datasets, supported by the special research project filed under [projects/hd2d-overhaul-research/](projects/hd2d-overhaul-research/README.md) (guides `01`–`10`, master blueprint, and Gemini-Helium handoff guide). The profile pages remain sourced baselines, not completed dossiers.
- Run structural validation across 40 game folders, including 8 required pages: README, overview, gameplay/systems, world/characters, art, technical, sources, and prompts.
- Scope progress was estimated at approximately 56% in the master plan after adding all 8 HD-2D/arena benchmark profiles and guides `01`–`10`. This is a rough coverage estimate, not time elapsed; do not present it as a precise measurement.
- Direct public media discovered in Markdown may be preserved in each game's `assets/` directory. Every localized asset has a `manifest.json` record containing its original URL and provenance. Source-page links and unverified media remain external.
- Do not mark the catalog complete: detailed systems, complete biographies, per-character gameplay-image mapping, and technical/file research are incomplete across the catalog.

## Where work last stopped

1. Hogwarts Legacy's art page was updated with three directly inspected publisher stills (forest creature encounter, vaulted interior, and winged-mount travel); the existing Steam image was retained. Its README and the master plan were updated.
2. Palworld's official page claim of 200+ Pals and Pocketpair's v1.1 update announcement were added to its world/character, gameplay, sources, and README pages, and to the master plan. Complete species coverage and detailed patch-note mechanics remain open.
3. Structural and Markdown-link validation was run after those edits and passed.
4. Forza Motorsport 7's official Microsoft Store listing and art-reference page were inspected. The listing gives product/mode/platform details, but no verified gameplay screenshot gallery was found; do not treat cover art as gameplay. No further Forza edits were made in that pass.
5. Genshin Impact's dynamic Version 7.3 page was explored, but no additional profile edit resulted.
6. GTA V's Rockstar Newswire artwork was found through Google Images and verified at its original publisher source. The named Michael/Franklin/Trevor composite was directly inspected and added as promotional character art, distinct from the existing gameplay screenshot; individual gameplay captures remain open.
7. The official Zenless Zone Zero Hugie Hermond profile was inspected. Her concise reporter role, relationship to Munie, English voice credit, and profile-art reference were added; the complete Agent and story-cast map remains open.
8. The official Pokémon Champions homepage added linked male/female trainer-avatar assets and a second battle still. The screenshot is classified separately from trainer imagery; no local images were saved.
9. The official Honkai: Star Rail character directory was visually checked and showed the Aeon Aha profile. This confirmed the already documented selected snapshot; no Honkai profile files were changed in that check.
10. The selected HSR entry was then added to its world/character, art, source, and README pages: Aeon Aha, a short official bio, English voice credit, and a directly inspected profile-art observation. No local image was saved.

## Current stop point

The user explicitly requested a handoff and to stop further work. The research is paused, not complete. Do not continue game research or alter browser pages until the user explicitly resumes. The latest full validation after GTA V, Zenless Zone Zero, Pokémon Champions, and handoff edits passed: 29 folders, all core pages and prompts present, and no broken local Markdown links or anchors.

The shared browser pages were left open and untouched. No sound was started.

## Working standards

- Prefer current first-party sources; use secondary sources only when clearly labeled and useful.
- Keep claims near citations. Record publisher, source type, date/version, access date, and what the source supports.
- Separate confirmed facts, marketing claims, analysis, community reports, and unknowns. Do not infer identity or technical implementation from appearance.
- Tag platform-, region-, edition-, and version-specific facts. Preserve unresolved conflicts.
- Google Images is discovery only. Follow results to the original source; verify attribution, character identity, and whether media is gameplay, promotional art, or fan work.
- Link lawful reference media rather than copying it locally. Do not bypass access controls or age gates.
- Keep prompt briefs original and based on broad visual properties; exclude named characters, logos, exact costumes, signature weapons, and screenshot replicas.
- Update the relevant game README and [RESEARCH-PLAN.md](RESEARCH-PLAN.md) when research changes. Re-run the structural/link check after a batch of edits.

## Games still needing research

All 29 profiles remain marked in progress. The most useful next work is the gap list below; keep each finding in its game's pages and update its README status.

| Game profile | Remaining high-value work |
|---|---|
| [ARC Raiders](games/arc-raiders/README.md) | Verify extraction rules and raid outcomes; map Raiders/NPCs to official images. |
| [ARK: Survival Ascended](games/ark-survival-ascended/README.md) | Detail survival rules, creature/map inventory, platform parity, and version-specific systems. |
| [Black Myth: Wukong](games/black-myth-wukong/README.md) | Add encounter/combat rules, cast biographies, and verified character imagery. |
| [Cyberpunk 2077](games/cyberpunk-2077/README.md) | Expand the cast and detailed systems; keep base game, Phantom Liberty, and updates version-tagged. |
| [Delta Force](games/delta-force/README.md) | Resolve mode-specific operator availability and the Warfare player-count discrepancy; add current roster detail. |
| [Enshrouded](games/enshrouded/README.md) | Verify survivor/NPC roles against primary sources or gameplay; document survival tuning and platform parity. |
| [Escape from Tarkov](games/escape-from-tarkov/README.md) | Detail raid rules, factions, progression, and documented local files. |
| [Forza Horizon 6](games/forza-horizon-6/README.md) | Expand handling/economy systems and platform parity. |
| [Forza Motorsport 7](games/forza-motorsport-7/README.md) | Verify career/progression and online-service status; seek an official gameplay gallery and complete PC requirements. |
| [Genshin Impact](games/genshin-impact/README.md) | Expand regional/story biographies and combat mechanics; map Traveler gameplay images and verify hardware requirements. |
| [GTA V](games/gta-5/README.md) | Add supporting-cast biographies, mission and Online system detail, and individual gameplay captures for Michael, Franklin, and Trevor; official promotional trio art is now linked. |
| [GTA VI](games/gta-6/README.md) | Establish PC/technical facts when official; deepen gameplay evidence without inferring unreleased systems. |
| [Hogwarts Legacy](games/hogwarts-legacy/README.md) | Find authoritative accessibility information and expand principal-cast bios/image mapping. |
| [Honkai: Star Rail](games/honkai-star-rail/README.md) | Detail combat rules and crew biographies; map gameplay images and verify PC/Android requirements. |
| [Infinity Nikki](games/infinity-nikki/README.md) | Detail ability rules and co-op limits; expand cast imagery. |
| [Monster Hunter Wilds](games/monster-hunter-wilds/README.md) | Develop individual character/monster dossiers and verified gameplay captures for named cast. |
| [Neverness to Everness](games/neverness-to-everness/README.md) | Expand combat/acquisition systems and map gameplay images to identified characters. |
| [Once Human](games/once-human/README.md) | Document scenario resets and improve character/creature visual coverage. |
| [Palworld](games/palworld/README.md) | Build a versioned Pal species register, verify detailed progression and patch mechanics, and map representative character/Pal imagery. |
| [Phantom Blade Zero](games/phantom-blade-zero/README.md) | Expand mechanics and cast/image mapping; retain the unresolved release-date discrepancy. |
| [Pokemon Champions](games/pokemon-champions/README.md) | Date the eligible roster/regulations and expand species/system coverage; official trainer-avatar assets and two battle stills are now linked. |
| [Pokemon Legends: Z-A](games/pokemon-legends-z-a/README.md) | Add individual cast biographies and numeric performance targets from accessible primary sources. |
| [Pokemon Pokopia](games/pokemon-pokopia/README.md) | Detail habitat/progression systems and technical requirements. |
| [ROB RUN](games/rob-run/README.md) | Verify server rules and factions. |
| [Rust](games/rust/README.md) | Expand server rules, crafting, and raid systems. |
| [Warframe](games/warframe/README.md) | Verify current PC requirements from an accessible first-party source; expand current systems without bypassing storefront gates. |
| [Where Winds Meet](games/where-winds-meet/README.md) | Add sourced character biographies and platform parity. |
| [Wuthering Waves](games/wuthering-waves/README.md) | Detail Echo rules and expand character/image mapping. |
| [Zenless Zone Zero](games/zenless-zone-zero/README.md) | Continue the selected character sample and expand system/cast coverage. |

## Resume procedure

1. Continue with the next high-value gap in the table or follow the source-list order in `Games-Research.txt`.
2. Check the target game's existing README and source register before adding research.
3. Record only verified findings; leave inaccessible or unverified details explicitly open.
4. Update the game's README and the master plan, then rerun the catalog structure/link validation after edits.
