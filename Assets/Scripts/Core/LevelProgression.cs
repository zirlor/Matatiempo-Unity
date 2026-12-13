using UnityEngine;

namespace Matatiempo.Core
{
    public static class LevelProgression
    {
        public const int FirstLevel = 1;

        // El contenido real de los diccionarios cubre 5 niveles (1, 2, 4, 8, 16 palabras).
        // El MASTER PROMPT menciona 10 niveles; se documenta la desviación en info/10.
        public const int MaxLevel = 5;

        // Cuenta regresiva por palabra: base + 5 s por letra, acotada.
        public const int TiempoBaseSegundos = 45;
        public const int TiempoPorLetraSegundos = 5;
        public const int TiempoMinimoSegundos = 45;
        public const int TiempoMaximoSegundos = 90;

        public static int WordsForLevel(int level)
        {
            if (level <= FirstLevel)
            {
                return 1;
            }
            return 1 << (level - 1);
        }

        /// <summary>
        /// Tiempo de la cuenta regresiva para una palabra: 45 s + 5 s por letra,
        /// acotado entre 45 y 90 segundos (MASTER PROMPT, sección 2.4).
        /// </summary>
        public static int TimeSecondsForWord(int level, string word)
        {
            int longitud = string.IsNullOrEmpty(word) ? 5 : word.Length;
            int segundos = TiempoBaseSegundos + longitud * TiempoPorLetraSegundos;
            return Mathf.Clamp(segundos, TiempoMinimoSegundos, TiempoMaximoSegundos);
        }
    }
}