using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Matatiempo.Core;
using Matatiempo.Gameplay;

namespace Matatiempo.UI
{
    /// <summary>
    /// Vista principal de juego.
    /// Construye el HUD por código: TopBar_HUD (stats + título + botón de recompensa),
    /// palabra objetivo, teclado y modales. Sin referencias a horcas (clasificación 10+).
    /// </summary>
    public class GameView : View
    {
        private TextMeshProUGUI _headerTitleText;
        private TextMeshProUGUI _timerText;
        private TextMeshProUGUI _wordText;
        private TextMeshProUGUI _livesDisplayText;
        private TextMeshProUGUI _levelDisplayText;
        private TextMeshProUGUI _attemptsDisplayText;
        private TextMeshProUGUI _pauseLevelText;
        private bool _alertaTiempo;
        private GameObject _pauseModal;
        private Button _resumeButton;
        private Button _quitButton;
        private PauseManager _pauseManager;
        private InstructionsModal _instructionsModal;
        private HintModal _hintModal;
        private readonly Dictionary<char, Button> _keys = new Dictionary<char, Button>();

        private void Awake()
        {
            GameEvents.WordStarted += HandleWordStarted;
            GameEvents.LetterGuessed += HandleLetterGuessed;
            GameEvents.AttemptsChanged += HandleAttemptsChanged;
            GameEvents.TimeChanged += HandleTimeChanged;
            GameEvents.WordCompleted += HandleWordCompleted;
            GameEvents.LivesChanged += HandleLivesChanged;
        }

        private void OnDestroy()
        {
            GameEvents.WordStarted -= HandleWordStarted;
            GameEvents.LetterGuessed -= HandleLetterGuessed;
            GameEvents.AttemptsChanged -= HandleAttemptsChanged;
            GameEvents.TimeChanged -= HandleTimeChanged;
            GameEvents.WordCompleted -= HandleWordCompleted;
            GameEvents.LivesChanged -= HandleLivesChanged;
        }

        protected override void Build()
        {
            var root = (RectTransform)transform;
            // Fondo transparente: el modo 3D (túnel) debe verse bajo el HUD.
            BuildBackground(root, opaco: false);
            _keys.Clear();

            BuildTopBar(root);

            // --- Área inferior de juego (52% de la pantalla) con alto contraste ---
            RectTransform bottomArea = UIUtils.CreateRect("BottomPlayArea_Panel", root, new Vector2(0f, 0f), new Vector2(1f, 0.52f), Vector2.zero, Vector2.zero);
            Image bottomImage = bottomArea.gameObject.AddComponent<Image>();
            bottomImage.color = new Color(0.07f, 0.08f, 0.11f, 0.96f);
            bottomImage.raycastTarget = false;

            // --- Palabra oculta (fuente grande, legible) ---
            _wordText = UIUtils.CreateCenteredText("WordText", root, string.Empty, 68, Color.white, new Vector2(0, -86), new Vector2(972, 170));
            _wordText.raycastTarget = false;
            _wordText.outlineWidth = 0.22f;
            _wordText.outlineColor = new Color(0f, 0f, 0f, 1f);
            _wordText.enableAutoSizing = true;
            _wordText.fontSizeMin = 40f;
            _wordText.fontSizeMax = 76f;
            _wordText.textWrappingMode = 0;
            _wordText.overflowMode = TextOverflowModes.Overflow;
            _wordText.alignment = TextAlignmentOptions.Center;

            // --- Teclado virtual grande (97% ancho, 30% alto, margen para el banner) ---
            BuildKeyboard(root, new Vector2(0, -499), new Vector2(1047, 576), 46);

            BuildPauseOverlay(root);
            _pauseManager = GetComponent<PauseManager>();
            if (_pauseManager == null)
            {
                _pauseManager = gameObject.AddComponent<PauseManager>();
            }
            BuildInstructionsModal(root);
            BuildHintModal(root);
            _pauseManager.Setup(_pauseModal, _livesDisplayText, _pauseLevelText, _resumeButton, _quitButton);
            _pauseManager.UpdateLives(LivesManager.GetLives());

            ApplyGameState();
        }

