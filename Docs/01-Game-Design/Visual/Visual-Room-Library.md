# Game Off 2026 - HABITACIÓN / LIBRARY

> **Estado `0.1.9-proto`:** referencia visual de Library. Los props y
> decoraciones marcados como pendientes son opcionales frente a la progresión
> ya implementada.

- Versión 0.1 - Diseño Visual
- Creado: 15/11/2026
- Actualizado: 15/11/2026

---

## 1. Objetivo del escenario

La Library es la primera habitación que no solo avisa del cambio de realidad, sino que lo integra de forma narrativa y visual.

Su función visual es:

- representar el edificio como un archivo de recuerdos;
- hacer que el espacio se sienta ordenado, íntimo y artificialmente controlado;
- reforzar la sensación de que la memoria no es estable;
- convertir la estantería y el libro central en ejes de progresión y narrativa;
- preparar la promesa del Basement sin abrir la nueva zona todavía.

El jugador debe entender enseguida:

- que está en un sitio de archivo, no de ocio o descanso;
- que el espacio se comporta como una memoria organizada;
- que los libros no son inocentes: guardan versiones distintas del pasado;
- que la verdad del lugar está “escrita” en el orden de las cosas.

---

## 2. Composición general

### Cámara

- Cámara fija.
- Fondo de 640x360.
- Sin desplazamiento.
- Sin personaje visible.
- Vista frontal y ligeramente elevada, como una habitación de estudio o archivo.

### Encuadre

La Library debe sentirse clara, ordenada y un poco claustrofóbica. No tiene que ser grande ni compleja, pero debe leer como un sitio diseñado para guardar recuerdos.

Distribución aproximada:

```plaintext
┌──────────────────────────────────────────────┐
│                                              │
│      Estanterías / libros / memoria          │
│                                              │
│       Mesa / detalle / objeto central        │
│                                              │
│        Libro desgastado / foco narrativo     │
│                                              │
│       Puerta de salida / acceso secreto      │
│                                              │
└──────────────────────────────────────────────┘
```

La composición debe priorizar la legibilidad del objeto central y la lectura del espacio como archivo.

---

## 3. Historia ambiental

La Library debe sugerir que el edificio es un lugar de recuerdos archivados y revisados.

### Elementos recomendados

- estanterías altas de madera vieja;
- varios libros con lomos visibles;
- polvo, marcas de humedad, desgaste leve;
- mesas de lectura, cajones o armarios de archivo;
- detalles de papel, notas, etiquetas, huecos vacíos;
- un libro desgastado como centro visual de la habitación;
- un hueco o pseudo-orden en la estantería que sugiera la ausencia de algo.

La tensión no viene de monstruos ni de caos, sino de que todo el espacio parece estar tratando de ocultar una verdad.

---

## 4. Paleta visual

### Realidad Normal

Colores dominantes:

- marrones apagados;
- verdes y grises desaturados;
- beige envejecido;
- tonos de papel viejo;
- una luz cálida y ligeramente sucia.

Sensación:

- orden;
- nostalgia;
- memoria controlada;
- calma casi artificial.

### El Otro Lado

Colores dominantes:

- morado muy oscuro;
- azul profundo;
- negro mate;
- gris helado y casi blanco;
- acentos rojizos o amarillos muy bajos.

Sensación:

- deformación;
- distorsión del recuerdo;
- sensación de que la verdad se escribe encima de lo que se ve;
- tensión silenciosa.

### Iluminación

La Biblioteca debería poder mantener una luz general muy controlada, pero con una diferencia clara entre realidades.

- Realidad Normal: luz vista, más cálida, más “vivida”.
- Otro Lado: luz más rara, más fría y más distante, como si la habitación estuviera siendo revisada por otra consciencia.

La diferencia debe ser clara sin que el espacio pierda su legibilidad.

---

## 5. Interactivos principales

### Estanterías de memoria

Función:

- aportar identidad visual a la Room;
- reforzar el canon de la memoria y del archivo;
- sugerir que cada libro es una versión del recuerdo del protagonista.

Visualmente:

- deben ser grandes, reconocibles y ordenadas;
- la composición puede ser una pared de libros con uno o dos puntos de foco;
- en El Otro Lado, los lomos, títulos o posiciones deben cambiar ligeramente para sugerir que la historia ya no es la misma.

Importante:

- no hace falta un gran número de libros interactivos;
- basta con 1-2 zonas visualmente fuertes y 2-3 libros clave.

---

### Libro desgastado / Worn Book

Función:

- objeto central de la habitación;
- elemento narrativo y gameplay del puzzle principal;
- revela o guarda el item oculto;
- convierte la Room en una prueba de memoria y manipulación.

Visualmente:

- debe ser un libro visible, un poco más viejo y más usado que los demás;
- puede tener una banda, un cierre, una nota o una marca específica;
- la diferencia entre realidades debe ser visible a simple vista: más desgastado, más torcido o con un texto que cambia.

No debe ser un “libro cualquiera”; debe leerse como el punto de verdad de la Room.

