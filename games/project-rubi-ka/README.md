# Project Rubi-Ka

> Research status: Sourced baseline — first-party public research
> Last reviewed: 2026-12-17
> Source-list category: MMORPG
> Coverage: Official Project Rubi-Ka pages, dispatches, patch/changelog, and public Spiritech launch media; live server internals and private protocol data remain inaccessible.

## Research index

- [Overview](overview.md)
- [Gameplay and systems](gameplay-and-systems.md)
- [World and characters](world-and-characters.md)
- [Technical and assets](technical-and-assets.md)
- [Art direction and visual references](art-direction-and-visual-references.md)
- [Sources](sources.md)
- [Implementation dossier](prompts.md)

## Summary

Project Rubi-Ka is a volunteer-run, non-profit server-emulator project for the classic science-fiction MMORPG *Anarchy Online*. Its stated end goal is a server implementation compatible with the Anarchy Online client that could preserve playability beyond official live-server availability and could support different third-party server configurations. The project has publicly documented a patch-18.4-based compatibility target with modifications, progressive support for core and expansion systems, and substantial uncertainty in exact live-equivalent behavior.

The public project is not a released emulator SDK: as of the latest official FAQ, the emulator is not available for public hosting, and no fixed roadmap or public timeline is promised. The live Project Rubi-Ka service is explicitly unstable, reset-prone, and incomplete. Its current public additions include GMI, `.mishroll`, Battle Stations, Alien Invasion, Pandemonium, account-wide ignore, Shadowlevel IP, and the 64-bit native Spiritech client.

## Confirmed public facts

- **Base compatibility:** 18.4 with slight modifications. Prior 15.5-era compatibility was replaced in 2024 in favor of newer item/nano data and binaries.
- **Emulation method:** Packet-traffic observation and original emulator code; no Funcom source code or official server software.
- **Platform:** Spiritech has native Windows, Linux, and macOS/Apple-Silicon 64-bit builds and shared server/client code.
- **Scale:** January 2026 reached a three-digit active player base; April crossed 300 concurrent active characters; November's Spiritech announcement cited a 465 peak.
- **Business model:** No cash shop and no donations now; project says it will never profit or add a cash shop.
- **Host policy:** No public emulator-host release at present and no publicly downloadable emulator host.
- **Server policy:** Database resets are possible without warning; April 2026 also reset game accounts after an API security incident.

## Design observations

The transferable pattern is compatibility-driven systems engineering: define a server-authoritative rules engine, version it against a specific client/database baseline, and add project-specific systems behind a reviewable data and policy layer. PRK's priorities demonstrate staged multiplayer operation: preserve original-client compatibility, improve stability before feature expansion, and expose QoL through in-game commands/UI rather than bypassing or injecting into the client.

Spiritech shows a separate implementation pattern: separating protocol compatibility, native renderer, UI framework, and API/script content can support modern platforms without changing server semantics. Its addon API without DLL injection is a promising extension boundary, but protocol and server implementation details are not publicly specified.

## Status and gaps

- **Confirmed:** server/emulator goals, 18.4 baseline, high-level supported and unsupported feature groups, resets, player counts, GMI, mission and stability work, Spiritech feature set, public platform policy, third-party-tool rules, and no-cash/no-donation policy.
- **Open:** exact packet protocol, server schema, complete item/nano databases, exact 18.4 compatibility delta, complete expansion support matrix, all class and implant rules, complete mission generation data, and public server binaries.
- **Limitations:** PRK itself says bugs, missing features, unstable servers, item/nano differences, live-support absence, and restarts can occur. Expansion support is partial and prioritization can change.
- **Next review:** follow official changelog and Discord announcements only as current updates, and update if the public emulator host or protocol documentation becomes available.
