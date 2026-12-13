using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Matatiempo.Core;

namespace Matatiempo.Gameplay
{
    /// <summary>
    /// Controlador del modo 3D en VISTA LATERAL 2.5D "El Túnel de las Puertas Selladas".
    /// El personaje camina de izquierda (-X) a derecha (+X) hacia cada puerta.
    /// No modifica la lógica de negocio: solo la refleja visualmente.
    /// Animaciones 100% nativas (Animator + corrutinas con Mathf.SmoothStep/Vector3.Lerp).
    /// </summary>
    public class DoorEscape3DController : MonoBehaviour
    {
        [Header("Personaje")]
        [SerializeField] private GameObject prefabPersonaje;
        [SerializeField] private Animator animadorPersonaje;

        [Header("Escenario")]
        [SerializeField] private int numeroTramos = 3;

        [Header("Cámara")]
        [SerializeField] private Camera camaraJuego;

        // --- Triggers del Animator ---
        private const string TriggerIdle = "Idle_Alert";
        private const string TriggerRun = "Run";
        private const string TriggerAcierto = "Cheer_Short";
        private const string TriggerFallo = "Frustrated";
        private const string TriggerDerrota = "Defeat_Sit";
        private const string TriggerRescate = "StandUp_Ready";
        private const string TriggerCelebracion = "Celebrate_Mini";
        private const string TriggerVictoria = "Victory_Dance";

        // --- Coreografía lateral ---
        private const float SegundosAproximacion = 1.2f;
        private const float SegundosCruce = 1.1f;
        private const float SacudidaFallo = 0.08f;
        private const int SegundosExtraRescate = 10;
        private const int FallosPerdonadosRescate = 2;
        private const float AlturaPersonaje = 0f;
        private const float DistanciaPuerta = 2.2f;

        private GameObject _personaje;
        private Transform _transformPersonaje;
        private CamaraJuego3D _camaraControl;
        private GameObject _raizEscenario;
        private readonly List<TramoTunel> _tramos = new List<TramoTunel>();
        private GameObject _paraiso;
        private int _indiceTramoActivo;
        private int _errores;
        private float _desplazamientoX;
        private bool _nivelEnCurso;
        private bool _coreografiaEnCurso;
        private Coroutine _coreografia;

        private Material _materialCesped;
        private Material _materialTronco;
        private Material _materialCopa;

        private void Awake()
        {
            // Ambiente cálido tenue para el túnel.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.46f, 0.42f, 1f);
            RenderSettings.ambientIntensity = 1f;

            if (camaraJuego == null)
            {
                camaraJuego = Camera.main;
            }
            if (camaraJuego != null)
            {
                camaraJuego.orthographic = false;
                camaraJuego.backgroundColor = new Color(0.05f, 0.05f, 0.07f, 1f);
                camaraJuego.clearFlags = CameraClearFlags.SolidColor;
                _camaraControl = camaraJuego.GetComponent<CamaraJuego3D>();
                if (_camaraControl == null)
                {
                    _camaraControl = camaraJuego.gameObject.AddComponent<CamaraJuego3D>();
                }
            }
        }

        private void OnEnable()
        {
            GameEvents.WordStarted += HandleWordStarted;
            GameEvents.LetterGuessed += HandleLetterGuessed;
            GameEvents.WordFailed += HandleWordFailed;
            GameEvents.TimeUp += HandleTimeUp;
            GameEvents.WordCompleted += HandleWordCompleted;
            GameEvents.LevelCompleted += HandleLevelCompleted;
            GameEvents.RewardedLifeGranted += HandleRewardedLifeGranted;
        }

        private void OnDisable()
        {
            GameEvents.WordStarted -= HandleWordStarted;
            GameEvents.LetterGuessed -= HandleLetterGuessed;
            GameEvents.WordFailed -= HandleWordFailed;
            GameEvents.TimeUp -= HandleTimeUp;
            GameEvents.WordCompleted -= HandleWordCompleted;
            GameEvents.LevelCompleted -= HandleLevelCompleted;
            GameEvents.RewardedLifeGranted -= HandleRewardedLifeGranted;

            if (_coreografia != null)
            {
                StopCoroutine(_coreografia);
                _coreografia = null;
            }
            _coreografiaEnCurso = false;
        }

        private void Start()
        {
            ConstruirEscenario();
        }

        // --- Construcción del escenario lateral ---

