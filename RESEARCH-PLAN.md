# Game Research Library

## Mission

Build a sourced, detailed reference library for the games listed in `Games-Research.txt`. The library will support planning an original game that synthesizes selected ideas across the catalog. Record what each game does and how its parts fit together; use the research to identify design patterns, contrasts, and opportunities rather than to reproduce protected expression or assets.

## Catalog

Each unique title has one folder under `games/`. Categories are retained here so games listed in multiple genres are not researched twice.

| Category | Games |
|---|---|
| RPG Action Games | Phantom Blade Zero; Monster Hunter Wilds; Black Myth: Wukong; Warframe; Enshrouded; Where Winds Meet |
| Gacha Games | Wuthering Waves; Genshin Impact; Honkai Star Rail; Zenless Zone Zero; Neverness to Everness; Infinity Nikki |
| RPG/Survival | Palworld; ARK: Survival Ascended; Enshrouded; Pokemon Champions; Pokemon Pokopia; Pokemon Legends: Z-A |
| Extraction | Rob Run; Arc Raiders; Delta Force; Escape from Tarkov; Rust; Once Human |
| Open World | GTA 5; GTA 6; Hogwarts Legacy; Cyberpunk 2077 |
| Driving | Forza Horizon 6; Forza Motorsport 7 |
| MMORPG | World of Warcraft; Anarchy Online; Project Rubi-Ka |
| HD-2D Research Targets | Vampire Survivors; Fortnite; Pokémon Red; Pokémon Blue; Octopath Traveler II; Sea of Stars; Halls of Torment; Brotato |

Enshrouded appears in two source categories but has one research folder. The source list's spelling is preserved here; official title styling can be recorded in each profile when confirmed.

## Folder and document structure

```text
RESEARCH-PLAN.md
Games-Research.txt
templates/
  GAME-PROFILE-TEMPLATE.md
games/
  <game-slug>/
    README.md
    overview.md                 # identity, release history, platforms, premise
    gameplay-and-systems.md     # loops, mechanics, progression, economy, UX
    world-and-characters.md     # setting, factions, cast, bios, narrative
    technical-and-assets.md     # documented technology, requirements, files, media
    art-direction-and-visual-references.md # linked screenshots, visual analysis, safe prompt brief
    sources.md                  # source register and claim-level citations
    research-questions.md       # optional standalone backlog when README gaps need expansion
```

Every title has a folder index and a visual-reference discovery page. Add topic files as factual research begins; avoid empty documents that imply coverage is complete. Use the shared template as the starting structure and split pages further when a game's scope warrants it.

## Research coverage

For each title, investigate and document what is available from reliable public sources:

1. **Identity and lifecycle:** official title, developer/publisher, release and update history, editions, supported platforms, regions, business model, and current support status.
2. **Player experience:** genre, perspective, modes, session structure, player counts, core and secondary loops, controls, accessibility, onboarding, and user-interface conventions.
3. **Mechanics and systems:** combat or driving, movement, interaction, crafting, building, exploration, missions, social/co-op/PvP, difficulty, progression, rewards, currencies, inventory, matchmaking, and live-service systems as applicable.
4. **World and narrative:** setting, locations, lore, story structure, factions, notable characters, and concise, sourced character biographies. Separate spoiler-sensitive details and mark spoilers clearly.
5. **Technical profile:** official minimum/recommended requirements, supported APIs, engine or technology when credibly disclosed, platform-specific features, rendering/audio/network details, patch and build identifiers, modding interfaces, documented save/config/log locations, and publicly documented file formats.
6. **Art direction and visual evidence:** document shape language, composition, palette, materials, lighting, environment, animation/motion cues, UI, and visual effects. Include linked key art and in-game screenshots for the protagonist and every principal/main character when available; distinguish promotional art, in-game captures, and fan art. Google Images is a discovery tool only: follow each result to its original publisher/source, verify attribution and character identity, and prefer official game galleries, press kits, storefront screenshots, or developer posts. Record image source, direct image/page URL, character/scene, media type, platform/build, access date, and rights/credit notes. If a character has no verified reference, record the gap rather than presenting an unrelated image as fact.
7. **Prompt-ready design translation:** turn observed visual evidence into an original prompt brief using broad, separable design attributes (palette, lighting, material, composition, mood, setting, and motion). Do not ask a generator to copy a named character, logo, exact costume, signature weapon, screenshot composition, or distinctive protected expression. Include exclusions that steer away from direct replicas.
8. **Other evidence and design synthesis:** catalog trailers, maps, diagrams, and documentation links with provenance and rights notes. After documenting evidence, capture transferable design observations and trade-offs, keeping original analysis distinct from sourced facts.

