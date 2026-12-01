# Room Basement — Technical Spec

> **Estado `0.1.8-proto`:** el flujo, el puzzle base y la linterna activa están
> implementados. La especificación completa está
> en [TD-Lighting-System.md](../../TD-Lighting-System.md).

- Versión 0.4
- Creado: 17/11/2026
- Actualizado: 27/11/2026

---

## 1. Objetivo de la Room

El `Basement` es la primera `Room` donde la linterna deja de ser meramente un icono y se convierte en una condición de juego real.

Su función técnica es:

- aplicar una intensidad global muy baja para reforzar la sensación de oscuridad;
- habilitar la linterna solo en rooms permitidas (MVP: `basement`);
- bloquear `Use` crítico si el jugador no tiene la linterna encendida;
- ofrecer una evidencia narrativa clara, sin convertir la room en un bloque de contenido pesado;
- mantener una amenaza bloqueadora, pero sin IA ni combate complejo.

### Estado de implementación

La fase base incluye puzzle, vapor, manifestación y transiciones.
El Bloque 5 añade sobre esa base el gating por linterna y la luz global; no
modifica la secuencia ni crea una nueva Room.

---

## 2. Definición de RoomData (MVP)

```text
RoomData
- id: "basement"
- displayName: "Basement"
- connectedRoomIds: ["library"]
- interactables:
  - storage_shelf_left
  - storage_shelf_right
  - personal_effects_box
  - pressure_release_valve
  - ambulance_lights
  - library_exit_door
  - forest_exit_door
  - denial_manifestation
- lightingProfile:
  - normalGlobalLightIntensity: 0.06
  - otherSideGlobalLightIntensity: 0.045
  - lanternAllowed: true
- narrativeGoal: "Break denial through evidence and pressure release"
```

### Estado inicial

- Reality: Normal
- Luz global muy baja, suficiente para orientación, no para lectura detallada.
- `LanternAllowed = true` en esta room.
- `FlashlightActive = false` al entrar.
- El jugador puede explorar, pero la verdad solo se entiende con la linterna encendida.
- La `Manifestación de Negación` sólo aparece cuando la presión no se ha resuelto y el jugador intenta avanzar sin condiciones correctas.

---

## 3. Contrato técnico de luz por Room

### 3.1 Regla general

No usar lógica automática basada solo en un umbral de intensidad. El sistema debe seguir un patrón explícito por room, igual que SHIFT:

- el `RoomManager` informa la room activa;
- el `LanternController` aplica el perfil configurado para room y realidad;
- valida posesión y estado antes de activar el `Light2D`;
- si la room no permite linterna, se fuerza `FlashlightActive = false`.

### 3.2 Estructura sugerida

```text
RoomLightingProfile
- roomId
- globalLightIntensity (0..1)
- lanternAllowed (bool)
```

### 3.3 Valor recomendado

Para el `Basement`:

- `normalGlobalLightIntensity = 0.06`
- `otherSideGlobalLightIntensity = 0.045`
- linterna activa: suma `0.32` Normal / `0.26` Other Side
- rango de ajuste para playtest: Normal 0.04-0.08 apagada, 0.34-0.42 encendida

Esto refuerza la oscuridad visual, pero sigue siendo un complemento del gating por room y no la única regla.

---

## 4. Linterna con Global Light 2D

```text
LanternController (runtime)
- input: toggle (HUD + F)
- checks: HasFlashlight && LanternAllowed(currentRoom)
- state: FlashlightActive
- light source: Global Light 2D
- active profile: improved Basement intensity and color
```

### Reglas del MVP

- sólo puede encenderse si el jugador ya obtuvo la `Linterna` en `Bedroom`;
- si cambia a una room sin permiso, la linterna se desactiva automáticamente;
- no incluye batería ni desgaste durante esta iteración;
- la versión básica modifica la intensidad y el color de la luz global;
- el seguimiento de cursor queda diferido.

---

## 5. Interactables principales

### 5.1 StorageShelfLeft

```text
id: "storage_shelf_left"
displayName: "Storage Shelves"
interactionType: Examine
visibleInNormalReality: true
visibleInOtherReality: false
resultFlag: BasementShelfLeftExplored
```

**Propósito:**

