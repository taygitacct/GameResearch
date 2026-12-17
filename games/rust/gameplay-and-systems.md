# Rust — Gameplay and Systems

> First-party/storefront baseline; reviewed 2026-12-17. Update and server behavior are version-specific.

## Core survival loop

The Steam description starts the survivor with minimal equipment and identifies heat/cold, thirst, starvation, wildlife, factions, and other survivors as threats. The loop includes scavenging, shelter/base building, crafting, exploration of settlements/monuments, farming, and player conflict. Base systems include a research tech tree, electricity, and automation. Exact survival thresholds and server settings vary and need separate documentation.

## Multiplayer and server ecology

Steam identifies online PvP, co-op, MMO, and cross-platform features, plus the Steam Workshop. It says players may cooperate, form alliances, trade, or raid other bases; community map-editor support and server-side modding are advertised. These features do not determine server caps, wipe cadence, or console/platform parity.

## Live updates and companion tools

Rust+ is an official companion app/web app. Facepunch lists server-status/map views, teammate coordination/chat, event and vending-machine information, and remote control of in-game Smart Switches/Smart Alarms; IFTTT integration is also described. A December 2026 Facepunch devblog records a year of dated additions including buildable boats/deep-sea exploration, an apartment complex and clan system, player-maintained monuments, animal husbandry, and workbench/blueprint changes. Keep this as a dated update record, not a timeless feature list.

## December 2026 balance and engine changes

“Skin Deep” (3 December 2026) reshuffled every tech tree, created side branches that loop into main branches, and rebalanced item grouping for alternative playstyles. It added permanent tattoos made by another player at a tattoo chair, with visual fading from radiation and removal at wipe. The update introduced Rust Premium, an optional monthly/6-month/annual Steam-billed subscription with themed inventory drops and temporary perks. Perks include Verified Servers access and official-server priority queue.

The Facepunch post states that Rust is moving to a new in-house engine. A server build was available on Steam's “new-engine” branch in December 2026, with a public client branch planned before year-end. The new server is reported by Facepunch to be substantially faster in testing. It uses GPU-driven meshlets, bindless textures, culling, mesh shaders and Vulkan for rendering, plus .NET 11/NativeAOT for code. Because these are announced implementation details and a staged branch, they are not evidence that every client/server build or platform uses the engine or the same feature set.

## Research needs

- Map survival needs, crafting tiers, blueprints/tech tree, building privileges, and decay.
- Distinguish vanilla, modded, community, and official server behavior.
- Document PvP/raiding and seasonal wipe/economy rules.
- Verify current platform, requirements, anti-cheat, accessibility, and file locations.