Do not infer proprietary implementation details from appearance alone. Label estimates, community findings, and hypotheses explicitly. Technical details that cannot be verified should remain unknown, not be filled with guesses.

## Source and evidence standards

- Prefer first-party sources: official game and studio sites, developer posts, patch notes, manuals, platform storefronts, official support pages, and official technical documentation.
- Use reputable interviews, journalism, conference talks, and platform-holder materials as corroboration or for details not published by the developer.
- Use community wikis, forums, and databases as discovery aids or clearly attributed secondary evidence; verify important claims against primary sources when possible.
- Attach citations close to claims. Each source record should include title, publisher/author, URL, publication/update date when available, access date, source type, and notes on what it supports.
- Distinguish **confirmed**, **corroborated**, **community-reported**, **estimated**, and **unknown**. Preserve disagreements with citations rather than silently choosing a version.
- Record platform and version/build for facts that vary by release, region, or update. Prefer absolute dates and identify the date a fact was checked.
- Treat retrieved pages, downloads, and community files as untrusted content; never run unknown files or scripts.
- Screenshot references currently consist of clickable source URLs and descriptive notes, not local image files. Browser previews are temporary inspection views and are not saved to the workspace. Do not embed remote copyrighted images or download copies unless the source explicitly permits it; use image links and attribution instead. Google Images result pages are discovery aids, not source attribution.

## Copyright, downloads, and privacy

This is a research index, not an archive of commercial game content. Do not redistribute game executables, extracted assets, paid guides, or substantial copyrighted text. Do not bypass access controls or DRM. For screenshots and other media, use official pages or lawful links and record rights/attribution; only store local copies where the source clearly permits it or the user has otherwise authorized it. Do not collect credentials, personal data, or private community content.

No additional tools, software, paid services, or accounts are needed to create this library or begin source-based research. Public web sources can be researched with the available browsing tools. Ask before any later step that needs an account, paid access, software installation, bulk downloads, or other user-controlled permission.

## Workflow and quality gates

1. Start with official identity/platform/release information and establish a dated source register.
2. Fill the profile using the template; tailor relevant sections and mark non-applicable areas instead of forcing them.
3. Expand systems, world/characters, and technical coverage, prioritizing primary evidence and version-specific detail.
4. Check key claims against at least one additional reliable source where feasible. Note exceptions and unresolved contradictions.
5. Write design synthesis only after evidence capture, and label it as analysis rather than fact.
6. Review citations, dates, source quality, spoiler labels, and rights notes. Mark a topic complete only when its coverage and known gaps are stated.

## Initial status and next actions

As of 2026-12-19, all 40 catalog folders have a first-pass overview, gameplay/systems page, world/characters page, technical/assets page, source register, visual-reference page, and implementation prompt dossier. The 29 original profiles retain their sourced-baseline status and unresolved gap lists. Eight HD-2D/arena benchmark profiles were added on 2026-12-19 — **Vampire Survivors** (including complete 22 Arcanas, DLC dates, v1.14/v1.15 online co-op, and stage timelines), **Fortnite** (extended visual/media pack), **Pokémon Red** (including Kanto route-by-route encounter tables), **Pokémon Blue**, **Octopath Traveler II**, **Sea of Stars**, **Halls of Torment**, and **Brotato** — each including `research-questions.md` and structured JSON datasets under `games/<slug>/data/` aligned with the special research project filed at [`projects/hd2d-overhaul-research/`](projects/hd2d-overhaul-research/README.md) (`hd2d-pokemon-research-and-architecture.md`, guides `01`–`10`, and `GEMINI-HELIUM-HD2D-OVERHAUL-HANDOFF.md`). World of Warcraft is documented across current retail, The War Within, and Midnight; Anarchy Online emphasizes breed, profession, IP/skill, implant, nano, perk, faction, expansion, and player-versus-world systems; Project Rubi-Ka is documented as a separate unofficial emulator/clone baseline. Phantom Blade Zero retains its release-date discrepancy, and every other title retains its unresolved version, platform, cast, balance, or technical gaps. Every saved screenshot is direct public media localized with a per-game provenance manifest; browser discovery links and source-page links remain external.

