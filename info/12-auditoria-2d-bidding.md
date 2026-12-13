# 12 — Aislamiento 2D y auditoría de mediación (Matatiempo-Unity)

Fecha: 2026-12-09
Alcance: repositorio local `Matatiempo-Unity` (paquete `com.polixgamestudio.matatiempo`). Sin conexión a servidores remotos y sin tocar proyectos externos.

## 1. Repositorio, rama y base

- Proyecto principal (desarrollo 3D, rama `main`): `C:\Users\zirow\source\repos\Matatiempo-Unity`
- Rama 2D de producción: `C:\Users\zirow\source\repos\Matatiempo-Unity-prod2d` (git worktree), rama `prod/2d-bidding`, working tree limpio.
- Commit base 2D: `ede5cd2` (`ede5cd2d77213589ea894322695f15c8cd2f1e0c`) — "Matatiempo-Unity: validación end-to-end Incidentes 1-5 + fixes de compilación". Es el último commit y no contiene archivos 3D (verificado con `git ls-tree`).
- Commit de los ajustes 2D: `b3cbe12` (`b3cbe125710299f1a73eadeb3e88291b27844eb8`) — "Prod 2D: quita cooldown de recompensas y precarga rewarded al iniciar nivel y al cerrar".
- La rama `prod/2d-bidding` contiene a `ede5cd2` como ancestro (`git merge-base --is-ancestor ede5cd2 HEAD` = OK).

## 2. Respaldo del trabajo 3D

No se modificó el árbol de `main`: el trabajo 3D sigue exactamente como estaba, sin commitear y sin stash. Ubicación del respaldo: `C:\Users\zirow\source\repos\Matatiempo-Unity`, rama `main` (107 rutas modificadas/sin rastrear al inicio de la tarea, intactas).

Se creó un worktree independiente para la rama 2D precisamente para no sobrescribir ni mover ese WIP. No se hizo `git stash` ni commit en `main`.

## 3. Auditoría de código

### 3.1 Llamadas directas a AdMob / SDK de Google

Escaneo de los 33 scripts C# de `Assets/Scripts/` (más Editor y BuildScripts):

- No existe `RewardedAd.Load`, `InterstitialAd.Load`, `BannerView`, `MobileAds`, `AdRequest` ni `GoogleMobileAds` en el código del proyecto.
- El único proveedor activo es `AdsManager` (Unity LevelPlay / IronSource).
- `UnityAdsAdProvider.cs` está completo dentro de `#if MATATIEMPO_UNITY_ADS`; esa define no está en `ScriptingDefineSymbols` (Android y Standalone solo tienen `MATATIEMPO_UNITY_LEVELPLAY;LEVELPLAY_DEPENDENCIES_INSTALLED`), por lo que no se compila en el build actual. El `provider` activo en `monetization.json` es `levelplay`.
- El paquete LevelPlay 9.5.1 incluye el adapter de AdMob como red mediada (`mainTemplate.gradle`: `ads-mobile-sdk 1.5.0`, `admob-adapter 5.16.0`), pero la app no lo invoca directamente.

Conclusión: no hay competencia de subasta por llamadas directas a AdMob en el código de la app.

### 3.2 App Key de LevelPlay

- `Assets/Resources/Config/monetization.json`: `"provider": "levelplay"`, `"appKey": "2804f574d"`.
- `ProjectSettings/Packages/com.unity.services.levelplay/Settings.json`: `"AndroidAppKey": "2804f574d"`.
- `AdsManager` trae un placeholder por defecto (`YOUR_LEVELPLAY_APP_KEY`), pero la configuración activa prevalece y usa `2804f574d`.

Conclusión: inicialización y cargas pasan por LevelPlay con la App Key correcta.

### 3.3 App ID de AdMob

- `Assets/LevelPlay/Resources/LevelPlayMediatedNetworkSettings.asset`: `AdmobAndroidAppId: ca-app-pub-9309819013148985~8988559490` (exacto).
- `ProjectSettings/Packages/com.unity.services.levelplay/AdMobConfigurations.json`: `"AndroidAdMobAppId": "ca-app-pub-9309819013148985~8988559490"` (exacto).

