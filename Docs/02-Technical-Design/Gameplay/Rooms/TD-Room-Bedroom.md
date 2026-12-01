# Room Bedroom — Technical Spec

> **Estado `0.1.7-proto`:** luz, armario, monstruo, Library Key, ordenador,
> linterna, Sprite Light del techo y Floppy Disk están integrados.

- Versión 0.4
- Creado: 10/11/2026
- Actualizado: 27/11/2026

---

## 1. Objetivo de la Room

La Bedroom es la primera Room del juego diseñada como espacio íntimo, emocional y de descubrimiento. Aquí se prueba algo más que progresión: se introduce la relación entre memoria, amenaza y luz.

Su función técnica es:

- presentar una Room personal y específica del protagonista;
- introducir la luz como solución de seguridad y lectura psicológica;
- activar la recolección de un item clave para una futura puerta de biblioteca;
- cerrar la progresión del Library MVP con un objeto físico importante: el `Disquete` oculto en el `Worn Book`;
- definir un patrón de amenaza reactiva basado en el armario y en el Otro Lado;
- sentar la base para la mecánica de luz sin introducir salud en el MVP;
- ofrecer la primera recompensa de código o información útil con el `Ordenador Personal`.

Es la primera Room que mezcla progresión narrativa, bloqueo emocional y resolución de la historia a través de un objeto de interacción simple.

---

## 2. Definición de RoomData

```text
RoomData
- id: "bedroom"
- displayName: "Bedroom"
- connectedRoomIds: ["hallway"]
- interactables:
  - bedroom_lamp
  - flashlight_pickup
  - wardrobe
  - wardrobe_key
  - bedroom_computer
  - bedroom_exit
  - window
  - wardrobe_monster (visual blocker)
```

### Estado inicial

- Reality: Normal
- La habitación se ve como un cuarto personal y familiar.
- La lámpara está apagada por defecto.
- La linterna no está desbloqueada todavía.
- El armario no ofrece nada en la Realidad Normal.
- El monstruo sólo aparece como bloqueo contextual al abrir el armario en el Otro Lado si la luz no está encendida.
- El ordenador está apagado y sin disco insertado.
- No se incluye sistema de salud en este MVP.

---

## 3. Interactables principales

### 3.1 RoofLamp / RoofLampSwitch

```text
id: "roof-lamp"
displayName: "Roof Lamp"
interactionType: Toggle
visibleInNormalReality: true
visibleInOtherReality: true
allowedReality: Normal
resultFlag: BedroomLightOn
```

#### Propósito

- permitir iluminar la habitación;
- generar una regla clara: la luz reduce la amenaza;
- servir de ancla para la lógica del Otro Lado.

#### Luz global

- Base Normal: `0.58`; base Other Side: `0.42`.
- `BedroomLightOn == true`: suma `0.18` de intensidad y mezcla el color hacia
  el cálido, en ambas realidades.
- `BedroomComputerPowered == true`: suma `0.10` de intensidad y mezcla el color
  verde `#239063`.
- Los extras se acumulan; no sustituyen la intensidad o el color base.

#### Sprite Light 2D local

`CeilingLamp` contiene el hijo `CeilingBeamLight`. Se activa y desactiva junto
con `BedroomLightOn`, incluida la persistencia al entrar/salir de la realidad
Normal y del Otro Lado.

#### Reglas técnicas

- El interruptor sólo puede usarse en la Realidad Normal.
- `BedroomLightOn` es un flag booleano.
- Si `BedroomLightOn == true`, entonces el monstruo no aparece al abrir el armario en el Otro Lado.
- si el monstruo ya apareció y luego se enciende la luz en la Realidad Normal, el monstruo desaparece.

Esto debe quedar muy claro en diseño: la luz no es opcional; es la condición para resolver el bloqueo del armario.

---

### 3.2 FlashlightPickup