        private void ConstruirEscenario()
        {
            _materialCesped = ConstruccionEscenario3D.CrearMaterial(ConstruccionEscenario3D.CespedVibrante, "CespedParaiso");
            _materialTronco = ConstruccionEscenario3D.CrearMaterial(ConstruccionEscenario3D.TroncoArbol, "TroncoArbol");
            _materialCopa = ConstruccionEscenario3D.CrearMaterial(ConstruccionEscenario3D.CopaArbol, "CopaArbol");

            _raizEscenario = new GameObject("Escenario3D");
            _raizEscenario.transform.SetParent(transform, false);

            for (int i = 0; i < numeroTramos; i++)
            {
                Vector3 posicion = new Vector3(i * ConstruccionEscenario3D.LongitudTramo, 0f, 0f);
                GameObject tramoRaiz = ConstruccionEscenario3D.CrearTramo(posicion, _raizEscenario.transform);
                GameObject puerta = tramoRaiz.transform.Find("MuroPuerta")?.gameObject;
                GameObject reja = puerta != null ? puerta.transform.Find("RejaMetalica")?.gameObject : null;
                TramoTunel.Antorcha[] antorchas = ExtraerAntorchas(tramoRaiz);
                _tramos.Add(new TramoTunel(tramoRaiz, puerta, reja, antorchas));
            }

            Vector3 posicionParaiso = new Vector3(numeroTramos * ConstruccionEscenario3D.LongitudTramo, 0f, 0f);
            _paraiso = ConstruccionEscenario3D.CrearParaiso(posicionParaiso, _raizEscenario.transform, _materialCesped, _materialTronco, _materialCopa);

            CrearPersonaje();
            _indiceTramoActivo = 0;
            _desplazamientoX = 0f;
            ConfigurarTramoActivo();
        }

        private static TramoTunel.Antorcha[] ExtraerAntorchas(GameObject tramoRaiz)
        {
            TramoTunel.Antorcha[] antorchas = new TramoTunel.Antorcha[ConstruccionEscenario3D.NumeroAntorchas];
            for (int i = 0; i < ConstruccionEscenario3D.NumeroAntorchas; i++)
            {
                Transform antorcha = tramoRaiz.transform.Find($"Antorcha_{i}");
                if (antorcha == null)
                {
                    continue;
                }
                Light luz = antorcha.GetComponentInChildren<Light>(true);
                Transform llama = antorcha.Find("Llama");
                antorchas[i] = new TramoTunel.Antorcha(luz, llama != null ? llama.gameObject : null);
            }
            return antorchas;
        }

        private void CrearPersonaje()
        {
            if (prefabPersonaje == null)
            {
                prefabPersonaje = ConstruccionEscenario3D.CargarPrefab("Personajes/PersonajeJugador");
            }

            if (prefabPersonaje != null)
            {
                _personaje = Instantiate(prefabPersonaje, _raizEscenario.transform);
                _personaje.name = "PersonajeJugador";
            }
            else
            {
                _personaje = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                _personaje.name = "PersonajePlaceholder";
                _personaje.transform.SetParent(_raizEscenario.transform, false);
                Renderer renderer = _personaje.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.sharedMaterial = ConstruccionEscenario3D.CrearMaterial(new Color(0.85f, 0.62f, 0.35f, 1f), "PlaceholderPersonaje");
                }
            }

            _transformPersonaje = _personaje.transform;
            _transformPersonaje.position = new Vector3(1.5f, AlturaPersonaje, 0f);
            _transformPersonaje.rotation = Quaternion.Euler(0f, 90f, 0f);

            if (animadorPersonaje == null)
            {
                animadorPersonaje = _personaje.GetComponentInChildren<Animator>();
            }

            if (_camaraControl != null)
            {
                _camaraControl.AsignarObjetivo(_transformPersonaje);
                _camaraControl.DetenerPlanoOrbital();
            }
        }

        // --- Configuración por palabra ---

        private void ConfigurarTramoActivo()
        {
            TramoTunel tramo = _tramos[_indiceTramoActivo];
            tramo.CerrarPuertas(this);
            tramo.SubirReja(1f);
            tramo.EncenderAntorchas(ConstruccionEscenario3D.NumeroAntorchas);

            _transformPersonaje.position = new Vector3(_desplazamientoX + 1.5f, AlturaPersonaje, 0f);
            _transformPersonaje.rotation = Quaternion.Euler(0f, 90f, 0f);
        }

