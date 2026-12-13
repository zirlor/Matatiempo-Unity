using UnityEditor;
using UnityEngine;
using Matatiempo.Gameplay;

namespace Matatiempo.EditorTools
{
    /// <summary>
    /// Crea Assets/Resources/RecursosEscenario.asset con el shader Standard referenciado.
    /// Necesario porque Shader.Find no es fiable en runtime Android/IL2CPP.
    /// </summary>
    public static class CrearRecursosEscenario
    {
        [MenuItem("Matatiempo/Crear Recursos del Escenario")]
        public static void Crear()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }

            const string ruta = "Assets/Resources/RecursosEscenario.asset";
            RecursosEscenario recursos = AssetDatabase.LoadAssetAtPath<RecursosEscenario>(ruta);
            if (recursos == null)
            {
                recursos = ScriptableObject.CreateInstance<RecursosEscenario>();
                AssetDatabase.CreateAsset(recursos, ruta);
            }

            Shader shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Hidden/Internal-Colored");
            }

            if (shader == null)
            {
                Debug.LogError("[Matatiempo] No se encontro ningun shader para el escenario.");
                return;
            }

            var serializado = new SerializedObject(recursos);
            serializado.FindProperty("shaderEstandar").objectReferenceValue = shader;
            serializado.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(recursos);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Matatiempo] RecursosEscenario creado con shader " + shader.name + " en " + ruta);
        }
    }
}
