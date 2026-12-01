# TD-Overlay-Backgrounds - Backgrounds gráficos de overlays

- **Versión:** 2.0
- **Creado:** 2026-11-24
- **Actualizado:** 2026-12-01
- **Autor:** @LAS1819
- **Estado:** Plan de sustitución de arte; implementación técnica preparada

---

## 1. Objetivo

Definir la familia visual final para todas las ventanas modales del MVP:

- Introducción;
- Descubrimiento de Memorias;
- Carta Revelación;
- Resumen Final;
- Créditos y Dedicatoria.

La capa técnica reutiliza tres familias de panel. Los cinco tipos de contenido
no requieren cinco assets independientes:

```text
Familia Light / Document
├── Introducción
└── Carta Revelación

Familia Memory / Archive
└── Descubrimiento de Memoria

Familia Dark / Ending
├── Resumen Final
└── Créditos y Dedicatoria

El mismo frame oscuro se reutiliza también para Settings, una utilidad de
menú compacta que no crea una cuarta familia visual.
```

Esto mantiene el sistema simple y permite sustituir tres backgrounds sin añadir
nuevas vistas, modos de estado o estructuras adicionales al HUD.

Los PNG contienen decoracion de marco y superficie. No contienen:

- títulos;
- cuerpos;
- contadores;
- botones;
- texto de créditos;
- texto de dedicatoria;
- texto de acciones.

---

## 2. Inventario actual de ventanas

| Ventana | Componente actual | Clase/familia | Asset actual | Estado |
| --- | --- | --- | --- | --- |
| Introducción 1/2 y 2/2 | `HUDStoryOverlayView` | `story-overlay-panel-letter` | `sprite-ui-story-letter-background-v2.png` | Implementado |
| Descubrimiento de Memoria | `HUDMemoryDiscoveryView` | `memory-discovery-panel` | `sprite-ui-memory-panel-background-v2.png` | Implementado |
| Carta Revelación | `HUDStoryOverlayView` | `story-overlay-panel-letter` | `sprite-ui-story-letter-background-v2.png` | Implementado |
| Resumen Final | `HUDStoryOverlayView` | ending oscuro base | `sprite-ui-story-ending-background-v2.png` | Implementado |
| Créditos y Dedicatoria | `HUDStoryOverlayView` | `story-overlay-panel-ending-credits` | mismo ending oscuro | Reusar framing |
| Settings de Audio | `HUDSettingsView` | `settings-panel` | mismo ending oscuro | Implementado |

Jerarquías actuales:

```text
hud-modal-layer
├── story-overlay-backdrop
└── story-overlay-panel
    ├── story-overlay-eyebrow
    ├── story-overlay-title
    ├── story-overlay-body
    ├── story-overlay-memory-count
    ├── story-overlay-credits
    └── story-overlay-actions
```

```text
memory-discovery-overlay
├── memory-discovery-backdrop
└── memory-discovery-panel
    ├── memory-discovery-image
    ├── memory-discovery-title
    ├── memory-discovery-body
    └── memory-discovery-close
```

---

## 3. Sistema gráfico común

### Lienzo y escala

- resolución interna: `640 x 360`;
- resolución de arte recomendada: `320 x 320`;
- filtros: `Point (no filter)`;
- antialiasing: no aplicar;
- mipmaps: desactivados;
- compresión: `None` para validar/build inicial;
- formato: `Sprite (2D and UI)`;
- modo: `Single`;
- `Pixels Per Unit`: `16`;
- escala visual: conservadora, sin efectos modernos sobre bordes pixelados.

### 9-slice

Usar el mismo corte de `24 px` en las tres familias:

```text
24 px izquierda
24 px derecha
24 px arriba
24 px abajo
```

Las esquinas son el único área ornamental fija. El centro puede estirarse para
adaptarse a paneles de `220-320 px` de alto y `420-620 px` de ancho.

En la sustitución final se puede configurar el `Sprite Border` real a
`24 px` por lado. Mantener también `-unity-slice-*: 24` en USS permite evitar
errores si Unity deserializa el border de forma diferente.

### Jerarquía visual

Orden recomendado de legibilidad:

1. backdrop semitransparente;
2. frame decorativo;
3. superficie interior limpia;
4. eyebrow y título;
5. cuerpo;
6. contador/créditos;
7. botones.

