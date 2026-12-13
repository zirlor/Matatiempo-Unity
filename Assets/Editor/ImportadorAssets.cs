using System.IO;
using UnityEditor;
using UnityEngine;

namespace Matatiempo.EditorTools
{
    /// <summary>
    /// Importa los paquetes externos descargados del Unity Asset Store:
    /// "3D Free Modular Kit" (habitación/entorno) y "Stylized NPC - Peasant Nolant" (personaje).
    /// Se ejecuta en batchmode: Unity.exe -executeMethod Matatiempo.EditorTools.ImportadorAssets.Importar
    /// </summary>
    public static class ImportadorAssets
    {
        private const string RutaModularKit =
            @"C:\Users\zirow\AppData\Roaming\Unity\Asset Store-5.x\Barking Dog\3D ModelsEnvironments\3D Free Modular Kit.unitypackage";

        private const string RutaPeasantNolant =
            @"C:\Users\zirow\AppData\Roaming\Unity\Asset Store-5.x\Winged Boots Studio\3D ModelsCharactersHumanoidsFantasy\Stylized NPC - Peasant Nolant DEMO.unitypackage";

        [MenuItem("Build/Importar assets externos (Modular Kit + Peasant Nolant)")]
        public static void Importar()
        {
            ImportarPaquete(RutaModularKit, "3D Free Modular Kit");
            ImportarPaquete(RutaPeasantNolant, "Peasant Nolant");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ImportadorAssets] Importación completada.");
        }

        private static void ImportarPaquete(string ruta, string nombre)
        {
            if (!File.Exists(ruta))
            {
                Debug.LogWarning($"[ImportadorAssets] No se encontró: {ruta}");
                return;
            }

            Debug.Log($"[ImportadorAssets] Importando {nombre} desde {ruta}");
            AssetDatabase.ImportPackage(ruta, false);
            Debug.Log($"[ImportadorAssets] {nombre} importado.");
        }
    }
}
