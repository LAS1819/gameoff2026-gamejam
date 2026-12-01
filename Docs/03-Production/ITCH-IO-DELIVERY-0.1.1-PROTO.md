# itch.io Release Guide - `0.1.9-proto`

> Guía de entrega activa para Sprint 4. Probar primero en draft privado y
> verificar copy, créditos finales, metadatos y enlaces antes de publicar.

This guide prepares the itch.io page for the `0.1.9-proto` JAM release build.
It is the public-facing source of truth for page copy, controls, credits, and
release checklist before submission.

## Release details

- **Title:** Silent Feel
- **Subtitle:** A psychological point-and-click horror prototype
- **Version:** `0.1.9-proto`
- **Developer:** Zig-Art Studio
- **Jam:** Game Off 2026
- **Theme:** SHIFT
- **Genres:** Horror, Adventure, Point-and-Click
- **Tags:** psychological horror, pixel art, point-and-click, mystery, narrative, 16-bit inspired
- **Platforms:** WebGL (recommended) and Windows x64
- **Status:** Prototype / released in development
- **Estimated duration:** 30-60 minutes
- **Pricing:** Free
- **Primary language:** English
- **Build channel:** Draft/Restricted first, then Public

## Files

1. Upload the WebGL build as **HTML / Play in browser**.
2. Compress the build contents, not the outer `0.1.9-proto` folder.
3. Make sure `index.html` is at the root of the ZIP.
4. Upload the Windows build as a separate downloadable ZIP.
5. Suggested filenames:
   - `SilentFeel-0.1.9-proto-WebGL.zip`
   - `SilentFeel-0.1.9-proto-Windows-x64.zip`

## Metadata quality gate

Before publishing, verify:

- cover, screenshots, and trailer (if present) use current visual identity;
- title/subtitle are consistent with `Silent Feel` branding;
- version is exactly `0.1.9-proto`;
- no draft text (`TODO`, placeholders, or internal notes) remains visible;
- all outbound links are active and point to official Zig-Art Studio channels.

## Page configuration

- **Embed size:** `Embed in Page` -> `Auto-detect size (Unity HTML only)`
- **Aspect ratio:** `16:9`
- **Fullscreen button:** Enabled
- **Mobile friendly:** No
- **Accessibility:** No
- **Visibility:** Draft while testing; restricted/private while sharing with testers
- **Repository:** Link to the public GitHub repository

The embed must remain 16:9. The game uses a 640x360 internal render resolution, scaled by the browser or player.

## Page text

### Short description

> **Silent Feel** is a psychological horror point-and-click adventure created for Game Off 2026. A lost protagonist explores a liminal building, switches between two realities and searches for one final chance to find his father and say goodbye.

### Full description

> A silent building. Two overlapping realities. Five memories someone tried to erase.
>
> Explore a liminal building that resists a clear identity, investigate objects, solve practical puzzles, and switch between the Normal reality and the Other Side using SHIFT. The structure feels familiar but impossible, combining traces of places the protagonist remembers. Hidden things become reachable in the Other Side, revealing fragments of a disturbing personal history.
>
> Version `0.1.9-proto` starts at the Main Menu and contains the complete playable route through the Lobby, Hallway, Bedroom, Library, Basement, Forest, Revelation Letter, and ending.
>
> Recover optional Memories to change the outcome. Finding 0-2 Memories leads to the Bad Ending, 3-4 to the Neutral Ending, and all 5 to the True Ending.

Use this paragraph block as the default store copy. Keep spoilers limited to
mechanics and high-level premise; avoid revealing scene-level twists.

### Controls

```text
Left Click  - Interact, use an item, collect, or change rooms
Right Click - Examine
SHIFT / HUD - Switch reality in supported rooms
F / Lantern - Turn the flashlight on or off in the Basement
Settings    - General, Music, SFX and Ambience volume controls
Escape      - Close or advance narrative interfaces
Enter       - Close or advance narrative interfaces
Space       - Close or advance narrative interfaces
Restart     - Reset progress and return to the Main Menu
```

### Features

- Fixed-camera point-and-click exploration
- SHIFT-based reality switching
- Connected rooms, inventory objects, flags, and puzzle progression
- Five optional Memories with hidden ending consequences
- A complete revelation, ending evaluation, and restart loop
- Three endings based on the number of Memories recovered
- Runtime HUD, inventory, story overlays, and Memory presentation
- Persistent audio Settings for General, Music, SFX and Ambience
- Expanded Credits, Dedication and Project/Community ending pages

### Technology

Unity 6000.6.9f1, C#, Visual Studio Code, Universal Render Pipeline, Unity Input System,
UI Toolkit, Aseprite, Sonic Pi, Audacity, Microsoft 365, Git, and GitHub.

### Community and feedback

Share bugs, ideas, QA reports, and support for the project through GitHub or the
Zig-Art Studio community channels. Constructive feedback is especially valuable
before the final build and itch.io submission.

