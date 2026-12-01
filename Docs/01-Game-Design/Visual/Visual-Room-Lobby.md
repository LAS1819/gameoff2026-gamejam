# Game Off 2026 - VESTÍBULO

> **Estado `0.1.9-proto`:** referencia de arte de Lobby. Las listas de props no
> existentes son backlog visual histórico, no requisitos de entrega.

- Versión 0.2 - Diseño Visual
- Creado: 03/11/2026
- Actualizado: 05/11/2026

---

## 1. Objetivo del escenario

El Vestíbulo es la primera localización del juego.

Su objetivo principal es:

- Introducir la ambientación.
- Establecer el tono de terror psicológico.
- Enseñar la exploración básica.
- Introducir el primer objeto clave.
- Presentar la puerta cerrada que bloquea el avance.
- Funcionar como zona segura antes de introducir SHIFT.

El jugador debe comprender inmediatamente:

- Dónde está.
- Qué puede examinar.
- Que existe una salida bloqueada.
- Que necesita encontrar algo para continuar.

---

## 2. Composición general

### Cámara

- Cámara fija.
- Fondo único de 640x360.
- Sin desplazamiento.
- Sin movimiento de cámara.
- Sin personaje visible.

### Encuadre

La cámara muestra el vestíbulo principal del edificio liminal desde una posición ligeramente elevada y frontal. Su diseño puede recordar a recepción hotelera, residencial o hospitalaria sin identificarlo como ninguna de ellas.

Distribución aproximada:

```plaintext
┌───────────────────────────────┐
│                               │
│       Escalera Principal      │
│                               │
│                               │
│ Recepción       Puerta Oeste  │
│                               │
│                               │
│      Zona Central             │
│                               │
│ Banco          Puerta Interior│
│               (Bloqueada)     │
└───────────────────────────────┘
```

La puerta interior debe destacar visualmente porque constituye el objetivo principal de la sala.

---

## 3. Historia ambiental

El vestíbulo debe sugerir que el edificio lleva mucho tiempo fuera de toda realidad convencional.

Elementos recomendados:

- Mostrador de recepción deteriorado.
- Archivadores antiguos.
- Carteles y señales ambiguas, sin especificar su función original.
- Baldosas rotas.
- Banco de espera.
- Reloj de pared detenido.
- Fotografías antiguas.
- Papeles dispersos.
- Lámpara principal averiada.

El jugador debe percibir abandono y decadencia, no destrucción extrema. 【3-b28a99】【2-0e443a】

---

## 4. Paleta visual

### Realidad Normal

Colores dominantes:

- Marrón oscuro.
- Gris envejecido.
- Verde apagado, grisáceo o ceniza.
- Amarillo sucio.

Sensación:

- Edificio abandonado.
- Tristeza.
- Soledad.
- Melancolía.

### Iluminación

- Luz tenue procedente de ventanas laterales.
- Sombras suaves.
- Algunas zonas parcialmente oscuras.
- Una lámpara parpadeando de forma ocasional.

---

## 5. Interactivos principales

### [x] Llave del Personal - Staff Key

Función:

- Primer objeto recogible del juego.

Ubicación visual recomendada:

- Encima del mostrador.
- Parcialmente oculta entre documentos.
- Visible pero no obvia.

Objetivo:

- Obligar al jugador a examinar el entorno.

---

### [x] Puerta Interior - Interior Door

Función:

- Bloquea el acceso al Pasillo Principal.

Estado inicial:

- Cerrada.

Tras usar la llave:

- Se desbloquea.
- Permite continuar la progresión principal.

Visualmente debe destacar mediante:

- Mayor iluminación.
- Contraste de color.
- Diseño reconocible.

---

### [x] Mostrador de Recepción - Reception Desk

Tipo:

- Objeto de observación.

Propósito:

- Proporcionar información ambiental.
- Introducir la narrativa del edificio liminal.

---

### [x] Fotografías Antiguas - Old Photographs

Tipo:

- Elementos de observación.

Propósito:

- Insinuar acontecimientos pasados.
- Generar preguntas narrativas.

---

## 6. Producción artística

### Nivel de detalle

No crear un fondo extremadamente complejo.

Prioridad:

- Siluetas claras.
- Buena lectura visual.
- Objetos interactivos identificables.

Recordatorio:

> Si un detalle no aporta interacción, historia o atmósfera, simplificarlo.

---

## 7. Versión "Otro Lado" <- No tiene versión "OTRO LADO"

La geometría debe mantenerse prácticamente igual.

Reutilización objetivo:

70%-90% del fondo original.

### Cambios visuales

- Oscurecimiento general.
- Dominio de morados y azules.
- Sombras más agresivas.
- Aparición de símbolos extraños.
- Grietas imposibles.
- Manchas oscuras en paredes.
- Fotografías distorsionadas.
- Recepción parcialmente cubierta por materia orgánica.

Sensación:

- Realidad corrupta.
- Hostilidad.
- Inestabilidad.

### Elementos nuevos

- Marcas rituales.
- Formas ambiguas en las paredes.
- Ojos o figuras sugeridas por manchas y sombras.
- Objetos parcialmente ausentes.

Sin introducir todavía amenazas directas.

El Vestíbulo sigue siendo una zona relativamente segura.

---

## 8. Checklist del fondo

### Obligatorio

- [x] Recepción
- [x] Puerta interior bloqueada
- [x] Llave del personal
- [ ] Banco de espera
- [ ] Carteles médicos
- [x] Fotografías antiguas
- [ ] Ventanas laterales
- [ ] Suelo deteriorado
- [ ] Iluminación principal

### Opcional

- [ ] Archivadores
- [ ] Silla abandonada
- [ ] Papeles dispersos
- [ ] Máquina de fichas médica
- [ ] Reloj parado

---

## Concepto Visual

Vestíbulo de un edificio liminal abandonado, pixel art HD, cámara fija frontal, recepción deteriorada, puerta interior bloqueada al fondo, banco de espera, fotografías antiguas, iluminación tenue, tonos marrones, verdes apagados y grises envejecidos, mezcla ambigua de hotel, residencia y hospital sin identificar ninguna función concreta, atmósfera melancólica y misteriosa, aventura gráfica de terror psicológico de los años 90 reinterpretada con presentación moderna, composición clara para objetos interactivos, resolución base 640x360.