        /// <summary>
        /// TopBar_HUD: barra superior anclada arriba con HorizontalLayoutGroup.
        /// Orden: StatsGroup (vidas + cronómetro) | Título (flexible) | Botón de recompensa.
        /// Todos los textos con raycastTarget = false para no robar toques al botón.
        /// </summary>
        private void BuildTopBar(RectTransform root)
        {
            RectTransform topBar = UIUtils.CreateRect("TopBar_HUD", root, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -145), Vector2.zero);
            topBar.pivot = new Vector2(0.5f, 1f);

            // Fondo oscuro del HUD superior para legibilidad sobre el 3D.
            Image topBarBackground = topBar.gameObject.AddComponent<Image>();
            topBarBackground.color = new Color(0.05f, 0.06f, 0.08f, 0.88f);
            topBarBackground.raycastTarget = false;

            HorizontalLayoutGroup layout = topBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(24, 24, 16, 16);
            layout.spacing = 16;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            RectTransform statsGroup = BuildStatsGroup(topBar);
            LayoutElement statsElement = statsGroup.gameObject.AddComponent<LayoutElement>();
            statsElement.minWidth = IsLandscape ? 300f : 220f;
            statsElement.preferredWidth = IsLandscape ? 340f : 240f;
            statsElement.flexibleWidth = 0f;

            BuildHeaderTitle(topBar);

            BuildRewardButton(topBar);
        }

        private RectTransform BuildStatsGroup(RectTransform topBar)
        {
            RectTransform stats = UIUtils.CreateRect("StatsGroup", topBar, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);

            HorizontalLayoutGroup statsLayout = stats.gameObject.AddComponent<HorizontalLayoutGroup>();
            statsLayout.spacing = 18;
            statsLayout.childAlignment = TextAnchor.MiddleLeft;
            statsLayout.childControlWidth = true;
            statsLayout.childControlHeight = true;
            statsLayout.childForceExpandWidth = false;
            statsLayout.childForceExpandHeight = false;

            Vector2 livesSize = IsLandscape ? new Vector2(150, 44) : new Vector2(110, 34);
            _livesDisplayText = UIUtils.CreateText("LivesDisplay", stats, string.Empty, 34, Color.white, Vector2.zero, Vector2.zero, Vector2.zero, livesSize);
            _livesDisplayText.raycastTarget = false;
            LayoutElement livesElement = _livesDisplayText.gameObject.AddComponent<LayoutElement>();
            livesElement.preferredWidth = livesSize.x;
            livesElement.preferredHeight = livesSize.y;

            Vector2 levelSize = IsLandscape ? new Vector2(90, 44) : new Vector2(70, 34);
            _levelDisplayText = UIUtils.CreateText("LevelDisplay", stats, string.Empty, 34, Color.white, Vector2.zero, Vector2.zero, Vector2.zero, levelSize);
            _levelDisplayText.raycastTarget = false;
            _levelDisplayText.enableAutoSizing = true;
            _levelDisplayText.fontSizeMin = 16f;
            _levelDisplayText.fontSizeMax = 28f;
            LayoutElement levelElement = _levelDisplayText.gameObject.AddComponent<LayoutElement>();
            levelElement.preferredWidth = levelSize.x;
            levelElement.preferredHeight = levelSize.y;

            Vector2 attemptsSize = IsLandscape ? new Vector2(130, 44) : new Vector2(100, 34);
            _attemptsDisplayText = UIUtils.CreateText("AttemptsDisplay", stats, string.Empty, 34, Color.white, Vector2.zero, Vector2.zero, Vector2.zero, attemptsSize);
            _attemptsDisplayText.raycastTarget = false;
            _attemptsDisplayText.enableAutoSizing = true;
            _attemptsDisplayText.fontSizeMin = 14f;
            _attemptsDisplayText.fontSizeMax = 26f;
            LayoutElement attemptsElement = _attemptsDisplayText.gameObject.AddComponent<LayoutElement>();
            attemptsElement.preferredWidth = attemptsSize.x;
            attemptsElement.preferredHeight = attemptsSize.y;

            Vector2 timerSize = IsLandscape ? new Vector2(150, 44) : new Vector2(110, 34);
            _timerText = UIUtils.CreateText("Timer", stats, string.Empty, 34, Color.white, Vector2.zero, Vector2.zero, Vector2.zero, timerSize);
            _timerText.raycastTarget = false;
            LayoutElement timerElement = _timerText.gameObject.AddComponent<LayoutElement>();
            timerElement.preferredWidth = timerSize.x;
            timerElement.preferredHeight = timerSize.y;

            return stats;
        }

