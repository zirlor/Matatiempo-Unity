# 14 — Corrección de compilación y temporizador de vidas

## Resultado de compilación

- `dotnet build Assembly-CSharp.csproj`: **0 errores**, 9 advertencias `CS0618` (APIs obsoletas de LevelPlay/TextMeshPro).
- `dotnet build Assembly-CSharp-Editor.csproj`: **0 errores**, 3 advertencias `CS0618` (`FindObjectsOfType`/`FindObjectOfType`).
- `Logs/Editor.log`: contiene la notificación genérica `All compiler errors have to be fixed before you can enter playmode!` en las líneas 4215 y 4356, pero **sin ninguna línea `error CSxxxx`**; una búsqueda de `CS[0-9]{4}` en el log, en `Assets` y en `Library/Bee` no encontró errores de compilación actuales.
- Conclusión: no hay errores C# reproducibles con el código actual. La notificación del Editor es genérica/sin detalle y no corresponde a un `error CS` nuevo. No se aplicaron correcciones de compilación porque no había errores que corregir; el commit contiene la corrección de temporizador con el mensaje pedido.
- Runtime/Play Mode **no probado**: hay procesos `Unity.exe` abiertos y la notificación persiste. Validar en el Editor y permitirle recompilar; si sigue bloqueando, pedir el texto exacto de la consola con `error CS`.

## Corrección de `LivesManager.AddLives`

Antes, cualquier concesión o pérdida de vida con menos de 3 vidas escribía `DateTime.UtcNow.Ticks`, reiniciando el ciclo base (por ejemplo, 10 s restantes volvían a `02:00`).

Ahora:

- `previous = GetLives()` y `lives = clamp(previous + amount)`.
- Si `lives >= 3`, limpia la marca de regeneración.
- Si `previous >= 3` y no hay marca activa (`GetRegenTimestamp() <= 0`), inicializa la marca con `NowTicks()`.
- Si tanto `previous` como `lives` son `< 3`, no toca la marca: las transiciones internas `2→1`, `1→0`, `0→1` y `1→2` conservan el ciclo acumulado.
- La migración de marcas antiguas en segundos y la limpieza al llegar a 3 siguen igual.

Cambio: `Assets/Scripts/Core/LivesManager.cs`, 8 insertiones/4 deletiones. Solo ese archivo está en el commit.

Nota: `MaxLives` sigue en `9999` como clamp general y `MaxRegenLives = 3` regula la regeneración. Si se requiere un tope duro de 3 vidas (incluido el caso de un anuncio que suma una vida en 3), habría que cambiar `MaxLives`; no se cambió porque no estaba en el alcance de esta corrección.

## Auditoría del working tree (solo lectura)

- `ProjectSettings/ProjectSettings.asset`: `bundleVersion: 0.1.1` y `AndroidBundleVersionCode: 5`, sin cambios.
- `Packages/manifest.json`: agrega `com.unity.device-simulator.devices` 1.0.1 y mueve `com.unity.pipeline` al bloque de dependencies; `packages-lock.json` agrega la entrada de `com.unity.device-simulator.devices`. No se detectaron paquetes residuales de la rama 3D (formats, AI, codecs, etc.) en el diff; son normalizaciones/adiciones de Unity 6.
- Otras rutas modificadas/untracked previas, sin tocar ni commitear: `Assets/Matatiempo.unity`, `Packages/manifest.json`, `Packages/packages-lock.json`, `ProjectSettings/ProjectSettings.asset`, `UserSettings/Layouts/default-6000.dwlt`, `Assets/Barking_Dog.meta`, `Assets/_Recovery/0 (3).unity` y su `.meta`, `UserSettings/AI.Generators/`, `info/13-regeneracion-vidas.md`.
- El commit `f2656153a9095f72df1c5454de77d242880781fe` incluye únicamente `Assets/Scripts/Core/LivesManager.cs`. No hay push.