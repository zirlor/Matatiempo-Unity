# Informe 09 — Migración 3D, Corrección UI y Release v0.2.0

**Fecha:** 2026-11-14
**Versión:** 0.2.0 (`versionCode: 5`)
**Estado:** Código implementado y compilado (exit 0). Build AAB en generación.
**Clasificación de contenido:** IARC Everyone (10+) — cero violencia, cero horcas/sogas.

---

## 1. Objetivo

Tres metas de ingeniería:

1. **Resolver el solapamiento del título con el botón de recompensa** en pantallas 18.5:9 (Samsung Galaxy Note 8, 2960x1440).
2. **Migrar la vista de juego a 3D**: "El Túnel de las Puertas Selladas y el Paraíso Primaveral", con el personaje *Stylized NPC - Peasant Nolant*.
3. **Versionar y compilar** el AAB `v0.2.0` (`versionCode: 5`) firmado.

---

## 2. Objetivo 1 — Corrección del Top HUD

### 2.1 Diagnóstico raíz

El defecto tenía **dos causas**:

- El componente `TopBarLayoutFixer` existía pero **nunca se adjuntaba** a ningún GameObject (código huélfano), por lo que sus correcciones no se aplicaban.
- En `GameView.Build()` el bucle que desactivaba `raycastTarget` corría **antes** de crear los textos (`_levelText`, `_timerText`, `_livesText`), dejándolos con `raycastTarget = true` por defecto. El texto interceptaba los toques del botón de recompensa.

### 2.2 Solución implementada

`GameView.cs` reescrito con un `TopBar_HUD` anclado arriba y un `HorizontalLayoutGroup`:

- **Padding:** L/R 24, T/B 16 · **Spacing:** 16 · **ChildAlignment:** MiddleCenter.
- **ChildControlSize:** Width/Height = true · **ChildForceExpand:** Width = false, Height = true.
- Hijos en orden:
  1. `StatsGroup` (vidas + cronómetro) — `LayoutElement` min 220, preferred 240, flexible 0.
  2. `HeaderTitle` (nivel) — `LayoutElement` flexible 1, `raycastTarget = false`, `enableAutoSizing` 22–42, `Ellipsis`.
  3. `RewardedAdButton` — `LayoutElement` min 100–140, preferred 120–160, flexible 0, `raycastTarget = true`.

**Todos los textos** de la vista (título, cronómetro, vidas, palabra, pausa, modales) tienen `raycastTarget = false`.

`MainMenuView.cs` parcheado: título `MATATIEMPO`, subtítulo, hint, etiquetas de nivel, consentimiento y títulos de modales con `raycastTarget = false`.

### 2.3 Verificación

- El Canvas usa `CanvasScaler` Scale With Screen Size (referencia 1920x1080 landscape / 540x960 portrait, Match 0.5).
- El `SafeAreaPanel` raíz sigue ajustando todo el UI a `Screen.safeArea`.

---

## 3. Objetivo 2 — Migración 3D

### 3.1 Archivos creados

| Archivo | Responsabilidad (SOLID) |
|---------|------------------------|
| `Scripts/Gameplay/ConstruccionEscenario3D.cs` | Builder estático de primitivas URP (túnel, puerta, reja, antorchas, paraíso). Paleta y dimensiones centralizadas. |
| `Scripts/Gameplay/TramoTunel.cs` | Un tramo: puerta, reja y 6 antorchas. Encapsula estado y animaciones (SRP). |
| `Scripts/Gameplay/CamaraJuego3D.cs` | Cámara: seguimiento con dolly, pulso de FOV, sacudida. Sin tweening. |
| `Scripts/Gameplay/DoorEscape3DController.cs` | Orquestador: reacciona a `GameEvents` y coreografía escenario, personaje y cámara. |

### 3.2 Archivos eliminados

| Archivo | Motivo |
|---------|--------|
| `Scripts/UI/InvertedGallowsController.cs` | Horca invertida: prohibida por clasificación 10+. |
| `Scripts/UI/TopBarLayoutFixer.cs` | Componente huélfano sustituido por el `TopBar_HUD` integrado. |

### 3.3 Escenario

- **Tramo de túnel** (`TunnelDoorSegment`): pasillo de piedra de 12 unidades, puerta de dos hojas con pivotes, reja metálica deslizante (6 posiciones), 6 antorchas rúnicas (3 por lado) con luz puntual y llama emisiva.
- **Paraíso Primaveral** (`SpringParadise`): pradera, 6 árboles low-poly, 24 flores, luz solar cálida y partículas de polen. Desactivado hasta la última palabra del nivel.
- **Object pooling:** 3 tramos reciclados en Z; nunca se instancian 512 tramos.

### 3.4 Coreografía (eventos → 3D)

| Evento | Entorno | Personaje | Cámara |
|--------|---------|-----------|--------|
| `WordStarted` | Antorchas encendidas, reja arriba, puerta cerrada | `Idle_Alert` | Encuadre lateral-trasero |
| `LetterGuessed` correcta | Destello + SFX | `Cheer_Short` | Pulso FOV 60→58→60 |
| `LetterGuessed` incorrecta | Apaga antorcha, baja reja 1/6 | `Frustrated` | Sacudida 0.08 |
| `WordFailed` / `TimeUp` | Reja cae a 0, antorchas apagadas | `Defeat_Sit` | Zoom al personaje |
| `WordCompleted` intermedia | Puerta se abre, avanza tramo | `Celebrate_Mini` | Dolly siguiendo |
| `WordCompleted` final | Se revela el Paraíso | `Victory_Dance` | Plano orbital cálido |

