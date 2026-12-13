# 10 — Rediseño con el equipo Claude Code Game Studios (2026-11-14)

## Equipo desplegado

Se replicaron los **49 subagentes** (`gs-agent-*`) y las **78 skills** del repo
`Claude-Code-Game-Studios` a Hermes, y se portó la maquinaria (54 scripts + 18 hooks)
a `C:\Users\zirow\AppData\Local\hermes\game-studio\`.

Auditoría en paralelo (10 subagentes `delegate_task`):

| Rol | Veredicto |
| :--- | :--- |
| Technical Director | NO CONFORME |
| Unity Engine Specialist | NO CONFORME |
| UI Programmer | CONCERNS |
| UX Designer | RECHAZADO |
| QA Lead | REPROBADO |
| Performance Analyst | No apto |
| Art Director | NO APTO |
| Release Manager | APROBADO CON RESERVAS |
| Gameplay Programmer | PARCIAL |
| Creative Director | NO APROBADO |

## Correcciones aplicadas en este pase

### Pipeline (bloqueo crítico)
- El proyecto **había perdido URP** (bug de extracción de `com.unity.render-pipelines.core@17.5.0`
  en Unity 6000.5: `ReadonlyMaterialConverter` sin `.meta`). Se eliminaron los assets huérfanos
  `UniversalRP.asset` y `Renderer2D.asset` y se dejó el **Built-in Render Pipeline**.
  Los materiales del kit y del personaje ya usaban `Standard`, así que el modo 3D ahora renderiza.

### Visibilidad 3D
- Eliminado el `Background` opaco del `Canvas` (`UIManager`) y el de `GameView`: el túnel se ve bajo el HUD.
- `CanvasScaler`: `1080x1920`, `MatchWidthOrHeight`, `Match = 0.5` (MASTER 1.2.2).
- Eliminado el polling de vidas de `UIManager.Update` (optimización de `info/03`).

### Coreografía
- Generado `Assets/Animators/PeasantNolant_Gameplay.controller` con los **8 triggers**
  (`Idle_Alert`, `Run`, `Cheer_Short`, `Frustrated`, `Defeat_Sit`, `StandUp_Ready`,
  `Celebrate_Mini`, `Victory_Dance`) y clips nativos; asignado al prefab del personaje.
- Reja metálica propia con 7 barrotes (ya no es la puerta de madera duplicada).
- Antorchas normalizadas: luz puntual sin sombras y llama localizable (`Llama`).
- `DoorEscape3DController` reescrito: apertura de puertas intermedias, carrera con `Run`,
  celebración al cruzar, reciclado espacial real de tramos, huida al Paraíso con
  `Victory_Dance` en bucle y plano orbital de cámara.
- SFX integrados (`PlayCorrect`, `PlayWrong`, `PlayLose`, `PlayLevelUp`, `PlayTick`).

### Lógica
- `NormalizeLetter` ampliado a las variantes FR/PT (â, ê, î, ô, û, ã, õ, œ, æ, ç→c…).
- `HangmanGameManager`: flag `IsFailed` y `PerdonarFallos()` para el rescate real.
- `TimerManager.AddSeconds()` y cuenta regresiva por longitud (`45 s + 5 s/letra`, acotada).
- Rescate con anuncio: perdona fallos reales, restaura antorchas/reja y da tiempo extra.
- Corregido el bug de **reanudar** (ahora vuelve a `Playing`, no a `Paused`).
- Corregido el **solapamiento Next/AddLife** en `ResultView`.
- **Mecánica de fallo de palabra**: antes un solo fallo cerraba la partida. Ahora descontar
  1 vida y **reintentar la palabra actual** (`WordManager.RetryCurrentWord`); GameOver solo
  cuando no quedan vidas. Este era el motivo de "no es jugable".
- **HUD invisible**: el `Canvas` estaba en `ScreenSpaceCamera` y el 3D se dibujaba por delante;
  ahora es `ScreenSpaceOverlay` (`sortingOrder = 10`), así que el HUD, la palabra y el teclado
  quedan siempre por encima del túnel.

### Clasificación IARC Everyone 10+
- Eliminada `Assets/Resources/Sprites/Hangman` (ya no se empaquetan en el AAB).
- `productName` → `Matatiempo: El Túnel de las Puertas`.
- Localización ES/EN/FR/PT: `subtitle`, `instructions_step2` y `title_lost` reescritos al modo túnel.

### UI
- `StatsGroup` separa **Vidas**, **Nivel** e **Intentos** (antes vidas e intentos compartían texto).
- Título del HUD muestra **Puerta X/Y** (progreso de puertas).
- Alerta de los últimos **10 s**: color rojo, pulso de escala nativo y tick.

### Seguridad
- Contraseñas del keystore eliminadas del código; se leen de `MATATIEMPO_KEYSTORE_PASS`
  y `MATATIEMPO_KEYALIAS_PASS` (o `EditorPrefs`). Se eliminó el `Debug.Log` de contraseñas.

### Eliminado
- `SafeAreaFitter.cs` (código muerto y mal implementado; `SafeAreaPanel` es la implementación activa).

## Desviaciones del MASTER PROMPT (documentadas)
- **Pipeline**: Built-in RP en lugar de URP (bug ajeno de Unity 6000.5 + URP 17.5.0).
- **Niveles**: 5 niveles (contenido real de los diccionarios) en lugar de 10.
- **SafeAreaFitter**: sustituido por `SafeAreaPanel`.
- **Prefabs**: el escenario se construye en runtime; no existen `Assets/Prefabs/*` con la nomenclatura del MASTER.

## Pendiente
- Verificación visual en Game view (2960x1440) por parte del usuario.
- Botón de pausa accesible en el HUD.
- Regenerar `native-debug-symbols` con símbolos reales.
- Limpiar artefactos heredados de `Releases/` y `Builds/`.
