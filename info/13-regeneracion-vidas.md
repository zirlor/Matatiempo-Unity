# 13 — Regeneración híbrida de vidas y rescate en 0 vidas

## Estado

- Rama: `hotfix/2d-playstore`
- Commit local: `cb241b0` — `feat(lives): agregar regeneracion hibrida persistente y rescate sin anuncios`
- Padre: `fea25f1`
- Push: **no realizado**. Queda para validación visual en Unity Editor.

## Fase 1 — hallazgos

- `LivesManager` tenía 3 vidas máximo, regeneración de **1800 s** (30 min), marca temporal en segundos Unix y caché en memoria. No existía temporizador parcial, modo rescate ni botón de anuncio en el modal de 0 vidas.
- `AdsManager` exponía `IsReady` y `ShowRewarded`, pero no un `LoadAd()` público; se agregó para la recarga controlada del modo rescate.
- `MainMenuView` disparaba `GameManager.StartLevel()` al tocar un nivel; con 0 vidas, `StartLevel` salía silenciosamente por `LivesManager.HasLives()`.
- El `TopHUD` del menú mostraba `xN` y el botón `+1`, pero sin cuenta regresiva.
- Localización existente en ES, EN, PT y FR con claves de nivel, vidas, instrucciones y consentimiento.

## Archivos modificados / creados

- `Assets/Scripts/Core/LivesManager.cs` — base de 120 s, marca en ticks UTC, migración del formato antiguo, reinicio del ciclo al dar/quitar vidas y cálculo de segundos restantes.
- `Assets/Scripts/Core/LivesRegenManager.cs` (nuevo) — máquina de estados del rescate: gracia de 5 s, recarga de anuncio con throttle, límite 45 s / mínimo 30 s y concesión de la primera vida al alcanzar el límite.
- `Assets/Scripts/Core/LivesRegenManager.cs.meta` (nuevo) — metadata de Unity.
- `Assets/Scripts/Monetization/AdsManager.cs` — `LoadAd()` público; no-op si LevelPlay no está compilado o el anuncio ya está listo.
- `Assets/Scripts/UI/MainMenuView.cs` — contador `MM:SS` junto al indicador de vidas (oculto a 3), clic de nivel con 0 vidas que abre el modal y creación del host del modal.
- `Assets/Scripts/UI/LivesRescueModal.cs` (nuevo) — modal con título, cuerpo con tiempo, botón de anuncio (habilitado/deshabilitado) y cierre; se actualiza cada 0.25 s y se cierra al conceder una vida.
- `Assets/Scripts/UI/LivesRescueModal.cs.meta` (nuevo) — metadata de Unity.
- `Assets/Resources/Localization/UI/ui_es.json`, `ui_en.json`, `ui_pt.json`, `ui_fr.json` — 5 claves nuevas por idioma.

## Constantes y PlayerPrefs

- `BaseRegenSeconds = 120` (antes `RegenIntervalSeconds = 1800`).
- `RescueRegenSeconds = 45`, `MinRescueRegenSeconds = 30`, `RescueGraceSeconds = 5`.
- `AdLoadThrottleSeconds = 30` en `LivesRegenManager`.
- `LegacyTimestampThreshold = 1e12` ticks: valores anteriores (segundos Unix) se migran a ticks al leerlos.
- Claves existentes sin cambios: `matatiempo_lives` y `matatiempo_lives_regen_ts`. No se agregaron claves nuevas.
- La marca de regeneración ahora guarda `DateTime.UtcNow.Ticks` como string. Al llegar a 3 vidas se limpia; al dar/quitar una vida se reinicia con la marca actual.

## Claves de localización agregadas

- `lives_rescue_title` — ES: “Sin vidas”; EN: “No lives”; PT: “Sem vidas”; FR: “Plus de vies”.
- `lives_rescue_body` — ES: “Vuelve en {0} para ganar una vida, o mira un anuncio para ganar una vida ahora.”; las demás traducciones siguen la misma estructura con `{0}`.
- `lives_rescue_ad` — ES: “Ver anuncio (+1)”; EN: “Watch ad (+1)”; PT: “Ver anúncio (+1)”; FR: “Voir une pub (+1)”.
- `lives_rescue_loading` — ES: “Cargando anuncio...”; EN: “Loading ad...”; PT: “Carregando anúncio...”; FR: “Chargement de la pub...”.
- `lives_rescue_close` — ES: “Cerrar”; EN: “Close”; PT: “Fechar”; FR: “Fermer”.

## Comportamiento

- Con menos de 3 vidas, la regeneración base otorga +1 cada 120 s y acredita el tiempo offline al iniciar, al recuperar foco o al volver de segundo plano; al llegar a 3 limpia la marca.
- Con 0 vidas y anuncio no listo: carga el anuncio, espera 5 s de gracia y, si sigue sin estar listo, acelera la primera vida a un máximo de 45 s y mínimo de 30 s. Si el anuncio carga durante el contador, el botón se habilita sin cancelarlo; al alcanzar el límite se concede la vida igualmente.
- El `TopHUD` del menú muestra `MM:SS` junto al indicador de vidas cuando hay menos de 3 y lo oculta a 3.
- Al tocar un nivel con 0 vidas se abre el modal: muestra el tiempo restante, el botón “Ver anuncio (+1)” si está listo o “Cargando anuncio...” deshabilitado si aún no, y el botón de cerrar. Si se otorga la vida por anuncio o por rescate, el modal se cierra.

## Verificación

- Parseo C# con tree-sitter: 0 errores en `LivesManager.cs`, `LivesRegenManager.cs`, `MainMenuView.cs`, `LivesRescueModal.cs` y `AdsManager.cs`.
- `git diff --check` limpio; el commit contiene únicamente los 11 archivos de la funcionalidad.
- No se ejecutó Unity Editor ni build de AAB en esta pasada; la validación visual y de runtime corresponde a tu prueba en Unity Editor.
- No se hizo push. Los archivos ajenos que estaban modificados sin commitear (`Packages/*`, `ProjectSettings/ProjectSettings.asset`, `default-6000.dwlt`) y los untracked previos quedaron intactos y fuera del commit.