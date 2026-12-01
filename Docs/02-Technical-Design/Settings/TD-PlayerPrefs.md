# TD-PlayerPrefs - Persistencia local de Settings

- **Versión:** 1.0
- **Creado:** 2026-12-01
- **Estado:** Implementado para volúmenes de Audio

## 1. Objetivo

Definir cómo el prototipo usa `UnityEngine.PlayerPrefs` para conservar opciones
que deben sobrevivir al cierre del juego, sin mezclar preferencias de usuario
con el estado de progresión o las partidas.

En `0.1.8-proto` se usa únicamente para:

- volumen General;
- volumen de Music;
- volumen de SFX;
- volumen de Ambience.

No se usa para:

- inventario;
- flags de Rooms;
- posición del jugador;
- progreso de Memorias;
- estado de puzzles;
- nivel del Forest;
- desbloqueos temporales.

Ese estado debe vivir en memoria y en los sistemas `GameManager`,
`InventoryManager`, `RoomManager` y `InteractionManager`.

---

## 2. Ubicación física

Unity almacena las preferencias fuera del directorio del proyecto. El usuario
no debe borrar, copiar ni editar esos archivos manualmente.

Ubicaciones habituales:

| Plataforma | Almacenamiento |
| --- | --- |
| Windows | registro de usuario |
| WebGL | almacenamiento local del navegador |
| macOS | UserDefaults |
| Linux | archivo de configuración de usuario |

Cada combinación de aplicación/configuración puede separar los datos por
identificador de compañía, nombre de producto y versión de Unity.

---

## 3. Claves actuales

Las claves usan namespaces para evitar colisiones:

```text
SilentFeel.Volume.Master
SilentFeel.Volume.Music
SilentFeel.Volume.SFX
SilentFeel.Volume.Ambient
```

Tipos:

```text
float
```

Rango válido:

```text
0.0 - 1.0
```

Valor predeterminado:

```text
1.0
```

La UI presenta los valores como:

```text
0% - 100%
```

---

## 4. Lectura y escritura

La lectura se realiza al iniciar `AudioManager.Awake()`:

```csharp
masterVolume = Mathf.Clamp01(
    PlayerPrefs.GetFloat(MasterVolumePref, 1f));
```

La escritura se realiza al cambiar cada categoría:

```csharp
PlayerPrefs.SetFloat(MasterVolumePref, masterVolume);
PlayerPrefs.Save();
```

No es necesario guardar en cada frame. La UI guarda inmediatamente al pulsar
`-`, `+` o `Reset`.

Usar `PlayerPrefs.Save()` explícitamente después de una acción garantiza que
el cambio se escriba antes de cerrar la aplicación o reiniciar.

---

## 5. Compatibilidad y fallback

Siempre se debe pedir un valor predeterminado:

```text
PlayerPrefs.GetFloat(key, 1f)
```

Esto evita perder el audio en instalaciones nuevas o cuando una clave no existe.

Después de leer, `Mathf.Clamp01()` protege frente a valores fuera de rango
procedentes de builds antiguas o edición manual.

Una clave dañada nunca debe:

- desactivar el juego;
- eliminar otros PlayerPrefs;
- cambiar el progreso;
- modificar flags o inventario.

---

## 6. Reset de Settings

El botón `Reset` restablece las cuatro categorías a `100%`:

```text
General = 1.0
Music = 1.0
SFX = 1.0
Ambience = 1.0
```

El reset:

- actualiza `AudioListener.volume`;
- actualiza los multiplicadores de cada categoría;
- sobrescribe las claves;
- guarda inmediatamente.

No llama a `PlayerPrefs.DeleteAll()`.

---

## 7. Qué no debe resetearse

Al reiniciar una partida o volver al Main Menu no se deben borrar:

- volúmenes;
- preferencias de audio;
- futuras opciones de accesibilidad;
- futuras opciones de idioma.

El método `GameManager.InitializeMVP()` limpia el estado de la partida, no
los PlayerPrefs.

`PlayerPrefs.DeleteAll()` solo es una herramienta de desarrollo o migración
cuando se quieren eliminar todas las preferencias de una máquina de test.

---

## 8. QA y builds

Antes de QA:

1. elegir el rango 0-100%;
2. comprobar que 100% usa audio original;
3. comprobar que 0% silencia sin producir errores;
4. cerrar y reabrir el Editor/Play Mode;
5. abrir Settings y confirmar valores persistidos.

Antes de una build nueva:

- no ejecutar `PlayerPrefs.DeleteAll()` automáticamente;
- mantener las claves para evitar reiniciar volúmenes durante tests;
- usar nombres consistentes en todas las plataformas;
- cambiar claves solo si se introduce una migración documentada.

La build no necesita "limpiar" PlayerPrefs para publicar. Los datos anteriores
se conservarán en el entorno de usuario que ya tenga el producto instalado.

WebGL:

- dependen del almacenamiento local del navegador;
- pueden perderse si el usuario borra datos del sitio;
- el modo privado/incógnito puede aislar o descartar preferencias;
- deben verificarse con caché limpia y después con una segunda recarga.

---

## 9. Reset manual en desarrollo

Desde el Editor, para realizar una prueba limpia:

```csharp
PlayerPrefs.DeleteKey("SilentFeel.Volume.Master");
PlayerPrefs.DeleteKey("SilentFeel.Volume.Music");
PlayerPrefs.DeleteKey("SilentFeel.Volume.SFX");
PlayerPrefs.DeleteKey("SilentFeel.Volume.Ambient");
PlayerPrefs.Save();
```

`PlayerPrefs.DeleteAll()` solo debe usarse en un Editor script temporal o en
un procedimiento manual de diagnóstico.

Nunca colocarlo dentro de `Awake()`, `Start()`, `InitializeMVP()` o el restart
del juego.

---

## 10. Migración futura

Si el proyecto cambia el formato de claves, la migración debe seguir este
patrón:

1. leer la clave nueva con su valor por defecto;
2. si no existe, leer la clave antigua;
3. guardar la clave nueva;
4. eliminar la antigua opcionalmente;
5. documentar la versión de migración.

Ejemplo conceptual:

```text
Audio.MasterVolume -> SilentFeel.Volume.Master
```

No migrar progreso de partida a través de `PlayerPrefs`. Cuando sea necesario,
usar archivos o sistemas de Save/Load específicos.
