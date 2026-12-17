# Phantom Blade Zero: Technical Profile and Assets

> Last reviewed: 2026-12-16  
> Evidence status: Official site, Steam product listing, PC requirements announcement, and versioned patch note; platform/build-specific details remain incomplete.

## Disclosed technology

The official site and Steam listing identify Unreal Engine 5. Steam also attributes the presentation to motion-capture technology and martial-arts choreographers; technical implementation details beyond these promotional statements are not established here. [Official site](sources.md#pbz-official), [Steam listing](sources.md#pbz-steam)

An official S-GAME post additionally states that the PC release includes ray tracing and DLSS 4 with Multi Frame Generation. It describes the Pangzhen Township assets as high-precision 3D models based on scans of multiple ancient Chinese towns. These are publisher disclosures and do not establish all implementation details or console parity. [Pangzhen RTX reveal](sources.md#pbz-pangzhen)

## Steam for Windows system requirements

The following are reproduced as specification data from Steam's listing, checked 2026-12-16. Requirements may change and apply to the listed Windows build.

| Component | Minimum | Recommended |
|---|---|---|
| OS | Windows 10/11, 64-bit | Windows 10/11, 64-bit |
| Processor | Intel Core i7-8700K / AMD Ryzen 5 3600 | Intel Core i5-10600K / AMD Ryzen 5 5600X |
| Memory | 16 GB RAM | 16 GB RAM |
| Graphics | NVIDIA GeForce GTX 1660 6 GB / AMD Radeon RX 5500 XT 8 GB | NVIDIA GeForce RTX 3060 Ti 8 GB / AMD Radeon RX 6700 XT 12 GB |
| DirectX | Version 12 | Version 12 |
| Storage | 145 GB available; SSD required | 145 GB available; SSD required |
| Stated target | 1080p / 30 FPS with upscaling enabled | 1440p / 60 FPS with upscaling enabled |

Official S-GAME announcement also lists separate GPU/target recommendations:

| Mode | GPU | Stated target |
|---|---|---|
| Ray tracing recommended | NVIDIA GeForce RTX 5060 8 GB | 1080p / 60 FPS with upscaling |
| Path tracing recommended | NVIDIA GeForce RTX 5080 16 GB | 2160p / 60 FPS with upscaling |

Sources: [Steam listing](sources.md#pbz-steam), [official PC requirements](sources.md#pbz-sys-req).

## Publicly documented files and technical specifications

An official PC patch note gives the Steam local shader-cache path as `PBZ\ProjectPBZ\Saved\Cache` and recommends removing residual third-party mod files when troubleshooting an update. It says shaders recompile on the next launch after cache removal. The notice also warns that some third-party mods may be incompatible and gives the general Steam-library route to Browse Local Files; it does not provide an official modding API or endorse specific mods. This is a public support note, not a complete file map; save/config/log locations and file formats remain unverified. [Patch notes 1.0304629](sources.md#pbz-patch-1-0304629)

The 2026-11-26 patch notice (release time November 28) states a 7 GB download size. It reports reduced video/system memory usage and performance/stutter improvements in selected areas, cutscenes, boss fights, and visual effects. These are dated publisher claims, not independent benchmarks, and the notice does not specify a build number beyond version 1.0304629. [Patch notes 1.0304629](sources.md#pbz-patch-1-0304629)

## Media and rights notes

The official site and Steam listing contain promotional images, trailers, and edition artwork. This library records source links rather than copying these files. Follow each platform's terms and copyright/attribution requirements before reusing any media.

## Open coverage

- Confirm requirements and platform availability on official PlayStation and Epic store pages.
- Continue tracking official patch/build notes, graphics settings, upscaling options, controller/input support, and accessibility details.
- Research official save/config/log guidance and modding policy; do not execute or redistribute unknown files.

## Release/build discrepancies

The official site and patch pages display 29 October 2026 while Steam displays 28 October 2026. The official patch is dated 26 November 2026 and says release time 28 November. These are separate date classes: release date, patch publication date, and patch release time. Do not normalize them without a first-party explanation.
