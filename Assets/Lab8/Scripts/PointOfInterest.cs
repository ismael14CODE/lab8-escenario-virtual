using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// Un punto de interés geolocalizado (como un marcador de una app de RA por ubicación).
    /// Se activa cuando el GPS simulado del jugador está dentro de su radio.
    /// </summary>
    public class PointOfInterest : MonoBehaviour
    {
        public static readonly List<PointOfInterest> All = new List<PointOfInterest>();
        public static event Action<PointOfInterest> Discovered;

        [Header("Información")]
        public string poiName = "Punto";
        [TextArea(2, 5)] public string description = "Descripción del lugar.";
        public Color color = Color.cyan;

        [Header("Geolocalización")]
        [Tooltip("Si se deja en 0, se calcula a partir de la posición en la escena.")]
        public double latitude;
        public double longitude;
        [Tooltip("Radio de activación en metros.")]
        public float activationRadius = 9f;

        [Header("Partes visuales (las crea GeoBootstrap)")]
        public Transform pin;
        public Light beacon;
        public Renderer ring;

        public bool IsDiscovered { get; private set; }
        /// <summary>Distancia (m) desde el GPS del jugador, calculada con Haversine.</summary>
        public float DistanceToPlayer { get; private set; } = float.MaxValue;
        /// <summary>Rumbo (°) desde el jugador hacia este punto.</summary>
        public float BearingFromPlayer { get; private set; }
        public bool PlayerInside => DistanceToPlayer <= activationRadius;

        Vector3 pinBasePos;
        readonly List<Material> pinMats = new List<Material>();
        Material ringMat;
        static readonly Color DiscoveredColor = new Color(1f, 0.82f, 0.2f);

        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); }

        void Start()
        {
            var geo = GeoLocationSimulator.Instance;
            if (geo != null && latitude == 0 && longitude == 0)
            {
                geo.WorldToGeo(transform.position, out latitude, out longitude);
            }
            if (pin != null) pinBasePos = pin.localPosition;
            if (pin != null)   // copia propia de cada material para poder cambiarle el color
                foreach (var r in pin.GetComponentsInChildren<Renderer>()) pinMats.Add(r.material);
            if (ring != null) ringMat = ring.material;
            ApplyColor(color);
        }

        void Update()
        {
            var geo = GeoLocationSimulator.Instance;
            if (geo != null)
            {
                DistanceToPlayer = (float)GeoLocationSimulator.Haversine(geo.Latitude, geo.Longitude, latitude, longitude);
                BearingFromPlayer = (float)GeoLocationSimulator.Bearing(geo.Latitude, geo.Longitude, latitude, longitude);
            }

            // Animación del marcador: flota y gira; late más rápido cuando estás cerca.
            float speed = PlayerInside ? 4f : 1.5f;
            if (pin != null)
            {
                pin.localPosition = pinBasePos + Vector3.up * Mathf.Sin(Time.time * speed) * 0.25f;
                pin.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World);
            }
            if (beacon != null)
            {
                beacon.intensity = (IsDiscovered ? 1.5f : 2.5f) + Mathf.Sin(Time.time * speed * 1.5f) * 0.8f;
            }
        }

        public void MarkDiscovered()
        {
            if (IsDiscovered) return;
            IsDiscovered = true;
            ApplyColor(DiscoveredColor);
            Discovered?.Invoke(this);
        }

        public void ResetState()
        {
            IsDiscovered = false;
            ApplyColor(color);
        }

        void ApplyColor(Color c)
        {
            foreach (var m in pinMats) SetColor(m, c, 1.2f);
            if (ringMat != null) SetColor(ringMat, c, 0.6f);
            if (beacon != null) beacon.color = c;
        }

        static void SetColor(Material m, Color c, float glow)
        {
            m.color = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_EmissionColor"))
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", c * glow);
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = color;
            Gizmos.DrawWireSphere(transform.position, activationRadius);
        }
    }
}