        private bool EsUltimaPalabraDelNivel
        {
            get
            {
                return WordManager.Instance != null
                    && WordManager.Instance.CurrentWordIndex >= WordManager.Instance.TotalWords;
            }
        }

        // --- Manejadores de eventos ---

        private void HandleWordStarted(string word)
        {
            _nivelEnCurso = true;
            _errores = 0;

            if (EsUltimaPalabraDelNivel)
            {
                AcoplarParaiso();
            }
            else if (_paraiso != null)
            {
                _paraiso.SetActive(false);
                _camaraControl?.DetenerPlanoOrbital();
            }

            ConfigurarTramoActivo();
            _coreografia = StartCoroutine(AproximacionPuerta());
        }

        private void HandleLetterGuessed(char letter, bool correct)
        {
            if (!_nivelEnCurso || _coreografiaEnCurso)
            {
                return;
            }

            if (correct)
            {
                DispararTrigger(TriggerAcierto);
                _camaraControl?.PulsoFov();
                AudioManager.Instance?.PlayCorrect();
            }
            else
            {
                _errores++;
                TramoTunel tramo = _tramos[_indiceTramoActivo];
                tramo.ApagarAntorcha(_errores - 1);
                tramo.BajarReja(1f - _errores / (float)HangmanGameManager.MaxBadGuesses);
                DispararTrigger(TriggerFallo);
                _camaraControl?.Sacudir(SacudidaFallo);
                AudioManager.Instance?.PlayWrong();
            }
        }

        private void HandleWordFailed(string word)
        {
            if (!_nivelEnCurso)
            {
                return;
            }
            SellarPuerta();
            DispararTrigger(TriggerDerrota);
            AudioManager.Instance?.PlayLose();
        }

        private void HandleTimeUp()
        {
            if (!_nivelEnCurso)
            {
                return;
            }
            SellarPuerta();
            DispararTrigger(TriggerDerrota);
            AudioManager.Instance?.PlayLose();
        }

        private void HandleWordCompleted(string word)
        {
            if (!_nivelEnCurso || _coreografiaEnCurso)
            {
                return;
            }

            _coreografia = EsUltimaPalabraDelNivel
                ? StartCoroutine(HuidaAlParaiso())
                : StartCoroutine(AvanzarSiguienteTramo());
        }

        private void HandleLevelCompleted(int level)
        {
            _nivelEnCurso = false;
        }

        private void HandleRewardedLifeGranted()
        {
            RestaurarPorRecompensa();
        }

        // --- Coreografía ---

        private void SellarPuerta()
        {
            TramoTunel tramo = _tramos[_indiceTramoActivo];
            tramo.BajarReja(0f);
            tramo.EncenderAntorchas(0);
            tramo.CerrarPuertas(this);
        }

        private void AbrirPuertaAlParaiso()
        {
            TramoTunel tramo = _tramos[_indiceTramoActivo];
            tramo.AbrirPuertas(this);
            tramo.SubirReja(1f);
        }

        /// <summary>
        /// Coloca el Paraíso Primaveral justo después del tramo activo.
        /// </summary>
        private void AcoplarParaiso()
        {
            if (_paraiso == null)
            {
                return;
            }

            float xParaiso = _desplazamientoX + ConstruccionEscenario3D.LongitudTramo;
            foreach (TramoTunel tramo in _tramos)
            {
                Vector3 posicion = tramo.Raiz.transform.position;
                if (Mathf.Abs(posicion.x - xParaiso) < 0.5f)
                {
                    tramo.Raiz.transform.position = new Vector3(xParaiso + ConstruccionEscenario3D.LongitudTramo, 0f, 0f);
                }
            }

            _paraiso.transform.position = new Vector3(xParaiso, 0f, 0f);
            _paraiso.SetActive(true);
        }

        /// <summary>
        /// Caminata de aproximación: de la izquierda del tramo hasta frente a la puerta.
        /// </summary>
        private IEnumerator AproximacionPuerta()
        {
            _coreografiaEnCurso = true;
            DispararTrigger(TriggerRun);

            Vector3 origen = _transformPersonaje.position;
            Vector3 destino = new Vector3(_desplazamientoX + ConstruccionEscenario3D.LongitudTramo * 0.5f - DistanciaPuerta, AlturaPersonaje, 0f);

            float transcurrido = 0f;
            while (transcurrido < SegundosAproximacion)
            {
                transcurrido += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, transcurrido / SegundosAproximacion);
                _transformPersonaje.position = Vector3.Lerp(origen, destino, t);
                yield return null;
            }