        private void BuildHeaderTitle(RectTransform topBar)
        {
            _headerTitleText = UIUtils.CreateText("HeaderTitle", topBar, string.Empty, 38, new Color(0.984f, 0.749f, 0.141f, 1f), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            _headerTitleText.raycastTarget = false;
            _headerTitleText.enableAutoSizing = true;
            _headerTitleText.fontSizeMin = 22f;
            _headerTitleText.fontSizeMax = 42f;
            _headerTitleText.overflowMode = TextOverflowModes.Ellipsis;
            _headerTitleText.alignment = TextAlignmentOptions.Center;

            LayoutElement titleElement = _headerTitleText.gameObject.AddComponent<LayoutElement>();
            titleElement.flexibleWidth = 1f;
        }

        private void BuildRewardButton(RectTransform topBar)
        {
            Vector2 rewardSize = new Vector2(115, 115);
            int rewardFont = 34;
            RewardAdButton.Create(topBar, "RewardedAdButton", "+1", rewardFont, rewardSize);

            Transform buttonTransform = topBar.Find("RewardedAdButton");
            if (buttonTransform == null)
            {
                return;
            }
            Button button = buttonTransform.GetComponent<Button>();
            LayoutElement element = buttonTransform.GetComponent<LayoutElement>();
            if (element != null)
            {
                element.minWidth = IsLandscape ? 140f : 100f;
                element.preferredWidth = rewardSize.x;
                element.flexibleWidth = 0f;
            }
            if (button != null && button.image != null)
            {
                button.image.raycastTarget = true;
            }
        }

        private void BuildPauseOverlay(RectTransform root)
        {
            RectTransform modal = UIUtils.CreateRect("PauseModal", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIUtils.CreateImage(modal, "Dim", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0.8f));
            _pauseModal = modal.gameObject;

            Vector2 windowSize;
            Vector2 levelPos;
            Vector2 levelSize;
            int levelFont;
            Vector2 resumeSize;
            Vector2 quitSize;
            int buttonFont;

            if (IsLandscape)
            {
                windowSize = new Vector2(760, 560);
                levelPos = new Vector2(0, 185);
                levelSize = new Vector2(600, 70);
                levelFont = 46;
                resumeSize = new Vector2(360, 90);
                quitSize = new Vector2(300, 72);
                buttonFont = 34;
            }
            else
            {
                windowSize = new Vector2(440, 620);
                levelPos = new Vector2(0, 225);
                levelSize = new Vector2(400, 60);
                levelFont = 38;
                resumeSize = new Vector2(320, 84);
                quitSize = new Vector2(280, 70);
                buttonFont = 28;
            }

            RectTransform window = UIUtils.CreateCenteredRect("PaperWindow", modal, Vector2.zero, windowSize);
            Image windowBg = window.gameObject.AddComponent<Image>();
            windowBg.color = UIUtils.PanelColor;
            UIUtils.AddPaperShadow(window.gameObject);

            _pauseLevelText = UIUtils.CreateCenteredText("LevelText", window, string.Format(LocalizationManager.Instance.GetText("level_format"), 1), levelFont, UIUtils.TextColor, levelPos, levelSize);
            _pauseLevelText.raycastTarget = false;

            _resumeButton = UIUtils.CreateCenteredButton("ResumeButton", window, LocalizationManager.Instance.GetText("resume"), buttonFont, new Vector2(0, 40), resumeSize, () =>
            {
                if (_pauseManager != null)
                {
                    _pauseManager.ResumeGame();
                }
            });
            _quitButton = UIUtils.CreateCenteredButton("QuitToMenuButton", window, LocalizationManager.Instance.GetText("quit_to_menu"), buttonFont, new Vector2(0, -80), quitSize, () =>
            {
                if (_pauseManager != null)
                {
                    _pauseManager.QuitToMenu();
                }
            });

            modal.gameObject.SetActive(false);
        }

        private void BuildInstructionsModal(RectTransform root)
        {
            var host = new GameObject("InstructionsModalHost", typeof(RectTransform));
            host.transform.SetParent(root, false);
            var rect = (RectTransform)host.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            _instructionsModal = host.AddComponent<InstructionsModal>();
            _instructionsModal.Build(root);
        }

        private void BuildHintModal(RectTransform root)
        {
            var host = new GameObject("HintModalHost", typeof(RectTransform));
            host.transform.SetParent(root, false);
            var rect = (RectTransform)host.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            _hintModal = host.AddComponent<HintModal>();
            _hintModal.Build(root);
        }

        private string GetHintLabel()
        {
            return LocalizationManager.Instance != null
                ? LocalizationManager.Instance.GetText("clue_title")
                : "Pista";
        }

        private void ShowHint()
        {
            string hint = WordManager.Instance != null
                ? WordManager.Instance.CurrentClue
                : null;
            if (_hintModal != null)
            {
                _hintModal.Open(hint);
            }
        }

        /// <summary>
        /// Teclado virtual grande: 3 filas con layout automático (Vertical + Horizontal),
        /// teclas que ocupan todo el ancho y alto disponibles (área táctil amplia).
        /// </summary>
        private void BuildKeyboard(RectTransform root, Vector2 keyboardPosition, Vector2 keyboardSize, int fontSize)
        {
            RectTransform keyboard = UIUtils.CreateCenteredRect("KeyboardContainer", root, keyboardPosition, keyboardSize);

            VerticalLayoutGroup vertical = keyboard.gameObject.AddComponent<VerticalLayoutGroup>();
            vertical.spacing = 12f;
            vertical.childControlWidth = true;
            vertical.childControlHeight = true;
            vertical.childForceExpandWidth = true;
            vertical.childForceExpandHeight = true;

            string[] rows = LocalizationManager.Instance.ActiveLanguage == "es"
                ? new[] { "QWERTYUIOP", "ASDFGHJKLÑ", "ZXCVBNM" }
                : new[] { "QWERTYUIOP", "ASDFGHJKL", "ZXCVBNM" };

            for (int row = 0; row < rows.Length; row++)
            {
                RectTransform fila = UIUtils.CreateCenteredRect($"Fila_{row}", keyboard, Vector2.zero, Vector2.zero);
                HorizontalLayoutGroup horizontal = fila.gameObject.AddComponent<HorizontalLayoutGroup>();
                horizontal.spacing = 8f;
                horizontal.childControlWidth = true;
                horizontal.childControlHeight = true;
                horizontal.childForceExpandWidth = true;
                horizontal.childForceExpandHeight = true;

                foreach (char letter in rows[row])
                {
                    Button button = UIUtils.CreateCenteredButton($"Key_{letter}", fila, letter.ToString(), fontSize, Vector2.zero, Vector2.zero, null);
                    button.targetGraphic = button.image;
                    var keyHandler = button.gameObject.AddComponent<KeyButtonHandler>();
                    keyHandler.SetKey(letter);
                    button.onClick.AddListener(keyHandler.OnClick);
                    UIUtils.ApplyPaperKey(button.image);
                    UIUtils.AddPaperShadow(button.gameObject);
                    _keys.Add(letter, button);
                }
            }
        }

        private void ApplyGameState()
        {
            if (GameManager.Instance == null)
            {
                return;
            }

            LocalizationManager localization = LocalizationManager.Instance;
            HangmanGameManager hangman = HangmanGameManager.Instance;

            _headerTitleText.text = FormatoPuerta();
            _timerText.text = TimerManager.Instance != null ? string.Format(localization.GetText("time_format"), TimerManager.Instance.RemainingSeconds) : string.Empty;
            if (_levelDisplayText != null)
            {
                _levelDisplayText.text = string.Format(localization.GetText("level_format"), GameManager.Instance.CurrentLevel);
            }

            if (hangman != null)
            {
                _wordText.text = hangman.DisplayWord;
                if (_attemptsDisplayText != null)
                {
                    _attemptsDisplayText.text = hangman.RemainingGuesses.ToString();
                }
                bool solved = hangman.IsSolved;
                foreach (KeyValuePair<char, Button> pair in _keys)
                {
                    pair.Value.interactable = !solved && !hangman.IsLetterGuessed(pair.Key);
                }
            }
        }

        public override void RefreshLocalization()
        {
            ApplyGameState();
        }

        private void HandleWordStarted(string word)
        {
            _headerTitleText.text = FormatoPuerta();
            _wordText.text = HangmanGameManager.Instance.DisplayWord;
            if (_attemptsDisplayText != null)
            {
                _attemptsDisplayText.text = HangmanGameManager.MaxBadGuesses.ToString();
            }
            if (_levelDisplayText != null)
            {
                _levelDisplayText.text = string.Format(LocalizationManager.Instance.GetText("level_format"), GameManager.Instance.CurrentLevel);
            }
            foreach (Button key in _keys.Values)
            {
                key.interactable = true;
            }
        }

        private void HandleLetterGuessed(char letter, bool correct)
        {
            if (correct)
            {
                _wordText.text = HangmanGameManager.Instance.DisplayWord;
            }
            if (_keys.TryGetValue(char.ToUpperInvariant(letter), out Button key))
            {
                key.interactable = false;
            }
        }

        private void HandleAttemptsChanged(int badGuesses)
        {
            if (_attemptsDisplayText != null)
            {
                _attemptsDisplayText.text = (HangmanGameManager.MaxBadGuesses - badGuesses).ToString();
            }
        }

        private void HandleTimeChanged(int remaining, int total)
        {
            _timerText.text = string.Format(LocalizationManager.Instance.GetText("time_format"), remaining);

            // Alerta de los últimos 10 segundos: color rojo + pulso de escala nativo + tick.
            bool alerta = remaining <= 10 && remaining > 0;
            if (alerta != _alertaTiempo)
            {
                _alertaTiempo = alerta;
                _timerText.color = alerta ? Color.red : UIUtils.TextColor;
                _timerText.transform.localScale = Vector3.one;
            }
            if (alerta)
            {
                AudioManager.Instance?.PlayTick();
            }
        }

        private void Update()
        {
            if (!_alertaTiempo || _timerText == null)
            {
                return;
            }
            float pulso = 1f + Mathf.PingPong(Time.unscaledTime * 2f, 1f) * 0.15f;
            _timerText.transform.localScale = Vector3.one * pulso;
        }

        /// <summary>
        /// Título del HUD: progreso de puertas (MASTER PROMPT, sección 2.3).
        /// </summary>
        private string FormatoPuerta()
        {
            WordManager palabras = WordManager.Instance;
            if (palabras == null || palabras.TotalWords <= 0)
            {
                return string.Format(LocalizationManager.Instance.GetText("level_format"), GameManager.Instance.CurrentLevel);
            }
            int actual = Mathf.Clamp(palabras.CurrentWordIndex + 1, 1, palabras.TotalWords);
            return "Puerta " + actual + "/" + palabras.TotalWords;
        }

        private void HandleWordCompleted(string word)
        {
            foreach (Button key in _keys.Values)
            {
                key.interactable = false;
            }
        }

        private void HandleLivesChanged(int lives)
        {
            if (_livesDisplayText != null)
            {
                _livesDisplayText.text = "x" + Mathf.Max(0, lives);
            }
        }
    }
}
