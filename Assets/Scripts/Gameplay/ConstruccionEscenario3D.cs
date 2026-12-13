using UnityEngine;

namespace Matatiempo.Gameplay
{
    /// <summary>
    /// Constructor del escenario 3D en VISTA LATERAL 2.5D "El Túnel de las Puertas Selladas".
    /// El personaje camina de izquierda (-X) a derecha (+X). Sin prefabs de KitModular:
    /// todo se construye con primitivas y el shader serializado de RecursosEscenario.
    /// </summary>
    public static class ConstruccionEscenario3D
    {
        // --- Dimensiones del tramo lateral ---
        public const float LongitudTramo = 14f;   // avance en X
        public const float AlturaTramo = 5.5f;    // alto del corredor
        public const float ProfundidadTramo = 4f; // profundidad en Z
        public const float AltoReja = 3.2f;       // recorrido de la reja
        public const int NumeroAntorchas = 6;

        // --- Paleta ---
        public static readonly Color PiedraFondo = new Color(0.145f, 0.161f, 0.196f, 1f); // #252932
        public static readonly Color PiedraSuelo = new Color(0.212f, 0.231f, 0.278f, 1f); // #363B47
        public static readonly Color RocasTecho = new Color(0.110f, 0.122f, 0.149f, 1f);  // #1C1F26
        public static readonly Color MaderaPuerta = new Color(0.36f, 0.22f, 0.11f, 1f);
        public static readonly Color HierroReja = new Color(0.078f, 0.086f, 0.102f, 1f);   // #14161A
        public static readonly Color LlamaAntorcha = new Color(1.0f, 0.72f, 0.28f, 1f);

        // --- Paleta del paraíso ---
        public static readonly Color CespedVibrante = new Color(0.42f, 0.78f, 0.34f, 1f);
        public static readonly Color TroncoArbol = new Color(0.40f, 0.28f, 0.16f, 1f);
        public static readonly Color CopaArbol = new Color(0.30f, 0.68f, 0.28f, 1f);
        public static readonly Color FlorRosa = new Color(0.98f, 0.55f, 0.72f, 1f);
        public static readonly Color FlorAmarilla = new Color(0.98f, 0.86f, 0.32f, 1f);
        public static readonly Color PolenDorado = new Color(1.0f, 0.92f, 0.55f, 1f);

        /// <summary>
        /// Carga un prefab desde Resources. Devuelve null si no existe.
        /// </summary>
        public static GameObject CargarPrefab(string ruta)
        {
            GameObject prefab = Resources.Load<GameObject>(ruta);
            if (prefab == null)
            {
                Debug.LogWarning($"[Escenario3D] Prefab no encontrado en Resources: {ruta}");
            }
            return prefab;
        }