- introducir la sensación de almacenamiento caótico y emocional;
- ocultar la evidencia y la pieza de progreso (`valve_handle` en `personal_effects_box`);
- reforzar que el espacio está lleno de recuerdos rechazados.

**Regla técnica:**

- sin linterna activa, la descripción del espacio es confusa;
- con linterna, la caja y la pieza comienzan a ser legibles.

**Visual:** `sprite-basement-storage-shelf-left.png` ✅ <- de momento, usamos el mismo sprite que para `StorageShelfRight`.

---

### 5.2 StorageShelfRight

```text
id: "storage_shelf_right"
displayName: "Storage Shelves"
interactionType: Examine
visibleInNormalReality: true
visibleInOtherReality: true
resultFlag: BasementShelfRightExplored
```

**Propósito:**

- introducir la sensación de almacenamiento caótico y emocional;
- reforzar que el espacio está lleno de recuerdos rechazados.

**Regla técnica:**

- sin linterna activa, la descripción del espacio es confusa;
- con linterna, los elementos cobran claridad y se vuelven legibles.

**Visual:** `sprite-basement-storage-shelf-right.png` ✅ <- de momento, usamos el mismo sprite que para `StorageShelfLeft`.

---

### 5.3 PersonalEffectsBox

```text
id: "personal_effects_box"
displayName: "Personal Effects Box"
interactionType: Use
visibleInNormalReality: true
visibleInOtherReality: true
resultFlag: BasementEvidenceFound
```

**Propósito:**

- ser la evidencia principal de la `Room`. Contiene la `Valve Handle` en su interior;
- materializar la incoherencia de la historia del protagonista;
- ofrecer la primera “prueba” clara de que la mentira ya no es una teoría.

**Regla técnica:**

- se ve en `Normal` y en `Other Side`;
- al usarla en `Normal`, no entrega item (solo feedback narrativo);
- al usarla en `Other Side`, añade `ValveHandle` al inventario y activa `ValveHandleFound`;
- la caja sigue visible como evidencia; no se consume.
- sólo entrega la manivela una vez;
- si el inventario o `ValveHandleFound` indican que ya fue recogida, informa
  que la caja está vacía y no crea un segundo item;
- `BasementEvidenceFound` identifica la evidencia principal y puede activarse
  al usar la caja sin depender del resultado de recolección.

**Visual:**

- **Mundo Normal:** `sprite-basement-personal-effects-box-normal`
- **Otra Realidad:** `sprite-basement-personal-effects-box-other`
- **Sprite Sheet:** `spritesheet-basement-personal-effects-box.png` ✅

---

### 5.4 Pipelines

```text
id: "pipelines"
displayName: "Pipelines"
interactionType: Examine
visibleInNormalReality: true
visibleInOtherReality: true
resultFlag: BasementPipelinesExplored
```

**Propósito:**

- mostrar la infraestructura que contiene la presión emocional y narrativa;
- reforzar la sensación de espacio mecánico y claustrofóbico;
- guiar al jugador hacia la necesidad de reparar el sistema.

**Regla técnica:**

- sin linterna activa, los contornos son borrosos y la información es parcial;
- con linterna, los detalles de las tuberías y su estado se vuelven legibles.

**Visual:**

- **Mundo Normal:** `sprite-basement-pipelines-normal.png`
- **Otra Realidad:** `sprite-basement-pipelines-other.png`
- **Sprite Sheet:** `spritesheet-basement-pipelines.png` ✅

---

### 5.5 ValveHandle

`ValveHandle` es un item de inventario obtenido al usar `PersonalEffectsBox` en `Other Side`.

**Regla técnica:**

- no existe como pickup separado en la room;
- al usarlo sobre `PressureReleaseValve`, se consume del inventario;
- el GameObject visual `ValveHandle` se activa junto a la válvula sólo tras el uso correcto;
- el interactable activo sigue siendo `PressureReleaseValve`.

**Visual:**

- **Mundo Normal:** `sprite-basement-valve-handle-normal.png` ✅

---

### 5.6 PressureReleaseValve

```text
id: "pressure_release_valve"
displayName: "Pressure Release Valve"
interactionType: Use
visibleInNormalReality: true
visibleInOtherReality: false
requiredItemId: "valve_handle"
consumeRequiredItemOnUse: true
resultFlags: 
  - PressureValveRepaired
  - SteamEnabled
requiresLantern: true
```

