# Project Rubi-Ka — Technical and Assets

## Emulator architecture

Project Rubi-Ka is an original server emulator written to interoperate with the Anarchy Online client. The team states that it has no Funcom source code and no official server software. Public sources indicate interoperability is reverse-engineered from network traffic and supplemented by community tools/data. **Confirmed.**

No public protocol specification, packet schema, source-code repository, binary, build instructions, or server deployment configuration is available. **Unknown/not public.**

The project parses client RDB/geospatial structures for data/tooling and server logic. It has described custom formats, KDTree spatial structures, NavMesh/pathfinding, RDB mappings, and PRIDE as internal tooling. No proprietary format specification or extracted assets are published here. **Confirmed at high level; implementation details unknown.**

## Compatibility strategy

The server targets client patch 18.4 with slight modifications rather than patch 15.5.5-era data. This improves item/nano support against modern client binaries. Compatibility is modeled at behavior/protocol level, but exact live parity is not guaranteed. **Confirmed.**

The original client remains a supported alternative. Spiritech is a separate fresh engine and client, so it does not imply that original client DLLs or binaries are reused. **Confirmed.**

## Spiritech client

Spiritech is a new client and engine built from scratch. Public claims:

- Windows, Linux, and macOS/Apple-Silicon native distributions
- 64-bit
- Shared code with the PRK server
- Community content API for custom UIs, shaders, models, and similar Lua-addon-like functionality
- No DLL injection
- Scalable UI
- Interface screenshot hide
- Mission chosen-reward UI
- Chat font/size/color customization
- Cloud settings sync
- Account-wide bank and inventory/bank search
- Zoomable local map
- Backpack renaming and server-saved preferences/hotbars/macros

Spiritech is open-beta software: bugs, crashes, missing features, and behavioral differences are expected. The original client continues as the supported alternative. **Confirmed.**

The public FAQ says Spiritech might work on live but PRK will not support live issues because it lacks live server code, logs, and protocol details. DLL-based original-client mods such as ao-vk, AONewbie, and ClickSaver-like workflows are extremely unlikely or unsupported. **Confirmed.**

## UI/asset API boundaries

The public project promises a community content API but publishes no public API reference, language/security model, content formats, signing process, sandboxing model, or package format in the reviewed public pages. Asset and script constraints must be treated as **unknown** until official documentation exists. Community UIs are explicitly intended to avoid DLL injection.

## Engine and graphics

No rendering API, engine framework, minimum GPU, or graphics card target is publicly disclosed. Native macOS distribution is Apple-Silicon ARM64. Spiritech assets are a public collage but no proprietary engine source or original game binaries are included. **Unknown.**

## QoL

The November changelog and Spiritech announcement confirm full-screen UI scaling, FPS counter, configurable frame-rate limits, window/HUD snapping, Control Center minibar, inverted mouse look, settings sync, character settings import, inventory/bank/shop search, account-wide bank, server-saved backpack names, zoomable local map, mission reward window, and chat colors/fonts. No keybinding default table or exact UI API is public. **Partial/unknown.**

## Third-party tools

PRK allows shader mods and generally allows damage meters because they do not automate gameplay. It prohibits automation, multibox remote control, gameplay bots, and tools that provide a practical/statistical advantage. Mission rolling tools are permitted (ClickSaver/MishBuddy), while automated speech in public channels is not.

The account/rule policy requires separate account ownership and one player per account, prohibits account sharing, and asks exploit reporters to notify staff. **Confirmed.**

## Data, reset, and hosting

- Emulator software is not publicly available for hosting.
- Public PRK database can reset characters/progress without warning.
- April 2026 also reset game accounts after an API vulnerability.
- Live character data will never be transferred.
- No public deployment guide or server-schema/export format is published.

## Asset provenance

Direct public media is retained under `assets/`, with hashes and original URLs in `assets/manifest.json`. Source-page links and unverified media remain external.
