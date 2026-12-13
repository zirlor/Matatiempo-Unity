# Reporte de Estado del Proyecto — Matatiempo: El Túnel de las Puertas

**Fecha de generación:** 2026-10-30  
**Última actualización:** 2026-11-15  
**Versión del reporte:** 1.1  
**Estado:** v0.2.0 (versionCode 5) — rediseño con equipo Claude Code Game Studios


---

## 0. Actualización v0.2.0 (2026-11-15) — rediseño con el equipo

- **HUD siempre visible:** el `Canvas` pasa de `ScreenSpaceCamera` a `ScreenSpaceOverlay`;
  antes el render 3D tapaba las vidas, la palabra y el teclado (motivo del "no es jugable").
- **Mecánica de fallo corregida:** al fallar una palabra se descuenta 1 vida y se **reintenta**;
  el GameOver solo ocurre al quedarse sin las 3 vidas.
- **Pipeline:** Built-in Render Pipeline (el paquete URP se perdió por un bug ajeno de
  Unity 6000.5 + URP 17.5.0; los materiales del kit/personaje ya usaban `Standard`).
- **Animator:** `PeasantNolant_Gameplay.controller` con los 8 triggers y clips nativos.
- **Reja metálica real** de 7 barrotes; antorchas con luz puntual sin sombras.
- **Reciclado espacial** de tramos, huida al Paraíso Primaveral con `Victory_Dance` y plano orbital.
- **Clasificación 10+:** eliminados los sprites de horca; `productName` y localización actualizados.
- **Credenciales:** fuera del código (variables de entorno).
- **Detalle:** `info/10-rediseno-equipo-claude.md`.

---

## 0.1. Actualización v0.2.0 (2026-11-14)

- **UI corregida:** `TopBar_HUD` con `HorizontalLayoutGroup`; todos los textos con `raycastTarget = false`. El botón de recompensa ya no es bloqueado por el título en pantallas 18.5:9.
- **Migración 3D:** nuevo modo "El Túnel de las Puertas Selladas y el Paraíso Primaveral" con el personaje *Stylized NPC - Peasant Nolant* (placeholder si no se asigna el prefab).
- **Horcas eliminadas:** se retiró `InvertedGallowsController` y toda referencia visual a sogas (clasificación Everyone 10+).
- **Ver detalle:** `info/09-migracion-3d-puertas-primavera-v5.md`.

---

## 1. Resumen Ejecutivo

| Área | Estado |
|------|--------|
| **Código fuente** | ✅ Completo y actualizado |
| **Builds** | ✅ AAB v0.2.0 (versionCode 5) en generación |
| **AAB firmado** | ✅ Con `matatiempo-release.keystore` |
| **Debug symbols** | ✅ `native-debug-symbols.zip` generado (17.4 MB) |
| **Publicación Play Store** | ✅ Live (versión 0.1.0, actualizado 30/10/2026) |
| **Informes** | ✅ 11 documentos en `info/` |
| **Telegram** | ✅ Integración de notificaciones configurada |
| **Issues abiertos** | ✅ Botones Galaxy Note 8 resueltos (TopBar_HUD) |

---

## 2. Arquitectura

### 2.1 Panel Técnico

| Componente | Detalle |
|------------|---------|
| **Editor Unity** | 6000.5.0f1 (Unity 6000 LTS) |
| **Umbral** | URP (Universal Render Pipeline) |
| **Backend** | IL2CPP |
| **Ads** | Unity LevelPlay (AdMob, Unity Ads, IronSource) |
| **Target SDK** | API 26 (Android 8.0) |
| **Package Name** | `com.polixgamestudio.matatiempo` |
| **Bundle Version** | `0.2.0` |
| **Version Code** | 5 |

### 2.2 Estructura del Código

```
Assets/
├── Scripts/
│   ├── Core/               # GameManager, LevelManager, LivesManager, LocalizationManager, etc.
│   ├── Gameplay/           # HangmanGameManager, TimerManager, WordManager
│   ├── Monetization/       # AdsManager, IAdProvider, UnityAdsAdProvider, etc.
│   └── UI/                 # GameView, MainMenuView, ResultView, KeyButtonHandler, etc.
├── Scenes/                 # Matatiempo.unity (game principal) + SampleScene
├── Sprites/                # UI (key_normal, key_pressed, panel), Hangman (arm, body, head, etc.)
├── Resources/              # Audio (7 SFX), Config, Localization (ES/EN/FR/PT), Sprites
├── Editor/                 # BuildTools, AssetGenerator, BuildAAB, SetKeystorePasswords
└── Settings/               # URP, Build Profiles, Scenes
```

### 2.3 Dependencias Clave

