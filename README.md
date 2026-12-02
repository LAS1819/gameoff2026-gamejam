# Silent Feel

[![Latest release](https://img.shields.io/github/v/release/LAS1819/gameoff2026-gamejam?include_prereleases&label=release)](https://github.com/LAS1819/gameoff2026-gamejam/releases)
[![Unity](https://img.shields.io/badge/Unity-6000.6.9f1-000000?logo=unity&logoColor=white)](https://unity.com/releases/editor/whats-new/6000.6.9)
[![Platforms](https://img.shields.io/badge/platforms-WebGL%20%7C%20Windows-blue)](#play)
[![Status](https://img.shields.io/badge/status-playable%20prototype-yellow)](#current-scope)
[![License](https://img.shields.io/badge/license-not%20declared-lightgrey)](#license)

**A psychological horror point-and-click prototype for Game Off 2026.**

`0.1.9-proto` is the complete playable point-and-click horror JAM release created for Game Off 2026.

The player explores a liminal building created from personal memory, switching between the Normal reality and the Other Side, recovering memories, and following the truth behind a father's disappearance. The building has no fixed real-world identity and may feel at times like a hotel, a residence, a hospital or a place that has never existed. The current prototype includes the full route from the Lobby to the Forest, revelation letter, ending evaluation, and restart loop.

The protagonist begins a final journey through memory and liminal reality for one last chance to face the truth, find his father and complete the farewell that remained unfinished.

## Table of contents

- [Play](#play)
- [Playable loop](#playable-loop)
- [Prototype highlights](#prototype-highlights)
- [Controls](#controls)
- [Content notice](#content-notice)
- [Technology](#technology)
- [Unity setup](#unity-setup)
- [Repository structure](#repository-structure)
- [Documentation](#documentation)
- [Current scope](#current-scope)
- [Community and feedback](#community-and-feedback)
- [Credits](#credits)
- [Contributing and feedback](#contributing-and-feedback)
- [License](#license)

## Play

- [Latest GitHub release](https://github.com/LAS1819/gameoff2026-gamejam/releases)
- [Silent Feel on itch.io](https://zig-art-studio.itch.io/alumbra-project)

The current release candidate targets desktop browsers through WebGL and includes a Windows x64 build for download.

## Playable loop

```text
Main Menu
  -> Introduction
  -> Lobby
  -> Hallway
  -> Bedroom / Library
  -> Basement
  -> Forest
  -> Revelation Letter
  -> Ending
  -> Credits and Dedication
  -> Project and Community
  -> Restart to Main Menu
```

The ending depends on the number of optional Memories recovered:

- 0-2 Memories: Bad Ending
- 3-4 Memories: Neutral Ending
- 5 Memories: True Ending

## Release snapshot (`0.1.9-proto`)

- Complete playable route from Main Menu to Ending/Credits/Restart
- Memory system with 3 ending outcomes (Bad, Neutral, True)
- Reality switching (Normal / Other Side) in supported Rooms
- Forest depth progression with final reveal sequence
- Updated runtime audio routing (music, ambience, world loops)
- Retro Main Menu Settings for General, Music, SFX and Ambience volumes
- Expanded Credits flow with dedication and Project/Community page
- Finalized public-facing copy and delivery checklists for release

## Prototype highlights

- Fixed-camera point-and-click exploration
- Left click to interact, use, collect, or transition
- Right click to examine without changing game state
- Input System support for mouse and keyboard
- Reality switching between Normal and the Other Side
- Persistent Room and interaction Flags
- Bedroom computer and Floppy Disk progression
- Library secret-shelf and Basement access flow
- Basement pressure, steam, and denial manifestation sequence
- Four-layer Forest depth progression
- Revelation letter and reusable Story Overlay
- Ending summary, Memory count, expanded Credits/Dedication and Project/Community pages
- Retro Main Menu Settings with persistent volume preferences
- Runtime music and centralized HUD
- Custom retro cursor with system-cursor fallback
- Graphical 9-slice backgrounds for Memory, Revelation Letter, and Ending overlays
- Expanded final overlay flow: Summary, Credits/Dedication and Project/Community
- Settings modal with persistent audio volume preferences
- Global Room/Reality lighting plus Lantern gating in Basement
- Local Sprite Lights for HORIZON, Bedroom ceiling and Forest ambulance lights
- Forest depth 1-6 with progressive lights and a final no-light table scene

## Controls

| Input | Action |
| --- | --- |
| Left click | Interact, use an item, collect, or transition |
| Right click | Examine |
| SHIFT / HUD button | Switch reality in supported rooms |
| F / HUD lantern button | Turn the flashlight on or off in the Basement |
| Escape / Enter / Space | Advance or close the current story overlay |
| Restart game | Reset runtime progress and return to the Main Menu |

## Content notice

Psychological horror, themes of disappearance and death, dark environments,
tense visual effects, and some disturbing imagery.

## Technology

- Unity `6000.6.9f1` and Universal Render Pipeline (URP)
- C#
- Visual Studio Code
- Unity Input System
- UI Toolkit
- Aseprite
- Sonic Pi
- Audacity
- Microsoft 365
- Git and GitHub

## Community and feedback

Silent Feel is a public Game Off 2026 prototype. Feedback, ideas, QA reports, and community support help shape Zig-Art Studio's next work:

- [Give feedback or report an issue on GitHub](https://github.com/LAS1819/gameoff2026-gamejam/issues)
- [Zig-Art Studio on itch.io](https://zig-art-studio.itch.io/)
- [Join the Discord](https://discord.gg/QPqk5g3hNf)
- [Join the Telegram channel](https://t.me/zigartstudio)
- [Follow Zig-Art Studio on LinkedIn](https://www.linkedin.com/company/zigart-studio/)
- [Follow Zig-Art Studio on Facebook](https://www.facebook.com/ZigArtStudio)
- [Follow Zig-Art Studio on YouTube](https://www.youtube.com/@Zig-ArtStudio)
- [Browse Unity Play](https://play.unity.com/en/user/5e702a17-797d-44a8-9c66-d775818df0b7)

## Unity setup

- Unity `6000.6.9f1`
- Universal Render Pipeline
- Unity Input System
- UI Toolkit through `PanelRenderer`

### Open the project

1. Clone the repository.
2. Open the repository root with Unity Hub.
3. Use Unity `6000.6.9f1`.
4. Open `Assets/Scenes/Main.unity`.
5. Enter Play Mode.

The prototype is contained in a single gameplay scene for the current vertical slice.

## Repository structure

```text
Assets/             Runtime scripts, scenes, visuals, audio, UI, and project content
Docs/               Game design, technical design, sprint records, and changelog
Packages/           Unity package configuration
ProjectSettings/    Unity project settings
```

## Documentation

Start with:

- [Documentation index](Docs/README.md)
- [Game Design Document](Docs/01-Game-Design/Game-GDD.md)
- [Current MVP overview](Docs/01-Game-Design/MVP-Overview.md)
- [Puzzle flow](Docs/01-Game-Design/Gameplay/Puzzle-Flow.md)
- [MVP specification](Docs/02-Technical-Design/MVP-SPECIFICATION.md)
- [Sprint 3 closeout](Docs/02-Technical-Design/MVP-Sprint-3.md)
- [Sprint 4 final polish and delivery](Docs/02-Technical-Design/MVP-Sprint-4.md)
- [Changelog](Docs/03-Production/CHANGELOG.md)
- [WebGL and Windows build guide](Docs/03-Production/BUILD-0.1.1-PROTO-WEBGL-WINDOWS.md)
- [itch.io delivery guide](Docs/03-Production/ITCH-IO-DELIVERY-0.1.1-PROTO.md)

Room-specific references:

- [Forest game design](Docs/01-Game-Design/Gameplay/Rooms/GD-Room-Forest.md)
- [Forest technical design](Docs/02-Technical-Design/Gameplay/Rooms/TD-Room-Forest.md)

## Current scope

This is a game jam prototype, not a final release.

The current `0.1.9-proto` JAM release contains the complete loop, final overlay backgrounds, centralized feedback timing, audio foundation, Settings, cursor, lighting systems, interaction feedback, expanded credits/dedication, and the Main Menu / Intro flow. Remaining work is delivery-oriented:

- final release build validation
- private itch.io page testing before public submission
- public GitHub / itch.io metadata verification
- final artifact checks for WebGL and Windows

## Code health

Runtime scripts currently follow the project Unity C# guidelines:

- Input System only
- explicit null handling
- no null-propagation operators
- no deprecated `FindObjectOfType` / `FindObjectsOfType` usage
- configuration/data reuse preferred over room-specific duplication

## Public repository note

This repository is public for the Game Off 2026 jam. It may contain work-in-progress assets, prototype copy, design notes, and historical sprint documents. Those artifacts are intentional and help document the development of the vertical slice.

## Credits

- **Development:** Zig-Art Studio - Luxus Zigard (Solo Developer)
- **QA Testers:** Karq and Barbsky
- **Created for:** Game Off 2026
- **Engine:** Unity `6000.6.9f1`

**Special Dedication:**

> For my father,
> we will meet again beyond the Horizon.

## Contributing and feedback

- Use [GitHub Issues](https://github.com/LAS1819/gameoff2026-gamejam/issues) for bugs, feedback, and questions.
- Keep reports reproducible: include platform, build version, steps, expected result, and actual result.
- For implementation suggestions, start with an issue so scope and compatibility can be discussed before a pull request.
- Community channels and direct studio links are listed in [Community and feedback](#community-and-feedback).

## License

### Source Code

This repository's source code is licensed under:

GNU General Public License v3.0 (GPL-3.0)

### Assets and Documentation

The following are licensed separately under
Creative Commons Attribution-NonCommercial 4.0:

- Narrative
- Story content
- Documentation
- Artwork
- Audio
- Characters
- World design
- Room designs

Commercial reuse is not permitted without explicit author permission.

Copyright © 2026 Zig-Art Studio
