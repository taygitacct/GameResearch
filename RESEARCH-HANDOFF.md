# Game Research Library - Session Handoff

This file preserves the practical project context, recent decisions, and next research targets so work can resume after this conversation. It is a high-level handoff, not a verbatim transcript or a record of private internal reasoning. The earlier conversation was partly summarized before this handoff was requested, so only the messages and outcomes available in the active context can be represented.

## Project purpose

Build a sourced research library for every unique game in `Games-Research.txt`. The library is intended to inform the planning and development of an original game combining selected design ideas across the catalog. Research should cover gameplay, systems, world, characters, art direction, technical details, public files/assets, and useful links.

The desired material is evidence-based and useful for future design work. Record unknowns rather than guessing; distinguish publisher claims from verified mechanics and analysis; treat commercial expression as reference rather than material to copy.

## Conversation and direction history

1. The user asked for a master research plan, a per-game folder layout, and research across the complete game list.
2. The user emphasized art direction, aesthetics, and prompt-ready descriptions, and required main-character/gameplay images whenever obtainable, initially calling out Phantom Blade Zero.
3. The user asked whether browsed screenshots were being saved. The library uses source links and descriptive notes; browser previews are temporary. No game images have been copied into the workspace.
4. The user asked whether sound was playing. No sound was started.
5. The user requested pauses around browser use and a VS Code reload, then later allowed browser use again. Browser tabs were not closed during the latest pause.
6. The user requested a completion estimate and continuation. The working estimate recorded in the master plan and todos is approximately 48% by research-scope coverage, not by elapsed time.
7. The user paused work to prepare for context/token limits and requested an `AGENTS.md`-style handoff identifying where work stopped and which games need more research.
8. The user then asked for this long-form Markdown export and requested that all work stop afterward.

## Workspace and catalog structure

- Workspace: `C:\Users\etgam\Desktop\AI\Projects\GameResearch`
- This workspace is not a Git repository.
- `Games-Research.txt` contains 33 catalog entries because Enshrouded is listed twice; there are 32 unique game folders after adding World of Warcraft, Anarchy Online, and Project Rubi-Ka.
- Each game folder contains the seven core pages:
  - `README.md`
  - `overview.md`
  - `gameplay-and-systems.md`
  - `world-and-characters.md`
  - `art-direction-and-visual-references.md`
  - `technical-and-assets.md`
  - `sources.md`
- `research-questions.md` is an optional follow-up page, not a required core page.
- `RESEARCH-PLAN.md` is the master research scope and progress record.
- `AGENTS.md` is the concise continuation guide and includes a per-game gap table.
- The shared profile template is at `templates/GAME-PROFILE-TEMPLATE.md`.

## Current progress and validation

- All 29 unique games have profile folders and baseline pages.
- All 29 art pages have prompt-ready content.
- The working estimate remains approximately 48% by scope. This is intentionally rough: the foundational layout exists, but exhaustive biographies, deep systems research, per-principal-character gameplay image mapping, and technical/file research are incomplete.
- A structural and Markdown-link validator previously passed with:
  - 29 game folders
  - 0 missing required core files
  - 0 art pages missing prompt content
  - 0 broken local Markdown links
  - 0 unresolved Markdown heading anchors
- That full validator ran before the most recent GTA V image-reference edits. The `AGENTS.md` game table was separately checked for 29 valid README targets. Re-run the full validator after any future batch of edits.

## Last work completed before the handoff request

### Hogwarts Legacy

- The art page retains one directly inspected Steam gameplay still and now records three directly inspected publisher stills:
  - `screen-01.jpg`: unnamed student facing a large creature in a misty forest
  - `screen-02.jpg`: students in a monumental vaulted stone stair hall
  - `screen-03.jpg`: unnamed student riding a winged mount over coastal terrain
- The page separates media observations from named-character claims, expands its prompt brief, and links the images without copying them.
- `README.md` and `RESEARCH-PLAN.md` were updated to reflect the expanded visual review.
- Accessibility details and principal-cast biographies remain open.

### Palworld

- Pocketpair's official Japanese-first page claims a roster of 200+ Pals. This is retained as a publisher claim, not an independently counted roster.
- Pocketpair's 15 December 2026 v1.1 "Side by Side" announcement was added as a source. It announces a mission to recruit all tower bosses, a new story, 22 Pal skins, new furniture, Extreme difficulty for some bosses, queued item crafting, and bulk switching of base Pals.
- These claims were added to the world/characters, gameplay, sources, README, and master plan.
- Remaining work includes the versioned Pal species register, detailed progression and patch mechanics, and character/Pal imagery mapping.