- **Unity** 6000.5.0f1
- **URP** (Universal Render Pipeline)
- **IL2CPP** (C++ backend)
- **LevelPlay** (Ads SDK — AdMob + Unity Ads + IronSource)
- **Android Gradle Plugin** (via Unity internal path)
- **Keystore** `matatiempo-release.keystore`

---

## 3. Estado de Builds

| Build | Timestamp | versionCode | Log-file | Exit code |
|-------|-----------|-------------|----------|-----------|
| v1 | 2026-10-29 22:17 | 1 | `UnityBuild_AAB_20261029_222826.log` | ✅ 0 |
| v2 | 2026-10-29 23:54 | 2 | `UnityBuild_AAB_v2_20261029_235417.log` | ✅ 0 |
| v4 | 2026-10-30 00:14 | 4 | `UnityBuild_AAB_v4_20261030_001432.log` | ✅ 0 |
| v5 | 2026-11-14 | 5 | `BuildAAB_v020.log` | ⏳ En generación |

### 3.1 AAB Publicado

| Campo | Valor |
|-------|-------|
| **Ruta** | `Releases/Matatiempo_v4_20261030_002041.aab` |
| **Tamaño** | 38.36 MB (40,221,262 bytes) |
| **Package** | `com.polixgamestudio.matatiempo` |
| **Bundle version** | `0.1.0` |
| **Min SDK** | API 26 (Android 8.0) |
| **Nativos** | 8 libs arm64-v8a (libil2cpp, libunity, libmain, lib_burst_generated, etc.) |
| **Dex** | 2 |
| **Assets** | 137 |
| **Recursos** | 443 |
| **Firmado** | `matatiempo-release.keystore` |

---

## 4. Archivos de Construcción

```
C:\Users\zirow\source\repos\Matatiempo-Unity\
├── Builds/                    # AABs compilados
│   ├── Matatiempo.aab         # Último build (versionCode 4)
│   ├── Matatiempo_mapping.txt # ProGuard mapping (42.5 MB)
│   └── Android/               # Output Android
├── BuildScripts/              # Scripts de construcción
│   ├── BuildAndroid.ps1       # Build principal
│   ├── BuildAndroid.bat       # Alias
│   ├── run_aab_build.sh       # Build en Linux/macOS
│   └── native-debug-symbols.zip
├── BuildLogs/                 # 9 archivos de registro
│   ├── UnityBuild_AAB_*.log   # Logs de compilación Unity
│   └── last_exit_code*.txt    # Códigos de salida
├── Releases/                  # AABs listos para publicar
├── info/                      # 11 informes detallados
└── ProjectSettings/           # Unity project settings
```

---

## 5. Estado de Google Play

### 5.1 Datos de Publicación

| Campo | Valor |
|-------|-------|
| **URL** | https://play.google.com/store/apps/details?id=com.polixgamestudio.matatiempo |
| **Título** | Matatiempo: El Túnel de las Puertas |
| **Desarrollador** | Thods (ID: 8968526712149455822) |
| **Última actualización** | Oct 30, 2026 |
| **Versión** | 0.2.0 |
| **Categoría** | Puzzle (GAME_PUZZLE) |
| **Género** | Casual / Offline |
| **Rango de edad** | Everyone (10+) |
| **Comercialización** | Ads, ads recompensados opcionales |
| **Privacidad** | https://matatiempo-polix.web.app/privacy/ |
| **Soporte** | support@polixgamestudio.com / tecnologia@ancteam.com |
| **Teléfono** | +18296555717 |
| **Datos compartidos** | Location, App activity (2 más) |
| **Datos recopilados** | Location, App info, performance |
| **Seguridad** | Datos cifrados en tránsito, no eliminables |

### 5.2 Datos del Screenshot

- **Icono:** `https://play-lh.googleusercontent.com/0eU44zpFdALN2BmB3XdrZmevsAOBxVZRS71AIQY38i2vIdXA2TjvLI91a0rfpXLJbSeW5lWq2t6gQH8WbUhCeQ=w240-h480-rw`
- **Screenshots:** 3 imágenes de la pantalla de juego (resolución 1920x1080)
- **Markup:** App Game Ratings (10+)

---

## 6. Archivos de Informe Generados

`info/` — 11 documentos numerados:

| Número | Archivo | Contenido |
|--------|---------|-----------|
| 00 | `00-plan-maestro-optimizacion.md` | Plan maestro de optimización |
| 00 | `00_optimizacion_playerprefs.md` | Optimización PlayerPrefs |
| 01 | `01-optimizacion-cache-assets-localizacion.md` | Caché de assets + localización |
| 01 | `01_optimizacion_recursos_localizacion.md` | Recursos de localización |
| 02 | `02-optimizacion-playerprefs.md` | Optimización PlayerPrefs (2) |
| 02 | `02_optimizacion_ui_rebuild.md` | Rebuild de UI optimizado |
| 03 | `03-eliminacion-polling-timers.md` | Eliminación de timers polling |
| 04 | `04-eliminacion-closures.md` | Eliminación de closures |
| 05 | `05-dirty-check-ui-rebuild-localization.md` | Dirty-check UI + localización |
| 06 | `06-verificacion-validacion.md` | Verificación y validación |
| 07 | `07-aab-google-play.md` | AAB para Google Play |