### 3.5 Integración del personaje

`DoorEscape3DController` expone `prefabPersonaje` y `animadorPersonaje` en el inspector. Si se asigna el prefab de **Stylized NPC - Peasant Nolant** (Unity Asset Store, ID 252440), se usa; si no, se crea un placeholder (cápsula) para que el juego funcione. Los triggers del Animator son los nombres de la tabla anterior.

### 3.6 Restricciones respetadas

- Sin DOTween/LeanTween: solo `Animator` + corrutinas con `Mathf.SmoothStep`/`Vector3.Lerp`.
- Lógica de negocio intacta: 6 fallos, 3 vidas, 4 idiomas, mediación LevelPlay.
- Sin horcas, sogas ni muerte.

---

## 4. Objetivo 3 — Versionado y Build

| Campo | Valor |
|-------|-------|
| `bundleVersion` | **0.2.0** |
| `AndroidBundleVersionCode` | **5** |
| `AndroidTargetArchitectures` | ARM64 (`arm64-v8a`) |
| `Scripting Backend` | IL2CPP |
| `Min SDK` | 26 |
| Keystore | `keystore/matatiempo-release.keystore` |

`UIManager` ahora crea el `DoorEscape3DController` y cambia el Canvas a `ScreenSpaceCamera` para que el 3D se renderice detrás del HUD.

---

## 5. Verificación end-to-end

- [x] Compilación batchmode: **exit code 0, 0 errores CS** (`BuildLogs/CompileCheck_v020c.log`).
- [x] Keystore presente.
- [x] Build AAB `v0.2.0`: **exit 0** → `Releases/Matatiempo_v5_20261114_0.2.0.aab` (38.74 MB, 8 libs arm64-v8a, versionCode 5 verificado en el manifest).
- [ ] Prueba visual en Game view 2960x1440 (requiere editor).
- [ ] Importar el asset Peasant Nolant y asignarlo al controlador (requiere acción del usuario).

---

## 6. Artefactos finales

| Artefacto | Ruta | Tamaño |
|-----------|------|--------|
| AAB firmado | `Releases/Matatiempo_v5_20261114_0.2.0.aab` | 38.74 MB |
| Mapping | `Releases/Matatiempo_v5_20261114_0.2.0_mapping.txt` | 43.80 MB |
| Símbolos nativos | `Releases/native-debug-symbols_v5.zip` | 107.72 MB |

---

## 7. Release Notes (listas para Play Console)

### `<es-ES>`
¡Gran actualización! Ahora el juego se desarrolla en un **túnel 3D de puertas selladas**: cada acierto enciende tu camino y cada fallo apaga una antorcha. Al resolver la última palabra del nivel, el portón se abre y revela un **paraíso primaveral** donde tu personaje celebra. Además, se corrigió el problema del botón de vidas en pantallas alargadas.

### `<en-US>`
Big update! The game now unfolds in a **3D tunnel of sealed doors**: every correct letter lights your way, every mistake puts out a torch. Solve the last word of a level and the gate opens to reveal a **spring paradise** where your character celebrates. Also fixed the lives button issue on tall screens.

### `<pt-BR>`
Grande atualização! Agora o jogo acontece em um **túnel 3D de portas seladas**: cada acerto ilumina seu caminho e cada erro apaga uma tocha. Ao resolver a última palavra do nível, o portão se abre e revela um **paraíso primaveril** onde seu personagem comemora. Também corrigimos o botão de vidas em telas alongadas.

### `<fr-FR>`
Grande mise à jour ! Le jeu se déroule désormais dans un **tunnel 3D aux portes scellées** : chaque bonne lettre éclaire votre chemin, chaque erreur éteint une torche. Résolvez le dernier mot du niveau et le portail s'ouvre sur un **paradis printanier** où votre personnage célèbre. Le bouton des vies a aussi été corrigé sur les écrans allongés.

---

## 8. Assets externos integrados (2026-11-14)

- **Personaje:** `Stylized NPC - Peasant Nolant` (Winged Boots Studio, Asset Store ID 252440). Prefab `Resources/Personajes/PersonajeJugador.prefab` (variante Brown). El controlador lo carga automáticamente si no hay prefab asignado.
- **Escenario:** `3D Free Modular Kit` (Barking Dog). Módulos en `Resources/KitModular/`: `Habitacion.prefab` (tramo de 4×3.75×18), `Puerta.prefab` (hojas y reja), `Antorcha.prefab` (luz), `Suelo.prefab`, `Pared.prefab`.
- Los `.unitypackage` originales están en `C:\Users\zirow\AppData\Roaming\Unity\Asset Store-5.x\`.
- Si el kit no está disponible, el escenario degrada a primitivas URP automáticamente.

El AAB resultante incluye estos recursos vía `Resources/`.
