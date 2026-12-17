# World of Warcraft — Technical and Assets

## Platform state

| Platform | Status |
|---|---|
| Windows PC | confirmed retail and Classic client via Battle.net |
| macOS | confirmed Battle.net platform support, but exact current silicon/Intel requirements need direct support verification |
| Xbox / PlayStation | no confirmed native official WoW client in this snapshot |
| Mobile | companion or remote services are not equivalent to a native WoW client |

The official homepage directs players to Battle.net and Blizzard's launchers. Platform capability must remain separate from release-era store availability and from account-region restrictions.

## Requirements

Official Battle.net and Blizzard support pages remain the authoritative requirement source. **As of this snapshot, exact 2026 minimum/recommended CPU, GPU, RAM, storage, and bandwidth values could not be reconstructed without risking stale or invented fields.** Therefore:

- Do not present old TWW-era Steam or support numbers as guaranteed current numbers.
- For implementation planning, use configurable targets rather than fixed hardware tiers.
- Verify the live requirements from the Battle.net support page before a production or QA baseline.
- SSD, broadband, DX11/DX12-era APIs, and desktop GPU tiers should remain unknown or testable targets until explicitly sourced.

Authoritative links:

- [World of Warcraft support](https://us.battle.net/support/en/)
- [World of Warcraft homepage](https://worldofwarcraft.blizzard.com/en-us/)
- [Midnight](https://worldofwarcraft.blizzard.com/en-us/midnight)

## Engine and file details

Blizzard has not established a complete public engine/file-format dossier for this profile snapshot. Keep the following unknown:

- proprietary engine build identifier
- current shader format and cache location
- exact AddOn API and Lua runtime version
- proprietary MPQ/casC archive version
- official save/config/log paths
- exact network packet protocol
- anti-cheat implementation

Use public AddOn APIs and official patch information only. Do not inspect, extract, or distribute proprietary binaries or assets.

## Content and patch handling

- Retail and Classic use distinct build channels.
- An expansion package supersedes or adds content, but hotfixes can change balance between content versions.
- Season, raid, PvP, Myhic+, Delve, and Profession values should be stored as versioned data.
- Housing and Warband data must separate local character state from account/realm state.

## Asset policy

- Official direct assets are limited to promotional/class media and are stored under `assets/`.
- Per-asset manifest entries preserve URL, SHA-256, byte count, content type, source Markdown, and download timestamp.
- Source-page links and unverified media remain external.
- No proprietary game data or extracted texture/material/animation files are stored.