---

### Estantería especial / Special Shelf

Función:

- convertir el libro en un elemento de resolución del secreto;
- sugerir que el espacio se reorganiza cuando se cambia de realidad;
- preparar la revelación del acceso al Basement.

Visualmente:

- debe tener una disposición ligeramente distinta a las demás;
- puede estar ligeramente vacía, rota o con un hueco sospechoso;
- debe ser el punto donde el jugador entiende: “algo falta aquí”.

Importante:

- no tiene que ser un objeto narrativo demasiado complicado;
- basta con un hueco, un nombre distinto o una alineación rara.

---

### Puerta del Basement / Basement Door

Función:

- ser un teaser del siguiente bloque del proyecto;
- ofrecer una promesa clara de que hay otra zona más allá de lo que se ve;
- reforzar la idea de que la Room es una pieza de una progresión mayor.

Visualmente:

- debe aparecer solo después de la lógica correcta de la room;
- en la Realidad Normal puede ser un simple “hueco o sombra” sin resolverse del todo;
- en El Otro Lado puede mostrarse más claramente, como un acceso real en la pared o en la estantería.

La puerta no debe ser un gran elemento completo; debe ser una insinuación visual efectiva.

---

### Salida a Hallway

Función:

- cerrar la loop visual de la room;
- mantener la sensación de espacio conectado;
- devolver al jugador a la lógica del edificio.

Visualmente:

- debe leerse como una salida clara y reconocible;
- no importa si no está decorada con detalle, pero sí debe ser legible y narrativa.

---

## 6. Estados visuales por realidad

**Realidad Normal:**

- orden visual claro;
- libros con lomos legibles;
- ambiente más estable y relativamente tranquilo;
- el libro desgastado es destacable, pero no imposible de ignorar;
- la habitación parece “vivida” y archivada, no perturbada.

**El Otro Lado:**

- la misma estructura mantiene su forma, pero se desordena por la percepción;
- algunos títulos cambian o son ilegibles;
- la estantería especial se vuelve más visible o más evidente;
- el espacio se siente manipulado, como si la memoria estuviera reorganizándose;
- el secreto de la room se vuelve legible sin necesidad de “revelar” demasiado.

La clave es que ambos estados compartan la misma base arquitectónica. Si se cambia la composición entera, la Room perderá fuerza narrativa.

---

## 7. Puntos de lectura rápida

La Library ha de ser legible en menos de un segundo desde la cámara fija. Para ello, conviene reforzar 3 puntos visuales muy claros:

- el `Worn Book` debe ser la primera lectura de la sala: el jugador lo detecta como el foco principal;
- la `Special Shelf` debe diferenciarse ligeramente del resto para sugerir que algo falta o cambia;
- la puerta del `Basement` debe aparecer solo cuando la lógica de la room ya ha sido resuelta, para no saturar la escena ni romper la claridad del espacio.

Estos tres puntos deberían funcionar como anclas casi instantáneas de la Room.

---

## 8. Identidad visual de la Room

La Library debe ser una habitación de:

- memoria;
- archivo;
- orden y ocultación;
- relación paterna y rememorización;
- verdad distorsionada;
- silencio con tensión.

No debe sentirse:

- una biblioteca enorme;
- una sala llena de puzzles visuales;
- un espacio caótico o aleatorio;
- un lugar “bonito” sin conflicto narrativo.

Debe sugerir que todo aquello que está allí fue cuidado, guardado y después reescrito.

---

## 9. Reglas de producción

### Mantener

- 1 composición central clara;
- 1 objeto visual principal fuerte (libro);
- 1 secreto espacial sugerido;
- reutilización del 70-90% del art del escenario entre realidades;
- una identidad visual clara y legible desde el primer vistazo.

### Simplificar

- no hacer docenas de libros distintos;
- no saturar la sala con objetos secundarios;
- evitar demasiados textos o mensajes visuales;
- limitar los cambios visuales a elementos clave del espacio.

### Descartar por ahora

- estanterías enormes y complejas;
- muchos elementos interactivos visibles;
- un zoom cinematográfico o un diseño demasiado “premium”;
- una reescritura total del fondo entre realidades sin mantener la base.

---

## 10. Checklist mínimo de producción

- [ ] definir una composición base sin ruido visual
- [ ] diseñar la silueta del libro desgastado
- [ ] crear la estantería principal y la estantería especial
- [ ] establecer una paleta clara de Normal / Otro Lado
- [ ] definir color y iluminación de la puerta del Basement
- [ ] asegurar que el secreto de la room se comprenda sin texto explicativo
- [ ] validar que la room se lee bien en 1 segundo desde la cámara fija

---

## 11. Resumen corto

La Library debe sentirse como un archivo de recuerdos, no como una biblioteca. Su fuerza visual no está en la cantidad de elementos, sino en la claridad de su identidad: estanterías ordenadas, un libro desgastado como eje narrativo y una realidad alterada que revela que el pasado no está intacto. La Room debe ser legible, emocional y funcional; un espacio pequeño pero memorable.
