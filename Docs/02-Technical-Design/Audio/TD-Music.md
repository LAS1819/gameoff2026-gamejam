# TD-Music - Música principal y transiciones

- **Versión:** 2.0
- **Creado:** 2026-11-25
- **Estado:** Tres temas integrados por progresión de Room

---

## 1. Estado actual

Existen los clips:

```text
Assets/Audio/Music/father-theme-progressive-v1.mp3
Assets/Audio/Music/silent-feel-remember-v1.mp3
Assets/Audio/Music/Silent-Fill-Ending-Theme.mp3
```

`MusicManager`:

- los reproduce en loop con una sola fuente;
- usa el grupo `Music`;
- aplica pitch/volume distintos en Normal y Other Side;
- evita reiniciarlo si ya está reproduciendo;
- escucha cambios de realidad.
- cambia el clip con fade corto.

---

## 2. Reglas

- `father-theme-progressive-v1.mp3`: Lobby, Hallway y Bedroom antes de entrar en Library;
- `silent-feel-remember-v1.mp3`: desde la primera entrada en Library hasta Forest 1-5;
- `Silent-Fill-Ending-Theme.mp3`: Main Menu y Forest 6;
- cambiar con una única fuente y fade corto;
- no duplicar fuentes al reiniciar;
- mantener el cambio de realidad como transformación sutil de pitch/volumen.

---

## 3. Mezcla Normal / Other Side

Valores actuales:

```text
Normal:
- pitch: 1.00
- volume: 0.80

Other Side:
- pitch: 1.08
- volume: 0.90
```

La mezcla debe mantenerse sutil. El cambio debe sentirse como una
transformación de percepción, no como una versión hostil del tema.

---

## 4. Transiciones

Los cambios entre temas conservan una sola `AudioSource`. La fuente baja
volumen, cambia clip y recupera el nivel objetivo durante `0.35 s`. El tema
seleccionado se aplica de nuevo tras cambios de realidad o reinicios.
La mezcla de realidad se resuelve desde el estado actual (`RealityManager`) al
iniciar y terminar el cambio de clip para evitar desincronización de
pitch/volumen durante transiciones de Room.

---

## 5. Producción en Sonic Pi

El tema debe producirse como composición modular:

- 4-5 capas independientes;
- drone/bass estable;
- motivo melódico simple;
- ritmo mínimo;
- ruido industrial discreto;
- tail con fade natural.

Duración recomendada:

- loop base: `4-8 minutos`;
- intro: `1-2 minutos`;
- Ending: `2-3 minutos` si se crea una pieza separada.

---

## 6. Importación

- formato: MP3 para compatibilidad o OGG para tamaño;
- Load Type: `Streaming`;
- Preload: `false`;
- Spatial Blend: `0`;
- loop: `true`;
- group: `Music`.

---

## 7. Validación

- WebGL no corta ni reinicia en una transición de room;
- el cambio SHIFT no produce silencio;
- el pitch no produce artefactos audibles;
- el restart no deja dos temas activos;
- el volumen mantiene legibles los SFX críticos.
