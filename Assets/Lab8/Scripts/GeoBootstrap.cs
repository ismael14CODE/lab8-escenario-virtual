using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lab8
{
    /// <summary>
    /// Construye todo el escenario "Campus GeoRA": plaza, fuente con globo de satélites,
    /// edificios, árboles, faroles, mirador, puntos de interés geolocalizados, jugador y sistemas.
    ///
    /// Se usa de dos formas:
    ///  1) Menú "Lab 8 > Crear escenario virtual" (recomendado): crea la escena en el Editor y la guarda.
    ///  2) Poner este script en un GameObject vacío y darle Play: el escenario se crea al iniciar.
    /// </summary>
    public class GeoBootstrap : MonoBehaviour
    {
        [Header("Coordenadas reales del centro de la plaza (ejemplo; cámbialas por las tuyas)")]
        public double originLatitude = -8.1116;
        public double originLongitude = -79.0288;

        [Tooltip("Si el objeto no tiene hijos al darle Play, construye el escenario automáticamente.")]
        public bool buildOnPlayIfEmpty = true;

        /// <summary>El Editor lo usa para guardar los materiales como archivos .mat.</summary>
        public static Func<string, Color, float, float, Material> MaterialProvider;

        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();
        enum Col { None, Default, Mesh }

        // Distribución del campus (1 unidad = 1 metro, +Z = norte, +X = este)
        const float BuildingDistance = 56f;
        const float WorldHalfSize = 70f;
        static readonly Vector3 HillCenter = new Vector3(40f, 0f, 40f);

        void Awake()
        {
            if (buildOnPlayIfEmpty && transform.childCount == 0) Build();
        }

        // ====================================================================== construcción

        public void Build()
        {
            materials.Clear();
            for (int i = transform.childCount - 1; i >= 0; i--) SafeDestroy(transform.GetChild(i).gameObject);

            var env = Group("Entorno");
            var deco = Group("Decoracion");
            var pois = Group("PuntosDeInteres");

            // --- Luz del sol y ambiente
            var sunGo = new GameObject("Sol");
            sunGo.transform.SetParent(env, false);
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 170f;

            // --- Suelo, plaza y caminos
            Prim(PrimitiveType.Plane, "Cesped", env, Vector3.zero, new Vector3(WorldHalfSize * 2 / 10f, 1, WorldHalfSize * 2 / 10f),
                Mat("Cesped", new Color(0.36f, 0.58f, 0.30f)), Col.Default);
            Prim(PrimitiveType.Cylinder, "Plaza", env, new Vector3(0, 0.03f, 0), new Vector3(32, 0.03f, 32),
                Mat("Piedra", new Color(0.78f, 0.74f, 0.68f), 0, 0.15f), Col.None);
            Prim(PrimitiveType.Cylinder, "PlazaBorde", env, new Vector3(0, 0.02f, 0), new Vector3(34, 0.02f, 34),
                Mat("PiedraOscura", new Color(0.45f, 0.42f, 0.40f)), Col.None);
            var path = Mat("Camino", new Color(0.70f, 0.64f, 0.55f));
            float pathLen = BuildingDistance - 16f;
            float pathMid = 16f + pathLen / 2f - 8f;
            Prim(PrimitiveType.Cube, "CaminoNorte", env, new Vector3(0, 0.02f, pathMid), new Vector3(4.5f, 0.04f, pathLen), path, Col.None);
            Prim(PrimitiveType.Cube, "CaminoSur", env, new Vector3(0, 0.02f, -pathMid), new Vector3(4.5f, 0.04f, pathLen), path, Col.None);
            Prim(PrimitiveType.Cube, "CaminoEste", env, new Vector3(pathMid, 0.02f, 0), new Vector3(pathLen, 0.04f, 4.5f), path, Col.None);
            Prim(PrimitiveType.Cube, "CaminoOeste", env, new Vector3(-pathMid, 0.02f, 0), new Vector3(pathLen, 0.04f, 4.5f), path, Col.None);
            Prim(PrimitiveType.Cube, "CaminoMirador", env, new Vector3(22f, 0.02f, 22f), new Vector3(3f, 0.04f, 26f), path, Col.None,
                Quaternion.Euler(0, 45f, 0));

            // --- Muro perimetral
            var wall = Mat("Muro", new Color(0.62f, 0.55f, 0.50f));
            float w = WorldHalfSize;
            Prim(PrimitiveType.Cube, "MuroN", env, new Vector3(0, 0.9f, w), new Vector3(w * 2, 1.8f, 1f), wall, Col.Default);
            Prim(PrimitiveType.Cube, "MuroS", env, new Vector3(0, 0.9f, -w), new Vector3(w * 2, 1.8f, 1f), wall, Col.Default);
            Prim(PrimitiveType.Cube, "MuroE", env, new Vector3(w, 0.9f, 0), new Vector3(1f, 1.8f, w * 2), wall, Col.Default);
            Prim(PrimitiveType.Cube, "MuroO", env, new Vector3(-w, 0.9f, 0), new Vector3(1f, 1.8f, w * 2), wall, Col.Default);

            // --- Fuente central con globo de satélites GPS (símbolo del proyecto)
            BuildFountain(env);

            // --- Edificios del campus
            Building(env, "Biblioteca", new Vector3(0, 0, BuildingDistance), new Vector3(22, 10, 12), new Color(0.80f, 0.42f, 0.30f));
            Building(env, "Laboratorio RA", new Vector3(BuildingDistance, 0, 0), new Vector3(16, 13, 14), new Color(0.30f, 0.45f, 0.75f));
            Building(env, "Cafeteria", new Vector3(0, 0, -BuildingDistance), new Vector3(16, 6, 11), new Color(0.88f, 0.72f, 0.35f));
            Building(env, "Auditorio", new Vector3(-BuildingDistance, 0, 0), new Vector3(20, 9, 16), new Color(0.55f, 0.38f, 0.65f));
            BuildHill(env);

            // --- Decoración: árboles, faroles, bancas
            var lamps = new List<Light>();
            BuildTrees(deco);
            BuildLamps(deco, lamps);
            BuildBenches(deco);

            // --- Jugador
            var player = BuildPlayer();

            // --- Sistemas (GPS simulado, ciclo día/noche, interfaz)
            var sys = new GameObject("Sistemas");
            sys.transform.SetParent(transform, false);
            var geo = sys.AddComponent<GeoLocationSimulator>();
            geo.originLatitude = originLatitude;
            geo.originLongitude = originLongitude;
            geo.target = player.transform;
            var dn = sys.AddComponent<DayNightCycle>();
            dn.sun = sun;
            dn.streetLights = lamps;
            dn.Apply();
            var hud = sys.AddComponent<GeoHUD>();
            hud.player = player;
            hud.playerCamera = player.GetComponentInChildren<Camera>();
            hud.dayNight = dn;

            // --- Puntos de interés geolocalizados
            float front = BuildingDistance - 14f;
            Poi(pois, geo, "Biblioteca Central", new Vector3(0, 0, front), new Color(1f, 0.45f, 0.35f),
                "Más de 40 000 libros y salas de estudio. En una app real, aquí aparecería el horario y la disponibilidad de salas.");
            Poi(pois, geo, "Laboratorio de RA", new Vector3(front, 0, 0), new Color(0.35f, 0.65f, 1f),
                "Aquí se prueban apps con Unity, Vuforia y ARCore. La RA por localización usa el GPS para saber qué contenido mostrar.");
            Poi(pois, geo, "Cafetería", new Vector3(0, 0, -front), new Color(1f, 0.75f, 0.25f),
                "Punto de encuentro de estudiantes. Una app de RA podría mostrar el menú del día al acercarte.");
            Poi(pois, geo, "Auditorio", new Vector3(-front, 0, 0), new Color(0.75f, 0.45f, 1f),
                "Sala de conferencias y presentaciones finales de proyectos.");
            Poi(pois, geo, "Mirador", HillCenter + new Vector3(0, 1.6f, 0), new Color(0.35f, 1f, 0.6f),
                "El punto más alto del campus. Desde aquí se ve toda la plaza. Fíjate cómo cambia la latitud y longitud al moverte.");
            Poi(pois, geo, "Fuente GPS", new Vector3(0, 0, -9f), new Color(0.3f, 0.95f, 0.95f),
                "El globo representa los satélites GPS: el teléfono mide su distancia a varios satélites para calcular tu posición.");
        }

        // ====================================================================== piezas

        void BuildFountain(Transform parent)
        {
            var f = Group("Fuente", parent).transform;
            var stone = Mat("PiedraFuente", new Color(0.85f, 0.83f, 0.80f), 0, 0.3f);
            Prim(PrimitiveType.Cylinder, "Base", f, new Vector3(0, 0.4f, 0), new Vector3(10, 0.4f, 10), stone, Col.Mesh);
            Prim(PrimitiveType.Cylinder, "Agua", f, new Vector3(0, 0.62f, 0), new Vector3(9, 0.2f, 9),
                Mat("Agua", new Color(0.20f, 0.55f, 0.85f), 0.25f, 0.95f), Col.None);
            Prim(PrimitiveType.Cylinder, "Columna", f, new Vector3(0, 1.8f, 0), new Vector3(0.8f, 1.4f, 0.8f), stone, Col.Default);

            var globe = Group("GloboGPS", f).transform;
            globe.localPosition = new Vector3(0, 4.4f, 0);
            var spin = globe.gameObject.AddComponent<Spinner>();
            spin.degreesPerSecond = new Vector3(0, 25f, 0);
            spin.bobAmplitude = 0.25f;
            spin.bobSpeed = 1.2f;
            Prim(PrimitiveType.Sphere, "Planeta", globe, Vector3.zero, Vector3.one * 2.2f,
                Mat("Holograma", new Color(0.25f, 0.85f, 1f), 1.4f, 0.8f), Col.None);
            var sat = Mat("Satelite", new Color(1f, 0.9f, 0.4f), 2f);
            for (int i = 0; i < 3; i++)
            {
                var orbit = Group("Orbita" + (i + 1), globe).transform;
                orbit.localRotation = Quaternion.Euler(25f * (i - 1), i * 60f, 15f * i);
                var os = orbit.gameObject.AddComponent<Spinner>();
                os.degreesPerSecond = new Vector3(0, 70f + 25f * i, 0);
                Prim(PrimitiveType.Cube, "Satelite", orbit, new Vector3(2.2f + 0.3f * i, 0, 0), new Vector3(0.35f, 0.2f, 0.6f), sat, Col.None);
            }
        }

        GameObject Building(Transform parent, string name, Vector3 center, Vector3 size, Color color)
        {
            var b = Group("Edificio_" + name, parent).transform;
            b.localPosition = center;
            // La fachada (local +Z) mira hacia la plaza.
            b.localRotation = Quaternion.LookRotation(-new Vector3(center.x, 0, center.z).normalized);

            var wallMat = Mat("Fachada_" + name, color, 0, 0.2f);
            var trim = Mat("Molduras", new Color(0.92f, 0.90f, 0.86f));
            var glass = Mat("Ventana", new Color(0.65f, 0.85f, 1f), 0.6f, 0.9f);
            var door = Mat("Puerta", new Color(0.25f, 0.18f, 0.14f));

            Prim(PrimitiveType.Cube, "Cuerpo", b, new Vector3(0, size.y / 2f, 0), size, wallMat, Col.Default);
            Prim(PrimitiveType.Cube, "Techo", b, new Vector3(0, size.y + 0.25f, 0), new Vector3(size.x + 1f, 0.5f, size.z + 1f), trim, Col.Default);
            Prim(PrimitiveType.Cube, "Zocalo", b, new Vector3(0, 0.3f, 0), new Vector3(size.x + 0.4f, 0.6f, size.z + 0.4f), trim, Col.Default);
            Prim(PrimitiveType.Cube, "Puerta", b, new Vector3(0, 1.4f, size.z / 2f + 0.05f), new Vector3(2.4f, 2.8f, 0.2f), door, Col.None);
            Prim(PrimitiveType.Cube, "Letrero", b, new Vector3(0, 3.6f, size.z / 2f + 0.1f), new Vector3(Mathf.Min(8f, size.x - 2f), 0.7f, 0.2f), trim, Col.None);

            // Ventanas en cuadrícula
            int cols = Mathf.Max(2, Mathf.FloorToInt(size.x / 3.5f));
            int rows = Mathf.Max(1, Mathf.FloorToInt((size.y - 4.5f) / 3f));
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    float x = -size.x / 2f + (c + 0.5f) * size.x / cols;
                    if (Mathf.Abs(x) < 2.2f && r == 0) continue; // deja libre la zona del letrero
                    Prim(PrimitiveType.Cube, "Ventana", b, new Vector3(x, 5f + r * 3f, size.z / 2f + 0.05f), new Vector3(1.6f, 1.8f, 0.1f), glass, Col.None);
                }
            // Detalle en el techo
            Prim(PrimitiveType.Cube, "CasetaTecho", b, new Vector3(size.x / 4f, size.y + 1.3f, -size.z / 6f), new Vector3(3f, 1.6f, 3f), trim, Col.Default);
            return b.gameObject;
        }

        void BuildHill(Transform parent)
        {
            var h = Group("Mirador", parent).transform;
            h.localPosition = HillCenter;
            var grass = Mat("CespedOscuro", new Color(0.30f, 0.50f, 0.26f));
            float[] radius = { 11f, 8.5f, 6f, 4f };
            for (int i = 0; i < radius.Length; i++)
            {
                // Cada nivel sube 0.4 m: el jugador los sube como escalones.
                float top = 0.4f * (i + 1);
                Prim(PrimitiveType.Cylinder, "Nivel" + (i + 1), h, new Vector3(0, top / 2f, 0), new Vector3(radius[i] * 2f, top / 2f, radius[i] * 2f), grass, Col.Mesh);
            }
            var wood = Mat("Madera", new Color(0.45f, 0.30f, 0.18f));
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f + 45f;
                Vector3 p = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 3.4f);
                Prim(PrimitiveType.Cylinder, "Poste", h, p + new Vector3(0, 2.6f, 0), new Vector3(0.25f, 1f, 0.25f), wood, Col.Default);
            }
            Prim(PrimitiveType.Cube, "Pergola", h, new Vector3(0, 3.7f, 0), new Vector3(5.6f, 0.2f, 5.6f), wood, Col.None);
        }

        void BuildTrees(Transform parent)
        {
            var trees = Group("Arboles", parent).transform;
            var rng = new System.Random(8);
            var trunk = Mat("Tronco", new Color(0.40f, 0.27f, 0.17f));
            Material[] leaves =
            {
                Mat("Hojas1", new Color(0.22f, 0.50f, 0.22f)),
                Mat("Hojas2", new Color(0.30f, 0.58f, 0.25f)),
                Mat("Hojas3", new Color(0.18f, 0.42f, 0.26f)),
                Mat("HojasFlor", new Color(0.92f, 0.55f, 0.70f)),
            };
            Vector3[] buildings =
            {
                new Vector3(0, 0, BuildingDistance), new Vector3(BuildingDistance, 0, 0),
                new Vector3(0, 0, -BuildingDistance), new Vector3(-BuildingDistance, 0, 0)
            };

            int placed = 0, tries = 0;
            while (placed < 75 && tries < 2000)
            {
                tries++;
                float x = (float)(rng.NextDouble() * 2 - 1) * (WorldHalfSize - 4f);
                float z = (float)(rng.NextDouble() * 2 - 1) * (WorldHalfSize - 4f);
                var p = new Vector3(x, 0, z);
                if (p.magnitude < 21f) continue;                       // plaza
                if (Mathf.Abs(x) < 6f || Mathf.Abs(z) < 6f) continue;  // caminos
                if (Mathf.Abs(x - z) < 6f && x > 0 && x < 40f) continue; // camino al mirador
                if ((p - HillCenter).magnitude < 14f) continue;        // mirador
                bool nearBuilding = false;
                foreach (var b in buildings) if ((p - b).magnitude < 17f) nearBuilding = true;
                if (nearBuilding) continue;

                float s = 0.8f + (float)rng.NextDouble() * 0.7f;
                var t = Group("Arbol" + placed, trees).transform;
                t.localPosition = p;
                t.localRotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
                Prim(PrimitiveType.Cylinder, "Tronco", t, new Vector3(0, 1.5f * s, 0), new Vector3(0.45f * s, 1.5f * s, 0.45f * s), trunk, Col.Default);
                var leaf = leaves[rng.Next(leaves.Length)];
                Prim(PrimitiveType.Sphere, "Copa", t, new Vector3(0, 3.6f * s, 0), new Vector3(3.4f, 3f, 3.4f) * s, leaf, Col.None);
                Prim(PrimitiveType.Sphere, "Copa2", t, new Vector3(0.6f * s, 4.6f * s, 0.3f * s), new Vector3(2.2f, 2f, 2.2f) * s, leaf, Col.None);
                placed++;
            }
        }

        void BuildLamps(Transform parent, List<Light> lamps)
        {
            var g = Group("Faroles", parent).transform;
            var pole = Mat("Metal", new Color(0.18f, 0.20f, 0.22f), 0, 0.6f);
            var bulb = Mat("Foco", new Color(1f, 0.85f, 0.55f), 1.5f);
            var spots = new List<Vector3>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f + 22.5f;
                spots.Add(Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 16.5f));
            }
            foreach (float d in new[] { 26f, 38f })
            {
                spots.Add(new Vector3(3.2f, 0, d)); spots.Add(new Vector3(-3.2f, 0, -d));
                spots.Add(new Vector3(d, 0, -3.2f)); spots.Add(new Vector3(-d, 0, 3.2f));
            }
            int n = 0;
            foreach (var s in spots)
            {
                var l = Group("Farol" + n++, g).transform;
                l.localPosition = s;
                Prim(PrimitiveType.Cylinder, "Poste", l, new Vector3(0, 2f, 0), new Vector3(0.18f, 2f, 0.18f), pole, Col.Default);
                Prim(PrimitiveType.Sphere, "Foco", l, new Vector3(0, 4.2f, 0), Vector3.one * 0.6f, bulb, Col.None);
                var lightGo = new GameObject("Luz");
                lightGo.transform.SetParent(l, false);
                lightGo.transform.localPosition = new Vector3(0, 4f, 0);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 13f;
                light.intensity = 2.2f;
                light.color = new Color(1f, 0.8f, 0.5f);
                lamps.Add(light);
            }
        }

        void BuildBenches(Transform parent)
        {
            var g = Group("Bancas", parent).transform;
            var wood = Mat("Madera", new Color(0.45f, 0.30f, 0.18f));
            var metal = Mat("Metal", new Color(0.18f, 0.20f, 0.22f), 0, 0.6f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f;
                if (i % 2 == 0) continue; // las diagonales; los caminos quedan libres
                var b = Group("Banca" + i, g).transform;
                b.localPosition = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 12.5f);
                b.localRotation = Quaternion.Euler(0, a, 0);
                Prim(PrimitiveType.Cube, "Asiento", b, new Vector3(0, 0.5f, 0), new Vector3(2.6f, 0.12f, 0.7f), wood, Col.Default);
                Prim(PrimitiveType.Cube, "Respaldo", b, new Vector3(0, 0.95f, 0.32f), new Vector3(2.6f, 0.7f, 0.1f), wood, Col.None);
                Prim(PrimitiveType.Cube, "PataI", b, new Vector3(-1.1f, 0.25f, 0), new Vector3(0.1f, 0.5f, 0.6f), metal, Col.None);
                Prim(PrimitiveType.Cube, "PataD", b, new Vector3(1.1f, 0.25f, 0), new Vector3(0.1f, 0.5f, 0.6f), metal, Col.None);
            }
        }

        PlayerController BuildPlayer()
        {
            var p = new GameObject("Jugador");
            p.transform.SetParent(transform, false);
            p.transform.localPosition = new Vector3(0, 0.1f, -24f);
            var cc = p.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0, 0.9f, 0);
            cc.stepOffset = 0.45f;

            var pivot = new GameObject("Camara");
            pivot.transform.SetParent(p.transform, false);
            pivot.transform.localPosition = new Vector3(0, 1.65f, 0);
            pivot.tag = "MainCamera";
            var cam = pivot.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 400f;
            cam.fieldOfView = 70f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.6f, 0.75f, 0.92f);
            pivot.AddComponent<AudioListener>();

            var pc = p.AddComponent<PlayerController>();
            pc.cameraPivot = pivot.transform;
            return pc;
        }

        void Poi(Transform parent, GeoLocationSimulator geo, string name, Vector3 position, Color color, string description)
        {
            var go = Group("POI_" + name, parent);
            go.transform.localPosition = position;
            var poi = go.AddComponent<PointOfInterest>();
            poi.poiName = name;
            poi.description = description;
            poi.color = color;
            poi.activationRadius = 8f;
            geo.WorldToGeo(go.transform.position, out poi.latitude, out poi.longitude);

            var baseMat = Mat("PoiBase", new Color(0.2f, 0.22f, 0.25f), 0, 0.6f);
            var glow = Mat("PoiBrillo_" + name, color, 1.2f, 0.7f);
            Prim(PrimitiveType.Cylinder, "Poste", go.transform, new Vector3(0, 1.2f, 0), new Vector3(0.12f, 1.2f, 0.12f), baseMat, Col.None);
            var ring = Prim(PrimitiveType.Cylinder, "Radio", go.transform, new Vector3(0, 0.07f, 0), new Vector3(3f, 0.02f, 3f), glow, Col.None);

            // Marcador tipo "pin" de mapa: esfera + punta (un cubo girado).
            var pin = Group("Pin", go.transform).transform;
            pin.localPosition = new Vector3(0, 3.4f, 0);
            Prim(PrimitiveType.Sphere, "Cabeza", pin, new Vector3(0, 0.35f, 0), Vector3.one * 1.1f, glow, Col.None);
            Prim(PrimitiveType.Cube, "Punta", pin, new Vector3(0, -0.25f, 0), new Vector3(0.55f, 0.55f, 0.55f), glow, Col.None,
                Quaternion.Euler(45f, 0, 45f));

            var lightGo = new GameObject("Baliza");
            lightGo.transform.SetParent(go.transform, false);
            lightGo.transform.localPosition = new Vector3(0, 3.2f, 0);
            var beacon = lightGo.AddComponent<Light>();
            beacon.type = LightType.Point;
            beacon.range = 9f;
            beacon.intensity = 2.5f;
            beacon.color = color;

            poi.pin = pin;
            poi.ring = ring.GetComponent<Renderer>();
            poi.beacon = beacon;
        }

        // ====================================================================== ayudantes

        Transform Group(string name) => Group(name, transform).transform;

        static GameObject Group(string name, Transform parent)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            return g;
        }

        GameObject Prim(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, Col col, Quaternion? rot = null)
        {
            var g = GameObject.CreatePrimitive(type);
            g.name = name;
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localRotation = rot ?? Quaternion.identity;
            g.transform.localScale = scale;
            var r = g.GetComponent<Renderer>();
            r.sharedMaterial = mat;

            if (col != Col.Default)
            {
                SafeDestroy(g.GetComponent<Collider>());
                if (col == Col.Mesh)
                {
                    var mc = g.AddComponent<MeshCollider>();
                    mc.sharedMesh = g.GetComponent<MeshFilter>().sharedMesh;
                }
            }
            return g;
        }

        Material Mat(string name, Color color, float emission = 0f, float smoothness = 0.2f)
        {
            if (materials.TryGetValue(name, out var m)) return m;
            m = MaterialProvider != null ? MaterialProvider(name, color, emission, smoothness)
                                         : CreateMaterial(name, color, emission, smoothness);
            materials[name] = m;
            return m;
        }

        /// <summary>Crea un material que funciona en Built-in, URP o HDRP.</summary>
        public static Material CreateMaterial(string name, Color color, float emission, float smoothness)
        {
            var m = new Material(LitShader()) { name = name };
            ConfigureMaterial(m, color, emission, smoothness);
            return m;
        }

        public static void ConfigureMaterial(Material m, Color color, float emission, float smoothness)
        {
            m.color = color;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (emission > 0f && m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                m.SetColor("_EmissionColor", color * emission);
            }
        }

        static Shader cachedShader;

        public static Shader LitShader()
        {
            if (cachedShader != null) return cachedShader;
            // Detecta el "pipeline" de render del proyecto para no obtener materiales rosados.
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                cachedShader = Shader.Find("Universal Render Pipeline/Lit");
                if (cachedShader == null) cachedShader = Shader.Find("HDRP/Lit");
            }
            if (cachedShader == null) cachedShader = Shader.Find("Standard");
            if (cachedShader == null)
            {
                // Último recurso: el material por defecto que Unity pone a un cubo.
                var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cachedShader = tmp.GetComponent<Renderer>().sharedMaterial.shader;
                SafeDestroy(tmp);
            }
            return cachedShader;
        }

        static void SafeDestroy(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }
    }
}