            _transformPersonaje.rotation = Quaternion.Euler(0f, 90f, 0f);
            DispararTrigger(TriggerIdle);
            _coreografiaEnCurso = false;
            _coreografia = null;
        }

        private IEnumerator AvanzarSiguienteTramo()
        {
            _coreografiaEnCurso = true;

            TramoTunel tramoActual = _tramos[_indiceTramoActivo];
            tramoActual.AbrirPuertas(this);
            DispararTrigger(TriggerRun);

            Vector3 origen = _transformPersonaje.position;
            Vector3 destino = new Vector3(_desplazamientoX + ConstruccionEscenario3D.LongitudTramo + 1f, AlturaPersonaje, 0f);

            float transcurrido = 0f;
            while (transcurrido < SegundosCruce)
            {
                transcurrido += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, transcurrido / SegundosCruce);
                _transformPersonaje.position = Vector3.Lerp(origen, destino, t);
                yield return null;
            }

            // Celebración al cruzar el umbral, girando ligeramente hacia la cámara.
            _transformPersonaje.rotation = Quaternion.Euler(0f, 150f, 0f);
            DispararTrigger(TriggerCelebracion);
            yield return new WaitForSecondsRealtime(0.8f);

            // Reciclado espacial: el tramo cruzado se mueve al frente del túnel.
            _desplazamientoX += ConstruccionEscenario3D.LongitudTramo;
            float frente = _desplazamientoX + (_tramos.Count - 1) * ConstruccionEscenario3D.LongitudTramo;
            tramoActual.Raiz.transform.position = new Vector3(frente, 0f, 0f);
            tramoActual.Reiniciar();

            _indiceTramoActivo = (_indiceTramoActivo + 1) % _tramos.Count;
            ConfigurarTramoActivo();
            _transformPersonaje.rotation = Quaternion.Euler(0f, 90f, 0f);
            _coreografia = StartCoroutine(AproximacionPuerta());
        }

        private IEnumerator HuidaAlParaiso()
        {
            _coreografiaEnCurso = true;

            AbrirPuertaAlParaiso();
            DispararTrigger(TriggerRun);

            Vector3 origen = _transformPersonaje.position;
            Vector3 destino = new Vector3(_paraiso.transform.position.x + ConstruccionEscenario3D.LongitudTramo * 0.5f, AlturaPersonaje, 0f);

            float duracion = SegundosCruce * 1.6f;
            float transcurrido = 0f;
            while (transcurrido < duracion)
            {
                transcurrido += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, transcurrido / duracion);
                _transformPersonaje.position = Vector3.Lerp(origen, destino, t);
                yield return null;
            }

            _transformPersonaje.rotation = Quaternion.Euler(0f, 180f, 0f);
            DispararTrigger(TriggerVictoria);
            _camaraControl?.IniciarPlanoOrbital();
            AudioManager.Instance?.PlayLevelUp();

            _coreografiaEnCurso = false;
            _coreografia = null;
        }

        /// <summary>
        /// Rescate con anuncio recompensado: perdona fallos reales, restaura antorchas,
        /// sube la reja y añade tiempo extra al cronómetro.
        /// </summary>
        public void RestaurarPorRecompensa()
        {
            if (!_nivelEnCurso)
            {
                return;
            }

            HangmanGameManager.Instance?.PerdonarFallos(FallosPerdonadosRescate);
            TimerManager.Instance?.AddSeconds(SegundosExtraRescate);

            _errores = Mathf.Max(0, _errores - FallosPerdonadosRescate);
            TramoTunel tramo = _tramos[_indiceTramoActivo];
            tramo.EncenderAntorchas(ConstruccionEscenario3D.NumeroAntorchas - _errores);
            tramo.SubirReja(1f - _errores / (float)HangmanGameManager.MaxBadGuesses);
            DispararTrigger(TriggerRescate);
        }

        private void DispararTrigger(string nombre)
        {
            if (string.IsNullOrEmpty(nombre) || animadorPersonaje == null)
            {
                return;
            }
            animadorPersonaje.SetTrigger(nombre);
        }
    }
}
