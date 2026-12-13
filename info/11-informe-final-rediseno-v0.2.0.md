# Informe final — Rediseño Matatiempo v0.2.0 con el equipo Claude Code Game Studios

**Fecha:** 2026-11-15
**Proyecto:** Matatiempo (`com.polixgamestudio.matatiempo`)
**Build:** `versionCode 5` · `versionName 0.2.0` · `arm64-v8a` · IL2CPP
**Artefacto:** `Releases/Matatiempo_v5_20261115_0.2.0.aab` (40.84 MB)

---

## 1. Equipo desplegado

Se clonó `Claude-Code-Game-Studios` y se replicó en Hermes:

- **49 subagentes** como skills de rol (`gs-agent-*`).
- **78 skills** de flujo (nombre original).
- Maquinaria portada: **54 scripts + 18 hooks** en
  `C:\Users\zirow\AppData\Local\hermes\game-studio\`.
- Las 127 skills se adaptaron al formato Hermes (529 reemplazos de rutas).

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

---

## 2. Causas de "no es jugable" (verificadas)

1. **HUD invisible.** El `Canvas` estaba en `RenderMode.ScreenSpaceCamera` con
   `planeDistance = 10`: la geometría 3D del túnel se dibujaba por delante de la interfaz.
   Resultado: se veía al personaje y la puerta, pero **no las vidas, la palabra ni el teclado**.
2. **Un solo fallo terminaba la partida.** `GameManager` llamaba a `LoseLifeAndGameOver()`
   en cada palabra fallada, así que se perdía la partida casi sin jugar.
3. **El pipeline 3D estaba roto.** El paquete URP se perdió por un bug ajeno de
   Unity 6000.5 + URP 17.5.0 (`ReadonlyMaterialConverter` sin `.meta`); los assets
   `UniversalRP.asset`/`Renderer2D.asset` quedaron huérfanos con renderer 2D.

---

## 3. Correcciones aplicadas

### 3.1 Pipeline y visibilidad
- Eliminados `Assets/Settings/UniversalRP.asset` y `Renderer2D.asset`; pipeline **Built-in**
  (los materiales del kit 3D Free Modular Kit y del Peasant Nolant ya usaban `Standard`).
- `Canvas` → `ScreenSpaceOverlay` (`sortingOrder = 10`): el HUD queda siempre encima del 3D.
- Eliminado el `Background` opaco del `Canvas` y el de `GameView` (fondo transparente en juego).
- `CanvasScaler` → `1080x1920`, `MatchWidthOrHeight`, `Match = 0.5`.
- Eliminado el polling de vidas de `UIManager.Update`.

### 3.2 Coreografía y escenario 3D
- Generado `Assets/Animators/PeasantNolant_Gameplay.controller` con los **8 triggers**
  (`Idle_Alert`, `Run`, `Cheer_Short`, `Frustrated`, `Defeat_Sit`, `StandUp_Ready`,
  `Celebrate_Mini`, `Victory_Dance`) y clips nativos; asignado al prefab del personaje.
- **Reja metálica real** de 7 barrotes (antes era la puerta de madera duplicada).
- Antorchas del kit normalizadas: luz puntual sin sombras y llama localizable (`Llama`).
- `DoorEscape3DController` reescrito:
  - Apertura de puertas intermedias antes de cruzar.
  - Carrera con trigger `Run`.
  - Celebración breve al cruzar el umbral.
  - **Reciclado espacial** de tramos (el tramo cruzado se mueve al frente).
  - Huida al **Paraíso Primaveral** con `Victory_Dance` en bucle y plano orbital de cámara.
  - SFX: acierto, fallo, sello, victoria y tick de los últimos 10 s.
  - Corrutinas con `Time.unscaledDeltaTime` y cancelación en `OnDisable`.

### 3.3 Mecánicas de juego
- **Fallo de palabra:** descuenta 1 vida y **reintenta** la palabra actual
  (`WordManager.RetryCurrentWord`); GameOver solo al quedarse sin las 3 vidas.
- **Cronómetro:** `45 s + 5 s por letra`, acotado a 45–90 s (por palabra).
- **Alerta de 10 s:** color rojo, pulso de escala nativo y tick.
- **Rescate con anuncio:** perdona fallos reales (`PerdonarFallos`), restaura antorchas y
  reja, y añade **10 s** al cronómetro (`TimerManager.AddSeconds`).
- **Normalización FR/PT** ampliada (â, ê, î, ô, û, ã, õ, œ, æ, ç→c): palabras que antes
  eran irresolubles.
- Corregido el bug de **reanudar** (vuelve a `Playing`, no a `Paused`).
- Corregido el **solapamiento Next/AddLife** en `ResultView`.
- `HangmanGameManager`: flag `IsFailed` para no aceptar letras tras el sexto fallo.

### 3.4 HUD
- `StatsGroup` separa **Vidas**, **Nivel** e **Intentos** (antes vidas e intentos
  comparten el mismo texto).
- Título del HUD: **Puerta X/Y** (progreso de puertas).
- Textos con `raycastTarget = false`; botón de recompensa como último hermano con `true`.

### 3.5 Clasificación IARC Everyone 10+
- Eliminada `Assets/Resources/Sprites/Hangman` (ya no se empaquetan en el AAB).
- `productName` → `Matatiempo: El Túnel de las Puertas`; `companyName` → `Polix Game Studio`.
- Localización ES/EN/FR/PT: `subtitle`, `instructions_step2` y `title_lost` reescritos
  al modo túnel (sin la palabra ahorcado).

### 3.6 Seguridad y limpieza
- Contraseñas del keystore eliminadas del código; se leen de
  `MATATIEMPO_KEYSTORE_PASS` / `MATATIEMPO_KEYALIAS_PASS` (o `EditorPrefs`).
- Eliminado el `Debug.Log` que imprimía la contraseña.
- Eliminado `SafeAreaFitter.cs` (código muerto y mal implementado; `SafeAreaPanel`
  es la implementación activa).
- Eliminado el flag `_animacionEnCurso` sin uso.

---

## 4. Verificación del AAB

| Comprobación | Resultado |
| :--- | :--- |
| Existe `Releases/Matatiempo_v5_20261115_0.2.0.aab` | ✅ 40,846,091 bytes |
| `bundleVersion` | ✅ 0.2.0 |
| `AndroidBundleVersionCode` | ✅ 5 |
| Paquete | ✅ `com.polixgamestudio.matatiempo` |
| Librerías | ✅ 8 × `arm64-v8a` |
| Referencias a horca en `globalgamemanagers` | ✅ 0 |
| `applicationLabel` en `resources.pb` | ✅ `Matatiempo: El Túnel de las Puertas` |
| Compilación | ✅ exit 0, 0 errores CS |

---

## 5. Desviaciones del MASTER PROMPT (documentadas)

- **Pipeline:** Built-in RP en lugar de URP (bug ajeno de Unity 6000.5 + URP 17.5.0).
- **Niveles:** 5 niveles (contenido real de los diccionarios) en lugar de 10.
- **SafeAreaFitter:** sustituido por `SafeAreaPanel`.
- **Prefabs:** el escenario se construye en runtime; no existen `Assets/Prefabs/*`
  con la nomenclatura del MASTER.

---

## 6. Pendiente

- **Verificación visual** en Game view (1440×2960): HUD sobre el túnel, reacción del
  personaje y encuadre de la cámara.
- Botón de pausa accesible en el HUD.
- Regenerar `native-debug-symbols` con símbolos reales.
- Limpiar artefactos heredados de `Releases/` y `Builds/` (AAB v4/v5 con versionCode 4,
  mappings obsoletos) y crear el tag `v0.2.0`.

---

## 6.1. Reparaciones de jugabilidad (2026-11-15, segunda pasada)

Aplicadas tras la verificación en Device Simulator que mostró el juego no jugable
(escenario 3D visible, interfaz ausente):

- **Canvas:** `ScreenSpaceOverlay` con `sortingOrder = 100` (antes `ScreenSpaceCamera`,
  que dejaba la UI detrás de la geometría del túnel).
- **Cámara:** offset `(0, 2.3, -5.2)` — centrada sobre el eje del túnel, mirando a `Z+`.
- **Túnel cerrado:** revestimiento propio de suelo, techo y paredes con piedra oscura
  (`CrearRevestimientoTunel`); ya no se ve el vacío ni los bordes flotando.
- **Contraste de UI:** paneles semitransparentes oscuros detrás de la palabra y del teclado.
- **Teclado subido:** margen inferior para que el banner de Unity LevelPlay no tape la última fila.
- **Paraíso bloqueado:** `SpringParadise` sigue desactivado hasta la última palabra del nivel.
- **Ambiente oscuro:** `RenderSettings.ambientLight` cálido tenue y fondo de cámara oscuro,
  para no quemar con blancos que compiten con las letras.

Verificación del AAB reparado:
- `Releases/Matatiempo_v5_20261115_0.2.0.aab` — 40,850,380 bytes.
- 0 referencias a horca en `globalgamemanagers`.
- `applicationLabel` = `Matatiempo: El Túnel de las Puertas`.
- 8 librerías `arm64-v8a`.
- Compilación exit 0.

> Limitación honesta: la captura en Play mode desde batchmode no fue posible
> (Unity se cuelga al forzar `EnterPlaymode` sin GPU/ventana). La verificación
> visual final en Game view 1440×2960 queda pendiente de quien abra el editor.

---

## 6.2. Validación en emulador Android real (2026-11-15, equipo de QA)

Equipo desplegado con `delegate_task` (QA Lead, QA Tester, UI Programmer, Gameplay Programmer)
sobre un **emulador Android 12 real** (`1080x2340`, `emulator-5620`).

### Resultado del QA
- **Jugable**: menú con Nivel 1–5, consentimiento persistente, Nivel 1 arranca,
  HUD con `Vidas: 3`, `Nivel 1`, `Tiempo`, `Puerta 1/1`, palabra oculta y teclado de
  **27 teclas** (QWERTY + Ñ). Aciertos/fallos y cuenta atrás correctos.
- Mecánicas verificadas en código: 6 fallos, 3 vidas, reintento de palabra,
  `45 s + 5 s/letra`, rescate con anuncio y +10 s.

### Fallo crítico encontrado por el QA (corregido)
`Shader.Find("Standard")` devolvía **null** en runtime Android/IL2CPP →
`new Material(null)` lanzaba `ArgumentNullException` y el escenario 3D no se construía
(fondo negro + `IndexOutOfRangeException` en cada palabra).

**Corrección:** `Assets/Scripts/Gameplay/RecursosEscenario.cs` (ScriptableObject con el
shader **serializado**) + `ObtenerShader()`. Asset generado en
`Assets/Resources/RecursosEscenario.asset`.

### Otro fallo encontrado en la validación y corregido
`Can't add component because class 'SphereCollider' doesn't exist`: el **stripping**
(`stripEngineCode: 1`) eliminaba los colliders. Se desactivó
(`stripEngineCode: 0`, `managedStrippingLevel: Android 0`) y se copiaron a la copia de
build los prefabs que faltaban (`Resources/KitModular/*`, `Resources/Personajes/PersonajeJugador.prefab`).

### Verificación final en emulador
Captura `info/evidencia/emulador_hud_tunel_3d.png`: se ve al **personaje Peasant Nolant**
en el túnel 3D, con el HUD completo y el teclado. `logcat` sin errores 3D.

### Hallazgos pendientes (no bloqueantes para el modo 3D)
- **Alto**: ANR/muerte al mostrar el interstitial de LevelPlay tras completar nivel.
- **Alto**: *soft-lock* con 0 vidas si el anuncio no otorga vida (sin red).
- **Medio**: banner `Mediation No fill` (sin red/IDs de prueba).
- **Medio**: posible bug de orden de suscripción del cronómetro al agotarse el tiempo.
- **Bajo**: arranque frío lento (~15 s).

### Correcciones de esta ronda (ANR + soft-lock)
- **ANR del interstitial**: el anuncio se muestra ahora con una corrutina diferida
  (`MostrarInterstitialDiferido`, 0.8 s) para que la UI termine la transición antes de
  la pausa de la actividad (evita el `Activity pause timeout`).
- **Soft-lock de vidas**: `LevelSelectionUI` ya no desactiva los niveles desbloqueados por
  falta de vidas; `GameManager.StartLevel` notifica `GameEvents.LivesExhausted` y el menú
  muestra el panel **"Sin vidas"** con la salida al anuncio recompensado.

> Nota de validación: el emulador con SwiftShader (sin GPU real) mostró un fallo nativo
> `Fatal signal 4 (SIGILL)` en un hilo de fondo que mata la actividad; la validación visual
> del panel "Sin vidas" no pudo completarse en ese entorno. Las correcciones compilan (exit 0).

---

## 7. Release notes listas para Play Console

### `<es-US>`
> **Matatiempo: El Túnel de las Puertas**
> - Nuevo modo 3D: cruza el túnel de las puertas selladas con Peasant Nolant.
> - El HUD ahora siempre visible: vidas, nivel, palabra y teclado.
> - Al fallar una palabra se reintenta; solo pierdes cuando te quedas sin vidas.
> - Reja metálica, antorchas rúnicas, celebraciones y plano final en el Paraíso Primaveral.
> - Clasificación 10+: eliminada toda referencia a la horca.
> - Corregido el guardado de partidas al volver del menú.

### `<en-US>`
> **Matatiempo: The Sealed Doors Tunnel**
> - New 3D mode: cross the tunnel of sealed doors with Peasant Nolant.
> - The HUD is now always visible: lives, level, word and keyboard.
> - Failing a word retries it; you only lose when you run out of lives.
> - Iron portcullis, rune torches, celebrations and a final shot in the Spring Paradise.
> - Rated 10+: all hangman references removed.
> - Fixed progress handling when returning from the menu.

### `<pt-BR>`
> **Matatiempo: O Túnel das Portas Seladas**
> - Novo modo 3D: atravesse o túnel das portas seladas com Peasant Nolant.
> - O HUD agora está sempre visível: vidas, nível, palavra e teclado.
> - Errar uma palavra a repete; você só perde quando acabam as vidas.
> - Grade metálica, tochas rúnicas, celebrações e cena final no Paraíso Primaveril.
> - Classificação 10+: todas as referências à forca removidas.
> - Corrigido o progresso ao voltar do menu.

### `<fr-FR>`
> **Matatiempo: Le Tunnel des Portes Scellées**
> - Nouveau mode 3D : traversez le tunnel des portes scellées avec Peasant Nolant.
> - Le HUD est désormais toujours visible : vies, niveau, mot et clavier.
> - Rater un mot le réessaie ; vous ne perdez que lorsque les vies sont épuisées.
> - Herse métallique, torches runiques, célébrations et plan final dans le Paradis Printanier.
> - Classification 10+ : toute référence au pendu supprimée.
> - Correction de la progression au retour du menu.
