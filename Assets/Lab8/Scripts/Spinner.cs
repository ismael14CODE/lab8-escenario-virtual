using UnityEngine;

namespace Lab8
{
    /// <summary>Hace girar un objeto y, si se quiere, lo hace flotar arriba y abajo.</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 degreesPerSecond = new Vector3(0f, 30f, 0f);
        public float bobAmplitude = 0f;
        public float bobSpeed = 1f;

        Vector3 basePos;

        void Start() { basePos = transform.localPosition; }

        void Update()
        {
            transform.Rotate(degreesPerSecond * Time.deltaTime, Space.Self);
            if (bobAmplitude > 0f)
                transform.localPosition = basePos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
        }
    }
}
