using UnityEngine;

namespace Matatiempo.Gameplay
{
    /// <summary>
    /// Cámara 3D en VISTA LATERAL 2.5D: mira perpendicular al plano del túnel (+Z),
    /// sigue al personaje en X con un adelanto hacia la derecha. Sin librerías de tweening.
    /// </summary>
    public class CamaraJuego3D : MonoBehaviour
    {
        [Tooltip("FOV de la cámara (proyección perspectiva).")]
        [SerializeField] private float fovBase = 45f;

        [Tooltip("Adelanto de la cámara en X respecto al personaje.")]
        [SerializeField] private float adelantamientoX = 1.8f;

        [Tooltip("Altura de la cámara (el suelo del túnel queda en la mitad vertical).")]
        [SerializeField] private float alturaY = 2.4f;

        [Tooltip("Distancia de la cámara al plano del túnel (negativa = detrás).")]
        [SerializeField] private float distanciaZ = -11.5f;

        [Tooltip("Inclinación de la cámara (mirando hacia +Z).")]
        [SerializeField] private float inclinacion = 5f;

        [Tooltip("Velocidad de seguimiento.")]
        [SerializeField] private float suavizado = 5f;

        [Tooltip("Duración del pulso de FOV al acertar.")]
        [SerializeField] private float duracionPulsoFov = 0.25f;

        [Tooltip("Magnitud del pulso de FOV.")]
        [SerializeField] private float magnitudPulsoFov = 2f;

        private Camera _camara;
        private Transform _objetivo;
        private float _sacudida;
        private float _pulsoFov;
        private float _tiempoPulso;
        private bool _orbital;
        private float _anguloOrbital;

        private void Awake()
        {
            _camara = GetComponent<Camera>();
            if (_camara == null)
            {
                _camara = gameObject.AddComponent<Camera>();
            }
            _camara.fieldOfView = fovBase;
            _camara.orthographic = false;
        }

        /// <summary>
        /// Define el transform que sigue la cámara (el personaje).
        /// </summary>
        public void AsignarObjetivo(Transform objetivo)
        {
            _objetivo = objetivo;
            if (_objetivo != null)
            {
                transform.position = new Vector3(_objetivo.position.x + adelantamientoX, alturaY, distanciaZ);
                transform.rotation = Quaternion.Euler(inclinacion, 0f, 0f);
            }
        }

        /// <summary>
        /// Pulso de FOV al acertar una letra.
        /// </summary>
        public void PulsoFov()
        {
            _pulsoFov = 1f;
            _tiempoPulso = 0f;
        }

        /// <summary>
        /// Sacudida breve al fallar una letra.
        /// </summary>
        public void Sacudir(float magnitud)
        {
            _sacudida = Mathf.Max(_sacudida, magnitud);
        }

        /// <summary>
        /// Plano orbital cálido (clímax en el Paraíso).
        /// </summary>
        public void IniciarPlanoOrbital()
        {
            _orbital = true;
            _sacudida = 0f;
            _pulsoFov = 0f;
            _camara.fieldOfView = fovBase;
        }

        public void DetenerPlanoOrbital()
        {
            _orbital = false;
        }

        private void LateUpdate()
        {
            if (_objetivo == null)
            {
                return;
            }

            if (_orbital)
            {
                _anguloOrbital += Time.unscaledDeltaTime * 24f;
                float radianes = _anguloOrbital * Mathf.Deg2Rad;
                Vector3 centro = _objetivo.position + Vector3.up * 1.2f;
                Vector3 destinoOrbital = centro + new Vector3(
                    Mathf.Cos(radianes) * 7f,
                    2.2f,
                    Mathf.Sin(radianes) * 7f);
                transform.position = Vector3.Lerp(transform.position, destinoOrbital, Mathf.SmoothStep(0f, 1f, Time.unscaledDeltaTime * 2.5f));
                transform.LookAt(centro);
                return;
            }

            // Seguimiento lateral con adelanto hacia la derecha.
            Vector3 destino = new Vector3(_objetivo.position.x + adelantamientoX, alturaY, distanciaZ);
            transform.position = Vector3.Lerp(transform.position, destino, Mathf.SmoothStep(0f, 1f, Time.deltaTime * suavizado));
            transform.rotation = Quaternion.Euler(inclinacion, 0f, 0f);

            if (_sacudida > 0.001f)
            {
                transform.position += Vector3.up * Mathf.Sin(Time.unscaledTime * 60f) * _sacudida;
                _sacudida = Mathf.Lerp(_sacudida, 0f, Time.deltaTime * 6f);
            }

            if (_pulsoFov > 0f)
            {
                _tiempoPulso += Time.deltaTime / Mathf.Max(0.01f, duracionPulsoFov);
                float t = Mathf.Clamp01(_tiempoPulso);
                float curva = Mathf.Sin(t * Mathf.PI);
                _camara.fieldOfView = fovBase - curva * magnitudPulsoFov;
                if (t >= 1f)
                {
                    _pulsoFov = 0f;
                    _camara.fieldOfView = fovBase;
                }
            }
        }
    }
}
