# Release 0.1.1 — hotfix/2d-playstore

Fecha: 13/12/2026

## 1. Limpieza y tag

- Árbol limpio antes del cierre: se descartaron ruido del editor (`Assets/Matatiempo.unity`, `UserSettings/Layouts/default-6000.dwlt`) y los cambios no deseados de `Packages/manifest.json` / `Packages/packages-lock.json` (device-simulator y movimiento de `com.unity.pipeline`).
- `.gitignore`: se añadieron `UserSettings/`, `Assets/_Recovery/` y `Assets/Barking_Dog/` / `Assets/Barking_Dog.meta`. La carpeta `Assets/Barking_Dog` existe, así que no se borró su `.meta`; se ignora por ser residuo 3D.
- Se commitearon los reportes `info/13-regeneracion-vidas.md` y `info/14-correccion-compilacion-timer.md`.
- Commits de preparación:
  - `f52db3b` chore(release): ignora temporales y residuo 3D
  - `7b40fb1` docs: agregar reportes 13 y 14 del hotfix 0.1.1
  - `994e338` fix(build): AAB 0.1.1 code5 con keystore local
- Se compilió desde `994e338` en copia de trabajo para no bloquear el Editor abierto. El tag se crea después sobre el commit final (solo añade `info/15-release-0.1.1.md`; el código del AAB es el mismo).

## 2. ProjectSettings / pipeline

- `bundleVersion: 0.1.1`
- `AndroidBundleVersionCode: 5`
- `applicationIdentifier Android: com.polixgamestudio.matatiempo`
- `AndroidKeystoreName` corregido a la keystore local del repo:
  `C:/Users/zirow/source/repos/Matatiempo-Unity/keystore/matatiempo-release.keystore`
- Scripting backend Android: `1` (IL2CPP)
- `AndroidTargetArchitectures: 2` (ARM64)
- No aparece `ENABLE_RUNTIME_PIPELINE` en `ProjectSettings/ProjectSettings.asset`; no está definido para Android. No aparece `Enable in Release Builds`/equivalente activo; el pipeline de runtime queda desactivado.
- `Build App Bundle (Google Play)` activo en `BuildAAB.Build`; la salida es `.aab`, no `.apk`.

## 3. Compilación

- Unity: `6000.5.3f1`
- Build method: `BuildAAB.Build` (`BuildAndroid(true)`)
- Log: `Matatiempo-0.1.1-build/BuildLogs/UnityBuild_AAB_0.1.1-code5.log`
- Resultado: `Build succeeded`; sin `error CS` ni `Build failed`.
- Salida: `Matatiempo-0.1.1-build/Releases/Matatiempo-0.1.1-code5.aab`

## 4. AAB entregado

- Ruta: `C:/Users/zirow/source/repos/Matatiempo-Unity/Releases/Matatiempo-0.1.1-code5.aab`
- Tamaño: `41,805,555` bytes (~39.86 MiB)
- SHA-256: `feae6ff6529c5d812068239d923d8de82faee64794e65d2ce0c3efe0b149ed4b`
- Manifest verificado: paquete `com.polixgamestudio.matatiempo`, `versionCode=5`, `versionName=0.1.1`.

## 5. Notas de seguridad

- Se detectaron contraseñas hardcodeadas en `Assets/Editor/BuildAAB.cs` y `Assets/Editor/SetKeystorePasswords.cs`; no se imprimieron. Recomiendo rotarlas y migrarlas a variables de entorno en un hotfix posterior. La keystore no se modificó.
- No se usó `git push --force`; no se tocaron `keystore/` ni archivos antiguos de `Releases/`.