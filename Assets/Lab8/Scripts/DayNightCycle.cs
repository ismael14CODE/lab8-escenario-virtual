using System.Collections.Generic;
using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// Ciclo de día y noche: mueve el sol, cambia la luz ambiente y enciende los faroles de noche.
    /// Tecla N: salta entre día y noche.
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        public Light sun;
        [Range(0f, 24f)] public float hour = 16.5f;
        [Tooltip("Minutos reales que dura un día completo. 0 = el tiempo no avanza.")]
        public float dayLengthMinutes = 6f;
        public List<Light> streetLights = new List<Light>();

        static readonly Color DaySky = new Color(0.62f, 0.74f, 0.92f);
        static readonly Color DayEquator = new Color(0.55f, 0.58f, 0.55f);
        static readonly Color DayGround = new Color(0.32f, 0.30f, 0.25f);
        static readonly Color NightSky = new Color(0.07f, 0.09f, 0.20f);
        static readonly Color NightEquator = new Color(0.05f, 0.06f, 0.12f);
        static readonly Color NightGround = new Color(0.03f, 0.03f, 0.05f);

        public bool IsNight => hour < 6f || hour > 18.5f;

        void Update()
        {
            if (GeoInput.KeyDown(GeoKey.N)) hour = IsNight ? 10f : 20.5f;
            if (dayLengthMinutes > 0f) hour = Mathf.Repeat(hour + 24f * Time.deltaTime / (dayLengthMinutes * 60f), 24f);
            Apply();
        }

        public void Apply()
        {
            // 6 h = amanecer (sol en el horizonte este), 12 h = mediodía, 18 h = atardecer.
            float sunAngle = (hour - 6f) / 12f * 180f;
            float daylight = Mathf.Clamp01(Mathf.Sin(sunAngle * Mathf.Deg2Rad) * 1.6f + 0.1f);

            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);
                sun.intensity = Mathf.Lerp(0f, 1.15f, daylight);
                sun.color = Color.Lerp(new Color(1f, 0.55f, 0.3f), new Color(1f, 0.96f, 0.88f), daylight);
            }

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.Lerp(NightSky, DaySky, daylight);
            RenderSettings.ambientEquatorColor = Color.Lerp(NightEquator, DayEquator, daylight);
            RenderSettings.ambientGroundColor = Color.Lerp(NightGround, DayGround, daylight);
            RenderSettings.fogColor = Color.Lerp(NightSky, new Color(0.75f, 0.83f, 0.92f), daylight);

            bool lampsOn = daylight < 0.45f;
            foreach (var l in streetLights)
            {
                if (l != null) l.enabled = lampsOn;
            }

            var cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = RenderSettings.fogColor;
                // Si la escena no tiene cielo (skybox), usamos un color sólido.
                if (RenderSettings.skybox == null) cam.clearFlags = CameraClearFlags.SolidColor;
            }
        }

        public string ClockText()
        {
            int h = Mathf.FloorToInt(hour);
            int m = Mathf.FloorToInt((hour - h) * 60f);
            return $"{h:00}:{m:00}";
        }
    }
}