El frame nunca debe competir con el texto. Los ornamentos más fuertes quedan
limitados a esquinas y bandas de borde.

---

## 4. Familia Light / Document (Story Letter Background)

Usada por:

- Introducción;
- Carta Revelación.

**Concepto:**

El papel debe sentirse como una carta envejecida o expediente clínico, no como
un panel moderno de madera. La superficie debe conservar una zona central muy
limpia para lectura.

**Paleta:**

- papel: `#E7D3A2`;
- papel claro: `#F1DFC0`;
- sombra: `#A88A5A`;
- mancha suave: `#C0A477`;
- tinta: `#34231A`;
- detalle oscuro: `#514941`.

**Composición:**

- esquinas ligeramente recortadas o irregulares;
- borde exterior oscuro tenue;
- una línea interna simple;
- manchas concentradas cerca de bordes;
- centro plano;
- sin sellos grandes ni ilustraciones;
- sin texto ni botones incluidos en el PNG.

**Asset nuevo:**

Mantener el asset actual hasta validar el custom. Sustitución recomendada:

```text
Assets/Visuals/UI/Story/
└── sprite-ui-story-letter-background-v2.png
```

El arte activo usa `v2`. Las copias `v1` se conservan únicamente como respaldo
durante la integración y no deben cargarse desde USS.

---

## 5. Familia Memory / Archive (memory-panel-background)

Usada por:

- descubrimiento de las cinco Memorias.

**Concepto:**

Panel ceniza con sensación de archivo, testimonio recuperado o fotografía
antigua. Debe diferenciarse claramente de la carta y del ending.

**Paleta:**

- fondo ceniza: `#BFC6C2`;
- superficie archivística: `#D6D2C1`;
- sombra: `#4A4D50`;
- acento frío: `#8D9DA1`;
- detalle metálico: `#C8C2A2`;
- texto oscuro: `#24262C`.

**Composición:**

- marco exterior oscuro de 2-3 px;
- esquinas recortadas;
- borde interno fino;
- marcas archivísticas pequeñas;
- centro casi plano;
- textura mínima, sin interferir con el copy;
- espacio visual reservado para la imagen horizontal `320 x 112`.

El concepto de cada Memoria sigue siendo independiente:

```text
320 x 112 px
```

**Asset nuevo:**

```text
Assets/Visuals/UI/Memory/
└── sprite-ui-memory-panel-background-v2.png
```

---

## 6. Familia Dark / Ending (story-overlay-panel-ending-background)

Usada por:

- Resumen Final;
- Créditos;
- Dedicatoria.

**Concepto:**

El panel oscuro representa cierre y conclusión. Puede reutilizar el lenguaje
material de madera de la carta, pero con más peso, contraste y jerarquía.

**Paleta:**

- madera oscura: `#3C2B22`;
- sombra profunda: `#241A16`;
- dorado tenue: `#CBAE73`;
- borde claro: `#E6D4A6`;
- texto crema: `#F1E5C9`;
- detalle: `#514941`.

**Composición:**

- marco grueso;
- esquinas escalonadas o remachadas;
- una o dos líneas internas doradas;
- centro plano y oscuro;
- ornamento pequeño arriba y abajo;
- sin ilustración grande.

**Variantes por contenido:**

No crear un cuarto asset para créditos. La dedicatoria reutiliza el mismo frame
oscuro y solo cambia el contenido de texto mediante
`story-overlay-panel-ending-credits`.

```text
Ending summary
└── ending-background-v2

Credits + Dedication
└── mismo ending-background-v2
    └── ajustes tipográficos por CSS existente
```

**Asset nuevo:**

```text
Assets/Visuals/UI/Story/
└── sprite-ui-story-ending-background-v2.png
```

---

## 7. Backdrops

Los backdrops no necesitan artwork propio. Mantienen el mismo comportamiento
que el resto de overlays y se controlan por USS:

```text
Story:
└── fondo negro semitransparente, actual 82%

Memories:
└── fondo azul/neutro semitransparente, actual 58%
```

Valor recomendado tras la sustitución:

- conservar Story en `rgba(0, 0, 0, 0.82)`;
- conservar Memories en `rgba(18, 22, 31, 0.58)`;
- añadir `pickingMode: Ignore` para que el backdrop no capture gameplay.