### GTA V

- Google Images was used only for discovery. A result was followed to the official Rockstar Newswire article, **Original GTAV Artwork: Michael. Franklin. Trevor.**
- Its direct 640x366 composite artwork was inspected in the browser and linked in the art page. It contains named panels for Michael, Franklin, and Trevor.
- The asset is explicitly classified as official promotional art, not gameplay footage. It is not saved locally.
- World/character rows now link to that composite for the three protagonists; sources, README, master plan, and this continuation guide were updated.
- Individual gameplay captures for the three protagonists, supporting-cast images/biographies, mission detail, and GTA Online systems remain open.
- Source links:
  - Newswire: <https://www.rockstargames.com/newswire/article/25o2411819aok8/original-gtav-artwork-michael-franklin-trevor.html>
  - Direct asset: <https://media.rockstargames.com/rockstargames/img/global/news/upload/actual_1368203681.jpg>

## Other recent profile expansions already recorded in the master plan

- **Enshrouded:** ten named survivor/service roles from a community wiki, explicitly marked as secondary and unverified.
- **Zenless Zone Zero:** selected official character snapshots across four factions.
- **GTA VI:** official character summaries, direct Rockstar character-asset links, six region descriptions, and storefront disclosures; no PC release or detailed gameplay systems inferred.
- **Pokémon Champions:** HOME visitor/return limitations, Roster Ranch recruitment, trial/free lineup timing, training, and a dated competitive/regulation boundary.
- **Genshin Impact:** official Mondstadt directory summaries for 26 profiles; not an exhaustive cast or playable roster.
- **Honkai: Star Rail:** official character directory and selected version-specific story/combat context.
- **Monster Hunter Wilds:** official cast, ecosystem, monster, weapon, Focus Mode, and multiplayer references; individual dossiers and character gameplay captures remain open.
- **Delta Force:** official faction framing, eight operator summaries, four named bosses, and operator art; mode availability and a player-count discrepancy remain open.
- **Phantom Blade Zero:** dated patch 1.0304629 notes for selected controls, combat, performance, and a public PC shader-cache path; release-date discrepancy remains unresolved.
- **Where Winds Meet:** cross-play/progression, multiplayer, monetization claims, and disclosed AI features from the current store listing.
- The master plan also records prior research passes for Warframe, Escape from Tarkov, Forza Motorsport 7, Pokémon Pokopia, Pokémon Legends: Z-A, Infinity Nikki, Wuthering Waves, ARK: Survival Ascended, Cyberpunk 2077, Rust, ROB RUN, Once Human, and Forza Horizon 6.

## Current game-by-game gaps

All 29 game profiles remain in progress. This table is a concise index; consult each linked README and `RESEARCH-PLAN.md` for detailed source context.

| Game | Highest-value remaining work |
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
| [GTA V](games/gta-5/README.md) | Add supporting-cast biographies, mission and Online system detail, and individual gameplay captures for Michael, Franklin, and Trevor; official promotional trio art is linked. |
| [GTA VI](games/gta-6/README.md) | Establish PC/technical facts when official; deepen gameplay evidence without inferring unreleased systems. |
| [Hogwarts Legacy](games/hogwarts-legacy/README.md) | Find authoritative accessibility information and expand principal-cast bios/image mapping. |
| [Honkai: Star Rail](games/honkai-star-rail/README.md) | Detail combat rules and crew biographies; map gameplay images and verify PC/Android requirements. |
| [Infinity Nikki](games/infinity-nikki/README.md) | Detail ability rules and co-op limits; expand cast imagery. |
| [Monster Hunter Wilds](games/monster-hunter-wilds/README.md) | Develop individual character/monster dossiers and verified gameplay captures for named cast. |
| [Neverness to Everness](games/neverness-to-everness/README.md) | Expand combat/acquisition systems and map gameplay images to identified characters. |
| [Once Human](games/once-human/README.md) | Document scenario resets and improve character/creature visual coverage. |
| [Palworld](games/palworld/README.md) | Build a versioned Pal species register, verify detailed progression and patch mechanics, and map representative character/Pal imagery. |
| [Phantom Blade Zero](games/phantom-blade-zero/README.md) | Expand mechanics and cast/image mapping; retain the unresolved release-date discrepancy. |
| [Pokemon Champions](games/pokemon-champions/README.md) | Date the eligible roster/regulations and distinguish trainer-avatar visuals from named characters. |
| [Pokemon Legends: Z-A](games/pokemon-legends-z-a/README.md) | Add individual cast biographies and numeric performance targets from accessible primary sources. |
| [Pokemon Pokopia](games/pokemon-pokopia/README.md) | Detail habitat/progression systems and technical requirements. |
| [ROB RUN](games/rob-run/README.md) | Verify server rules and factions. |
| [Rust](games/rust/README.md) | Expand server rules, crafting, and raid systems. |
| [Warframe](games/warframe/README.md) | Verify current PC requirements from an accessible first-party source; expand current systems without bypassing storefront gates. |
| [Where Winds Meet](games/where-winds-meet/README.md) | Add sourced character biographies and platform parity. |
| [Wuthering Waves](games/wuthering-waves/README.md) | Detail Echo rules and expand character/image mapping. |
| [Zenless Zone Zero](games/zenless-zone-zero/README.md) | Continue the selected character sample and expand system/cast coverage. |

