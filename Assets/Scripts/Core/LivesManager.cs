using System;
using UnityEngine;

namespace Matatiempo.Core
{
    public static class LivesManager
    {
        public const string LivesKey = "matatiempo_lives";
        public const int DefaultLives = 3;
        public const int MaxLives = 9999;
        public const int MaxRegenLives = 3;

        public const string RegenTimestampKey = "matatiempo_lives_regen_ts";

        // Regeneracion base: +1 vida cada 2 minutos mientras haya menos de 3 vidas.
        public const int BaseRegenSeconds = 120;
        public const int RegenIntervalSeconds = BaseRegenSeconds;

        // Rescate sin anuncio: solo a 0 vidas, maximo 45s y minimo 30s.
        public const int RescueRegenSeconds = 45;
        public const int MinRescueRegenSeconds = 30;
        public const int RescueGraceSeconds = 5;

        // La marca temporal antigua guardaba segundos Unix; la nueva guarda ticks UTC.
        // 1e12 ticks equivalen a ~27h desde 1970, por lo que cualquier valor nuevo
        // (>1e12) es ticks y un valor anterior (segundos) se migra automaticamente.
        private const long LegacyTimestampThreshold = 1000000000000L;

        // --- Cache en memoria para evitar polling continuo de PlayerPrefs ---
        private static bool _cacheValid;
        private static int _cachedLives;
        private static long _lastCalcTime;

        private static long IntervalTicks => BaseRegenSeconds * TimeSpan.TicksPerSecond;

        /// <summary>
        /// Invalida la caché para forzar recálculo en la próxima lectura.
        /// Llamar después de cualquier operación que modifique las vidas.
        /// </summary>
        private static void InvalidateCache()
        {
            _cacheValid = false;
        }

        /// <summary>
        /// Fuerza escritura a disco y devuelve las vidas actualizadas.
        /// Útil al pausar la app o al cambiar de escena críticas.
        /// </summary>
        public static void ForceSync()
        {
            PlayerPrefs.Save();
        }

        public static int GetLives()
        {
            // Si la caché es válida y las vidas están al máximo de regeneración,
            // no hay nada que recalcular.
            if (_cacheValid && _cachedLives >= MaxRegenLives)
            {
                return _cachedLives;
            }

            long now = NowTicks();

            // Si la caché es válida y no ha transcurrido suficiente tiempo como
            // para regenerar al menos una vida, devolver el valor cacheado.
            // (MaxRegenLives <= 3, así que el intervalo de 120s es el límite)
            if (_cacheValid && (now - _lastCalcTime) < IntervalTicks)
            {
                return _cachedLives;
            }

            int lives = Mathf.Max(0, Mathf.Min(MaxLives, PlayerPrefs.GetInt(LivesKey, DefaultLives)));

            if (lives >= MaxRegenLives)
            {
                ClearRegenTimestamp_NoSave();
                _cachedLives = lives;
                _lastCalcTime = now;
                _cacheValid = true;
                return lives;
            }

            long last = GetRegenTimestamp();

            if (last <= 0 || now < last)
            {
                // Inicializar timestamp solo si no existe. No hacer Save() aquí.
                if (last <= 0)
                {
                    SetRegenTimestamp_NoSave(now);
                }
                _cachedLives = lives;
                _lastCalcTime = now;
                _cacheValid = true;
                return lives;
            }

            long elapsed = now - last;
            if (elapsed < IntervalTicks)
            {
                _cachedLives = lives;
                _lastCalcTime = now;
                _cacheValid = true;
                return lives;
            }

            long grant = elapsed / IntervalTicks;
            int newLives = (int)Math.Min((long)MaxRegenLives, (long)lives + grant);

            if (newLives >= MaxRegenLives)
            {
                ClearRegenTimestamp_NoSave();
            }
            else
            {
                SetRegenTimestamp_NoSave(last + grant * IntervalTicks);
            }
            PlayerPrefs.SetInt(LivesKey, newLives);
            // No PlayerPrefs.Save() here — getter path must not flush to disk.
            // Values persist in-memory; Save() deferred to AddLives() or ForceSync().

            if (newLives > lives)
            {
                GameEvents.NotifyLivesChanged(newLives);
            }

            _cachedLives = newLives;
            _lastCalcTime = now;
            _cacheValid = true;
            return newLives;
        }

        public static bool HasLives()
        {
            return GetLives() > 0;
        }

        public static int AddLives(int amount)
        {
            int previous = GetLives();
            int lives = Mathf.Max(0, Mathf.Min(MaxLives, previous + amount));
            PlayerPrefs.SetInt(LivesKey, lives);

            // La marca representa el ciclo base, no cada concesión de vida.
            // Se inicializa solo al salir del máximo (3 -> <3) si no hay marca;
            // se limpia al llegar al máximo. Transiciones internas (2→1, 1→0,
            // 0→1, 1→2) conservan el ciclo acumulado.
            if (lives >= MaxRegenLives)
            {
                ClearRegenTimestamp_NoSave();
            }
            else if (previous >= MaxRegenLives && GetRegenTimestamp() <= 0)
            {
                SetRegenTimestamp_NoSave(NowTicks());
            }

            // Flush a disco solo en operaciones explícitas de modificación.
            PlayerPrefs.Save();
            InvalidateCache();
            return lives;
        }

        public static int GetSecondsUntilNextLife()
        {
            int lives = GetLives();
            if (lives >= MaxRegenLives)
            {
                return 0;
            }
            long last = GetRegenTimestamp();
            if (last <= 0)
            {
                return BaseRegenSeconds;
            }
            long remain = IntervalTicks - (NowTicks() - last);
            remain = Math.Clamp(remain, 0L, IntervalTicks);
            return (int)(remain / TimeSpan.TicksPerSecond);
        }

        private static long NowTicks()
        {
            return DateTime.UtcNow.Ticks;
        }

        private static long GetRegenTimestamp()
        {
            long value;
            if (!long.TryParse(PlayerPrefs.GetString(RegenTimestampKey, "0"), out value) || value <= 0)
            {
                return 0;
            }

            if (value < LegacyTimestampThreshold)
            {
                // Formato antiguo (segundos Unix): migrar a ticks una sola vez.
                long ticks = value * TimeSpan.TicksPerSecond;
                PlayerPrefs.SetString(RegenTimestampKey, ticks.ToString());
                return ticks;
            }

            return value;
        }

        /// <summary>
        /// Escribe el timestamp de regeneración SIN flush a disco.
        /// El save se delega a operaciones de escritura deliberadas.
        /// </summary>
        private static void SetRegenTimestamp_NoSave(long timestamp)
        {
            PlayerPrefs.SetString(RegenTimestampKey, timestamp.ToString());
        }

        private static void ClearRegenTimestamp_NoSave()
        {
            if (PlayerPrefs.HasKey(RegenTimestampKey) && GetRegenTimestamp() > 0)
            {
                SetRegenTimestamp_NoSave(0);
            }
        }
    }
}