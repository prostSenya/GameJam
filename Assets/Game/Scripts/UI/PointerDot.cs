using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.UI
{
    // Точка прицела, которая следует за мышью вместо системного курсора.
    public class PointerDot : MonoBehaviour
    {
        private void OnEnable()
        {
            Follow();
        }

        private void LateUpdate()
        {
            Follow();
        }

        private void Follow()
        {
            if (Mouse.current != null)
            {
                transform.position = Mouse.current.position.ReadValue();
            }
        }
    }
}