---

## 8. Aplicación actual en USS

Memorias:

```uss
.memory-discovery-panel {
    background-image: url("project://database/Assets/Visuals/UI/Memory/sprite-ui-memory-panel-background-v2.png");
    -unity-background-scale-mode: stretch-to-fill;
    -unity-slice-left: 24;
    -unity-slice-top: 24;
    -unity-slice-right: 24;
    -unity-slice-bottom: 24;
}
```

Introducción y Carta:

```uss
#story-overlay-panel.story-overlay-panel-letter {
    background-image: url("project://database/Assets/Visuals/UI/Story/sprite-ui-story-letter-background-v2.png");
}
```

Resumen, Créditos y Dedicatoria:

```uss
#story-overlay-panel {
    background-image: url("project://database/Assets/Visuals/UI/Story/sprite-ui-story-ending-background-v2.png");
}
```

No reemplazar `stretch-to-fill` por `scale-to-fit`: el segundo dejaría bandas
vacías o cambiaría proporcionalmente el panel.

---

## 9. Tipografía y contraste

Mantener los selectores actuales:

- Intro y Carta: texto oscuro sobre papel claro;
- Memorias: texto oscuro sobre archivo ceniza;
- Ending y Créditos: texto claro sobre fondo oscuro.

Valores de referencia:

```text
eyebrow: 12 px
título Letter/Ending/Intro: 16-18 px
título Memory: 20 px
cuerpo: 15 px
contador: 14 px
créditos: 12-13 px
botones: 176 x 42 px
```

Las fuentes actuales se mantienen:

- títulos y acciones: Press Start 2P;
- cuerpo: fuente actual de Pixelify Sans;
- sin texto dentro de los PNG.

---

## 10. Plan de sustitución en Aseprite

### Paso 1 - Crear los tres frames

1. crear lienzos `320 x 320`;
2. activar cuadrícula de `16 px`;
3. trabajar sin antialiasing manual;
4. limitar contornos a `1-3 px`;
5. reservar `24 px` en cada borde;
6. mantener el centro plano y legible.

### Paso 2 - Exportar versiones

```text
sprite-ui-memory-panel-background-v2.png
sprite-ui-story-letter-background-v2.png
sprite-ui-story-ending-background-v2.png
```

Los tres archivos deben exportarse como PNG RGB/RGBA a tamaño real.

### Paso 3 - Importar en Unity

Para cada asset:

- Texture Type = `Sprite (2D and UI)`;
- Sprite Mode = `Single`;
- Filter Mode = `Point`;
- mipmaps desactivados;
- Compression = `None`;
- Sprite Border = `24 px` por lado si Unity permite editarlo manualmente;
- Read/Write = desactivado.

No introducir variantes altas o modernas con transparencias complejas. El
resultado debe conservar nitidez a `640 x 360`.

### Paso 4 - Cambiar referencias USS

Actualizar solo las tres URLs de la sección 8:

1. Memory;
2. Letter;
3. Ending.

No requiere cambios en C# si se mantienen nombres y clases actuales.

### Paso 5 - Validación visual

Comprobar los tres tipos en Play Mode a resolución `640 x 360`:

- Intro página 1/2;
- Intro página 2/2;
- descubrimiento de una Memoria;
- Carta Revelación;
- Resumen Final;
- Créditos y Dedicatoria.

Verificar:

- esquinas intactas;
- bordes no aparecen duplicados;
- centro estirable sin deformar ornamentos;
- botones dentro del frame;
- texto no invade los bordes;
- créditos/dedicatoria caben sin solapamientos;
- contraste legible sobre fondos claros y oscuros;
- comportamiento correcto en WebGL Desktop;
- no aparecen líneas de escalado o blur no deseado.

---

## 11. Criterios de aceptación

Listo cuando:

- los cinco tipos de ventana usan las tres familias de forma coherente;
- la Introducción y Carta comparten el mismo frame claro;
- el Resumen y Créditos comparten el mismo frame oscuro;
- las Memorias mantienen un frame propio;
- ningún texto está dibujado dentro del sprite;
- los tres PNG tienen el mismo sistema de 9-slice;
- el reemplazo no modifica jerarquía, layout, input ni comportamiento;
- el resultado mantiene la paleta retro y la escala `640 x 360`.