```text
id: "flashlight_pickup"
displayName: "Flashlight"
interactionType: Pickup
itemId: "flashlight"
visibleInNormalReality: true
visibleInOtherReality: false
resultFlag: FlashlightUnlocked
consumeAfterUse: true
```

**Propósito:**

- introducir la linterna como herramienta permanente;
- evitar que se comporte como un objeto de inventario clásico;
- dejarla disponible en la UI como recurso activo.

**Reglas técnicas:**

- La linterna no debe entrar en el inventario convencional.
- Debe existir como herramienta permanente (“tool slot” / HUD button).
- Idealmente:
  - `FlashlightUnlocked = true`
  - `FlashlightActive` = toggle del jugador
  - `FlashlightBattery` = opcional, pero no necesario en MVP

**Recomendación MVP:**

- Mantener solo “recogida + activación”, sin batería compleja.
- La linterna es un recurso constante, no un ítem de recolección más.

---

### 3.3 Wardrobe

```text
id: "wardrobe"
displayName: "Wardrobe"
interactionType: Use
visibleInNormalReality: true
visibleInOtherReality: true
resultFlag: WardrobeOpened
```

**Propósito:**

- servir como punto central de tensión de la Room;
- activar la lógica de amenaza cuando el jugador explora el Otro Lado;
- ser la entrada de la llave de la librería.

**Reglas técnicas:**

- El armario es visible en ambas realidades.
- En la Realidad Normal, abrirlo no tiene consecuencias especiales. Solo funciona como observación o como preparación del espacio.
- En el Otro Lado la lógica cambia por completo:
  - si `BedroomLightOn == false`: aparece el monstruo y bloquea la interacción;
  - si `BedroomLightOn == true`: no aparece el monstruo y la llave puede ser obtenida;
  - si el monstruo ya apareció y luego se enciende la luz en la Realidad Normal, el monstruo desaparece al volver al Otro Lado.

**Resultado clave:**

Esta es la mecánica principal de la Room: la amenaza no se activa “por estar en Otro Lado”, sino por abrir el armario en esa realidad con la luz apagada.

---

### 3.4 WardrobeKey

```text
id: "wardrobe_key"
displayName: "Wardrobe Key"
interactionType: Pickup
itemId: "library_key"
visibleInNormalReality: false
visibleInOtherReality: true
requiresCondition: WardrobeOpened && BedroomLightOn
resultFlag: LibraryKeyFound
consumeAfterUse: true
```

**Propósito:**

- esconder la llave de la librería en el Otro Lado;
- convertir el armario en el punto de riesgo y recompensa de la Room;
- dar una razón clara para volver a la habitación y resolver la amenaza.

**Reglas técnicas:**

- En la Realidad Normal no debería verse.
- En el Otro Lado sólo debe aparecer si el armario ha sido abierto y la luz de la habitación está encendida.
- Si el monstruo está activo, la llave no debe volverse visible ni interactuable.
- Al recogerla, se activa `LibraryKeyFound = true`.

---

### 3.5 BedroomExit

```text
id: "bedroom_exit"
displayName: "Bedroom Exit"
interactionType: Transition
linkedRoomId: "hallway"
visibleInNormalReality: true
visibleInOtherReality: true (pero inaccesible)
```

**Propósito:**

- salir de la habitación y volver al corredor principal;
- mantener la continuidad del recorrido;
- no convertir la Bedroom en una zona aislada.

---

### 3.6 Window

```text
id: "window"
displayName: "Window"
interactionType: Examine
visibleInNormalReality: true
visibleInOtherReality: false
```

**Propósito:**

- servir como elemento de lectura narrativa;
- reforzar la sensación de que el Otro Lado ya no es un “mundo disponible” sino una réplica distorsionada del espacio.

**Reglas técnicas:**

- Puede mantenerse como interactable de observación.
- En el Otro Lado, la ventana debe estar tapiada o bloqueada.
- La lógica no necesita complejidad: solo debe verse claramente que la realidad cambió.

