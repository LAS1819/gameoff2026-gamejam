# Game Off 2026 - Psychological Horror Prototype

`0.1.7-proto` is a complete playable point-and-click horror prototype created for Game Off 2026.

The player explores a liminal building by switching between the Normal reality and the Other Side, recovering memories, and following the truth behind a father's disappearance. The current prototype includes the full route from the Lobby to the Forest, revelation letter, ending evaluation, and restart loop.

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
  -> Restart to Main Menu
```

The ending depends on the number of optional Memories recovered:

- 0-2 Memories: Bad Ending
- 3-4 Memories: Neutral Ending
- 5 Memories: True Ending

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
- Ending summary, Memory count, and restart loop
- Runtime music and centralized HUD
- Custom retro cursor with system-cursor fallback
- Graphical 9-slice backgrounds for Memory, Revelation Letter, and Ending overlays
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

- [Give feedback or report an issue on GitHub](https://github.com/LAS1819/gameoff2026-gamejam)
- [Zig-Art Studio on itch.io](https://zig-art-studio.itch.io/)
- [Join the Discord](https://discord.gg/QPqk5g3hNf)
- [Join the Telegram channel](https://t.me/zigartstudio)
- [Follow Zig-Art Studio on LinkedIn](https://www.linkedin.com/company/zigart-studio/)
- [Follow Zig-Art Studio on Facebook](https://www.facebook.com/ZigArtStudio)
- [Follow Zig-Art Studio on YouTube](https://www.youtube.com/@Zig-ArtStudio)
- [Browse Unity Play](https://play.unity.com/en/user/5e702a17-797d-44a8-9c66-d775818df0b7)

## Credits

- **Development:** Zig-Art Studio - Luxus Zigard, Solo Developer
- **QA Testers:** Karq and Barbsky
- **Created for:** Game Off 2026
- **Engine:** Unity `6000.6.9f1`

**Special Dedication:**

> For my father, 
> we will meet again beyond the Horizon.

## Unity setup

- Unity `6000.6.9f1`
- Universal Render Pipeline
- Unity Input System
- UI Toolkit through `PanelRenderer`

### Open the project

1. Open this repository root with Unity Hub.
2. Use Unity `6000.6.9f1`.
3. Open `Assets/Scenes/Main.unity`.
4. Enter Play Mode.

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

The current `0.1.7-proto` release candidate contains the complete loop, audio foundation, lighting systems, visual foundations, interaction feedback, credits/dedication, and the Main Menu / Intro flow. Remaining work is delivery-oriented:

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

## License

No project-wide source or asset license has been declared yet. Third-party packages and assets retain their original licenses.
