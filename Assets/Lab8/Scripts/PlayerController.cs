using UnityEngine;

namespace Lab8
{
    /// <summary>
    /// Control en primera persona: WASD para caminar, ratón para mirar,
    /// Shift para correr y Espacio para saltar.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public Transform cameraPivot;
        public float walkSpeed = 4f;
        public float runSpeed = 8f;
        public float mouseSensitivity = 2.2f;
        public float jumpHeight = 1.1f;
        public float gravity = -18f;

        CharacterController controller;
        float pitch;
        float verticalVelocity;

        /// <summary>Rumbo de la cámara: 0° = norte (+Z), 90° = este (+X).</summary>
        public float Heading => Mathf.Repeat(transform.eulerAngles.y, 360f);

        void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        void Update()
        {
            // El cursor se bloquea al hacer clic y se libera con Esc.
            if (GeoInput.ClickDown() && Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            if (GeoInput.KeyDown(GeoKey.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 look = GeoInput.Look() * mouseSensitivity;
                transform.Rotate(0f, look.x, 0f);
                pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
                if (cameraPivot != null) cameraPivot.localEulerAngles = new Vector3(pitch, 0f, 0f);
            }

            Vector2 input = GeoInput.Move();
            float speed = GeoInput.Run() ? runSpeed : walkSpeed;
            Vector3 move = (transform.right * input.x + transform.forward * input.y) * speed;

            if (controller.isGrounded)
            {
                verticalVelocity = -2f;
                if (GeoInput.JumpDown()) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            verticalVelocity += gravity * Time.deltaTime;
            move.y = verticalVelocity;

            controller.Move(move * Time.deltaTime);

            // Red de seguridad: si por algún motivo cae fuera del mapa, vuelve al inicio.
            if (transform.position.y < -20f) Teleport(new Vector3(0f, 1.5f, -22f), 0f);
        }

        public void Teleport(Vector3 position, float yaw)
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            controller.enabled = true;
            verticalVelocity = 0f;
        }
    }
}
