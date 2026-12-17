# Rust: Technical and Assets

> Steam PC requirements reviewed 2026-12-17. Requirements are publisher-provided storefront metadata and may change.

## Windows PC requirements

| Component | Minimum | Recommended |
|---|---|---|
| OS | Windows 11 64-bit | Windows 11 64-bit |
| CPU | AMD Ryzen 5 1400 or Intel Core i5-6600 | AMD Ryzen 7 3700X or Intel Core i7-6700K |
| Memory | 12 GB | 16 GB |
| GPU | AMD Radeon RX 470, NVIDIA GeForce GTX 1060, or Intel Arc A580 | AMD Radeon RX 6600 XT, NVIDIA GeForce RTX 3060, or Intel Arc B580 |
| DirectX | Version 11 | Version 12 |
| Network | Broadband internet | Broadband internet |
| Storage | 45 GB; SSD highly recommended | 45 GB; SSD required |

Steam notes that HDD use may result in longer-than-average load times. These are published requirements, not independent benchmarks.

## macOS requirements

| Component | Minimum | Recommended |
|---|---|---|
| OS | macOS Monterey (12) | macOS Monterey (12) |
| Processor | Apple M1 | Apple M1 Pro/Max/Ultra |
| Memory | 12 GB | 16 GB |
| Graphics | Apple M1 | Apple M1 Pro/Max/Ultra |
| Network | Broadband internet | Broadband internet |
| Storage | 45 GB | 45 GB |

These are Steam's current listed targets as of 2026-12-17; they are not independent performance benchmarks.

## Engine, files, and media

Steam lists Easy Anti-Cheat, a third-party EULA, and 25 supported languages. The developer's mature-content notice says in-game nudity, blood, player-made signs, voice chat, and text chat can be disabled in options. Steam also advertises Workshop support; the store description refers to server-side modding and a community map editor. These are disclosures, not an inventory of supported APIs or file formats.

The Steam listing does not establish the engine or save/config/log paths. Because Rust is a persistent multiplayer sandbox, server configuration and current update state require separate version-specific research. Use the [official Steam screenshot gallery](https://store.steampowered.com/app/252490/Rust/) as a linked reference.

Facepunch's December 2026 engine update states that the company is moving Rust to a new in-house engine. The server build was available on the Steam “new-engine” branch, while the public client branch was not yet deployed and remained planned for later in 2026. The announcement describes Vulkan-only rendering, GPU-driven meshlets and culling, mesh shaders on supported hardware, .NET 11, and NativeAOT. It does not verify public modding APIs, save/config/log locations, or parity for every official server or third-party platform.

Rust also separates retail base access from live optional services. Steam lists in-app purchases and currently offers cosmetic DLC/packs. December 2026 introduced Rust Premium and a Verified Servers option independent of Premium; Verified Servers remain available to inventory owners with at least $15 worth of Rust inventory. These storefront and subscription rules can change and are not part of the core survival requirements.

## Source

- [Rust on Steam](https://store.steampowered.com/app/252490/Rust/) — Windows/macOS requirements, EAC/EULA/language disclosures, content controls, Workshop/server-side modding summary, and screenshot gallery; reviewed 2026-12-17.
- [Rust+ Companion](https://rust.facepunch.com/companion) — official app/web companion features and supported devices; reviewed 2026-12-17.