**Propósito:**

- es el centro de la resolución de la room;
- simboliza la liberación de una culpa o presión que ya no puede contenerse;
- activa la desaparición o retroceso de la `Manifestación de Negación`.

**Reglas técnicas:**

- sin `FlashlightActive == true`, el uso se bloquea con feedback textual;
- si falta la `valve_handle`, la interacción ofrece una pista pero no se resuelve;
- cuando se usa correctamente, se activa una reacción visual y sonora de alivio/descarga.

**Estado del Vapor:**

Cuando la válvula se activa correctamente:

- `SteamEnabled` = `true`
- Varias tuberías del `Otro Lado` comienzan a expulsar vapor a presión.
- El vapor se mantiene activo mientras las presión permanezca liberada.
- La `Manifestación de Negación` entra en estado de retirada o dispersión.

**Visual:**

- **Mundo Normal:** `sprite-basement-pressure-release-valve-normal.png` ✅ <- Sólo visible en `Normal Reality`
- **SteamPipes:** `spritesheet-basement-steam-pipes.png` ✅
  - **Animación Otro Lado:** 4 sprites en el `spritesheet-basement-steam-pipes.png`

---

### 5.7 AmbulanceLights

```text
id: "ambulance_lights"
displayName: "Ambulance Lights"
interactionType: Examine
visibleInNormalReality: false
visibleInOtherReality: true
resultFlag: AmbulanceMemoryTriggered
```

**Propósito:**

- activar recuerdos fragmentados del día del fallecimiento del padre;
- reforzar el vínculo emocional sin explicar completamente la tragedia;
- apoyar la sensación de que la historia del protagonista está haciendo crisis.

**Regla técnica:**

- solo aparecen en `Other Side`;
- no afectarán a la progresión principal;
- su texto debe ser evocador, no expositivo.

---

### 5.8 ForestExitDoor

```text
id: "forest_exit_door"
displayName: "Forest Exit Door"
interactionType: Examine
visibleInNormalReality: true
visibleInOtherReality: true
resultFlag: ForestExitUnlocked
```

**Propósito:**

- cerrar la room con un avance narrativo y funcional;
- no introducir más puzles ni rutas paralelas.

**Condición:**

- `PressureValveRepaired == true`;
- `SteamEnabled == true`;
- `DenialManifestationRejected == true`.
- Reality activa: `Normal`.

Aunque la salida quede desbloqueada al terminar la secuencia en `Other Side`,
el vapor bloquea el tránsito. La puerta no debe mostrarse ni procesarse en esa
realidad. El jugador debe volver a Normal antes de cargar Forest.

`ResolveForestExit` vuelve a comprobar las tres flags de progresión como
defensa frente a llamadas directas o bindings desactualizados.

**Visual:** No tiene visual, sólo es un colisionador que se activa tras cumplir las condiciones.

---

### 5.9 DenialManifestation

```text
id: "denial_manifestation"
displayName: "Denial Manifestation"
interactionType: StateTrigger
visibleInNormalReality: false
visibleInOtherReality: true
resultFlag: DenialManifestationVisible
```

**Propósito:**

- actuar como bloqueo emocional de la room;
- adaptar el patrón del `wardrobe-monster` al `Basement` sin convertirlo en combate;
- reforzar la idea de que la negación del protagonista es una fuerza activa.

**Regla técnica:**

- sólo aparece en `Other Side`;
- bloquea la salida mientras `PressureValveRepaired == false` o mientras el jugador intenta avanzar sin cumplir la condición;
- desaparece sólo al cambiar al `Other Side` después de reparar la válvula y activar `SteamEnabled`;
- la animación usa `DenialManifestationController` con 1.35 segundos de desvanecimiento, encogimiento y distorsión;
- el `SpriteRenderer` permanece activo durante toda la animación y el GO se desactiva al finalizar.

**Visual:** `spritesheet-basement-denial-manifestation.png` ✅ <- Dos sprites para la animación loop

---

### 5.10 LibraryExitDoor

```text
id: "library_exit_door"
displayName: "Library Exit Door"
interactionType: Transition
linkedRoomId: "Library"
visibleInNormalReality: true
visibleInOtherReality: true
```

