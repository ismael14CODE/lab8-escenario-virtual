using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// Interfaz tipo app de RA por ubicación: GPS simulado, brújula, radar,
    /// etiquetas flotantes sobre los puntos, tarjeta de información y progreso de la misión.
    /// Usa OnGUI para no depender de paquetes extra.
    /// </summary>
    public class GeoHUD : MonoBehaviour
    {
        public PlayerController player;
        public Camera playerCamera;
        public DayNightCycle dayNight;
        [Tooltip("Alcance del radar en metros.")]
        public float radarRange = 60f;

        bool showHelp = true;
        float startTime;
        float finishTime = -1f;
        string toast;
        float toastUntil;
        int targetIndex;

        Texture2D white;
        GUIStyle label, title, small, center, tagStyle;
        float scale = 1f;

        void Start()
        {
            white = Texture2D.whiteTexture;
            startTime = Time.time;
            PointOfInterest.Discovered += OnDiscovered;
        }

        void OnDestroy()
        {
            PointOfInterest.Discovered -= OnDiscovered;
        }

        void OnDiscovered(PointOfInterest p)
        {
            ShowToast($"¡Punto registrado: {p.poiName}!");
            if (CountDiscovered() == PointOfInterest.All.Count) finishTime = Time.time - startTime;
        }

        void ShowToast(string text, float seconds = 3f)
        {
            toast = text;
            toastUntil = Time.time + seconds;
        }

        void Update()
        {
            if (GeoInput.KeyDown(GeoKey.H)) showHelp = !showHelp;
            if (GeoInput.KeyDown(GeoKey.Tab) && PointOfInterest.All.Count > 0)
            {
                targetIndex = (targetIndex + 1) % PointOfInterest.All.Count;
                ShowToast("Destino: " + PointOfInterest.All[targetIndex].poiName, 2f);
            }

            var inside = CurrentInside();
            if (inside != null && !inside.IsDiscovered && GeoInput.KeyDown(GeoKey.E)) inside.MarkDiscovered();

            if (GeoInput.KeyDown(GeoKey.R)) Restart();
        }

        void Restart()
        {
            foreach (var p in PointOfInterest.All) p.ResetState();
            startTime = Time.time;
            finishTime = -1f;
            if (player != null) player.Teleport(new Vector3(0f, 1.2f, -22f), 0f);
            ShowToast("Recorrido reiniciado");
        }

        PointOfInterest CurrentInside()
        {
            PointOfInterest best = null;
            foreach (var p in PointOfInterest.All)
                if (p.PlayerInside && (best == null || p.DistanceToPlayer < best.DistanceToPlayer)) best = p;
            return best;
        }

        PointOfInterest CurrentTarget()
        {
            var all = PointOfInterest.All;
            if (all.Count == 0) return null;
            targetIndex = Mathf.Clamp(targetIndex, 0, all.Count - 1);
            // Si el destino elegido ya se descubrió, buscar el siguiente pendiente más cercano.
            if (!all[targetIndex].IsDiscovered) return all[targetIndex];
            PointOfInterest best = null;
            for (int i = 0; i < all.Count; i++)
                if (!all[i].IsDiscovered && (best == null || all[i].DistanceToPlayer < best.DistanceToPlayer))
                {
                    best = all[i];
                    targetIndex = i;
                }
            return best;
        }

        static int CountDiscovered()
        {
            int n = 0;
            foreach (var p in PointOfInterest.All) if (p.IsDiscovered) n++;
            return n;
        }

        // ------------------------------------------------------------------ dibujo

        void BuildStyles()
        {
            scale = Mathf.Clamp(Screen.height / 1080f, 0.45f, 2f); // se adapta al tamaño de la vista Game
            if (label != null && Mathf.Approximately(label.fontSize, Mathf.RoundToInt(20 * scale))) return;
            label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20 * scale), richText = true, wordWrap = true };
            label.normal.textColor = Color.white;
            title = new GUIStyle(label) { fontSize = Mathf.RoundToInt(26 * scale), fontStyle = FontStyle.Bold };
            small = new GUIStyle(label) { fontSize = Mathf.RoundToInt(16 * scale) };
            center = new GUIStyle(label) { alignment = TextAnchor.MiddleCenter };
            tagStyle = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, wordWrap = false, fontStyle = FontStyle.Bold };
        }

        void Panel(Rect r, float alpha = 0.6f)
        {
            var old = GUI.color;
            GUI.color = new Color(0.04f, 0.07f, 0.12f, alpha);
            GUI.DrawTexture(r, white);
            GUI.color = old;
        }

        void Dot(Vector2 c, float size, Color col)
        {
            var old = GUI.color;
            GUI.color = col;
            GUI.DrawTexture(new Rect(c.x - size / 2, c.y - size / 2, size, size), white);
            GUI.color = old;
        }

        void OnGUI()
        {
            BuildStyles();
            var geo = GeoLocationSimulator.Instance;
            float s = scale, pad = 16 * s;

            DrawWorldTags();

            // --- Panel GPS (arriba izquierda)
            Rect gps = new Rect(pad, pad, 380 * s, 170 * s);
            Panel(gps);
            GUILayout.BeginArea(new Rect(gps.x + 12 * s, gps.y + 8 * s, gps.width - 24 * s, gps.height - 16 * s));
            GUILayout.Label("<color=#7fd6ff>GPS SIMULADO</color>", title);
            if (geo != null)
            {
                GUILayout.Label($"Lat: <b>{geo.Latitude:F6}</b>   Lon: <b>{geo.Longitude:F6}</b>", label);
                GUILayout.Label($"Precisión: ±{geo.Accuracy:F1} m  <color=#9aa>(G: ruido {(geo.simulateNoise ? "ON" : "OFF")})</color>", small);
            }
            if (player != null)
            {
                float h = player.Heading;
                GUILayout.Label($"Rumbo: {h:000}° {GeoLocationSimulator.Cardinal(h)}" + (dayNight != null ? $"    Hora: {dayNight.ClockText()}" : ""), label);
            }
            GUILayout.EndArea();

            // --- Brújula (arriba centro)
            DrawCompass(new Rect(Screen.width / 2f - 260 * s, pad, 520 * s, 40 * s));

            // --- Radar (arriba derecha)
            float rs = 200 * s;
            DrawRadar(new Rect(Screen.width - rs - pad, pad, rs, rs));

            // --- Progreso
            int total = PointOfInterest.All.Count, done = CountDiscovered();
            float elapsed = finishTime >= 0 ? finishTime : Time.time - startTime;
            Rect prog = new Rect(Screen.width - rs - pad, pad + rs + 8 * s, rs, 60 * s);
            Panel(prog);
            GUI.Label(new Rect(prog.x + 10 * s, prog.y + 4 * s, prog.width, 28 * s), $"Puntos: <b>{done}/{total}</b>", label);
            GUI.Label(new Rect(prog.x + 10 * s, prog.y + 30 * s, prog.width, 28 * s), $"Tiempo: {(int)elapsed / 60:00}:{(int)elapsed % 60:00}", small);

            // --- Navegación hacia el destino (abajo centro)
            var target = CurrentTarget();
            var inside = CurrentInside();
            if (inside != null)
            {
                Rect card = new Rect(Screen.width / 2f - 300 * s, Screen.height - 230 * s, 600 * s, 200 * s);
                Panel(card, 0.78f);
                var old = GUI.color; GUI.color = inside.IsDiscovered ? new Color(1f, 0.82f, 0.2f) : inside.color;
                GUI.DrawTexture(new Rect(card.x, card.y, 8 * s, card.height), white); GUI.color = old;
                GUILayout.BeginArea(new Rect(card.x + 22 * s, card.y + 10 * s, card.width - 36 * s, card.height - 20 * s));
                GUILayout.Label(inside.poiName, title);
                GUILayout.Label(inside.description, label);
                GUILayout.Label($"<color=#9aa>Lat {inside.latitude:F6}, Lon {inside.longitude:F6} · a {inside.DistanceToPlayer:F1} m</color>", small);
                GUILayout.Label(inside.IsDiscovered ? "<color=#ffd34d>Punto ya registrado</color>" : "<color=#7fffa0>Pulsa <b>E</b> para registrar este punto</color>", label);
                GUILayout.EndArea();
            }
            else if (target != null && player != null)
            {
                float rel = Mathf.DeltaAngle(player.Heading, target.BearingFromPlayer);
                string dir = Mathf.Abs(rel) < 20 ? "adelante" : Mathf.Abs(rel) > 150 ? "detrás de ti" : rel > 0 ? "a tu derecha" : "a tu izquierda";
                Rect nav = new Rect(Screen.width / 2f - 260 * s, Screen.height - 90 * s, 520 * s, 60 * s);
                Panel(nav);
                GUI.Label(nav, $"Destino: <b>{target.poiName}</b> · {target.DistanceToPlayer:F0} m {dir}  <color=#9aa>(Tab: cambiar)</color>", center);
            }

            // --- Mira central
            Dot(new Vector2(Screen.width / 2f, Screen.height / 2f), 5 * s, new Color(1, 1, 1, 0.8f));

            // --- Mensaje temporal
            if (!string.IsNullOrEmpty(toast) && Time.time < toastUntil)
            {
                Rect t = new Rect(Screen.width / 2f - 240 * s, Screen.height * 0.22f, 480 * s, 50 * s);
                Panel(t, 0.75f);
                GUI.Label(t, $"<color=#ffd34d><b>{toast}</b></color>", center);
            }

            // --- Misión completada
            if (finishTime >= 0)
            {
                Rect w = new Rect(Screen.width / 2f - 320 * s, Screen.height * 0.32f, 640 * s, 130 * s);
                Panel(w, 0.85f);
                GUI.Label(new Rect(w.x, w.y + 14 * s, w.width, 50 * s), "<color=#ffd34d><b>¡RECORRIDO COMPLETADO!</b></color>", new GUIStyle(center) { fontSize = Mathf.RoundToInt(32 * s) });
                GUI.Label(new Rect(w.x, w.y + 70 * s, w.width, 40 * s), $"Descubriste los {total} puntos en {(int)finishTime / 60:00}:{(int)finishTime % 60:00}.  Pulsa R para repetir.", center);
            }

            // --- Ayuda
            if (showHelp)
            {
                Rect hr = new Rect(pad, Screen.height - 270 * s - pad, 360 * s, 270 * s);
                Panel(hr);
                GUILayout.BeginArea(new Rect(hr.x + 12 * s, hr.y + 8 * s, hr.width - 24 * s, hr.height - 16 * s));
                GUILayout.Label("<b>Controles</b>", label);
                GUILayout.Label("Clic: capturar ratón · Esc: soltarlo\nWASD / flechas: caminar · Shift: correr\nEspacio: saltar · E: registrar punto\nTab: siguiente destino · N: día/noche\nG: ruido GPS · R: reiniciar · H: ocultar ayuda", small);
                GUILayout.Label("<color=#7fd6ff>Misión: visita y registra todos los puntos del campus.</color>", small);
                GUILayout.EndArea();
            }
            else
            {
                GUI.Label(new Rect(pad, Screen.height - 34 * s, 300 * s, 30 * s), "<color=#ccc>H: ayuda</color>", small);
            }

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Rect c = new Rect(Screen.width / 2f - 200 * s, Screen.height / 2f + 30 * s, 400 * s, 40 * s);
                Panel(c, 0.6f);
                GUI.Label(c, "Haz clic en la vista para controlar la cámara", center);
            }
        }

        void DrawCompass(Rect r)
        {
            if (player == null) return;
            Panel(r, 0.5f);
            float h = player.Heading;
            float pxPerDeg = r.width / 180f;
            string[] names = { "N", "NE", "E", "SE", "S", "SO", "O", "NO" };
            for (int i = 0; i < 8; i++)
            {
                float d = Mathf.DeltaAngle(h, i * 45f);
                if (Mathf.Abs(d) > 88) continue;
                float x = r.center.x + d * pxPerDeg;
                string col = i == 0 ? "#ff6b6b" : "#ffffff";
                GUI.Label(new Rect(x - 30 * scale, r.y, 60 * scale, r.height), $"<color={col}><b>{names[i]}</b></color>", center);
            }
            // marcadores de puntos de interés en la brújula
            foreach (var p in PointOfInterest.All)
            {
                float d = Mathf.DeltaAngle(h, p.BearingFromPlayer);
                if (Mathf.Abs(d) > 88) continue;
                Dot(new Vector2(r.center.x + d * pxPerDeg, r.yMax - 5 * scale), 8 * scale, p.IsDiscovered ? new Color(1f, 0.82f, 0.2f) : p.color);
            }
            Dot(new Vector2(r.center.x, r.y + 2 * scale), 4 * scale, Color.white);
        }

        void DrawRadar(Rect r)
        {
            Panel(r, 0.55f);
            Vector2 c = r.center;
            float radius = r.width / 2f - 8 * scale;
            // anillos de distancia
            for (int ring = 1; ring <= 3; ring++)
            {
                float rr = radius * ring / 3f;
                for (int a = 0; a < 48; a++)
                {
                    float ang = a / 48f * Mathf.PI * 2f;
                    Dot(c + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rr, 2 * scale, new Color(0.5f, 0.85f, 1f, 0.35f));
                }
            }
            float heading = player != null ? player.Heading : 0f;
            foreach (var p in PointOfInterest.All)
            {
                float dist = Mathf.Min(p.DistanceToPlayer, radarRange);
                float rel = (p.BearingFromPlayer - heading) * Mathf.Deg2Rad;
                Vector2 pos = c + new Vector2(Mathf.Sin(rel), -Mathf.Cos(rel)) * (dist / radarRange) * radius;
                Dot(pos, 12 * scale, p.IsDiscovered ? new Color(1f, 0.82f, 0.2f) : p.color);
            }
            Dot(c, 10 * scale, Color.white);
            Dot(c + new Vector2(0, -12 * scale), 4 * scale, Color.white); // hacia dónde miras
            GUI.Label(new Rect(r.x, r.yMax - 24 * scale, r.width, 22 * scale), $"<color=#9aa>radar {radarRange:F0} m</color>", new GUIStyle(small) { alignment = TextAnchor.MiddleCenter });
        }

        void DrawWorldTags()
        {
            if (playerCamera == null) return;
            foreach (var p in PointOfInterest.All)
            {
                Vector3 world = p.transform.position + Vector3.up * 5.2f;
                Vector3 sp = playerCamera.WorldToScreenPoint(world);
                if (sp.z <= 0 || p.DistanceToPlayer > 90f) continue;
                float y = Screen.height - sp.y;
                string txt = $"{(p.IsDiscovered ? "(OK) " : "")}{p.poiName}\n{p.DistanceToPlayer:F0} m";
                Rect r = new Rect(sp.x - 110 * scale, y - 26 * scale, 220 * scale, 52 * scale);
                Panel(r, 0.45f);
                GUI.Label(r, txt, tagStyle);
            }
        }
    }
}
