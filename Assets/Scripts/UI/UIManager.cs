using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Matatiempo.Core;
using Matatiempo.Gameplay;

namespace Matatiempo.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        private MainMenuView _menuView;
        private GameView _gameView;
        private ResultView _resultView;
        private bool _landscape;
        private CanvasScaler _scaler;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            EnsureEventSystem();
            BuildUI();
            _landscape = View.IsLandscape;
            ApplyReferenceResolution();
            GameEvents.StateChanged += HandleStateChanged;
            LocalizationManager.Instance.LanguageChanged += HandleLanguageChanged;
            HandleStateChanged(GameState.MainMenu, GameManager.Instance.State);
        }

        private void Update()
        {
            if (View.IsLandscape != _landscape)
            {
                _landscape = View.IsLandscape;
                ApplyReferenceResolution();
                RebuildAllViews();
            }
            // Las vidas se refrescan por eventos (GameEvents.LivesChanged); sin polling.
        }

        private void ApplyReferenceResolution()
        {
            // Resolución de referencia fija exigida por el MASTER PROMPT (1080x1920).
            _scaler.referenceResolution = new Vector2(1080, 1920);
        }

        public void RebuildAllViews()
        {
            _menuView.Rebuild();
            _gameView.Rebuild();
            _resultView.Rebuild();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                GameEvents.StateChanged -= HandleStateChanged;
            }
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.LanguageChanged -= HandleLanguageChanged;
            }
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            var eventSystemGo = new GameObject("EventSystem");
            eventSystemGo.AddComponent<EventSystem>();
            eventSystemGo.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(eventSystemGo);
        }

        private void BuildUI()
        {
            var canvasGo = new GameObject("Canvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            // Overlay: el HUD debe quedar siempre por encima del render 3D.
            // Con ScreenSpaceCamera el plano de UI quedaba detrás de la geometría del túnel.
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            _scaler = scaler;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Sin fondo opaco en el Canvas: el modo 3D debe verse bajo el HUD.
            // Cada vista (menú / resultados) aporta su propio fondo opaco.
            RectTransform safeArea = CreatePanel("SafeArea", canvas.transform);
            safeArea.gameObject.AddComponent<SafeAreaPanel>();

            RectTransform menuRoot = CreatePanel("MainMenu", safeArea);
            _menuView = menuRoot.gameObject.AddComponent<MainMenuView>();
            _menuView.Rebuild();

            RectTransform gameRoot = CreatePanel("GameView", safeArea);
            _gameView = gameRoot.gameObject.AddComponent<GameView>();
            _gameView.Rebuild();

            RectTransform resultRoot = CreatePanel("ResultView", safeArea);
            _resultView = resultRoot.gameObject.AddComponent<ResultView>();
            _resultView.Rebuild();

            EnsureEscenario3D();
        }

        /// <summary>
        /// Crea el controlador 3D del túnel de puertas selladas si no existe.
        /// La cámara pasa a perspectiva para el modo 3D.
        /// </summary>
        private static void EnsureEscenario3D()
        {
            if (FindObjectOfType<DoorEscape3DController>() != null)
            {
                return;
            }
            Camera camara = Camera.main;
            if (camara != null)
            {
                camara.orthographic = false;
                camara.fieldOfView = 60f;
                camara.nearClipPlane = 0.1f;
                camara.farClipPlane = 200f;
            }
            GameObject anclaje = new GameObject("DoorEscape3D");
            anclaje.AddComponent<DoorEscape3DController>();
        }

        private static RectTransform CreatePanel(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private void HandleStateChanged(GameState previous, GameState current)
        {
            bool result = current == GameState.LevelCompleted || current == GameState.GameOver;
            _menuView.gameObject.SetActive(current == GameState.MainMenu);
            _gameView.gameObject.SetActive(current == GameState.Playing || current == GameState.Paused);
            _resultView.gameObject.SetActive(result);
        }

        private void HandleLanguageChanged(string languageCode)
        {
            RefreshLocalization();
        }

        /// <summary>
        /// Refresca textos localizados de todas las views SIN destruir el UI.
        /// Se dispara vía LocalizationManager.LanguageChanged (cambio de idioma).
        /// </summary>
        public void RefreshLocalization()
        {
            _menuView.RefreshLocalization();
            _gameView.RefreshLocalization();
            _resultView.RefreshLocalization();
        }
    }
}