**Propósito:**

- permitir la transición desde el sótano a la biblioteca

**Visual:** `sprite-basement-library-exit-door.png` ✅ <- Es un sprite de un mensaje con el texto "Back".

---

### 5.11 Caja de Herramientas / Toolbox (Memoria 05)

- **Narrativa:** la `Caja de Herramientas` representa un recuerdo del pasado, cuando su padre trabajaba de ferretero. También le recuerda sus últimos años con él, donde se dedicaba a cultivar todo tipo de plantas en un huerto ecológico comunitario, donde también era presidente.
- **Ubicación:** se ubicará en una leja de la estantería de la derecha (`right_shelf`).
- **Dificultad:** si no se dispone de la Linterna para alumbrar, no se podrá ver la `Caja de Herramientas`. Estará, pero no se podrá hacer gran cosa.

- **Id:** `toolbox`
- **Nombre:** `Toolbox`
- **Interacción:** `Examine`
  - **Textos:**
    - *Realidad Normal:* "Una caja de herramientas polvorienta. Parece que no se ha usado en años."
    - *Otra Realidad:* "La caja de herramientas brilla con un leve resplandor. Contiene recuerdos de un pasado activo y lleno de vida."
- **Visible en Realidad Normal:** `true`
- **Visible en Otra Realidad:** `true`
- **Interactuable en Realidad Normal:** `true`
- **Interactuable en Otra Realidad:** `true` <- Desbloquea la Memoria 05
- **Linterna requerida:** `true`

- **Sprites:** `spritesheet-basement-toolbox-v1.png`
  - 00: Caja de Herramientas en Realidad Normal. Algo oxidada y cerrada.
  - 01: Caja de Herramientas en Otra Realidad. Bastante oxidada, con formas extrañas del óxido, y abierta.

---

### 5.12 Caja con Tubos, Cables y Jeringas / Box with Tubes, Cables and Syringes

- **Narrativa:** la `Caja con Tubos, Cables y Jeringas` representa un recuerdo del pasado relacionado con el ingreso de su padre en la UCI, después de suceder lo que quiere olvidar. Recuerdos que ha intentado guardar en su memoria, dentro de una caja imaginaria.
- **Ubicación:** se ubicará en una leja de la estantería de la izquierda (`left_shelf`).

- **Id:** `box_with_tubes_cables_syringes`
- **Nombre:** `Box with Tubes, Cables and Syringes`
- **Interacción:** `Examine`
  - **Textos:**
    - *Realidad Normal:* "A box with tubes, cables and syringes. It seems it hasn't been used in years."
    - *Otra Realidad:* "The box glows with a faint light. It contains memories of a painful past."
- **Visible en Realidad Normal:** `true`
- **Visible en Otra Realidad:** `true`
- **Interactuable en Realidad Normal:** `true`
- **Interactuable en Otra Realidad:** `true`
- **Linterna requerida:** `true`

- **Sprite:** `sprite-basement-box-with-tubes-cables-syringes-v1.png` <- Caja con Tubos, Cables y Jeringas (sólo un sprite de momento)

---

#### Desbloqueo de Memoria 05

- La Memoria 05 sólo puede descubrirse en la Otra Realidad.
- Examinar la caja de herramientas en la Realidad Normal únicamente muestra su descripción.
- Examinar la caja de herramientas en la Otra Realidad activa la Memoria 05 si todavía no ha sido obtenida (permite seguir activando la Memoria para verla, pero no para contarla como descubierta nuevamente).
- Si no se dispone de la Linterna, la caja de herramientas no se puede examinar y la Memoria no podrá obtenerse.
- El `InteractableData` debe usar `id: toolbox` y `requiresLantern: true`.
- La caja permanece visible como prop; la Linterna controla si puede resolverse la interacción.

**Flags relacionadas:**

- `Memory_05`

---

## 6. Regla de interacción con oscuridad

Para mantener el sistema sin crear scripts ad hoc, el `InteractionManager` debe aceptar dos condiciones generales:

