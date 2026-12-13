using System.Collections;
using UnityEngine;

namespace Matatiempo.Gameplay
{
    /// <summary>
    /// Un tramo del túnel lateral (vista 2.5D) con su puerta de madera, reja metálica
    /// y 6 antorchas rúnicas. Encapsula el estado visual del tramo.
    /// </summary>
    public class TramoTunel
    {
        public const int PosicionesReja = 6;
        private const float AlturaRejaAbierta = 3.2f;
        private const float AlturaRejaCerrada = 0f;
        private const float SegundosAperturaPuerta = 0.8f;

        public GameObject Raiz { get; private set; }
        public GameObject Puerta { get; private set; }
        public GameObject Reja { get; private set; }
        public Vector3 Posicion => Raiz.transform.position;

        private readonly Antorcha[] _antorchas;
        private Coroutine _rejaEnCurso;
        private Coroutine _puertaEnCurso;

        public TramoTunel(GameObject raiz, GameObject puerta, GameObject reja, Antorcha[] antorchas)
        {
            Raiz = raiz;
            Puerta = puerta;
            Reja = reja;
            _antorchas = antorchas;
        }

        public void EncenderAntorchas(int cantidad)
        {
            for (int i = 0; i < _antorchas.Length; i++)
            {
                _antorchas[i].Encender(i < cantidad);
            }
        }

        public void ApagarAntorcha(int indice)
        {
            if (indice >= 0 && indice < _antorchas.Length)
            {
                _antorchas[indice].Apagar();
            }
        }

        /// <summary>
        /// Sube la reja a la fracción indicada (0 = cerrada, 1 = abierta).
        /// </summary>
        public void SubirReja(float fraccion)
        {
            MoverRejaA(fraccion);
        }

        /// <summary>
        /// Baja la reja a la fracción indicada (0 = cerrada, 1 = abierta).
        /// </summary>
        public void BajarReja(float fraccion)
        {
            MoverRejaA(fraccion);
        }

        public void MoverRejaA(float fraccion)
        {
            if (Reja == null)
            {
                return;
            }
            float altura = AlturaRejaCerrada + (AlturaRejaAbierta - AlturaRejaCerrada) * Mathf.Clamp01(fraccion);
            Vector3 posicion = Reja.transform.localPosition;
            posicion.y = altura;
            Reja.transform.localPosition = posicion;
        }

        /// <summary>
        /// Abre la puerta de madera girando 90° hacia el fondo (+Z).
        /// </summary>
        public void AbrirPuertas(MonoBehaviour corrutina)
        {
            if (Puerta == null)
            {
                return;
            }
            Transform hoja = Puerta.transform.Find("HojaPuerta");
            if (_puertaEnCurso != null)
            {
                corrutina.StopCoroutine(_puertaEnCurso);
            }
            _puertaEnCurso = corrutina.StartCoroutine(AnimarPuerta(hoja, 0f, 90f));
        }

        /// <summary>
        /// Cierra la puerta de madera.
        /// </summary>
        public void CerrarPuertas(MonoBehaviour corrutina)
        {
            if (Puerta == null)
            {
                return;
            }
            Transform hoja = Puerta.transform.Find("HojaPuerta");
            if (_puertaEnCurso != null)
            {
                corrutina.StopCoroutine(_puertaEnCurso);
            }
            _puertaEnCurso = corrutina.StartCoroutine(AnimarPuerta(hoja, 90f, 0f));
        }

        /// <summary>
        /// Reinicio instantáneo del tramo al reciclarlo.
        /// </summary>
        public void Reiniciar()
        {
            EncenderAntorchas(0);
            if (Reja != null)
            {
                Vector3 posicionReja = Reja.transform.localPosition;
                posicionReja.y = AlturaRejaCerrada;
                Reja.transform.localPosition = posicionReja;
            }
            Transform hoja = Puerta != null ? Puerta.transform.Find("HojaPuerta") : null;
            if (hoja != null)
            {
                hoja.localRotation = Quaternion.identity;
            }
        }

        private IEnumerator AnimarPuerta(Transform hoja, float anguloInicial, float anguloFinal)
        {
            float transcurrido = 0f;
            while (transcurrido < SegundosAperturaPuerta)
            {
                transcurrido += Time.unscaledDeltaTime;
                float t = Mathf.SmoothStep(0f, 1f, transcurrido / SegundosAperturaPuerta);
                float angulo = Mathf.Lerp(anguloInicial, anguloFinal, t);
                if (hoja != null)
                {
                    // Giro hacia el fondo (+Z) alrededor del eje Y.
                    hoja.localRotation = Quaternion.Euler(0f, angulo, 0f);
                }
                yield return null;
            }
            _puertaEnCurso = null;
        }

        /// <summary>
        /// Una antorcha rúnica: soporte, llama emisiva y luz puntual.
        /// </summary>
        public sealed class Antorcha
        {
            public Light Luz { get; private set; }
            public GameObject Llama { get; private set; }

            public Antorcha(Light luz, GameObject llama)
            {
                Luz = luz;
                Llama = llama;
            }

            public void Encender(bool encendida)
            {
                if (Luz != null)
                {
                    Luz.enabled = encendida;
                }
                if (Llama != null)
                {
                    Llama.SetActive(encendida);
                }
            }

            public void Apagar()
            {
                Encender(false);
            }
        }
    }
}