- [Give feedback or report issues on GitHub](https://github.com/LAS1819/gameoff2026-gamejam/issues)
- [Zig-Art Studio on itch.io](https://zig-art-studio.itch.io/alumbra-project)
- [Join the Discord community](https://discord.gg/QPqk5g3hNf)
- [Join the Telegram channel](https://t.me/zigartstudio)
- [Follow Zig-Art Studio on LinkedIn](https://www.linkedin.com/company/zigart-studio/)
- [Follow Zig-Art Studio on Facebook](https://www.facebook.com/ZigArtStudio)
- [Watch Zig-Art Studio on YouTube](https://www.youtube.com/@Zig-ArtStudio)
- [Browse games on Unity Play](https://play.unity.com/en/user/5e702a17-797d-44a8-9c66-d775818df0b7)

### Prototype notes

> This is a complete game-jam prototype, not the final release. Some narrative copy and visual assets are still being polished. The game currently uses an in-session progress system; there is no persistent save system.

### Browser notes

> The WebGL version is recommended for desktop browsers. Use fullscreen for the clearest presentation. A Windows x64 build is also available as a download.

### QA publish policy

- Keep page **Draft** until all checklist items pass.
- Run one full end-to-end session from browser embed (Main Menu -> Ending -> Credits/Dedication -> Project/Community -> Restart).
- Validate in at least one Chromium-based browser and one Firefox-based browser.
- Re-open the page in private/incognito mode to avoid cache-based false positives.

### Minimum credits

```text
Developed by Zig-Art Studio
Luxus - Solo Developer

QA Testers
Karq
Barbsky

Created for Game Off 2026
Made with Unity 6000.6.9f1

Special Dedication
For my father,
we will meet again beyond the Horizon.
```

Replace this block with a final contributor, asset, music, and font credit list if required.

## HTML description template

Paste this block into the itch.io description editor after enabling HTML mode.
Replace the GitHub URL only if the repository is moved or renamed.

```html
<div>
  <h2>🕯️ Silent Feel</h2>
  <p>
    <strong>A psychological horror point-and-click adventure created for Game Off 2026.</strong>
  </p>

  <p>
    <em>A silent building. Two overlapping realities. Five memories someone tried to erase.</em>
  </p>

  <hr>

  <h2>🌫️ The Story</h2>
  <p>
    Explore a liminal building that refuses to reveal whether it is a hotel, a residence,
    a hospital or something created by memory. Investigate rooms where objects,
    memories and realities do not agree. Switch between the <strong>Normal reality</strong> and the
    <strong>Other Side</strong> using <strong>SHIFT</strong> to uncover hidden routes and
    fragments of a disturbing personal history.
  </p>
  <p>
    You are not only searching for answers. You may be searching for the chance to
    <strong>say goodbye</strong>.
  </p>

  <p>
    <strong>Version 0.1.9-proto</strong> starts at the Main Menu and includes:
  </p>
  <p>
    <strong>Lobby → Hallway → Bedroom / Library → Basement → Forest</strong><br>
    <strong>Revelation Letter → Ending → Credits/Dedication</strong><br>
    <strong>Project/Community → Restart</strong>
  </p>

  <hr>

  <h2>🎮 Controls</h2>
  <table>
    <tbody>
      <tr>
        <td><strong>Left Click</strong></td>
        <td>Interact, use an item, collect, or change rooms</td>
      </tr>
      <tr>
        <td><strong>Right Click</strong></td>
        <td>Examine</td>
      </tr>
      <tr>
        <td><strong>SHIFT / HUD Button</strong></td>
        <td>Switch reality in supported rooms</td>
      </tr>
      <tr>
        <td><strong>F / Lantern Button</strong></td>
        <td>Turn the flashlight on or off in the Basement</td>
      </tr>
      <tr>
        <td><strong>Main Menu Settings</strong></td>
        <td>Adjust General, Music, SFX and Ambience volume</td>
      </tr>
      <tr>
        <td><strong>Escape / Enter / Space</strong></td>
        <td>Close or advance narrative interfaces</td>
      </tr>
      <tr>
        <td><strong>Restart</strong></td>
        <td>Reset progress and return to the Main Menu</td>
      </tr>
    </tbody>
  </table>

  <hr>

  <h2>🧠 Memories and Endings</h2>
  <p>
    Recover optional Memories to uncover the past and influence the final farewell:
  </p>
  <ul>
    <li><strong>0-2 Memories:</strong> <strong>Bad Ending — Denial</strong></li>
    <li><strong>3-4 Memories:</strong> <strong>Neutral Ending — Escape</strong></li>
    <li><strong>5 Memories:</strong> <strong>True Ending — Reunion</strong></li>
  </ul>

  <hr>

  <h2>Features</h2>
  <ul>
    <li><strong>Fixed-camera point-and-click</strong> exploration</li>
    <li><strong>SHIFT</strong>-based reality switching</li>
    <li>Connected rooms, inventory objects, flags, and puzzle progression</li>
    <li>Five optional Memories with meaningful ending consequences</li>
    <li>A complete revelation, ending evaluation, and clean restart loop</li>
    <li>Retro Main Menu Settings with persistent audio volume controls</li>
    <li>Credits, dedication, project and community presentation pages</li>
    <li>Lantern-gated exploration through the dark Basement</li>
    <li>Global and local 2D lighting, retro cursor, and a centralized HUD</li>
  </ul>

  <hr>

  <h2>Prototype Notes</h2>
  <p>
    This is a complete game-jam prototype, not the final release.
    Some narrative copy and visual assets are still being polished.
    The game uses an in-session progress system and does not currently provide persistent saves.
  </p>

  <h2>Browser Notes</h2>
  <p>
    The WebGL version is recommended for desktop browsers. Use fullscreen for the clearest presentation.
    A Windows x64 build is also available as a download.
  </p>

  <hr>

  <h2>Technology</h2>
  <ul>
    <li>Unity 6000.6.9f1 and Universal Render Pipeline</li>
    <li>C# and Visual Studio Code</li>
    <li>Unity Input System and UI Toolkit</li>
    <li>Aseprite for graphics</li>
    <li>Sonic Pi and Audacity for audio</li>
    <li>Microsoft 365, Git, and GitHub</li>
  </ul>

  <hr>

  <h2>Content Notice</h2>
  <p>
    Psychological horror, themes of disappearance and death, dark environments,
    tense visual effects, and some disturbing imagery.
  </p>

  <hr>

  <h2>💬 Ideas, Feedback and Support</h2>
  <p>
    Help improve Silent Feel by sharing feedback, reporting bugs, suggesting ideas,
    supporting the project, or participating in the Zig-Art Studio community.
  </p>

  <p>
    <a href="https://github.com/LAS1819/gameoff2026-gamejam/issues" target="_blank">Give feedback or report issues on GitHub</a><br>
    <a href="https://discord.gg/QPqk5g3hNf" target="_blank">Join our Discord community</a><br>
    <a href="https://t.me/zigartstudio" target="_blank">Join our Telegram channel</a><br>
    <a href="https://www.linkedin.com/company/zigart-studio/" target="_blank">Follow Zig-Art Studio on LinkedIn</a><br>
    <a href="https://www.facebook.com/ZigArtStudio" target="_blank">Follow Zig-Art Studio on Facebook</a><br>
    <a href="https://www.youtube.com/@Zig-ArtStudio" target="_blank">Watch Zig-Art Studio on YouTube</a><br>
    <a href="https://play.unity.com/en/user/5e702a17-797d-44a8-9c66-d775818df0b7" target="_blank">Zig-Art Studio on Unity Play</a>
  </p>

  <hr>

  <p>
    <strong>Developed by Zig-Art Studio - Luxus Zigard as Solo Developer</strong><br>
    <strong>QA Testers:</strong> Karq and Barbsky<br>
    Created for <strong>Game Off 2026</strong><br>
    Made with <strong>Unity 6000.6.9f1</strong>
  </p>

  <p>
    <strong>Special Dedication</strong><br>
    <em>For my father,<br>we will meet again beyond the Horizon.</em>
  </p>
</div>
```

## Recommended content notice

The page should indicate:

- Psychological horror
- Themes of disappearance and death
- Dark environments and tense visual effects
- Some disturbing imagery

Avoid describing scene-specific revelations or the truth behind the mystery before the player discovers it.

## Release checklist

- [ ] Cover image and screenshots uploaded
- [ ] Thumbnail and banner checked on desktop and mobile preview
- [ ] Title and subtitle reviewed
- [ ] Public description reviewed for spoilers
- [ ] WebGL build opens from the itch.io embed
- [ ] No black letterboxing appears outside the 16:9 play area
- [ ] Fullscreen button tested
- [ ] Browser cache tested in private/incognito mode
- [ ] External links verified (GitHub, itch.io, Discord, Telegram, LinkedIn, Facebook, YouTube, Unity Play)
- [ ] Windows x64 ZIP downloads and launches
- [ ] Version `0.1.9-proto` is visible
- [ ] Controls are readable on the page
- [ ] Content notice is visible
- [ ] Genres and tags are configured
- [ ] Public GitHub repository link is present
- [ ] Zig-Art Studio community and Unity Play links are present
- [ ] QA Testers Karq and Barbsky are credited
- [ ] Special dedication to the father is present
- [ ] Lobby through Ending, Credits, Community and Restart flow works from itch.io

## Related guides

- [WebGL and Windows build guide](./BUILD-0.1.1-PROTO-WEBGL-WINDOWS.md)