```text
If interactionType == Examine
    If interactable.requiresLantern == true and FlashlightActive == false
        show obscured description
    Else
        show full description

If interactionType == Use
    If interactable.requiresLantern == true and FlashlightActive == false
        deny interaction
        show feedback: "No puedes hacer esto a ciegas"
        trigger blocker if relevant
    Else
        resolve use normally
```

Esto permite que la room tenga lógica clara sin duplicar un comportamiento especial para cada objeto.

---

## 7. Flags y progreso

| Flag | Descripción | Origen |
| --- | --- | --- |
| BasementShelfLeftExplored | El almacén izquierdo ha sido revisado | `storage_shelf_left` |
| BasementShelfRightExplored | El almacén derecho ha sido revisado | `storage_shelf_right` |
| BasementEvidenceFound | La evidencia principal fue identificada | `personal_effects_box` |
| ValveHandleFound | La pieza de reparación fue localizada | `valve_handle` |
| PressureValveRepaired | La válvula se usa correctamente | `pressure_release_valve` |
| SteamEnabled | El sistema libera vapor en el `Otro Lado` | `pressure_release_valve` |
| DenialManifestationVisible | La manifestación bloquea la salida | `denial_manifestation` |
| DenialManifestationRejected | El vapor ha rechazado a la manifestación | `pressure_release_valve` |
| BasementCodeUsed | El código fue usado en el panel | `code_panel` |
| BasementExitUnlocked | La salida queda accesible | `basement_exit` |
| BasementResolved | Room completada | al cruzar los estados de evidencia + válvula |

### Regla de cierre

```text
If BasementEvidenceFound == true
   and PressureValveRepaired == true
   and SteamEnabled == true
then BasementResolved = true
```

---

## 8. Reglas narrativas de la room

- La room debe dar una sensación clara de “esto ya no es decoración”.
- El jugador debe entender que el sótano guarda lo que el protagonista intenta no aceptar.
- `Examine` sin linterna debe ser ambiguo, confuso y emocionalmente defensivo.
- `Examine` con linterna debe ser directo, concreto y doloroso.
- La salida no debe sentirse como una recompensa superficial: debe ser la consecuencia de que el personaje acepta una verdad que le duele.

---

## 9. VFX y SFX recomendados

Estos eventos son narrativos, no sistemas nuevos:

- `SteamBurst` en las tuberías;
- `DripEvent` puntual para dramatizar la humedad;
- `AmbulanceSirenFlash` en `Other Side`;
- ruido de presión y liberación en la válvula cuando se activa.

No conviene crear una “máquina de efectos” para todo. Una línea temporal minimalista y unos pocos triggers son suficientes.

### SteamBurst

Elemento visual principal del Basement.

**Implementación MVP:**

- 4 sprites reutilizables
- Animación en bucle
- Transparencia parcial
- Desplazamiento vertical lento
- Color blanco grisáceo
- Sin sistema de Partículas complejo (sin generar partículas individuales)

**Activación:**

- `PressureValveRepaired` == `true`
- `Reality` == `OtherSide`

**Objetivo:**

- Comunicar liberación de presión
- Reforzar la transformación del espacio
- Dirigir la atención hacia la desaparición de la `Manifestación de Negación`

---

## 10. Scope del MVP

### Mantener

- 1 evidencia central;
- 1 pieza de reparación;
- 1 activación principal (`PressureReleaseValve`);
- 1 bloqueo emocional (`DenialManifestation`);
- reglas de luz por room;
- 2-3 interacciones/importantes entre el inicio y la salida.

### Simplificar

- sin batería;
- sin persecución;
- sin IA compleja;
- sin más de una estructura de presión visible;
- sin añadir nuevas rutas o mini-bosses.

### Dejar fuera

- sistema de batería;
- combate o chase sequence;
- extensión del `Huerto`;
- lógica de varias cuerdas de progreso simultáneas.

---

## 11. Resumen técnico

El `Basement` debe implementarse como una `Room` de baja luz, de pocas interacciones y alto impacto emocional. La `Linterna` se vuelve una herramienta real en esta room, la `Caja de Efectos Personales` actúa como evidencia material, la `Manivela` ofrece la pieza de resolución y la `Válvula` cierra la arcada principal. La `Manifestación de Negación` funciona como bloqueo simbólico y psicológico, no como enemigo. Con esto, la room queda potente, compacta y alineada con la intención narrativa del proyecto.
