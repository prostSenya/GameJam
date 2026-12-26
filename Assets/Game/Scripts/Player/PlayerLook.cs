using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Player
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private InputActionReference _lookAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _sensitivity = 0.1f;
        [SerializeField, Range(0f, 90f)] private float _maxPitch = 80f;

        private float _pitch;

        public bool IsBlocked { get; set; }

        private void OnEnable()
        {
            _lookAction.action.Enable();
            SetCursor(PlayerCursor.Locked);
        }

        private void Update()
        {
            if (IsBlocked)
            {
                return;
            }

            // Дельта мыши уже накоплена за кадр, поэтому на deltaTime не умножается.
            Vector2 delta = _lookAction.action.ReadValue<Vector2>() * _sensitivity;

            _pitch = Mathf.Clamp(_pitch - delta.y, -_maxPitch, _maxPitch);
            _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            transform.Rotate(0f, delta.x, 0f);
        }

        private void OnDisable()
        {
            _lookAction.action.Disable();
            SetCursor(PlayerCursor.Pointer);
        }

        public void SetCursor(PlayerCursor cursor)
        {
            Cursor.lockState = cursor switch
            {
                PlayerCursor.Locked => CursorLockMode.Locked,
                PlayerCursor.HiddenPointer => CursorLockMode.Confined,
                _ => CursorLockMode.None,
            };
            Cursor.visible = cursor == PlayerCursor.Pointer;
        }
    }
}
