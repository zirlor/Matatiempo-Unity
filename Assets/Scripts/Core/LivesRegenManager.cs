using UnityEngine;
using Matatiempo.Monetization;

namespace Matatiempo.Core
{
    public sealed class LivesRegenManager : MonoBehaviour
    {
        private const int AdLoadThrottleSeconds = 30;

        private static LivesRegenManager _instance;

        public static LivesRegenManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("LivesRegenManager");
                    _instance = go.AddComponent<LivesRegenManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        private bool _rescueActive;
        private bool _waitingAd;
        private bool _adReadyHold;
        private float _graceEnd;
        private float _rescueEnd;
        private float _nextAdLoadAllowed;

        public bool IsRescueActive => _rescueActive;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            int lives = LivesManager.GetLives();
            if (lives >= LivesManager.MaxRegenLives || lives > 0)
            {
                ClearRescue();
                return;
            }

            float now = Time.realtimeSinceStartup;

            if (_rescueActive)
            {
                if (!AdsReady() && now >= _nextAdLoadAllowed)
                {
                    TryLoadAd();
                }

                // El anuncio listo no cancela el contador: el botón queda habilitado
                // y el rescate cumple su límite para no dejar al jugador bloqueado.
                if (now >= _rescueEnd)
                {
                    LivesManager.AddLives(1);
                    ClearRescue();
                    return;
                }
                return;
            }

            if (_adReadyHold)
            {
                if (AdsReady())
                {
                    return;
                }
                _adReadyHold = false;
                _waitingAd = false;
            }

            if (!_waitingAd)
            {
                _waitingAd = true;
                _graceEnd = now + LivesManager.RescueGraceSeconds;
                TryLoadAd();
            }

            if (now >= _graceEnd)
            {
                if (AdsReady())
                {
                    _adReadyHold = true;
                    _waitingAd = false;
                    return;
                }

                int baseRemaining = LivesManager.GetSecondsUntilNextLife();
                int duration = Mathf.Clamp(baseRemaining, LivesManager.MinRescueRegenSeconds, LivesManager.RescueRegenSeconds);
                _rescueActive = true;
                _rescueEnd = now + duration;
                _waitingAd = false;
            }
        }

        public int SecondsUntilNextLife()
        {
            int lives = LivesManager.GetLives();
            if (lives >= LivesManager.MaxRegenLives)
            {
                return 0;
            }
            if (lives > 0)
            {
                return LivesManager.GetSecondsUntilNextLife();
            }
            if (_rescueActive)
            {
                float remaining = Mathf.Max(0f, _rescueEnd - Time.realtimeSinceStartup);
                int seconds = Mathf.CeilToInt(remaining);
                return Mathf.Clamp(seconds, LivesManager.MinRescueRegenSeconds, LivesManager.RescueRegenSeconds);
            }
            return LivesManager.GetSecondsUntilNextLife();
        }

        public void Refresh()
        {
            LivesManager.GetLives();
            LivesManager.ForceSync();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                Refresh();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                Refresh();
            }
        }

        private void TryLoadAd()
        {
            AdsManager.Instance.LoadAd();
            _nextAdLoadAllowed = Time.realtimeSinceStartup + AdLoadThrottleSeconds;
        }

        private static bool AdsReady()
        {
            return AdsManager.Instance != null && AdsManager.Instance.IsReady;
        }

        private void ClearRescue()
        {
            _rescueActive = false;
            _waitingAd = false;
            _adReadyHold = false;
            _graceEnd = 0f;
            _rescueEnd = 0f;
            _nextAdLoadAllowed = 0f;
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}