using UnityEngine;

namespace Matatiempo.Gameplay
{
    /// <summary>
    /// Referencia serializada al shader del escenario.
    /// Shader.Find no es fiable en runtime (IL2CPP/Android): el shader debe estar
    /// referenciado por un asset para que el stripping no lo elimine.
    /// </summary>
    [CreateAssetMenu(fileName = "RecursosEscenario", menuName = "Matatiempo/Recursos del Escenario")]
    public sealed class RecursosEscenario : ScriptableObject
    {
        [Tooltip("Shader de los materiales del túnel (Standard del Built-in).")]
        [SerializeField] private Shader shaderEstandar;

        public Shader ShaderEstandar => shaderEstandar;

        private void OnValidate()
        {
            if (shaderEstandar == null)
            {
                shaderEstandar = Shader.Find("Standard");
            }
        }
    }
}
