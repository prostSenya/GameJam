using System;
using Game.Scripts.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using VContainer;

namespace Game.Scripts.Player
{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] private InputActionReference _lookAction;
        [SerializeField] private Transform _camera;
        [SerializeField, Min(0f)] private float _sensitivity = 0.1f;
        [SerializeField, Range(0f, 90f)] private float _maxPitch = 80f;

        private IGameHud _hud;
        private float _pitch;

        public bool IsBlocked { get; set; }

        [Inject]
        public void Construct(IGameHud hud)
        {
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
        }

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
            SetCursor(PlayerCursor.System);
        }

        public void LookStraight()
        {
            _pitch = 0f;
            _camera.localRotation = Quaternion.identity;
        }

        public void SetCursor(PlayerCursor cursor)
        {
            if (Cursor.lockState == CursorLockMode.Locked && cursor != PlayerCursor.Locked)
            {
                StartFromCenter();
            }

            Cursor.lockState = cursor switch
            {
                PlayerCursor.Locked => CursorLockMode.Locked,
                PlayerCursor.System => CursorLockMode.None,
                _ => CursorLockMode.Confined,
            };
            Cursor.visible = cursor == PlayerCursor.System;
            _hud.SetPointerVisible(cursor == PlayerCursor.Dot);
        }

        // Захваченный курсор стоит в центре экрана, но Input System помнит, где мышь была до захвата.
        private static void StartFromCenter()
        {
            if (Mouse.current != null)
            {
                InputState.Change(Mouse.current.position, new Vector2(Screen.width, Screen.height) * 0.5f);
            }
        }
    }
}