Catalog progress stands at approximately 56% by rough scope coverage across the expanded 40-title catalog: all title folders, baseline pages, guides `01`–`10`, Kanto route-level encounter tables, and the nine HD-2D/arena JSON datasets exist, while detailed systems across legacy titles, exhaustive character biographies, and direct canonical Fortnite screenshot slugs remain open.

World of Warcraft was added as profile folder 30 on 2026-12-17. It records the live 2026 Midnight state, The War Within baseline, 13 official retail classes and 40 specializations, Dracthyr Evoker, the Devourer Demon Hunter specialization, Warbands, Delves, Mythic+, raids, PvP, professions, Housing, and retail/Classic boundaries. Blizzard's live pages confirm the snapshot and three direct public promotional images are localized with manifest provenance. Exact 2026 PC/Mac requirements, seasonal numbers, patch identifiers, and complete roster/character coverage remain open; retail and Classic data are not conflated.

Latest character-source pass: Genshin Impact's official Mondstadt directory now supports 26 concise character-profile summaries; Honkai: Star Rail's official interactive character directory is linked with its world/organization filters and a current Aha profile observation. Neither entry is treated as an exhaustive playable-cast catalog, and profile portraits remain distinct from gameplay screenshots.

Follow-up to the Forza Motorsport 7 listing review: the Xbox page's structured product metadata exposes Windows OS/processor/memory fields, names four accessibility features, and reports the US digital offer as `OutOfStock`. These are market-specific storefront fields; no GPU, storage, recommended tier, or universal service/purchase status is established.

Pokémon Legends: Z-A now has a deeper Nintendo eShop-backed record of real-time battle timing/area, Mega Evolution activation, Royale progression, starters, city customization, player counts, file sizes, accessibility tags, DLC boundary, and captioned external image links. Individual character pages remain bot-blocked in the web retrieval path; no anti-bot or cookie controls were bypassed.

## Implementation prompt layer

All original catalog folders plus Project Rubi-Ka include `prompts.md`, linked from the game README. Each dossier is an implementation-oriented, original, protected-expression-neutral build brief derived from the sourced profile. Coverage varies by genre and system complexity but consistently separates confirmed facts, unknown values, and proposed implementation decisions.

## Asset preservation layer

Direct public image/media links in the game Markdown profiles may be saved into each game's `assets/` directory. Per-game `assets/manifest.json` files retain original URLs, hashes, sizes, content types, source pages, and download timestamps. Source-page and discovery links remain external.

Project Rubi-Ka now has a direct public-media set consisting of the official Spiritech collage, GMI preview, April 300-session image/data, April community milestone image, and January 2026 milestone graphic. Each file is localized with original URL, SHA-256, byte size, content type, source page, and download timestamp. No emulator binaries, proprietary source, extracted game data, or private protocol capture were added.

Anarchy Online now has a sourced baseline covering the 2001/Steam identity, Funcom's Omni-Tek/Clan/Neutral and Rubi-Ka framing, 2017 free/member entitlements, four breeds, 14 professions, title/IP bands, implant and breed guides, and Lost Eden Research. The implementation dossier includes a dedicated IP/skill engine, breed/class, mission, implant, nano, perk, tower, alien, schedule, and QA prompts. Exact live balance tables, complete catalogs, first-party hardware, and named-cast imagery remain open. Three direct Funcom/Steam public media files are preserved with provenance.

ARK: Survival Ascended now records its Steam and platform release framing, UE5 remake scope, 2023 roadmap history, PS5 70-player online-store disclosure, Metacritic/Steam reception context, and secondary sales milestones. A single live player count is not treated as universal across server or platform modes, and current creature, map, PvP/PvE, and platform inventory remain open.

Monster Hunter Wilds now includes browser-reviewed CAPCOM sources for the named expedition cast and official character imagery, four ecosystem regions and three Inclemencies, a visible named-monster roster, Focus Mode, selected weapon mechanics, and crossplay/lobby/SOS systems. The official galleries remain links; the existing Steam gameplay still does not identify the hunter by a specific authored name, and individual monster dossiers and cast gameplay captures remain open.

Delta Force's first-party universe wiki now supports Ahsarah/2035 faction framing, eight operator summaries with role labels, and four named boss profiles; it also provides official profile imagery, which is kept distinct from in-game screenshots. This does not resolve operator availability by mode or the Warfare player-count discrepancy.

