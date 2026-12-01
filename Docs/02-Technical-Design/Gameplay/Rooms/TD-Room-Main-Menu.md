# Room Main Menu — Technical Spec

- **Versión:** 1.1
- **Creado:** 2026-11-25
- **Estado:** Integrado en el flujo de RoomData; documentación preparada para versión/copyright

---

## 1. Decisión técnica

El Main Menu usa `RoomManager` y `InteractableBehaviour`. No se crea Canvas,
escena o Manager exclusivos para menú.

La jerarquía:

```text
Rooms
└── MainMenu
    ├── Visuals
    │   ├── Background
    │   ├── HorizonSign
    │   └── GameTitle
    └── Interactables
        ├── Start
        ├── Settings
        ├── Exit
        └── EntranceDoor
```

El nombre exacto `MainMenu` normaliza al id `main_menu`.

---

## 2. RoomData

```text
RoomData
- id: "main_menu"
- displayName: "Main Menu"
- connectedRoomIds: ["lobby"]
- interactables:
  - main_menu_start
  - main_menu_settings
  - main_menu_exit
  - main_menu_entrance
```

Los tres botones usan `InteractionType.Use`. La puerta usa `Transition` y
enlaza con `lobby`.

---

## 3. Flags

| Flag | Propósito |
| --- | --- |
| `MainMenuIntroStarted` | Oculta Start / Settings / Exit |
| `MainMenuEntryUnlocked` | Activa el cartel y permite clicar la puerta |

Ambas flags se reinician a `false` en `InitializeMVP()`.

---

## 4. Estados

### 4.1 Pre-intro

```text
MainMenuIntroStarted == false
MainMenuEntryUnlocked == false
```

Visibles:

- Start;
- Settings;
- Exit;
- título;
- puerta como parte del fondo, sin collider activo;
- cartel apagado.

### 4.2 Intro abierta

```text
MainMenuIntroStarted == true
MainMenuEntryUnlocked == false
```

- botones ocultos;
- título visible;
- Story Overlay en modo `Intro`;
- gameplay bloqueado por el overlay;
- puerta sin interacción.

### 4.3 Entrada disponible

```text
MainMenuIntroStarted == true
MainMenuEntryUnlocked == true
```

- overlay cerrado;
- cartel encendido;
- collider de puerta activo;
- clic izquierdo transiciona al Lobby.

---

## 5. Integración con Story Overlay

`StoryOverlayMode` incorpora `Intro`.

```text
ShowIntro(...)
```

La acción primaria:

- cierra el overlay;
- activa `MainMenuEntryUnlocked`;
- refresca interactables;
- devuelve controles de gameplay visibles.

El modo `Intro` usa dos páginas:

- página 1: `"After six months"` y dos párrafos de contexto;
- página 2: `"The invitation"` y el mensaje de HORIZON;
- botón 1: `Next`;
- botón 2: `Continue`;
- Enter, Space, Escape y clic en el botón avanzan o cierran según la página;
- `MainMenuEntryUnlocked` se activa solo al cerrar la segunda página.

No reutilizar el flujo de cierre de Letter, que conduce al Ending.

---

## 6. Resolución especial

`InteractionSpecialCases` resuelve:

- `main_menu_start`: flag `MainMenuIntroStarted`, abre Intro;
- `main_menu_settings`: feedback; no cambia estado;
- `main_menu_exit`: `Application.Quit()` solo en standalone;
- `main_menu_entrance`: transición a Lobby.

`MainMenuController` es solo un puente visual ligero:

- escucha `GameManager.FlagChanged`;
- escucha `RoomManager.RoomChanged`;
- muestra/oculta botones;
- cambia el sprite del cartel;
- activa/desactiva el collider de la puerta.

No contiene historia, routing de room ni flags de gameplay.

Los botones `main_menu_start`, `main_menu_settings` y `main_menu_exit`
implementan feedback local en `InteractableBehaviour`:

- hover: tint crema cálido;
- hover pulsado: escala `0.94`;
- reposo: escala original y tint blanco;
- el collider y el hotspot no cambian de tamaño;
- al salir del room o ocultarse el interactable, se restablece el estado visual.

El Restart se resuelve en `HUDStoryOverlayView.Restart()`:

- ejecuta `GameManager.InitializeMVP()` para limpiar flags e inventario;
- carga `MainMenuRoomId`;
- fuerza la realidad Normal;
- deja el menu con sus botones y el HORIZON apagado.

---

## 7. HUD

En `main_menu`, el HUD de gameplay se oculta:

- Inventory;
- feedback;
- SHIFT;
- Lantern.

El feedback no puede ocultarse si Settings o Exit necesitan informar al jugador.
Por ello `HUDController` debe distinguir:

- overlay modal;
- modo menu;
- modo gameplay.

Implementación mínima:

- los controles de gameplay se mantienen ocultos;
- el feedback se conserva visible en Main Menu para Settings y Exit.

### Versión y copyright

El Main Menu debe mostrar dos elementos UI Toolkit separados del Sprite de
título:

```text
game-version-label
  text = Application.version
  posición: cerca de la esquina inferior derecha del título

studio-copyright-label
  text = "Zig-Art Studio © 2026"
  posición: margen inferior izquierdo o centrado
```

No escribir el número de versión dentro del `SpriteRenderer` del título ni
duplicarlo en el sprite de fondo. `Application.version` toma el valor definido
en `Player Settings > Version/bundleVersion`, actualmente `0.1.8-proto`.

Comportamiento esperado:

- ambas etiquetas aparecen únicamente en `main_menu`;
- ambas se ocultan al entrar en Lobby;
- se vuelven a mostrar al volver al Main Menu por Restart;
- el copyright usa tamaño pequeño y contraste alto;
- la versión usa texto más visible cerca del grafiti/título;
- no se superponen a los botones Start, Settings ni Exit;
- no forman parte de los interactables ni del collider del título.

Layout recomendado:

```text
Main Menu 640 x 360

top:
  título gráfico
  v0.1.8-proto

center:
  START
  SETTINGS
  EXIT

bottom:
  Zig-Art Studio (c) 2026
```

Implementación recomendada:

1. añadir dos Labels a `HUD.uxml`;
2. resolverlos y cachearlos en `HUDController.HandlePanelReloaded`;
3. usar `Application.version` para `game-version-label`;
4. mostrar/ocultar ambas etiquetas desde `SetGameplayControlsVisible`,
   usando `isMainMenu`;
5. mantener el texto fuera del 9-slice del título y sin modificar el sprite.

Estilo recomendado:

```uss
.game-version-label {
    position: absolute;
    top: 112px;
    left: 50%;
    translate: -50% 0;
    color: rgba(238, 216, 169, 0.90);
    font-size: 12px;
    -unity-text-align: middle-center;
}

.studio-copyright-label {
    position: absolute;
    bottom: 8px;
    left: 50%;
    translate: -50% 0;
    color: rgba(238, 216, 169, 0.72);
    font-size: 10px;
    -unity-text-align: middle-center;
}
```

La posición exacta puede ajustarse visualmente por encima o debajo del título,
pero debe evitarse añadir texto dentro del PNG de arte. La implementación será
de baja complejidad y no requiere crear objetos de escena nuevos.

---

## 8. Assets gráficos finales

Los assets finales se diseñaron e importaron desde Aseprite. Sustituyen los
sprites temporales sin cambiar jerarquía, colliders ni posiciones de hotspots.

Rutas:

```text
Assets/Visuals/UI/MainMenu/
├── sprite-main-menu-background-v1.png
├── SilentFeel-GameTitle-384x128.png
├── sprite-main-menu-button-start-v1.png
├── sprite-main-menu-button-settings-v1.png
├── sprite-main-menu-button-exit-v1.png
├── sprite-main-menu-entrance-door-v1.png
├── sprite-main-menu-horizon-sign-off-v1.png
└── sprite-main-menu-horizon-sign-on-v1.png
```

Estados `HORIZON`:

```text
0 = `sprite-main-menu-horizon-sign-off-v1.png`
1 = `sprite-main-menu-horizon-sign-on-v1.png`
```

### Resolución

- background completo: `640 x 360`;
- título final: archivo separado `SilentFeel-GameTitle-384x128.png`;
- botones: sprites independientes Start, Settings y Exit;
- puerta: sprite independiente `sprite-main-menu-entrance-door-v1.png`;
- cartel: dos frames independientes para off/on.

Import:

- Texture Type = `Sprite (2D and UI)`;
- Filter Mode = `Point`;
- PPU según el pipeline de room, preferiblemente `16`;
- mipmaps desactivados;
- Compression = `None` durante implementación.

No mover hotspots después de integrar el arte final. Ajustar solo SpriteRenderer
y collider existentes.

---

## 9. Escala y reemplazo

Los assets finales mantienen esta estructura:

- `SpriteRenderer`;
- `InteractableBehaviour`;
- `BoxCollider2D` cuando corresponde.

La entrega artística sustituye el `sprite` sin crear otra jerarquía.

---

## 10. Validación

- iniciar en build abre Main Menu;
- Editor puede seguir usando `debugStartRoomId`;
- Start abre Intro;
- Use sobre Intro cerrado no duplica overlays;
- Continue enciende HORIZON y habilita puerta;
- EntranceDoor carga Lobby;
- Lobby comienza limpio y Normal;
- Restart desde Ending vuelve a Main Menu;
- Settings no bloquea el menú;
- Exit no finge cerrar WebGL;
- no aparecen Inventory, SHIFT ni Lantern en Main Menu;
- feedback de Settings/Exit sigue legible en Main Menu.