---

### 3.7 WardrobeMonster / ThreatBlocker

```text
id: "wardrobe_monster"
displayName: "Monster"
interactionType: StateTrigger
visibleInNormalReality: false
visibleInOtherReality: true
resultFlag: MonsterVisible
```

**Propósito:**

- representar la amenaza específica que bloquea la interacción cuando se abre el armario en el Otro Lado sin luz.
- actuar como bloqueo visual y de progresión, no como enemigo con IA compleja.

**Reglas técnicas:**

- El monstruo no aparece por defecto en el Otro Lado.
- Sólo se activa cuando el jugador abre el armario en esa realidad y la luz está apagada.
- Si la luz se enciende en la Realidad Normal, el monstruo desaparece al volver al Otro Lado.
- El monstruo bloquea la interacción del armario y la obtención de la llave mientras esté activo.

---

### 3.8 BedroomComputer

```text
id: "bedroom_computer"
displayName: "Computer"
interactionType: MultiPart
children:
  - "computer_monitor"
  - "computer_tower"
stateFlags:
  - BedroomComputerPowered
  - FloppyInserted
  - BasementCodeUnlocked
```

**Propósito:**

- cerrar la progresión de la Library con un sistema de acceso simple y narrativo;
- convertir el `Disquete` en una recompensa tangible del misterio de la biblioteca;
- dar un primer “código” útil para el Basement sin convertirlo en un puzzle complejo.

**Reglas técnicas:**

- El objeto se compone de dos zonas claramente separadas: `computer_tower` y `computer_monitor`.
- La `computer_tower` es la parte que enciende la máquina y acepta el `Floppy Disk`.
- La `computer_monitor` sólo muestra información si la máquina está encendida y el disco está insertado.
- La pantalla puede enciende/apagarse sin disco como feedback de vida del equipo.
- El disco no puede insertarse si la torre está apagada.
- El código del `Basement` se entrega solo cuando la torre está encendida y el floppy está insertado.

**Regla de flujo MVP:**

```text
If tower clicked and computer is off
    computer turns on
    monitor becomes active

If tower clicked while on and no disk inserted
    monitor toggles power state ON/OFF

If disk inserted while tower is on
    FloppyInserted = true
    BasementCodeUnlocked = true
    monitor displays code or clue

If disk removed
    FloppyInserted = false
    monitor returns to neutral state
```

**Recomendación técnica:**

- Mantener el ordenado como un `Interactable` de dos partes, no como un sistema completo de ordenador.
- No hacer UI compleja ni minijuego real. Un texto simple sobre la pantalla o un panel de feedback es suficiente.
- El importante es la lógica de “encender -> insertar -> recibir código”, no la simulación de PC realista.

---

### 3.9 Cama / Bed

- **Narrativa:** la cama representa un lugar de descanso, pero también de seguridad. El protagonista la usó para refugiarse de sus pesares. El lugar donde comenzó a crearse su propia realidad. La realidad del Otro Lado.

- **Id:** "bed"
- **Nombre:** "Bed"
- **Descripción:** La cama del protagonista, un lugar de descanso y seguridad.
- **Tipo Interacción:** `Examine`
  - **Texto en Mundo Normal:** "La cama parece cómoda y segura, un refugio del mundo exterior."
  - **Texto en Otro Lado:** "La cama está húmeda y fría. Húmedo por tristeza, y frío por soledad."
- **Existe:** en ambos mundos

---

### 3.10 Poster 1

- **Narrativa:** un póster en la pared que refleja los intereses o recuerdos del protagonista. Se asemeja a un Súper Héroe que el protagonista admiraba en su infancia, y que disfrutó junto con su padre.
- **Id:** "poster_1"
- **Nombre:** "Super Hero Poster"
- **Descripción:**
  - **Mundo Normal:** "Un póster que decora la habitación, muestra a un Súper Héroe con el pelo amarillo."
  - **Otro Lado:** "El póster parece descolorido y triste."