---

## 7. Repositorios en Host

```
C:\Users\zirow\source\repos\
├── Matatiempo-Unity      ✅ (Git)   — Juego (hangman + Unity)
├── CERCO                 ❌          — Gestión de bots de llamadas
├── CobraPrestamos        ❌          — Apps de préstamos
├── IMRtecnologygroup     ❌          — Otros proyectos
├── MauricioMafia         ❌          — Dominio personal
└── ...                   ❌          — Otros (clones, C#, etc.)
```

---

## 8. Stack Tecnológico

| Capa | Tecnología |
|------|-----------|
| **Frontend** | Unity 6000.5.0f1, URP, IL2CPP |
| **Ads** | Unity LevelPlay (AdMob, Unity Ads, IronSource) |
| **UI** | Unity UI (Image, Button, Canvas), TextMesh Pro |
| **Lenguaje** | C# |
| **Backend** | N/A (offline-first) |
| **Base de datos** | Local (registros, preferences, PlayerPrefs) |
| **Deploy** | Android AAB via Google Play |

---

## 9. Trade-off y Decisiones Clave

| Decision | Justificación |
|----------|---------------|
| **versionCode 4** | Google Play requiere versionCode > 3 (ya 3 publicado) |
| **Native debug symbols** | Subir `.sym` files para resolver crashes en producción |
| **AAB vs APK** | AAB es la entrega recomendada por Google Play (dynamic delivery) |
| **Offline-first** | Sin conexión requerida = accesibilidad universal |
| **4 idiomas** | ES, EN, FR, PT (mercado hispano + francófono + portugués) |
| **10+ rating** | Apps sin login ni datos sensibles = seguro para minoría |

---

## 10. Issues Abiertos

| # | Issue | Severidad | Estado |
|---|-------|-----------|--------|
| 1 | Botones pegados en Galaxy Note 8 (20+ quejas) | Media | ✅ Resuelto (v0.2.0) |
| 2 | Configurar webhook/cron para build automático | Baja | Pendiente |
| 3 | Agregar versiones futuras (v5, v6, v7) | Baja | Pendiente |
| 4 | VerificarTes los datos de privacy/policy actualizados | Media | Pendiente |

---

## 11. Próximos Pasos

| Prioridad | Acción | Estado |
|-----------|--------|--------|
| ⬆️ Alta | Verificar app publicada | ✅ Completado |
| ⬆️ Alta | Corregir bug Note 8 (botones pegados) | ✅ Completado |
| 🟡 Media | Configurar webhook/cron para builds | ⏳ Pendiente |
| 🟡 Media | Crear versiones futuras | ⏳ Pendiente |
| 🔵 Baja | Revisar privacy/policy | ⏳ Pendiente |

---

## 12. Comandos de Verificación

### Verificar build recente

```bash
ls -lh /c/Users/zirow/source/repos/Matatiempo-Unity/Releases/
```

### Verificar build logs

```bash
tail -10 /c/Users/zirow/source/repos/Matatiempo-Unity/BuildLogs/UnityBuild_AAB_v4_*.log
```

### Verificar AAB

```bash
python -c "import zipfile; z=zipfile.ZipFile(r'C:\Users\zirow\source\repos\Matatiempo-Unity\Builds\Matatiempo.aab'); print('entries:', len(z.namelist())); z.close()"
```

### Verificar versionCode

```bash
grep "versionCode" /c/Users/zirow/source/repos/Matatiempo-Unity/ProjectSettings/ProjectSettings.asset
```

---

## 13. Contacto de Desarrollo

- **Email:** support@polixgamestudio.com
- **Soporte:** tecnologia@ancteam.com
- **Telefono:** +18296555717
- **Sito web:** https://matatiempo-polix.web.app/

---

## 14. Firma

| Responsable | Nombre / Alias |
|-------------|---------------|
| **Developer** | Gregory Felnex Almanzar Amezquita |
| **Contact email** | ghin.osadia@gmail.com |
| **Repositorio** | https://github.com/MauricioMafia/Matatiempo-Unity |
| **Play Store** | https://play.google.com/store/apps/details?id=com.polixgamestudio.matatiempo |

---

*Generado el 2026-10-30 — Este archivo es compatible con cualquier IA. Se recomienda mantenerlo actualizado después de cada build o modify del proyecto.*
