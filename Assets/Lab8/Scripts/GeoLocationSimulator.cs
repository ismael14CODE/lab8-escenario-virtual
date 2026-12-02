using System;
using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// Simula un GPS: convierte la posición del jugador en Unity (metros) a latitud/longitud
    /// alrededor de un punto de origen real, y añade un pequeño error como el de un GPS de celular.
    /// 1 unidad de Unity = 1 metro.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class GeoLocationSimulator : MonoBehaviour
    {
        public static GeoLocationSimulator Instance { get; private set; }

        [Header("Coordenadas del centro del escenario (cámbialas por las de tu campus)")]
        public double originLatitude = -8.1116;
        public double originLongitude = -79.0288;

        [Header("Error simulado del GPS")]
        [Tooltip("Si está activo, las coordenadas 'tiemblan' unos metros, como en un GPS real.")]
        public bool simulateNoise = true;
        [Range(0f, 10f)] public float noiseMeters = 2.5f;

        [Tooltip("Objeto que lleva el 'teléfono' (el jugador).")]
        public Transform target;

        public const double EarthRadius = 6378137.0; // metros (WGS84)

        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        /// <summary>Precisión estimada que mostraría un teléfono, en metros.</summary>
        public float Accuracy => simulateNoise ? noiseMeters : 0.5f;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (GeoInput.KeyDown(GeoKey.G)) simulateNoise = !simulateNoise;
            if (target == null) return;

            Vector3 p = target.position;
            if (simulateNoise)
            {
                // Ruido Perlin: cambia suave, como la deriva de un GPS real.
                float t = Time.time * 0.35f;
                p.x += (Mathf.PerlinNoise(t, 0.3f) - 0.5f) * 2f * noiseMeters;
                p.z += (Mathf.PerlinNoise(0.7f, t) - 0.5f) * 2f * noiseMeters;
            }
            WorldToGeo(p, out double lat, out double lon);
            Latitude = lat;
            Longitude = lon;
        }

        // ---------- Conversión mundo <-> coordenadas ----------

        public void WorldToGeo(Vector3 world, out double lat, out double lon)
        {
            double latRad = originLatitude * Math.PI / 180.0;
            lat = originLatitude + (world.z / EarthRadius) * 180.0 / Math.PI;
            lon = originLongitude + (world.x / (EarthRadius * Math.Cos(latRad))) * 180.0 / Math.PI;
        }

        public Vector3 GeoToWorld(double lat, double lon, float y = 0f)
        {
            double latRad = originLatitude * Math.PI / 180.0;
            double z = (lat - originLatitude) * Math.PI / 180.0 * EarthRadius;
            double x = (lon - originLongitude) * Math.PI / 180.0 * EarthRadius * Math.Cos(latRad);
            return new Vector3((float)x, y, (float)z);
        }

        // ---------- Fórmulas de geolocalización ----------

        /// <summary>Distancia en metros entre dos coordenadas (fórmula de Haversine).</summary>
        public static double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return EarthRadius * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        /// <summary>Rumbo (0° = norte, 90° = este) desde el punto 1 hacia el punto 2.</summary>
        public static double Bearing(double lat1, double lon1, double lat2, double lon2)
        {
            double f1 = lat1 * Math.PI / 180.0, f2 = lat2 * Math.PI / 180.0;
            double dl = (lon2 - lon1) * Math.PI / 180.0;
            double y = Math.Sin(dl) * Math.Cos(f2);
            double x = Math.Cos(f1) * Math.Sin(f2) - Math.Sin(f1) * Math.Cos(f2) * Math.Cos(dl);
            return (Math.Atan2(y, x) * 180.0 / Math.PI + 360.0) % 360.0;
        }

        public static string Cardinal(float degrees)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
            int i = Mathf.RoundToInt(Mathf.Repeat(degrees, 360f) / 45f) % 8;
            return names[i];
        }
    }
}