No existen en la rama 2D `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset` ni un `AndroidManifest.xml` versionado (no hay SDK AdMob directo; Unity genera el manifest al compilar). El ID está configurado para el adapter AdMob de LevelPlay. Pendiente de build: confirmar en el log que el `AndroidManifest.xml` generado incluye el meta-data `com.google.android.gms.ads.APPLICATION_ID` con ese valor; si no, el adapter AdMob no se inicializa.

### 3.4 Vidas y recompensas: hallazgos y cambios

Estado antes del cambio:

- `monetization.json` tenía `rewardCooldownSeconds: 60.0` y `MonetizationManager` bloqueaba `ShowRewardedAd`/`IsRewardedAvailable` 60 s tras cualquier recompensa. Con 0 vidas, `ResultView` ocultaba el botón de vida si el cooldown estaba activo, dejando solo `Menu` (caminos de recuperación bloqueados).
- No había preload explícito al iniciar nivel: solo se cargaba el rewarded al inicializar y se recargaba al cerrar/fallar.
- `ResultView` ocultaba el botón `AddLife` cuando el anuncio no estaba listo.

Cambios en `b3cbe12`:

- Eliminado el cooldown de aplicación (campo, JSON y chequeo). Ya no hay bloqueo temporal entre intentos.
- `AdsManager`: nuevo `PreloadRewarded()` con bandera `_rewardedLoading` para no duplicar `LoadAd`; se invoca al entrar a `Playing`/`GameOver`; se recarga al cerrar o fallar el anuncio; se emite `RewardedReadyChanged` cuando cambia la disponibilidad.
- `MonetizationManager`: expone `PreloadRewarded()` y el evento `RewardedReadyChanged`, se suscribe a `AdsManager` y precarga en `Playing`/`GameOver`.
- `ResultView`: el botón `AddLife` se mantiene visible en `GameOver` cuando la monetización está habilitada y se habilita cuando el anuncio está listo (por evento). El botón `Resume` sigue requiriendo vida y anuncio listo.
- `IAdProvider`, `NoOpAdProvider` y `UnityAdsAdProvider`: implementan `PreloadRewarded`.
- `RewardAdButton`: comentario actualizado (ya no menciona cooldown).

Comportamiento conservado:

- 1 vida por anuncio: `AddLives(1)` en `ResultView.HandleAddLifeReward` y en `RewardAdButton.HandleReward`.
- Al perder, `GameManager.LoseLifeAndGameOver` resta 1 vida y pasa a `GameOver`; `ResultView` ofrece `Retry` si queda vida y `AddLife`/`Resume` con el video recompensado.
- Tras cerrar el anuncio se recarga para la siguiente solicitud (precarga continua).

## 4. Verificación

- Compilación estática con Roslyn/.NET 10 de los 33 `.cs` de `Assets/Scripts`, con y sin `MATATIEMPO_UNITY_LEVELPLAY`: 0 errores de sintaxis y 0 errores internos de tipos del proyecto. Los 277 `CS0246` restantes son tipos externos (`UnityEngine`, `Unity`, `TMPro`, `LevelPlay`) que solo existen dentro de Unity. No es un build de Unity.
- `git diff --check` limpio; worktree de `prod/2d-bidding` limpio después del commit.
- Unity Editor 6000.5.0f1 no está instalado en este entorno, por lo que no se generó APK/AAB. La rama está lista para compilar en Unity Editor; esa compilación y la validación del manifest generado quedan para el build del usuario.

## 5. Riesgos / pendientes

- No hay `AndroidManifest.xml` versionado: validar el manifest generado y el meta-data AdMob en el primer build.
- El selector de niveles con 0 vidas no tiene botón de anuncio: si el jugador sale a menús con 0 vidas, puede quedarse sin forma de recuperar una vida. El flujo de `GameOver` sí tiene botón de vida. Se recomienda añadir un CTA en `LevelSelectionUI` en un paso posterior; no se modificó para no arriesgar layout sin verificación visual en Unity.
- Se eliminó el cooldown de aplicación; los límites de frecuencia siguen los que aplique LevelPlay/redes.