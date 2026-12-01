# Game Off 2026 - JAM Release 0.1.8

- Version: 0.1.8-proto
- Updated: 2026-12-01
- Status: complete playable JAM release
- Current sprint: 4 - final polish, QA, and delivery

## Objective

Deliver a complete, coherent point-and-click horror experience for the Game Off 2026 jam.

The prototype now validates the complete game loop, not only the initial SHIFT foundation.

## Playable content

### Rooms

- Lobby
- Hallway
- Bedroom
- Library
- Basement
- Forest

### Main interactions

- key-based door progression
- reality switching and conditional visibility
- Bedroom wardrobe, monster, Lantern, and computer flow
- Library Worn Book / Floppy Disk / secret shelf sequence
- Basement evidence, Valve Handle, pressure release, steam, and denial manifestation
- Forest depth advance and final black-room state
- Revelation Letter and Memory-dependent ending
- ending summary, expanded credits/community page and restart loop
- audio Settings in the Main Menu

## Player inputs

- Left click: interact / use / collect / transition
- Right click: examine
- SHIFT or HUD button: change reality in supported rooms
- Continue / Community / Restart controls in the Story Overlay
- F / HUD button to toggle the Lantern in the Basement

## Ending structure

Memories are optional, hidden progression Flags:

- 0-2 Memories: Bad Ending
- 3-4 Memories: Neutral Ending
- 5 Memories: True Ending

## Complete route

```text
Lobby -> Hallway -> Bedroom / Library -> Basement -> Forest
      -> Letter -> Ending summary -> Credits/Dedication
      -> Project/Community -> Main Menu
```

The Forest cannot return to the Basement. It is the terminal narrative route.

## Final delivery scope

- final WebGL and Windows build validation
- itch.io private-draft and public publication checks
- only critical fixes found during build validation

The full final-sprint plan is in
[MVP-Sprint-4.md](../02-Technical-Design/MVP-Sprint-4.md).

## Definition of prototype done

- all rooms are reachable from the main progression
- no blocking interaction gap remains
- the final letter can be read
- the three ending conditions are reachable through Memory flags
- the ending can return cleanly to the Main Menu
- the build compiles without runtime script errors
