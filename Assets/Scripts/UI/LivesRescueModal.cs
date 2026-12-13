using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Matatiempo.Core;
using Matatiempo.Monetization;

namespace Matatiempo.UI
{
    public class LivesRescueModal : MonoBehaviour
    {
        private GameObject _modal;
        private TextMeshProUGUI _bodyText;
        private Button _adButton;
        private TextMeshProUGUI _adLabel;
        private float _lastRefresh = -999f;

        private bool IsLandscape => Screen.width > Screen.height;

        public void Build(RectTransform parent)
        {
            if (_modal != null)
            {
                Destroy(_modal);
            }

            RectTransform modal = UIUtils.CreateRect("LivesRescueModal", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            UIUtils.CreateImage(modal, "Dim", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0.65f));
            _modal = modal.gameObject;

            Vector2 windowSize;
            Vector2 titlePos;
            Vector2 titleSize;
            Vector2 bodyPos;
            Vector2 bodySize;
            Vector2 adPos;
            Vector2 adSize;
            Vector2 closePos;
            Vector2 closeSize;
            int titleFont;
            int bodyFont;
            int adFont;
            int closeFont;

            if (IsLandscape)
            {
                windowSize = new Vector2(760f, 460f);
                titlePos = new Vector2(0f, 170f);
                titleSize = new Vector2(620f, 60f);
                titleFont = 36;
                bodyPos = new Vector2(0f, 55f);
                bodySize = new Vector2(660f, 140f);
                bodyFont = 22;
                adPos = new Vector2(0f, -75f);
                adSize = new Vector2(440f, 76f);
                adFont = 28;
                closePos = new Vector2(0f, -185f);
                closeSize = new Vector2(260f, 60f);
                closeFont = 24;
            }
            else
            {
                windowSize = new Vector2(440f, 680f);
                titlePos = new Vector2(0f, 285f);
                titleSize = new Vector2(380f, 60f);
                titleFont = 30;
                bodyPos = new Vector2(0f, 175f);
                bodySize = new Vector2(400f, 220f);
                bodyFont = 20;
                adPos = new Vector2(0f, -40f);
                adSize = new Vector2(360f, 84f);
                adFont = 26;
                closePos = new Vector2(0f, -175f);
                closeSize = new Vector2(280f, 72f);
                closeFont = 24;
            }

            RectTransform window = UIUtils.CreateCenteredRect("PaperWindow", modal, Vector2.zero, windowSize);
            Image windowBg = window.gameObject.AddComponent<Image>();
            windowBg.color = UIUtils.PanelColor;
            UIUtils.AddPaperShadow(window.gameObject);

            TextMeshProUGUI title = UIUtils.CreateCenteredText("ModalTitle", window, L("lives_rescue_title", "Sin vidas"), titleFont, UIUtils.TextColor, titlePos, titleSize);
            title.fontStyle = FontStyles.Bold;

            _bodyText = UIUtils.CreateCenteredText("ModalBody", window, string.Empty, bodyFont, UIUtils.TextColor, bodyPos, bodySize);
            _bodyText.enableWordWrapping = true;
            _bodyText.enableAutoSizing = true;
            _bodyText.fontSizeMin = 16f;
            _bodyText.fontSizeMax = bodyFont;

            _adButton = UIUtils.CreateCenteredButton("AdButton", window, L("lives_rescue_loading", "Cargando anuncio..."), adFont, adPos, adSize, OnAdClicked);
            _adButton.interactable = false;
            foreach (Transform child in _adButton.transform)
            {
                _adLabel = child.GetComponent<TextMeshProUGUI>();
                if (_adLabel != null)
                {
                    break;
                }
            }

            UIUtils.CreateCenteredButton("CloseButton", window, L("lives_rescue_close", "Cerrar"), closeFont, closePos, closeSize, Close);

            _modal.SetActive(false);
        }

        public void Show()
        {
            if (_modal == null)
            {
                return;
            }
            _modal.SetActive(true);
            _lastRefresh = -999f;
            Refresh();
        }

        public void Close()
        {
            if (_modal != null)
            {
                _modal.SetActive(false);
            }
        }

        public bool IsOpen => _modal != null && _modal.activeSelf;

        private void Update()
        {
            if (_modal == null || !_modal.activeSelf)
            {
                return;
            }
            if (Time.unscaledTime - _lastRefresh < 0.25f)
            {
                return;
            }
            _lastRefresh = Time.unscaledTime;
            Refresh();
        }

        public void Refresh()
        {
            if (_modal == null || !_modal.activeSelf || _bodyText == null || _adButton == null)
            {
                return;
            }

            int lives = LivesManager.GetLives();
            if (lives > 0)
            {
                Close();
                return;
            }

            int seconds = LivesRegenManager.Instance != null
                ? LivesRegenManager.Instance.SecondsUntilNextLife()
                : LivesManager.GetSecondsUntilNextLife();
            string time = FormatTime(seconds);

            _bodyText.text = string.Format(L("lives_rescue_body", "Vuelve en {0} para ganar una vida, o mira un anuncio para ganar una vida ahora."), time);

            bool ready = AdsManager.Instance != null && AdsManager.Instance.IsReady;
            _adButton.interactable = ready;
            if (_adLabel != null)
            {
                _adLabel.text = ready
                    ? L("lives_rescue_ad", "Ver anuncio (+1)")
                    : L("lives_rescue_loading", "Cargando anuncio...");
            }
        }

        private void OnAdClicked()
        {
            if (AdsManager.Instance == null)
            {
                return;
            }
            AdsManager.Instance.ShowRewarded(success =>
            {
                if (success)
                {
                    LivesManager.AddLives(1);
                }
                Refresh();
            });
        }

        private static string FormatTime(int seconds)
        {
            seconds = Mathf.Max(0, seconds);
            return string.Format("{0:00}:{1:00}", seconds / 60, seconds % 60);
        }

        private static string L(string key, string fallback)
        {
            return LocalizationManager.Instance != null ? LocalizationManager.Instance.GetText(key) : fallback;
        }
    }
}