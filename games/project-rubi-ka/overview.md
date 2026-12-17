# Project Rubi-Ka — Overview

## Identity

**Project Rubi-Ka (PRK)** is a volunteer-developed server emulator for *Anarchy Online*, a 2001 science-fiction MMORPG originally developed by Funcom. The name also refers to the public PRK game service used to test the emulator. **Confirmed.** [PRK About](https://project-rk.com/pages/about/)

The project began in January 2019. The public team includes Anarchy Online community developers and testers. It does not publish or access Funcom's server source and derives interoperability by studying client/server network traffic and available community knowledge. **Confirmed.**

## Goals and lifecycle

The stated goal is to:

1. Emulate enough of the Anarchy Online protocol and server behavior to preserve play through the original client.
2. Keep the implementation compatible far into the future.
3. Enable alternative third-party servers that differ from the official live service.
4. Use the protocol-compatible foundation for the new Spiritech client and engine.

This is a preservation/interoperability goal, not a claim that PRK can reproduce every Funcom server behavior. **Confirmed, with limitation.**

High-impact milestones include:

- 2019–2023: reverse engineering, core combat, NPC/corpse behavior, data parsing, dynamic missions, and tooling.
- February 2024: migration from 15.5.5-era data toward 18.4; 18.4 improves item/nano support.
- January 2026: three-digit active player base milestone.
- April 2026: 300+ concurrent sessions and multiple play-engine support.
- May 2026: GMI launch; stability and `.mishroll` improvements.
- October–November 2026: Alien Invasion, PvP, GMI updates, Battle Stations, Pandemonium, account-wide ignore, Shadowlevel IP, and Spiritech open beta.

## Compatibility baseline

PRK says the current environment is based on **patch 18.4 with some slight modifications**. The team shifted from 15.5.5 in February 2024 because 18.4's item/nano data better matched the live client binaries and improved the fidelity of item/nano support. This does not mean every 18.4 live feature is implemented or reproduced exactly. **Confirmed.**

The public FAQ labels items, nano crystals, weapons, armor, and mechanics as potentially differing from live. It also warns that features may be incomplete or broken. **Confirmed.**

## Platforms

- Original Anarchy Online-compatible client: preserved as an alternative and compatibility target.
- Spiritech: native Windows, Linux, and macOS/Apple-Silicon distributions; all 64-bit.
- Server host: public game service only; emulator binaries are not public.

No public Windows/Linux/macOS hardware requirements are stated for Spiritech. The official changelog says “modern machines” and 64-bit, but not a processor/GPU/RAM matrix. **Unknown.**

## Business model and governance

PRK is entirely not-for-profit. It currently takes no donations and says it will never profit or add a cash shop. It asks players to test, report bugs, and join community discussions. A fixed roadmap and feature delivery timetable are not public. **Confirmed.**

## Current service expectations

- Bugs range from minor to game-breaking.
- Stability is not guaranteed.
- The database may be wiped without warning.
- Server restarts may occur without warning.
- No live-server support is promised.
- The project will not migrate live character data.

These are explicit limitations, not inferred risks. **Confirmed.**
