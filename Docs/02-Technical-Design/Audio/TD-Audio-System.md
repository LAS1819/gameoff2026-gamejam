# TD-Audio-System - Audio runtime y mezcla

- **Versión:** 3.0
- **Creado:** 2026-11-23
- **Actualizado:** 2026-12-01
- **Estado:** Música por progresión, ambiente Forest, loops de amenaza y ajuste de volumen integrados

---

## 1. Estado actual

El proyecto ya dispone de:

- `AudioManager` como entrada pública.
- `MusicManager` para la música principal.
- `AudioMixer` `MainAudioMixer`.
- grupos `Master`, `Music`, `Ambient` y `SFX`.
- tres clips musicales:
  - `father-theme-progressive-v1.mp3`;
  - `silent-feel-remember-v1.mp3`;
  - `Silent-Fill-Ending-Theme.mp3`.
- ambiente onírico: `ambience-oniric-ambulance-siren-v1.mp3`.
- loop de amenaza compartido: `sfx-world-events-monster-loop-v1.ogg`.

El mixer conserva los buses `Master`, `Music`, `Ambient` y `SFX`.

---

## 2. Responsabilidades

### AudioManager

- punto de entrada para música, SFX y ambiente;
- subscribe a eventos globales;
- evita que gameplay, Rooms o UI accedan a `AudioSource`.

### MusicManager

- mantiene un tema activo;
- cambia el clip según Main Menu, progresión de Library y Forest;
- usa el grupo `Music`;
- usa una sola fuente con fade corto;
- volumen y pitch diferentes según Normal / Other Side.

### SFXManager

- componente para cues cortos y loops de estado;
- busca o reutiliza uno o varios AudioSources;
- reproduce clips por ID;
- debe enrutar a `SFX`.

### AmbientManager

- fuente separada `Ambient Loop`;
- mantiene una fuente ambiental base;
- reproduce la sirena onírica solo en Forest 1-5;
- se detiene al entrar en Forest 6;
- debe enrutar a `Ambient`.

---

## 3. Eventos

La implementación debe observar sistemas existentes:

| Evento | Uso |
| --- | --- |
| `RoomManager.RoomChanged` | ambiente y transición |
| `RealityManager.RealityChanged` | mezcla music/ambience |
| `GameManager.ForestDepthChanged` | Forest 1-5 ambience y Ending Theme desde nivel 6 |
| `InteractionManager.InteractionResolved` | pickup, use, door y puzzle |
| `InventoryManager.ItemAdded/Removed` | pickup |
| `HUDMemoryDiscoveryView` | cue de descubrimiento |
| `HUDStoryOverlayView` | carta, Intro y Ending |

No es necesario añadir eventos nuevos para los cues básicos.

---

## 4. Arquitectura mínima

```text
GameManager
└── AudioManager
    ├── MusicManager
    ├── SFXManager
    └── AmbientManager
```

No crear un Singleton adicional. `AudioManager.Instance` ya existe y permanece
como única fachada pública.

Cada efecto se dispara con un ID:

```text
UI_CLICK
SHIFT
ROOM_TRANSITION
ITEM_PICKUP
ITEM_USE
UI_DENIED
MEMORY_DISCOVERY
STORY_OPEN
PRESSURE_VALVE
```

No usar nombres de archivo como API.

---

## 5. Audio Mixer

Jerarquía verificada:

```text
Master
├── Music
├── Ambient
└── SFX
```

La inspección actual confirma que los cuatro grupos existen y están bajo
`Master`. No hace falta crear grupos nuevos en el mixer del MVP.

La implementación futura puede exponer:

- `MasterVolume`;
- `MusicVolume`;
- `AmbientVolume`;
- `SFXVolume`.

### Ajustes de volumen

El botón Settings controla cuatro niveles desde el mismo facade:

```text
General
Music
SFX
Ambience
```

La implementación actual usa multiplicadores de categoría sobre las fuentes
activas, sin crear buses ni parámetros adicionales en el Audio Mixer:

- `AudioListener.volume` controla General;
- `MusicManager` aplica un multiplicador a música;
- `SFXManager` aplica un multiplicador a SFX y loops;
- `AmbientManager` aplica un multiplicador a ambiente.

Los valores se representan como porcentajes `0-100%`, se ajustan en bloques
de `10%` mediante botones retro `-` / `+`, y se guardan con `PlayerPrefs`.

La política completa de claves, lectura, reset y WebGL está documentada en
[TD-PlayerPrefs.md](../Settings/TD-PlayerPrefs.md).

---

## 6. Importación

### Música

- MP3/OGG;
- Load Type: `Streaming`;
- Preload: `false`;
- 2D;
- loop durante reproducción normal.

### Ambiente

- MP3/WAV/OGG;
- loop sin corte audible;
- Load Type: `Streaming` o `Decompress On Load`;
- 2D.

### SFX

- OGG preferido;
- Load Type: `Decompress On Load`;
- Preload: `true`;
- mono;
- Spatial Blend: `0`.

---

## 7. Mezcla base

Valores iniciales recomendados:

| Canal | Nivel inicial |
| --- | --- |
| Master | 0 dB |
| Music | -6 dB |
| Ambient | -12 dB |
| SFX | -3 dB |

Usar los clips y probar a WebGL `640 x 360`. Ajustar por percepción, no por
preferencias arbitrarias.

---

## 8. Prioridad del Bloque 4

Primero:

1. tema musical ya integrado;
2. clic y confirmación de UI;
3. SHIFT y transición;
4. pickup/use;
5. memoria y carta;
6. ambiente base;
7. vale de presión y pulido especial.

Todo lo demás se pospone si aumenta mucho el alcance.

Documentación relacionada:

- [GD-Audio.md](../../01-Game-Design/Audio/GD-Audio.md)
- [TD-SFX.md](TD-SFX.md)
- [TD-Music.md](TD-Music.md)
- [TD-Ambience.md](TD-Ambience.md)