## Research and media rules

- Prefer official publisher/developer sources and cite claims close to where they appear.
- Record publication/update dates, access date, platform/build, and source type when available.
- Label marketing copy as a publisher claim; do not turn promotional wording into confirmed mechanics.
- Use Google Images as a discovery surface only. Verify each useful item at its original source.
- Clearly distinguish gameplay screenshots, promotional artwork, portrait/profile art, trailers, and fan-made images.
- Never infer character identity from appearance alone when the source does not identify it.
- Media currently remains as external links and observations. Do not copy commercial game art into this workspace unless the source clearly permits it or the user later authorizes a lawful specific use.
- Do not bypass age gates, anti-bot controls, DRM, or other access controls. Prior Steam age-gate and HTTP 403 observations are recorded as limitations rather than bypassed.
- Keep original prompt briefs at the level of broad attributes such as palette, lighting, composition, materials, mood, setting, and motion; exclude direct replicas of protected elements.

## Date and source-state note

The current time supplied in the conversation is 2026-12-16 23:54 (-04:00), while many existing profile pages and the master plan carry a 2026-12-17 review date. Preserve the existing dates as recorded until their provenance can be reconciled; do not silently backdate or forward-date older research. The latest GTA V Newswire visual inspection is recorded as 2026-12-16.

## Work after this handoff was created

- GTA V's official protagonist collage was added to the existing profile as named promotional character art, with the original Steam gameplay screenshot still classified separately.
- The official Zenless Zone Zero Hugie Hermond profile was inspected on 2026-12-16. A concise reporter profile, her relationship to Munie, English voice credit, and official profile-art reference were added. This remains a selected character entry, not an exhaustive cast catalog.
- The official Pokémon Champions homepage was inspected and a 1212×803 battle screenshot plus male/female trainer-avatar assets were linked. The screenshot is distinct from trainer portraits and from the previously linked battle-gallery image.
- The official Honkai: Star Rail character directory was visually checked. Its selected current profile was Aeon Aha, consistent with the previously documented snapshot; no Honkai files were changed in this check.
- That selected HSR profile was then added to the relevant pages: Aha is identified by the directory as an Aeon, the English voice credit is Amber Lee Connors, and the profile portrait is described as promotional art rather than gameplay. No image was copied locally.

## Current stop point

The user explicitly asked to stop and preserve a handoff. No further research should be done until the user explicitly resumes. The library remains in progress at the approximately 48% scope estimate; this is not a completion claim.

## Open browser pages at handoff

The following pages were visible in the latest shared browser context:

- Hogwarts Legacy publisher image `screen-03.jpg`
- CAPCOM Monster Hunter Wilds monster gallery
- Genshin Impact Mondstadt character directory
- Honkai: Star Rail character directory
- Zenless Zone Zero character page for Hugie Hermond
- Google Images results for GTA V protagonist artwork
- Rockstar direct GTA V protagonist artwork image
- Pokémon Champions official battle screenshot

The Honkai: Star Rail character page was also visually inspected and remained open. Browser pages were not closed, no cookie/consent controls were accepted, and no images were downloaded.

## Resume guidance

When the user resumes work, start from this file and [AGENTS.md](AGENTS.md), check the target game's current README and sources first, and continue the remaining research gaps without assuming any profile is complete. Re-run the catalog and Markdown-link validator after a coherent batch of edits. No additional tools, software, paid access, or accounts were identified as necessary for the current public-source research plan.