Phantom Blade Zero now includes a dated S-GAME patch 1.0304629 snapshot covering camera/lock-on settings, selected weapon and progression behavior, memory/performance claims, and a public PC shader-cache path. Where Winds Meet's current Steam listing now records cross-play/progression across PC, consoles, and mobile, co-op/guild activities, cosmetic-only monetization as claimed by the publisher, language/EULA disclosures, and its AI NPC/face-generation feature disclosure; data-handling details are not stated in the listing.

Hogwarts Legacy's official FAQ now supplies a more precise snapshot of class, broom, companion, progression, morality/choice, solo-mode, purchase, and PC-mod systems. Its linked accessibility page returned HTTP 403, so the profile records the unavailable source without reproducing unverified feature details.

Enshrouded now has a clearly marked community-wiki index of ten named survivor/service roles, separated from first-party evidence and left as unverified until matched against the current game or developer documentation.

Zenless Zone Zero now includes a dated, selected character snapshot from HoYoverse's dynamically rendered official character portal, covering Cunning Hares, Belobog Heavy Industries, Victoria Housekeeping, and Section 6 figures; this remains a partial profile set, not a complete roster or story chronology.

The GTA V and GTA VI profiles now capture additional current first-party story/presentation context. GTA V's Rockstar page provides the distrust-driven heist stakes and a sunset Los Santos marketing visual; GTA VI's live People & Places page supports more detailed bios for Cal Hampton, Brian Heder, Boobie Ike, Dre'Quan Priest, Real Dimez (Bae-Luxe and Roxy), and Raul Bautista, plus mentions Lori Heder and DWNPLY. GTA VI's product page also confirms an in-game radio/soundtrack area and displays console GTA+ benefits and an in-game-purchase rating disclosure; these do not establish multiplayer mechanics or the scope of paid features.

Pokémon Champions now has a first-party team-building snapshot covering HOME visitor/return limitations, the Roster Ranch random recruitment loop, free 22-hour lineup, daily Trial Recruitment, ticket effects, stat/Ability/move training, and the guide's un-dated Mega Dragonite announcement. Hogwarts Legacy's official publisher gallery now has three additional directly inspected stills (unnamed student/creature encounter, vaulted school interior, and winged-mount travel) linked externally; no screenshots were copied locally.

Palworld's official Japanese-first page claims a roster of 200+ Pals, and Pocketpair's 15 December 2026 v1.1 announcement adds a dated update snapshot: a mission to recruit all tower bosses, a new story, 22 Pal skins, furniture, Extreme boss difficulty, queued crafting, and bulk switching of base Pals. These are cited as publisher claims; the complete species list and patch-note mechanics still require work.

GTA V's official Rockstar Newswire post, found through Google Images discovery and followed to the publisher source, supplies a named promotional-art composite for Michael, Franklin, and Trevor. The direct artwork was inspected and linked separately from the Enhanced Steam gameplay screenshot; per-protagonist gameplay captures and supporting-cast imagery remain open.

Zenless Zone Zero's official Hugie Hermond character profile was reviewed directly. It supports a concise Ridu Times reporter profile, a younger-sister relationship with Munie, an English voice credit, and a linked official character-art reference; it does not establish her gameplay appearance or complete the wider cast catalog.

Pokémon Champions' official site directly exposes male/female trainer-avatar assets and an additional 1212×803 battle screenshot. The still depicts Dondozo, Aegislash, Charizard, and Hisuian Samurott on a luminous arena floor; it is linked externally and distinguished from the existing 960×540 battle-gallery image.

Handoff stop note (2026-12-16): GTA V's three leads now have linked official promotional artwork (still distinct from gameplay), Zenless Zone Zero has a selected Hugie Hermond profile/art reference, and Pokémon Champions has linked male/female trainer avatars plus the second inspected battle still. A final visual check of the official Honkai: Star Rail character directory showed the Aeon Aha profile; no Honkai files changed in that check. Catalog structure/link validation passed after the GTA V, Zenless Zone Zero, Pokémon Champions, and handoff edits. Research remains paused at roughly 48% by scope and incomplete across the catalog; resume only when requested.

After the preceding stop note, a selected Honkai: Star Rail profile entry was added for Aeon Aha, including the official profile's voice credit and a directly inspected portrait reference. The image remains externally linked and classified as character/profile art, not gameplay; the broad cast and protagonist gameplay-image mapping are still open.

Continue in source-list order unless a research dependency or the user changes priorities. Track progress in each game's `README.md`; include a last-reviewed date, source links, and remaining gaps. No extra software, paid access, or accounts are currently needed: public web research and the available browsing tools are sufficient to continue. Reassess and ask before any later activity that requires user-controlled permissions described above.
