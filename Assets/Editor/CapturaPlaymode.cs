using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Matatiempo.Core;

namespace Matatiempo.EditorTools
{
    /// <summary>
    /// Entra en Play mode, arranca el nivel 1 y captura la pantalla para verificar
    /// que el HUD y las mecánicas responden. Uso puntual de verificación.
    /// </summary>
    public static class CapturaPlaymode
    {
        [MenuItem("Matatiempo/Verificar Playmode y Capturar")]
        public static void Capturar()
        {
            Scene estado = EditorSceneManager.OpenScene("Assets/Scenes/Matatiempo.unity");
            var capturador = new GameObject("CapturadorVerificacion");
            capturador.AddComponent<CapturadorVerificacion>();
            EditorSceneManager.MarkSceneDirty(estado);
            EditorSceneManager.SaveScene(estado);
            Debug.Log("[Captura] Escena guardada. Entrando en Play mode...");
            EditorApplication.EnterPlaymode();
        }
    }

    public class CapturadorVerificacion : MonoBehaviour
    {
        private static bool _ejecutado;
        private float _t;
        private bool _nivelIniciado;
        private bool _capturado;

        private void Update()
        {
            if (_ejecutado)
            {
                return;
            }

            _t += Time.unscaledDeltaTime;

            if (!_nivelIniciado && _t > 2f)
            {
                _nivelIniciado = true;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.StartLevel(1);
                    Debug.Log("[Captura] Nivel 1 iniciado.");
                }
            }

            if (_nivelIniciado && _t > 6f && !_capturado)
            {
                _capturado = true;
                _ejecutado = true;
                StartCoroutine(CapturarYSalir());
            }
        }

        private System.Collections.IEnumerator CapturarYSalir()
        {
            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot("captura_play.png");
            Debug.Log("[Captura] Pantalla guardada en " + System.IO.Path.GetFullPath("captura_play.png"));
            yield return new WaitForSecondsRealtime(1f);
            EditorApplication.Exit(0);
        }
    }
}
