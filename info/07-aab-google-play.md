# Informe 07: Generación del AAB para Google Play

**Fecha:** 29-30 de octubre de 2026  
**Estado:** ✅ Build exitoso y AAB verificado (v2 con versionCode incrementado)

---

## Resumen

Se generó el Android App Bundle (AAB) listo para publicación en Google Play Store desde el proyecto **Matatiempo-Unity** (Unity 6000.5.0f1).

---

## Build

| Campo | Valor |
|-------|-------|
| Unity Editor | 6000.5.0f1 |
| Scripting Backend | IL2CPP |
| Target Architecture | ARM64 (armeabi-v8a) |
| Build System | Gradle |
| Salida | AAB (Android App Bundle) |
| Código de salida | 0 (éxito) |
| Producto | `Matatiempo: El Ahorcado` |
| Package name (bundle ID) | `com.polixgamestudio.matatiempo` |
| Bundle version | `0.1.0` |
| AndroidBundleVersionCode | **`4`** (incrementado de 1→2→4 tras error de Google Play: versionCode 3 ya está publicado) |
| Min SDK | API Level 26 (Android 8.0) |
| Target SDK | Auto (API más alto disponible) |

## Keystore (firma)

| Campo | Valor |
|-------|-------|
| Keystore path | `D:/Paper Hangman Matatiempo/keystore/matatiempo-release.keystore` |
| Key alias | `matatiempo` |
| Algoritmo | RSA / SHA256_with_RSA (Unity default) |
| useCustomKeystore | `true` (configurado en BuildAAB.cs + ProjectSettings) |

## Archivo generado

| Archivo | Ruta | Tamaño |
|---------|------|--------|
| AAB v4 (build, versionCode=4) | `Builds/Matatiempo.aab` | 38.36 MB |
| AAB v4 (release) | `Releases/Matatiempo_v4_20261030_002041.aab` | 38.36 MB |

## Verificación del AAB

El AAB fue validado como un archivo ZIP/Android App Bundle válido:

| Componente | Estado | Detalle |
|-----------|--------|---------|
| Formato ZIP | ✅ | 700 entradas |
| BUNDLE-METADATA | ✅ | Presente |
| AndroidManifest.xml | ✅ | `base/manifest/AndroidManifest.xml` |
| Recursos (res/) | ✅ | 443 archivos |
| Assets | ✅ | 137 archivos |
| DEX (código managed) | ✅ | 2 archivos |
| Librerías nativas (arm64-v8a) | ✅ | 8 archivos `.so` |

### Librerías nativas incluidas

- `libgame.so` — Lógica del juego
- `libil2cpp.so` — Runtime IL2CPP
- `libunity.so` — Motor Unity
- `libmain.so` — Entry point Unity
- `libc++_shared.so` — Runtime C++
- `libswappywrapper.so` — Wrapper Swappy (Vulkan)
- `libunitycoherencenative.so` — Native coherence
- `lib_burst_generated.so` — Código generado por Burst

## Scene incluida

- `Assets/Scenes/Matatiempo.unity` (única escena en build settings, habilitada)

## Correcciones aplicadas previas al build

1. **`BuildAAB.cs`**: Corregida ruta de `BuildsFolder` de `IMRtecnologygroup/.../Builds` → `Matatiempo-Unity/Builds`
2. **`BuildAndroid.ps1`**: Corregidas rutas de `$ProjectRoot`, `$RepoRoot` y `$UnityExe`
3. **`BuildAndroid.bat`**: Corregida ruta al script `.ps1`
4. **Layout files**: Eliminados archivos de layout de Unity (roaming + project) que cacheaban la ruta antigua del proyecto
5. **`Library/`**: Limpiado (regenerado por Unity durante el build)

## Dependencias de Android (gradleTemplate.properties + mainTemplate.gradle)

El proyecto incluye plantillas de Gradle personalizadas en `Assets/Plugins/Android/`:
- `mainTemplate.gradle` — con referencias a `../shared/keepUnitySymbols.gradle` y `../shared/common.gradle` (generados por Unity)
- `settingsTemplate.gradle` — con repositorios Maven
- `gradleTemplate.properties` — con AndroidX habilitado
- Gradle 9.1.0 (bundado con Unity)

Dependencias Android (LevelPlay / IronSource):
- `com.google.android.gms:play-services-ads-identifier:18.1.0`
- `com.google.android.libraries.ads.mobile.sdk:ads-mobile-sdk:1.5.0`
- `com.unity3d.ads:unity-ads:4.21.0`
- `com.unity3d.ads-mediation:admob-adapter:5.16.0`
- `com.unity3d.ads-mediation:mediation-sdk:9.6.1`
- `com.unity3d.ads-mediation:unityads-adapter:5.14.0`

## Log de build

```
Build Finished, Result: Success.
Build succeeded: C:/Users/zirow/source/repos/Matatiempo-Unity/Builds/Matatiempo.aab
```

---

## Próximos pasos para Google Play

1. **Subir el AAB** `Releases/Matatiempo_20261029_224026.aab` a Google Play Console → Internal Testing (o producción)
2. **Version code 1**: Si hay una versión previa publicada, incrementar `AndroidBundleVersionCode` en `PlayerSettings`
3. **Google Play requiere**: App Signing by Google Play (se activa automáticamente al subir el AAB firmado)
4. **ProGuard/R8**: El AAB incluye `proguard-unity.txt` — verificar reglas si hay código Java/Kotlin adicional
5. **App Bundle Explorer**: Después del upload, revisar que los `split APKs` se generen correctamente para arm64-v8a

---

## Nota sobre incidentes anteriores

El AAB incluye todos los fixes aplicados en los Incidentes 1-5 (optimización de PlayerPrefs, localización, UI dirty-check, eliminación de closures, polling/timers):

| Archivo | Incidente(s) | Estado en AAB |
|---------|-------------|---------------|
| `Core/LivesManager.cs` | 2 | ✅ Incluido (PlayerPrefs cache) |
| `Core/LocalizationManager.cs` | 1, 5 | ✅ Incluido (cache + evento) |
| `Gameplay/TimerManager.cs` | 3 | ✅ Incluido (cache waitForSeconds) |
| `UI/View.cs` | 5 | ✅ Incluido (dirty-check Rebuild) |
| `UI/UIManager.cs` | 3, 5 | ✅ Incluido (polling, eventos) |
| `UI/UIUtils.cs` | 1, 4 | ✅ Incluido (sprite cache, delegate) |
| `UI/KeyButtonHandler.cs` | 4 | ✅ Incluido (nuevo, sin closures) |
| `UI/LanguageButtonHandler.cs` | 4 | ✅ Incluido (nuevo, sin closures) |
| `UI/RewardAdButton.cs` | 3 | ✅ Incluido (ReadinessGate) |
