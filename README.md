# Trailers

## Original project

- Original repository: https://github.com/damienhaynes/Trailers
- Original author(s): Damien Haynes (ltfearme) and contributors
- Licence: GNU General Public License v3.0 (see LICENSE).
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Trailers plugin for MediaPortal 1.39 (x86 + x64), built against OnlineVideos

Ported to **MediaPortal 1.39** and built for **x86 and x64**. The plugin assembly
is AnyCPU, so the same DLL runs in both clients.

## Installation

Ready-made package: `dist/Trailers-v1.3.5.127.mpe1` - install it from MediaPortal Configuration via
*Extensions -> File -> Install package*.

Do not use the online catalogue tile for this plugin: it still offers the old
upstream build, which is not MediaPortal 1.39 compatible.

## Building

Requirements: Visual Studio Build Tools (MSBuild) and a MediaPortal 1.39
installation (use the x64 program folder for the 64-bit client, the x86
installation path for the 32-bit client).

```
msbuild Trailers/Trailers.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU ^
  /p:MediaPortalInstallPath="C:\Program Files\Team MediaPortal\MediaPortal\"
```

## Status

* builds against MediaPortal 1.39 (Release) with 0 errors
* loads in both the x86 and the x64 MediaPortal 1.39 test client
* package validated structurally and installed headless via MpeCore

Origin and licence: see `NOTICE.md`.