- **Tipo Interacción:** `Examine`
- **Existe:** en ambos mundos

---

## 4. Items del Room

### 4.1 Flashlight

```text
ItemData
- id: "flashlight"
- displayName: "Flashlight"
- type: Tool
- inventoryMode: PermanentUI
- canToggle: true
```

#### Reglas

- Debe aparecer en la UI como acceso rápido.
- No debe entrar al inventario clásico.
- Debe activarse siempre que el jugador quiera iluminar la habitación.

### 4.2 LibraryKey

```text
ItemData
- id: "library_key"
- displayName: "Library Key"
- type: Key
- inventoryMode: Standard
- useContext: "library_door"
```

**Reglas:**

- Recolección secundaria, pero importante para continuidad.
- Debe relacionarse con la futura biblioteca y con la lógica del armario.

---

## 5. Flags y estado de progresión

| Flag | Descripción | Origen |
| ------ | ------------- | -------- |
| BedroomLightOn | La luz de la habitación está encendida | `roof-lamp` |
| FlashlightUnlocked | Se ha recogido la linterna | `flashlight_pickup` |
| WardrobeOpened | El jugador ha abierto el armario | `wardrobe` |
| MonsterVisible | El monstruo está bloqueando la interacción | `wardrobe_monster` |
| LibraryKeyFound | Se ha recogido la llave de la librería | `wardrobe_key` |
| BedroomComputerPowered | La torre del ordenador está encendida | `bedroom_computer.tower` |
| FloppyInserted | El disquete está insertado en el ordenador | `bedroom_computer` |
| BasementCodeUnlocked | Se ha mostrado el código del Basement | `bedroom_computer.monitor` |

### Sincronización visual en Restart

Las flags son la fuente de verdad del estado de Bedroom. Al cargar la room,
`RoomManager` debe reconstruir los controladores visuales desde:

- `BedroomLightOn` -> estado del sprite de `CeilingLamp`;
- `BedroomWardrobeOpened` -> `WardrobeController.IsOpen` y hitboxes abiertas;
- `BedroomComputerPowered` -> estado visual y lógico de la torre;
- `BedroomComputerDiskInserted` -> estado del flujo de disquete/código.

`GameManager.InitializeMVP()` limpia estas flags durante Restart, pero los
GameObjects de `Main.unity` permanecen vivos. Por ello no basta con resetear
datos: la sincronización visual debe ejecutarse cada vez que Bedroom entra en
carga.

Resultado esperado tras Restart:

- lámpara apagada;
- armario cerrado;
- torre y monitor apagados;
- disquete no insertado;
- `InteractionManager` sin la llave marcada como consumida;
- `library_key` oculta hasta cumplir de nuevo luz encendida + armario abierto
  en Other Side.

**Regla técnica sugerida:**

```text
If currentReality == OtherSide
    If WardrobeOpened == true and BedroomLightOn == false
        MonsterVisible = true
        WardrobeKey cannot be interacted with

    If WardrobeOpened == true and BedroomLightOn == true
        MonsterVisible = false
        WardrobeKey becomes interactable

If currentReality == Normal and BedroomLightOn == true
    MonsterVisible = false
```

La lógica debe ser simple y legible. El monstruo no es un enemigo general; es una restricción de armario.

---

## 6. Sistema de bloqueo y resolución (sin salud)

**Regla de MVP:**

- No se incluye salud ni cordura por ahora.
- El monstruo no daña; simplemente bloquea la interacción y obliga al jugador a resolver la luz.

**Flujo exacto:**

```text
Player opens Wardrobe in Normal
→ nothing happens

Player switches to OtherSide
→ opens Wardrobe with light OFF
→ MonsterVisible = true
→ key hidden / blocked

Player returns to Normal
→ turns on roof-lamp
→ returns to OtherSide
→ MonsterVisible = false
→ key becomes visible

Player picks up key
→ LibraryKeyFound = true
```