        /// <summary>
        /// Construye un tramo de túnel lateral cerrado con puerta, reja y 6 antorchas.
        /// </summary>
        public static GameObject CrearTramo(Vector3 posicion, Transform padre)
        {
            GameObject tramo = new GameObject("TramoTunel");
            tramo.transform.SetParent(padre, false);
            tramo.transform.position = posicion;

            Material piedraFondo = CrearMaterial(PiedraFondo, "PiedraFondo");
            Material piedraSuelo = CrearMaterial(PiedraSuelo, "PiedraSuelo");
            Material rocasTecho = CrearMaterial(RocasTecho, "RocasTecho");
            Material madera = CrearMaterial(MaderaPuerta, "MaderaPuerta");
            Material hierro = CrearMaterial(HierroReja, "HierroReja");

            // Pared de fondo (nunca se ve el vacío del cielo).
            CrearCaja("BackWall", tramo.transform, new Vector3(LongitudTramo * 0.5f, AlturaTramo * 0.5f, ProfundidadTramo * 0.5f), new Vector3(LongitudTramo, AlturaTramo, 0.4f), piedraFondo);

            // Suelo.
            CrearCaja("Floor", tramo.transform, new Vector3(LongitudTramo * 0.5f, -0.25f, 0f), new Vector3(LongitudTramo, 0.5f, ProfundidadTramo), piedraSuelo);

            // Techo con vigas de madera.
            CrearCaja("Ceiling", tramo.transform, new Vector3(LongitudTramo * 0.5f, AlturaTramo + 0.3f, 0f), new Vector3(LongitudTramo, 0.6f, ProfundidadTramo), rocasTecho);
            for (int v = 0; v < 4; v++)
            {
                float x = 1.5f + v * 3.5f;
                CrearCaja($"Viga_{v}", tramo.transform, new Vector3(x, AlturaTramo - 0.05f, 0f), new Vector3(0.35f, 0.35f, ProfundidadTramo), madera);
            }

            // Muro de puerta al final del tramo (arco abierto de 2.2 x 3.2 en Z/Y).
            float xPuerta = LongitudTramo * 0.5f;
            GameObject muro = new GameObject("MuroPuerta");
            muro.transform.SetParent(tramo.transform, false);
            muro.transform.localPosition = new Vector3(xPuerta, 0f, 0f);

            float anchoArco = 2.2f;
            float altoArco = 3.2f;
            float profundidadMuro = 0.5f;
            float mitadVano = (ProfundidadTramo - anchoArco) * 0.5f;

            // Jambas laterales del arco.
            CrearCaja("JambaIzquierda", muro.transform, new Vector3(0f, altoArco * 0.5f, -anchoArco * 0.5f - mitadVano * 0.5f), new Vector3(profundidadMuro, altoArco, mitadVano), piedraFondo);
            CrearCaja("JambaDerecha", muro.transform, new Vector3(0f, altoArco * 0.5f, anchoArco * 0.5f + mitadVano * 0.5f), new Vector3(profundidadMuro, altoArco, mitadVano), piedraFondo);
            // Dintel.
            CrearCaja("Dintel", muro.transform, new Vector3(0f, altoArco + (AlturaTramo - altoArco) * 0.5f, 0f), new Vector3(profundidadMuro, AlturaTramo - altoArco, anchoArco), piedraFondo);

            // Puerta de madera (una hoja que gira hacia el fondo).
            GameObject puerta = new GameObject("PuertaSellada");
            puerta.transform.SetParent(muro.transform, false);
            puerta.transform.localPosition = new Vector3(0f, altoArco * 0.5f, -anchoArco * 0.5f);
            CrearCaja("HojaPuerta", puerta.transform, new Vector3(0f, 0f, anchoArco * 0.5f), new Vector3(0.28f, altoArco, anchoArco), madera);

            // Reja metálica con 5 barrotes (desciende de Y=3.2 a 0).
            GameObject reja = new GameObject("RejaMetalica");
            reja.transform.SetParent(muro.transform, false);
            reja.transform.localPosition = new Vector3(0.35f, AltoReja, 0f);
            for (int i = 0; i < 5; i++)
            {
                float z = -anchoArco * 0.5f + (anchoArco / 4f) * i;
                CrearCaja($"Barrote_{i}", reja.transform, new Vector3(0f, -AltoReja * 0.5f, z), new Vector3(0.14f, AltoReja, 0.14f), hierro);
            }
            CrearCaja("MarcoReja", reja.transform, new Vector3(0f, AltoReja * 0.5f, 0f), new Vector3(0.16f, 0.16f, anchoArco), hierro);

            // 6 antorchas rúnicas sobre la pared de fondo, antes de la puerta.
            for (int i = 0; i < NumeroAntorchas; i++)
            {
                float x = xPuerta - 3.4f + i * 0.8f;
                Vector3 posAntorcha = new Vector3(x, 2.6f, ProfundidadTramo * 0.5f - 0.35f);
                CrearAntorcha($"Antorcha_{i}", tramo.transform, posAntorcha);
            }

            return tramo;
        }

        /// <summary>
        /// Antorcha rúnica: soporte, llama emisiva y luz puntual cálida sin sombras.
        /// </summary>
        private static void CrearAntorcha(string nombre, Transform padre, Vector3 posicion)
        {
            GameObject antorcha = new GameObject(nombre);
            antorcha.transform.SetParent(padre, false);
            antorcha.transform.localPosition = posicion;

            Material llama = CrearMaterialEmisivo(LlamaAntorcha, "LlamaEmisiva");
            CrearEsfera("Llama", antorcha.transform, new Vector3(0f, 0.18f, 0f), 0.2f, llama);

            Light luz = antorcha.AddComponent<Light>();
            luz.type = LightType.Point;
            luz.color = LlamaAntorcha;
            luz.intensity = 1.2f;
            luz.range = 6f;
            luz.shadows = LightShadows.None;
        }

        /// <summary>
        /// Paraíso Primaveral en vista lateral: pradera, árboles, flores y sol cálido.
        /// </summary>
        public static GameObject CrearParaiso(Vector3 posicion, Transform padre, Material materialCesped, Material materialTronco, Material materialCopa)
        {
            GameObject paraiso = new GameObject("ParaisoPrimaveral");
            paraiso.transform.SetParent(padre, false);
            paraiso.transform.position = posicion;
            paraiso.SetActive(false);

            CrearCaja("Pradera", paraiso.transform, new Vector3(LongitudTramo * 0.5f, -0.25f, 0f), new Vector3(LongitudTramo, 0.5f, ProfundidadTramo * 2f), materialCesped);

            for (int i = 0; i < 6; i++)
            {
                float x = 1.5f + i * 2.4f;
                Vector3 posArbol = new Vector3(x, 0f, Random.Range(-3f, 1f));
                CrearArbol($"Arbol_{i}", paraiso.transform, posArbol, materialTronco, materialCopa);
            }

            Material florRosa = CrearMaterialEmisivo(FlorRosa, "FlorRosa");
            Material florAmarilla = CrearMaterialEmisivo(FlorAmarilla, "FlorAmarilla");
            for (int i = 0; i < 24; i++)
            {
                float x = Random.Range(0.5f, LongitudTramo - 0.5f);
                float z = Random.Range(-4f, 2f);
                Material material = (i % 2 == 0) ? florRosa : florAmarilla;
                CrearEsfera($"Flor_{i}", paraiso.transform, new Vector3(x, 0.25f, z), Random.Range(0.15f, 0.3f), material);
            }

            GameObject sol = new GameObject("SolPrimaveral");
            sol.transform.SetParent(paraiso.transform, false);
            Light luzSol = sol.AddComponent<Light>();
            luzSol.type = LightType.Directional;
            luzSol.color = new Color(1.0f, 0.94f, 0.78f, 1f);
            luzSol.intensity = 1.4f;
            sol.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

            CrearPolen(paraiso.transform, florAmarilla);

            return paraiso;
        }

