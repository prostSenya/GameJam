using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.Scripts.Common
{
    public static class MousePosition
    {
        /// <summary>Захваченный курсор стоит в центре экрана, но Input System помнит, где мышь была до захвата.</summary>
        public static void MoveToCenter()
        {
            if (Mouse.current != null)
            {
                InputState.Change(Mouse.current.position, new Vector2(Screen.width, Screen.height) * 0.5f);
            }
        }
    }
}