Esto mantiene la Room clara, peligrosa y manejable sin sobrecargar el sistema.

---

## 7. Reglas de visibilidad por realidad

### Normal Reality

- `roof-lamp` visible
- `flashlight_pickup` visible
- `wardrobe` visible
- `window` visible
- `wardrobe_key` oculto
- `wardrobe_monster` oculto
- `bedroom_exit` visible

### Other Side

- `roof-lamp` visible, pero no usable para encenderla
- `flashlight_pickup` oculto
- `wardrobe` visible
- `window` bloqueada / tapiada
- `wardrobe_key` oculto hasta que la luz esté encendida
- `wardrobe_monster` activo solo cuando el armario se abre con la luz apagada
- `bedroom_exit` visible pero inaccesible

La clave aquí es que la habitación mantenga la misma composición general, pero cambie el estado emocional y la lógica del riesgo.

---

## 8. Flujo técnico

```text
Load Room bedroom
→ player enters room in Normal
→ finds flashlight and picks it up
→ flashlight becomes permanent UI tool
→ player turns on roof-lamp in Normal
→ player switches to OtherSide
→ opens wardrobe
→ if lamp is ON: no monster, key can appear
→ if roof-lamp is OFF: monster appears and blocks the interaction
→ player returns to Normal and turns roof-lamp on
→ returns to OtherSide
→ monster disappears
→ key becomes collectible
→ player picks up Library Key
→ player keeps exploring the Library and finds Worn Book
→ player recovers Floppy Disk from inside the Worn Book
→ player returns to Bedroom
→ powers on computer tower
→ inserts floppy
→ monitor displays Basement Code / clue
→ progression loop closes with the hidden secret door / cellar reveal
```

---

## 9. MVP Scope recomendado

### Mantener

- bedroom as a real memory room
- flashlight as permanent UI tool
- lamp as main safety trigger
- wardrobe as central interactable
- monster blocking only via wardrobe in OtherSide
- computer as a two-part reveal object with tower + monitor
- floppy disk as progression reward coming from the Library mystery
- no health system in this iteration

### Simplificar

- sin batería
- sin varias fases del monstruo
- sin amenaza persistente fuera del armario
- sin muerte instantánea o sistemas de daño
- sin “simulación real” completa del ordenador

### Dejar fuera del MVP

- más de un tipo de monstruo
- puzzles adicionales dentro de la habitación
- más de una ruta de salida
- animaciones complejas de amenaza
- sistema complejo de archivos / interfaces / teclado / ratón

---

## 10. Estructura sugerida en escena

```text
Bedroom
├── Visuals
│   ├── BackgroundNormal
│   └── BackgroundOther
├── Interactables
│   ├── BedroomLamp
│   ├── FlashlightPickup
│   ├── Wardrobe
│   ├── WardrobeKey
│   ├── BedroomComputer
│   │   ├── ComputerTower
│   │   └── ComputerMonitor
│   ├── Window
│   ├── BedroomExit
│   └── WardrobeMonster
├── UI
│   ├── FlashlightButton
│   └── ComputerFeedbackText
```

Esta estructura deja la room muy clara: visual + interactable principal + bloqueo + herramienta permanente.

---

## 11. Resumen técnico

La Bedroom es la Room de memoria, presión psicológica y resolución de peligro. Desde el punto de vista técnico, es la primera zona que combina:

- una herramienta permanente en UI;
- una luz con activación restringida al Mundo Normal;
- un armario como punto de tensión y lógica de progresión;
- un monstruo que bloquea solo al abrir el armario en el Otro Lado sin luz;
- una llave clave escondida en la solución del problema.

Es una Room muy útil para el MVP porque tiene lógica clara, riesgo legible y un objetivo específico sin necesidad de sobrecargar el sistema.