        // --- Materiales ---

        private static Shader _shaderEstandar;

        /// <summary>
        /// Shader del escenario: se toma de RecursosEscenario (referencia serializada)
        /// porque Shader.Find no es fiable en runtime Android/IL2CPP.
        /// </summary>
        private static Shader ObtenerShader()
        {
            if (_shaderEstandar != null)
            {
                return _shaderEstandar;
            }

            RecursosEscenario recursos = Resources.Load<RecursosEscenario>("RecursosEscenario");
            if (recursos != null && recursos.ShaderEstandar != null)
            {
                _shaderEstandar = recursos.ShaderEstandar;
                return _shaderEstandar;
            }

            _shaderEstandar = Shader.Find("Standard");
            if (_shaderEstandar == null)
            {
                Debug.LogError("[Escenario3D] No se pudo resolver el shader del escenario.");
            }
            return _shaderEstandar;
        }

        public static Material CrearMaterial(Color color, string nombre)
        {
            Shader shader = ObtenerShader();
            Material material = new Material(shader);
            material.name = nombre;
            material.color = color;
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
            }
            return material;
        }

        public static Material CrearMaterialEmisivo(Color color, string nombre)
        {
            Material material = CrearMaterial(color, nombre);
            if (material.HasProperty("_EmissionColor"))
            {
                material.SetColor("_EmissionColor", color * 1.4f);
            }
            return material;
        }

        // --- Utilidades ---

        private static GameObject CrearCaja(string nombre, Transform padre, Vector3 posicion, Vector3 tamano, Material material)
        {
            GameObject caja = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caja.name = nombre;
            caja.transform.SetParent(padre, false);
            caja.transform.localPosition = posicion;
            caja.transform.localScale = tamano;
            AplicarMaterial(caja, material);
            return caja;
        }

        private static GameObject CrearEsfera(string nombre, Transform padre, Vector3 posicion, float radio, Material material)
        {
            GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            esfera.name = nombre;
            esfera.transform.SetParent(padre, false);
            esfera.transform.localPosition = posicion;
            esfera.transform.localScale = Vector3.one * (radio * 2f);
            AplicarMaterial(esfera, material);
            return esfera;
        }

        private static void AplicarMaterial(GameObject objetivo, Material material)
        {
            if (objetivo == null || material == null)
            {
                return;
            }
            Renderer renderer = objetivo.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static GameObject CrearArbol(string nombre, Transform padre, Vector3 posicion, Material materialTronco, Material materialCopa)
        {
            GameObject arbol = new GameObject(nombre);
            arbol.transform.SetParent(padre, false);
            arbol.transform.position = posicion;

            CrearCaja("Tronco", arbol.transform, new Vector3(0f, 1.2f, 0f), new Vector3(0.4f, 2.4f, 0.4f), materialTronco);
            CrearEsfera("Copa", arbol.transform, new Vector3(0f, 3.1f, 0f), 1.5f, materialCopa);
            CrearEsfera("CopaSecundaria", arbol.transform, new Vector3(0.6f, 2.6f, 0.3f), 1.0f, materialCopa);

            return arbol;
        }

        private static GameObject CrearPolen(Transform padre, Material materialPolen)
        {
            GameObject polen = new GameObject("PolenDorado");
            polen.transform.SetParent(padre, false);

            ParticleSystem particulas = polen.AddComponent<ParticleSystem>();
            var main = particulas.main;
            main.startLifetime = 4f;
            main.startSize = 0.12f;
            main.startColor = PolenDorado;
            main.maxParticles = 40;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emision = particulas.emission;
            emision.rateOverTime = 8f;

            var forma = particulas.shape;
            forma.shapeType = ParticleSystemShapeType.Box;
            forma.scale = new Vector3(24f, 6f, 24f);

            var renderer = polen.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.material = materialPolen;
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
            }

            return polen;
        }
    }
}
