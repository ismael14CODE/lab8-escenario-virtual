using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Lab8
{
    /// <summary>Teclas que usa el escenario.</summary>
    public enum GeoKey { E, H, N, R, G, Tab, Escape }

    /// <summary>
    /// Lee teclado y ratón tanto con el "Input System" nuevo (Unity 6 lo trae activado)
    /// como con el "Input Manager" antiguo. Así el proyecto funciona sin configurar nada.
    /// </summary>
    public static class GeoInput
    {
        public static Vector2 Move()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
#else
            return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
#endif
        }

        /// <summary>Movimiento del ratón en "unidades" parecidas a las del Input Manager clásico.</summary>
        public static Vector2 Look()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.delta.ReadValue() * 0.05f : Vector2.zero;
#else
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif
        }

        public static bool Run()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#else
            return Input.GetKey(KeyCode.LeftShift);
#endif
        }

        public static bool JumpDown()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Space);
#endif
        }

        public static bool ClickDown()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        public static bool KeyDown(GeoKey key)
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return false;
            switch (key)
            {
                case GeoKey.E: return k.eKey.wasPressedThisFrame;
                case GeoKey.H: return k.hKey.wasPressedThisFrame;
                case GeoKey.N: return k.nKey.wasPressedThisFrame;
                case GeoKey.R: return k.rKey.wasPressedThisFrame;
                case GeoKey.G: return k.gKey.wasPressedThisFrame;
                case GeoKey.Tab: return k.tabKey.wasPressedThisFrame;
                case GeoKey.Escape: return k.escapeKey.wasPressedThisFrame;
            }
            return false;
#else
            switch (key)
            {
                case GeoKey.E: return Input.GetKeyDown(KeyCode.E);
                case GeoKey.H: return Input.GetKeyDown(KeyCode.H);
                case GeoKey.N: return Input.GetKeyDown(KeyCode.N);
                case GeoKey.R: return Input.GetKeyDown(KeyCode.R);
                case GeoKey.G: return Input.GetKeyDown(KeyCode.G);
                case GeoKey.Tab: return Input.GetKeyDown(KeyCode.Tab);
                case GeoKey.Escape: return Input.GetKeyDown(KeyCode.Escape);
            }
            return false;
#endif
        }
    }
}
